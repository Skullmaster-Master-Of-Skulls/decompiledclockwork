using System;

namespace System.Xml.Serialization
{
	/// <summary>Delegate that is used by the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class for serialization of types from SOAP-encoded, non-root XML data. </summary>
	/// <param name="o">The object being serialized.</param>
	// Token: 0x020001B1 RID: 433
	// (Invoke) Token: 0x06001DD0 RID: 7632
	public delegate void XmlSerializationWriteCallback(object o);
}
