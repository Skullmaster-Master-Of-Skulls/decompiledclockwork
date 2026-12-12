using System;

namespace System.Web.Services.Protocols
{
	// Token: 0x020000CD RID: 205
	internal class DiscoveryServerProtocolFactory : ServerProtocolFactory
	{
		// Token: 0x0600073B RID: 1851 RVA: 0x00037C2C File Offset: 0x00035E2C
		protected override ServerProtocol CreateIfRequestCompatible(HttpRequest request)
		{
			if (request.PathInfo.Length > 0)
			{
				return null;
			}
			if (request.HttpMethod != "GET")
			{
				return new UnsupportedRequestProtocol(405);
			}
			string text = request.QueryString[null];
			if (text == null)
			{
				text = "";
			}
			if (request.QueryString["schema"] == null && request.QueryString["wsdl"] == null && string.Compare(text, "wsdl", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(text, "disco", StringComparison.OrdinalIgnoreCase) != 0)
			{
				return null;
			}
			return new DiscoveryServerProtocol();
		}
	}
}
