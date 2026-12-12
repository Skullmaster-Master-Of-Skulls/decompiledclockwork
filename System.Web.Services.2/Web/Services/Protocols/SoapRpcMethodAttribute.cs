using System;
using System.Runtime.InteropServices;
using System.Web.Services.Description;

namespace System.Web.Services.Protocols
{
	/// <summary>Specifies that SOAP messages sent to and from the method use <see langword="RPC" /> formatting.</summary>
	// Token: 0x02000116 RID: 278
	[AttributeUsage(AttributeTargets.Method)]
	public sealed class SoapRpcMethodAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.SoapRpcMethodAttribute" /> class, setting all properties to their default values.</summary>
		// Token: 0x06000971 RID: 2417 RVA: 0x00041BB0 File Offset: 0x0003FDB0
		public SoapRpcMethodAttribute()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.SoapRpcMethodAttribute" /> class, setting the <see cref="P:System.Web.Services.Protocols.SoapRpcMethodAttribute.Action" /> property to the value of the <paramref name="action" /> parameter.</summary>
		/// <param name="action">The intent of the SOAP request. Sets the <see cref="P:System.Web.Services.Protocols.SoapRpcMethodAttribute.Action" /> property. </param>
		// Token: 0x06000972 RID: 2418 RVA: 0x00041BBF File Offset: 0x0003FDBF
		public SoapRpcMethodAttribute(string action)
		{
			this.action = action;
		}

		/// <summary>Gets or sets the <see langword="SOAPAction" /> HTTP header field of the SOAP request.</summary>
		/// <returns>The <see langword="SOAPAction" /> HTTP header field of the SOAP request. The default is http://tempuri.org/MethodName where MethodName is the name of the XML Web service method.</returns>
		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000973 RID: 2419 RVA: 0x00041BD5 File Offset: 0x0003FDD5
		// (set) Token: 0x06000974 RID: 2420 RVA: 0x00041BDD File Offset: 0x0003FDDD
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

		/// <summary>Gets or sets the binding that an XML Web service method implements an operation for.</summary>
		/// <returns>The binding an XML Web service method implements an operation for. The default is the name of the XML Web service with "Soap" appended.</returns>
		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000975 RID: 2421 RVA: 0x00041BE6 File Offset: 0x0003FDE6
		// (set) Token: 0x06000976 RID: 2422 RVA: 0x00041BFC File Offset: 0x0003FDFC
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

		/// <summary>Gets or sets whether an XML Web service client waits for the Web server to finish processing an XML Web service method.</summary>
		/// <returns>
		///     <see langword="true" /> if the XML Web service client does not wait for the Web server to completely process an XML Web service method; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000977 RID: 2423 RVA: 0x00041C05 File Offset: 0x0003FE05
		// (set) Token: 0x06000978 RID: 2424 RVA: 0x00041C0D File Offset: 0x0003FE0D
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

		/// <summary>Gets or sets the XML namespace associated with the SOAP request for an XML Web service method.</summary>
		/// <returns>The XML namespace associated with the SOAP request for an XML Web service method. The default is http://tempuri.org/.</returns>
		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000979 RID: 2425 RVA: 0x00041C16 File Offset: 0x0003FE16
		// (set) Token: 0x0600097A RID: 2426 RVA: 0x00041C1E File Offset: 0x0003FE1E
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
		// Token: 0x17000281 RID: 641
		// (get) Token: 0x0600097B RID: 2427 RVA: 0x00041C27 File Offset: 0x0003FE27
		// (set) Token: 0x0600097C RID: 2428 RVA: 0x00041C2F File Offset: 0x0003FE2F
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

		/// <summary>Gets or sets the XML element associated with the SOAP request for an XML Web service method.</summary>
		/// <returns>The XML element associated with the SOAP request for an XML Web service method. The default value is the name of the XML Web service method.</returns>
		// Token: 0x17000282 RID: 642
		// (get) Token: 0x0600097D RID: 2429 RVA: 0x00041C38 File Offset: 0x0003FE38
		// (set) Token: 0x0600097E RID: 2430 RVA: 0x00041C4E File Offset: 0x0003FE4E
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
		// Token: 0x17000283 RID: 643
		// (get) Token: 0x0600097F RID: 2431 RVA: 0x00041C57 File Offset: 0x0003FE57
		// (set) Token: 0x06000980 RID: 2432 RVA: 0x00041C6D File Offset: 0x0003FE6D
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

		/// <summary>Gets or sets the binding used when invoking the method.</summary>
		/// <returns>A member of the <see cref="T:System.Web.Services.Description.SoapBindingUse" /> enumeration specifying the binding used when invoking the method.</returns>
		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000981 RID: 2433 RVA: 0x00041C76 File Offset: 0x0003FE76
		// (set) Token: 0x06000982 RID: 2434 RVA: 0x00041C7E File Offset: 0x0003FE7E
		[ComVisible(false)]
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

		// Token: 0x040005C5 RID: 1477
		private string action;

		// Token: 0x040005C6 RID: 1478
		private string requestName;

		// Token: 0x040005C7 RID: 1479
		private string responseName;

		// Token: 0x040005C8 RID: 1480
		private string requestNamespace;

		// Token: 0x040005C9 RID: 1481
		private string responseNamespace;

		// Token: 0x040005CA RID: 1482
		private bool oneWay;

		// Token: 0x040005CB RID: 1483
		private string binding;

		// Token: 0x040005CC RID: 1484
		private SoapBindingUse use = SoapBindingUse.Encoded;
	}
}
