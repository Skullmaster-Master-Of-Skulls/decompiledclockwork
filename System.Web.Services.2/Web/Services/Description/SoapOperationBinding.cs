using System;
using System.ComponentModel;
using System.Web.Services.Configuration;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Represents an extension added to an <see cref="T:System.Web.Services.Description.OperationBinding" /> within an XML Web service.</summary>
	// Token: 0x0200008A RID: 138
	[XmlFormatExtension("operation", "http://schemas.xmlsoap.org/wsdl/soap/", typeof(OperationBinding))]
	public class SoapOperationBinding : ServiceDescriptionFormatExtension
	{
		/// <summary>Gets or sets the URI for the SOAP header.</summary>
		/// <returns>A string containing the URI for the SOAP header.</returns>
		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060004D3 RID: 1235 RVA: 0x0002ACF3 File Offset: 0x00028EF3
		// (set) Token: 0x060004D4 RID: 1236 RVA: 0x0002AD09 File Offset: 0x00028F09
		[XmlAttribute("soapAction")]
		public string SoapAction
		{
			get
			{
				if (this.soapAction != null)
				{
					return this.soapAction;
				}
				return string.Empty;
			}
			set
			{
				this.soapAction = value;
			}
		}

		/// <summary>Gets or sets the type of SOAP binding used by the <see cref="T:System.Web.Services.Description.SoapOperationBinding" />.</summary>
		/// <returns>One of the <see cref="T:System.Web.Services.Description.SoapBindingStyle" /> values. The default is <see langword="Document" />.</returns>
		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x0002AD12 File Offset: 0x00028F12
		// (set) Token: 0x060004D6 RID: 1238 RVA: 0x0002AD1A File Offset: 0x00028F1A
		[XmlAttribute("style")]
		[DefaultValue(SoapBindingStyle.Default)]
		public SoapBindingStyle Style
		{
			get
			{
				return this.style;
			}
			set
			{
				this.style = value;
			}
		}

		// Token: 0x04000404 RID: 1028
		private string soapAction;

		// Token: 0x04000405 RID: 1029
		private SoapBindingStyle style;
	}
}
