// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Json.ObjectAsPrimitiveConverter library project.
 * https://github.com/TomMaple/Maple.Json.ObjectAsPrimitiveConverter
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Maple.Json.ObjectAsPrimitiveConverter.Configuration;
using Maple.Json.ObjectAsPrimitiveConverter.Tests.Unit.TestingInfrastructure.Helpers;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace Maple.Json.ObjectAsPrimitiveConverter.Tests.Unit.ObjectAsPrimitiveConverterTests;

public class ObjectAsPrimitiveConverterDetectDateTimeUnitTests
{
    [Fact]
    public void Deserialize_ValidJsonObjectAndDetectDateTimeNone_ReturnsDeserializedObjectWithTextValues()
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
        var result = JsonSerializer.Deserialize<object>(Json, SerializerOptionsHelper.GetOptions(detectDateTimeOffset: DetectDateTime.None));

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

    [Theory]
    [InlineData("2024-06-01T12:34:56+04:00")]
    [InlineData("2024-06-01T12:34:56 +04:00")]
    [InlineData("2024-06-01T12:34:56+0400")]
    [InlineData("2024-06-01T12:34:56+04")]
    [InlineData("2024-06-01T12:34:56.000+04")]
    [InlineData("2024-06-01T12:34:56.0000000+04:00")]
    [InlineData("2024/06/01 12:34:56.0000000 +04:00")]
    [InlineData("2024/6/1 12:34:56.0000000 +04:00")]
    [InlineData("Sat Jun 01 2024 12:34:56 +04:00")]
    public void Deserialize_ValidJsonObjectAndDetectDateTimeOffset4_ReturnsDeserializedObjectWithDateTimeOffset(string dateTimeOffset)
    {
        // Arrange
        var json = $$"""
                     {
                       "NullProperty": null,
                       "BoolFalseProperty": false,
                       "BoolTrueProperty": true,
                       "StringProperty": "Hello, World!",
                       "DateTimeOffsetProperty": "{{dateTimeOffset}}",
                       "DateTimeProperty": "2026-03-21T13:01:06",
                       "DateProperty": "2026-03-21",
                       "TimeProperty": "13:01:06",
                       "IntProperty": -234,
                       "DecimalProperty": 123.456,
                       "ArrayProperty": [1, "abc", true]
                     }
                     """;

        // Act
        var result = JsonSerializer.Deserialize<object>(json, SerializerOptionsHelper.GetOptions(detectDateTimeOffset: DetectDateTime.DateTimeOffset));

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
        dictionary["DateTimeOffsetProperty"].ShouldBeOfType<DateTimeOffset>();
        dictionary["DateTimeOffsetProperty"].ShouldBe(new DateTimeOffset(2024, 6, 1, 12, 34, 56, TimeSpan.FromHours(4)));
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

    [Theory]
    [InlineData("2024-06-01T12:34:56+00:00")]
    [InlineData("2024-06-01T12:34:56 +00:00")]
    [InlineData("2024-06-01T12:34:56+0000")]
    [InlineData("2024-06-01T12:34:56Z")]
    [InlineData("2024-06-01T12:34:56.000Z")]
    [InlineData("2024-06-01T12:34:56.0000000+00:00")]
    [InlineData("2024/06/01 12:34:56.0000000 +00:00")]
    [InlineData("2024/6/1 12:34:56.0000000 +00:00")]
    [InlineData("Sat Jun 01 2024 12:34:56 +00:00")]
    public void Deserialize_ValidJsonObjectAndDetectDateTimeOffsetZ_ReturnsDeserializedObjectWithDateTimeOffset(string dateTimeOffset)
    {
        // Arrange
        var json = $$"""
                     {
                       "NullProperty": null,
                       "BoolFalseProperty": false,
                       "BoolTrueProperty": true,
                       "StringProperty": "Hello, World!",
                       "DateTimeOffsetProperty": "{{dateTimeOffset}}",
                       "DateTimeProperty": "2026-03-21T13:01:06",
                       "DateProperty": "2026-03-21",
                       "TimeProperty": "13:01:06",
                       "IntProperty": -234,
                       "DecimalProperty": 123.456,
                       "ArrayProperty": [1, "abc", true]
                     }
                     """;

        // Act
        var result = JsonSerializer.Deserialize<object>(json, SerializerOptionsHelper.GetOptions(detectDateTimeOffset: DetectDateTime.DateTimeOffset));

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
        dictionary["DateTimeOffsetProperty"].ShouldBeOfType<DateTimeOffset>();
        dictionary["DateTimeOffsetProperty"].ShouldBe(new DateTimeOffset(2024, 6, 1, 12, 34, 56, TimeSpan.Zero));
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

    [Theory]
    [InlineData("not a valid date time offset 123")]
    [InlineData("2024-02-30T12:34:56+04:00")]
    [InlineData("before 2024-06-01T12:34:56+04:00 after")]
    public void Deserialize_ValidJsonObjectAndDetectDateTimeOffsetWithInvalidValue_ReturnsDeserializedObjectWithTextValue(string dateTimeOffset)
    {
        // Arrange
        var json = $$"""
                     {
                       "DateTimeOffsetProperty": "{{dateTimeOffset}}"
                     }
                     """;

        // Act
        var result = JsonSerializer.Deserialize<object>(json, SerializerOptionsHelper.GetOptions(detectDateTimeOffset: DetectDateTime.DateTimeOffset));

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<Dictionary<string, object>>();

        var dictionary = (Dictionary<string, object>)result;
        dictionary.ShouldContainKey("DateTimeOffsetProperty");
        dictionary["DateTimeOffsetProperty"].ShouldBeOfType<string>();
        dictionary["DateTimeOffsetProperty"].ShouldBe(dateTimeOffset);
    }

    [Theory]
    [InlineData("2026-03-21T13:01:06")]
    [InlineData("2026-03-21T13:01:06.0000000")]
    [InlineData("2026-03-21T13:01:06.000")]
    [InlineData("2026-03-21 13:01:06")]
    [InlineData("2026-03-21 13:01:06.00000")]
    public void Deserialize_ValidJsonObjectAndDetectDateTime_ReturnsDeserializedObjectWithDateTime(string dateTime)
    {
        // Arrange
        var json = $$"""
                     {
                       "NullProperty": null,
                       "BoolFalseProperty": false,
                       "BoolTrueProperty": true,
                       "StringProperty": "Hello, World!",
                       "DateTimeOffsetProperty": "2024-06-01T12:34:56+00:00",
                       "DateTimeProperty": "{{dateTime}}",
                       "DateProperty": "2026-03-21",
                       "TimeProperty": "13:01:06",
                       "IntProperty": -234,
                       "DecimalProperty": 123.456,
                       "ArrayProperty": [1, "abc", true]
                     }
                     """;

        // Act
        var result = JsonSerializer.Deserialize<object>(json, SerializerOptionsHelper.GetOptions(detectDateTimeOffset: DetectDateTime.DateTime));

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
        dictionary["DateTimeProperty"].ShouldBeOfType<DateTime>();
        dictionary["DateTimeProperty"].ShouldBe(new DateTime(2026, 3, 21, 13, 1, 6));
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

    [Theory]
    [InlineData("not a valid date time 123")]
    [InlineData("2026-02-30T13:01:06")]
    [InlineData("before 2026-03-21T13:01:06 after")]
    public void Deserialize_ValidJsonObjectAndDetectDateTimeWithInvalidValue_ReturnsDeserializedObjectWithTextValue(string dateTime)
    {
        // Arrange
        var json = $$"""
                     {
                       "DateTimeProperty": "{{dateTime}}"
                     }
                     """;

        // Act
        var result = JsonSerializer.Deserialize<object>(json, SerializerOptionsHelper.GetOptions(detectDateTimeOffset: DetectDateTime.DateTime));

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<Dictionary<string, object>>();

        var dictionary = (Dictionary<string, object>)result;
        dictionary.ShouldContainKey("DateTimeProperty");
        dictionary["DateTimeProperty"].ShouldBeOfType<string>();
        dictionary["DateTimeProperty"].ShouldBe(dateTime);
    }

    [Theory]
    [InlineData("2026-03-21")]
    [InlineData("2026-3-21")]
    [InlineData("2026/03/21")]
    [InlineData("2026/3/21")]
    public void Deserialize_ValidJsonObjectAndDetectDateOnly_ReturnsDeserializedObjectWithDateOnly(string dateOnly)
    {
        // Arrange
        var json = $$"""
                     {
                       "NullProperty": null,
                       "BoolFalseProperty": false,
                       "BoolTrueProperty": true,
                       "StringProperty": "Hello, World!",
                       "DateTimeOffsetProperty": "2024-06-01T12:34:56+00:00",
                       "DateTimeProperty": "2026-03-21T13:01:06",
                       "DateProperty": "{{dateOnly}}",
                       "TimeProperty": "13:01:06",
                       "IntProperty": -234,
                       "DecimalProperty": 123.456,
                       "ArrayProperty": [1, "abc", true]
                     }
                     """;

        // Act
        var result = JsonSerializer.Deserialize<object>(json, SerializerOptionsHelper.GetOptions(detectDateTimeOffset: DetectDateTime.DateOnly));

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
        dictionary["DateProperty"].ShouldBeOfType<DateOnly>();
        dictionary["DateProperty"].ShouldBe(new DateOnly(2026, 3, 21));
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

    [Theory]
    [InlineData("not a valid date 123")]
    [InlineData("2026-02-30")]
    [InlineData("before 2026-03-21 after")]
    public void Deserialize_ValidJsonObjectAndDetectDateOnlyWithInvalidValue_ReturnsDeserializedObjectWithTextValue(string dateOnly)
    {
        // Arrange
        var json = $$"""
                     {
                       "DateProperty": "{{dateOnly}}"
                     }
                     """;

        // Act
        var result = JsonSerializer.Deserialize<object>(json, SerializerOptionsHelper.GetOptions(detectDateTimeOffset: DetectDateTime.DateOnly));

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<Dictionary<string, object>>();

        var dictionary = (Dictionary<string, object>)result;
        dictionary.ShouldContainKey("DateProperty");
        dictionary["DateProperty"].ShouldBeOfType<string>();
        dictionary["DateProperty"].ShouldBe(dateOnly);
    }

    [Theory]
    [InlineData("13:01:06")]
    [InlineData("13:01:06.00")]
    [InlineData("13:01:06.000")]
    [InlineData("13:01:06.00000")]
    [InlineData("13:01:06.0000000")]
    [InlineData("1:01:06 PM")]
    [InlineData("01:01:06 PM")]
    public void Deserialize_ValidJsonObjectAndDetectTimeOnly_ReturnsDeserializedObjectWithTimeOnly(string timeOnly)
    {
        // Arrange
        var json = $$"""
                     {
                       "TimeProperty": "{{timeOnly}}"
                     }
                     """;

        // Act
        var result = JsonSerializer.Deserialize<object>(json, SerializerOptionsHelper.GetOptions(detectDateTimeOffset: DetectDateTime.TimeOnly));

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<Dictionary<string, object>>();

        var dictionary = (Dictionary<string, object>)result;
        dictionary.ShouldContainKey("TimeProperty");
        dictionary["TimeProperty"].ShouldBeOfType<TimeOnly>();
        dictionary["TimeProperty"].ShouldBe(new TimeOnly(13, 1, 6));
    }

    [Theory]
    [InlineData("13:01")]
    [InlineData("13:01:00")]
    [InlineData("13:01:00.00")]
    [InlineData("13:01:00.000")]
    [InlineData("13:01:00.00000")]
    [InlineData("13:01:00.0000000")]
    [InlineData("1:01 PM")]
    [InlineData("01:01 PM")]
    [InlineData("1:01:00 PM")]
    [InlineData("01:01:00 PM")]
    public void Deserialize_ValidJsonObjectAndDetectTimeOnlyWithoutSeconds_ReturnsDeserializedObjectWithTimeOnly(string timeOnly)
    {
        // Arrange
        var json = $$"""
                     {
                       "NullProperty": null,
                       "BoolFalseProperty": false,
                       "BoolTrueProperty": true,
                       "StringProperty": "Hello, World!",
                       "DateTimeOffsetProperty": "2024-06-01T12:34:56+00:00",
                       "DateTimeProperty": "2026-03-21T13:01:06",
                       "DateProperty": "2026-03-21",
                       "TimeProperty": "{{timeOnly}}",
                       "IntProperty": -234,
                       "DecimalProperty": 123.456,
                       "ArrayProperty": [1, "abc", true]
                     }
                     """;

        // Act
        var result = JsonSerializer.Deserialize<object>(json, SerializerOptionsHelper.GetOptions(detectDateTimeOffset: DetectDateTime.TimeOnly));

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
        dictionary["TimeProperty"].ShouldBeOfType<TimeOnly>();
        dictionary["TimeProperty"].ShouldBe(new TimeOnly(13, 1));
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

    [Theory]
    [InlineData("not a valid time 123")]
    [InlineData("25:61:06")]
    [InlineData("before 13:01:06 after")]
    public void Deserialize_ValidJsonObjectAndDetectTimeOnlyWithInvalidValue_ReturnsDeserializedObjectWithTextValue(string timeOnly)
    {
        // Arrange
        var json = $$"""
                     {
                       "TimeProperty": "{{timeOnly}}"
                     }
                     """;

        // Act
        var result = JsonSerializer.Deserialize<object>(json, SerializerOptionsHelper.GetOptions(detectDateTimeOffset: DetectDateTime.TimeOnly));

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<Dictionary<string, object>>();

        var dictionary = (Dictionary<string, object>)result;
        dictionary.ShouldContainKey("TimeProperty");
        dictionary["TimeProperty"].ShouldBeOfType<string>();
        dictionary["TimeProperty"].ShouldBe(timeOnly);
    }

    [Fact]
    public void Deserialize_ValidJsonObjectAndDetectDateTimeAll_ReturnsDeserializedObjectWithMappedValues()
    {
        // Arrange
        const string Json = """
                            {
                              "NullProperty": null,
                              "BoolFalseProperty": false,
                              "BoolTrueProperty": true,
                              "StringProperty": "Hello, World!",
                              "DateTimeOffsetProperty": "2024-06-01T12:34:56-05:00",
                              "DateTimeProperty": "2026-03-21T13:01:06",
                              "DateProperty": "2026-03-21",
                              "TimeProperty": "13:01:06",
                              "IntProperty": -234,
                              "DecimalProperty": 123.456,
                              "ArrayProperty": [1, "abc", true]
                            }
                            """;

        // Act
        var result = JsonSerializer.Deserialize<object>(Json, SerializerOptionsHelper.GetOptions(detectDateTimeOffset: DetectDateTime.DateTimeOffset | DetectDateTime.DateTime | DetectDateTime.DateOnly));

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
        dictionary["DateTimeOffsetProperty"].ShouldBeOfType<DateTimeOffset>();
        dictionary["DateTimeOffsetProperty"].ShouldBe(new DateTimeOffset(2024, 6, 1, 12, 34, 56, TimeSpan.FromHours(-5)));
        dictionary.ShouldContainKey("DateTimeProperty");
        dictionary["DateTimeProperty"].ShouldBeOfType<DateTime>();
        dictionary["DateTimeProperty"].ShouldBe(new DateTime(2026, 3, 21, 13, 1, 6));
        dictionary.ShouldContainKey("DateProperty");
        dictionary["DateProperty"].ShouldBeOfType<DateOnly>();
        dictionary["DateProperty"].ShouldBe(new DateOnly(2026, 3, 21));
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
    public void Deserialize_ValidJsonObjectAndDetectDateTimeAndTimeAll_ReturnsDeserializedObjectWithMappedValues()
    {
        // Arrange
        const string Json = """
                            {
                              "NullProperty": null,
                              "BoolFalseProperty": false,
                              "BoolTrueProperty": true,
                              "StringProperty": "Hello, World!",
                              "DateTimeOffsetProperty": "2024-06-01T12:34:56-05:00",
                              "DateTimeProperty": "2026-03-21T13:01:06",
                              "DateProperty": "2026-03-21",
                              "TimeProperty": "13:01:06",
                              "IntProperty": -234,
                              "DecimalProperty": 123.456,
                              "ArrayProperty": [1, "abc", true]
                            }
                            """;

        // Act
        var result = JsonSerializer.Deserialize<object>(Json, SerializerOptionsHelper.GetOptions(detectDateTimeOffset: DetectDateTime.DateTimeOffset | DetectDateTime.DateTime | DetectDateTime.DateOnly | DetectDateTime.TimeOnly));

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
        dictionary["DateTimeOffsetProperty"].ShouldBeOfType<DateTimeOffset>();
        dictionary["DateTimeOffsetProperty"].ShouldBe(new DateTimeOffset(2024, 6, 1, 12, 34, 56, TimeSpan.FromHours(-5)));
        dictionary.ShouldContainKey("DateTimeProperty");
        dictionary["DateTimeProperty"].ShouldBeOfType<DateTime>();
        dictionary["DateTimeProperty"].ShouldBe(new DateTime(2026, 3, 21, 13, 1, 6));
        dictionary.ShouldContainKey("DateProperty");
        dictionary["DateProperty"].ShouldBeOfType<DateOnly>();
        dictionary["DateProperty"].ShouldBe(new DateOnly(2026, 3, 21));
        dictionary.ShouldContainKey("TimeProperty");
        dictionary["TimeProperty"].ShouldBeOfType<TimeOnly>();
        dictionary["TimeProperty"].ShouldBe(new TimeOnly(13, 1, 6));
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

    [Theory]
    [InlineData("")]
    [InlineData("1")]
    [InlineData("12")]
    [InlineData("Order 12345 was shipped on 2024-06-01 and delivered on 2024-06-03.")]
    [InlineData("2024-06-01T12:34:56+00:00 is the time of the order, 2024-06-03 of its delivery.")]
    public void Deserialize_ValidJsonObjectAndDetectDateTimeAllWithTooShortOrLongText_ReturnsDeserializedObjectWithTextValue(string text)
    {
        // Arrange

        // Every detected format has more than 2 characters, and a text far longer than a date and time is no date and time,
        // even when it contains one.
        var json = $$"""
                     {
                       "TextProperty": "{{text}}"
                     }
                     """;

        // Act
        var result = JsonSerializer.Deserialize<object>(
            json,
            SerializerOptionsHelper.GetOptions(
                detectDateTimeOffset: DetectDateTime.DateTimeOffset | DetectDateTime.DateTime | DetectDateTime.DateOnly | DetectDateTime.TimeOnly));

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<Dictionary<string, object>>();

        var dictionary = (Dictionary<string, object>)result;
        dictionary.ShouldContainKey("TextProperty");
        dictionary["TextProperty"].ShouldBeOfType<string>();
        dictionary["TextProperty"].ShouldBe(text);
    }
}
