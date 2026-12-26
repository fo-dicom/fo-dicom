// Copyright (c) 2012-2026 fo-dicom contributors.
// Licensed under the Microsoft Public License (MS-PL).
#nullable disable

using System;

namespace FellowOakDicom
{
    public static class DicomDatasetGetValueExtensions
    {

        public static string GetSingleValue(this DicomDataset dataset, DicomTagAE tag)
            => dataset.GetElem(tag).StringValue;

        public static bool TryGetSingleValue(this DicomDataset dataset, DicomTagAE tag, out string value)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                value = elem.StringValue;
                return true;
            }
            value = default;
            return false;
        }

        public static string GetValueOrDefault(this DicomDataset dataset, DicomTagAE tag, string defaultValue = null)
            => dataset.TryGetElem(tag, out var elem) ? elem.StringValue : defaultValue;

        public static string[] GetValues(this DicomDataset dataset, DicomTagAEs tag)
            => dataset.GetElem(tag).StringValues;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagAEs tag, out string[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.StringValues;
                return true;
            }
            values = default;
            return false;
        }

        public static string[] GetValuesOrDefault(this DicomDataset dataset, DicomTagAEs tag, string[] defaultValues = null)
            => dataset.TryGetElem(tag, out var elem) ? elem.StringValues : defaultValues;

        public static string GetSingleValue(this DicomDataset dataset, DicomTagAS tag) => dataset.GetElem(tag).StringValue;

        public static bool TryGetSingleValue(this DicomDataset dataset, DicomTagAS tag, out string value)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                value = elem.StringValue;
                return true;
            }
            value = default;
            return false;
        }

        public static string[] GetValues(this DicomDataset dataset, DicomTagASs tag) => dataset.GetElem(tag).StringValues;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagASs tag, out string[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.StringValues;
                return true;
            }
            values = default;
            return false;
        }

        public static DicomTag GetSingleValue(this DicomDataset dataset, DicomTagAT tag) => dataset.GetElem(tag).Values[0];

        public static bool TryGetSingleValue(this DicomDataset dataset, DicomTagAT tag, out DicomTag value)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                value = elem.Values[0];
                return true;
            }
            value = default;
            return false;
        }

        public static DicomTag[] GetValues(this DicomDataset dataset, DicomTagATs tag) => dataset.GetElem(tag).Values;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagATs tag, out DicomTag[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.Values;
                return true;
            }
            values = default;
            return false;
        }

        public static string GetSingleValue(this DicomDataset dataset, DicomTagCS tag) => dataset.GetElem(tag).StringValue;

        public static bool TryGetSingleValue(this DicomDataset dataset, DicomTagCS tag, out string value)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                value = elem.StringValue;
                return true;
            }
            value = default;
            return false;
        }

        public static string[] GetValues(this DicomDataset dataset, DicomTagCSs tag) => dataset.GetElem(tag).StringValues;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagCSs tag, out string[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.StringValues;
                return true;
            }
            values = default;
            return false;
        }

        public static DateTime GetSingleValue(this DicomDataset dataset, DicomTagDA tag) => dataset.GetElem(tag).DateValues[0];

        public static bool TryGetSingleValue(this DicomDataset dataset, DicomTagDA tag, out DateTime value)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                value = elem.DateValues[0];
                return true;
            }
            value = default;
            return false;
        }

        public static DateTime[] GetValues(this DicomDataset dataset, DicomTagDAs tag) => dataset.GetElem(tag).DateValues;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagDAs tag, out DateTime[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.DateValues;
                return true;
            }
            values = default;
            return false;
        }

        public static decimal GetSingleValue(this DicomDataset dataset, DicomTagDS tag) => dataset.GetElem(tag).Values[0];

        public static bool TryGetSingleValue(this DicomDataset dataset, DicomTagDS tag, out decimal value)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                value = elem.Values[0];
                return true;
            }
            value = default;
            return false;
        }

        public static decimal[] GetValues(this DicomDataset dataset, DicomTagDSs tag) => dataset.GetElem(tag).Values;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagDSs tag, out decimal[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.Values;
                return true;
            }
            values = default;
            return false;
        }

        public static DateTime GetSingleValue(this DicomDataset dataset, DicomTagDT tag) => dataset.GetElem(tag).DateValues[0];

        public static bool TryGetSingleValue(this DicomDataset dataset, DicomTagDT tag, out DateTime value)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                value = elem.DateValues[0];
                return true;
            }
            value = default;
            return false;
        }

        public static DateTime[] GetValues(this DicomDataset dataset, DicomTagDTs tag) => dataset.GetElem(tag).DateValues;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagDTs tag, out DateTime[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.DateValues;
                return true;
            }
            values = default;
            return false;
        }

        public static double GetSingleValue(this DicomDataset dataset, DicomTagFD tag) => dataset.GetElem(tag).Values[0];

        public static bool TryGetSingleValue(this DicomDataset dataset, DicomTagFD tag, out double value)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                value = elem.Values[0];
                return true;
            }
            value = default;
            return false;
        }

        public static double[] GetValues(this DicomDataset dataset, DicomTagFDs tag) => dataset.GetElem(tag).Values;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagFDs tag, out double[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.Values;
                return true;
            }
            values = default;
            return false;
        }

        public static float GetSingleValue(this DicomDataset dataset, DicomTagFL tag) => dataset.GetElem(tag).Values[0];

        public static bool TryGetSingleValue(this DicomDataset dataset, DicomTagFL tag, out float value)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                value = elem.Values[0];
                return true;
            }
            value = default;
            return false;
        }

        public static float[] GetValues(this DicomDataset dataset, DicomTagFLs tag) => dataset.GetElem(tag).Values;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagFLs tag, out float[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.Values;
                return true;
            }
            values = default;
            return false;
        }

        public static int GetSingleValue(this DicomDataset dataset, DicomTagIS tag) => dataset.GetElem(tag).Values[0];

        public static bool TryGetSingleValue(this DicomDataset dataset, DicomTagIS tag, out int value)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                value = elem.Values[0];
                return true;
            }
            value = default;
            return false;
        }

        public static int[] GetValues(this DicomDataset dataset, DicomTagISs tag) => dataset.GetElem(tag).Values;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagISs tag, out int[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.Values;
                return true;
            }
            values = default;
            return false;
        }

        public static string GetSingleValue(this DicomDataset dataset, DicomTagLO tag) => dataset.GetElem(tag).StringValue;

        public static bool TryGetSingleValue(this DicomDataset dataset, DicomTagLO tag, out string value)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                value = elem.StringValue;
                return true;
            }
            value = default;
            return false;
        }

        public static string[] GetValues(this DicomDataset dataset, DicomTagLOs tag) => dataset.GetElem(tag).StringValues;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagLOs tag, out string[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.StringValues;
                return true;
            }
            values = default;
            return false;
        }

        public static string GetSingleValue(this DicomDataset dataset, DicomTagLT tag) => dataset.GetElem(tag).StringValue;

        public static bool TryGetSingleValue(this DicomDataset dataset, DicomTagLT tag, out string value)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                value = elem.StringValue;
                return true;
            }
            value = default;
            return false;
        }

        public static byte[] GetValues(this DicomDataset dataset, DicomTagOB tag) => dataset.GetElem(tag).Values;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagOB tag, out byte[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.Values;
                return true;
            }
            values = default;
            return false;
        }

        public static double[] GetValues(this DicomDataset dataset, DicomTagOD tag) => dataset.GetElem(tag).Values;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagOD tag, out double[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.Values;
                return true;
            }
            values = default;
            return false;
        }

        public static float[] GetValues(this DicomDataset dataset, DicomTagOF tag) => dataset.GetElem(tag).Values;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagOF tag, out float[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.Values;
                return true;
            }
            values = default;
            return false;
        }

        public static uint[] GetValues(this DicomDataset dataset, DicomTagOL tag) => dataset.GetElem(tag).Values;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagOL tag, out uint[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.Values;
                return true;
            }
            values = default;
            return false;
        }

        public static ulong[] GetValues(this DicomDataset dataset, DicomTagOV tag) => dataset.GetElem(tag).Values;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagOV tag, out ulong[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.Values;
                return true;
            }
            values = default;
            return false;
        }

        public static ushort[] GetValues(this DicomDataset dataset, DicomTagOW tag) => dataset.GetElem(tag).Values;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagOW tag, out ushort[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.Values;
                return true;
            }
            values = default;
            return false;
        }

        public static PersonName GetSingleValue(this DicomDataset dataset, DicomTagPN tag) => dataset.GetElem(tag).Values[0];

        public static bool TryGetSingleValue(this DicomDataset dataset, DicomTagPN tag, out PersonName value)
        {
            if (dataset.TryGetElem(tag, out var elem) && elem.Values.Length > 0)
            {
                value = elem.Values[0];
                return true;
            }
            value = default;
            return false;
        }

        public static PersonName[] GetValues(this DicomDataset dataset, DicomTagPNs tag) => dataset.GetElem(tag).Values;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagPNs tag, out PersonName[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.Values;
                return true;
            }
            values = default;
            return false;
        }

        public static string GetSingleValue(this DicomDataset dataset, DicomTagSH tag) => dataset.GetElem(tag).StringValue;

        public static bool TryGetSingleValue(this DicomDataset dataset, DicomTagSH tag, out string value)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                value = elem.StringValue;
                return true;
            }
            value = default;
            return false;
        }

        public static string[] GetValues(this DicomDataset dataset, DicomTagSHs tag) => dataset.GetElem(tag).StringValues;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagSHs tag, out string[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.StringValues;
                return true;
            }
            values = default;
            return false;
        }

        public static int GetSingleValue(this DicomDataset dataset, DicomTagSL tag) => dataset.GetElem(tag).Values[0];

        public static bool TryGetSingleValue(this DicomDataset dataset, DicomTagSL tag, out int value)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                value = elem.Values[0];
                return true;
            }
            value = default;
            return false;
        }

        public static int[] GetValues(this DicomDataset dataset, DicomTagSLs tag) => dataset.GetElem(tag).Values;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagSLs tag, out int[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.Values;
                return true;
            }
            values = default;
            return false;
        }

        public static DicomSequence GetValues(this DicomDataset dataset, DicomTagSQ tag) => dataset.GetElem(tag);

        public static bool TryGetValues(this DicomDataset dataset, DicomTagSQ tag, out DicomSequence value)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                value = elem;
                return true;
            }
            value = default;
            return false;
        }

        public static DicomSequence GetValues(this DicomDataset dataset, DicomTagSQs tag) => dataset.GetElem(tag);

        public static bool TryGetValues(this DicomDataset dataset, DicomTagSQs tag, out DicomSequence value)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                value = elem;
                return true;
            }
            value = default;
            return false;
        }

        public static short GetSingleValue(this DicomDataset dataset, DicomTagSS tag) => dataset.GetElem(tag).Values[0];

        public static bool TryGetSingleValue(this DicomDataset dataset, DicomTagSS tag, out short value)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                value = elem.Values[0];
                return true;
            }
            value = default;
            return false;
        }

        public static short[] GetValues(this DicomDataset dataset, DicomTagSSs tag) => dataset.GetElem(tag).Values;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagSSs tag, out short[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.Values;
                return true;
            }
            values = default;
            return false;
        }

        public static string GetSingleValue(this DicomDataset dataset, DicomTagST tag) => dataset.GetElem(tag).StringValue;

        public static bool TryGetSingleValue(this DicomDataset dataset, DicomTagST tag, out string value)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                value = elem.StringValue;
                return true;
            }
            value = default;
            return false;
        }

        public static string[] GetValues(this DicomDataset dataset, DicomTagSTs tag) => dataset.GetElem(tag).StringValues;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagSTs tag, out string[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.StringValues;
                return true;
            }
            values = default;
            return false;
        }

        public static long[] GetValues(this DicomDataset dataset, DicomTagSVs tag) => dataset.GetElem(tag).Values;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagSVs tag, out long[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.Values;
                return true;
            }
            values = default;
            return false;
        }

        public static DateTime GetSingleValue(this DicomDataset dataset, DicomTagTM tag) => dataset.GetElem(tag).DateValues[0];

        public static bool TryGetSingleValue(this DicomDataset dataset, DicomTagTM tag, out DateTime value)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                value = elem.DateValues[0];
                return true;
            }
            value = default;
            return false;
        }

        public static DateTime[] GetValues(this DicomDataset dataset, DicomTagTMs tag) => dataset.GetElem(tag).DateValues;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagTMs tag, out DateTime[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.DateValues;
                return true;
            }
            values = default;
            return false;
        }

        public static string GetSingleValue(this DicomDataset dataset, DicomTagUC tag) => dataset.GetElem(tag).StringValue;

        public static bool TryGetSingleValue(this DicomDataset dataset, DicomTagUC tag, out string value)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                value = elem.StringValue;
                return true;
            }
            value = default;
            return false;
        }

        public static string[] GetValues(this DicomDataset dataset, DicomTagUCs tag) => dataset.GetElem(tag).StringValues;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagUCs tag, out string[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.StringValues;
                return true;
            }
            values = default;
            return false;
        }

        public static DicomUID GetSingleValue(this DicomDataset dataset, DicomTagUI tag) => dataset.GetElem(tag).Values[0];

        public static bool TryGetSingleValue(this DicomDataset dataset, DicomTagUI tag, out DicomUID value)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                value = elem.Values[0];
                return true;
            }
            value = default;
            return false;
        }

        public static DicomUID[] GetValues(this DicomDataset dataset, DicomTagUIs tag) => dataset.GetElem(tag).Values;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagUIs tag, out DicomUID[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.Values;
                return true;
            }
            values = default;
            return false;
        }

        public static uint GetSingleValue(this DicomDataset dataset, DicomTagUL tag) => dataset.GetElem(tag).Values[0];

        public static bool TryGetSingleValue(this DicomDataset dataset, DicomTagUL tag, out uint value)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                value = elem.Values[0];
                return true;
            }
            value = default;
            return false;
        }

        public static uint[] GetValues(this DicomDataset dataset, DicomTagULs tag) => dataset.GetElem(tag).Values;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagULs tag, out uint[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.Values;
                return true;
            }
            values = default;
            return false;
        }

        public static string GetSingleValue(this DicomDataset dataset, DicomTagUR tag) => dataset.GetElem(tag).StringValue;

        public static bool TryGetSingleValue(this DicomDataset dataset, DicomTagUR tag, out string value)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                value = elem.StringValue;
                return true;
            }
            value = default;
            return false;
        }

        public static string[] GetValues(this DicomDataset dataset, DicomTagURs tag) => dataset.GetElem(tag).StringValues;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagURs tag, out string[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.StringValues;
                return true;
            }
            values = default;
            return false;
        }

        public static ushort GetSingleValue(this DicomDataset dataset, DicomTagUS tag) => dataset.GetElem(tag).Values[0];

        public static bool TryGetSingleValue(this DicomDataset dataset, DicomTagUS tag, out ushort value)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                value = elem.Values[0];
                return true;
            }
            value = default;
            return false;
        }

        public static ushort[] GetValues(this DicomDataset dataset, DicomTagUSs tag) => dataset.GetElem(tag).Values;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagUSs tag, out ushort[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.Values;
                return true;
            }
            values = default;
            return false;
        }

        public static string GetSingleValue(this DicomDataset dataset, DicomTagUT tag) => dataset.GetElem(tag).StringValue;

        public static bool TryGetSingleValue(this DicomDataset dataset, DicomTagUT tag, out string value)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                value = elem.StringValue;
                return true;
            }
            value = default;
            return false;
        }

        public static ulong[] GetValues(this DicomDataset dataset, DicomTagUVs tag) => dataset.GetElem(tag).Values;

        public static bool TryGetValues(this DicomDataset dataset, DicomTagUVs tag, out ulong[] values)
        {
            if (dataset.TryGetElem(tag, out var elem))
            {
                values = elem.Values;
                return true;
            }
            values = default;
            return false;
        }

    }
}
