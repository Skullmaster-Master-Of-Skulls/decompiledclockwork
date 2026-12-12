using System;

namespace Org.BouncyCastle.Utilities.Zlib
{
	// Token: 0x02000643 RID: 1603
	public sealed class JZlib
	{
		// Token: 0x0600326B RID: 12907 RVA: 0x00114E3C File Offset: 0x00113E3C
		public static string version()
		{
			return "1.0.7";
		}

		// Token: 0x04001956 RID: 6486
		private const string _version = "1.0.7";

		// Token: 0x04001957 RID: 6487
		public const int Z_NO_COMPRESSION = 0;

		// Token: 0x04001958 RID: 6488
		public const int Z_BEST_SPEED = 1;

		// Token: 0x04001959 RID: 6489
		public const int Z_BEST_COMPRESSION = 9;

		// Token: 0x0400195A RID: 6490
		public const int Z_DEFAULT_COMPRESSION = -1;

		// Token: 0x0400195B RID: 6491
		public const int Z_FILTERED = 1;

		// Token: 0x0400195C RID: 6492
		public const int Z_HUFFMAN_ONLY = 2;

		// Token: 0x0400195D RID: 6493
		public const int Z_DEFAULT_STRATEGY = 0;

		// Token: 0x0400195E RID: 6494
		public const int Z_NO_FLUSH = 0;

		// Token: 0x0400195F RID: 6495
		public const int Z_PARTIAL_FLUSH = 1;

		// Token: 0x04001960 RID: 6496
		public const int Z_SYNC_FLUSH = 2;

		// Token: 0x04001961 RID: 6497
		public const int Z_FULL_FLUSH = 3;

		// Token: 0x04001962 RID: 6498
		public const int Z_FINISH = 4;

		// Token: 0x04001963 RID: 6499
		public const int Z_OK = 0;

		// Token: 0x04001964 RID: 6500
		public const int Z_STREAM_END = 1;

		// Token: 0x04001965 RID: 6501
		public const int Z_NEED_DICT = 2;

		// Token: 0x04001966 RID: 6502
		public const int Z_ERRNO = -1;

		// Token: 0x04001967 RID: 6503
		public const int Z_STREAM_ERROR = -2;

		// Token: 0x04001968 RID: 6504
		public const int Z_DATA_ERROR = -3;

		// Token: 0x04001969 RID: 6505
		public const int Z_MEM_ERROR = -4;

		// Token: 0x0400196A RID: 6506
		public const int Z_BUF_ERROR = -5;

		// Token: 0x0400196B RID: 6507
		public const int Z_VERSION_ERROR = -6;
	}
}
