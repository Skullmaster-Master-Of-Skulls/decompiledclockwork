using System;
using System.Xml;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Interface used for serialization and deserialization of primitive types.
	/// </summary>
	// Token: 0x020001DF RID: 479
	internal interface IPrimitiveTypeConverter
	{
		/// <summary>
		/// Create an instance of a primitive type from the value in an Xml reader.
		/// </summary>
		/// <param name="reader">The Xml reader to use to read the value.</param>
		/// <returns>An instance of the primitive type.</returns>
		// Token: 0x06000ED5 RID: 3797
		object TokenizeFromXml(XmlReader reader);

		/// <summary>
		/// Write the Atom representation of an instance of a primitive type to an XmlWriter.
		/// </summary>
		/// <param name="instance">The instance to write.</param>
		/// <param name="writer">The Xml writer to use to write the instance.</param>
		// Token: 0x06000ED6 RID: 3798
		void WriteAtom(object instance, XmlWriter writer);

		/// <summary>
		/// Write the Verbose Json representation of an instance of a primitive type to a json writer.
		/// </summary>
		/// <param name="instance">The instance to write.</param>
		/// <param name="jsonWriter">Instance of JsonWriter.</param>
		/// <param name="typeName">Type name of the instance to write. If the type name is null, the type name will not be written in the payload.</param>
		/// <param name="odataVersion">The OData protocol version to be used for writing payloads.</param>
		// Token: 0x06000ED7 RID: 3799
		void WriteVerboseJson(object instance, IJsonWriter jsonWriter, string typeName, ODataVersion odataVersion);

		/// <summary>
		/// Write the Json Lite representation of an instance of a primitive type to a json writer.
		/// </summary>
		/// <param name="instance">The instance to write.</param>
		/// <param name="jsonWriter">Instance of JsonWriter.</param>
		/// <param name="odataVersion">The OData protocol version to be used for writing payloads.</param>
		// Token: 0x06000ED8 RID: 3800
		void WriteJsonLight(object instance, IJsonWriter jsonWriter, ODataVersion odataVersion);
	}
}
