using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Signers
{
	// Token: 0x02000405 RID: 1029
	public class X931Signer : ISigner
	{
		// Token: 0x06001B7E RID: 7038 RVA: 0x0009652C File Offset: 0x0009552C
		public X931Signer(IAsymmetricBlockCipher cipher, IDigest digest, bool isImplicit)
		{
			this.cipher = cipher;
			this.digest = digest;
			if (isImplicit)
			{
				this.trailer = 188;
				return;
			}
			if (IsoTrailers.NoTrailerAvailable(digest))
			{
				throw new ArgumentException("no valid trailer", "digest");
			}
			this.trailer = IsoTrailers.GetTrailer(digest);
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06001B7F RID: 7039 RVA: 0x00096580 File Offset: 0x00095580
		public virtual string AlgorithmName
		{
			get
			{
				return this.digest.AlgorithmName + "with" + this.cipher.AlgorithmName + "/X9.31";
			}
		}

		// Token: 0x06001B80 RID: 7040 RVA: 0x000965B4 File Offset: 0x000955B4
		public X931Signer(IAsymmetricBlockCipher cipher, IDigest digest)
			: this(cipher, digest, false)
		{
		}

		// Token: 0x06001B81 RID: 7041 RVA: 0x000965CC File Offset: 0x000955CC
		public virtual void Init(bool forSigning, ICipherParameters parameters)
		{
			this.kParam = (RsaKeyParameters)parameters;
			this.cipher.Init(forSigning, this.kParam);
			this.keyBits = this.kParam.Modulus.BitLength;
			this.block = new byte[(this.keyBits + 7) / 8];
			this.Reset();
		}

		// Token: 0x06001B82 RID: 7042 RVA: 0x00096628 File Offset: 0x00095628
		private void ClearBlock(byte[] block)
		{
			Array.Clear(block, 0, block.Length);
		}

		// Token: 0x06001B83 RID: 7043 RVA: 0x00096640 File Offset: 0x00095640
		public virtual void Update(byte b)
		{
			this.digest.Update(b);
		}

		// Token: 0x06001B84 RID: 7044 RVA: 0x0009665C File Offset: 0x0009565C
		public virtual void BlockUpdate(byte[] input, int off, int len)
		{
			this.digest.BlockUpdate(input, off, len);
		}

		// Token: 0x06001B85 RID: 7045 RVA: 0x00096678 File Offset: 0x00095678
		public virtual void Reset()
		{
			this.digest.Reset();
		}

		// Token: 0x06001B86 RID: 7046 RVA: 0x00096690 File Offset: 0x00095690
		public virtual byte[] GenerateSignature()
		{
			this.CreateSignatureBlock();
			BigInteger bigInteger = new BigInteger(1, this.cipher.ProcessBlock(this.block, 0, this.block.Length));
			this.ClearBlock(this.block);
			bigInteger = bigInteger.Min(this.kParam.Modulus.Subtract(bigInteger));
			return BigIntegers.AsUnsignedByteArray((this.kParam.Modulus.BitLength + 7) / 8, bigInteger);
		}

		// Token: 0x06001B87 RID: 7047 RVA: 0x00096704 File Offset: 0x00095704
		private void CreateSignatureBlock()
		{
			int digestSize = this.digest.GetDigestSize();
			int num;
			if (this.trailer == 188)
			{
				num = this.block.Length - digestSize - 1;
				this.digest.DoFinal(this.block, num);
				this.block[this.block.Length - 1] = 188;
			}
			else
			{
				num = this.block.Length - digestSize - 2;
				this.digest.DoFinal(this.block, num);
				this.block[this.block.Length - 2] = (byte)(this.trailer >> 8);
				this.block[this.block.Length - 1] = (byte)this.trailer;
			}
			this.block[0] = 107;
			for (int num2 = num - 2; num2 != 0; num2--)
			{
				this.block[num2] = 187;
			}
			this.block[num - 1] = 186;
		}

		// Token: 0x06001B88 RID: 7048 RVA: 0x000967E8 File Offset: 0x000957E8
		public virtual bool VerifySignature(byte[] signature)
		{
			try
			{
				this.block = this.cipher.ProcessBlock(signature, 0, signature.Length);
			}
			catch (Exception)
			{
				return false;
			}
			BigInteger bigInteger = new BigInteger(this.block);
			BigInteger bigInteger2;
			if ((bigInteger.IntValue & 15) == 12)
			{
				bigInteger2 = bigInteger;
			}
			else
			{
				bigInteger = this.kParam.Modulus.Subtract(bigInteger);
				if ((bigInteger.IntValue & 15) != 12)
				{
					return false;
				}
				bigInteger2 = bigInteger;
			}
			this.CreateSignatureBlock();
			byte[] array = BigIntegers.AsUnsignedByteArray(this.block.Length, bigInteger2);
			bool flag = Arrays.ConstantTimeAreEqual(this.block, array);
			this.ClearBlock(this.block);
			this.ClearBlock(array);
			return flag;
		}

		// Token: 0x040010BC RID: 4284
		[Obsolete("Use 'IsoTrailers' instead")]
		public const int TRAILER_IMPLICIT = 188;

		// Token: 0x040010BD RID: 4285
		[Obsolete("Use 'IsoTrailers' instead")]
		public const int TRAILER_RIPEMD160 = 12748;

		// Token: 0x040010BE RID: 4286
		[Obsolete("Use 'IsoTrailers' instead")]
		public const int TRAILER_RIPEMD128 = 13004;

		// Token: 0x040010BF RID: 4287
		[Obsolete("Use 'IsoTrailers' instead")]
		public const int TRAILER_SHA1 = 13260;

		// Token: 0x040010C0 RID: 4288
		[Obsolete("Use 'IsoTrailers' instead")]
		public const int TRAILER_SHA256 = 13516;

		// Token: 0x040010C1 RID: 4289
		[Obsolete("Use 'IsoTrailers' instead")]
		public const int TRAILER_SHA512 = 13772;

		// Token: 0x040010C2 RID: 4290
		[Obsolete("Use 'IsoTrailers' instead")]
		public const int TRAILER_SHA384 = 14028;

		// Token: 0x040010C3 RID: 4291
		[Obsolete("Use 'IsoTrailers' instead")]
		public const int TRAILER_WHIRLPOOL = 14284;

		// Token: 0x040010C4 RID: 4292
		[Obsolete("Use 'IsoTrailers' instead")]
		public const int TRAILER_SHA224 = 14540;

		// Token: 0x040010C5 RID: 4293
		private IDigest digest;

		// Token: 0x040010C6 RID: 4294
		private IAsymmetricBlockCipher cipher;

		// Token: 0x040010C7 RID: 4295
		private RsaKeyParameters kParam;

		// Token: 0x040010C8 RID: 4296
		private int trailer;

		// Token: 0x040010C9 RID: 4297
		private int keyBits;

		// Token: 0x040010CA RID: 4298
		private byte[] block;
	}
}
