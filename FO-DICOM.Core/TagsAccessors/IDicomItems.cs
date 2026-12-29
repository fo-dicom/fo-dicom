// Copyright (c) 2012-2026 fo-dicom contributors.
// Licensed under the Microsoft Public License (MS-PL).
#nullable disable

using System;

namespace FellowOakDicom.TagsAccessors
{
    public interface IDicomItems
    {
        public string StringValue { get; }

        internal bool HasValue { get; }
    }

    public interface IDicomItemAE : IDicomItems
    {
        public string Value { get; }
    }

    public interface IDicomItemAEs : IDicomItems
    {
        public string[] Values { get; }
    }

    public interface IDicomItemAS : IDicomItems
    {
        public string Value { get; }
    }

    public interface IDicomItemASs : IDicomItems
    {
        public string[] Values { get; }
    }

    public interface IDicomItemAT: IDicomItems
    {
        public DicomTag Value { get; }
    }

    public interface IDicomItemATs: IDicomItems
    {
        public DicomTag[] Values { get; }
    }

    public interface IDicomItemCS : IDicomItems
    {
        public string Value { get; }
    }

    public interface IDicomItemCSs : IDicomItems
    {
        public string[] Values { get; }
    }

    public interface IDicomItemDA : IDicomItems
    {
        public DateTime Value { get; }
    }

    public interface IDicomItemDAs : IDicomItems
    {
        public DateTime[] Values { get; }
    }

    public interface IDicomItemDS : IDicomItems
    {
        public decimal Value { get; }
    }

    public interface IDicomItemDSs : IDicomItems
    {
        public decimal[] Values { get; }
    }

    public interface IDicomItemDT : IDicomItems
    {
        public DateTime Value { get; }
    }

    public interface IDicomItemDTs : IDicomItems
    {
        public DateTime[] Values { get; }
    }

    public interface IDicomItemFD : IDicomItems
    {
        public double Value { get; }
    }

    public interface IDicomItemFDs : IDicomItems
    {
        public double[] Values { get; }
    }

    public interface IDicomItemFL : IDicomItems
    {
        public float Value { get; }
    }

    public interface IDicomItemFLs : IDicomItems
    {
        public float[] Values { get; }
    }

    public interface IDicomItemIS : IDicomItems
    {
        public int Value { get; }
    }

    public interface IDicomItemISs : IDicomItems
    {
        public int[] Values { get; }
    }

    public interface IDicomItemLO : IDicomItems
    {
        public string Value { get; }
    }

    public interface IDicomItemLOs : IDicomItems
    {
        public string[] Values { get; }
    }

    public interface IDicomItemLT : IDicomItems
    {
        public string Value { get; }
    }

    public interface IDicomItemOB : IDicomItems
    {
        public byte[] Values { get; }
    }

    public interface IDicomItemOD : IDicomItems
    {
        public double[] Values { get; }
    }

    public interface IDicomItemOF : IDicomItems
    {
        public float[] Values { get; }
    }

    public interface IDicomItemOL : IDicomItems
    {
        public uint[] Values { get; }
    }

    public interface IDicomItemOV : IDicomItems
    {
        public ulong[] Values { get; }
    }

    public interface IDicomItemOW : IDicomItems
    {
        public ushort[] Values { get; }
    }

    public interface IDicomItemOBOW : IDicomItems
    {
        public bool HasOtherByteData { get; }
        public bool HasOtherWordData { get; }

        public byte[] OtherByteValues { get; }
        public ushort[] OtherWordValues { get; }
    }

    public interface IDicomItemPN : IDicomItems
    {
        public PersonName Value { get; }
    }

    public interface IDicomItemPNs : IDicomItems
    {
        public PersonName[] Values { get; }
    }

    public interface IDicomItemSH : IDicomItems
    {
        public string Value { get; }
    }

    public interface IDicomItemSHs : IDicomItems
    {
        public string[] Values { get; }
    }

    public interface IDicomItemSL : IDicomItems
    {
        public int Value { get; }
    }

    public interface IDicomItemSLs : IDicomItems
    {
        public int[] Values { get; }
    }

    public interface IDicomItemSQ : IDicomItems
    {
        public DicomSequence Value { get; }
    }

    public interface IDicomItemSS : IDicomItems
    {
        public short Value { get; }
    }

    public interface IDicomItemSSs : IDicomItems
    {
        public short[] Values { get; }
    }

    public interface IDicomItemST : IDicomItems
    {
        public string Value { get; }
    }

    public interface IDicomItemSTs : IDicomItems
    {
        public string[] Values { get; }
    }

    public interface IDicomItemSV : IDicomItems
    {
        public long Value { get; }
    }

    public interface IDicomItemSVs : IDicomItems
    {
        public long[] Values { get; }
    }

    public interface IDicomItemTM : IDicomItems
    {
        public DateTime Value { get; }
    }

    public interface IDicomItemTMs : IDicomItems
    {
        public DateTime[] Values { get; }
    }

    public interface IDicomItemUC : IDicomItems
    {
        public string Value { get; }
    }

    public interface IDicomItemUCs : IDicomItems
    {
        public string[] Values { get; }
    }

    public interface IDicomItemUI : IDicomItems
    {
        public DicomUID Value { get; }
    }

    public interface IDicomItemUIs : IDicomItems
    {
        public DicomUID[] Values { get; }
    }

    public interface IDicomItemUL : IDicomItems
    {
        public uint Value { get; }
    }

    public interface IDicomItemULs : IDicomItems
    {
        public uint[] Values { get; }
    }

    public interface IDicomItemUN : IDicomItems
    {
    }

    public interface IDicomItemUR : IDicomItems
    {
        public string Value { get; }
    }

    public interface IDicomItemURs : IDicomItems
    {
        public string[] Values { get; }
    }

    public interface IDicomItemUS : IDicomItems
    {
        public ushort Value { get; }
    }

    public interface IDicomItemUSSS : IDicomItems
    {
        public bool HasUnsignedShort { get; }
        public bool HasSignedShort { get; }
        public ushort UnsignedShortValue { get; }
        public short SignedShortValue { get; }
    }

    public interface IDicomItemUSOWs : IDicomItems
    {
        public bool HasUsignedShort { get; }
        public bool HasOtherWord { get; }
        public ushort[] Values { get; }
    }

    public interface IDicomItemUSs : IDicomItems
    {
        public ushort[] Values { get; }
    }

    public interface IDicomItemUSSSs : IDicomItems
    {
        public bool HasUnsignedShort { get; }
        public bool HasSignedShort { get; }
        public ushort[] UnsignedShortValues { get; }
        public short[] SignedShortValues { get; }
    }

    public interface IDicomItemUSSSOWs : IDicomItems
    {
        public bool HasUnsignedShort { get; }
        public bool HasSignedShort { get; }
        public bool HasOtherWord { get; }
        public ushort[] UnsignedShortValues { get; }
        public ushort[] OtherWordValues { get; }
        public short[] SignedShortValues { get; }
    }

    public interface IDicomItemUT : IDicomItems
    {
        public string Value { get; }
    }

    public interface IDicomItemUV : IDicomItems
    {
        public ulong Value { get; }
    }

    public interface IDicomItemUVs : IDicomItems
    {
        public ulong[] Values { get; }
    }

}
