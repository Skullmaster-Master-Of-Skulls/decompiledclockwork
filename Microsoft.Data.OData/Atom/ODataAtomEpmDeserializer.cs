using System;
using System.Linq;
using System.Xml;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// OData ATOM deserializer for EPM.
	/// </summary>
	// Token: 0x020001F9 RID: 505
	internal abstract class ODataAtomEpmDeserializer : ODataAtomMetadataDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="atomInputContext">The ATOM input context to read from.</param>
		// Token: 0x06000F6B RID: 3947 RVA: 0x00037535 File Offset: 0x00035735
		internal ODataAtomEpmDeserializer(ODataAtomInputContext atomInputContext)
			: base(atomInputContext)
		{
		}

		/// <summary>
		/// Reads an extension element in non-ATOM namespace in the content of the entry element.
		/// </summary>
		/// <param name="entryState">The reader entry state for the entry being read.</param>
		/// <returns>true if a mapping for the current custom element was found and the element was read; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element - the element in non-ATOM namespace to read.
		/// Post-Condition: Any                 - the node after the extension element which was read.
		/// </remarks>
		// Token: 0x06000F6C RID: 3948 RVA: 0x00037540 File Offset: 0x00035740
		internal bool TryReadExtensionElementInEntryContent(IODataAtomReaderEntryState entryState)
		{
			ODataEntityPropertyMappingCache cachedEpm = entryState.CachedEpm;
			if (cachedEpm == null)
			{
				return false;
			}
			EpmTargetPathSegment nonSyndicationRoot = cachedEpm.EpmTargetTree.NonSyndicationRoot;
			return this.TryReadCustomEpmElement(entryState, nonSyndicationRoot);
		}

		/// <summary>
		/// Reads an element for custom EPM.
		/// </summary>
		/// <param name="entryState">The reader entry state for the entry being read.</param>
		/// <param name="epmTargetPathSegment">The EPM target segment for the parent element to which the element belongs.</param>
		/// <returns>true if a mapping for the current custom element was found and the element was read; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element - the element to read.
		/// Post-Condition: Any                 - the node after the element which was read.
		///
		/// The method works on any element, it checks if the element should be used for EPM or not.
		/// </remarks>
		// Token: 0x06000F6D RID: 3949 RVA: 0x000375A8 File Offset: 0x000357A8
		private bool TryReadCustomEpmElement(IODataAtomReaderEntryState entryState, EpmTargetPathSegment epmTargetPathSegment)
		{
			string localName = base.XmlReader.LocalName;
			string namespaceUri = base.XmlReader.NamespaceURI;
			EpmTargetPathSegment epmTargetPathSegment2 = epmTargetPathSegment.SubSegments.FirstOrDefault<EpmTargetPathSegment>((EpmTargetPathSegment segment) => !segment.IsAttribute && string.CompareOrdinal(segment.SegmentName, localName) == 0 && string.CompareOrdinal(segment.SegmentNamespaceUri, namespaceUri) == 0);
			if (epmTargetPathSegment2 == null)
			{
				return false;
			}
			if (epmTargetPathSegment2.HasContent && entryState.EpmCustomReaderValueCache.Contains(epmTargetPathSegment2.EpmInfo))
			{
				return false;
			}
			while (base.XmlReader.MoveToNextAttribute())
			{
				this.ReadCustomEpmAttribute(entryState, epmTargetPathSegment2);
			}
			base.XmlReader.MoveToElement();
			if (epmTargetPathSegment2.HasContent)
			{
				string text = base.ReadElementStringValue();
				entryState.EpmCustomReaderValueCache.Add(epmTargetPathSegment2.EpmInfo, text);
			}
			else
			{
				if (!base.XmlReader.IsEmptyElement)
				{
					base.XmlReader.Read();
					while (base.XmlReader.NodeType != XmlNodeType.EndElement)
					{
						XmlNodeType nodeType = base.XmlReader.NodeType;
						if (nodeType != XmlNodeType.Element)
						{
							if (nodeType != XmlNodeType.EndElement)
							{
								base.XmlReader.Skip();
							}
						}
						else if (!this.TryReadCustomEpmElement(entryState, epmTargetPathSegment2))
						{
							base.XmlReader.Skip();
						}
					}
				}
				base.XmlReader.Read();
			}
			return true;
		}

		/// <summary>
		/// Reads an attribute for custom EPM.
		/// </summary>
		/// <param name="entryState">The reader entry state for the entry being read.</param>
		/// <param name="epmTargetPathSegmentForElement">The EPM target segment for the element to which the attribute belongs.</param>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Attribute - the attribute to read.
		/// Post-Condition: XmlNodeType.Attribute - the same attribute, the method doesn't move the reader.
		///
		/// The method works on any attribute, it checks if the attribute should be used for EPM or not.
		/// </remarks>
		// Token: 0x06000F6E RID: 3950 RVA: 0x00037708 File Offset: 0x00035908
		private void ReadCustomEpmAttribute(IODataAtomReaderEntryState entryState, EpmTargetPathSegment epmTargetPathSegmentForElement)
		{
			string localName = base.XmlReader.LocalName;
			string namespaceUri = base.XmlReader.NamespaceURI;
			EpmTargetPathSegment epmTargetPathSegment = epmTargetPathSegmentForElement.SubSegments.FirstOrDefault<EpmTargetPathSegment>((EpmTargetPathSegment segment) => segment.IsAttribute && string.CompareOrdinal(segment.AttributeName, localName) == 0 && string.CompareOrdinal(segment.SegmentNamespaceUri, namespaceUri) == 0);
			if (epmTargetPathSegment != null && !entryState.EpmCustomReaderValueCache.Contains(epmTargetPathSegment.EpmInfo))
			{
				entryState.EpmCustomReaderValueCache.Add(epmTargetPathSegment.EpmInfo, base.XmlReader.Value);
			}
		}
	}
}
