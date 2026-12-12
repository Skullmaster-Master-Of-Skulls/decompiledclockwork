using System;

namespace System.Web.Util
{
	// Token: 0x0200075A RID: 1882
	internal sealed class Counter
	{
		// Token: 0x06005BAE RID: 23470 RVA: 0x001704C5 File Offset: 0x0016F4C5
		private Counter()
		{
		}

		// Token: 0x170017A6 RID: 6054
		// (get) Token: 0x06005BAF RID: 23471 RVA: 0x001704D0 File Offset: 0x0016F4D0
		internal static long Value
		{
			get
			{
				long num = 0L;
				SafeNativeMethods.QueryPerformanceCounter(ref num);
				return num;
			}
		}

		// Token: 0x170017A7 RID: 6055
		// (get) Token: 0x06005BB0 RID: 23472 RVA: 0x001704EC File Offset: 0x0016F4EC
		internal static long Frequency
		{
			get
			{
				long num = 0L;
				SafeNativeMethods.QueryPerformanceFrequency(ref num);
				return num;
			}
		}
	}
}
