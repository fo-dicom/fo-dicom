// Copyright (c) 2012-2026 fo-dicom contributors.
// Licensed under the Microsoft Public License (MS-PL).
#nullable disable

using FellowOakDicom.Imaging;
using FellowOakDicom.Imaging.Mathematics;
using FellowOakDicom.IO;
using FellowOakDicom.IO.Buffer;
using FellowOakDicom.TagsAccessors;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;

namespace FellowOakDicom
{

    [DebuggerDisplay("Tag: {FellowOakDicom.DicomDictionary.Default[Tag].Name} ({Tag.Group.ToString(\"X\")},{Tag.Element.ToString(\"X\")}), VR: {ValueRepresentation.Code}, VM: {Count}, Value: {Get<string>()}")]
    public abstract class DicomElement : DicomItem, IDicomItems, IEquatable<DicomElement>
    {
        protected DicomElement(DicomTag tag, IByteBuffer data)
            : base(tag)
        {
            Buffer = data;
        }

        /// <summary>Gets the number of values that the DICOM element contains.</summary>
        /// <value>Number of value items</value>
        public abstract int Count { get; }

        public IByteBuffer Buffer { get; protected set; }

        public uint Length => (uint)(Buffer?.Size ?? 0);

        public abstract string GetString();

        public abstract T Get<T>(int item = -1);

        public override void Validate()
        {
            if (Buffer is BulkDataUriByteBuffer bulkbuffer && !bulkbuffer.IsMemory)
            {
                // skip validation in case of BulkDataUriByteBuffer, where the content has not been downloaded
                return;
            }
            ValidateString();
            ValidateVM();
        }

        protected virtual void ValidateVM()
        {
            if (!Tag.IsPrivate
                && (Count > 0))
            {
                var entry = Tag.DictionaryEntry;
                if (Count < entry.ValueMultiplicity.Minimum || Count > entry.ValueMultiplicity.Maximum)
                {
                    throw new DicomValidationException(ToString(), ValueRepresentation, $"Number of items {Count} does not match ValueMultiplicity {entry.ValueMultiplicity}");
                }
            }
        }

        protected virtual void ValidateString() { }

        public abstract bool Equals(DicomElement other);

        string IDicomItems.StringValue => GetString();

        bool IDicomItems.HasValue => Count > 0;
    }

    /// <summary>
    /// Base class for a DICOM string element.
    /// </summary>
    /// <seealso cref="DicomPersonName"/>
    public abstract class DicomStringElement : DicomElement
    {

        #region FIELDS

        private string _value;

        private readonly Encoding[] _bufferEncodings;
        private Encoding[] _targetEncodings;

        #endregion

        #region Constructors

        protected DicomStringElement(DicomTag tag, string value)
            : base(tag, EmptyBuffer.Value)
        {
            _value = value ?? string.Empty;
            if (!string.IsNullOrEmpty(_value))
            {
                Buffer = new LazyByteBuffer(StringToBytes);
            }
        }

        protected DicomStringElement(DicomTag tag, Encoding[] encodings, IByteBuffer buffer)
            : base(tag, buffer)
        {
            _bufferEncodings = encodings ?? DicomEncoding.DefaultArray;
            TargetEncodings = _bufferEncodings;
        }

        #endregion

        #region Public Properties

        public Encoding[] TargetEncodings
        {
            get => ValueRepresentation.IsStringEncoded ? _targetEncodings : DicomEncoding.DefaultArray;
            set
            {
                if (ValueRepresentation.IsStringEncoded)
                {
                    if (!(Buffer is LazyByteBuffer) && (Buffer != EmptyBuffer.Value) &&
                        !value.SequenceEqual(_bufferEncodings))
                    {
                        _value = StringValue;
                        Buffer = new LazyByteBuffer(StringToBytes);
                    }

                    _targetEncodings = value;
                }
            }
        }

        public Encoding TargetEncoding
        {
            get => _targetEncodings?.FirstOrDefault() ?? DicomEncoding.Default;
            set => TargetEncodings = new[] { value };
        }

        /// <summary>Gets the number of values that the DICOM element contains.</summary>
        /// <value>Number of value items.</value>
        public override int Count => 1;

        internal string StringValue
        {
            get
            {
                if (_value == null && Buffer != null)
                {
                    _value = Buffer == EmptyBuffer.Value
                        ? string.Empty
                        : DicomEncoding.DecodeBytes(Buffer, _bufferEncodings, ValueRepresentation == DicomVR.PN)
                                .TrimEnd((char)ValueRepresentation.PaddingValue);
                }
                return _value;
            }
        }

        #endregion

        #region Public Methods

        public override string GetString() => StringValue;

        public override T Get<T>(int item = -1)
        {
            if (typeof(T) == typeof(string) || typeof(T) == typeof(object))
            {
                return (T)((object)StringValue);
            }

            if (typeof(T) == typeof(string[]) || typeof(T) == typeof(object[]))
            {
                return (T)(object)(new string[] { StringValue });
            }

            if (typeof(T) == typeof(DicomUID)) return (T)(object)DicomUID.Parse(StringValue);
            if (typeof(T) == typeof(PhotometricInterpretation)) return (T)(object)PhotometricInterpretation.Parse(StringValue);
            if (typeof(T) == typeof(DicomTransferSyntax)) return (T)(object)DicomTransferSyntax.Parse(StringValue);

            if (typeof(T).GetTypeInfo().IsEnum)
            {
                return (T)Enum.Parse(typeof(T), StringValue.Replace("\0", string.Empty), true);
            }

            throw new InvalidCastException($"Unable to convert DICOM {ValueRepresentation.Code} value to '{typeof(T).Name}'");
        }

        #endregion

        private byte[] StringToBytes()
        {
            if (_value is null)
            {
                return Array.Empty<byte>();
            }

            // the target encoding shall only be used for encoded strings;
            // other strings must be encoded with the default encoding (ASCII)
            var bytes = ValueRepresentation.IsStringEncoded
                ? DicomEncoding.EncodeString(_value, TargetEncodings, ValueRepresentation == DicomVR.PN)
                : DicomEncoding.Default.GetBytes(_value);
            if (bytes.Length.IsOdd())
            {
                Array.Resize(ref bytes, bytes.Length + 1);
                bytes[bytes.Length - 1] = ValueRepresentation.PaddingValue;
            }

            return bytes;
        }

        protected override void ValidateString() => ValueRepresentation?.ValidateString(StringValue);

        public override bool Equals(DicomElement other)
        {
            if (other is DicomStringElement otherStringElement)
            {
                return this.StringValue == otherStringElement.StringValue;
            }
            return false;
        }
    }

    public abstract class DicomMultiStringElement : DicomStringElement
    {

        #region FIELDS

        private int _count = -1;
        private string[] _values;

        #endregion

        #region Constructors

        protected DicomMultiStringElement(DicomTag tag, params string[] values)
            : base(tag, string.Join("\\", values))
        {
        }

        protected DicomMultiStringElement(DicomTag tag, Encoding[] encodings, IByteBuffer buffer)
            : base(tag, encodings, buffer)
        {
        }

        #endregion

        #region Public Properties

        public override int Count
        {
            get
            {
                EnsureSplitValues();
                return _count;
            }
        }

        public string[] StringValues
        {
            get
            {
                EnsureSplitValues();
                return _values;
            }
        }

        #endregion

        #region Private Methods

        private void EnsureSplitValues()
        {
            if (_values == null || _count == -1)
            {
                _values = string.IsNullOrEmpty(StringValue)
                    ? Array.Empty<string>()
                    : StringValue.Split('\\');
                _count = _values.Length;
            }
        }

