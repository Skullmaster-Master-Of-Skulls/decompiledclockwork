using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x02000319 RID: 793
	public class IesEngine
	{
		// Token: 0x060014B2 RID: 5298 RVA: 0x0006DDDC File Offset: 0x0006CDDC
		public IesEngine(IBasicAgreement agree, IDerivationFunction kdf, IMac mac)
		{
			this.agree = agree;
			this.kdf = kdf;
			this.mac = mac;
			this.macBuf = new byte[mac.GetMacSize()];
		}

		// Token: 0x060014B3 RID: 5299 RVA: 0x0006DE18 File Offset: 0x0006CE18
		public IesEngine(IBasicAgreement agree, IDerivationFunction kdf, IMac mac, BufferedBlockCipher cipher)
		{
			this.agree = agree;
			this.kdf = kdf;
			this.mac = mac;
			this.macBuf = new byte[mac.GetMacSize()];
			this.cipher = cipher;
		}

		// Token: 0x060014B4 RID: 5300 RVA: 0x0006DE5C File Offset: 0x0006CE5C
		public virtual void Init(bool forEncryption, ICipherParameters privParameters, ICipherParameters pubParameters, ICipherParameters iesParameters)
		{
			this.forEncryption = forEncryption;
			this.privParam = privParameters;
			this.pubParam = pubParameters;
			this.param = (IesParameters)iesParameters;
		}

		// Token: 0x060014B5 RID: 5301 RVA: 0x0006DE8C File Offset: 0x0006CE8C
		private byte[] DecryptBlock(byte[] in_enc, int inOff, int inLen, byte[] z)
		{
			KdfParameters kdfParameters = new KdfParameters(z, this.param.GetDerivationV());
			int macKeySize = this.param.MacKeySize;
			this.kdf.Init(kdfParameters);
			if (inLen < this.mac.GetMacSize())
			{
				throw new InvalidCipherTextException("Length of input must be greater than the MAC");
			}
			inLen -= this.mac.GetMacSize();
			byte[] array2;
			KeyParameter keyParameter;
			if (this.cipher == null)
			{
				byte[] array = this.GenerateKdfBytes(kdfParameters, inLen + macKeySize / 8);
				array2 = new byte[inLen];
				for (int num = 0; num != inLen; num++)
				{
					array2[num] = in_enc[inOff + num] ^ array[num];
				}
				keyParameter = new KeyParameter(array, inLen, macKeySize / 8);
			}
			else
			{
				int cipherKeySize = ((IesWithCipherParameters)this.param).CipherKeySize;
				byte[] array3 = this.GenerateKdfBytes(kdfParameters, cipherKeySize / 8 + macKeySize / 8);
				this.cipher.Init(false, new KeyParameter(array3, 0, cipherKeySize / 8));
				array2 = this.cipher.DoFinal(in_enc, inOff, inLen);
				keyParameter = new KeyParameter(array3, cipherKeySize / 8, macKeySize / 8);
			}
			byte[] encodingV = this.param.GetEncodingV();
			this.mac.Init(keyParameter);
			this.mac.BlockUpdate(in_enc, inOff, inLen);
			this.mac.BlockUpdate(encodingV, 0, encodingV.Length);
			this.mac.DoFinal(this.macBuf, 0);
			inOff += inLen;
			byte[] array4 = Arrays.CopyOfRange(in_enc, inOff, inOff + this.macBuf.Length);
			if (!Arrays.ConstantTimeAreEqual(array4, this.macBuf))
			{
				throw new InvalidCipherTextException("Invalid MAC.");
			}
			return array2;
		}

		// Token: 0x060014B6 RID: 5302 RVA: 0x0006E014 File Offset: 0x0006D014
		private byte[] EncryptBlock(byte[] input, int inOff, int inLen, byte[] z)
		{
			KdfParameters kdfParameters = new KdfParameters(z, this.param.GetDerivationV());
			int macKeySize = this.param.MacKeySize;
			byte[] array2;
			int num;
			KeyParameter keyParameter;
			if (this.cipher == null)
			{
				byte[] array = this.GenerateKdfBytes(kdfParameters, inLen + macKeySize / 8);
				array2 = new byte[inLen + this.mac.GetMacSize()];
				num = inLen;
				for (int num2 = 0; num2 != inLen; num2++)
				{
					array2[num2] = input[inOff + num2] ^ array[num2];
				}
				keyParameter = new KeyParameter(array, inLen, macKeySize / 8);
			}
			else
			{
				int cipherKeySize = ((IesWithCipherParameters)this.param).CipherKeySize;
				byte[] array3 = this.GenerateKdfBytes(kdfParameters, cipherKeySize / 8 + macKeySize / 8);
				this.cipher.Init(true, new KeyParameter(array3, 0, cipherKeySize / 8));
				num = this.cipher.GetOutputSize(inLen);
				byte[] array4 = new byte[num];
				int num3 = this.cipher.ProcessBytes(input, inOff, inLen, array4, 0);
				num3 += this.cipher.DoFinal(array4, num3);
				array2 = new byte[num3 + this.mac.GetMacSize()];
				num = num3;
				Array.Copy(array4, 0, array2, 0, num3);
				keyParameter = new KeyParameter(array3, cipherKeySize / 8, macKeySize / 8);
			}
			byte[] encodingV = this.param.GetEncodingV();
			this.mac.Init(keyParameter);
			this.mac.BlockUpdate(array2, 0, num);
			this.mac.BlockUpdate(encodingV, 0, encodingV.Length);
			this.mac.DoFinal(array2, num);
			return array2;
		}

		// Token: 0x060014B7 RID: 5303 RVA: 0x0006E19C File Offset: 0x0006D19C
		private byte[] GenerateKdfBytes(KdfParameters kParam, int length)
		{
			byte[] array = new byte[length];
			this.kdf.Init(kParam);
			this.kdf.GenerateBytes(array, 0, array.Length);
			return array;
		}

		// Token: 0x060014B8 RID: 5304 RVA: 0x0006E1D0 File Offset: 0x0006D1D0
		public virtual byte[] ProcessBlock(byte[] input, int inOff, int inLen)
		{
			this.agree.Init(this.privParam);
			BigInteger bigInteger = this.agree.CalculateAgreement(this.pubParam);
			byte[] array = BigIntegers.AsUnsignedByteArray(this.agree.GetFieldSize(), bigInteger);
			byte[] array2;
			try
			{
				array2 = (this.forEncryption ? this.EncryptBlock(input, inOff, inLen, array) : this.DecryptBlock(input, inOff, inLen, array));
			}
			finally
			{
				Array.Clear(array, 0, array.Length);
			}
			return array2;
		}

		// Token: 0x04000CCA RID: 3274
		private readonly IBasicAgreement agree;

		// Token: 0x04000CCB RID: 3275
		private readonly IDerivationFunction kdf;

		// Token: 0x04000CCC RID: 3276
		private readonly IMac mac;

		// Token: 0x04000CCD RID: 3277
		private readonly BufferedBlockCipher cipher;

		// Token: 0x04000CCE RID: 3278
		private readonly byte[] macBuf;

		// Token: 0x04000CCF RID: 3279
		private bool forEncryption;

		// Token: 0x04000CD0 RID: 3280
		private ICipherParameters privParam;

		// Token: 0x04000CD1 RID: 3281
		private ICipherParameters pubParam;

		// Token: 0x04000CD2 RID: 3282
		private IesParameters param;
	}
}
