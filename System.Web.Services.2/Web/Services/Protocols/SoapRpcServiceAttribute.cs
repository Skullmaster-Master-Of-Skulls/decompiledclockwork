using System;
using System.Runtime.InteropServices;
using System.Web.Services.Description;

namespace System.Web.Services.Protocols
{
	/// <summary>Sets the default format of SOAP requests and responses sent to and from XML Web service methods within the XML Web service.</summary>
	// Token: 0x02000117 RID: 279
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class SoapRpcServiceAttribute : Attribute
	{
		/// <summary>Gets or sets how SOAP messages are routed to the XML Web service.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Protocols.SoapServiceRoutingStyle" /> that represents how SOAP messages are routed to the XML Web service. The default value is <see cref="F:System.Web.Services.Protocols.SoapServiceRoutingStyle.SoapAction" />.</returns>
		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000984 RID: 2436 RVA: 0x00041C96 File Offset: 0x0003FE96
		// (set) Token: 0x06000985 RID: 2437 RVA: 0x00041C9E File Offset: 0x0003FE9E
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

		/// <summary>Gets or sets the binding used when invoking the Web service's methods.</summary>
		/// <returns>A member of the <see cref="T:System.Web.Services.Description.SoapBindingUse" /> enumeration specifying the binding used when invoking the Web service's methods.</returns>
		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000986 RID: 2438 RVA: 0x00041CA7 File Offset: 0x0003FEA7
		// (set) Token: 0x06000987 RID: 2439 RVA: 0x00041CAF File Offset: 0x0003FEAF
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

		// Token: 0x040005CD RID: 1485
		private SoapServiceRoutingStyle routingStyle;

		// Token: 0x040005CE RID: 1486
		private SoapBindingUse use = SoapBindingUse.Encoded;
	}
}
