using System;
using System.Collections;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.Crypto.Signers
{
	// Token: 0x02000401 RID: 1025
	public class IsoTrailers
	{
		// Token: 0x06001B54 RID: 6996 RVA: 0x000956C0 File Offset: 0x000946C0
		private static IDictionary CreateTrailerMap()
		{
			IDictionary dictionary = Platform.CreateHashtable();
			dictionary.Add("RIPEMD128", 13004);
			dictionary.Add("RIPEMD160", 12748);
			dictionary.Add("SHA-1", 13260);
			dictionary.Add("SHA-224", 14540);
			dictionary.Add("SHA-256", 13516);
			dictionary.Add("SHA-384", 14028);
			dictionary.Add("SHA-512", 13772);
			dictionary.Add("SHA-512/224", 14796);
			dictionary.Add("SHA-512/256", 16588);
			dictionary.Add("Whirlpool", 14284);
			return CollectionUtilities.ReadOnly(dictionary);
		}

		// Token: 0x06001B55 RID: 6997 RVA: 0x000957AC File Offset: 0x000947AC
		public static int GetTrailer(IDigest digest)
		{
			return (int)IsoTrailers.trailerMap[digest.AlgorithmName];
		}

		// Token: 0x06001B56 RID: 6998 RVA: 0x000957D0 File Offset: 0x000947D0
		public static bool NoTrailerAvailable(IDigest digest)
		{
			return !IsoTrailers.trailerMap.Contains(digest.AlgorithmName);
		}

		// Token: 0x0400109A RID: 4250
		public const int TRAILER_IMPLICIT = 188;

		// Token: 0x0400109B RID: 4251
		public const int TRAILER_RIPEMD160 = 12748;

		// Token: 0x0400109C RID: 4252
		public const int TRAILER_RIPEMD128 = 13004;

		// Token: 0x0400109D RID: 4253
		public const int TRAILER_SHA1 = 13260;

		// Token: 0x0400109E RID: 4254
		public const int TRAILER_SHA256 = 13516;

		// Token: 0x0400109F RID: 4255
		public const int TRAILER_SHA512 = 13772;

		// Token: 0x040010A0 RID: 4256
		public const int TRAILER_SHA384 = 14028;

		// Token: 0x040010A1 RID: 4257
		public const int TRAILER_WHIRLPOOL = 14284;

		// Token: 0x040010A2 RID: 4258
		public const int TRAILER_SHA224 = 14540;

		// Token: 0x040010A3 RID: 4259
		public const int TRAILER_SHA512_224 = 14796;

		// Token: 0x040010A4 RID: 4260
		public const int TRAILER_SHA512_256 = 16588;

		// Token: 0x040010A5 RID: 4261
		private static readonly IDictionary trailerMap = IsoTrailers.CreateTrailerMap();
	}
}
