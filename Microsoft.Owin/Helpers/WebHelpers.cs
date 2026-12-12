using System;
using Microsoft.Owin.Infrastructure;

namespace Microsoft.Owin.Helpers
{
	/// <summary>
	/// Provides helper methods for processing requests.
	/// </summary>
	// Token: 0x02000044 RID: 68
	public static class WebHelpers
	{
		/// <summary>
		/// Parses an HTTP form body.
		/// </summary>
		/// <param name="text">The HTTP form body to parse.</param>
		/// <returns>The <see cref="T:Microsoft.Owin.IFormCollection" /> object containing the parsed HTTP form body.</returns>
		// Token: 0x060001F8 RID: 504 RVA: 0x00006D17 File Offset: 0x00004F17
		public static IFormCollection ParseForm(string text)
		{
			return OwinHelpers.GetForm(text);
		}
	}
}
