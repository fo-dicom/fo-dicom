// Copyright (c) 2012-2026 fo-dicom contributors.
// Licensed under the Microsoft Public License (MS-PL).
#nullable disable

using System;

namespace FellowOakDicom.TagsAccessors
{
    public static class IDicomItemsExtensions
    {

        extension(IDicomItems dicomitem)
        {
            public bool Exists => dicomitem != null;
            public bool ExistsWithValue => dicomitem != null && dicomitem.HasValue;
        }

        extension(IDicomItemAE dicomitem)
        {
            public string GetValue() => dicomitem.Value;
            public bool TryGetValue(out string value)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    value = default;
                    return false;
                }
                value = dicomitem.Value;
                return true;
            }
            public string GetValueOrDefault(string defaultValue = null) => dicomitem.TryGetValue(out var dummy) ? dummy : defaultValue;
        }

        extension(IDicomItemAEs dicomitem)
        {
            public string[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out string[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemAS dicomitem)
        {
            public string GetValue() => dicomitem.Value;
            public bool TryGetValue(out string value)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    value = default;
                    return false;
                }
                value = dicomitem.Value;
                return true;
            }
            public string GetValueOrDefault(string defaultValue = default) => dicomitem.TryGetValue(out var dummy) ? dummy : defaultValue;
        }

        extension(IDicomItemASs dicomitem)
        {
            public string[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out string[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemAT dicomitem)
        {
            public DicomTag GetValue() => dicomitem.Value;
            public bool TryGetValue(out DicomTag value)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    value = default;
                    return false;
                }
                value = dicomitem.Value;
                return true;
            }
            public DicomTag GetValueOrDefault(DicomTag defaultValue = default) => dicomitem.TryGetValue(out var dummy) ? dummy : defaultValue;
        }

        extension(IDicomItemATs dicomitem)
        {
            public DicomTag[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out DicomTag[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemCS dicomitem)
        {
            public string GetValue() => dicomitem.Value;
            public bool TryGetValue(out string value)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    value = default;
                    return false;
                }
                value = dicomitem.Value;
                return true;
            }
            public string GetValueOrDefault(string defaultValue = default) => dicomitem.TryGetValue(out var dummy) ? dummy : defaultValue;
        }

        extension(IDicomItemCSs dicomitem)
        {
            public string[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out string[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemDA dicomitem)
        {
            public DateTime GetValue() => dicomitem.Value;
            public bool TryGetValue(out DateTime value)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    value = default;
                    return false;
                }
                value = dicomitem.Value;
                return true;
            }
            public DateTime GetValueOrDefault(DateTime defaultValue = default) => dicomitem.TryGetValue(out var dummy) ? dummy : defaultValue;
        }

        extension(IDicomItemDAs dicomitem)
        {
            public DateTime[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out DateTime[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemDS dicomitem)
        {
            public decimal GetValue() => dicomitem.Value;
            public bool TryGetValue(out decimal value)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    value = default;
                    return false;
                }
                value = dicomitem.Value;
                return true;
            }
            public decimal GetValueOrDefault(decimal defaultValue = default) => dicomitem.TryGetValue(out var dummy) ? dummy : defaultValue;
        }

        extension(IDicomItemDSs dicomitem)
        {
            public decimal[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out decimal[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemDT dicomitem)
        {
            public DateTime GetValue() => dicomitem.Value;
            public bool TryGetValue(out DateTime value)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    value = default;
                    return false;
                }
                value = dicomitem.Value;
                return true;
            }
            public DateTime GetValueOrDefault(DateTime defaultValue = default) => dicomitem.TryGetValue(out var dummy) ? dummy : defaultValue;
        }

        extension(IDicomItemDTs dicomitem)
        {
            public DateTime[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out DateTime[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemFD dicomitem)
        {
            public double GetValue() => dicomitem.Value;
            public bool TryGetValue(out double value)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    value = default;
                    return false;
                }
                value = dicomitem.Value;
                return true;
            }
            public double GetValueOrDefault(double defaultValue = default) => dicomitem.TryGetValue(out var dummy) ? dummy : defaultValue;
        }

        extension(IDicomItemFDs dicomitem)
        {
            public double[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out double[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemFL dicomitem)
        {
            public float GetValue() => dicomitem.Value;
            public bool TryGetValue(out float value)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    value = default;
                    return false;
                }
                value = dicomitem.Value;
                return true;
            }
            public float GetValueOrDefault(float defaultValue = default) => dicomitem.TryGetValue(out var dummy) ? dummy : defaultValue;
        }

        extension(IDicomItemFLs dicomitem)
        {
            public float[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out float[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemIS dicomitem)
        {
            public int GetValue() => dicomitem.Value;
            public bool TryGetValue(out int value)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    value = default;
                    return false;
                }
                value = dicomitem.Value;
                return true;
            }
            public int GetValueOrDefault(int defaultValue = default) => dicomitem.TryGetValue(out var dummy) ? dummy : defaultValue;
        }

        extension(IDicomItemISs dicomitem)
        {
            public int[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out int[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemLO dicomitem)
        {
            public string GetValue() => dicomitem.Value;
            public bool TryGetValue(out string value)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    value = default;
                    return false;
                }
                value = dicomitem.Value;
                return true;
            }
            public string GetValueOrDefault(string defaultValue = default) => dicomitem.TryGetValue(out var dummy) ? dummy : defaultValue;
        }

        extension(IDicomItemLOs dicomitem)
        {
            public string[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out string[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemLT dicomitem)
        {
            public string GetValue() => dicomitem.Value;
            public bool TryGetValue(out string value)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    value = default;
                    return false;
                }
                value = dicomitem.Value;
                return true;
            }
            public string GetValueOrDefault(string defaultValue = default) => dicomitem.TryGetValue(out var dummy) ? dummy : defaultValue;
        }

        extension(IDicomItemOB dicomitem)
        {
            public byte[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out byte[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemOD dicomitem)
        {
            public double[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out double[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemOF dicomitem)
        {
            public float[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out float[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemOL dicomitem)
        {
            public uint[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out uint[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemOV dicomitem)
        {
            public ulong[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out ulong[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemOW dicomitem)
        {
            public ushort[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out ushort[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemOBOW dicomitem)
        {
            public IDicomItemOB AsOtherBytes() => (dicomitem as IDicomItemOB);
            public IDicomItemOW AsOtherWords() => dicomitem as IDicomItemOW;
        }

        extension(IDicomItemPN dicomitem)
        {
            public PersonName GetValue() => dicomitem.Value;
            public bool TryGetValue(out PersonName value)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    value = default;
                    return false;
                }
                value = dicomitem.Value;
                return true;
            }
            public PersonName GetValueOrDefault(PersonName defaultValue = default) => dicomitem.TryGetValue(out var dummy) ? dummy : defaultValue;
        }

        extension(IDicomItemPNs dicomitem)
        {
            public PersonName[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out PersonName[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemSH dicomitem)
        {
            public string GetValue() => dicomitem.Value;
            public bool TryGetValue(out string value)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    value = default;
                    return false;
                }
                value = dicomitem.Value;
                return true;
            }
            public string GetValueOrDefault(string defaultValue = default) => dicomitem.TryGetValue(out var dummy) ? dummy : defaultValue;
        }

        extension(IDicomItemSHs dicomitem)
        {
            public string[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out string[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemSL dicomitem)
        {
            public int GetValue() => dicomitem.Value;
            public bool TryGetValue(out int value)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    value = default;
                    return false;
                }
                value = dicomitem.Value;
                return true;
            }
            public int GetValueOrDefault(int defaultValue = default) => dicomitem.TryGetValue(out var dummy) ? dummy : defaultValue;
        }

        extension(IDicomItemSLs dicomitem)
        {
            public int[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out int[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemSQ dicomitem)
        {
            public DicomSequence GetSequence() => dicomitem.Value;
            public bool TryGetSequence(out DicomSequence value)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    value = default;
                    return false;
                }
                value = dicomitem.Value;
                return true;
            }
        }

        extension(IDicomItemSS dicomitem)
        {
            public short GetValue() => dicomitem.Value;
            public bool TryGetValue(out short value)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    value = default;
                    return false;
                }
                value = dicomitem.Value;
                return true;
            }
            public short GetValueOrDefault(short defaultValue = default) => dicomitem.TryGetValue(out var dummy) ? dummy : defaultValue;
        }

        extension(IDicomItemSSs dicomitem)
        {
            public short[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out short[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemST dicomitem)
        {
            public string GetValue() => dicomitem.Value;
            public bool TryGetValue(out string value)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    value = default;
                    return false;
                }
                value = dicomitem.Value;
                return true;
            }
            public string GetValueOrDefault(string defaultValue = default) => dicomitem.TryGetValue(out var dummy) ? dummy : defaultValue;
        }

        extension(IDicomItemSTs dicomitem)
        {
            public string[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out string[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemSV dicomitem)
        {
            public long GetValue() => dicomitem.Value;
            public bool TryGetValue(out long value)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    value = default;
                    return false;
                }
                value = dicomitem.Value;
                return true;
            }
            public long GetValueOrDefault(long defaultValue = default) => dicomitem.TryGetValue(out var dummy) ? dummy : defaultValue;
        }

        extension(IDicomItemSVs dicomitem)
        {
            public long[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out long[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemTM dicomitem)
        {
            public DateTime GetValue() => dicomitem.Value;
            public bool TryGetValue(out DateTime value)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    value = default;
                    return false;
                }
                value = dicomitem.Value;
                return true;
            }
            public DateTime GetValueOrDefault(DateTime defaultValue = default) => dicomitem.TryGetValue(out var dummy) ? dummy : defaultValue;
        }

        extension(IDicomItemTMs dicomitem)
        {
            public DateTime[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out DateTime[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemUI dicomitem)
        {
            public DicomUID GetValue() => dicomitem.Value;
            public bool TryGetValue(out DicomUID value)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    value = default;
                    return false;
                }
                value = dicomitem.Value;
                return true;
            }
            public DicomUID GetValueOrDefault(DicomUID defaultValue = default) => dicomitem.TryGetValue(out var dummy) ? dummy : defaultValue;
        }

        extension(IDicomItemUIs dicomitem)
        {
            public DicomUID[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out DicomUID[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemUL dicomitem)
        {
            public uint GetValue() => dicomitem.Value;
            public bool TryGetValue(out uint value)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    value = default;
                    return false;
                }
                value = dicomitem.Value;
                return true;
            }
            public uint GetValueOrDefault(uint defaultValue = default) => dicomitem.TryGetValue(out var dummy) ? dummy : defaultValue;
        }

        extension(IDicomItemULs dicomitem)
        {
            public uint[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out uint[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemUN dicomitem)
        {
        }

        extension(IDicomItemUR dicomitem)
        {
            public string GetValue() => dicomitem.Value;
            public bool TryGetValue(out string value)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    value = default;
                    return false;
                }
                value = dicomitem.Value;
                return true;
            }
            public string GetValueOrDefault(string defaultValue = default) => dicomitem.TryGetValue(out var dummy) ? dummy : defaultValue;
        }

        extension(IDicomItemURs dicomitem)
        {
            public string[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out string[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemUS dicomitem)
        {
            public ushort GetValue() => dicomitem.Value;
            public bool TryGetValue(out ushort value)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    value = default;
                    return false;
                }
                value = dicomitem.Value;
                return true;
            }
            public ushort GetValueOrDefault(ushort defaultValue = default) => dicomitem.TryGetValue(out var dummy) ? dummy : defaultValue;
        }

        extension(IDicomItemUSSS dicomitem)
        {
            public IDicomItemUS AsUnsignedShort() => dicomitem as IDicomItemUS;
            public IDicomItemSS AsSignedShort() => dicomitem as IDicomItemSS;
        }

        extension(IDicomItemUSOWs dicomitem)
        {
            public IDicomItemUSs AsUnsignedShort() => dicomitem as IDicomItemUSs;
            public IDicomItemOW AsOtherWord() => dicomitem as IDicomItemOW;
        }

        extension(IDicomItemUSSSOWs dicomitem)
        {
            public IDicomItemUSs AsUnsignedShort() => dicomitem as IDicomItemUSs;
            public IDicomItemSSs AsSignedShort() => dicomitem as IDicomItemSSs;
            public IDicomItemOW AsOtherWord() => dicomitem as IDicomItemOW;
        }

        extension(IDicomItemUSs dicomitem)
        {
            public ushort[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out ushort[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

        extension(IDicomItemUSSSs dicomitem)
        {
            public IDicomItemUSs AsUnsignedShort() => dicomitem as IDicomItemUSs;
            public IDicomItemSSs AsSignedShort() => dicomitem as IDicomItemSSs;
        }

        extension(IDicomItemUT dicomitem)
        {
            public string GetValue() => dicomitem.Value;
            public bool TryGetValue(out string value)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    value = default;
                    return false;
                }
                value = dicomitem.Value;
                return true;
            }
            public string GetValueOrDefault(string defaultValue = default) => dicomitem.TryGetValue(out var dummy) ? dummy : defaultValue;
        }

        extension(IDicomItemUV dicomitem)
        {
            public ulong GetValue() => dicomitem.Value;
            public bool TryGetValue(out ulong value)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    value = default;
                    return false;
                }
                value = dicomitem.Value;
                return true;
            }
            public ulong GetValueOrDefault(ulong defaultValue = default) => dicomitem.TryGetValue(out var dummy) ? dummy : defaultValue;
        }

        extension(IDicomItemUVs dicomitem)
        {
            public ulong[] GetValues() => dicomitem.Values;
            public bool TryGetValues(out ulong[] values)
            {
                if (dicomitem == null || !dicomitem.HasValue)
                {
                    values = default;
                    return false;
                }
                values = dicomitem.Values;
                return true;
            }
        }

    }
}
