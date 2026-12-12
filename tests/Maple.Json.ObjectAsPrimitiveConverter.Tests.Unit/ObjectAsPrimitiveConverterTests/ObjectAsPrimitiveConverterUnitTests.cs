// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Json.ObjectAsPrimitiveConverter library project.
 * https://github.com/TomMaple/Maple.Json.ObjectAsPrimitiveConverter
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Maple.Json.ObjectAsPrimitiveConverter.Tests.Unit.TestingInfrastructure.Fakes;
using Maple.Json.ObjectAsPrimitiveConverter.Tests.Unit.TestingInfrastructure.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using System.Text.Json;

namespace Maple.Json.ObjectAsPrimitiveConverter.Tests.Unit.ObjectAsPrimitiveConverterTests;

public class ObjectAsPrimitiveConverterUnitTests
{
    #region invalid input

    [Fact]
    public void Deserialize_NoValue_ThrowsException()
    {
        // Arrange
        string? json = null;

        // Act
        var exception = Record.Exception(() => JsonSerializer.Deserialize<object>(json!, SerializerOptionsHelper.GetOptions()));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentNullException>();
    }

    [Fact]
    public void Deserialize_EmptyValue_ThrowsException()
    {
        // Arrange
        var json = string.Empty;

        // Act
        var exception = Record.Exception(() => JsonSerializer.Deserialize<object>(json, SerializerOptionsHelper.GetOptions()));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<JsonException>();
        exception.Message.ShouldContain("The input does not contain any JSON tokens");
    }

    [Theory]
    [InlineData(".")]
    [InlineData("''")]
    [InlineData("--")]
    [InlineData("()")]
    public void Deserialize_InvalidValue_ThrowsException(string json)
    {
        // Act
        var exception = Record.Exception(() => JsonSerializer.Deserialize<object>(json, SerializerOptionsHelper.GetOptions()));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<JsonException>();
    }

    [Theory]
    [InlineData("{}", "EndObject")]
    [InlineData("[]", "EndArray")]
    [InlineData("""{"Property":1}""", "PropertyName")]
    public void Read_TokenThatDoesNotStartValue_ThrowsJsonException(string json, string tokenType)
    {
        // Arrange

        // The serializer calls Read only on the first token of a value; a direct caller can leave the reader on a token
        // that starts no value (here the second token of the JSON), which cannot be read.
        var bytes = System.Text.Encoding.UTF8.GetBytes(json);

        // Act
        var exception = Record.Exception(() => ReadFromSecondToken(bytes));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<JsonException>();
        exception.Message.ShouldContain(tokenType);
    }

    #endregion

    #region valid input

    [Fact]
    public void Read_ReaderBeforeFirstToken_ReturnsNull()
    {
        // Arrange

        // A reader that has not read a token yet (TokenType None) is on no value.
        var reader = new Utf8JsonReader("1"u8);

        // Act
        var result = new ObjectAsPrimitiveConverter().Read(ref reader, typeof(object), new JsonSerializerOptions());

        // Assert
        result.ShouldBeNull();
    }

    [Fact]
    public void Deserialize_ValidJsonWithNullValue_ReturnsObjectWithNullValue()
    {
        // Arrange
        const string Json = """{"Property":null}""";

        // Act
        var result = JsonSerializer.Deserialize<object>(Json, SerializerOptionsHelper.GetOptions());

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<Dictionary<string, object>>();

        var dictionary = (Dictionary<string, object>)result;
        dictionary.ShouldContainKey("Property");
        dictionary["Property"].ShouldBeNull();
    }

    [Fact]
    public void Deserialize_ValidJsonWithCommentAndCommentsEnabled_ReturnsObjectWithoutComment()
    {
        // Arrange
        const string Json = """
                            {
                              // This is comment 1
                              "Property1": "Value",
                              // This is comment 2
                              "Property2": 123
                            }
                            """;

        // Act
        var result = JsonSerializer.Deserialize<object>(Json, SerializerOptionsHelper.GetOptions(commentHandling: JsonCommentHandling.Skip));

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<Dictionary<string, object>>();

        var dictionary = (Dictionary<string, object>)result;
        dictionary.ShouldContainKey("Property1");
        dictionary["Property1"].ShouldBe("Value");
        dictionary.ShouldContainKey("Property2");
        dictionary["Property2"].ShouldBe(123);
    }

