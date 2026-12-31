// Copyright (c) 2012-2026 fo-dicom contributors.
// Licensed under the Microsoft Public License (MS-PL).
#nullable disable

using FellowOakDicom.TagsAccessors;
using Microsoft.Extensions.Primitives;
using System.Collections.Generic;

namespace FellowOakDicom
{

    /// <summary>
    /// Representation of a DICOM sequence of items.
    /// </summary>
    public class DicomSequence : DicomItem, IEnumerable<DicomDataset>, IDicomItemSQ
    {

        /// <summary>
        /// Initializes an instance of the <see cref="DicomSequence"/> class.
        /// </summary>
        /// <param name="tag">DICOM sequence tag.</param>
        /// <param name="items">Dataset items constituting the sequence.</param>
        public DicomSequence(DicomTag tag, params DicomDataset[] items)
            : base(tag)
        {
            Items = new List<DicomDataset>(items);
        }

        /// <inheritdoc />
        public override DicomVR ValueRepresentation => DicomVR.SQ;

        /// <summary>
        /// Gets the dataset items constituting the sequence.
        /// </summary>
        public IList<DicomDataset> Items { get; }

        /// <inheritdoc />
        public IEnumerator<DicomDataset> GetEnumerator()
        {
            return Items.GetEnumerator();
        }

        /// <inheritdoc />
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return Items.GetEnumerator();
        }

        public override void Validate()
        {
            Items?.Each(ds => ds?.Validate());
        }

        #region IDicomItems

        DicomSequence IDicomItemSQ.Value => this;

        string IDicomItems.StringValue => throw new DicomDataException("DicomTag doesn't support values.");

        bool IDicomItems.HasValue => this.Items.Count > 0;

        #endregion
    }
}
