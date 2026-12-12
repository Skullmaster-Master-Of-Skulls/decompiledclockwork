using System;
using System.Threading;

namespace Microsoft.Owin.Host.SystemWeb
{
	// Token: 0x02000028 RID: 40
	internal static class OwinApplication
	{
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x0000B108 File Offset: 0x00009308
		// (set) Token: 0x060001BA RID: 442 RVA: 0x0000B124 File Offset: 0x00009324
		internal static OwinAppContext Instance
		{
			get
			{
				return OwinApplication._instance.Value;
			}
			set
			{
				OwinApplication._instance = new Lazy<OwinAppContext>(() => value);
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001BB RID: 443 RVA: 0x0000B160 File Offset: 0x00009360
		// (set) Token: 0x060001BC RID: 444 RVA: 0x0000B17F File Offset: 0x0000937F
		internal static Func<OwinAppContext> Accessor
		{
			get
			{
				return () => OwinApplication._instance.Value;
			}
			set
			{
				OwinApplication._instance = new Lazy<OwinAppContext>(value);
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001BD RID: 445 RVA: 0x0000B18C File Offset: 0x0000938C
		internal static CancellationToken ShutdownToken
		{
			get
			{
				return LazyInitializer.EnsureInitialized<ShutdownDetector>(ref OwinApplication._detector, new Func<ShutdownDetector>(OwinApplication.InitShutdownDetector)).Token;
			}
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000B1AC File Offset: 0x000093AC
		private static ShutdownDetector InitShutdownDetector()
		{
			ShutdownDetector shutdownDetector = new ShutdownDetector();
			shutdownDetector.Initialize();
			return shutdownDetector;
		}

		// Token: 0x040000BB RID: 187
		private static Lazy<OwinAppContext> _instance = new Lazy<OwinAppContext>(new Func<OwinAppContext>(OwinBuilder.Build));

		// Token: 0x040000BC RID: 188
		private static ShutdownDetector _detector;
	}
}
