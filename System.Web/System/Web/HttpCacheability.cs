using System;

namespace System.Web
{
	/// <summary>Provides enumerated values that are used to set the <see langword="Cache-Control" /> HTTP header.</summary>
	// Token: 0x02000082 RID: 130
	public enum HttpCacheability
	{
		/// <summary>Sets the <see langword="Cache-Control: no-cache" /> header. Without a field name, the directive applies to the entire request and a shared (proxy server) cache must force a successful revalidation with the origin Web server before satisfying the request. With a field name, the directive applies only to the named field; the rest of the response may be supplied from a shared cache. </summary>
		// Token: 0x040002AB RID: 683
		NoCache = 1,
		/// <summary>Default value. Sets <see langword="Cache-Control: private" /> to specify that the response is cacheable only on the client and not by shared (proxy server) caches. </summary>
		// Token: 0x040002AC RID: 684
		Private,
		/// <summary>Specifies that the response is cached only at the origin server. Similar to the <see cref="F:System.Web.HttpCacheability.NoCache" /> option. Clients receive a <see langword="Cache-Control: no-cache" /> directive but the document is cached on the origin server. Equivalent to <see cref="F:System.Web.HttpCacheability.ServerAndNoCache" />.</summary>
		// Token: 0x040002AD RID: 685
		Server,
		/// <summary>Applies the settings of both <see cref="F:System.Web.HttpCacheability.Server" /> and <see cref="F:System.Web.HttpCacheability.NoCache" /> to indicate that the content is cached at the server but all others are explicitly denied the ability to cache the response. </summary>
		// Token: 0x040002AE RID: 686
		ServerAndNoCache = 3,
		/// <summary>Sets <see langword="Cache-Control: public" /> to specify that the response is cacheable by clients and shared (proxy) caches. </summary>
		// Token: 0x040002AF RID: 687
		Public,
		/// <summary>Indicates that the response is cached at the server and at the client but nowhere else. Proxy servers are not allowed to cache the response. </summary>
		// Token: 0x040002B0 RID: 688
		ServerAndPrivate
	}
}
