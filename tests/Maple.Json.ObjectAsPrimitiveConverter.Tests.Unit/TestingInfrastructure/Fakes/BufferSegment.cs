// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Json.ObjectAsPrimitiveConverter library project.
 * https://github.com/TomMaple/Maple.Json.ObjectAsPrimitiveConverter
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using System;
using System.Buffers;

namespace Maple.Json.ObjectAsPrimitiveConverter.Tests.Unit.TestingInfrastructure.Fakes;

/// <summary>
///     A linked <see cref="ReadOnlySequenceSegment{T}" /> used to build a multi-segment
///     <see cref="ReadOnlySequence{T}" /> so that <c>Utf8JsonReader.HasValueSequence</c> is exercised.
/// </summary>
internal sealed class BufferSegment : ReadOnlySequenceSegment<byte>
{
    #region constructors

    public BufferSegment(ReadOnlyMemory<byte> memory) => Memory = memory;

    #endregion

    public BufferSegment Append(ReadOnlyMemory<byte> memory)
    {
        var segment = new BufferSegment(memory) { RunningIndex = RunningIndex + Memory.Length };
        Next = segment;
        return segment;
    }
}