        #endregion

        #region Public Methods

        protected override void ValidateString()
        {
            EnsureSplitValues();
            foreach (var v in _values)
            {
                ValueRepresentation.ValidateString(v);
            }
        }

        public override T Get<T>(int item = -1)
        {
            EnsureSplitValues();

            if (typeof(T) == typeof(string) || typeof(T) == typeof(object))
            {
                if (item == -1) return (T)((object)StringValue);

                if (item < 0 || item >= Count) throw new ArgumentOutOfRangeException(nameof(item), "Index is outside the range of available value items");

                return (T)((object)_values[item]);
            }

            if (typeof(T) == typeof(string[]) || typeof(T) == typeof(object[]))
            {
                return (T)(object)_values;
            }

            if (item == -1)
            {
                item = 0;
            }

            if (item < 0 || item >= Count)
            {
                throw new ArgumentOutOfRangeException(nameof(item), "Index is outside the range of available value items");
            }

            if (typeof(T) == typeof(DicomUID)) return (T)(object)DicomUID.Parse(_values[item]);
            if (typeof(T) == typeof(PhotometricInterpretation)) return (T)(object)PhotometricInterpretation.Parse(_values[item]);
            if (typeof(T) == typeof(DicomTransferSyntax)) return (T)(object)DicomTransferSyntax.Parse(_values[item]);

            var t = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
            if (t.GetTypeInfo().IsEnum)
            {
                return (T)Enum.Parse(t, _values[item].Replace("\0", string.Empty), true);
            }

            throw new InvalidCastException($"Unable to convert DICOM {ValueRepresentation.Code} value to '{typeof(T).Name}'");
        }

        public override bool Equals(DicomElement other)
        {
            if (other is DicomMultiStringElement otherMultiString)
            {
                return otherMultiString.Count == this.Count && otherMultiString.StringValue == this.StringValue;
            }
            return false;
        }

        #endregion

    }

    public abstract class DicomDateElement : DicomMultiStringElement
    {
        #region FIELDS

        private static readonly CultureInfo _dicomDateElementFormat = CultureInfo.InvariantCulture;

        private const DateTimeStyles _dicomDateElementStyle = DateTimeStyles.NoCurrentDateDefault;

        private DateTime[] _values;

        #endregion

        #region CONSTRUCTORS

        /// <summary>
        /// Initializes a <see cref="DicomDateElement"/> instance.
        /// </summary>
        /// <param name="tag">DICOM tag.</param>
        /// <param name="dateFormats">Supported date/time formats.</param>
        /// <param name="values">Values.</param>
        protected DicomDateElement(DicomTag tag, string[] dateFormats, params DateTime[] values)
            : base(tag, values.Select(x => x.ToString(dateFormats[0]).Replace(":", string.Empty)).ToArray())
        {
            DateFormats = dateFormats;
        }

        /// <summary>
        /// Initializes a <see cref="DicomDateElement"/> instance.
        /// </summary>
        /// <param name="tag">DICOM tag.</param>
        /// <param name="dateFormats">Supported date/time formats.</param>
        /// <param name="range">Date/time range.</param>
        protected DicomDateElement(DicomTag tag, string[] dateFormats, DicomDateRange range)
            : base(tag, range.ToString(dateFormats[0]).Replace(":", string.Empty))
        {
            DateFormats = dateFormats;
        }

        /// <summary>
        /// Initializes a <see cref="DicomDateElement"/> instance.
        /// </summary>
        /// <param name="tag">DICOM tag.</param>
        /// <param name="dateFormats">Supported date/time formats.</param>
        /// <param name="values">Values.</param>
        protected DicomDateElement(DicomTag tag, string[] dateFormats, params string[] values)
            : base(tag, string.Join("\\", values))
        {
            DateFormats = dateFormats;
        }

        /// <summary>
        /// Initializes a <see cref="DicomDateElement"/> instance.
        /// </summary>
        /// <param name="tag">DICOM tag.</param>
        /// <param name="dateFormats">Supported date/time formats.</param>
        /// <param name="buffer">Byte buffer from which to read values.</param>
        protected DicomDateElement(DicomTag tag, string[] dateFormats, IByteBuffer buffer)
            : base(tag, null, buffer)
        {
            DateFormats = dateFormats;
        }

        #endregion

        #region PROPERTIES

        /// <summary>
        /// Supported date formats.
        /// </summary>
        protected string[] DateFormats { get; }

        public DateTime[] DateValues
        {
            get
            {
                EnsureParsedValues();
                return _values;
            }
        }

        #endregion

        #region METHODS

        /// <summary>
        /// Get element value(s).
        /// </summary>
        /// <typeparam name="T">Return value type.</typeparam>
        /// <param name="item">Item index, if applicable.</param>
        /// <returns>Value(s) of type <typeparamref name="T"/>, at position <paramref name="item"/> if applicable.</returns>
        public override T Get<T>(int item = -1)
        {
            // no need to parse DateTime values if returning string(s)
            if (typeof(T) == typeof(string) || typeof(T) == typeof(string[])) return base.Get<T>(item);

            if (typeof(T) == typeof(DicomDateRange))
            {
                string[] vals = base.Get<string>(item).Split('-');
                var range = new DicomDateRange();
                if (vals.Length >= 2)
                {
                    if (!string.IsNullOrEmpty(vals[0]))
                        range.Minimum = ParseString(vals[0]);
                    if (!string.IsNullOrEmpty(vals[1]))
                        range.Maximum = ParseString(vals[1]);
                }
                else if (vals.Length == 1)
                {
                    range.Minimum = ParseString(vals[0]);
                    range.Maximum = range.Minimum.AddDays(1).AddMilliseconds(-1);
                }
                return (T)(object)range;
            }

            EnsureParsedValues();

            if (typeof(T) == typeof(DateTime) || typeof(T) == typeof(object))
            {
                if (item == -1) return (T)((object)_values[0]);

                if (item < 0 || item >= Count) throw new ArgumentOutOfRangeException(nameof(item), "Index is outside the range of available value items");

                return (T)((object)_values[item]);
            }

            if (typeof(T) == typeof(DateTime[]) || typeof(T) == typeof(object[]))
            {
                return (T)(object)_values;
            }

            return base.Get<T>(item);
        }

        private void EnsureParsedValues()
        {
            if (_values == null)
            {
                string[] vals = base.StringValues;
                if (vals.Length == 1 && string.IsNullOrEmpty(vals[0]))
                {
                    _values = [];
                }
                else
                {
                    _values = [.. vals.Select(val => ParseString(val))];
                }
            }
        }

        #endregion

        private DateTime ParseString(string value)
            => DateTime.ParseExact(
                            value,
                            DateFormats,
                            _dicomDateElementFormat,
                            _dicomDateElementStyle);
    }

