using System;
using System.Web.Services.Configuration;
using System.Web.Services.Protocols;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000D5 RID: 213
	internal class WebServiceReceiverType : SoapReceiverType
	{
		// Token: 0x060006D7 RID: 1751 RVA: 0x0001E2CD File Offset: 0x0001D2CD
		public WebServiceReceiverType(Type type)
			: base(type)
		{
			this._soapServerType = new SoapServerType(type, this._versionsSupported);
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060006D8 RID: 1752 RVA: 0x0001E2EF File Offset: 0x0001D2EF
		public SoapServerType SoapServerType
		{
			get
			{
				return this._soapServerType;
			}
		}

		// Token: 0x04000569 RID: 1385
		private SoapServerType _soapServerType;

		// Token: 0x0400056A RID: 1386
		private WebServiceProtocols _versionsSupported = WebServiceProtocols.HttpSoap;
	}
}
