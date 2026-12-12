using System;

namespace System.Web.Services.Protocols
{
	// Token: 0x020000D0 RID: 208
	internal class DocumentationServerProtocolFactory : ServerProtocolFactory
	{
		// Token: 0x06000750 RID: 1872 RVA: 0x0003829D File Offset: 0x0003649D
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
			return new DocumentationServerProtocol();
		}
	}
}
