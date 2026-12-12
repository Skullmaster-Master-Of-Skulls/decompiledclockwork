using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200045C RID: 1116
	public abstract class HashAlgorithm
	{
		// Token: 0x06001DB6 RID: 7606 RVA: 0x0009D764 File Offset: 0x0009C764
		public static string GetName(byte hashAlgorithm)
		{
			switch (hashAlgorithm)
			{
			case 0:
				return "none";
			case 1:
				return "md5";
			case 2:
				return "sha1";
			case 3:
				return "sha224";
			case 4:
				return "sha256";
			case 5:
				return "sha384";
			case 6:
				return "sha512";
			default:
				return "UNKNOWN";
			}
		}

		// Token: 0x06001DB7 RID: 7607 RVA: 0x0009D7C8 File Offset: 0x0009C7C8
		public static string GetText(byte hashAlgorithm)
		{
			return string.Concat(new object[]
			{
				HashAlgorithm.GetName(hashAlgorithm),
				"(",
				hashAlgorithm,
				")"
			});
		}

		// Token: 0x04001316 RID: 4886
		public const byte none = 0;

		// Token: 0x04001317 RID: 4887
		public const byte md5 = 1;

		// Token: 0x04001318 RID: 4888
		public const byte sha1 = 2;

		// Token: 0x04001319 RID: 4889
		public const byte sha224 = 3;

		// Token: 0x0400131A RID: 4890
		public const byte sha256 = 4;

		// Token: 0x0400131B RID: 4891
		public const byte sha384 = 5;

		// Token: 0x0400131C RID: 4892
		public const byte sha512 = 6;
	}
}
