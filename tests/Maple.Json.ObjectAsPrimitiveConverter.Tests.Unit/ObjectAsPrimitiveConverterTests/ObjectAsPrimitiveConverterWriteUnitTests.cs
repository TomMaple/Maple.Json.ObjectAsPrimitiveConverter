// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Json.ObjectAsPrimitiveConverter library project.
 * https://github.com/TomMaple/Maple.Json.ObjectAsPrimitiveConverter
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Maple.Json.ObjectAsPrimitiveConverter.Tests.Unit.TestingInfrastructure.Helpers;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace Maple.Json.ObjectAsPrimitiveConverter.Tests.Unit.ObjectAsPrimitiveConverterTests;

public class ObjectAsPrimitiveConverterWriteUnitTests
{
    [Fact]
    public void Serialize_NullValue_WritesNull()
    {
        // Act
        var result = JsonSerializer.Serialize<object?>(null, SerializerOptionsHelper.GetOptions());

        // Assert
        result.ShouldBe("null");
    }

    [Fact]
    public void Write_NullValue_WritesNull()
    {
        // Arrange

        // The serializer writes null itself and does not call the converter for it, so only a direct call of Write
        // passes a null value.
        using var stream = new MemoryStream();
        using var writer = new Utf8JsonWriter(stream);

        // Act
        new ObjectAsPrimitiveConverter().Write(writer, null, new JsonSerializerOptions());

        // Assert
        writer.Flush();
        Encoding.UTF8.GetString(stream.ToArray()).ShouldBe("null");
    }

    [Fact]
    public void Serialize_BareObject_WritesEmptyJsonObject()
    {
        // Arrange

        // A value whose runtime type is exactly System.Object cannot be serialized by the default
        // machinery, so the converter emits an empty JSON object for it.
        var value = new object();

        // Act
        var result = JsonSerializer.Serialize(value, SerializerOptionsHelper.GetOptions());

        // Assert
        result.ShouldBe("{}");
    }

    [Fact]
    public void Serialize_Dictionary_WritesJsonObjectWithPrimitiveValues()
    {
        // Arrange
        var value = new Dictionary<string, object?>
        {
            ["StringProperty"] = "Hello, World!",
            ["IntProperty"] = -234,
            ["DecimalProperty"] = 123.456m,
            ["BoolProperty"] = true,
            ["NullProperty"] = null
        };

        // Act
        var result = JsonSerializer.Serialize<object>(value, SerializerOptionsHelper.GetOptions());

        // Assert
        result.ShouldBe("""{"StringProperty":"Hello, World!","IntProperty":-234,"DecimalProperty":123.456,"BoolProperty":true,"NullProperty":null}""");
    }

    [Fact]
    public void Serialize_ObjectArray_WritesJsonArrayWithPrimitiveValues()
    {
        // Arrange
        var value = new object?[] { 1, "abc", true, null };

        // Act
        var result = JsonSerializer.Serialize<object>(value, SerializerOptionsHelper.GetOptions());

        // Assert
        result.ShouldBe("""[1,"abc",true,null]""");
    }

    [Fact]
    public void Serialize_DeserializedObject_ReturnsOriginalJson()
    {
        // Arrange
        const string Json = """{"StringProperty":"Hello, World!","IntProperty":-234,"DecimalProperty":123.456,"ArrayProperty":[1,"abc",true]}""";
        var options = SerializerOptionsHelper.GetOptions();
        var deserialized = JsonSerializer.Deserialize<object>(Json, options);

        // Act
        var result = JsonSerializer.Serialize(deserialized, options);

        // Assert
        result.ShouldBe(Json);
    }
}
