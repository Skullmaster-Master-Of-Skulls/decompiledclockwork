using System;

namespace System.Web.Services.Protocols
{
	// Token: 0x020000D8 RID: 216
	internal class HttpGetServerProtocolFactory : ServerProtocolFactory
	{
		// Token: 0x06000775 RID: 1909 RVA: 0x00039045 File Offset: 0x00037245
		protected override ServerProtocol CreateIfRequestCompatible(HttpRequest request)
		{
			if (request.PathInfo.Length < 2)
			{
				return null;
			}
			if (request.HttpMethod != "GET")
			{
				return new UnsupportedRequestProtocol(405);
			}
			return new HttpGetServerProtocol();
		}
	}
}
