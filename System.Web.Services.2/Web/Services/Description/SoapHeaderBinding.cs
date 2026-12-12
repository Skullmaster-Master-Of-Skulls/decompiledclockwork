using System;
using System.ComponentModel;
using System.Web.Services.Configuration;
using System.Xml;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Represents an extensibility element added to an <see cref="T:System.Web.Services.Description.InputBinding" /> or an <see cref="T:System.Web.Services.Description.OutputBinding" /> within an XML Web service.</summary>
	// Token: 0x0200008E RID: 142
	[XmlFormatExtension("header", "http://schemas.xmlsoap.org/wsdl/soap/", typeof(InputBinding), typeof(OutputBinding))]
	public class SoapHeaderBinding : ServiceDescriptionFormatExtension
	{
		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Web.Services.Description.SoapHeaderBinding" /> instance is mapped to a specific property in generated proxy classes.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.Services.Description.SoapHeaderBinding" /> maps to a specific property; otherwise <see langword="false" />.</returns>
		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060004EC RID: 1260 RVA: 0x0002AE5B File Offset: 0x0002905B
		// (set) Token: 0x060004ED RID: 1261 RVA: 0x0002AE63 File Offset: 0x00029063
		[XmlIgnore]
		public bool MapToProperty
		{
			get
			{
				return this.mapToProperty;
			}
			set
			{
				this.mapToProperty = value;
			}
		}

		/// <summary>Gets or sets a value specifying the name of the <see cref="T:System.Web.Services.Description.Message" /> within the XML Web service to which the <see cref="T:System.Web.Services.Description.SoapHeaderBinding" /> applies.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlQualifiedName" /> representing the name of the <see cref="T:System.Web.Services.Description.Message" />.</returns>
		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x0002AE6C File Offset: 0x0002906C
		// (set) Token: 0x060004EF RID: 1263 RVA: 0x0002AE74 File Offset: 0x00029074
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

		/// <summary>Gets or sets a value indicating to which <see cref="T:System.Web.Services.Description.MessagePart" /> within the XML Web service the <see cref="T:System.Web.Services.Description.SoapHeaderBinding" /> applies.</summary>
		/// <returns>A string representing the name of the <see cref="T:System.Web.Services.Description.MessagePart" /> to which the <see cref="T:System.Web.Services.Description.SoapHeaderBinding" /> applies.</returns>
		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x0002AE7D File Offset: 0x0002907D
		// (set) Token: 0x060004F1 RID: 1265 RVA: 0x0002AE85 File Offset: 0x00029085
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

		/// <summary>Specifies whether the header is encoded using rules specified by the <see cref="P:System.Web.Services.Description.SoapHeaderBinding.Encoding" /> property, or is encapsulated within a concrete XML schema.</summary>
		/// <returns>One of the <see cref="T:System.Web.Services.Description.SoapBindingUse" /> values. The default is <see langword="Default" />.</returns>
		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x0002AE8E File Offset: 0x0002908E
		// (set) Token: 0x060004F3 RID: 1267 RVA: 0x0002AE96 File Offset: 0x00029096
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

		/// <summary>Gets or sets a URI representing the encoding style used to encode the SOAP header.</summary>
		/// <returns>A string containing a URI. The default value is an empty string ("").</returns>
		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x0002AE9F File Offset: 0x0002909F
		// (set) Token: 0x060004F5 RID: 1269 RVA: 0x0002AEB5 File Offset: 0x000290B5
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

		/// <summary>Get or sets the URI representing the location of the specification for encoding of content not specifically defined by the <see cref="P:System.Web.Services.Description.SoapHeaderBinding.Encoding" /> property.</summary>
		/// <returns>A string representing a URI.</returns>
		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x0002AEBE File Offset: 0x000290BE
		// (set) Token: 0x060004F7 RID: 1271 RVA: 0x0002AED4 File Offset: 0x000290D4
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

		/// <summary>Gets or sets the extension type controlling the output in a WSDL document for the <see langword="headerfault" /> XML element of a SOAP header.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Description.SoapHeaderFaultBinding" /> representing the SOAP header types used to transmit error information.</returns>
		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x0002AEDD File Offset: 0x000290DD
		// (set) Token: 0x060004F9 RID: 1273 RVA: 0x0002AEE5 File Offset: 0x000290E5
		[XmlElement("headerfault")]
		public SoapHeaderFaultBinding Fault
		{
			get
			{
				return this.fault;
			}
			set
			{
				this.fault = value;
			}
		}

		// Token: 0x04000412 RID: 1042
		private XmlQualifiedName message = XmlQualifiedName.Empty;

		// Token: 0x04000413 RID: 1043
		private string part;

		// Token: 0x04000414 RID: 1044
		private SoapBindingUse use;

		// Token: 0x04000415 RID: 1045
		private string encoding;

		// Token: 0x04000416 RID: 1046
		private string ns;

		// Token: 0x04000417 RID: 1047
		private bool mapToProperty;

		// Token: 0x04000418 RID: 1048
		private SoapHeaderFaultBinding fault;
	}
}
