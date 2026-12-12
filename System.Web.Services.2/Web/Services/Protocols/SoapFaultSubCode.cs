using System;
using System.Xml;

namespace System.Web.Services.Protocols
{
	/// <summary>Represents the contents of the optional <see langword="Subcode" /> element of a SOAP fault when SOAP version 1.2 is used to communicate between a client and an XML Web service.</summary>
	// Token: 0x02000105 RID: 261
	[Serializable]
	public class SoapFaultSubCode
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.SoapFaultSubcode" /> class sets the application specific error code.</summary>
		/// <param name="code">An <see cref="T:System.Xml.XmlQualifiedName" /> specifying the application specific error code. Sets the <see cref="P:System.Web.Services.Protocols.SoapFaultSubcode.Code" /> property. </param>
		// Token: 0x060008F0 RID: 2288 RVA: 0x0003F82D File Offset: 0x0003DA2D
		public SoapFaultSubCode(XmlQualifiedName code)
			: this(code, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.SoapFaultSubCode" /> class setting the application specific error code and additional error information.</summary>
		/// <param name="code">An <see cref="T:System.Xml.XmlQualifiedName" /> specifying the application specific error code. Sets the <see cref="P:System.Web.Services.Protocols.SoapFaultSubCode.Code" /> property. </param>
		/// <param name="subCode">A <see cref="T:System.Web.Services.Protocols.SoapFaultSubCode" /> specifying additional application specific error information. Sets the <see cref="P:System.Web.Services.Protocols.SoapFaultSubCode.SubCode" /> property. </param>
		// Token: 0x060008F1 RID: 2289 RVA: 0x0003F837 File Offset: 0x0003DA37
		public SoapFaultSubCode(XmlQualifiedName code, SoapFaultSubCode subCode)
		{
			this.code = code;
			this.subCode = subCode;
		}

		/// <summary>Gets the application specific error code in the form of an XML qualified name.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlQualifiedName" /> representing the application specific error code.</returns>
		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060008F2 RID: 2290 RVA: 0x0003F84D File Offset: 0x0003DA4D
		public XmlQualifiedName Code
		{
			get
			{
				return this.code;
			}
		}

		/// <summary>Gets additional error information contained within a child <see langword="Subcode" /> element.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Protocols.SoapFaultSubcode" /> containing additional error information.</returns>
		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060008F3 RID: 2291 RVA: 0x0003F855 File Offset: 0x0003DA55
		public SoapFaultSubCode SubCode
		{
			get
			{
				return this.subCode;
			}
		}

		// Token: 0x04000580 RID: 1408
		private XmlQualifiedName code;

		// Token: 0x04000581 RID: 1409
		private SoapFaultSubCode subCode;
	}
}
