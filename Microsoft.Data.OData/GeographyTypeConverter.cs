using System;
using System.Collections.Generic;
using System.Spatial;
using System.Xml;
using Microsoft.Data.OData.Atom;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Handles serialization and deserialization for types derived from Geography.
	/// </summary>
	// Token: 0x0200021F RID: 543
	internal sealed class GeographyTypeConverter : IPrimitiveTypeConverter
	{
		/// <summary>
		/// Create a geography instance from the value in an Xml reader.
		/// </summary>
		/// <param name="reader">The Xml reader to use to read the value.</param>
		/// <remarks>In order to be consistent with how we are reading other types of property values elsewhere in the product, the reader
		/// is expected to be placed at the beginning of the element when entering this method. After this method call, the reader will be placed
		/// at the EndElement, such that the next Element will be read in the next Read call. The deserializer that uses this value expects 
		/// the reader to be in these states when entering and leaving the method.
		/// </remarks>
		/// <returns>Geography instance that was read.</returns>
		// Token: 0x060010EC RID: 4332 RVA: 0x0003FB2C File Offset: 0x0003DD2C
		public object TokenizeFromXml(XmlReader reader)
		{
			reader.ReadStartElement();
			Geography geography = GmlFormatter.Create().Read<Geography>(reader);
			reader.SkipInsignificantNodes();
			return geography;
		}

		/// <summary>
		/// Write the Atom representation of an instance of a primitive type to an XmlWriter.
		/// </summary>
		/// <param name="instance">The instance to write.</param>
		/// <param name="writer">The Xml writer to use to write the instance.</param>
		// Token: 0x060010ED RID: 4333 RVA: 0x0003FB52 File Offset: 0x0003DD52
		public void WriteAtom(object instance, XmlWriter writer)
		{
			((Geography)instance).SendTo(GmlFormatter.Create().CreateWriter(writer));
		}

		/// <summary>
		/// Write the Verbose Json representation of an instance of a primitive type to a json writer.
		/// </summary>
		/// <param name="instance">The instance to write.</param>
		/// <param name="jsonWriter">Instance of JsonWriter.</param>
		/// <param name="typeName">Type name of the instance to write. If the type name is null, the type name will not be written in the payload.</param>
		/// <param name="odataVersion">The OData protocol version to be used for writing payloads.</param>
		// Token: 0x060010EE RID: 4334 RVA: 0x0003FB88 File Offset: 0x0003DD88
		public void WriteVerboseJson(object instance, IJsonWriter jsonWriter, string typeName, ODataVersion odataVersion)
		{
			IDictionary<string, object> dictionary = GeoJsonObjectFormatter.Create().Write((ISpatial)instance);
			jsonWriter.WriteJsonObjectValue(dictionary, delegate(IJsonWriter jw)
			{
				ODataJsonWriterUtils.WriteMetadataWithTypeName(jw, typeName);
			}, odataVersion);
		}

		/// <summary>
		/// Write the Json Lite representation of an instance of a primitive type to a json writer.
		/// </summary>
		/// <param name="instance">The instance to write.</param>
		/// <param name="jsonWriter">Instance of JsonWriter.</param>
		/// <param name="odataVersion">The OData protocol version to be used for writing payloads.</param>
		// Token: 0x060010EF RID: 4335 RVA: 0x0003FBC8 File Offset: 0x0003DDC8
		public void WriteJsonLight(object instance, IJsonWriter jsonWriter, ODataVersion odataVersion)
		{
			IDictionary<string, object> dictionary = GeoJsonObjectFormatter.Create().Write((ISpatial)instance);
			jsonWriter.WriteJsonObjectValue(dictionary, null, odataVersion);
		}
	}
}
