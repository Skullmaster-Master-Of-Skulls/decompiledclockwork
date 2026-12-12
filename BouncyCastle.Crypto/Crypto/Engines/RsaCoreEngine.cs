using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x02000328 RID: 808
	internal class RsaCoreEngine
	{
		// Token: 0x0600155C RID: 5468 RVA: 0x00073148 File Offset: 0x00072148
		public virtual void Init(bool forEncryption, ICipherParameters parameters)
		{
			if (parameters is ParametersWithRandom)
			{
				parameters = ((ParametersWithRandom)parameters).Parameters;
			}
			if (!(parameters is RsaKeyParameters))
			{
				throw new InvalidKeyException("Not an RSA key");
			}
			this.key = (RsaKeyParameters)parameters;
			this.forEncryption = forEncryption;
			this.bitSize = this.key.Modulus.BitLength;
		}

		// Token: 0x0600155D RID: 5469 RVA: 0x000731A8 File Offset: 0x000721A8
		public virtual int GetInputBlockSize()
		{
			if (this.forEncryption)
			{
				return (this.bitSize - 1) / 8;
			}
			return (this.bitSize + 7) / 8;
		}

		// Token: 0x0600155E RID: 5470 RVA: 0x000731D4 File Offset: 0x000721D4
		public virtual int GetOutputBlockSize()
		{
			if (this.forEncryption)
			{
				return (this.bitSize + 7) / 8;
			}
			return (this.bitSize - 1) / 8;
		}

		// Token: 0x0600155F RID: 5471 RVA: 0x00073200 File Offset: 0x00072200
		public virtual BigInteger ConvertInput(byte[] inBuf, int inOff, int inLen)
		{
			int num = (this.bitSize + 7) / 8;
			if (inLen > num)
			{
				throw new DataLengthException("input too large for RSA cipher.");
			}
			BigInteger bigInteger = new BigInteger(1, inBuf, inOff, inLen);
			if (bigInteger.CompareTo(this.key.Modulus) >= 0)
			{
				throw new DataLengthException("input too large for RSA cipher.");
			}
			return bigInteger;
		}

		// Token: 0x06001560 RID: 5472 RVA: 0x00073254 File Offset: 0x00072254
		public virtual byte[] ConvertOutput(BigInteger result)
		{
			byte[] array = result.ToByteArrayUnsigned();
			if (this.forEncryption)
			{
				int outputBlockSize = this.GetOutputBlockSize();
				if (array.Length < outputBlockSize)
				{
					byte[] array2 = new byte[outputBlockSize];
					array.CopyTo(array2, array2.Length - array.Length);
					array = array2;
				}
			}
			return array;
		}

		// Token: 0x06001561 RID: 5473 RVA: 0x00073298 File Offset: 0x00072298
		public virtual BigInteger ProcessBlock(BigInteger input)
		{
			if (this.key is RsaPrivateCrtKeyParameters)
			{
				RsaPrivateCrtKeyParameters rsaPrivateCrtKeyParameters = (RsaPrivateCrtKeyParameters)this.key;
				BigInteger p = rsaPrivateCrtKeyParameters.P;
				BigInteger q = rsaPrivateCrtKeyParameters.Q;
				BigInteger dp = rsaPrivateCrtKeyParameters.DP;
				BigInteger dq = rsaPrivateCrtKeyParameters.DQ;
				BigInteger qinv = rsaPrivateCrtKeyParameters.QInv;
				BigInteger bigInteger = input.Remainder(p).ModPow(dp, p);
				BigInteger bigInteger2 = input.Remainder(q).ModPow(dq, q);
				BigInteger bigInteger3 = bigInteger.Subtract(bigInteger2);
				bigInteger3 = bigInteger3.Multiply(qinv);
				bigInteger3 = bigInteger3.Mod(p);
				BigInteger bigInteger4 = bigInteger3.Multiply(q);
				return bigInteger4.Add(bigInteger2);
			}
			return input.ModPow(this.key.Exponent, this.key.Modulus);
		}

		// Token: 0x04000D31 RID: 3377
		private RsaKeyParameters key;

		// Token: 0x04000D32 RID: 3378
		private bool forEncryption;

		// Token: 0x04000D33 RID: 3379
		private int bitSize;
	}
}
