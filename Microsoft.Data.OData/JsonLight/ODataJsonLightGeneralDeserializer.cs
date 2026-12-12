using System;
using System.Collections.Generic;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// Reads payload as untyped object.
	/// </summary>   
	// Token: 0x02000116 RID: 278
	internal sealed class ODataJsonLightGeneralDeserializer : ODataJsonLightDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="jsonLightInputContext">The JsonLight input context to read from.</param>
		// Token: 0x06000777 RID: 1911 RVA: 0x0001979D File Offset: 0x0001799D
		internal ODataJsonLightGeneralDeserializer(ODataJsonLightInputContext jsonLightInputContext)
			: base(jsonLightInputContext)
		{
		}

		/// <summary>
		/// Reads untyped value.
		/// </summary>
		/// <returns>primitive value or ODataComplexValue orODataCollectionValue.</returns>
		// Token: 0x06000778 RID: 1912 RVA: 0x000197A8 File Offset: 0x000179A8
		public object ReadValue()
		{
			if (base.JsonReader.NodeType == JsonNodeType.PrimitiveValue)
			{
				return base.JsonReader.ReadPrimitiveValue();
			}
			if (base.JsonReader.NodeType == JsonNodeType.StartObject)
			{
				return this.ReadAsComplexValue();
			}
			if (base.JsonReader.NodeType == JsonNodeType.StartArray)
			{
				return this.ReadAsCollectionValue();
			}
			return null;
		}

		/// <summary>
		/// Reads json object value.
		/// </summary>
		/// <returns>ODataComplexValue with TypeName=null</returns>
		// Token: 0x06000779 RID: 1913 RVA: 0x000197FC File Offset: 0x000179FC
		private ODataComplexValue ReadAsComplexValue()
		{
			base.JsonReader.ReadStartObject();
			List<ODataProperty> list = new List<ODataProperty>();
			while (base.JsonReader.NodeType != JsonNodeType.EndObject)
			{
				string text = base.JsonReader.ReadPropertyName();
				object obj = this.ReadValue();
				list.Add(new ODataProperty
				{
					Name = text,
					Value = obj
				});
			}
			base.JsonReader.ReadEndObject();
			return new ODataComplexValue
			{
				Properties = list,
				TypeName = null
			};
		}

		/// <summary>
		/// Read json array.
		/// </summary>
		/// <returns>ODataCollectionValue with TypeName=null</returns>
		// Token: 0x0600077A RID: 1914 RVA: 0x0001987C File Offset: 0x00017A7C
		private ODataCollectionValue ReadAsCollectionValue()
		{
			base.JsonReader.ReadStartArray();
			List<object> list = new List<object>();
			while (base.JsonReader.NodeType != JsonNodeType.EndArray)
			{
				object obj = this.ReadValue();
				list.Add(obj);
			}
			base.JsonReader.ReadEndArray();
			return new ODataCollectionValue
			{
				Items = list,
				TypeName = null
			};
		}
	}
}