    [Fact]
    public void Read_ObjectWithTrailingCommentAndCommentsAllowed_ReturnsObject()
    {
        // Arrange

        // JsonSerializerOptions rejects ReadCommentHandling.Allow, so the converter's Comment-token
        // handling is only reachable by driving a Utf8JsonReader directly with comments allowed.
        const string Json = """
                            {
                              "Property1": "Value",
                              "Property2": 123
                              // trailing comment before the closing brace
                            }
                            """;

        var converter = new ObjectAsPrimitiveConverter();
        var reader = new Utf8JsonReader(
            System.Text.Encoding.UTF8.GetBytes(Json),
            new JsonReaderOptions { CommentHandling = JsonCommentHandling.Allow });

        reader.Read();

        // Act
        var result = converter.Read(ref reader, typeof(object), new JsonSerializerOptions());

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<Dictionary<string, object>>();

        var dictionary = (Dictionary<string, object>)result;
        dictionary.ShouldContainKey("Property1");
        dictionary["Property1"].ShouldBe("Value");
        dictionary.ShouldContainKey("Property2");
        dictionary["Property2"].ShouldBe(123);
    }

    [Fact]
    public void Deserialize_ValidJsonWithCommentsAndCommentsDisabled_ThrowsException()
    {
        // Arrange
        const string Json = """
                            {
                              // This is comment 1
                              "Property1": "Value",
                              // This is comment 2
                              "Property2": 123
                            }
                            """;

        // Act
        var exception = Record.Exception(() => JsonSerializer.Deserialize<object>(Json, SerializerOptionsHelper.GetOptions()));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<JsonException>();
        exception.Message.ShouldStartWith("'/' is invalid after a value.");
    }

    [Fact]
    public void Deserialize_ValidJsonObjectWithArrayWithNullValue_ReturnsDeserializedObjectWithArrayWithNullValue()
    {
        // Arrange
        const string Json = """
                            {
                              "NullProperty": null,
                              "StringProperty": "Hello, World!",
                              "IntProperty": -234,
                              "DecimalProperty": 123.456,
                              "ArrayProperty": [1, null, "abc", true]
                            }
                            """;

        // Act
        var result = JsonSerializer.Deserialize<object>(Json, SerializerOptionsHelper.GetOptions());

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<Dictionary<string, object>>();

        var dictionary = (Dictionary<string, object>)result;
        dictionary.ShouldContainKey("NullProperty");
        dictionary["NullProperty"].ShouldBeNull();
        dictionary.ShouldContainKey("StringProperty");
        dictionary["StringProperty"].ShouldBe("Hello, World!");
        dictionary.ShouldContainKey("IntProperty");
        dictionary["IntProperty"].ShouldBeOfType<int>();
        dictionary["IntProperty"].ShouldBe(-234);
        dictionary.ShouldContainKey("DecimalProperty");
        dictionary["DecimalProperty"].ShouldBeOfType<decimal>();
        dictionary["DecimalProperty"].ShouldBe(123.456m);
        dictionary.ShouldContainKey("ArrayProperty");
        dictionary["ArrayProperty"].ShouldBeOfType<object[]>();

        var array = (object[])dictionary["ArrayProperty"];
        array.Length.ShouldBe(4);
        array[0].ShouldBe(1);
        array[1].ShouldBeNull();
        array[2].ShouldBe("abc");
        array[3].ShouldBe(true);
    }

