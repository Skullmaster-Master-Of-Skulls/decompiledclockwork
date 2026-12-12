using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Agreement.Srp
{
	// Token: 0x020002B0 RID: 688
	public class Srp6Utilities
	{
		// Token: 0x060010E1 RID: 4321 RVA: 0x000445E4 File Offset: 0x000435E4
		public static BigInteger CalculateK(IDigest digest, BigInteger N, BigInteger g)
		{
			return Srp6Utilities.HashPaddedPair(digest, N, N, g);
		}

		// Token: 0x060010E2 RID: 4322 RVA: 0x000445FC File Offset: 0x000435FC
		public static BigInteger CalculateU(IDigest digest, BigInteger N, BigInteger A, BigInteger B)
		{
			return Srp6Utilities.HashPaddedPair(digest, N, A, B);
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x00044614 File Offset: 0x00043614
		public static BigInteger CalculateX(IDigest digest, BigInteger N, byte[] salt, byte[] identity, byte[] password)
		{
			byte[] array = new byte[digest.GetDigestSize()];
			digest.BlockUpdate(identity, 0, identity.Length);
			digest.Update(58);
			digest.BlockUpdate(password, 0, password.Length);
			digest.DoFinal(array, 0);
			digest.BlockUpdate(salt, 0, salt.Length);
			digest.BlockUpdate(array, 0, array.Length);
			digest.DoFinal(array, 0);
			return new BigInteger(1, array);
		}

		// Token: 0x060010E4 RID: 4324 RVA: 0x0004467C File Offset: 0x0004367C
		public static BigInteger GeneratePrivateValue(IDigest digest, BigInteger N, BigInteger g, SecureRandom random)
		{
			int num = Math.Min(256, N.BitLength / 2);
			BigInteger bigInteger = BigInteger.One.ShiftLeft(num - 1);
			BigInteger bigInteger2 = N.Subtract(BigInteger.One);
			return BigIntegers.CreateRandomInRange(bigInteger, bigInteger2, random);
		}

		// Token: 0x060010E5 RID: 4325 RVA: 0x000446C0 File Offset: 0x000436C0
		public static BigInteger ValidatePublicValue(BigInteger N, BigInteger val)
		{
			val = val.Mod(N);
			if (val.Equals(BigInteger.Zero))
			{
				throw new CryptoException("Invalid public value: 0");
			}
			return val;
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x000446F0 File Offset: 0x000436F0
		public static BigInteger CalculateM1(IDigest digest, BigInteger N, BigInteger A, BigInteger B, BigInteger S)
		{
			return Srp6Utilities.HashPaddedTriplet(digest, N, A, B, S);
		}

		// Token: 0x060010E7 RID: 4327 RVA: 0x0004470C File Offset: 0x0004370C
		public static BigInteger CalculateM2(IDigest digest, BigInteger N, BigInteger A, BigInteger M1, BigInteger S)
		{
			return Srp6Utilities.HashPaddedTriplet(digest, N, A, M1, S);
		}

		// Token: 0x060010E8 RID: 4328 RVA: 0x00044728 File Offset: 0x00043728
		public static BigInteger CalculateKey(IDigest digest, BigInteger N, BigInteger S)
		{
			int num = (N.BitLength + 7) / 8;
			byte[] padded = Srp6Utilities.GetPadded(S, num);
			digest.BlockUpdate(padded, 0, padded.Length);
			byte[] array = new byte[digest.GetDigestSize()];
			digest.DoFinal(array, 0);
			return new BigInteger(1, array);
		}

		// Token: 0x060010E9 RID: 4329 RVA: 0x00044770 File Offset: 0x00043770
		private static BigInteger HashPaddedTriplet(IDigest digest, BigInteger N, BigInteger n1, BigInteger n2, BigInteger n3)
		{
			int num = (N.BitLength + 7) / 8;
			byte[] padded = Srp6Utilities.GetPadded(n1, num);
			byte[] padded2 = Srp6Utilities.GetPadded(n2, num);
			byte[] padded3 = Srp6Utilities.GetPadded(n3, num);
			digest.BlockUpdate(padded, 0, padded.Length);
			digest.BlockUpdate(padded2, 0, padded2.Length);
			digest.BlockUpdate(padded3, 0, padded3.Length);
			byte[] array = new byte[digest.GetDigestSize()];
			digest.DoFinal(array, 0);
			return new BigInteger(1, array);
		}

		// Token: 0x060010EA RID: 4330 RVA: 0x000447E4 File Offset: 0x000437E4
		private static BigInteger HashPaddedPair(IDigest digest, BigInteger N, BigInteger n1, BigInteger n2)
		{
			int num = (N.BitLength + 7) / 8;
			byte[] padded = Srp6Utilities.GetPadded(n1, num);
			byte[] padded2 = Srp6Utilities.GetPadded(n2, num);
			digest.BlockUpdate(padded, 0, padded.Length);
			digest.BlockUpdate(padded2, 0, padded2.Length);
			byte[] array = new byte[digest.GetDigestSize()];
			digest.DoFinal(array, 0);
			return new BigInteger(1, array);
		}

		// Token: 0x060010EB RID: 4331 RVA: 0x00044840 File Offset: 0x00043840
		private static byte[] GetPadded(BigInteger n, int length)
		{
			byte[] array = BigIntegers.AsUnsignedByteArray(n);
			if (array.Length < length)
			{
				byte[] array2 = new byte[length];
				Array.Copy(array, 0, array2, length - array.Length, array.Length);
				array = array2;
			}
			return array;
		}
	}
}
