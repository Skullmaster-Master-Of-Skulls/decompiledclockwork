using System;

namespace System.Web.Services.Protocols
{
	// Token: 0x020000DD RID: 221
	internal class HttpPostServerProtocolFactory : ServerProtocolFactory
	{
		// Token: 0x06000782 RID: 1922 RVA: 0x0003914F File Offset: 0x0003734F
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
			return new HttpPostServerProtocol();
		}
	}
}
