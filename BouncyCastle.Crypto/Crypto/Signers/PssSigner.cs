using System;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Signers
{
	// Token: 0x02000402 RID: 1026
	public class PssSigner : ISigner
	{
		// Token: 0x06001B59 RID: 7001 RVA: 0x0009581C File Offset: 0x0009481C
		public static PssSigner CreateRawSigner(IAsymmetricBlockCipher cipher, IDigest digest)
		{
			return new PssSigner(cipher, new NullDigest(), digest, digest, digest.GetDigestSize(), null, 188);
		}

		// Token: 0x06001B5A RID: 7002 RVA: 0x00095844 File Offset: 0x00094844
		public static PssSigner CreateRawSigner(IAsymmetricBlockCipher cipher, IDigest contentDigest, IDigest mgfDigest, int saltLen, byte trailer)
		{
			return new PssSigner(cipher, new NullDigest(), contentDigest, mgfDigest, saltLen, null, trailer);
		}

		// Token: 0x06001B5B RID: 7003 RVA: 0x00095864 File Offset: 0x00094864
		public PssSigner(IAsymmetricBlockCipher cipher, IDigest digest)
			: this(cipher, digest, digest.GetDigestSize())
		{
		}

		// Token: 0x06001B5C RID: 7004 RVA: 0x00095880 File Offset: 0x00094880
		public PssSigner(IAsymmetricBlockCipher cipher, IDigest digest, int saltLen)
			: this(cipher, digest, saltLen, 188)
		{
		}

		// Token: 0x06001B5D RID: 7005 RVA: 0x0009589C File Offset: 0x0009489C
		public PssSigner(IAsymmetricBlockCipher cipher, IDigest digest, byte[] salt)
			: this(cipher, digest, digest, digest, salt.Length, salt, 188)
		{
		}

		// Token: 0x06001B5E RID: 7006 RVA: 0x000958BC File Offset: 0x000948BC
		public PssSigner(IAsymmetricBlockCipher cipher, IDigest contentDigest, IDigest mgfDigest, int saltLen)
			: this(cipher, contentDigest, mgfDigest, saltLen, 188)
		{
		}

		// Token: 0x06001B5F RID: 7007 RVA: 0x000958DC File Offset: 0x000948DC
		public PssSigner(IAsymmetricBlockCipher cipher, IDigest contentDigest, IDigest mgfDigest, byte[] salt)
			: this(cipher, contentDigest, contentDigest, mgfDigest, salt.Length, salt, 188)
		{
		}

		// Token: 0x06001B60 RID: 7008 RVA: 0x00095900 File Offset: 0x00094900
		public PssSigner(IAsymmetricBlockCipher cipher, IDigest digest, int saltLen, byte trailer)
			: this(cipher, digest, digest, saltLen, 188)
		{
		}

		// Token: 0x06001B61 RID: 7009 RVA: 0x0009591C File Offset: 0x0009491C
		public PssSigner(IAsymmetricBlockCipher cipher, IDigest contentDigest, IDigest mgfDigest, int saltLen, byte trailer)
			: this(cipher, contentDigest, contentDigest, mgfDigest, saltLen, null, trailer)
		{
		}

		// Token: 0x06001B62 RID: 7010 RVA: 0x00095938 File Offset: 0x00094938
		private PssSigner(IAsymmetricBlockCipher cipher, IDigest contentDigest1, IDigest contentDigest2, IDigest mgfDigest, int saltLen, byte[] salt, byte trailer)
		{
			this.cipher = cipher;
			this.contentDigest1 = contentDigest1;
			this.contentDigest2 = contentDigest2;
			this.mgfDigest = mgfDigest;
			this.hLen = contentDigest2.GetDigestSize();
			this.mgfhLen = mgfDigest.GetDigestSize();
			this.sLen = saltLen;
			this.sSet = salt != null;
			if (this.sSet)
			{
				this.salt = salt;
			}
			else
			{
				this.salt = new byte[saltLen];
			}
			this.mDash = new byte[8 + saltLen + this.hLen];
			this.trailer = trailer;
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06001B63 RID: 7011 RVA: 0x000959D4 File Offset: 0x000949D4
		public virtual string AlgorithmName
		{
			get
			{
				return this.mgfDigest.AlgorithmName + "withRSAandMGF1";
			}
		}

		// Token: 0x06001B64 RID: 7012 RVA: 0x000959F8 File Offset: 0x000949F8
		public virtual void Init(bool forSigning, ICipherParameters parameters)
		{
			if (parameters is ParametersWithRandom)
			{
				ParametersWithRandom parametersWithRandom = (ParametersWithRandom)parameters;
				parameters = parametersWithRandom.Parameters;
				this.random = parametersWithRandom.Random;
			}
			else if (forSigning)
			{
				this.random = new SecureRandom();
			}
			this.cipher.Init(forSigning, parameters);
			RsaKeyParameters rsaKeyParameters;
			if (parameters is RsaBlindingParameters)
			{
				rsaKeyParameters = ((RsaBlindingParameters)parameters).PublicKey;
			}
			else
			{
				rsaKeyParameters = (RsaKeyParameters)parameters;
			}
			this.emBits = rsaKeyParameters.Modulus.BitLength - 1;
			if (this.emBits < 8 * this.hLen + 8 * this.sLen + 9)
			{
				throw new ArgumentException("key too small for specified hash and salt lengths");
			}
			this.block = new byte[(this.emBits + 7) / 8];
		}

		// Token: 0x06001B65 RID: 7013 RVA: 0x00095AB4 File Offset: 0x00094AB4
		private void ClearBlock(byte[] block)
		{
			Array.Clear(block, 0, block.Length);
		}

		// Token: 0x06001B66 RID: 7014 RVA: 0x00095ACC File Offset: 0x00094ACC
		public virtual void Update(byte input)
		{
			this.contentDigest1.Update(input);
		}

		// Token: 0x06001B67 RID: 7015 RVA: 0x00095AE8 File Offset: 0x00094AE8
		public virtual void BlockUpdate(byte[] input, int inOff, int length)
		{
			this.contentDigest1.BlockUpdate(input, inOff, length);
		}

		// Token: 0x06001B68 RID: 7016 RVA: 0x00095B04 File Offset: 0x00094B04
		public virtual void Reset()
		{
			this.contentDigest1.Reset();
		}

		// Token: 0x06001B69 RID: 7017 RVA: 0x00095B1C File Offset: 0x00094B1C
		public virtual byte[] GenerateSignature()
		{
			this.contentDigest1.DoFinal(this.mDash, this.mDash.Length - this.hLen - this.sLen);
			if (this.sLen != 0)
			{
				if (!this.sSet)
				{
					this.random.NextBytes(this.salt);
				}
				this.salt.CopyTo(this.mDash, this.mDash.Length - this.sLen);
			}
			byte[] array = new byte[this.hLen];
			this.contentDigest2.BlockUpdate(this.mDash, 0, this.mDash.Length);
			this.contentDigest2.DoFinal(array, 0);
			this.block[this.block.Length - this.sLen - 1 - this.hLen - 1] = 1;
			this.salt.CopyTo(this.block, this.block.Length - this.sLen - this.hLen - 1);
			byte[] array2 = this.MaskGeneratorFunction1(array, 0, array.Length, this.block.Length - this.hLen - 1);
			byte[] array3;
			for (int num = 0; num != array2.Length; num++)
			{
				IntPtr intPtr;
				(array3 = this.block)[(int)(intPtr = (IntPtr)num)] = array3[(int)intPtr] ^ array2[num];
			}
			(array3 = this.block)[0] = array3[0] & (byte)(255 >> this.block.Length * 8 - this.emBits);
			array.CopyTo(this.block, this.block.Length - this.hLen - 1);
			this.block[this.block.Length - 1] = this.trailer;
			byte[] array4 = this.cipher.ProcessBlock(this.block, 0, this.block.Length);
			this.ClearBlock(this.block);
			return array4;
		}

		// Token: 0x06001B6A RID: 7018 RVA: 0x00095CDC File Offset: 0x00094CDC
		public virtual bool VerifySignature(byte[] signature)
		{
			this.contentDigest1.DoFinal(this.mDash, this.mDash.Length - this.hLen - this.sLen);
			byte[] array = this.cipher.ProcessBlock(signature, 0, signature.Length);
			array.CopyTo(this.block, this.block.Length - array.Length);
			if (this.block[this.block.Length - 1] != this.trailer)
			{
				this.ClearBlock(this.block);
				return false;
			}
			byte[] array2 = this.MaskGeneratorFunction1(this.block, this.block.Length - this.hLen - 1, this.hLen, this.block.Length - this.hLen - 1);
			byte[] array3;
			for (int num = 0; num != array2.Length; num++)
			{
				IntPtr intPtr;
				(array3 = this.block)[(int)(intPtr = (IntPtr)num)] = array3[(int)intPtr] ^ array2[num];
			}
			(array3 = this.block)[0] = array3[0] & (byte)(255 >> this.block.Length * 8 - this.emBits);
			for (int num2 = 0; num2 != this.block.Length - this.hLen - this.sLen - 2; num2++)
			{
				if (this.block[num2] != 0)
				{
					this.ClearBlock(this.block);
					return false;
				}
			}
			if (this.block[this.block.Length - this.hLen - this.sLen - 2] != 1)
			{
				this.ClearBlock(this.block);
				return false;
			}
			if (this.sSet)
			{
				Array.Copy(this.salt, 0, this.mDash, this.mDash.Length - this.sLen, this.sLen);
			}
			else
			{
				Array.Copy(this.block, this.block.Length - this.sLen - this.hLen - 1, this.mDash, this.mDash.Length - this.sLen, this.sLen);
			}
			this.contentDigest2.BlockUpdate(this.mDash, 0, this.mDash.Length);
			this.contentDigest2.DoFinal(this.mDash, this.mDash.Length - this.hLen);
			int num3 = this.block.Length - this.hLen - 1;
			for (int num4 = this.mDash.Length - this.hLen; num4 != this.mDash.Length; num4++)
			{
				if ((this.block[num3] ^ this.mDash[num4]) != 0)
				{
					this.ClearBlock(this.mDash);
					this.ClearBlock(this.block);
					return false;
				}
				num3++;
			}
			this.ClearBlock(this.mDash);
			this.ClearBlock(this.block);
			return true;
		}

		// Token: 0x06001B6B RID: 7019 RVA: 0x00095F84 File Offset: 0x00094F84
		private void ItoOSP(int i, byte[] sp)
		{
			sp[0] = (byte)((uint)i >> 24);
			sp[1] = (byte)((uint)i >> 16);
			sp[2] = (byte)((uint)i >> 8);
			sp[3] = (byte)i;
		}

		// Token: 0x06001B6C RID: 7020 RVA: 0x00095FB0 File Offset: 0x00094FB0
		private byte[] MaskGeneratorFunction1(byte[] Z, int zOff, int zLen, int length)
		{
			byte[] array = new byte[length];
			byte[] array2 = new byte[this.mgfhLen];
			byte[] array3 = new byte[4];
			int i = 0;
			this.mgfDigest.Reset();
			while (i < length / this.mgfhLen)
			{
				this.ItoOSP(i, array3);
				this.mgfDigest.BlockUpdate(Z, zOff, zLen);
				this.mgfDigest.BlockUpdate(array3, 0, array3.Length);
				this.mgfDigest.DoFinal(array2, 0);
				array2.CopyTo(array, i * this.mgfhLen);
				i++;
			}
			if (i * this.mgfhLen < length)
			{
				this.ItoOSP(i, array3);
				this.mgfDigest.BlockUpdate(Z, zOff, zLen);
				this.mgfDigest.BlockUpdate(array3, 0, array3.Length);
				this.mgfDigest.DoFinal(array2, 0);
				Array.Copy(array2, 0, array, i * this.mgfhLen, array.Length - i * this.mgfhLen);
			}
			return array;
		}

		// Token: 0x040010A6 RID: 4262
		public const byte TrailerImplicit = 188;

		// Token: 0x040010A7 RID: 4263
		private readonly IDigest contentDigest1;

		// Token: 0x040010A8 RID: 4264
		private readonly IDigest contentDigest2;

		// Token: 0x040010A9 RID: 4265
		private readonly IDigest mgfDigest;

		// Token: 0x040010AA RID: 4266
		private readonly IAsymmetricBlockCipher cipher;

		// Token: 0x040010AB RID: 4267
		private SecureRandom random;

		// Token: 0x040010AC RID: 4268
		private int hLen;

		// Token: 0x040010AD RID: 4269
		private int mgfhLen;

		// Token: 0x040010AE RID: 4270
		private int sLen;

		// Token: 0x040010AF RID: 4271
		private bool sSet;

		// Token: 0x040010B0 RID: 4272
		private int emBits;

		// Token: 0x040010B1 RID: 4273
		private byte[] salt;

		// Token: 0x040010B2 RID: 4274
		private byte[] mDash;

		// Token: 0x040010B3 RID: 4275
		private byte[] block;

		// Token: 0x040010B4 RID: 4276
		private byte trailer;
	}
}
