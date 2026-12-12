using System;
using System.ComponentModel;
using System.Text;
using System.Web.Services.Configuration;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Represents an extensibility element added to an <see cref="T:System.Web.Services.Description.InputBinding" /> or an <see cref="T:System.Web.Services.Description.OutputBinding" />.</summary>
	// Token: 0x0200008B RID: 139
	[XmlFormatExtension("body", "http://schemas.xmlsoap.org/wsdl/soap/", typeof(InputBinding), typeof(OutputBinding), typeof(MimePart))]
	public class SoapBodyBinding : ServiceDescriptionFormatExtension
	{
		/// <summary>Indicates whether the message parts are encoded using specified encoding rules, or define the concrete schema of the message.</summary>
		/// <returns>One of the <see cref="T:System.Web.Services.Description.SoapBindingUse" /> values. The default is <see langword="Default" />.</returns>
		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x0002AD23 File Offset: 0x00028F23
		// (set) Token: 0x060004D9 RID: 1241 RVA: 0x0002AD2B File Offset: 0x00028F2B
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

		/// <summary>Get or sets the URI representing the location of the specifications for encoding of content not specifically defined by the <see cref="P:System.Web.Services.Description.SoapBodyBinding.Encoding" /> property.</summary>
		/// <returns>A string containing a URI.</returns>
		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x0002AD34 File Offset: 0x00028F34
		// (set) Token: 0x060004DB RID: 1243 RVA: 0x0002AD4A File Offset: 0x00028F4A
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

		/// <summary>Gets or sets a string containing a list of space-delimited URIs. The URIs represent the encoding style (or styles) to be used to encode messages within the SOAP body.</summary>
		/// <returns>A string containing a list of URIs. The default value is an empty string ("").</returns>
		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060004DC RID: 1244 RVA: 0x0002AD53 File Offset: 0x00028F53
		// (set) Token: 0x060004DD RID: 1245 RVA: 0x0002AD69 File Offset: 0x00028F69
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

		/// <summary>Gets or sets a value indicating which parts of the transmitted message appear within the SOAP body portion of the transmission.</summary>
		/// <returns>A space-delimited string containing the appropriate message parts.</returns>
		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060004DE RID: 1246 RVA: 0x0002AD74 File Offset: 0x00028F74
		// (set) Token: 0x060004DF RID: 1247 RVA: 0x0002ADC6 File Offset: 0x00028FC6
		[XmlAttribute("parts")]
		public string PartsString
		{
			get
			{
				if (this.parts == null)
				{
					return null;
				}
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < this.parts.Length; i++)
				{
					if (i > 0)
					{
						stringBuilder.Append(' ');
					}
					stringBuilder.Append(this.parts[i]);
				}
				return stringBuilder.ToString();
			}
			set
			{
				if (value == null)
				{
					this.parts = null;
					return;
				}
				this.parts = value.Split(new char[] { ' ' });
			}
		}

		/// <summary>Gets or sets a value indicating which parts of the transmitted message appear within the SOAP body portion of the transmission.</summary>
		/// <returns>A string array containing the names of the appropriate message parts.</returns>
		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x0002ADEA File Offset: 0x00028FEA
		// (set) Token: 0x060004E1 RID: 1249 RVA: 0x0002ADF2 File Offset: 0x00028FF2
		[XmlIgnore]
		public string[] Parts
		{
			get
			{
				return this.parts;
			}
			set
			{
				this.parts = value;
			}
		}

		// Token: 0x04000406 RID: 1030
		private SoapBindingUse use;

		// Token: 0x04000407 RID: 1031
		private string ns;

		// Token: 0x04000408 RID: 1032
		private string encoding;

		// Token: 0x04000409 RID: 1033
		private string[] parts;
	}
}
