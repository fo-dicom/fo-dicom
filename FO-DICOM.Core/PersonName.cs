// Copyright (c) 2012-2026 fo-dicom contributors.
// Licensed under the Microsoft Public License (MS-PL).
#nullable disable

using System;

namespace FellowOakDicom
{

    public enum PersonNameRepresentation
    {
        Alphabetic = 0,
        Ideographic = 1,
        Phonetic = 2
    }

    public class PersonName
    {

        // component groups: an alphabetic representation, an ideographic representation, and a phonetic representation.

        private readonly string[,] _parts = new string[3, 5]; // 3 groups, 5 components]


        public PersonName(string dicomPersonName)
        {
            StringValue = dicomPersonName;
            SplitRaw();
        }

        public PersonName(string last, string first, string middle = "", string prefix = "", string suffix = "")
        {
            _parts[0, 0] = last;
            _parts[0, 1] = first;
            _parts[0, 2] = middle;
            _parts[0, 3] = prefix;
            _parts[0, 4] = suffix;
            StringValue = string.Join("^", [last, first, middle, prefix, suffix]).TrimEnd('^');
        }

        public string StringValue { get; }

        /// <summary> Family name or empty string. </summary>
        public string Last => _parts[0, 0] ?? string.Empty;

        /// <summary> Given name or empty string. </summary>
        public string First => _parts[0, 1] ?? string.Empty;

        /// <summary> Middle name or empty string. </summary>
        public string Middle => _parts[0, 2] ?? string.Empty;

        /// <summary> Name prefix or empty string. </summary>
        public string Prefix => _parts[0, 3] ?? string.Empty;

        /// <summary> Name suffix or empty string. </summary>
        public string Suffix => _parts[0, 4] ?? string.Empty;

        /// <summary> Family name or empty string. </summary>
        public string LastnameOfRepresentation(PersonNameRepresentation group) => _parts[(int)group, 0] ?? string.Empty;

        /// <summary> Given name or empty string. </summary>
        public string FirstnameOfRepresentation(PersonNameRepresentation group) => _parts[(int)group, 1] ?? string.Empty;

        /// <summary> Middle name or empty string. </summary>
        public string MiddlenameOfRepresentation(PersonNameRepresentation group) => _parts[(int)group, 2] ?? string.Empty;

        /// <summary> Name prefix or empty string. </summary>
        public string PrefixOfRepresentation(PersonNameRepresentation group) => _parts[(int)group, 3] ?? string.Empty;

        /// <summary> Name suffix or empty string. </summary>
        public string SuffixOfRepresentation(PersonNameRepresentation group) => _parts[(int)group, 4] ?? string.Empty;


        private void SplitRaw()
        {
            var componentindex = 0;
            var groupIndex = 0;
            var content = StringValue.AsSpan();
            while (content.Length > 0)
            {
                var index = content.IndexOfAny('^', '=');
                if (index == -1)
                {
                    if (groupIndex < 3 && componentindex < 5)
                    {
                        _parts[groupIndex, componentindex] = content.ToString();
                    }
                    content = ReadOnlySpan<char>.Empty;
                }
                else
                {
                    if (groupIndex < 3 && componentindex < 5)
                    {
                        _parts[groupIndex, componentindex] = content.Slice(0, index).ToString();
                    }
                    if (content[index] == '=')
                    {
                        groupIndex++;
                        componentindex = 0;
                    }
                    else if (content[index] == '^')
                    {
                        componentindex++;
                    }
                    content = content.Slice(index + 1);
                }
            }
        }

        public static PersonName Empty => new PersonName(string.Empty);

        public static bool HaveSameContent(PersonName nameA, PersonName nameB)
        {
            if (nameA == null && nameB == null) { return true; } // both are null
            if (nameA == null || nameB == null) { return false; } // one us null but the other is not
            return string.Compare(nameA.Last.ToLowerInvariant(), nameB.Last.ToLowerInvariant(), StringComparison.CurrentCultureIgnoreCase) == 0
                && string.Compare(nameA.First.ToLowerInvariant(), nameB.First.ToLowerInvariant(), StringComparison.CurrentCultureIgnoreCase) == 0
                && string.Compare(nameA.Middle.ToLowerInvariant(), nameB.Middle.ToLowerInvariant(), StringComparison.CurrentCultureIgnoreCase) == 0
                && string.Compare(nameA.Prefix.ToLowerInvariant(), nameB.Prefix.ToLowerInvariant(), StringComparison.CurrentCultureIgnoreCase) == 0
                && string.Compare(nameA.Suffix.ToLowerInvariant(), nameB.Suffix.ToLowerInvariant(), StringComparison.CurrentCultureIgnoreCase) == 0;
        }

    }
}
