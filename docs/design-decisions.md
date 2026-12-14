# Design decisions
What the package leaves out or does differently on purpose, why, and what to use instead.

A decision here can be revisited: open a discussion with the case that it does not cover. Adding an option later breaks nobody, while changing what an existing payload is read as is a breaking change, so the converter keeps a text a `string`, and a number in a type that holds it exactly, when in doubt.

## Contents
* [Scope](#scope)
* [Numbers](#numbers)
* [Texts and dates](#texts-and-dates)
* [Arrays and objects](#arrays-and-objects)
* [Writing](#writing)
* [Settings](#settings)
* [Platform](#platform)

## Scope
### A package of its own, without Maple.Result
The converter was part of Maple.Result 2.x, where it read the metadata values of an error as plain values, so that an error was equal to its original after a round trip. It moved to this package ([TomMaple/Maple.Result#67](https://github.com/TomMaple/Maple.Result/issues/67)), so that any application that reads `object` with *System.Text.Json* can use it without the result library. Maple.Result 3.0 no longer needs it (see its [migration guide](https://github.com/TomMaple/Maple.Result/blob/main/docs/migration-v2-to-v3.md)).

### Only values of type `object`
The converter is a `JsonConverter<object>`: it reads every value whose declared type is `object`, also the values of a `Dictionary<string, object>`, the items of a `List<object>` and a property of type `object`. A property of any other type is read by the serializer as usual, so the converter can be registered globally (see [Global settings](../README.md#global-settings)) without changing the typed models of an application.

## Numbers
### An integer is the smallest of `int`, `long` and `BigInteger`
A number without a decimal point or an exponent becomes an `int` when it fits, a `long` when it does not, and a `BigInteger` beyond that. Every `int` is a `long` and every `long` a `BigInteger`, so the widening loses nothing, and a value that an application wrote as an `int` comes back as an `int`, equal to the original. A JSON number has no culture, so it is read with the invariant culture ([#39](https://github.com/TomMaple/Maple.Json.ObjectAsPrimitiveConverter/issues/39)).

### A decimal point or an exponent makes a number floating-point
`1.0` is read as the `decimal` `1.0`, not as the `int` `1`, and `1e5` as `100000`, also a `decimal`. The type follows how the number is written: a payload that writes `1.0` means a number with a fraction, and it stays one.

### Floating-point numbers are `decimal` by default
A `decimal` keeps the digits as they are written: `0.1` stays `0.1` (a `double` holds `0.10000000000000001`), and `0.10` is written back as `0.10`. Payloads often hold amounts, rates and quantities, which are compared and added as written. `FloatFormat.Double` and `FloatFormat.Single` read every floating-point number as a `double` or a `float` instead, for measurements and coordinates, whose range matters more than their digits.

### A number that does not fit its type is unknown, not a `double`
With `FloatFormat.Decimal`, a number outside the range of `decimal` (e.g., `8e28`) is an unknown number: a `JsonException` by default, or a `JsonElement` with `UnknownNumberFormat.JsonElement`. It does not fall back to a `double`: unlike the widening of integers, that would drop digits without a sign. A number that a `double` or a `float` reads as infinity (e.g., `1e400`) is unknown in the same way, as infinity is not a JSON number. Choose `FloatFormat.Double` for payloads with such numbers, or `UnknownNumberFormat.JsonElement` to read them from the `JsonElement` (e.g., with `GetDouble()` or its raw text).

## Texts and dates
### A text stays a `string` by default
Dates are detected only when `DetectDateTime` asks for them. A text that looks like a date can be an identifier, a version or a name, and a detected date changes the type of the value: code that reads it then has to handle both a `string` and a date. Each flag (`DateTimeOffset`, `DateTime`, `DateOnly`, `TimeOnly`) turns on one type, so an application asks only for the types that it handles.

### A pattern first, then the parser of .NET
A text becomes a date only when it has the shape of a date (a pattern of the converter) and `TryParse` of the type reads it with the invariant culture. The parser alone accepts far more than dates: `"1/2"` is the 2nd of January of the current year, `"1.5"` the 5th of January, and `"1.2.3"` the 2nd of January 2003. The pattern lets through a numeric date with the year first (`2024-06-01`, `2024/6/1`) or a date with the name of a month (`Sat Jun 01 2024`), with an optional time and offset, and the parser rejects what is not a date of the calendar (`2024-02-30` stays a `string`).

### An offset makes a `DateTimeOffset`, never a `DateTime`
A text with an offset (`2024-06-01T12:34:56+02:00` or `2024-06-01T12:34:56Z`) is detected only as a `DateTimeOffset`; with `DetectDateTime.DateTime` alone, it stays a `string`. Read as a `DateTime`, it would be converted to the local time or lose its offset. A text without an offset is never a `DateTimeOffset`, as the converter would have to assume one.

## Arrays and objects
### An array is an `object[]`
A JSON array is read as an `object[]`, not a `List<object>`. An array has a fixed size: the result is the data that was read, not a collection to add to. It holds exactly its items (a `List<T>` keeps spare capacity and is a second object around its array), and its items are read without a wrapper. Call `ToList()` for a list to change.

### An object is a dictionary, or an `ExpandoObject` on request
A JSON object is read as a `Dictionary<string, object>` by default, a typed collection that any code can read. `ObjectFormat.Expando` reads it as an `ExpandoObject` instead, for code that uses `dynamic`; `dynamic` calls go through the runtime binder of C#, which Native AOT does not support. Both implement `IDictionary<string, object>`, so code that reads the values does not depend on the setting.

### Property names are kept as they are
A name is the key as written in the JSON: `PropertyNamingPolicy` and `DictionaryKeyPolicy` do not change it, and keys are compared by their characters, so `name` and `Name` are two keys. When a name repeats, the last value is kept, as the serializer does for a dictionary.

### A `null` value is kept
A member whose value is `null` is a key with the value `null`, not a missing key: a payload can state that a value is absent, and the round trip writes it back.

### Comments follow the options of the serializer
With `ReadCommentHandling` set to `Skip`, comments are skipped wherever *System.Text.Json* allows them, and never appear in the result; with `Disallow`, the default, a comment is a `JsonException`. Comments are not kept: the result holds values, and a comment is not one. A direct call of `Read` with a reader that allows them skips them in the same places ([#40](https://github.com/TomMaple/Maple.Json.ObjectAsPrimitiveConverter/issues/40)).

## Writing
### A value is written by its runtime type
`Write` passes each value to the serializer with the type that it has at run time, so a value is written as the serializer writes its type, also a value of another type that an application puts into a dictionary. A date is written as the ISO 8601 text of its type, which can differ from the text that it was read from (e.g., `"12:34"` is written as `"12:34:00"`).

### A bare `object` is written as `{}`
A value whose runtime type is exactly `object` (e.g., `new object()`) is written as an empty object, as *System.Text.Json* writes it without the converter. Written by its runtime type, `object`, it would come back to this converter without end.

### Values are written through the options, without reflection of their own
The converter takes the `JsonTypeInfo` of each value from the `JsonSerializerOptions` (`GetTypeInfo`), not from the overloads of `JsonSerializer` that use reflection. In a trimmed or Native AOT application, the `TypeInfoResolver` of the options (e.g., a source-generated context) has to know the types of the values that are written.

## Settings
### The settings are fixed once the converter is created
The constructor and the `init` properties set the settings, and an instance cannot change afterwards. The serializer shares one instance between threads and calls, so no call sees a setting change half-way. Create one instance for each set of settings, and add it to the options that need it.

## Platform
### .NET 10 only
The package targets `net10.0` only, the long-term support release, and runs on the later releases of .NET as well. .NET 8 and .NET 9 reached the end of their support in November 2026.

### Trimming and Native AOT
The package is marked as trim- and AOT-compatible (`IsAotCompatible`), and the analyzers of the SDK check it on every build. The patterns of the date detection are source-generated (`[GeneratedRegex]`), so no regex is compiled at run time.