    [Fact]
    public void Deserialize_ValidJsonObjectAndDefaultSettings_ReturnsDeserializedObject()
    {
        // Arrange
        const string Json = """
                            {
                              "NullProperty": null,
                              "BoolFalseProperty": false,
                              "BoolTrueProperty": true,
                              "StringProperty": "Hello, World!",
                              "DateTimeOffsetProperty": "2024-06-01T12:34:56+00:00",
                              "DateTimeProperty": "2026-03-21T13:01:06",
                              "DateProperty": "2026-03-21",
                              "TimeProperty": "13:01:06",
                              "IntProperty": -234,
                              "DecimalProperty": 123.456,
                              "ArrayProperty": [1, "abc", true]
                            }
                            """;

        // Act
        var result = JsonSerializer.Deserialize<object>(Json, SerializerOptionsHelper.GetOptions());

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<Dictionary<string, object>>();

        var dictionary = (Dictionary<string, object>)result;
        dictionary.ShouldContainKey("NullProperty");
        dictionary["NullProperty"].ShouldBeNull();
        dictionary.ShouldContainKey("BoolFalseProperty");
        dictionary["BoolFalseProperty"].ShouldBe(false);
        dictionary.ShouldContainKey("BoolTrueProperty");
        dictionary["BoolTrueProperty"].ShouldBe(true);
        dictionary.ShouldContainKey("StringProperty");
        dictionary["StringProperty"].ShouldBe("Hello, World!");
        dictionary.ShouldContainKey("DateTimeOffsetProperty");
        dictionary["DateTimeOffsetProperty"].ShouldBe("2024-06-01T12:34:56+00:00");
        dictionary.ShouldContainKey("DateTimeProperty");
        dictionary["DateTimeProperty"].ShouldBe("2026-03-21T13:01:06");
        dictionary.ShouldContainKey("DateProperty");
        dictionary["DateProperty"].ShouldBe("2026-03-21");
        dictionary.ShouldContainKey("TimeProperty");
        dictionary["TimeProperty"].ShouldBe("13:01:06");
        dictionary.ShouldContainKey("IntProperty");
        dictionary["IntProperty"].ShouldBeOfType<int>();
        dictionary["IntProperty"].ShouldBe(-234);
        dictionary.ShouldContainKey("DecimalProperty");
        dictionary["DecimalProperty"].ShouldBeOfType<decimal>();
        dictionary["DecimalProperty"].ShouldBe(123.456m);
        dictionary.ShouldContainKey("ArrayProperty");
        dictionary["ArrayProperty"].ShouldBeOfType<object[]>();

        var array = (object[])dictionary["ArrayProperty"];
        array.Length.ShouldBe(3);
        array[0].ShouldBe(1);
        array[1].ShouldBe("abc");
        array[2].ShouldBe(true);
    }

    [Fact]
    public void Deserialize_ValidJsonObjectWithBitInteger_ReturnsDeserializedObjectWithBigInteger()
    {
        // Arrange
        const string Json = """
                            {
                              "BigIntegerProperty": 123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789
                            }
                            """;

        // Act
        var result = JsonSerializer.Deserialize<object>(Json, SerializerOptionsHelper.GetOptions());

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<Dictionary<string, object>>();

        var dictionary = (Dictionary<string, object>)result;
        dictionary.ShouldContainKey("BigIntegerProperty");
        dictionary["BigIntegerProperty"].ShouldBeOfType<BigInteger>();
        ((BigInteger)dictionary["BigIntegerProperty"]).ToString().ShouldBe("123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789");
    }

    [Theory]
    [InlineData("2147483648", 2147483648L)]
    [InlineData("-2147483649", -2147483649L)]
    [InlineData("9223372036854775807", long.MaxValue)]
    [InlineData("-9223372036854775808", long.MinValue)]
    public void Deserialize_ValidJsonObjectWithIntegerOutsideInt32_ReturnsDeserializedObjectWithInt64(string number, long expected)
    {
        // Arrange
        var json = $$"""{"Property":{{number}}}""";

        // Act
        var result = JsonSerializer.Deserialize<object>(json, SerializerOptionsHelper.GetOptions());

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<Dictionary<string, object>>();

        var dictionary = (Dictionary<string, object>)result;
        dictionary.ShouldContainKey("Property");
        dictionary["Property"].ShouldBeOfType<long>();
        dictionary["Property"].ShouldBe(expected);
    }

    [Theory]
    [InlineData("ar-EG")]
    [InlineData("ar-SA")]
    [InlineData("en-US")]
    public void Deserialize_NegativeBigIntegerAndCurrentCulture_ReturnsBigInteger(string cultureName)
    {
        // Arrange

        // JSON numbers do not depend on a culture, so a negative number that overflows Int64 is read whatever the current
        // culture is, also one whose negative sign is not a plain hyphen (e.g., "؜-" in ar-EG).
        const string Json = """{"Property":-123456789012345678901234567890}""";

        var previousCulture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(cultureName);

        try
        {
            // Act
            var result = JsonSerializer.Deserialize<object>(Json, SerializerOptionsHelper.GetOptions());

            // Assert
            result.ShouldNotBeNull();
            result.ShouldBeOfType<Dictionary<string, object>>();

            var dictionary = (Dictionary<string, object>)result;
            dictionary["Property"].ShouldBeOfType<BigInteger>();
            dictionary["Property"].ShouldBe(BigInteger.Parse("-123456789012345678901234567890", CultureInfo.InvariantCulture));
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }
    }

