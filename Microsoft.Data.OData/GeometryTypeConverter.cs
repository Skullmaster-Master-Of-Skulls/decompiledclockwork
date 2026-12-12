using System;
using System.Collections.Generic;
using System.Spatial;
using System.Xml;
using Microsoft.Data.OData.Atom;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Handles serialization and deserialization for types derived from Geometry.
	/// This file is currently compiled by ODataLib and Astoria server, because it contains
	///      functionality related to both serialization and deserialization, but deserialization
	///      is not yet integrated into Astoria. Once that integration happens this functionality 
	///      should be fully contained within ODataLib only.
	/// </summary>
	// Token: 0x020001E0 RID: 480
	internal sealed class GeometryTypeConverter : IPrimitiveTypeConverter
	{
		/// <summary>
		/// Create a Geometry instance from the value in an Xml reader.
		/// </summary>
		/// <param name="reader">The Xml reader to use to read the value.</param>
		/// <remarks>In order to be consistent with how we are reading other types of property values elsewhere in the product, the reader
		/// is expected to be placed at the beginning of the element when entering this method. After this method call, the reader will be placed
		/// at the EndElement, such that the next Element will be read in the next Read call. The deserializer that uses this value expects 
		/// the reader to be in these states when entering and leaving the method.
		/// </remarks>
		/// <returns>Geometry instance that was read.</returns>
		// Token: 0x06000ED9 RID: 3801 RVA: 0x00034A74 File Offset: 0x00032C74
		public object TokenizeFromXml(XmlReader reader)
		{
			reader.ReadStartElement();
			Geometry geometry = GmlFormatter.Create().Read<Geometry>(reader);
			reader.SkipInsignificantNodes();
			return geometry;
		}

		/// <summary>
		/// Write the Atom representation of an instance of a primitive type to an XmlWriter.
		/// </summary>
		/// <param name="instance">The instance to write.</param>
		/// <param name="writer">The Xml writer to use to write the instance.</param>
		// Token: 0x06000EDA RID: 3802 RVA: 0x00034A9A File Offset: 0x00032C9A
		public void WriteAtom(object instance, XmlWriter writer)
		{
			((Geometry)instance).SendTo(GmlFormatter.Create().CreateWriter(writer));
		}

		/// <summary>
		/// Write the Verbose Json representation of an instance of a primitive type to a json object.
		/// </summary>
		/// <param name="instance">The instance to write.</param>
		/// <param name="jsonWriter">Instance of JsonWriter.</param>
		/// <param name="typeName">Type name of the instance to write. If the type name is null, the type name will not be written in the payload.</param>
		/// <param name="odataVersion">The OData protocol version to be used for writing payloads.</param>
		// Token: 0x06000EDB RID: 3803 RVA: 0x00034AD0 File Offset: 0x00032CD0
		public void WriteVerboseJson(object instance, IJsonWriter jsonWriter, string typeName, ODataVersion odataVersion)
		{
			IDictionary<string, object> dictionary = GeoJsonObjectFormatter.Create().Write((ISpatial)instance);
			jsonWriter.WriteJsonObjectValue(dictionary, delegate(IJsonWriter jw)
			{
				ODataJsonWriterUtils.WriteMetadataWithTypeName(jw, typeName);
			}, odataVersion);
		}

		/// <summary>
		/// Write the Json Lite representation of an instance of a primitive type to a json object.
		/// </summary>
		/// <param name="instance">The instance to write.</param>
		/// <param name="jsonWriter">Instance of JsonWriter.</param>
		/// <param name="odataVersion">The OData protocol version to be used for writing payloads.</param>
		// Token: 0x06000EDC RID: 3804 RVA: 0x00034B10 File Offset: 0x00032D10
		public void WriteJsonLight(object instance, IJsonWriter jsonWriter, ODataVersion odataVersion)
		{
			IDictionary<string, object> dictionary = GeoJsonObjectFormatter.Create().Write((ISpatial)instance);
			jsonWriter.WriteJsonObjectValue(dictionary, null, odataVersion);
		}
	}
}
