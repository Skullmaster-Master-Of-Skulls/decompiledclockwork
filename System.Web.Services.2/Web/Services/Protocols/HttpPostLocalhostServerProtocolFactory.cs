using System;

namespace System.Web.Services.Protocols
{
	// Token: 0x020000DC RID: 220
	internal class HttpPostLocalhostServerProtocolFactory : ServerProtocolFactory
	{
		// Token: 0x06000780 RID: 1920 RVA: 0x000390F4 File Offset: 0x000372F4
		protected override ServerProtocol CreateIfRequestCompatible(HttpRequest request)
		{
			if (request.PathInfo.Length < 2)
			{
				return null;
			}
			if (request.HttpMethod != "POST")
			{
				return new UnsupportedRequestProtocol(405);
			}
			if (!request.Url.IsLoopback && !request.IsLocal)
			{
				return null;
			}
			return new HttpPostServerProtocol();
		}
	}
}
