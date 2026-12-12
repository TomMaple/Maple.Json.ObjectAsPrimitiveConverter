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
using System.Text.Json;

namespace Maple.Json.ObjectAsPrimitiveConverter.Tests.Unit.TestingInfrastructure.Helpers;

/// <summary>
///     Creates the serializer options that the tests deserialize and serialize with.
/// </summary>
internal static class SerializerOptionsHelper
{
    /// <summary>
    ///     Returns serializer options with an <see cref="ObjectAsPrimitiveConverter" /> of the given settings.
    /// </summary>
    internal static JsonSerializerOptions GetOptions(
        FloatFormat floatFormat = FloatFormat.Decimal,
        UnknownNumberFormat unknownNumberFormat = UnknownNumberFormat.Error,
        DetectDateTime detectDateTimeOffset = DetectDateTime.None,
        ObjectFormat objectFormat = ObjectFormat.Dictionary,
        JsonCommentHandling commentHandling = JsonCommentHandling.Disallow)
    {
        return new JsonSerializerOptions
        {
            ReadCommentHandling = commentHandling,
            Converters =
            {
                new ObjectAsPrimitiveConverter(floatFormat, unknownNumberFormat, detectDateTimeOffset, objectFormat)
            }
        };
    }
}
