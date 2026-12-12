using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000463 RID: 1123
	public abstract class MacAlgorithm
	{
		// Token: 0x0400133E RID: 4926
		public const int cls_null = 0;

		// Token: 0x0400133F RID: 4927
		public const int md5 = 1;

		// Token: 0x04001340 RID: 4928
		public const int sha = 2;

		// Token: 0x04001341 RID: 4929
		public const int hmac_md5 = 1;

		// Token: 0x04001342 RID: 4930
		public const int hmac_sha1 = 2;

		// Token: 0x04001343 RID: 4931
		public const int hmac_sha256 = 3;

		// Token: 0x04001344 RID: 4932
		public const int hmac_sha384 = 4;

		// Token: 0x04001345 RID: 4933
		public const int hmac_sha512 = 5;
	}
}
