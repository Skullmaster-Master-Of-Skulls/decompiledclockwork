using System;
using System.Web.Services.Configuration;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Represents an extensibility element added to an <see cref="T:System.Web.Services.Description.OperationBinding" /> within an XML Web service. This class cannot be inherited.</summary>
	// Token: 0x0200002D RID: 45
	[XmlFormatExtension("operation", "http://schemas.xmlsoap.org/wsdl/http/", typeof(OperationBinding))]
	public sealed class HttpOperationBinding : ServiceDescriptionFormatExtension
	{
		/// <summary>Gets or sets the URL relative to the location specified by the <see cref="T:System.Web.Services.Description.HttpAddressBinding" />, within the Web Services Description Language (WSDL) document, of the operation supported by the <see cref="T:System.Web.Services.Description.HttpOperationBinding" />.</summary>
		/// <returns>An unencoded string representing the relative path. The default value is an empty string ("").</returns>
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600014A RID: 330 RVA: 0x00005895 File Offset: 0x00003A95
		// (set) Token: 0x0600014B RID: 331 RVA: 0x000058AB File Offset: 0x00003AAB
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

		// Token: 0x0400024D RID: 589
		private string location;
	}
}
