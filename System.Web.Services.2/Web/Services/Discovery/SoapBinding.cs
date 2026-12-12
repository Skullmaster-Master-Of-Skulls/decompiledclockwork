using System;
using System.Xml;
using System.Xml.Serialization;

namespace System.Web.Services.Discovery
{
	/// <summary>Represents a SOAP binding in a discovery document. This class cannot be inherited.</summary>
	// Token: 0x020000C1 RID: 193
	[XmlRoot("soap", Namespace = "http://schemas.xmlsoap.org/disco/soap/")]
	public sealed class SoapBinding
	{
		/// <summary>Gets or sets the URL of the XML Web service implementing the SOAP binding.</summary>
		/// <returns>The URL of the XML Web service implementing the SOAP binding. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x000364D0 File Offset: 0x000346D0
		// (set) Token: 0x060006B9 RID: 1721 RVA: 0x000364D8 File Offset: 0x000346D8
		[XmlAttribute("address")]
		public string Address
		{
			get
			{
				return this.address;
			}
			set
			{
				if (value == null)
				{
					this.address = "";
					return;
				}
				this.address = value;
			}
		}

		/// <summary>Gets or sets the XML qualified name of the SOAP binding implemented by the XML Web service.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlQualifiedName" /> of the SOAP binding implemented by the XML Web service.</returns>
		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060006BA RID: 1722 RVA: 0x000364F0 File Offset: 0x000346F0
		// (set) Token: 0x060006BB RID: 1723 RVA: 0x000364F8 File Offset: 0x000346F8
		[XmlAttribute("binding")]
		public XmlQualifiedName Binding
		{
			get
			{
				return this.binding;
			}
			set
			{
				this.binding = value;
			}
		}

		/// <summary>The XML namespace of the element that specifies a SOAP binding within a discovery document.</summary>
		// Token: 0x040004A8 RID: 1192
		public const string Namespace = "http://schemas.xmlsoap.org/disco/soap/";

		// Token: 0x040004A9 RID: 1193
		private XmlQualifiedName binding;

		// Token: 0x040004AA RID: 1194
		private string address = "";
	}
}
