using System;
using System.Security.Permissions;
using System.Web;
using System.Web.Services.Protocols;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000061 RID: 97
	public sealed class WseProtocolFactory : SoapServerProtocolFactory
	{
		// Token: 0x06000398 RID: 920 RVA: 0x0000E695 File Offset: 0x0000D695
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		protected override ServerProtocol CreateIfRequestCompatible(HttpRequest request)
		{
			if (request.PathInfo.Length > 0 || request.HttpMethod != "POST")
			{
				return base.CreateIfRequestCompatible(request);
			}
			return new WseProtocol();
		}
	}
}
