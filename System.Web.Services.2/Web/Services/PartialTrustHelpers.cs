using System;
using System.Security;
using System.Web.Hosting;

namespace System.Web.Services
{
	// Token: 0x02000004 RID: 4
	internal static class PartialTrustHelpers
	{
		// Token: 0x06000004 RID: 4 RVA: 0x000020B0 File Offset: 0x000002B0
		[SecuritySafeCritical]
		internal static void FailIfInPartialTrustOutsideAspNet()
		{
			if (!PartialTrustHelpers.isInPartialTrustOutsideAspNetInitialized)
			{
				PartialTrustHelpers.isInPartialTrustOutsideAspNet = !AppDomain.CurrentDomain.IsFullyTrusted && !HostingEnvironment.IsHosted;
				PartialTrustHelpers.isInPartialTrustOutsideAspNetInitialized = true;
			}
			if (PartialTrustHelpers.isInPartialTrustOutsideAspNet)
			{
				throw new SecurityException(Res.GetString("CannotRunInPartialTrustOutsideAspNet"));
			}
		}

		// Token: 0x04000029 RID: 41
		[SecurityCritical]
		private static bool isInPartialTrustOutsideAspNet;

		// Token: 0x0400002A RID: 42
		[SecurityCritical]
		private static bool isInPartialTrustOutsideAspNetInitialized;
	}
}
