using System;
using System.Web.Services.Description;

namespace System.Web.Services.Protocols
{
	/// <summary>Applying the <see cref="T:System.Web.Services.Protocols.SoapDocumentMethodAttribute" /> to a method specifies that SOAP messages to and from the method use <see langword="Document" /> formatting.</summary>
	// Token: 0x020000FE RID: 254
	[AttributeUsage(AttributeTargets.Method)]
	public sealed class SoapDocumentMethodAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.SoapDocumentMethodAttribute" /> class.</summary>
		// Token: 0x06000894 RID: 2196 RVA: 0x000028E7 File Offset: 0x00000AE7
		public SoapDocumentMethodAttribute()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.SoapDocumentMethodAttribute" /> class, setting the <see cref="P:System.Web.Services.Protocols.SoapDocumentMethodAttribute.Action" /> property to the value of the <paramref name="action" /> parameter.</summary>
		/// <param name="action">The <see langword="SOAPAction" /> HTTP header field of the SOAP request. Sets the <see cref="P:System.Web.Services.Protocols.SoapDocumentMethodAttribute.Action" /> property. </param>
		// Token: 0x06000895 RID: 2197 RVA: 0x0003EF69 File Offset: 0x0003D169
		public SoapDocumentMethodAttribute(string action)
		{
			this.action = action;
		}

		/// <summary>Gets or sets the <see langword="SOAPAction" /> HTTP header field of the SOAP request.</summary>
		/// <returns>The <see langword="SOAPAction" /> HTTP header field of the SOAP request. The default is http://tempuri.org/MethodName, where MethodName is the name of the XML Web service method.</returns>
		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000896 RID: 2198 RVA: 0x0003EF78 File Offset: 0x0003D178
		// (set) Token: 0x06000897 RID: 2199 RVA: 0x0003EF80 File Offset: 0x0003D180
		public string Action
		{
			get
			{
				return this.action;
			}
			set
			{
				this.action = value;
			}
		}

		/// <summary>Gets or sets whether an XML Web service client waits for the Web server to finish processing an XML Web service method.</summary>
		/// <returns>
		///     <see langword="true" /> if the XML Web service client does not wait for the Web server to completely process an XML Web service method. The default value is <see langword="false" />.</returns>
		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000898 RID: 2200 RVA: 0x0003EF89 File Offset: 0x0003D189
		// (set) Token: 0x06000899 RID: 2201 RVA: 0x0003EF91 File Offset: 0x0003D191
		public bool OneWay
		{
			get
			{
				return this.oneWay;
			}
			set
			{
				this.oneWay = value;
			}
		}

		/// <summary>Gets or sets the namespace associated with the SOAP request for an XML Web service method.</summary>
		/// <returns>The XML namespace associated with the SOAP request for an XML Web service method. The default is http://tempuri.org/.</returns>
		// Token: 0x17000242 RID: 578
		// (get) Token: 0x0600089A RID: 2202 RVA: 0x0003EF9A File Offset: 0x0003D19A
		// (set) Token: 0x0600089B RID: 2203 RVA: 0x0003EFA2 File Offset: 0x0003D1A2
		public string RequestNamespace
		{
			get
			{
				return this.requestNamespace;
			}
			set
			{
				this.requestNamespace = value;
			}
		}

		/// <summary>Gets or sets the XML namespace associated with the SOAP response for an XML Web service method.</summary>
		/// <returns>The XML namespace associated with the SOAP response for an XML Web service method. The default is http://tempuri.org/.</returns>
		// Token: 0x17000243 RID: 579
		// (get) Token: 0x0600089C RID: 2204 RVA: 0x0003EFAB File Offset: 0x0003D1AB
		// (set) Token: 0x0600089D RID: 2205 RVA: 0x0003EFB3 File Offset: 0x0003D1B3
		public string ResponseNamespace
		{
			get
			{
				return this.responseNamespace;
			}
			set
			{
				this.responseNamespace = value;
			}
		}