    [Theory]
    [InlineData("123456789012345678901234567890", typeof(BigInteger))]
    [InlineData("123.456", typeof(decimal))]
    public void Read_NumberSplitAcrossBufferSegments_ParsesUsingDecodedText(string number, Type expectedType)
    {
        // Arrange

        // When a number token straddles two buffer segments, reader.HasValueSequence is true and the
        // converter must decode reader.ValueSequence (not call ToString() on it, which yields the type name).
        var bytes = System.Text.Encoding.UTF8.GetBytes(number);
        var splitAt = bytes.Length / 2;
        var first = new BufferSegment(bytes.AsMemory(0, splitAt));
        var last = first.Append(bytes.AsMemory(splitAt));
        var sequence = new System.Buffers.ReadOnlySequence<byte>(first, 0, last, last.Memory.Length);

        var reader = new Utf8JsonReader(sequence);
        reader.Read();
        reader.HasValueSequence.ShouldBeTrue();

        // Act
        var result = new ObjectAsPrimitiveConverter().Read(ref reader, typeof(object), new JsonSerializerOptions());

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType(expectedType);
        result.ToString().ShouldBe(number);
    }

    [Theory]
    [InlineData("1e5", 100000)]
    [InlineData("2E3", 2000)]
    [InlineData("-3e2", -300)]
    [InlineData("5e-1", 0.5)]
    [InlineData("1.5e3", 1500)]
    public void Deserialize_NumberInExponentNotation_ReturnsFloatingPointValue(string number, double expected)
    {
        // Arrange

        // Exponent-notation numbers without a decimal point (e.g. "1e5") are valid JSON numbers but were
        // previously misrouted to the integer parsers, which reject exponents, and threw "Cannot parse number".
        var json = $$"""{"Property":{{number}}}""";

        // Act
        var result = JsonSerializer.Deserialize<object>(json, SerializerOptionsHelper.GetOptions());

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<Dictionary<string, object>>();

        var dictionary = (Dictionary<string, object>)result;
        dictionary.ShouldContainKey("Property");
        dictionary["Property"].ShouldBeOfType<decimal>();
        dictionary["Property"].ShouldBe((decimal)expected);
    }

    [Fact]
    public void Read_ArrayWithCommentBetweenElementsAndCommentsAllowed_ReturnsArrayWithoutComment()
    {
        // Arrange

        // JsonSerializerOptions rejects ReadCommentHandling.Allow, so the converter's Comment-token
        // handling inside arrays is only reachable by driving a Utf8JsonReader directly with comments allowed.
        // A comment between array elements must be skipped, not added as a null element.
        const string Json = "[1, /* comment */ 2, 3]";

        var converter = new ObjectAsPrimitiveConverter();
        var reader = new Utf8JsonReader(
            System.Text.Encoding.UTF8.GetBytes(Json),
            new JsonReaderOptions { CommentHandling = JsonCommentHandling.Allow });

        reader.Read();

        // Act
        var result = converter.Read(ref reader, typeof(object), new JsonSerializerOptions());

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<object[]>();

        var array = (object[])result;
        array.Length.ShouldBe(3);
        array[0].ShouldBe(1);
        array[1].ShouldBe(2);
        array[2].ShouldBe(3);
    }

    [Fact]
    public void Read_ArrayTruncatedWhileSkippingTrailingComment_StopsWithoutSpuriousElement()
    {
        // Arrange

        // With isFinalBlock: false, reader.Read() returns false (instead of throwing) when it runs out of
        // data mid-stream. If that happens while the converter is skipping a comment, the leftover Comment
        // token must not be mapped to a null array element.
        const string Json = "[1, /* trailing */";

        var state = new JsonReaderState(new JsonReaderOptions { CommentHandling = JsonCommentHandling.Allow });
        var reader = new Utf8JsonReader(System.Text.Encoding.UTF8.GetBytes(Json), isFinalBlock: false, state);

        reader.Read();

        // Act
        var result = new ObjectAsPrimitiveConverter().Read(ref reader, typeof(object), new JsonSerializerOptions());

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<object[]>();

        var array = (object[])result;
        array.Length.ShouldBe(1);
        array[0].ShouldBe(1);
    }

