using System;
using System.Web.Services.Configuration;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Represents an extensibility element added to a <see cref="T:System.Web.Services.Description.Port" /> within an XML Web service. This class cannot be inherited.</summary>
	// Token: 0x0200002B RID: 43
	[XmlFormatExtension("address", "http://schemas.xmlsoap.org/wsdl/http/", typeof(Port))]
	public sealed class HttpAddressBinding : ServiceDescriptionFormatExtension
	{
		/// <summary>Gets or sets a value representing the URL of the XML Web service.</summary>
		/// <returns>A string specifying the URI for the <see cref="T:System.Web.Services.Description.Port" />. The default value is an empty string ("").</returns>
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000144 RID: 324 RVA: 0x0000585D File Offset: 0x00003A5D
		// (set) Token: 0x06000145 RID: 325 RVA: 0x00005873 File Offset: 0x00003A73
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

		// Token: 0x0400024A RID: 586
		private string location;
	}
}
