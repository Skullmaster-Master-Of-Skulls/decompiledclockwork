using System;
using System.ComponentModel;
using System.Web.Services.Configuration;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Represents an extensibility element added to a <see cref="T:System.Web.Services.Description.FaultBinding" /> within an XML Web service.</summary>
	// Token: 0x0200008D RID: 141
	[XmlFormatExtension("fault", "http://schemas.xmlsoap.org/wsdl/soap/", typeof(FaultBinding))]
	public class SoapFaultBinding : ServiceDescriptionFormatExtension
	{
		/// <summary>Specifies whether the fault message is encoded using rules specified by the <see cref="P:System.Web.Services.Description.SoapFaultBinding.Encoding" /> property, or is encapsulated within a concrete XML schema.</summary>
		/// <returns>One of the <see cref="T:System.Web.Services.Description.SoapBindingUse" /> values. The default is <see langword="Default" />.</returns>
		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x0002ADFB File Offset: 0x00028FFB
		// (set) Token: 0x060004E4 RID: 1252 RVA: 0x0002AE03 File Offset: 0x00029003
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

		/// <summary>Gets or sets the value of the name attribute that relates the soap fault to the wsdl fault defined for the specified operation.</summary>
		/// <returns>A <see cref="T:System.String" /> object that contains the name attribute that relates the soap fault to the wsdl fault defined for the operation.</returns>
		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060004E5 RID: 1253 RVA: 0x0002AE0C File Offset: 0x0002900C
		// (set) Token: 0x060004E6 RID: 1254 RVA: 0x0002AE14 File Offset: 0x00029014
		[XmlAttribute("name")]
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		/// <summary>Get or sets the URI representing the location of the specification for encoding of content not specifically defined by the <see cref="P:System.Web.Services.Description.SoapFaultBinding.Encoding" /> property.</summary>
		/// <returns>A string representing a URI.</returns>
		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x0002AE1D File Offset: 0x0002901D
		// (set) Token: 0x060004E8 RID: 1256 RVA: 0x0002AE33 File Offset: 0x00029033
		[XmlAttribute("namespace")]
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

		/// <summary>Gets or sets a URI representing the encoding style used to encode the SOAP fault message.</summary>
		/// <returns>A string containing a URI. The default value is an empty string ("").</returns>
		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x0002AE3C File Offset: 0x0002903C
		// (set) Token: 0x060004EA RID: 1258 RVA: 0x0002AE52 File Offset: 0x00029052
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

		// Token: 0x0400040E RID: 1038
		private SoapBindingUse use;

		// Token: 0x0400040F RID: 1039
		private string ns;

		// Token: 0x04000410 RID: 1040
		private string encoding;

		// Token: 0x04000411 RID: 1041
		private string name;
	}
}
