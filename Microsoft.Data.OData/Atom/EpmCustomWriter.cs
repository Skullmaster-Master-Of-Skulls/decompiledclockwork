using System;
using System.Xml;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Writer for the EPM custom-only. Writes the EPM custom mapping properties into XmlWriter.
	/// </summary>
	// Token: 0x02000269 RID: 617
	internal sealed class EpmCustomWriter : EpmWriter
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="atomOutputContext">The output context currently in use.</param>
		// Token: 0x06001460 RID: 5216 RVA: 0x0004C0FF File Offset: 0x0004A2FF
		private EpmCustomWriter(ODataAtomOutputContext atomOutputContext)
			: base(atomOutputContext)
		{
		}

		/// <summary>
		/// Writes the custom mapped EPM properties to an XML writer which is expected to be positioned such to write
		/// a child element of the entry element.
		/// </summary>
		/// <param name="writer">The XmlWriter to write to.</param>
		/// <param name="epmTargetTree">The EPM target tree to use.</param>
		/// <param name="epmValueCache">The entry properties value cache to use to access the properties.</param>
		/// <param name="entityType">The type of the entry.</param>
		/// <param name="atomOutputContext">The output context currently in use.</param>
		// Token: 0x06001461 RID: 5217 RVA: 0x0004C108 File Offset: 0x0004A308
		internal static void WriteEntryEpm(XmlWriter writer, EpmTargetTree epmTargetTree, EntryPropertiesValueCache epmValueCache, IEdmEntityTypeReference entityType, ODataAtomOutputContext atomOutputContext)
		{
			EpmCustomWriter epmCustomWriter = new EpmCustomWriter(atomOutputContext);
			epmCustomWriter.WriteEntryEpm(writer, epmTargetTree, epmValueCache, entityType);
		}

		/// <summary>
		/// Writes a namespace declaration attribute for the namespace required by the target segment.
		/// </summary>
		/// <param name="writer">The writer to write the declaration to.</param>
		/// <param name="targetSegment">The target segment to write the declaration for.</param>
		/// <param name="alreadyDeclaredPrefix">The name of the prefix if it was already declared.</param>
		// Token: 0x06001462 RID: 5218 RVA: 0x0004C127 File Offset: 0x0004A327
		private static void WriteNamespaceDeclaration(XmlWriter writer, EpmTargetPathSegment targetSegment, ref string alreadyDeclaredPrefix)
		{
			if (alreadyDeclaredPrefix == null)
			{
				writer.WriteAttributeString("xmlns", targetSegment.SegmentNamespacePrefix, "http://www.w3.org/2000/xmlns/", targetSegment.SegmentNamespaceUri);
				alreadyDeclaredPrefix = targetSegment.SegmentNamespacePrefix;
			}
		}

		/// <summary>
		/// Writes the custom mapped EPM properties to an XML writer which is expected to be positioned such to write
		/// a child element of the entry element.
		/// </summary>
		/// <param name="writer">The XmlWriter to write to.</param>
		/// <param name="epmTargetTree">The EPM target tree to use.</param>
		/// <param name="epmValueCache">The entry properties value cache to use to access the properties.</param>
		/// <param name="entityType">The type of the entry.</param>
		// Token: 0x06001463 RID: 5219 RVA: 0x0004C154 File Offset: 0x0004A354
		private void WriteEntryEpm(XmlWriter writer, EpmTargetTree epmTargetTree, EntryPropertiesValueCache epmValueCache, IEdmEntityTypeReference entityType)
		{
			EpmTargetPathSegment nonSyndicationRoot = epmTargetTree.NonSyndicationRoot;
			if (nonSyndicationRoot.SubSegments.Count == 0)
			{
				return;
			}
			foreach (EpmTargetPathSegment epmTargetPathSegment in nonSyndicationRoot.SubSegments)
			{
				string text = null;
				this.WriteElementEpm(writer, epmTargetPathSegment, epmValueCache, entityType, ref text);
			}
		}

		/// <summary>
		/// Writes an EPM element target.
		/// </summary>
		/// <param name="writer">The writer to write to.</param>
		/// <param name="targetSegment">The target segment describing the element to write.</param>
		/// <param name="epmValueCache">The entry properties value cache to use to access the properties.</param>
		/// <param name="entityType">The type of the entry.</param>
		/// <param name="alreadyDeclaredPrefix">The name of the prefix if it was already declared.</param>
		// Token: 0x06001464 RID: 5220 RVA: 0x0004C1C4 File Offset: 0x0004A3C4
		private void WriteElementEpm(XmlWriter writer, EpmTargetPathSegment targetSegment, EntryPropertiesValueCache epmValueCache, IEdmEntityTypeReference entityType, ref string alreadyDeclaredPrefix)
		{
			string text = targetSegment.SegmentNamespacePrefix ?? string.Empty;
			writer.WriteStartElement(text, targetSegment.SegmentName, targetSegment.SegmentNamespaceUri);
			if (text.Length > 0)
			{
				EpmCustomWriter.WriteNamespaceDeclaration(writer, targetSegment, ref alreadyDeclaredPrefix);
			}
			foreach (EpmTargetPathSegment epmTargetPathSegment in targetSegment.SubSegments)
			{
				if (epmTargetPathSegment.IsAttribute)
				{
					this.WriteAttributeEpm(writer, epmTargetPathSegment, epmValueCache, entityType, ref alreadyDeclaredPrefix);
				}
			}
			if (targetSegment.HasContent)
			{
				string entryPropertyValueAsText = this.GetEntryPropertyValueAsText(targetSegment, epmValueCache, entityType);
				ODataAtomWriterUtils.WriteString(writer, entryPropertyValueAsText);
			}
			else
			{
				foreach (EpmTargetPathSegment epmTargetPathSegment2 in targetSegment.SubSegments)
				{
					if (!epmTargetPathSegment2.IsAttribute)
					{
						this.WriteElementEpm(writer, epmTargetPathSegment2, epmValueCache, entityType, ref alreadyDeclaredPrefix);
					}
				}
			}
			writer.WriteEndElement();
		}

		/// <summary>
		/// Writes an EPM attribute target.
		/// </summary>
		/// <param name="writer">The writer to write to.</param>
		/// <param name="targetSegment">The target segment describing the attribute to write.</param>
		/// <param name="epmValueCache">The entry properties value cache to use to access the properties.</param>
		/// <param name="entityType">The type of the entry.</param>
		/// <param name="alreadyDeclaredPrefix">The name of the prefix if it was already declared.</param>
		// Token: 0x06001465 RID: 5221 RVA: 0x0004C2D0 File Offset: 0x0004A4D0
		private void WriteAttributeEpm(XmlWriter writer, EpmTargetPathSegment targetSegment, EntryPropertiesValueCache epmValueCache, IEdmEntityTypeReference entityType, ref string alreadyDeclaredPrefix)
		{
			string entryPropertyValueAsText = this.GetEntryPropertyValueAsText(targetSegment, epmValueCache, entityType);
			string text = targetSegment.SegmentNamespacePrefix ?? string.Empty;
			writer.WriteAttributeString(text, targetSegment.AttributeName, targetSegment.SegmentNamespaceUri, entryPropertyValueAsText);
			if (text.Length > 0)
			{
				EpmCustomWriter.WriteNamespaceDeclaration(writer, targetSegment, ref alreadyDeclaredPrefix);
			}
		}

		/// <summary>
		/// Given a target segment the method returns the text value of the property mapped to that segment to be used in EPM.
		/// </summary>
		/// <param name="targetSegment">The target segment to read the value for.</param>
		/// <param name="epmValueCache">The entry EPM value cache to use.</param>
		/// <param name="entityType">The entity type of the entry being processed.</param>
		/// <returns>The test representation of the value, or the method throws if the text representation was not possible to obtain.</returns>
		// Token: 0x06001466 RID: 5222 RVA: 0x0004C320 File Offset: 0x0004A520
		private string GetEntryPropertyValueAsText(EpmTargetPathSegment targetSegment, EntryPropertiesValueCache epmValueCache, IEdmEntityTypeReference entityType)
		{
			object obj = base.ReadEntryPropertyValue(targetSegment.EpmInfo, epmValueCache, entityType);
			if (obj == null)
			{
				return string.Empty;
			}
			return EpmWriterUtils.GetPropertyValueAsText(obj);
		}
	}
}