    public abstract class DicomValueElement<Tv> : DicomElement
        where Tv : struct
    {

        private Tv[] _values = null;

        #region Constructors

        protected DicomValueElement(DicomTag tag, params Tv[] values)
            : this(tag, ByteConverter.ToByteBuffer<Tv>(values))
        {
        }

        protected DicomValueElement(DicomTag tag, IByteBuffer data)
            : base(tag, data)
        {
        }

        #endregion

        #region Public Properties

        public override int Count => (int)Buffer.Size / ValueRepresentation.UnitSize;

        // TODO: return ReadOnlyCollection instead of array, because this values have to be unmutable
        public Tv[] Values
        {
            get
            {
                EnsureParesValues();
                return _values;
            }
        }

        #endregion

        #region Public Members

        public override string GetString()
            => string.Join("\\", Values.Select(v => v.ToString()));

        public override T Get<T>(int item = -1)
        {
            if (item == -1) item = 0;

            if (typeof(T) == typeof(object))
            {
                if (item < 0 || item >= Count) throw new ArgumentOutOfRangeException(nameof(item), "Index is outside the range of available value items");

                return (T)(object)ByteConverter.Get<Tv>(Buffer, item);
            }

            if (typeof(T) == typeof(object[]))
            {
                EnsureParesValues();
                return (T)(object)_values.Cast<object>().ToArray();
            }

            if (typeof(T) == typeof(Tv))
            {
                if (item < 0 || item >= Count) throw new ArgumentOutOfRangeException(nameof(item), "Index is outside the range of available value items");

                return ByteConverter.Get<T>(Buffer, item);
            }

            if (typeof(T) == typeof(Tv[]))
            {
                // Is there a way to avoid this cast?
                EnsureParesValues();
                return (T)(object)_values;
            }

            if (typeof(T) == typeof(string))
            {
                if (item < 0 || item >= Count)
                {
                    throw new ArgumentOutOfRangeException(nameof(item), "Index is outside the range of available value items");
                }

                return (T)(object)ByteConverter.Get<Tv>(Buffer, item).ToString();
            }

            if (typeof(T) == typeof(string[]))
            {
                EnsureParesValues();
                return (T)(object)_values.Select(x => x.ToString()).ToArray();
            }

            if (typeof(T).GetTypeInfo().IsValueType)
            {
                if (item < 0 || item >= Count)
                {
                    throw new ArgumentOutOfRangeException(nameof(item), "Index is outside the range of available value items");
                }

                // If nullable, need to apply conversions on underlying type (#212)
                var t = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);

                if (t.GetTypeInfo().IsEnum)
                {
                    var s = ByteConverter.Get<Tv>(Buffer, item).ToString();
                    return (T)Enum.Parse(t, s.Replace("\0", string.Empty), true);
                }

                return (T)Convert.ChangeType(ByteConverter.Get<Tv>(Buffer, item), t);
            }

            throw new InvalidCastException($"Unable to convert DICOM {ValueRepresentation.Code} value to '{typeof(T).Name}'");
        }

        public override bool Equals(DicomElement other)
        {
            if (other is DicomValueElement<Tv> otherValue)
            {
                return this.Buffer.Data.SequenceEqual(otherValue.Buffer.Data);
            }
            return false;
        }

        #endregion

