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
using System.Dynamic;
using System.Text.Json;

namespace Maple.Json.ObjectAsPrimitiveConverter.Tests.Unit.ObjectAsPrimitiveConverterTests;

public class ObjectAsPrimitiveConverterObjectFormatUnitTests
{
    [Fact]
    public void Deserialize_ValidJsonObjectAndObjectFormatExpando_ReturnsDeserializedExpandoObject()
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
        var result = JsonSerializer.Deserialize<object>(Json, SerializerOptionsHelper.GetOptions(objectFormat: ObjectFormat.Expando));

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<ExpandoObject>();

        dynamic expandoObject = (ExpandoObject)result;
        ShouldBeNullExtensions.ShouldBeNull<object?>(expandoObject.NullProperty);
        ShouldBeTestExtensions.ShouldBe(expandoObject.BoolFalseProperty, false);
        ShouldBeTestExtensions.ShouldBe(expandoObject.BoolTrueProperty, true);
        ShouldBeTestExtensions.ShouldBe<string>(expandoObject.StringProperty, "Hello, World!");
        ShouldBeTestExtensions.ShouldBe<string>(expandoObject.DateTimeOffsetProperty, "2024-06-01T12:34:56+00:00");
        ShouldBeTestExtensions.ShouldBe<string>(expandoObject.DateTimeProperty, "2026-03-21T13:01:06");
        ShouldBeTestExtensions.ShouldBe<string>(expandoObject.DateProperty, "2026-03-21");
        ShouldBeTestExtensions.ShouldBe<string>(expandoObject.TimeProperty, "13:01:06");
        ShouldBeTestExtensions.ShouldBeOfType<int>(expandoObject.IntProperty);
        ShouldBeTestExtensions.ShouldBe<int>(expandoObject.IntProperty, -234);
        ShouldBeTestExtensions.ShouldBeOfType<decimal>(expandoObject.DecimalProperty);
        ShouldBeTestExtensions.ShouldBe<decimal>(expandoObject.DecimalProperty, 123.456m);
        ShouldBeTestExtensions.ShouldBeOfType<object[]>(expandoObject.ArrayProperty);

        var array = (object[])expandoObject.ArrayProperty;
        array.Length.ShouldBe(3);
        array[0].ShouldBe(1);
        array[1].ShouldBe("abc");
        array[2].ShouldBe(true);
    }

    [Fact]
    public void Deserialize_ValidJsonObjectAndObjectFormatExpandoAndDetectDateTimeAll_ReturnsDeserializedExpandoObjectWithMappedValues()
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
        var result = JsonSerializer.Deserialize<object>(Json, SerializerOptionsHelper.GetOptions(detectDateTimeOffset: DetectDateTime.DateTimeOffset | DetectDateTime.DateTime | DetectDateTime.DateOnly | DetectDateTime.TimeOnly, objectFormat: ObjectFormat.Expando));

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<ExpandoObject>();

        dynamic expandoObject = (ExpandoObject)result;
        ShouldBeNullExtensions.ShouldBeNull<object?>(expandoObject.NullProperty);
        ShouldBeTestExtensions.ShouldBe(expandoObject.BoolFalseProperty, false);
        ShouldBeTestExtensions.ShouldBe(expandoObject.BoolTrueProperty, true);
        ShouldBeTestExtensions.ShouldBe<string>(expandoObject.StringProperty, "Hello, World!");
        ShouldBeTestExtensions.ShouldBe<DateTimeOffset>(expandoObject.DateTimeOffsetProperty, new DateTimeOffset(2024, 6, 1, 12, 34, 56, TimeSpan.FromHours(-5)));
        ShouldBeTestExtensions.ShouldBe<DateTime>(expandoObject.DateTimeProperty, new DateTime(2026, 3, 21, 13, 1, 6));
        ShouldBeTestExtensions.ShouldBe<DateOnly>(expandoObject.DateProperty, new DateOnly(2026, 3, 21));
        ShouldBeTestExtensions.ShouldBe<TimeOnly>(expandoObject.TimeProperty, new TimeOnly(13, 1, 6));
        ShouldBeTestExtensions.ShouldBe<int>(expandoObject.IntProperty, -234);
        ShouldBeTestExtensions.ShouldBe<decimal>(expandoObject.DecimalProperty, 123.456m);
        ShouldBeTestExtensions.ShouldBe<object[]>(expandoObject.ArrayProperty, new object[] { 1, "abc", true });

        var array = (object[])expandoObject.ArrayProperty;
        array.Length.ShouldBe(3);
        array[0].ShouldBe(1);
        array[1].ShouldBe("abc");
        array[2].ShouldBe(true);

        dynamic expando = result;
        ((DateTimeOffset)expando.DateTimeOffsetProperty).ShouldBe(new DateTimeOffset(2024, 6, 1, 12, 34, 56, TimeSpan.FromHours(-5)));
    }
}
