using System;
using System.Web.Services.Configuration;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Represents an extensibility element added to a <see cref="T:System.Web.Services.Description.Binding" /> within an XML Web service. This class cannot be inherited.</summary>
	// Token: 0x0200002C RID: 44
	[XmlFormatExtension("binding", "http://schemas.xmlsoap.org/wsdl/http/", typeof(Binding))]
	[XmlFormatExtensionPrefix("http", "http://schemas.xmlsoap.org/wsdl/http/")]
	public sealed class HttpBinding : ServiceDescriptionFormatExtension
	{
		/// <summary>Gets or sets a value indicating whether the HTTP request will be made using the "GET" or "POST" method.</summary>
		/// <returns>A string containing one of two possible values, "GET" or "POST". The default value is an empty string ("").</returns>
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00005884 File Offset: 0x00003A84
		// (set) Token: 0x06000148 RID: 328 RVA: 0x0000588C File Offset: 0x00003A8C
		[XmlAttribute("verb")]
		public string Verb
		{
			get
			{
				return this.verb;
			}
			set
			{
				this.verb = value;
			}
		}

		// Token: 0x0400024B RID: 587
		private string verb;

		/// <summary>Specifies the URI for the XML namespace representing the HTTP transport for use with SOAP. This field is constant.</summary>
		// Token: 0x0400024C RID: 588
		public const string Namespace = "http://schemas.xmlsoap.org/wsdl/http/";
	}
}
