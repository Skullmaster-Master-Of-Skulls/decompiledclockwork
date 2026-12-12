using System;
using System.Xml;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines a delegate that is used to allow applications to emit custom XML when SOAP requests are sent to Exchange.
	/// </summary>
	/// <param name="writer">The XmlWriter to use to emit the custom XML.</param>
	// Token: 0x0200028D RID: 653
	// (Invoke) Token: 0x0600172C RID: 5932
	public delegate void CustomXmlSerializationDelegate(XmlWriter writer);
}
