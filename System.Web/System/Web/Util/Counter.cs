using System;

namespace System.Web.Util
{
	// Token: 0x020001EF RID: 495
	internal sealed class Counter
	{
		// Token: 0x060018B1 RID: 6321 RVA: 0x000030B5 File Offset: 0x000012B5
		private Counter()
		{
		}

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x060018B2 RID: 6322 RVA: 0x0004C7D8 File Offset: 0x0004A9D8
		internal static long Value
		{
			get
			{
				long num = 0L;
				SafeNativeMethods.QueryPerformanceCounter(ref num);
				return num;
			}
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x060018B3 RID: 6323 RVA: 0x0004C7F4 File Offset: 0x0004A9F4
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
