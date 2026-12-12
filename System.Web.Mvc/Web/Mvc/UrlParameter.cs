using System;

namespace System.Web.Mvc
{
	/// <summary>Represents an optional parameter that is used by the <see cref="T:System.Web.Mvc.MvcHandler" /> class during routing.</summary>
	// Token: 0x0200010D RID: 269
	public sealed class UrlParameter
	{
		// Token: 0x06000740 RID: 1856 RVA: 0x0001398A File Offset: 0x00011B8A
		private UrlParameter()
		{
		}

		/// <summary>Returns an empty string. This method supports the ASP.NET MVC infrastructure and is not intended to be used directly from your code.</summary>
		/// <returns>An empty string.</returns>
		// Token: 0x06000741 RID: 1857 RVA: 0x00013992 File Offset: 0x00011B92
		public override string ToString()
		{
			return string.Empty;
		}

		/// <summary>Contains the read-only value for the optional parameter.</summary>
		// Token: 0x04000205 RID: 517
		public static readonly UrlParameter Optional = new UrlParameter();
	}
}
