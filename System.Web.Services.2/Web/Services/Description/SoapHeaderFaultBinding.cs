using System;
using System.ComponentModel;
using System.Xml;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Represents an extensibility element added to an <see cref="T:System.Web.Services.Description.InputBinding" /> or an <see cref="T:System.Web.Services.Description.OutputBinding" /> within an XML Web service. It specifies the SOAP header types used to transmit error information within the SOAP header.</summary>
	// Token: 0x0200008F RID: 143
	public class SoapHeaderFaultBinding : ServiceDescriptionFormatExtension
	{
		/// <summary>Gets or sets a value specifying the name of the <see cref="T:System.Web.Services.Description.Message" /> within the XML Web service to which the <see cref="T:System.Web.Services.Description.SoapHeaderFaultBinding" /> applies.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlQualifiedName" /> representing the name of the <see cref="T:System.Web.Services.Description.Message" />. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x0002AF01 File Offset: 0x00029101
		// (set) Token: 0x060004FC RID: 1276 RVA: 0x0002AF09 File Offset: 0x00029109
		[XmlAttribute("message")]
		public XmlQualifiedName Message
		{
			get
			{
				return this.message;
			}
			set
			{
				this.message = value;
			}
		}

		/// <summary>Gets or sets a value indicating which <see cref="T:System.Web.Services.Description.MessagePart" /> within the XML Web service the <see cref="T:System.Web.Services.Description.SoapHeaderFaultBinding" /> applies to.</summary>
		/// <returns>The name of the <see cref="T:System.Web.Services.Description.MessagePart" /> to which the <see cref="T:System.Web.Services.Description.SoapHeaderFaultBinding" /> applies.</returns>
		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x0002AF12 File Offset: 0x00029112
		// (set) Token: 0x060004FE RID: 1278 RVA: 0x0002AF1A File Offset: 0x0002911A
		[XmlAttribute("part")]
		public string Part
		{
			get
			{
				return this.part;
			}
			set
			{
				this.part = value;
			}
		}

		/// <summary>Specifies whether the header is encoded using rules specified by the <see cref="P:System.Web.Services.Description.SoapHeaderBinding.Encoding" /> property, or is encapsulated within a concrete schema.</summary>
		/// <returns>One of the <see cref="T:System.Web.Services.Description.SoapBindingUse" /> values. The default is <see langword="Default" />.</returns>
		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x0002AF23 File Offset: 0x00029123
		// (set) Token: 0x06000500 RID: 1280 RVA: 0x0002AF2B File Offset: 0x0002912B
		[XmlAttribute("use")]
		[DefaultValue(SoapBindingUse.Default)]
		public SoapBindingUse Use
		{
			get
			{
				return this.use;
			}
			set
			{
				this.use = value;
			}
		}

		/// <summary>Gets or sets a URI representing the encoding style used to encode the error message for the SOAP header.</summary>
		/// <returns>A string containing a URI. The default value is an empty string ("").</returns>
		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x0002AF34 File Offset: 0x00029134
		// (set) Token: 0x06000502 RID: 1282 RVA: 0x0002AF4A File Offset: 0x0002914A
		[XmlAttribute("encodingStyle")]
		[DefaultValue("")]
		public string Encoding
		{
			get
			{
				if (this.encoding != null)
				{
					return this.encoding;
				}
				return string.Empty;
			}
			set
			{
				this.encoding = value;
			}
		}

		/// <summary>Get or sets a URI representing the location of the specifications for encoding content not specifically defined by the <see cref="P:System.Web.Services.Description.SoapHeaderFaultBinding.Encoding" /> property.</summary>
		/// <returns>Returns a string representing a URI.</returns>
		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000503 RID: 1283 RVA: 0x0002AF53 File Offset: 0x00029153
		// (set) Token: 0x06000504 RID: 1284 RVA: 0x0002AF69 File Offset: 0x00029169
		[XmlAttribute("namespace")]
		[DefaultValue("")]
		public string Namespace
		{
			get
			{
				if (this.ns != null)
				{
					return this.ns;
				}
				return string.Empty;
			}
			set
			{
				this.ns = value;
			}
		}

		// Token: 0x04000419 RID: 1049
		private XmlQualifiedName message = XmlQualifiedName.Empty;

		// Token: 0x0400041A RID: 1050
		private string part;

		// Token: 0x0400041B RID: 1051
		private SoapBindingUse use;

		// Token: 0x0400041C RID: 1052
		private string encoding;

		// Token: 0x0400041D RID: 1053
		private string ns;
	}
}
