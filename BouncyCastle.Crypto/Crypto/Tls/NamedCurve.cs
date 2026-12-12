using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000465 RID: 1125
	public abstract class NamedCurve
	{
		// Token: 0x06001DCA RID: 7626 RVA: 0x0009DAE8 File Offset: 0x0009CAE8
		public static bool IsValid(int namedCurve)
		{
			return (namedCurve >= 1 && namedCurve <= 28) || (namedCurve >= 65281 && namedCurve <= 65282);
		}

		// Token: 0x06001DCB RID: 7627 RVA: 0x0009DB18 File Offset: 0x0009CB18
		public static bool RefersToASpecificNamedCurve(int namedCurve)
		{
			switch (namedCurve)
			{
			case 65281:
			case 65282:
				return false;
			default:
				return true;
			}
		}

		// Token: 0x0400134A RID: 4938
		public const int sect163k1 = 1;

		// Token: 0x0400134B RID: 4939
		public const int sect163r1 = 2;

		// Token: 0x0400134C RID: 4940
		public const int sect163r2 = 3;

		// Token: 0x0400134D RID: 4941
		public const int sect193r1 = 4;

		// Token: 0x0400134E RID: 4942
		public const int sect193r2 = 5;

		// Token: 0x0400134F RID: 4943
		public const int sect233k1 = 6;

		// Token: 0x04001350 RID: 4944
		public const int sect233r1 = 7;

		// Token: 0x04001351 RID: 4945
		public const int sect239k1 = 8;

		// Token: 0x04001352 RID: 4946
		public const int sect283k1 = 9;

		// Token: 0x04001353 RID: 4947
		public const int sect283r1 = 10;

		// Token: 0x04001354 RID: 4948
		public const int sect409k1 = 11;

		// Token: 0x04001355 RID: 4949
		public const int sect409r1 = 12;

		// Token: 0x04001356 RID: 4950
		public const int sect571k1 = 13;

		// Token: 0x04001357 RID: 4951
		public const int sect571r1 = 14;

		// Token: 0x04001358 RID: 4952
		public const int secp160k1 = 15;

		// Token: 0x04001359 RID: 4953
		public const int secp160r1 = 16;

		// Token: 0x0400135A RID: 4954
		public const int secp160r2 = 17;

		// Token: 0x0400135B RID: 4955
		public const int secp192k1 = 18;

		// Token: 0x0400135C RID: 4956
		public const int secp192r1 = 19;

		// Token: 0x0400135D RID: 4957
		public const int secp224k1 = 20;

		// Token: 0x0400135E RID: 4958
		public const int secp224r1 = 21;

		// Token: 0x0400135F RID: 4959
		public const int secp256k1 = 22;

		// Token: 0x04001360 RID: 4960
		public const int secp256r1 = 23;

		// Token: 0x04001361 RID: 4961
		public const int secp384r1 = 24;

		// Token: 0x04001362 RID: 4962
		public const int secp521r1 = 25;

		// Token: 0x04001363 RID: 4963
		public const int brainpoolP256r1 = 26;

		// Token: 0x04001364 RID: 4964
		public const int brainpoolP384r1 = 27;

		// Token: 0x04001365 RID: 4965
		public const int brainpoolP512r1 = 28;

		// Token: 0x04001366 RID: 4966
		public const int arbitrary_explicit_prime_curves = 65281;

		// Token: 0x04001367 RID: 4967
		public const int arbitrary_explicit_char2_curves = 65282;
	}
}
