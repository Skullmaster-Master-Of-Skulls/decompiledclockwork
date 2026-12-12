using System;

namespace System.Web.UI
{
	/// <summary>Defines a service implemented by objects to resolve relative URLs based on contextual information.</summary>
	// Token: 0x020002BA RID: 698
	public interface IUrlResolutionService
	{
		/// <summary>Returns a resolved URL that is suitable for use by the client.</summary>
		/// <param name="relativeUrl">A URL relative to the current page.</param>
		/// <returns>A <see cref="T:System.String" /> containing the resolved URL.</returns>
		// Token: 0x06001FCA RID: 8138
		string ResolveClientUrl(string relativeUrl);
	}
}
