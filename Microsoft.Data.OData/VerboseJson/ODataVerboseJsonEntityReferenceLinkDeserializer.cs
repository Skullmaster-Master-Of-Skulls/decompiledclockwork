using System;
using System.Collections.Generic;
using Microsoft.Data.Edm.Library;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.VerboseJson
{
	/// <summary>
	/// OData JSON deserializer for entity reference links.
	/// </summary>
	// Token: 0x02000234 RID: 564
	internal sealed class ODataVerboseJsonEntityReferenceLinkDeserializer : ODataVerboseJsonDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="verboseJsonInputContext">The Verbose JSON input context to read from.</param>
		// Token: 0x060011F1 RID: 4593 RVA: 0x00042D50 File Offset: 0x00040F50
		internal ODataVerboseJsonEntityReferenceLinkDeserializer(ODataVerboseJsonInputContext verboseJsonInputContext)
			: base(verboseJsonInputContext)
		{
		}

		/// <summary>
		/// Read a set of top-level entity reference links.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLinks" /> representing the read links.</returns>
		// Token: 0x060011F2 RID: 4594 RVA: 0x00042D5C File Offset: 0x00040F5C
		internal ODataEntityReferenceLinks ReadEntityReferenceLinks()
		{
			bool flag = base.Version >= ODataVersion.V2 && base.ReadingResponse;
			ODataVerboseJsonReaderUtils.EntityReferenceLinksWrapperPropertyBitMask entityReferenceLinksWrapperPropertyBitMask = ODataVerboseJsonReaderUtils.EntityReferenceLinksWrapperPropertyBitMask.None;
			ODataEntityReferenceLinks odataEntityReferenceLinks = new ODataEntityReferenceLinks();
			base.ReadPayloadStart(false);
			if (flag)
			{
				base.JsonReader.ReadStartObject();
				if (!this.ReadEntityReferenceLinkProperties(odataEntityReferenceLinks, ref entityReferenceLinksWrapperPropertyBitMask))
				{
					throw new ODataException(Strings.ODataJsonEntityReferenceLinkDeserializer_ExpectedEntityReferenceLinksResultsPropertyNotFound);
				}
			}
			base.JsonReader.ReadStartArray();
			List<ODataEntityReferenceLink> list = new List<ODataEntityReferenceLink>();
			while (base.JsonReader.NodeType != JsonNodeType.EndArray)
			{
				ODataEntityReferenceLink odataEntityReferenceLink = this.ReadSingleEntityReferenceLink();
				list.Add(odataEntityReferenceLink);
			}
			base.JsonReader.ReadEndArray();
			if (flag)
			{
				this.ReadEntityReferenceLinkProperties(odataEntityReferenceLinks, ref entityReferenceLinksWrapperPropertyBitMask);
				base.JsonReader.ReadEndObject();
			}
			odataEntityReferenceLinks.Links = new ReadOnlyEnumerable<ODataEntityReferenceLink>(list);
			base.ReadPayloadEnd(false);
			return odataEntityReferenceLinks;
		}

		/// <summary>
		/// Reads a top-level entity reference link - implementation of the actual functionality.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLink" /> representing the read entity reference link.</returns>
		// Token: 0x060011F3 RID: 4595 RVA: 0x00042E1C File Offset: 0x0004101C
		internal ODataEntityReferenceLink ReadEntityReferenceLink()
		{
			base.ReadPayloadStart(false);
			ODataEntityReferenceLink odataEntityReferenceLink = this.ReadSingleEntityReferenceLink();
			base.ReadPayloadEnd(false);
			return odataEntityReferenceLink;
		}

		/// <summary>
		/// Reads the properties of an entity reference link.
		/// </summary>
		/// <param name="entityReferenceLinks">The <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLinks" /> instance to set the read property values on.</param>
		/// <param name="propertiesFoundBitField">The bit field with all the properties already read.</param>
		/// <returns>true if the method found the 'results' property; otherwise false.</returns>
		// Token: 0x060011F4 RID: 4596 RVA: 0x00042E40 File Offset: 0x00041040
		private bool ReadEntityReferenceLinkProperties(ODataEntityReferenceLinks entityReferenceLinks, ref ODataVerboseJsonReaderUtils.EntityReferenceLinksWrapperPropertyBitMask propertiesFoundBitField)
		{
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				string text = base.JsonReader.ReadPropertyName();
				string text2;
				if ((text2 = text) != null)
				{
					if (text2 == "results")
					{
						ODataVerboseJsonReaderUtils.VerifyEntityReferenceLinksWrapperPropertyNotFound(ref propertiesFoundBitField, ODataVerboseJsonReaderUtils.EntityReferenceLinksWrapperPropertyBitMask.Results, "results");
						return true;
					}
					if (text2 == "__count")
					{
						ODataVerboseJsonReaderUtils.VerifyEntityReferenceLinksWrapperPropertyNotFound(ref propertiesFoundBitField, ODataVerboseJsonReaderUtils.EntityReferenceLinksWrapperPropertyBitMask.Count, "__count");
						object obj = base.JsonReader.ReadPrimitiveValue();
						long? num = (long?)ODataVerboseJsonReaderUtils.ConvertValue(obj, EdmCoreModel.Instance.GetInt64(true), base.MessageReaderSettings, base.Version, true, text);
						ODataVerboseJsonReaderUtils.ValidateCountPropertyInEntityReferenceLinks(num);
						entityReferenceLinks.Count = num;
						continue;
					}
					if (text2 == "__next")
					{
						ODataVerboseJsonReaderUtils.VerifyEntityReferenceLinksWrapperPropertyNotFound(ref propertiesFoundBitField, ODataVerboseJsonReaderUtils.EntityReferenceLinksWrapperPropertyBitMask.NextPageLink, "__next");
						string text3 = base.JsonReader.ReadStringValue("__next");
						ODataVerboseJsonReaderUtils.ValidateEntityReferenceLinksStringProperty(text3, "__next");
						entityReferenceLinks.NextPageLink = base.ProcessUriFromPayload(text3);
						continue;
					}
				}
				base.JsonReader.SkipValue();
			}
			return false;
		}

		/// <summary>
		/// Read an entity reference link.
		/// </summary>
		/// <returns>An instance of <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLink" /> which was read.</returns>
		/// <remarks>
		/// Pre-Condition:  any node   - This method will throw if the node type is not a StartObject node
		/// Post-Condition: any node
		/// </remarks>
		// Token: 0x060011F5 RID: 4597 RVA: 0x00042F44 File Offset: 0x00041144
		private ODataEntityReferenceLink ReadSingleEntityReferenceLink()
		{
			if (base.JsonReader.NodeType != JsonNodeType.StartObject)
			{
				throw new ODataException(Strings.ODataJsonEntityReferenceLinkDeserializer_EntityReferenceLinkMustBeObjectValue(base.JsonReader.NodeType));
			}
			base.JsonReader.ReadStartObject();
			ODataEntityReferenceLink odataEntityReferenceLink = new ODataEntityReferenceLink();
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				string text = base.JsonReader.ReadPropertyName();
				if (string.CompareOrdinal("uri", text) == 0)
				{
					if (odataEntityReferenceLink.Url != null)
					{
						throw new ODataException(Strings.ODataJsonEntityReferenceLinkDeserializer_MultipleUriPropertiesInEntityReferenceLink);
					}
					string text2 = base.JsonReader.ReadStringValue("uri");
					if (text2 == null)
					{
						throw new ODataException(Strings.ODataJsonEntityReferenceLinkDeserializer_EntityReferenceLinkUriCannotBeNull);
					}
					odataEntityReferenceLink.Url = base.ProcessUriFromPayload(text2);
				}
				else
				{
					base.JsonReader.SkipValue();
				}
			}
			ReaderValidationUtils.ValidateEntityReferenceLink(odataEntityReferenceLink);
			base.JsonReader.ReadEndObject();
			return odataEntityReferenceLink;
		}
	}
}
