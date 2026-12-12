using System;
using System.Runtime.InteropServices;

namespace System.Web.Services.Protocols
{
	/// <summary>Represents the data in a SOAP request sent or a SOAP response received by an XML Web service client at a specific <see cref="T:System.Web.Services.Protocols.SoapMessageStage" />. This class cannot be inherited.</summary>
	// Token: 0x020000FA RID: 250
	public sealed class SoapClientMessage : SoapMessage
	{
		// Token: 0x0600086B RID: 2155 RVA: 0x0003D528 File Offset: 0x0003B728
		internal SoapClientMessage(SoapHttpClientProtocol protocol, SoapClientMethod method, string url)
		{
			this.method = method;
			this.protocol = protocol;
			this.url = url;
		}

		/// <summary>Gets a value indicating whether the client waits for the server to finish processing an XML Web service method.</summary>
		/// <returns>
		///     <see langword="true" /> if the client does not wait for the server to completely process a method.</returns>
		// Token: 0x17000234 RID: 564
		// (get) Token: 0x0600086C RID: 2156 RVA: 0x0003D545 File Offset: 0x0003B745
		public override bool OneWay
		{
			get
			{
				return this.method.oneWay;
			}
		}

		/// <summary>Gets an instance of the client proxy class, which derives from <see cref="T:System.Web.Services.Protocols.SoapHttpClientProtocol" />.</summary>
		/// <returns>An instance of the client proxy class.</returns>
		// Token: 0x17000235 RID: 565
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x0003D552 File Offset: 0x0003B752
		public SoapHttpClientProtocol Client
		{
			get
			{
				return this.protocol;
			}
		}

		/// <summary>Gets a representation of the method prototype of the XML Web service method for which the SOAP request is intended.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" /> representing the XML Web service method for which the SOAP request is intended.</returns>
		// Token: 0x17000236 RID: 566
		// (get) Token: 0x0600086E RID: 2158 RVA: 0x0003D55A File Offset: 0x0003B75A
		public override LogicalMethodInfo MethodInfo
		{
			get
			{
				return this.method.methodInfo;
			}
		}

		/// <summary>Gets the URL of the XML Web service.</summary>
		/// <returns>The URL of the XML Web service.</returns>
		// Token: 0x17000237 RID: 567
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x0003D567 File Offset: 0x0003B767
		public override string Url
		{
			get
			{
				return this.url;
			}
		}

		/// <summary>Gets the <see langword="SOAPAction" /> HTTP request header field for the SOAP request or SOAP response.</summary>
		/// <returns>The <see langword="SOAPAction" /> HTTP request header field for the SOAP request or SOAP response.</returns>
		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000870 RID: 2160 RVA: 0x0003D56F File Offset: 0x0003B76F
		public override string Action
		{
			get
			{
				return this.method.action;
			}
		}

		/// <summary>Gets the version of the SOAP protocol used to communicate with the XML Web service.</summary>
		/// <returns>One of the <see cref="T:System.Web.Services.Protocols.SoapProtocolVersion" /> values. The default is <see cref="F:System.Web.Services.Protocols.SoapProtocolVersion.Default" />.</returns>
		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000871 RID: 2161 RVA: 0x0003D57C File Offset: 0x0003B77C
		[ComVisible(false)]
		public override SoapProtocolVersion SoapVersion
		{
			get
			{
				if (this.protocol.SoapVersion != SoapProtocolVersion.Default)
				{
					return this.protocol.SoapVersion;
				}
				return SoapProtocolVersion.Soap11;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000872 RID: 2162 RVA: 0x0003D598 File Offset: 0x0003B798
		internal SoapClientMethod Method
		{
			get
			{
				return this.method;
			}
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x0003D5A0 File Offset: 0x0003B7A0
		protected override void EnsureOutStage()
		{
			base.EnsureStage(SoapMessageStage.AfterDeserialize);
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x0003D5A9 File Offset: 0x0003B7A9
		protected override void EnsureInStage()
		{
			base.EnsureStage(SoapMessageStage.BeforeSerialize);
		}

		// Token: 0x0400053F RID: 1343
		private SoapClientMethod method;

		// Token: 0x04000540 RID: 1344
		private SoapHttpClientProtocol protocol;

		// Token: 0x04000541 RID: 1345
		private string url;

		// Token: 0x04000542 RID: 1346
		internal SoapExtension[] initializedExtensions;
	}
}
