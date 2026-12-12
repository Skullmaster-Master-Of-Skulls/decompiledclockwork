using System;
using System.Web.Services.Description;

namespace System.Web.Services.Protocols
{
	/// <summary>Applying the optional <see cref="T:System.Web.Services.Protocols.SoapDocumentServiceAttribute" /> to an XML Web service sets the default format of SOAP requests and responses sent to and from XML Web service methods within the XML Web service.</summary>
	// Token: 0x020000FF RID: 255
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class SoapDocumentServiceAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.SoapDocumentServiceAttribute" /> class setting all properties to their default values.</summary>
		// Token: 0x060008A8 RID: 2216 RVA: 0x000028E7 File Offset: 0x00000AE7
		public SoapDocumentServiceAttribute()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.SoapDocumentServiceAttribute" /> class setting the parameter formatting.</summary>
		/// <param name="use">The parameter formatting of the XML Web service. Sets the <see cref="P:System.Web.Services.Protocols.SoapDocumentServiceAttribute.Use" /> property. </param>
		// Token: 0x060008A9 RID: 2217 RVA: 0x0003F03B File Offset: 0x0003D23B
		public SoapDocumentServiceAttribute(SoapBindingUse use)
		{
			this.use = use;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.SoapDocumentServiceAttribute" /> class that sets the parameter formatting and sets whether parameters are encapsulated within a single XML element, under the <see langword="Body" /> element, in SOAP messages.</summary>
		/// <param name="use">The parameter formatting style. Sets the <see cref="P:System.Web.Services.Protocols.SoapDocumentServiceAttribute.Use" /> property. </param>
		/// <param name="paramStyle">Sets whether parameters are encapsulated within a single XML element, under the <see langword="Body" /> element, in SOAP messages sent to and from XML Web service methods within the XML Web service. Sets the <see cref="P:System.Web.Services.Protocols.SoapDocumentServiceAttribute.ParameterStyle" /> property. </param>
		// Token: 0x060008AA RID: 2218 RVA: 0x0003F04A File Offset: 0x0003D24A
		public SoapDocumentServiceAttribute(SoapBindingUse use, SoapParameterStyle paramStyle)
		{
			this.use = use;
			this.paramStyle = paramStyle;
		}

		/// <summary>Gets or sets the default parameter formatting for an XML Web service.</summary>
		/// <returns>The default <see cref="T:System.Web.Services.Description.SoapBindingUse" /> for the XML Web service. If not set, the default is <see cref="F:System.Web.Services.Description.SoapBindingUse.Literal" />.</returns>
		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060008AB RID: 2219 RVA: 0x0003F060 File Offset: 0x0003D260
		// (set) Token: 0x060008AC RID: 2220 RVA: 0x0003F068 File Offset: 0x0003D268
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

		/// <summary>Gets or sets the default setting that controls whether parameters are encapsulated within a single element following the <see langword="&lt;Body&gt;" /> element in the XML portion of a SOAP message for XML Web service methods of the XML Web service.</summary>
		/// <returns>The default <see cref="T:System.Web.Services.Protocols.SoapParameterStyle" /> for SOAP requests and SOAP responses to and from XML Web service methods within the XML Web service. If not set, the default is <see cref="F:System.Web.Services.Protocols.SoapParameterStyle.Wrapped" />.</returns>
		// Token: 0x1700024A RID: 586
		// (get) Token: 0x060008AD RID: 2221 RVA: 0x0003F071 File Offset: 0x0003D271
		// (set) Token: 0x060008AE RID: 2222 RVA: 0x0003F079 File Offset: 0x0003D279
		public SoapParameterStyle ParameterStyle
		{
			get
			{
				return this.paramStyle;
			}
			set
			{
				this.paramStyle = value;
			}
		}

		/// <summary>Gets or sets how SOAP messages are routed to the XML Web service.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Protocols.SoapServiceRoutingStyle" /> that represents how SOAP messages are routed to the XML Web service. The default value is <see cref="F:System.Web.Services.Protocols.SoapServiceRoutingStyle.SoapAction" />.</returns>
		// Token: 0x1700024B RID: 587
		// (get) Token: 0x060008AF RID: 2223 RVA: 0x0003F082 File Offset: 0x0003D282
		// (set) Token: 0x060008B0 RID: 2224 RVA: 0x0003F08A File Offset: 0x0003D28A
		public SoapServiceRoutingStyle RoutingStyle
		{
			get
			{
				return this.routingStyle;
			}
			set
			{
				this.routingStyle = value;
			}
		}

		// Token: 0x04000564 RID: 1380
		private SoapBindingUse use;

		// Token: 0x04000565 RID: 1381
		private SoapParameterStyle paramStyle;

		// Token: 0x04000566 RID: 1382
		private SoapServiceRoutingStyle routingStyle;
	}
}
