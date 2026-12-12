using System;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Macs;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Generators
{
	// Token: 0x02000354 RID: 852
	public class Pkcs5S2ParametersGenerator : PbeParametersGenerator
	{
		// Token: 0x06001694 RID: 5780 RVA: 0x00081930 File Offset: 0x00080930
		public Pkcs5S2ParametersGenerator()
			: this(new Sha1Digest())
		{
		}

		// Token: 0x06001695 RID: 5781 RVA: 0x00081948 File Offset: 0x00080948
		public Pkcs5S2ParametersGenerator(IDigest digest)
		{
			this.hMac = new HMac(digest);
			this.state = new byte[this.hMac.GetMacSize()];
		}

		// Token: 0x06001696 RID: 5782 RVA: 0x00081980 File Offset: 0x00080980
		private void F(byte[] S, int c, byte[] iBuf, byte[] outBytes, int outOff)
		{
			if (c == 0)
			{
				throw new ArgumentException("iteration count must be at least 1.");
			}
			if (S != null)
			{
				this.hMac.BlockUpdate(S, 0, S.Length);
			}
			this.hMac.BlockUpdate(iBuf, 0, iBuf.Length);
			this.hMac.DoFinal(this.state, 0);
			Array.Copy(this.state, 0, outBytes, outOff, this.state.Length);
			for (int i = 1; i < c; i++)
			{
				this.hMac.BlockUpdate(this.state, 0, this.state.Length);
				this.hMac.DoFinal(this.state, 0);
				for (int j = 0; j < this.state.Length; j++)
				{
					IntPtr intPtr;
					outBytes[(int)(intPtr = (IntPtr)(outOff + j))] = outBytes[(int)intPtr] ^ this.state[j];
				}
			}
		}

		// Token: 0x06001697 RID: 5783 RVA: 0x00081A50 File Offset: 0x00080A50
		private byte[] GenerateDerivedKey(int dkLen)
		{
			int macSize = this.hMac.GetMacSize();
			int num = (dkLen + macSize - 1) / macSize;
			byte[] array = new byte[4];
			byte[] array2 = new byte[num * macSize];
			int num2 = 0;
			ICipherParameters cipherParameters = new KeyParameter(this.mPassword);
			this.hMac.Init(cipherParameters);
			for (int i = 1; i <= num; i++)
			{
				int num3 = 3;
				byte[] array3;
				IntPtr intPtr;
				while (((array3 = array)[(int)(intPtr = (IntPtr)num3)] = array3[(int)intPtr] + 1) == 0)
				{
					num3--;
				}
				this.F(this.mSalt, this.mIterationCount, array, array2, num2);
				num2 += macSize;
			}
			return array2;
		}

		// Token: 0x06001698 RID: 5784 RVA: 0x00081AF0 File Offset: 0x00080AF0
		[Obsolete("Use version with 'algorithm' parameter")]
		public override ICipherParameters GenerateDerivedParameters(int keySize)
		{
			return this.GenerateDerivedMacParameters(keySize);
		}

		// Token: 0x06001699 RID: 5785 RVA: 0x00081B04 File Offset: 0x00080B04
		public override ICipherParameters GenerateDerivedParameters(string algorithm, int keySize)
		{
			keySize /= 8;
			byte[] array = this.GenerateDerivedKey(keySize);
			return ParameterUtilities.CreateKeyParameter(algorithm, array, 0, keySize);
		}

		// Token: 0x0600169A RID: 5786 RVA: 0x00081B28 File Offset: 0x00080B28
		[Obsolete("Use version with 'algorithm' parameter")]
		public override ICipherParameters GenerateDerivedParameters(int keySize, int ivSize)
		{
			keySize /= 8;
			ivSize /= 8;
			byte[] array = this.GenerateDerivedKey(keySize + ivSize);
			return new ParametersWithIV(new KeyParameter(array, 0, keySize), array, keySize, ivSize);
		}

		// Token: 0x0600169B RID: 5787 RVA: 0x00081B5C File Offset: 0x00080B5C
		public override ICipherParameters GenerateDerivedParameters(string algorithm, int keySize, int ivSize)
		{
			keySize /= 8;
			ivSize /= 8;
			byte[] array = this.GenerateDerivedKey(keySize + ivSize);
			KeyParameter keyParameter = ParameterUtilities.CreateKeyParameter(algorithm, array, 0, keySize);
			return new ParametersWithIV(keyParameter, array, keySize, ivSize);
		}

		// Token: 0x0600169C RID: 5788 RVA: 0x00081B90 File Offset: 0x00080B90
		public override ICipherParameters GenerateDerivedMacParameters(int keySize)
		{
			keySize /= 8;
			byte[] array = this.GenerateDerivedKey(keySize);
			return new KeyParameter(array, 0, keySize);
		}

		// Token: 0x04000E4F RID: 3663
		private readonly IMac hMac;

		// Token: 0x04000E50 RID: 3664
		private readonly byte[] state;
	}
}
