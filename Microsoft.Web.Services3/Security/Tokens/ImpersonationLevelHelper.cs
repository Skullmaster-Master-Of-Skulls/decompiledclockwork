using System;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x0200022D RID: 557
	internal static class ImpersonationLevelHelper
	{
		// Token: 0x06001028 RID: 4136 RVA: 0x00046BC2 File Offset: 0x00045BC2
		public static bool IsDefined(ImpersonationLevel value)
		{
			return value == ImpersonationLevel.Identification || value == ImpersonationLevel.Impersonation || value == ImpersonationLevel.Delegation;
		}
	}
}
