using System;
using Microsoft.Owin.Infrastructure;

namespace Microsoft.Owin.Helpers
{
	// Token: 0x0200016E RID: 366
	internal static class WebHelpers
	{
		// Token: 0x06000A39 RID: 2617 RVA: 0x00020B70 File Offset: 0x0001ED70
		public static IFormCollection ParseForm(string text)
		{
			return OwinHelpers.GetForm(text);
		}
	}
}
