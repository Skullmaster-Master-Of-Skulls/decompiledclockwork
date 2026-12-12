using System;

namespace System.Web
{
	/// <summary>Represents an HTML-encoded string that should not be encoded again.</summary>
	// Token: 0x020000CC RID: 204
	public interface IHtmlString
	{
		/// <summary>Returns an HTML-encoded string.</summary>
		/// <returns>An HTML-encoded string.</returns>
		// Token: 0x06000DDD RID: 3549
		string ToHtmlString();
	}
}
