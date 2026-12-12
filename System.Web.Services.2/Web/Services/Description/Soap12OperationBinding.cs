using System;
using System.ComponentModel;
using System.Web.Services.Configuration;
using System.Web.Services.Protocols;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Represents a service description format extension applied to an <see cref="T:System.Web.Services.Description.OperationBinding" /> when an XML Web service supports the SOAP protocol version 1.2. This class cannot be inherited.</summary>
	// Token: 0x0200007F RID: 127
	[XmlFormatExtension("operation", "http://schemas.xmlsoap.org/wsdl/soap12/", typeof(OperationBinding))]
	public sealed class Soap12OperationBinding : SoapOperationBinding
	{
		/// <summary>Gets or sets a value indicating whether an XML Web service anticipates requiring the <see langword="SOAPAction" /> HTTP header.</summary>
		/// <returns>
		///     <see langword="true" /> if an XML Web service anticipates requiring the <see langword="SOAPAction" /> HTTP header; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x0002A688 File Offset: 0x00028888
		// (set) Token: 0x060004A6 RID: 1190 RVA: 0x0002A690 File Offset: 0x00028890
		[XmlAttribute("soapActionRequired")]
		[DefaultValue(false)]
		public bool SoapActionRequired
		{
			get
			{
				return this.soapActionRequired;
			}
			set
			{
				this.soapActionRequired = value;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x0002A699 File Offset: 0x00028899
		// (set) Token: 0x060004A8 RID: 1192 RVA: 0x0002A6A1 File Offset: 0x000288A1
		internal SoapReflectedMethod Method
		{
			get
			{
				return this.method;
			}
			set
			{
				this.method = value;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x0002A6AA File Offset: 0x000288AA
		// (set) Token: 0x060004AA RID: 1194 RVA: 0x0002A6B2 File Offset: 0x000288B2
		internal Soap12OperationBinding DuplicateBySoapAction
		{
			get
			{
				return this.duplicateBySoapAction;
			}
			set
			{
				this.duplicateBySoapAction = value;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x0002A6BB File Offset: 0x000288BB
		// (set) Token: 0x060004AC RID: 1196 RVA: 0x0002A6C3 File Offset: 0x000288C3
		internal Soap12OperationBinding DuplicateByRequestElement
		{
			get
			{
				return this.duplicateByRequestElement;
			}
			set
			{
				this.duplicateByRequestElement = value;
			}
		}

		// Token: 0x040003F2 RID: 1010
		private bool soapActionRequired;

		// Token: 0x040003F3 RID: 1011
		private Soap12OperationBinding duplicateBySoapAction;

		// Token: 0x040003F4 RID: 1012
		private Soap12OperationBinding duplicateByRequestElement;

		// Token: 0x040003F5 RID: 1013
		private SoapReflectedMethod method;
	}
}