    [Fact]
    public void Read_ObjectTruncatedWhileSkippingTrailingComment_StopsWithoutError()
    {
        // Arrange

        // With isFinalBlock: false, reader.Read() returns false (instead of throwing) when it runs out of
        // data mid-stream. If that happens while the converter is skipping a comment, the leftover Comment
        // token must not be treated as an unexpected token and throw.
        const string Json = """{"Property":1, /* trailing */""";

        var state = new JsonReaderState(new JsonReaderOptions { CommentHandling = JsonCommentHandling.Allow });
        var reader = new Utf8JsonReader(System.Text.Encoding.UTF8.GetBytes(Json), isFinalBlock: false, state);

        reader.Read();

        // Act
        var result = new ObjectAsPrimitiveConverter().Read(ref reader, typeof(object), new JsonSerializerOptions());

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<Dictionary<string, object>>();

        var dictionary = (Dictionary<string, object>)result;
        dictionary.ShouldContainKey("Property");
        dictionary["Property"].ShouldBe(1);
    }

    [Theory]
    [InlineData("""{"Property": /* comment */ 1}""", 1)]
    [InlineData("""{"Property": /* comment */ null}""", null)]
    [InlineData("""{"Property": /* comment 1 */ /* comment 2 */ 1}""", 1)]
    public void Read_CommentBetweenPropertyNameAndValueAndCommentsAllowed_ReturnsValueWithoutComment(string json, object? expected)
    {
        // Arrange

        // JsonSerializerOptions rejects ReadCommentHandling.Allow, so a comment before a property value is only
        // reachable by driving a Utf8JsonReader directly with comments allowed. The comment must be skipped, and the
        // value that follows it read as the value of the property.
        var reader = new Utf8JsonReader(
            System.Text.Encoding.UTF8.GetBytes(json),
            new JsonReaderOptions { CommentHandling = JsonCommentHandling.Allow });

        reader.Read();

        // Act
        var result = new ObjectAsPrimitiveConverter().Read(ref reader, typeof(object), new JsonSerializerOptions());

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<Dictionary<string, object>>();

        var dictionary = (Dictionary<string, object>)result;
        dictionary.Count.ShouldBe(1);
        dictionary["Property"].ShouldBe(expected);
    }

    [Theory]
    [InlineData("/* comment */ 1", 1)]
    [InlineData("/* comment 1 */ /* comment 2 */ \"text\"", "text")]
    [InlineData("// comment\ntrue", true)]
    public void Read_CommentBeforeValueAndCommentsAllowed_ReturnsValue(string json, object expected)
    {
        // Arrange

        // A caller that leaves the reader on a comment before a value gets the value, as inside an array or an object.
        var reader = new Utf8JsonReader(
            System.Text.Encoding.UTF8.GetBytes(json),
            new JsonReaderOptions { CommentHandling = JsonCommentHandling.Allow });

        reader.Read();

        // Act
        var result = new ObjectAsPrimitiveConverter().Read(ref reader, typeof(object), new JsonSerializerOptions());

        // Assert
        result.ShouldBe(expected);
        reader.TokenType.ShouldNotBe(JsonTokenType.Comment);
    }

    [Theory]
    [InlineData("/* comment */", true)]
    [InlineData("/* comment */", false)]
    [InlineData("/* comment 1 */ /* comment 2 */", true)]
    public void Read_OnlyCommentsAndCommentsAllowed_ReturnsNull(string json, bool isFinalBlock)
    {
        // Arrange

        // When the data ends after the comments, there is no value to read, as when an array or an object runs out of
        // data while its comments are skipped.
        var state = new JsonReaderState(new JsonReaderOptions { CommentHandling = JsonCommentHandling.Allow });
        var reader = new Utf8JsonReader(System.Text.Encoding.UTF8.GetBytes(json), isFinalBlock, state);

        reader.Read();

        // Act
        var result = new ObjectAsPrimitiveConverter().Read(ref reader, typeof(object), new JsonSerializerOptions());

        // Assert
        result.ShouldBeNull();
    }

    #endregion

    #region helper methods

    private static object? ReadFromSecondToken(byte[] json)
    {
        var reader = new Utf8JsonReader(json);
        reader.Read();
        reader.Read();

        return new ObjectAsPrimitiveConverter().Read(ref reader, typeof(object), new JsonSerializerOptions());
    }

    #endregion
}
