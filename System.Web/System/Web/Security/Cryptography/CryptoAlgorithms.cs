using System;
using System.Security.Cryptography;

namespace System.Web.Security.Cryptography
{
	// Token: 0x020005FE RID: 1534
	internal static class CryptoAlgorithms
	{
		// Token: 0x06004D85 RID: 19845 RVA: 0x0010D2E7 File Offset: 0x0010B4E7
		internal static Aes CreateAes()
		{
			return new AesCryptoServiceProvider();
		}

		// Token: 0x06004D86 RID: 19846 RVA: 0x0010D2EE File Offset: 0x0010B4EE
		[Obsolete("DES is deprecated and MUST NOT be used by new features. Consider using AES instead.")]
		internal static DES CreateDES()
		{
			return new DESCryptoServiceProvider();
		}

		// Token: 0x06004D87 RID: 19847 RVA: 0x0010D2F5 File Offset: 0x0010B4F5
		internal static HMACSHA1 CreateHMACSHA1()
		{
			return new HMACSHA1();
		}

		// Token: 0x06004D88 RID: 19848 RVA: 0x0010D2FC File Offset: 0x0010B4FC
		internal static HMACSHA256 CreateHMACSHA256()
		{
			return new HMACSHA256();
		}

		// Token: 0x06004D89 RID: 19849 RVA: 0x0010D303 File Offset: 0x0010B503
		internal static HMACSHA384 CreateHMACSHA384()
		{
			return new HMACSHA384();
		}

		// Token: 0x06004D8A RID: 19850 RVA: 0x0010D30A File Offset: 0x0010B50A
		internal static HMACSHA512 CreateHMACSHA512()
		{
			return new HMACSHA512();
		}

		// Token: 0x06004D8B RID: 19851 RVA: 0x0010D311 File Offset: 0x0010B511
		internal static HMACSHA512 CreateHMACSHA512(byte[] key)
		{
			return new HMACSHA512(key);
		}

		// Token: 0x06004D8C RID: 19852 RVA: 0x0010D319 File Offset: 0x0010B519
		[Obsolete("MD5 is deprecated and MUST NOT be used by new features. Consider using a SHA-2 algorithm instead.")]
		internal static MD5 CreateMD5()
		{
			return new MD5Cng();
		}

		// Token: 0x06004D8D RID: 19853 RVA: 0x0010D320 File Offset: 0x0010B520
		[Obsolete("SHA1 is deprecated and MUST NOT be used by new features. Consider using a SHA-2 algorithm instead.")]
		internal static SHA1 CreateSHA1()
		{
			return new SHA1Cng();
		}

		// Token: 0x06004D8E RID: 19854 RVA: 0x0010D327 File Offset: 0x0010B527
		internal static SHA256 CreateSHA256()
		{
			return new SHA256Cng();
		}

		// Token: 0x06004D8F RID: 19855 RVA: 0x0010D32E File Offset: 0x0010B52E
		internal static SHA384 CreateSHA384()
		{
			return new SHA384Cng();
		}

		// Token: 0x06004D90 RID: 19856 RVA: 0x0010D335 File Offset: 0x0010B535
		internal static SHA512 CreateSHA512()
		{
			return new SHA512Cng();
		}

		// Token: 0x06004D91 RID: 19857 RVA: 0x0010D33C File Offset: 0x0010B53C
		[Obsolete("3DES is deprecated and MUST NOT be used by new features. Consider using AES instead.")]
		internal static TripleDES CreateTripleDES()
		{
			return new TripleDESCryptoServiceProvider();
		}
	}
}
