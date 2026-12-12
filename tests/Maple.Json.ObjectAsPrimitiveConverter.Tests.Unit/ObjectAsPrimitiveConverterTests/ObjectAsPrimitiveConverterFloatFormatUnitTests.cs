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
using System.Collections.Generic;
using System.Text.Json;

namespace Maple.Json.ObjectAsPrimitiveConverter.Tests.Unit.ObjectAsPrimitiveConverterTests;

public class ObjectAsPrimitiveConverterFloatFormatUnitTests
{
    [Fact]
    public void Deserialize_ValidJsonObjectAndFloatFormatDouble_ReturnsDeserializedObjectWithDouble()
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
        var result = JsonSerializer.Deserialize<object>(Json, SerializerOptionsHelper.GetOptions(floatFormat: FloatFormat.Double));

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
        dictionary["DecimalProperty"].ShouldBeOfType<double>();
        dictionary["DecimalProperty"].ShouldBe(123.456);
        dictionary.ShouldContainKey("ArrayProperty");
        dictionary["ArrayProperty"].ShouldBeOfType<object[]>();

        var array = (object[])dictionary["ArrayProperty"];
        array.Length.ShouldBe(3);
        array[0].ShouldBe(1);
        array[1].ShouldBe("abc");
        array[2].ShouldBe(true);
    }

    [Fact]
    public void Deserialize_ValidJsonObjectAndFloatFormatFloat_ReturnsDeserializedObjectWithDouble()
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
        var result = JsonSerializer.Deserialize<object>(Json, SerializerOptionsHelper.GetOptions(floatFormat: FloatFormat.Single));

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
        dictionary["DecimalProperty"].ShouldBeOfType<float>();
        dictionary["DecimalProperty"].ShouldBe(123.456f);
        dictionary.ShouldContainKey("ArrayProperty");
        dictionary["ArrayProperty"].ShouldBeOfType<object[]>();

        var array = (object[])dictionary["ArrayProperty"];
        array.Length.ShouldBe(3);
        array[0].ShouldBe(1);
        array[1].ShouldBe("abc");
        array[2].ShouldBe(true);
    }
}
