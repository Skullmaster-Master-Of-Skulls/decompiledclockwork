using System;

namespace Org.BouncyCastle.Utilities
{
	// Token: 0x02000651 RID: 1617
	public sealed class Times
	{
		// Token: 0x06003324 RID: 13092 RVA: 0x00117ECC File Offset: 0x00116ECC
		public static long NanoTime()
		{
			return DateTime.UtcNow.Ticks * Times.NanosecondsPerTick;
		}

		// Token: 0x040019CE RID: 6606
		private static long NanosecondsPerTick = 100L;
	}
}
