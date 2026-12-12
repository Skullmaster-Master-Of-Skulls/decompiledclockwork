using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Generators
{
	// Token: 0x02000352 RID: 850
	public class Pkcs12ParametersGenerator : PbeParametersGenerator
	{
		// Token: 0x06001685 RID: 5765 RVA: 0x00081320 File Offset: 0x00080320
		public Pkcs12ParametersGenerator(IDigest digest)
		{
			this.digest = digest;
			this.u = digest.GetDigestSize();
			this.v = digest.GetByteLength();
		}

		// Token: 0x06001686 RID: 5766 RVA: 0x00081354 File Offset: 0x00080354
		private void Adjust(byte[] a, int aOff, byte[] b)
		{
			int num = (int)((b[b.Length - 1] & byte.MaxValue) + (a[aOff + b.Length - 1] & byte.MaxValue) + 1);
			a[aOff + b.Length - 1] = (byte)num;
			num = (int)((uint)num >> 8);
			for (int i = b.Length - 2; i >= 0; i--)
			{
				num += (int)((b[i] & byte.MaxValue) + (a[aOff + i] & byte.MaxValue));
				a[aOff + i] = (byte)num;
				num = (int)((uint)num >> 8);
			}
		}

		// Token: 0x06001687 RID: 5767 RVA: 0x000813C4 File Offset: 0x000803C4
		private byte[] GenerateDerivedKey(int idByte, int n)
		{
			byte[] array = new byte[this.v];
			byte[] array2 = new byte[n];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = (byte)idByte;
			}
			byte[] array3;
			if (this.mSalt != null && this.mSalt.Length != 0)
			{
				array3 = new byte[this.v * ((this.mSalt.Length + this.v - 1) / this.v)];
				for (int num2 = 0; num2 != array3.Length; num2++)
				{
					array3[num2] = this.mSalt[num2 % this.mSalt.Length];
				}
			}
			else
			{
				array3 = new byte[0];
			}
			byte[] array4;
			if (this.mPassword != null && this.mPassword.Length != 0)
			{
				array4 = new byte[this.v * ((this.mPassword.Length + this.v - 1) / this.v)];
				for (int num3 = 0; num3 != array4.Length; num3++)
				{
					array4[num3] = this.mPassword[num3 % this.mPassword.Length];
				}
			}
			else
			{
				array4 = new byte[0];
			}
			byte[] array5 = new byte[array3.Length + array4.Length];
			Array.Copy(array3, 0, array5, 0, array3.Length);
			Array.Copy(array4, 0, array5, array3.Length, array4.Length);
			byte[] array6 = new byte[this.v];
			int num4 = (n + this.u - 1) / this.u;
			byte[] array7 = new byte[this.u];
			for (int i = 1; i <= num4; i++)
			{
				this.digest.BlockUpdate(array, 0, array.Length);
				this.digest.BlockUpdate(array5, 0, array5.Length);
				this.digest.DoFinal(array7, 0);
				for (int num5 = 1; num5 != this.mIterationCount; num5++)
				{
					this.digest.BlockUpdate(array7, 0, array7.Length);
					this.digest.DoFinal(array7, 0);
				}
				for (int num6 = 0; num6 != array6.Length; num6++)
				{
					array6[num6] = array7[num6 % array7.Length];
				}
				for (int num7 = 0; num7 != array5.Length / this.v; num7++)
				{
					this.Adjust(array5, num7 * this.v, array6);
				}
				if (i == num4)
				{
					Array.Copy(array7, 0, array2, (i - 1) * this.u, array2.Length - (i - 1) * this.u);
				}
				else
				{
					Array.Copy(array7, 0, array2, (i - 1) * this.u, array7.Length);
				}
			}
			return array2;
		}

		// Token: 0x06001688 RID: 5768 RVA: 0x00081638 File Offset: 0x00080638
		[Obsolete("Use version with 'algorithm' parameter")]
		public override ICipherParameters GenerateDerivedParameters(int keySize)
		{
			keySize /= 8;
			byte[] array = this.GenerateDerivedKey(1, keySize);
			return new KeyParameter(array, 0, keySize);
		}

		// Token: 0x06001689 RID: 5769 RVA: 0x0008165C File Offset: 0x0008065C
		public override ICipherParameters GenerateDerivedParameters(string algorithm, int keySize)
		{
			keySize /= 8;
			byte[] array = this.GenerateDerivedKey(1, keySize);
			return ParameterUtilities.CreateKeyParameter(algorithm, array, 0, keySize);
		}

		// Token: 0x0600168A RID: 5770 RVA: 0x00081680 File Offset: 0x00080680
		[Obsolete("Use version with 'algorithm' parameter")]
		public override ICipherParameters GenerateDerivedParameters(int keySize, int ivSize)
		{
			keySize /= 8;
			ivSize /= 8;
			byte[] array = this.GenerateDerivedKey(1, keySize);
			byte[] array2 = this.GenerateDerivedKey(2, ivSize);
			return new ParametersWithIV(new KeyParameter(array, 0, keySize), array2, 0, ivSize);
		}

		// Token: 0x0600168B RID: 5771 RVA: 0x000816BC File Offset: 0x000806BC
		public override ICipherParameters GenerateDerivedParameters(string algorithm, int keySize, int ivSize)
		{
			keySize /= 8;
			ivSize /= 8;
			byte[] array = this.GenerateDerivedKey(1, keySize);
			KeyParameter keyParameter = ParameterUtilities.CreateKeyParameter(algorithm, array, 0, keySize);
			byte[] array2 = this.GenerateDerivedKey(2, ivSize);
			return new ParametersWithIV(keyParameter, array2, 0, ivSize);
		}

		// Token: 0x0600168C RID: 5772 RVA: 0x000816F8 File Offset: 0x000806F8
		public override ICipherParameters GenerateDerivedMacParameters(int keySize)
		{
			keySize /= 8;
			byte[] array = this.GenerateDerivedKey(3, keySize);
			return new KeyParameter(array, 0, keySize);
		}

		// Token: 0x04000E48 RID: 3656
		public const int KeyMaterial = 1;

		// Token: 0x04000E49 RID: 3657
		public const int IVMaterial = 2;

		// Token: 0x04000E4A RID: 3658
		public const int MacMaterial = 3;

		// Token: 0x04000E4B RID: 3659
		private readonly IDigest digest;

		// Token: 0x04000E4C RID: 3660
		private readonly int u;

		// Token: 0x04000E4D RID: 3661
		private readonly int v;
	}
}
