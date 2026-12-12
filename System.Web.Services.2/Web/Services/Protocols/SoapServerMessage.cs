using System;
using System.Runtime.InteropServices;

namespace System.Web.Services.Protocols
{
	/// <summary>Represents the data in a SOAP request received or a SOAP response sent by an XML Web service method at a specific <see cref="T:System.Web.Services.Protocols.SoapMessageStage" />. This class cannot be inherited.</summary>
	// Token: 0x02000118 RID: 280
	public sealed class SoapServerMessage : SoapMessage
	{
		// Token: 0x06000988 RID: 2440 RVA: 0x00041CB8 File Offset: 0x0003FEB8
		internal SoapServerMessage(SoapServerProtocol protocol)
		{
			this.protocol = protocol;
		}

		/// <summary>Gets a value indicating whether the client waits for the server to finish processing an XML Web service method.</summary>
		/// <returns>
		///     <see langword="true" /> if the client waits for the server to completely process a method; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000989 RID: 2441 RVA: 0x00041CC7 File Offset: 0x0003FEC7
		public override bool OneWay
		{
			get
			{
				return this.protocol.ServerMethod.oneWay;
			}
		}

		/// <summary>Gets the base URL of the XML Web service.</summary>
		/// <returns>The base URL of the XML Web service.</returns>
		// Token: 0x17000288 RID: 648
		// (get) Token: 0x0600098A RID: 2442 RVA: 0x00041CD9 File Offset: 0x0003FED9
		public override string Url
		{
			get
			{
				return RuntimeUtils.EscapeUri(this.protocol.Request.Url);
			}
		}

		/// <summary>Gets the SOAPAction HTTP request header field for the SOAP request or SOAP response.</summary>
		/// <returns>The SOAPAction HTTP request header field for the SOAP request or SOAP response.</returns>
		// Token: 0x17000289 RID: 649
		// (get) Token: 0x0600098B RID: 2443 RVA: 0x00041CF0 File Offset: 0x0003FEF0
		public override string Action
		{
			get
			{
				return this.protocol.ServerMethod.action;
			}
		}

		/// <summary>Gets the version of the SOAP protocol used to communicate with the XML Web service.</summary>
		/// <returns>One of the <see cref="T:System.Web.Services.Protocols.SoapProtocolVersion" /> values. The default is <see cref="F:System.Web.Services.Protocols.SoapProtocolVersion.Default" />.</returns>
		// Token: 0x1700028A RID: 650
		// (get) Token: 0x0600098C RID: 2444 RVA: 0x00041D02 File Offset: 0x0003FF02
		[ComVisible(false)]
		public override SoapProtocolVersion SoapVersion
		{
			get
			{
				return this.protocol.Version;
			}
		}

		/// <summary>Gets the instance of the class handling the method invocation on the Web server.</summary>
		/// <returns>The instance of the class implementing the XML Web service.</returns>
		/// <exception cref="T:System.InvalidOperationException">
		///         <see cref="T:System.Web.Services.Protocols.SoapMessageStage" /> is not <see cref="F:System.Web.Services.Protocols.SoapMessageStage.AfterDeserialize" /> or <see cref="F:System.Web.Services.Protocols.SoapMessageStage.BeforeSerialize" />. </exception>
		// Token: 0x1700028B RID: 651
		// (get) Token: 0x0600098D RID: 2445 RVA: 0x00041D0F File Offset: 0x0003FF0F
		public object Server
		{
			get
			{
				base.EnsureStage((SoapMessageStage)9);
				return this.protocol.Target;
			}
		}

		/// <summary>Gets a representation of the method prototype for the XML Web service method for which the SOAP request is intended.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" /> representing the XML Web service method for which the SOAP request is intended.</returns>
		// Token: 0x1700028C RID: 652
		// (get) Token: 0x0600098E RID: 2446 RVA: 0x00041D24 File Offset: 0x0003FF24
		public override LogicalMethodInfo MethodInfo
		{
			get
			{
				return this.protocol.MethodInfo;
			}
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x0003D5A9 File Offset: 0x0003B7A9
		protected override void EnsureOutStage()
		{
			base.EnsureStage(SoapMessageStage.BeforeSerialize);
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x0003D5A0 File Offset: 0x0003B7A0
		protected override void EnsureInStage()
		{
			base.EnsureStage(SoapMessageStage.AfterDeserialize);
		}

		// Token: 0x040005CF RID: 1487
		private SoapServerProtocol protocol;

		// Token: 0x040005D0 RID: 1488
		internal SoapExtension[] highPriConfigExtensions;

		// Token: 0x040005D1 RID: 1489
		internal SoapExtension[] otherExtensions;

		// Token: 0x040005D2 RID: 1490
		internal SoapExtension[] allExtensions;
	}
}
