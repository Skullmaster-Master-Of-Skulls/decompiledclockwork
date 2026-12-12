using System;
using System.Collections.Generic;

namespace System.Web.Caching
{
	/// <summary>Defines collections of HTTP header and response elements that together make up one kind of output-cached data that ASP.NET can pass to a provider. </summary>
	// Token: 0x02000883 RID: 2179
	public interface IOutputCacheEntry
	{
		/// <summary>Gets the collection of HTTP header elements in an output-cache entry.</summary>
		/// <returns>A list of HTTP header elements.</returns>
		// Token: 0x17001CB4 RID: 7348
		// (get) Token: 0x06006692 RID: 26258
		// (set) Token: 0x06006693 RID: 26259
		List<HeaderElement> HeaderElements { get; set; }

		/// <summary>Gets the collection of HTTP response elements in an output-cache entry.</summary>
		/// <returns>A list of HTTP response elements.</returns>
		// Token: 0x17001CB5 RID: 7349
		// (get) Token: 0x06006694 RID: 26260
		// (set) Token: 0x06006695 RID: 26261
		List<ResponseElement> ResponseElements { get; set; }
	}
}
