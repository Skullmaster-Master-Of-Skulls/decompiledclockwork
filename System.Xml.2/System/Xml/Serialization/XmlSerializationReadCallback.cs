using System;

namespace System.Xml.Serialization
{
	/// <summary>Delegate used by the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class for deserialization of types from SOAP-encoded, non-root XML data. </summary>
	/// <returns>The object returned by the callback.</returns>
	// Token: 0x020001AD RID: 429
	// (Invoke) Token: 0x06001CCE RID: 7374
	public delegate object XmlSerializationReadCallback();
}
