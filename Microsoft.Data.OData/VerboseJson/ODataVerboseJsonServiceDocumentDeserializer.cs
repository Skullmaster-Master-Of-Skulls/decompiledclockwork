using System;
using System.Collections.Generic;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.VerboseJson
{
	/// <summary>
	/// OData JSON deserializer for service documents.
	/// </summary>
	// Token: 0x02000239 RID: 569
	internal sealed class ODataVerboseJsonServiceDocumentDeserializer : ODataVerboseJsonDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="verboseJsonInputContext">The Verbose JSON input context to read from.</param>
		// Token: 0x06001242 RID: 4674 RVA: 0x00044DAE File Offset: 0x00042FAE
		internal ODataVerboseJsonServiceDocumentDeserializer(ODataVerboseJsonInputContext verboseJsonInputContext)
			: base(verboseJsonInputContext)
		{
		}

		/// <summary>
		/// Read a service document. 
		/// This method reads the service document from the input and returns 
		/// an <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> that represents the read service document.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> representing the read service document.</returns>
		// Token: 0x06001243 RID: 4675 RVA: 0x00044DB8 File Offset: 0x00042FB8
		internal ODataWorkspace ReadServiceDocument()
		{
			List<ODataResourceCollectionInfo> list = null;
			base.ReadPayloadStart(false);
			base.JsonReader.ReadStartObject();
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				string text = base.JsonReader.ReadPropertyName();
				if (string.CompareOrdinal("EntitySets", text) == 0)
				{
					if (list != null)
					{
						throw new ODataException(Strings.ODataJsonServiceDocumentDeserializer_MultipleEntitySetsPropertiesForServiceDocument);
					}
					list = new List<ODataResourceCollectionInfo>();
					base.JsonReader.ReadStartArray();
					while (base.JsonReader.NodeType != JsonNodeType.EndArray)
					{
						string text2 = base.JsonReader.ReadStringValue();
						ValidationUtils.ValidateResourceCollectionInfoUrl(text2);
						ODataResourceCollectionInfo odataResourceCollectionInfo = new ODataResourceCollectionInfo
						{
							Url = base.ProcessUriFromPayload(text2, false)
						};
						list.Add(odataResourceCollectionInfo);
					}
					base.JsonReader.ReadEndArray();
				}
				else
				{
					base.JsonReader.SkipValue();
				}
			}
			if (list == null)
			{
				throw new ODataException(Strings.ODataJsonServiceDocumentDeserializer_NoEntitySetsPropertyForServiceDocument);
			}
			base.JsonReader.ReadEndObject();
			base.ReadPayloadEnd(false);
			return new ODataWorkspace
			{
				Collections = new ReadOnlyEnumerable<ODataResourceCollectionInfo>(list)
			};
		}
	}
}
