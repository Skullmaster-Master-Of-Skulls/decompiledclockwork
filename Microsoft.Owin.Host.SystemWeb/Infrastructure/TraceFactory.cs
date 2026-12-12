using System;

namespace Microsoft.Owin.Host.SystemWeb.Infrastructure
{
	// Token: 0x0200001B RID: 27
	internal static class TraceFactory
	{
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x00004B75 File Offset: 0x00002D75
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x00004B7C File Offset: 0x00002D7C
		public static ITraceFactory Instance
		{
			get
			{
				return TraceFactory._instance;
			}
			set
			{
				TraceFactory._instance = value;
			}
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00004B84 File Offset: 0x00002D84
		public static ITrace Create(string name)
		{
			return TraceFactory.Instance.Create(name);
		}

		// Token: 0x04000050 RID: 80
		private static ITraceFactory _instance = new DefaultTraceFactory();
	}
}
