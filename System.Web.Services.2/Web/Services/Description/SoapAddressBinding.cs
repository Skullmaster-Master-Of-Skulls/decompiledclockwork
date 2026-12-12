using System;
using System.Web.Services.Configuration;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Represents an extensibility element added to a <see cref="T:System.Web.Services.Description.Port" /> within an XML Web service.</summary>
	// Token: 0x02000090 RID: 144
	[XmlFormatExtension("address", "http://schemas.xmlsoap.org/wsdl/soap/", typeof(Port))]
	public class SoapAddressBinding : ServiceDescriptionFormatExtension
	{
		/// <summary>Gets or sets a value representing the URI for the <see cref="T:System.Web.Services.Description.Port" /> to which the <see cref="T:System.Web.Services.Description.SoapAddressBinding" /> applies.</summary>
		/// <returns>A string containing a URI. The default value is an empty string ("").</returns>
		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x0002AF85 File Offset: 0x00029185
		// (set) Token: 0x06000507 RID: 1287 RVA: 0x0002AF9B File Offset: 0x0002919B
		[XmlAttribute("location")]
		public string Location
		{
			get
			{
				if (this.location != null)
				{
					return this.location;
				}
				return string.Empty;
			}
			set
			{
				this.location = value;
			}
		}

		// Token: 0x0400041E RID: 1054
		private string location;
	}
}
