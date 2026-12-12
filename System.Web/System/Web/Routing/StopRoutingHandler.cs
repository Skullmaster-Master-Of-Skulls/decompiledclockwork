using System;
using System.Runtime.CompilerServices;

namespace System.Web.Routing
{
	/// <summary>Provides a way to specify that ASP.NET routing should not handle requests for a URL pattern.</summary>
	// Token: 0x02000151 RID: 337
	[TypeForwardedFrom("System.Web.Routing, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public class StopRoutingHandler : IRouteHandler
	{
		/// <summary>Returns the object that processes the request.</summary>
		/// <param name="requestContext">An object that encapsulates information about the request.</param>
		/// <returns>An object that processes the request.</returns>
		// Token: 0x06001387 RID: 4999 RVA: 0x00010D64 File Offset: 0x0000EF64
		protected virtual IHttpHandler GetHttpHandler(RequestContext requestContext)
		{
			throw new NotSupportedException();
		}

		/// <summary>Returns the object that processes the request.</summary>
		/// <param name="requestContext">An object that encapsulates information about the request.</param>
		/// <returns>An object that processes the request.</returns>
		// Token: 0x06001388 RID: 5000 RVA: 0x000389EA File Offset: 0x00036BEA
		IHttpHandler IRouteHandler.GetHttpHandler(RequestContext requestContext)
		{
			return this.GetHttpHandler(requestContext);
		}
	}
}
