using System;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Generators
{
	// Token: 0x02000351 RID: 849
	public class OpenSslPbeParametersGenerator : PbeParametersGenerator
	{
		// Token: 0x0600167D RID: 5757 RVA: 0x0008117C File Offset: 0x0008017C
		public override void Init(byte[] password, byte[] salt, int iterationCount)
		{
			base.Init(password, salt, 1);
		}

		// Token: 0x0600167E RID: 5758 RVA: 0x00081194 File Offset: 0x00080194
		public virtual void Init(byte[] password, byte[] salt)
		{
			base.Init(password, salt, 1);
		}

		// Token: 0x0600167F RID: 5759 RVA: 0x000811AC File Offset: 0x000801AC
		private byte[] GenerateDerivedKey(int bytesNeeded)
		{
			byte[] array = new byte[this.digest.GetDigestSize()];
			byte[] array2 = new byte[bytesNeeded];
			int num = 0;
			for (;;)
			{
				this.digest.BlockUpdate(this.mPassword, 0, this.mPassword.Length);
				this.digest.BlockUpdate(this.mSalt, 0, this.mSalt.Length);
				this.digest.DoFinal(array, 0);
				int num2 = ((bytesNeeded > array.Length) ? array.Length : bytesNeeded);
				Array.Copy(array, 0, array2, num, num2);
				num += num2;
				bytesNeeded -= num2;
				if (bytesNeeded == 0)
				{
					break;
				}
				this.digest.Reset();
				this.digest.BlockUpdate(array, 0, array.Length);
			}
			return array2;
		}

		// Token: 0x06001680 RID: 5760 RVA: 0x0008125C File Offset: 0x0008025C
		[Obsolete("Use version with 'algorithm' parameter")]
		public override ICipherParameters GenerateDerivedParameters(int keySize)
		{
			return this.GenerateDerivedMacParameters(keySize);
		}

		// Token: 0x06001681 RID: 5761 RVA: 0x00081270 File Offset: 0x00080270
		public override ICipherParameters GenerateDerivedParameters(string algorithm, int keySize)
		{
			keySize /= 8;
			byte[] array = this.GenerateDerivedKey(keySize);
			return ParameterUtilities.CreateKeyParameter(algorithm, array, 0, keySize);
		}

		// Token: 0x06001682 RID: 5762 RVA: 0x00081294 File Offset: 0x00080294
		[Obsolete("Use version with 'algorithm' parameter")]
		public override ICipherParameters GenerateDerivedParameters(int keySize, int ivSize)
		{
			keySize /= 8;
			ivSize /= 8;
			byte[] array = this.GenerateDerivedKey(keySize + ivSize);
			return new ParametersWithIV(new KeyParameter(array, 0, keySize), array, keySize, ivSize);
		}

		// Token: 0x06001683 RID: 5763 RVA: 0x000812C8 File Offset: 0x000802C8
		public override ICipherParameters GenerateDerivedParameters(string algorithm, int keySize, int ivSize)
		{
			keySize /= 8;
			ivSize /= 8;
			byte[] array = this.GenerateDerivedKey(keySize + ivSize);
			KeyParameter keyParameter = ParameterUtilities.CreateKeyParameter(algorithm, array, 0, keySize);
			return new ParametersWithIV(keyParameter, array, keySize, ivSize);
		}

		// Token: 0x06001684 RID: 5764 RVA: 0x000812FC File Offset: 0x000802FC
		public override ICipherParameters GenerateDerivedMacParameters(int keySize)
		{
			keySize /= 8;
			byte[] array = this.GenerateDerivedKey(keySize);
			return new KeyParameter(array, 0, keySize);
		}

		// Token: 0x04000E47 RID: 3655
		private readonly IDigest digest = new MD5Digest();
	}
}
