using System;

namespace System.Configuration
{
	// Token: 0x02000057 RID: 87
	internal class EmptyImpersonationContext : IDisposable
	{
		// Token: 0x06000371 RID: 881 RVA: 0x0001335C File Offset: 0x0001155C
		internal static IDisposable GetStaticInstance()
		{
			if (EmptyImpersonationContext.s_emptyImpersonationContext == null)
			{
				EmptyImpersonationContext.s_emptyImpersonationContext = new EmptyImpersonationContext();
			}
			return EmptyImpersonationContext.s_emptyImpersonationContext;
		}

		// Token: 0x06000372 RID: 882 RVA: 0x00005E40 File Offset: 0x00004040
		public void Dispose()
		{
		}

		// Token: 0x04000259 RID: 601
		private static volatile IDisposable s_emptyImpersonationContext;
	}
}
