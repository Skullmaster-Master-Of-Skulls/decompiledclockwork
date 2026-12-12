using System;

namespace System.Web.Mvc
{
	/// <summary>Defines the methods that are required in order to cache view locations in memory.</summary>
	// Token: 0x02000195 RID: 405
	public interface IViewLocationCache
	{
		/// <summary>Gets the view location by using the specified HTTP context and the cache key.</summary>
		/// <returns>The view location.</returns>
		/// <param name="httpContext">The HTTP context.</param>
		/// <param name="key">The cache key.</param>
		// Token: 0x06000B7E RID: 2942
		string GetViewLocation(HttpContextBase httpContext, string key);

		/// <summary>Inserts the specified view location into the cache by using the specified HTTP context and the cache key.</summary>
		/// <param name="httpContext">The HTTP context.</param>
		/// <param name="key">The cache key.</param>
		/// <param name="virtualPath">The virtual path.</param>
		// Token: 0x06000B7F RID: 2943
		void InsertViewLocation(HttpContextBase httpContext, string key, string virtualPath);
	}
}