		/// <summary>Gets or sets the XML element associated with the SOAP request for an XML Web service method, which is defined in a service description as an operation.</summary>
		/// <returns>The XML element associated with the SOAP request for an XML Web service method, which is defined in an service description as an operation. The default value is the name of the XML Web service method.</returns>
		// Token: 0x17000244 RID: 580
		// (get) Token: 0x0600089E RID: 2206 RVA: 0x0003EFBC File Offset: 0x0003D1BC
		// (set) Token: 0x0600089F RID: 2207 RVA: 0x0003EFD2 File Offset: 0x0003D1D2
		public string RequestElementName
		{
			get
			{
				if (this.requestName != null)
				{
					return this.requestName;
				}
				return string.Empty;
			}
			set
			{
				this.requestName = value;
			}
		}

		/// <summary>Gets or sets the XML element associated with the SOAP response for an XML Web service method.</summary>
		/// <returns>The XML element associated with the SOAP request for an XML Web service method. The default value is WebServiceNameResult, where WebServiceName is the name of the XML Web service method.</returns>
		// Token: 0x17000245 RID: 581
		// (get) Token: 0x060008A0 RID: 2208 RVA: 0x0003EFDB File Offset: 0x0003D1DB
		// (set) Token: 0x060008A1 RID: 2209 RVA: 0x0003EFF1 File Offset: 0x0003D1F1
		public string ResponseElementName
		{
			get
			{
				if (this.responseName != null)
				{
					return this.responseName;
				}
				return string.Empty;
			}
			set
			{
				this.responseName = value;
			}
		}

		/// <summary>Gets or sets the parameter formatting for an XML Web service method within the XML portion of a SOAP message.</summary>
		/// <returns>The <see cref="T:System.Web.Services.Description.SoapBindingUse" /> for the XML Web service method. The default is <see cref="F:System.Web.Services.Description.SoapBindingUse.Literal" />.</returns>
		// Token: 0x17000246 RID: 582
		// (get) Token: 0x060008A2 RID: 2210 RVA: 0x0003EFFA File Offset: 0x0003D1FA
		// (set) Token: 0x060008A3 RID: 2211 RVA: 0x0003F002 File Offset: 0x0003D202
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

		/// <summary>Gets or sets whether parameters are encapsulated within a single XML element beneath the <see langword="Body" /> element in the XML portion of a SOAP message.</summary>
		/// <returns>The <see cref="T:System.Web.Services.Protocols.SoapParameterStyle" /> for SOAP messages sent to and from an XML Web service method. The default value is <see cref="F:System.Web.Services.Protocols.SoapParameterStyle.Wrapped" />.</returns>
		// Token: 0x17000247 RID: 583
		// (get) Token: 0x060008A4 RID: 2212 RVA: 0x0003F00B File Offset: 0x0003D20B
		// (set) Token: 0x060008A5 RID: 2213 RVA: 0x0003F013 File Offset: 0x0003D213
		public SoapParameterStyle ParameterStyle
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

		/// <summary>Gets or sets the binding an XML Web service method is implementing an operation for.</summary>
		/// <returns>The binding an XML Web service method is implementing an operation for. The default is the name of the XML Web service with "Soap" appended.</returns>
		// Token: 0x17000248 RID: 584
		// (get) Token: 0x060008A6 RID: 2214 RVA: 0x0003F01C File Offset: 0x0003D21C
		// (set) Token: 0x060008A7 RID: 2215 RVA: 0x0003F032 File Offset: 0x0003D232
		public string Binding
		{
			get
			{
				if (this.binding != null)
				{
					return this.binding;
				}
				return string.Empty;
			}
			set
			{
				this.binding = value;
			}
		}

		// Token: 0x0400055B RID: 1371
		private string action;

		// Token: 0x0400055C RID: 1372
		private string requestName;

		// Token: 0x0400055D RID: 1373
		private string responseName;

		// Token: 0x0400055E RID: 1374
		private string requestNamespace;

		// Token: 0x0400055F RID: 1375
		private string responseNamespace;

		// Token: 0x04000560 RID: 1376
		private bool oneWay;

		// Token: 0x04000561 RID: 1377
		private SoapBindingUse use;

		// Token: 0x04000562 RID: 1378
		private SoapParameterStyle style;

		// Token: 0x04000563 RID: 1379
		private string binding;
	}
}