        private void EnsureParesValues()
        {
            if (_values == null)
            {
                _values = ByteConverter.ToArray<Tv>(Buffer);
            }
        }

    }

    /// <summary>Application Entity (AE)</summary>
    public class DicomApplicationEntity : DicomMultiStringElement, IDicomItemAE, IDicomItemAEs
    {
        #region Public Constructors

        public DicomApplicationEntity(DicomTag tag, params string[] values)
            : base(tag, values)
        {
        }

        public DicomApplicationEntity(DicomTag tag, IByteBuffer data)
            : base(tag, null, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.AE;

        #endregion

        #region IDicomItems

        string IDicomItemAE.Value => StringValue;
        string[] IDicomItemAEs.Values => StringValues;

        #endregion
    }

    /// <summary>Age String (AS)</summary>
    public class DicomAgeString : DicomMultiStringElement, IDicomItemAS, IDicomItemASs
    {

        #region Public Constructors

        public DicomAgeString(DicomTag tag, params string[] values)
            : base(tag, values)
        {
        }

        public DicomAgeString(DicomTag tag, IByteBuffer data)
            : base(tag, null, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.AS;

        #endregion

        #region IDicomItems

        string IDicomItemAS.Value => StringValue;
        string[] IDicomItemASs.Values => StringValues;

        #endregion
    }

    /// <summary>Attribute Tag (AT)</summary>
    public class DicomAttributeTag : DicomElement, IDicomItemAT, IDicomItemATs
    {
        #region FIELDS

        private DicomTag[] _values;

        #endregion

        #region Public Constructors

        public DicomAttributeTag(DicomTag tag, params DicomTag[] values)
            : base(tag, EmptyBuffer.Value)
        {
            Values = values;
        }

        public DicomAttributeTag(DicomTag tag, IByteBuffer data)
            : base(tag, data)
        {
        }

        #endregion

        #region Public Properties

        public override int Count => (int)Buffer.Size / 4;

        public override DicomVR ValueRepresentation => DicomVR.AT;

        public DicomTag[] Values
        {
            get
            {
                if (_values == null)
                {
                    var values = new List<DicomTag>();
                    var parts = ByteConverter.ToArray<ushort>(Buffer);
                    for (int i = 0; i < parts.Length; i += 2)
                    {
                        var group = parts[i + 0];
                        var element = parts[i + 1];
                        values.Add(DicomTagsIndex.LookupOrCreate(group, element) ?? new DicomTag(group, element));
                    }
                    _values = [.. values];
                }
                return _values;
            }
            private set
            {
                _values = value;
                int length = _values.Length * 4;
                byte[] buffer = new byte[length];
                for (int i = 0; i < _values.Length; i++)
                {
                    var bytes = BitConverter.GetBytes(_values[i].Group);
                    Array.Copy(bytes, 0, buffer, i * 4, 2);
                    bytes = BitConverter.GetBytes(_values[i].Element);
                    Array.Copy(bytes, 0, buffer, i * 4 + 2, 2);
                }
                Buffer = new MemoryByteBuffer(buffer);
            }
        }

        #endregion

        #region Public Members

        public override string GetString()
            => string.Join("\\", Values.Select(x => x.ToString()));

        public override T Get<T>(int item = -1)
        {
            if (item == -1) item = 0;
            var tags = Values.ToArray();

            if (typeof(T) == typeof(DicomTag)) return (T)(object)tags[item];

            if (typeof(T) == typeof(DicomTag[])) return (T)(object)tags;

            if (typeof(T) == typeof(string)) return (T)(object)tags[item].ToString();

            if (typeof(T) == typeof(string[])) return (T)(object)tags.Select(x => x.ToString()).ToArray();

            throw new InvalidCastException(
                $"Unable to convert DICOM {ValueRepresentation.Code} value to '{typeof(T).Name}'");
        }

        public override bool Equals(DicomElement other)
        {
            if (other is DicomAttributeTag otherAttribute)
            {
                return (this.Values == null && otherAttribute.Values == null)
                    || (this.Values != null && otherAttribute.Values != null &&
                        this.Values.SequenceEqual(otherAttribute.Values));
            }
            return false;
        }

        #endregion

        #region IDicomItems

        DicomTag IDicomItemAT.Value => Values[0];
        DicomTag[] IDicomItemATs.Values => Values;

        #endregion

    }

    /// <summary>Code String (CS)</summary>
    public class DicomCodeString : DicomMultiStringElement, IDicomItemCS, IDicomItemCSs
    {
        #region Public Constructors

        public DicomCodeString(DicomTag tag, params string[] values)
            : base(tag, values)
        {
        }

        public DicomCodeString(DicomTag tag, IByteBuffer data)
            : base(tag, null, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.CS;

        #endregion

        #region IDicomItems

        string IDicomItemCS.Value => StringValue;
        string[] IDicomItemCSs.Values => StringValues;

        #endregion

    }

    /// <summary>Date (DA)</summary>
    public class DicomDate : DicomDateElement, IDicomItemDA, IDicomItemDAs
    {

        #region FIELDS

        private static string[] _formats;

        #endregion

        #region Public Constructors

        public DicomDate(DicomTag tag, params DateTime[] values)
            : base(tag, PrivateDateFormats, values)
        {
        }

        public DicomDate(DicomTag tag, DicomDateRange range)
            : base(tag, PrivateDateFormats, range)
        {
        }

        public DicomDate(DicomTag tag, params string[] values)
            : base(tag, PrivateDateFormats, values)
        {
        }

        public DicomDate(DicomTag tag, IByteBuffer data)
            : base(tag, PrivateDateFormats, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.DA;

        private static string[] PrivateDateFormats
        {
            get
            {
                _formats ??=
                [
                    "yyyyMMdd",
                    "yyyy.MM.dd",
                    "yyyy/MM/dd",
                    "yyyy",
                    "yyyyMM",
                    "yyyy.MM"
                ];
                return _formats;
            }
        }

        #endregion

        #region IDicomItems

        DateTime IDicomItemDA.Value => DateValues[0];
        DateTime[] IDicomItemDAs.Values => DateValues;

        #endregion
    }

    /// <summary>Decimal String (DS)</summary>
    public class DicomDecimalString : DicomMultiStringElement, IDicomItemDS, IDicomItemDSs
    {

        #region FIELDS

        private decimal[] _values;

        #endregion

        #region Public Constructors

        public DicomDecimalString(DicomTag tag, params decimal[] values)
            : base(tag, values.Select(x => ToDecimalString(x)).ToArray())
        {
        }

        public DicomDecimalString(DicomTag tag, params string[] values)
            : base(tag, values)
        {
        }

        public DicomDecimalString(DicomTag tag, IByteBuffer data)
            : base(tag, null, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.DS;

        public decimal[] Values
        {
            get
            {
                EnsureParsedValues();
                return _values;
            }
        }

        #endregion

        #region Public Members

        public override T Get<T>(int item = -1)
        {
            // no need to parse values if returning string(s)
            if (typeof(T) == typeof(string) || typeof(T) == typeof(string[])) return base.Get<T>(item);

            EnsureParsedValues();

            if (typeof(T).GetTypeInfo().IsArray)
            {
                var t = typeof(T).GetElementType();

                if (t == typeof(decimal)) return (T)(object)_values;

                var tu = Nullable.GetUnderlyingType(t) ?? t;
                var tmp = _values.Select(x => Convert.ChangeType(x, tu));

                if (t == typeof(object)) return (T)(object)tmp.ToArray();
                if (t == typeof(double)) return (T)(object)tmp.Cast<double>().ToArray();
                if (t == typeof(float)) return (T)(object)tmp.Cast<float>().ToArray();
                if (t == typeof(long)) return (T)(object)tmp.Cast<long>().ToArray();
                if (t == typeof(int)) return (T)(object)tmp.Cast<int>().ToArray();
                if (t == typeof(short)) return (T)(object)tmp.Cast<short>().ToArray();
                if (t == typeof(decimal?)) return (T)(object)tmp.Cast<decimal?>().ToArray();
                if (t == typeof(double?)) return (T)(object)tmp.Cast<double?>().ToArray();
                if (t == typeof(float?)) return (T)(object)tmp.Cast<float?>().ToArray();
                if (t == typeof(long?)) return (T)(object)tmp.Cast<long?>().ToArray();
                if (t == typeof(int?)) return (T)(object)tmp.Cast<int?>().ToArray();
                if (t == typeof(short?)) return (T)(object)tmp.Cast<short?>().ToArray();
            }
            else if (typeof(T).GetTypeInfo().IsValueType || typeof(T) == typeof(object))
            {
                if (item == -1) item = 0;
                if (item < 0 || item >= Count) throw new ArgumentOutOfRangeException(nameof(item), "Index is outside the range of available value items");

                // If nullable, need to apply conversions on underlying type (#212)
                var t = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);

                return (T)Convert.ChangeType(_values[item], t);
            }

            return base.Get<T>(item);
        }

        private void EnsureParsedValues()
        {
            if (_values == null)
            {
                var parts = base.Get<string[]>();
                var parsed = new decimal[parts.Length];
                for (var i = 0; i < parts.Length; i++)
                {
                    var s = parts[i];
                    // #1296 some invalid files have "," as decimal separator. because a comma is no valid character in DS, this cannot be misinterpretated and it is obvious to replace it by "."
                    parsed[i] = s.IndexOf(',') < 0
                        ? decimal.Parse(s.AsSpan(), NumberStyles.Any, CultureInfo.InvariantCulture)
                        : decimal.Parse(s.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture);
                }
                _values = parsed;
            }
        }

        public static string ToDecimalString(decimal value)
        {
            var valueString = value.ToString(CultureInfo.InvariantCulture);
            if (valueString.Length > 16)
            {
                valueString = value.ToString("G10", CultureInfo.InvariantCulture);
            }
            return valueString;
        }

        #endregion

        #region IDicomItems

        decimal IDicomItemDS.Value => Values[0];
        decimal[] IDicomItemDSs.Values => Values;

        #endregion
    }

    /// <summary>Date Time (DT)</summary>
    public class DicomDateTime : DicomDateElement, IDicomItemDT, IDicomItemDTs
    {
        #region Public Constructors

        public DicomDateTime(DicomTag tag, params DateTime[] values)
            : base(tag, PrivateDateFormats, values.Select(x => FormatToString(x)).ToArray())
        {
        }

        public DicomDateTime(DicomTag tag, DicomDateRange range)
            : base(tag, PrivateDateFormats, FormatRangeToString(range))
        {
        }

        public DicomDateTime(DicomTag tag, params string[] values)
            : base(tag, PrivateDateFormats, values)
        {
        }

        public DicomDateTime(DicomTag tag, IByteBuffer data)
            : base(tag, PrivateDateFormats, data)
        {
        }

        #endregion

        #region Private Methods

        private static string FormatToString(DateTime value) =>
            value.Millisecond > 0
                ? value.ToString(_formatWithFraction).Replace(":", string.Empty).TrimEnd('0')
                : value.ToString(_formatWithoutFraction).Replace(":", string.Empty);

        private static string FormatRangeToString(DicomDateRange range) =>
            range.Minimum.Millisecond > 0 || range.Maximum.Millisecond > 0
                ? range.ToString(_formatWithFraction).Replace(":", string.Empty)
                : range.ToString(_formatWithoutFraction).Replace(":", string.Empty);

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.DT;

        private static readonly string _formatWithFraction = "yyyyMMddHHmmss.ffffff";
        private static readonly string _formatWithoutFraction = "yyyyMMddHHmmss";

        private static string[] _formats;

        private static string[] PrivateDateFormats
        {
            get
            {
                _formats ??= new[]
                {
                    "yyyyMMddHHmmss",
                    "yyyyMMddHHmmsszzz",
                    "yyyyMMddHHmmsszz",
                    "yyyyMMddHHmmssz",
                    "yyyyMMddHHmmss.ffffff",
                    "yyyyMMddHHmmss.fffff",
                    "yyyyMMddHHmmss.ffff",
                    "yyyyMMddHHmmss.fff",
                    "yyyyMMddHHmmss.ff",
                    "yyyyMMddHHmmss.f",
                    "yyyyMMddHHmm",
                    "yyyyMMddHH",
                    "yyyyMMdd",
                    "yyyyMM",
                    "yyyy",
                    "yyyyMMddHHmmss.ffffffzzz",
                    "yyyyMMddHHmmss.fffffzzz",
                    "yyyyMMddHHmmss.ffffzzz",
                    "yyyyMMddHHmmss.fffzzz",
                    "yyyyMMddHHmmss.ffzzz",
                    "yyyyMMddHHmmss.fzzz",
                    "yyyyMMddHHmmzzz",
                    "yyyyMMddHHzzz",
                    "yyyy.MM.dd",
                    "yyyy/MM/dd"
                };
                return _formats;
            }
        }

        #endregion

        #region IDicomItems

        DateTime IDicomItemDT.Value => DateValues[0];
        DateTime[] IDicomItemDTs.Values => DateValues;

        #endregion
    }

    /// <summary>Floating Point Double (FD)</summary>
    public class DicomFloatingPointDouble : DicomValueElement<double>, IDicomItemFD, IDicomItemFDs
    {
        #region Public Constructors

        public DicomFloatingPointDouble(DicomTag tag, params double[] values)
            : base(tag, values)
        {
        }

        public DicomFloatingPointDouble(DicomTag tag, IByteBuffer data)
            : base(tag, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.FD;

        #endregion

        #region IDicomItems

        double IDicomItemFD.Value => Values[0];
        double[] IDicomItemFDs.Values => Values;

        #endregion
    }

    /// <summary>Floating Point Single (FL)</summary>
    public class DicomFloatingPointSingle : DicomValueElement<float>, IDicomItemFL, IDicomItemFLs
    {
        #region Public Constructors

        public DicomFloatingPointSingle(DicomTag tag, params float[] values)
            : base(tag, values)
        {
        }

        public DicomFloatingPointSingle(DicomTag tag, IByteBuffer data)
            : base(tag, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.FL;

        #endregion

        #region IDicomItems

        float IDicomItemFL.Value => Values[0];
        float[] IDicomItemFLs.Values => Values;

        #endregion
    }

    /// <summary>Integer String (IS)</summary>
    public class DicomIntegerString : DicomMultiStringElement, IDicomItemIS, IDicomItemISs
    {
        #region Public Constructors

        public DicomIntegerString(DicomTag tag, params int[] values)
            : base(tag, values.Select(x => x.ToString(CultureInfo.InvariantCulture)).ToArray())
        {
        }

        public DicomIntegerString(DicomTag tag, params string[] values)
            : base(tag, values)
        {
        }

        public DicomIntegerString(DicomTag tag, IByteBuffer data)
            : base(tag, null, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.IS;

        #endregion

        #region Public Members

        private int[] _values;

        public int[] Values
        {
            get
            {
                EnsureParsedValues();
                return _values;
            }
        }

        public override T Get<T>(int item = -1)
        {
            // no need to parse values if returning string(s)
            if (typeof(T) == typeof(string) || typeof(T) == typeof(string[])) return base.Get<T>(item);

            // Normalize item argument if necessary (#231)
            if (item == -1)
            {
                item = 0;
            }

            EnsureParsedValues();

            if (typeof(T) == typeof(int) || typeof(T) == typeof(object))
            {
                return (T)(object)_values[item];
            }

            if (typeof(T).GetTypeInfo().IsArray)
            {
                var t = typeof(T).GetElementType();

                if (t == typeof(int)) return (T)(object)_values;

                var tu = Nullable.GetUnderlyingType(t) ?? t;
                var tmp = _values.Select(x => Convert.ChangeType(x, tu));

                if (t == typeof(object)) return (T)(object)tmp.ToArray();
                if (t == typeof(decimal)) return (T)(object)tmp.Cast<decimal>().ToArray();
                if (t == typeof(double)) return (T)(object)tmp.Cast<double>().ToArray();
                if (t == typeof(float)) return (T)(object)tmp.Cast<float>().ToArray();
                if (t == typeof(long)) return (T)(object)tmp.Cast<long>().ToArray();
                if (t == typeof(int)) return (T)(object)tmp.Cast<int>().ToArray();
                if (t == typeof(short)) return (T)(object)tmp.Cast<short>().ToArray();
                if (t == typeof(byte)) return (T)(object)tmp.Cast<byte>().ToArray();
                if (t == typeof(ulong)) return (T)(object)tmp.Cast<ulong>().ToArray();
                if (t == typeof(uint)) return (T)(object)tmp.Cast<uint>().ToArray();
                if (t == typeof(ushort)) return (T)(object)tmp.Cast<ushort>().ToArray();
                if (t == typeof(decimal?)) return (T)(object)tmp.Cast<decimal?>().ToArray();
                if (t == typeof(double?)) return (T)(object)tmp.Cast<double?>().ToArray();
                if (t == typeof(float?)) return (T)(object)tmp.Cast<float?>().ToArray();
                if (t == typeof(long?)) return (T)(object)tmp.Cast<long?>().ToArray();
                if (t == typeof(int?)) return (T)(object)tmp.Cast<int?>().ToArray();
                if (t == typeof(short?)) return (T)(object)tmp.Cast<short?>().ToArray();
                if (t == typeof(byte?)) return (T)(object)tmp.Cast<byte?>().ToArray();
                if (t == typeof(ulong?)) return (T)(object)tmp.Cast<ulong?>().ToArray();
                if (t == typeof(uint?)) return (T)(object)tmp.Cast<uint?>().ToArray();
                if (t == typeof(ushort?)) return (T)(object)tmp.Cast<ushort?>().ToArray();
            }
            else if (typeof(T).GetTypeInfo().IsValueType)
            {
                if (item < 0 || item >= Count) throw new ArgumentOutOfRangeException(nameof(item), "Index is outside the range of available value items");

                // If nullable, need to apply conversions on underlying type (#212)
                var t = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);

                if (t.GetTypeInfo().IsEnum)
                {
                    return (T)Enum.ToObject(t, _values[item]);
                }

                return (T)Convert.ChangeType(_values[item], t);
            }

            return base.Get<T>(item);
        }


        private void EnsureParsedValues()
        {
            if (_values == null)
            {
                var parts = base.StringValues;
                var parsed = new int[parts.Length];
                for (var i = 0; i < parts.Length; i++)
                {
                    parsed[i] = int.Parse(parts[i].AsSpan(), NumberStyles.Integer | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);
                }
                _values = parsed;
            }
        }
        #endregion

        #region IDicomItems

        int IDicomItemIS.Value => Values[0];
        int[] IDicomItemISs.Values => Values;

        #endregion
    }

    /// <summary>Long String (LO)</summary>
    public class DicomLongString : DicomMultiStringElement, IDicomItemLO, IDicomItemLOs
    {
        #region Public Constructors

        public DicomLongString(DicomTag tag, params string[] values)
            : base(tag, values)
        {
        }

        public DicomLongString(DicomTag tag, Encoding[] encoding, IByteBuffer data)
            : base(tag, encoding, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.LO;

        #endregion

        #region IDicomItems

        string IDicomItemLO.Value => StringValue;
        string[] IDicomItemLOs.Values => StringValues;

        #endregion
    }

    /// <summary>Long Text (LT)</summary>
    public class DicomLongText : DicomStringElement, IDicomItemLT
    {
        #region Public Constructors

        public DicomLongText(DicomTag tag, string value)
            : base(tag, value)
        {
        }

        public DicomLongText(DicomTag tag, Encoding[] encodings, IByteBuffer data)
            : base(tag, encodings, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.LT;

        #endregion

        #region IDicomItems

        string IDicomItemLT.Value => StringValue;

        #endregion
    }

    /// <summary>Other Byte (OB)</summary>
    public class DicomOtherByte : DicomValueElement<byte>, IDicomItemOB, IDicomItemOBOW
    {
        #region Public Constructors

        public DicomOtherByte(DicomTag tag, params byte[] values)
            : base(tag, values)
        {
        }

        public DicomOtherByte(DicomTag tag, IByteBuffer data)
            : base(tag, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.OB;

        #endregion

        #region Public Methods

        public override T Get<T>(int item = -1)
        {
            if (!typeof(T).IsArray && item == -1) item = 0;

            if (typeof(T) == typeof(short)) return (T)(object)ByteConverter.Get<short>(Buffer, item);

            if (typeof(T) == typeof(short[])) return (T)(object)ByteConverter.ToArray<short>(Buffer);

            if (typeof(T) == typeof(ushort)) return (T)(object)ByteConverter.Get<ushort>(Buffer, item);

            if (typeof(T) == typeof(ushort[])) return (T)(object)ByteConverter.ToArray<ushort>(Buffer);

            if (typeof(T) == typeof(int)) return (T)(object)ByteConverter.Get<int>(Buffer, item);

            if (typeof(T) == typeof(int[])) return (T)(object)ByteConverter.ToArray<int>(Buffer);

            if (typeof(T) == typeof(uint)) return (T)(object)ByteConverter.Get<uint>(Buffer, item);

            if (typeof(T) == typeof(uint[])) return (T)(object)ByteConverter.ToArray<uint>(Buffer);

            if (typeof(T) == typeof(float)) return (T)(object)ByteConverter.Get<float>(Buffer, item);

            if (typeof(T) == typeof(float[])) return (T)(object)ByteConverter.ToArray<float>(Buffer);

            if (typeof(T) == typeof(double)) return (T)(object)ByteConverter.Get<double>(Buffer, item);

            if (typeof(T) == typeof(double[])) return (T)(object)ByteConverter.ToArray<double>(Buffer);

            return base.Get<T>(item);
        }


        public override bool Equals(DicomElement other)
        {
            if (other is DicomOtherByte otherByte)
            {
                return this.Count == otherByte.Count;
            }
            return false;
        }

        #endregion

        protected override void ValidateVM()
        {
            // do not check length of items
        }

        #region IDicomItems

        byte[] IDicomItemOB.Values => Values;
        bool IDicomItemOBOW.HasOtherByteData => true;
        bool IDicomItemOBOW.HasOtherWordData => false;
        byte[] IDicomItemOBOW.OtherByteValues => Values;
        ushort[] IDicomItemOBOW.OtherWordValues => null;


        #endregion
    }

    /// <summary>Other Word (OW)</summary>
    public class DicomOtherWord : DicomValueElement<ushort>, IDicomItemOW, IDicomItemOBOW, IDicomItemUSOWs, IDicomItemUSSSOWs
    {
        #region Public Constructors

        public DicomOtherWord(DicomTag tag, params ushort[] values)
            : base(tag, values)
        {
        }

        public DicomOtherWord(DicomTag tag, IByteBuffer data)
            : base(tag, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.OW;

        public override bool Equals(DicomElement other)
        {
            if (other is DicomOtherWord otherByte)
            {
                return this.Count == otherByte.Count;
            }
            return false;
        }

        #endregion

        protected override void ValidateVM()
        {
            // do not check length of items
        }

        #region IDicomItems

        ushort[] IDicomItemOW.Values => Values;
        bool IDicomItemOBOW.HasOtherByteData => false;
        bool IDicomItemOBOW.HasOtherWordData => true;
        byte[] IDicomItemOBOW.OtherByteValues => null;
        ushort[] IDicomItemOBOW.OtherWordValues => Values;
        bool IDicomItemUSOWs.HasUsignedShort => false;
        bool IDicomItemUSOWs.HasOtherWord => true;
        ushort[] IDicomItemUSOWs.Values => Values;
        bool IDicomItemUSSSOWs.HasUnsignedShort => false;
        bool IDicomItemUSSSOWs.HasSignedShort => false;
        bool IDicomItemUSSSOWs.HasOtherWord => true;
        ushort[] IDicomItemUSSSOWs.UnsignedShortValues => default;
        ushort[] IDicomItemUSSSOWs.OtherWordValues => Values;
        short[] IDicomItemUSSSOWs.SignedShortValues => default;

        #endregion
    }

    /// <summary>Other Long (OL)</summary>
    public class DicomOtherLong : DicomValueElement<uint>, IDicomItemOL
    {
        #region Public Constructors

        public DicomOtherLong(DicomTag tag, params uint[] values)
            : base(tag, values)
        {
        }

        public DicomOtherLong(DicomTag tag, IByteBuffer data)
            : base(tag, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.OL;

        #endregion

        protected override void ValidateVM()
        {
            // do not check length of items
        }

        #region IDicomItems

        uint[] IDicomItemOL.Values => Values;

        #endregion
    }

    /// <summary>Other Double (OD)</summary>
    public class DicomOtherDouble : DicomValueElement<double>, IDicomItemOD
    {
        #region Public Constructors

        public DicomOtherDouble(DicomTag tag, params double[] values)
            : base(tag, values)
        {
        }

        public DicomOtherDouble(DicomTag tag, IByteBuffer data)
            : base(tag, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.OD;

        #endregion

        protected override void ValidateVM()
        {
            // do not check length of items
        }

        #region IDicomItems

        double[] IDicomItemOD.Values => Values;

        #endregion
    }

    /// <summary>Other Float (OF)</summary>
    public class DicomOtherFloat : DicomValueElement<float>, IDicomItemOF
    {
        #region Public Constructors

        public DicomOtherFloat(DicomTag tag, params float[] values)
            : base(tag, values)
        {
        }

        public DicomOtherFloat(DicomTag tag, IByteBuffer data)
            : base(tag, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.OF;

        #endregion

        protected override void ValidateVM()
        {
            // do not check length of items
        }

        #region IDicomItems

        float[] IDicomItemOF.Values => Values;

        #endregion    
    }

    /// <summary>Other Very Long (OV)</summary>
    public class DicomOtherVeryLong : DicomValueElement<ulong>, IDicomItemOV
    {
        #region Public Constructors

        public DicomOtherVeryLong(DicomTag tag, params ulong[] values)
            : base(tag, values)
        {
        }

        public DicomOtherVeryLong(DicomTag tag, IByteBuffer data)
            : base(tag, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.OV;

        #endregion

        protected override void ValidateVM()
        {
            // do not check length of items
        }

        #region IDicomItems

        ulong[] IDicomItemOV.Values => Values;

        #endregion
    }

    /// <summary>Person Name (PN)</summary>
    public sealed class DicomPersonName : DicomMultiStringElement, IDicomItemPN, IDicomItemPNs
    {
        #region Public Constructors

        public DicomPersonName(DicomTag tag, params string[] values)
            : base(tag, values)
        {
        }

        public DicomPersonName(DicomTag tag, params PersonName[] values)
            : base(tag, values.Select(p => p.StringValue).ToArray())
        { }

        public DicomPersonName(
            DicomTag tag,
            string Last,
            string First,
            string Middle = null,
            string Prefix = null,
            string Suffix = null)
            : base(tag, new PersonName(Last, First, Middle, Prefix, Suffix).StringValue)
        {
        }

        public DicomPersonName(DicomTag tag, Encoding[] encodings, IByteBuffer data)
            : base(tag, encodings, data)
        {
        }

        #endregion

        #region Private Fields
        private PersonName[] _values;
        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.PN;

        public PersonName[] Values
        {
            get
            {
                EnsureParsed();
                return _values;
            }
        }

        #endregion

        #region Private Functions

        private void EnsureParsed()
        {
            _values ??= StringValues.Select(val => new PersonName(val)).ToArray();
        }

        #endregion

        #region IDicomItems

        PersonName IDicomItemPN.Value => Values[0];
        PersonName[] IDicomItemPNs.Values => Values;

        #endregion
    }

    /// <summary>Short String (SH)</summary>
    public class DicomShortString : DicomMultiStringElement, IDicomItemSH, IDicomItemSHs
    {
        #region Public Constructors

        public DicomShortString(DicomTag tag, params string[] values)
            : base(tag, values)
        {
        }

        public DicomShortString(DicomTag tag, Encoding[] encodings, IByteBuffer data)
            : base(tag, encodings, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.SH;

        #endregion

        #region IDicomItems

        string IDicomItemSH.Value => StringValue;
        string[] IDicomItemSHs.Values => StringValues;

        #endregion
    }

    /// <summary>Signed Long (SL)</summary>
    public class DicomSignedLong : DicomValueElement<int>, IDicomItemSL, IDicomItemSLs
    {
        #region Public Constructors

        public DicomSignedLong(DicomTag tag, params int[] values)
            : base(tag, values)
        {
        }

        public DicomSignedLong(DicomTag tag, IByteBuffer data)
            : base(tag, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.SL;

        #endregion

        #region IDicomItems

        int IDicomItemSL.Value => Values[0];
        int[] IDicomItemSLs.Values => Values;

        #endregion
    }

    /// <summary>Signed Short (SS)</summary>
    public class DicomSignedShort : DicomValueElement<short>, IDicomItemSS, IDicomItemSSs, IDicomItemUSSS, IDicomItemUSSSs, IDicomItemUSSSOWs
    {
        #region Public Constructors

        public DicomSignedShort(DicomTag tag, params short[] values)
            : base(tag, values)
        {
        }

        public DicomSignedShort(DicomTag tag, IByteBuffer data)
            : base(tag, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.SS;

        #endregion

        #region Public Members

        public override T Get<T>(int item = -1)
        {
            if (typeof(T) == typeof(int) || typeof(T) == typeof(int[])) return (T)(object)base.Get<T>(item);

            return base.Get<T>(item);
        }

        #endregion

        #region IDicomItems

        short IDicomItemSS.Value => Values[0];
        short[] IDicomItemSSs.Values => Values;
        bool IDicomItemUSSS.HasUnsignedShort => false;
        bool IDicomItemUSSS.HasSignedShort => true;
        ushort IDicomItemUSSS.UnsignedShortValue => default;
        short IDicomItemUSSS.SignedShortValue => Values[0];
        bool IDicomItemUSSSs.HasUnsignedShort => false;
        bool IDicomItemUSSSs.HasSignedShort => true;
        ushort[] IDicomItemUSSSs.UnsignedShortValues => default;
        short[] IDicomItemUSSSs.SignedShortValues => Values;
        bool IDicomItemUSSSOWs.HasUnsignedShort => false;
        bool IDicomItemUSSSOWs.HasSignedShort => true;
        bool IDicomItemUSSSOWs.HasOtherWord => false;
        ushort[] IDicomItemUSSSOWs.UnsignedShortValues => default;
        ushort[] IDicomItemUSSSOWs.OtherWordValues => default;
        short[] IDicomItemUSSSOWs.SignedShortValues => Values;

        #endregion
    }

    /// <summary>Short Text (ST)</summary>
    public class DicomShortText : DicomMultiStringElement, IDicomItemST, IDicomItemSTs
    {
        #region Public Constructors

        public DicomShortText(DicomTag tag, params string[] values)
            : base(tag, values ?? [null])
        {
        }

        public DicomShortText(DicomTag tag, Encoding[] encodings, IByteBuffer data)
            : base(tag, encodings, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.ST;

        #endregion

        #region IDicomItems

        string IDicomItemST.Value => StringValue;
        string[] IDicomItemSTs.Values => StringValues;

        #endregion
    }

    /// <summary>Signed Very Long (SV)</summary>
    public class DicomSignedVeryLong : DicomValueElement<long>, IDicomItemSV, IDicomItemSVs
    {
        #region Public Constructors

        public DicomSignedVeryLong(DicomTag tag, params long[] values)
            : base(tag, values)
        {
        }

        public DicomSignedVeryLong(DicomTag tag, IByteBuffer data)
            : base(tag, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.SV;

        #endregion

        #region IDicomItems

        long IDicomItemSV.Value => Values[0];
        long[] IDicomItemSVs.Values => Values;

        #endregion
    }

    /// <summary>Time (TM)</summary>
    public class DicomTime : DicomDateElement, IDicomItemTM, IDicomItemTMs
    {
        #region Public Constructors

        public DicomTime(DicomTag tag, params DateTime[] values)
            : base(tag, PrivateDateFormats, values.Select(x => FormatToString(x)).ToArray())
        {
        }

        public DicomTime(DicomTag tag, DicomDateRange range)
            : base(tag, PrivateDateFormats, FormatRangeToString(range))
        {
        }

        public DicomTime(DicomTag tag, params string[] values)
            : base(tag, PrivateDateFormats, values)
        {
        }

        public DicomTime(DicomTag tag, IByteBuffer data)
            : base(tag, PrivateDateFormats, data)
        {
        }

        #endregion

        #region Private Methods

        private static string FormatToString(DateTime value) =>
            value.Millisecond > 0
                ? value.ToString(_formatWithFraction).Replace(":", string.Empty).TrimEnd('0')
                : value.ToString(_formatWithoutFraction).Replace(":", string.Empty);

        private static string FormatRangeToString(DicomDateRange range) =>
            range.Minimum.Millisecond > 0 || range.Maximum.Millisecond > 0
                ? range.ToString(_formatWithFraction).Replace(":", string.Empty)
                : range.ToString(_formatWithoutFraction).Replace(":", string.Empty);

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.TM;

        private static readonly string _formatWithFraction = "HHmmss.ffffff";
        private static readonly string _formatWithoutFraction = "HHmmss";
        private static string[] _formats;

        private static string[] PrivateDateFormats
        {
            get
            {
                _formats ??= new[]
                {
                    "HHmmss",
                    "HH",
                    "HHmm",
                    "HHmmssf",
                    "HHmmssff",
                    "HHmmssfff",
                    "HHmmssffff",
                    "HHmmssfffff",
                    "HHmmssffffff",
                    "HHmmss.f",
                    "HHmmss.ff",
                    "HHmmss.fff",
                    "HHmmss.ffff",
                    "HHmmss.fffff",
                    "HHmmss.ffffff",
                    "HH.mm",
                    "HH.mm.ss",
                    "HH.mm.ss.f",
                    "HH.mm.ss.ff",
                    "HH.mm.ss.fff",
                    "HH.mm.ss.ffff",
                    "HH.mm.ss.fffff",
                    "HH.mm.ss.ffffff",
                    "HH:mm",
                    "HH:mm:ss",
                    "HH:mm:ss:f",
                    "HH:mm:ss:ff",
                    "HH:mm:ss:fff",
                    "HH:mm:ss:ffff",
                    "HH:mm:ss:fffff",
                    "HH:mm:ss:ffffff",
                    "HH:mm:ss.f",
                    "HH:mm:ss.ff",
                    "HH:mm:ss.fff",
                    "HH:mm:ss.ffff",
                    "HH:mm:ss.fffff",
                    "HH:mm:ss.ffffff"
                };
                return _formats;
            }
        }

        #endregion

        #region IDicomItems

        DateTime IDicomItemTM.Value => DateValues[0];
        DateTime[] IDicomItemTMs.Values => DateValues;

        #endregion
    }

    /// <summary>Unlimited Characters (UC)</summary>
    public class DicomUnlimitedCharacters : DicomMultiStringElement, IDicomItemUC, IDicomItemUCs
    {
        #region Public Constructors

        public DicomUnlimitedCharacters(DicomTag tag, params string[] values)
            : base(tag, values)
        {
        }

        public DicomUnlimitedCharacters(DicomTag tag, Encoding[] encodings, IByteBuffer data)
            : base(tag, encodings, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.UC;

        #endregion

        protected override void ValidateVM()
        {
            // do not validate the number of items
        }

        #region IDicomItems

        string IDicomItemUC.Value => StringValue;
        string[] IDicomItemUCs.Values => StringValues;

        #endregion
    }

    /// <summary>Unique Identifier (UI)</summary>
    public class DicomUniqueIdentifier : DicomMultiStringElement, IDicomItemUI, IDicomItemUIs
    {

        #region FIELDS

        private DicomUID[] _values;

        #endregion

        #region Public Constructors

        public DicomUniqueIdentifier(DicomTag tag, params string[] values)
            : base(tag, values)
        {
        }

        public DicomUniqueIdentifier(DicomTag tag, params DicomUID[] values)
            : base(tag, values.Select(x => x.UID).ToArray())
        {
        }

        public DicomUniqueIdentifier(DicomTag tag, params DicomTransferSyntax[] values)
            : base(tag, values.Select(x => x.UID.UID).ToArray())
        {
        }

        public DicomUniqueIdentifier(DicomTag tag, IByteBuffer data)
            : base(tag, null, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.UI;

        public DicomUID[] Values
        {
            get
            {
                EnsureParsed();
                return _values;
            }
        }

        #endregion

        #region Public Members

        public override T Get<T>(int item = -1)
        {
            EnsureParsed();

            if (typeof(T) == typeof(DicomTransferSyntax))
            {
                return (T)(object)DicomTransferSyntax.Lookup(_values[item]);
            }

            if (typeof(T) == typeof(DicomTransferSyntax[]))
            {
                return (T)(object)_values.Select(DicomTransferSyntax.Lookup).ToArray();
            }

            if (typeof(T) == typeof(DicomUID) || typeof(T) == typeof(object))
            {
                return (T)(object)_values[item];
            }

            if (typeof(T) == typeof(DicomUID[]) || typeof(T) == typeof(object[]))
            {
                return (T)(object)_values;
            }

            return base.Get<T>(item);
        }

        #endregion

        private void EnsureParsed()
        {
            if (_values == null)
            {
                _values = StringValues.Select(s => DicomUID.Parse(s)).ToArray();
            }
        }

        #region IDicomItems

        DicomUID IDicomItemUI.Value => Values[0];
        DicomUID[] IDicomItemUIs.Values => Values;

        #endregion
    }

    /// <summary>Unsigned Long (UL)</summary>
    public class DicomUnsignedLong : DicomValueElement<uint>, IDicomItemUL, IDicomItemULs
    {
        #region Public Constructors

        public DicomUnsignedLong(DicomTag tag, params uint[] values)
            : base(tag, values)
        {
        }

        public DicomUnsignedLong(DicomTag tag, IByteBuffer data)
            : base(tag, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.UL;

        #endregion

        #region IDicomItems

        uint IDicomItemUL.Value => Values[0];
        uint[] IDicomItemULs.Values => Values;

        #endregion
    }

    /// <summary>Unknown (UN)</summary>
    public class DicomUnknown : DicomOtherByte, IDicomItemUN
    {
        #region Public Constructors

        public DicomUnknown(DicomTag tag, params byte[] values)
            : base(tag, values)
        {
        }

        public DicomUnknown(DicomTag tag, IByteBuffer data)
            : base(tag, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.UN;

        #endregion

        protected override void ValidateVM()
        {
            // do not validate number of items
        }

        #region IDicomItems

        #endregion
    }

    /// <summary>Universal Resource Identifier or Universal Resource Locator (UR)</summary>
    public class DicomUniversalResource : DicomMultiStringElement, IDicomItemUR, IDicomItemURs
    {
        #region Public Constructors

        public DicomUniversalResource(DicomTag tag, params string[] values)
            : base(tag, values ?? [null])
        {
        }

        public DicomUniversalResource(DicomTag tag, Encoding[] encodings, IByteBuffer data)
            : base(tag, encodings, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.UR;

        #endregion

        #region IDicomItems

        string IDicomItemUR.Value => StringValue;
        string[] IDicomItemURs.Values => StringValues;

        #endregion
    }

    /// <summary>Unsigned Short (US)</summary>
    public class DicomUnsignedShort : DicomValueElement<ushort>, IDicomItemUS, IDicomItemUSs, IDicomItemUSSS, IDicomItemUSSSs, IDicomItemUSOWs, IDicomItemUSSSOWs
    {
        #region Public Constructors

        public DicomUnsignedShort(DicomTag tag, params ushort[] values)
            : base(tag, values)
        {
        }

        public DicomUnsignedShort(DicomTag tag, IByteBuffer data)
            : base(tag, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.US;

        #endregion

        #region Public Members

        public override T Get<T>(int item = -1)
        {
            if (typeof(T) == typeof(int) || typeof(T) == typeof(int[])) return (T)(object)base.Get<T>(item);

            return base.Get<T>(item);
        }

        #endregion

        #region IDicomItems

        ushort IDicomItemUS.Value => Values[0];
        ushort[] IDicomItemUSs.Values => Values;
        bool IDicomItemUSSS.HasUnsignedShort => true;
        bool IDicomItemUSSS.HasSignedShort => false;
        ushort IDicomItemUSSS.UnsignedShortValue => Values[0];
        short IDicomItemUSSS.SignedShortValue => default;
        bool IDicomItemUSSSs.HasUnsignedShort => true;
        bool IDicomItemUSSSs.HasSignedShort => false;
        ushort[] IDicomItemUSSSs.UnsignedShortValues => Values;
        short[] IDicomItemUSSSs.SignedShortValues => default;
        bool IDicomItemUSOWs.HasUsignedShort => true;
        bool IDicomItemUSOWs.HasOtherWord => false;
        ushort[] IDicomItemUSOWs.Values => Values;
        bool IDicomItemUSSSOWs.HasUnsignedShort => true;
        bool IDicomItemUSSSOWs.HasSignedShort => false;
        bool IDicomItemUSSSOWs.HasOtherWord => false;
        ushort[] IDicomItemUSSSOWs.UnsignedShortValues => Values;
        ushort[] IDicomItemUSSSOWs.OtherWordValues => default;
        short[] IDicomItemUSSSOWs.SignedShortValues => default;

        #endregion
    }

    /// <summary>Unlimited Text (UT)</summary>
    public class DicomUnlimitedText : DicomStringElement, IDicomItemUT
    {
        #region Public Constructors

        public DicomUnlimitedText(DicomTag tag, string value)
            : base(tag, value)
        {
        }

        public DicomUnlimitedText(DicomTag tag, Encoding[] encodings, IByteBuffer data)
            : base(tag, encodings, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.UT;

        #endregion

        #region IDicomItems

        string IDicomItemUT.Value => StringValue;

        #endregion
    }

    /// <summary>Unsigned Very Long (UV)</summary>
    public class DicomUnsignedVeryLong : DicomValueElement<ulong>, IDicomItemUV, IDicomItemUVs
    {
        #region Public Constructors

        public DicomUnsignedVeryLong(DicomTag tag, params ulong[] values)
            : base(tag, values)
        {
        }

        public DicomUnsignedVeryLong(DicomTag tag, IByteBuffer data)
            : base(tag, data)
        {
        }

        #endregion

        #region Public Properties

        public override DicomVR ValueRepresentation => DicomVR.UV;

        #endregion

        #region IDicomItems

        ulong IDicomItemUV.Value => Values[0];
        ulong[] IDicomItemUVs.Values => Values;

        #endregion
    }
}
