// Copyright (c) 2012-2026 fo-dicom contributors.
// Licensed under the Microsoft Public License (MS-PL).
#nullable disable

using System;

namespace FellowOakDicom.Imaging.LUT
{

    /// <summary>
    /// Range of entries in LUT Data, which need not be monotonically increasing.
    /// </summary>
    internal static class LutDataRange
    {
        /// <summary>
        /// Gets the smallest and largest of <paramref name="count"/> entries of <paramref name="data"/>, starting at <paramref name="start"/>.
        /// </summary>
        internal static (decimal Minimum, decimal Maximum) Of(int[] data, int start, int count)
        {
            var end = Math.Min(start + count, data.Length);
            var minimum = data[start];
            var maximum = data[start];
            for (var i = start + 1; i < end; i++)
            {
                minimum = Math.Min(minimum, data[i]);
                maximum = Math.Max(maximum, data[i]);
            }

            return (minimum, maximum);
        }
    }
}
