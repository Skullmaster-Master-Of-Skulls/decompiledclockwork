using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Signers
{
	// Token: 0x020003FF RID: 1023
	public class Iso9796d2PssSigner : ISignerWithRecovery, ISigner
	{
		// Token: 0x06001B34 RID: 6964 RVA: 0x00094234 File Offset: 0x00093234
		public byte[] GetRecoveredMessage()
		{
			return this.recoveredMessage;
		}

		// Token: 0x06001B35 RID: 6965 RVA: 0x00094248 File Offset: 0x00093248
		public Iso9796d2PssSigner(IAsymmetricBlockCipher cipher, IDigest digest, int saltLength, bool isImplicit)
		{
			this.cipher = cipher;
			this.digest = digest;
			this.hLen = digest.GetDigestSize();
			this.saltLength = saltLength;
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

		// Token: 0x06001B36 RID: 6966 RVA: 0x000942B0 File Offset: 0x000932B0
		public Iso9796d2PssSigner(IAsymmetricBlockCipher cipher, IDigest digest, int saltLength)
			: this(cipher, digest, saltLength, false)
		{
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06001B37 RID: 6967 RVA: 0x000942C8 File Offset: 0x000932C8
		public virtual string AlgorithmName
		{
			get
			{
				return this.digest.AlgorithmName + "withISO9796-2S2";
			}
		}

		// Token: 0x06001B38 RID: 6968 RVA: 0x000942EC File Offset: 0x000932EC
		public virtual void Init(bool forSigning, ICipherParameters parameters)
		{
			RsaKeyParameters rsaKeyParameters;
			if (parameters is ParametersWithRandom)
			{
				ParametersWithRandom parametersWithRandom = (ParametersWithRandom)parameters;
				rsaKeyParameters = (RsaKeyParameters)parametersWithRandom.Parameters;
				if (forSigning)
				{
					this.random = parametersWithRandom.Random;
				}
			}
			else if (parameters is ParametersWithSalt)
			{
				if (!forSigning)
				{
					throw new ArgumentException("ParametersWithSalt only valid for signing", "parameters");
				}
				ParametersWithSalt parametersWithSalt = (ParametersWithSalt)parameters;
				rsaKeyParameters = (RsaKeyParameters)parametersWithSalt.Parameters;
				this.standardSalt = parametersWithSalt.GetSalt();
				if (this.standardSalt.Length != this.saltLength)
				{
					throw new ArgumentException("Fixed salt is of wrong length");
				}
			}
			else
			{
				rsaKeyParameters = (RsaKeyParameters)parameters;
				if (forSigning)
				{
					this.random = new SecureRandom();
				}
			}
			this.cipher.Init(forSigning, rsaKeyParameters);
			this.keyBits = rsaKeyParameters.Modulus.BitLength;
			this.block = new byte[(this.keyBits + 7) / 8];
			if (this.trailer == 188)
			{
				this.mBuf = new byte[this.block.Length - this.digest.GetDigestSize() - this.saltLength - 1 - 1];
			}
			else
			{
				this.mBuf = new byte[this.block.Length - this.digest.GetDigestSize() - this.saltLength - 1 - 2];
			}
			this.Reset();
		}

		// Token: 0x06001B39 RID: 6969 RVA: 0x0009442C File Offset: 0x0009342C
		private bool IsSameAs(byte[] a, byte[] b)
		{
			if (this.messageLength != b.Length)
			{
				return false;
			}
			bool flag = true;
			for (int num = 0; num != b.Length; num++)
			{
				if (a[num] != b[num])
				{
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x06001B3A RID: 6970 RVA: 0x00094464 File Offset: 0x00093464
		private void ClearBlock(byte[] block)
		{
			Array.Clear(block, 0, block.Length);
		}

		// Token: 0x06001B3B RID: 6971 RVA: 0x0009447C File Offset: 0x0009347C
		public virtual void UpdateWithRecoveredMessage(byte[] signature)
		{
			byte[] array = this.cipher.ProcessBlock(signature, 0, signature.Length);
			if (array.Length < (this.keyBits + 7) / 8)
			{
				byte[] array2 = new byte[(this.keyBits + 7) / 8];
				Array.Copy(array, 0, array2, array2.Length - array.Length, array.Length);
				this.ClearBlock(array);
				array = array2;
			}
			int num;
			if (((array[array.Length - 1] & 255) ^ 188) == 0)
			{
				num = 1;
			}
			else
			{
				int num2 = ((int)(array[array.Length - 2] & byte.MaxValue) << 8) | (int)(array[array.Length - 1] & byte.MaxValue);
				if (IsoTrailers.NoTrailerAvailable(this.digest))
				{
					throw new ArgumentException("unrecognised hash in signature");
				}
				if (num2 != IsoTrailers.GetTrailer(this.digest))
				{
					throw new InvalidOperationException("signer initialised with wrong digest for trailer " + num2);
				}
				num = 2;
			}
			byte[] array3 = new byte[this.hLen];
			this.digest.DoFinal(array3, 0);
			byte[] array4 = this.MaskGeneratorFunction1(array, array.Length - this.hLen - num, this.hLen, array.Length - this.hLen - num);
			byte[] array5;
			for (int num3 = 0; num3 != array4.Length; num3++)
			{
				IntPtr intPtr;
				(array5 = array)[(int)(intPtr = (IntPtr)num3)] = array5[(int)intPtr] ^ array4[num3];
			}
			(array5 = array)[0] = array5[0] & 127;
			int num4 = 0;
			while (num4 < array.Length && array[num4++] != 1)
			{
			}
			if (num4 >= array.Length)
			{
				this.ClearBlock(array);
			}
			this.fullMessage = num4 > 1;
			this.recoveredMessage = new byte[array4.Length - num4 - this.saltLength];
			Array.Copy(array, num4, this.recoveredMessage, 0, this.recoveredMessage.Length);
			this.recoveredMessage.CopyTo(this.mBuf, 0);
			this.preSig = signature;
			this.preBlock = array;
			this.preMStart = num4;
			this.preTLength = num;
		}

		// Token: 0x06001B3C RID: 6972 RVA: 0x00094654 File Offset: 0x00093654
		public virtual void Update(byte input)
		{
			if (this.preSig == null && this.messageLength < this.mBuf.Length)
			{
				this.mBuf[this.messageLength++] = input;
				return;
			}
			this.digest.Update(input);
		}

		// Token: 0x06001B3D RID: 6973 RVA: 0x000946A0 File Offset: 0x000936A0
		public virtual void BlockUpdate(byte[] input, int inOff, int length)
		{
			if (this.preSig == null)
			{
				while (length > 0 && this.messageLength < this.mBuf.Length)
				{
					this.Update(input[inOff]);
					inOff++;
					length--;
				}
			}
			if (length > 0)
			{
				this.digest.BlockUpdate(input, inOff, length);
			}
		}

		// Token: 0x06001B3E RID: 6974 RVA: 0x000946F0 File Offset: 0x000936F0
		public virtual void Reset()
		{
			this.digest.Reset();
			this.messageLength = 0;
			if (this.mBuf != null)
			{
				this.ClearBlock(this.mBuf);
			}
			if (this.recoveredMessage != null)
			{
				this.ClearBlock(this.recoveredMessage);
				this.recoveredMessage = null;
			}
			this.fullMessage = false;
			if (this.preSig != null)
			{
				this.preSig = null;
				this.ClearBlock(this.preBlock);
				this.preBlock = null;
			}
		}

		// Token: 0x06001B3F RID: 6975 RVA: 0x00094768 File Offset: 0x00093768
		public virtual byte[] GenerateSignature()
		{
			int digestSize = this.digest.GetDigestSize();
			byte[] array = new byte[digestSize];
			this.digest.DoFinal(array, 0);
			byte[] array2 = new byte[8];
			this.LtoOSP((long)(this.messageLength * 8), array2);
			this.digest.BlockUpdate(array2, 0, array2.Length);
			this.digest.BlockUpdate(this.mBuf, 0, this.messageLength);
			this.digest.BlockUpdate(array, 0, array.Length);
			byte[] array3;
			if (this.standardSalt != null)
			{
				array3 = this.standardSalt;
			}
			else
			{
				array3 = new byte[this.saltLength];
				this.random.NextBytes(array3);
			}
			this.digest.BlockUpdate(array3, 0, array3.Length);
			byte[] array4 = new byte[this.digest.GetDigestSize()];
			this.digest.DoFinal(array4, 0);
			int num = 2;
			if (this.trailer == 188)
			{
				num = 1;
			}
			int num2 = this.block.Length - this.messageLength - array3.Length - this.hLen - num - 1;
			this.block[num2] = 1;
			Array.Copy(this.mBuf, 0, this.block, num2 + 1, this.messageLength);
			Array.Copy(array3, 0, this.block, num2 + 1 + this.messageLength, array3.Length);
			byte[] array5 = this.MaskGeneratorFunction1(array4, 0, array4.Length, this.block.Length - this.hLen - num);
			byte[] array6;
			for (int num3 = 0; num3 != array5.Length; num3++)
			{
				IntPtr intPtr;
				(array6 = this.block)[(int)(intPtr = (IntPtr)num3)] = array6[(int)intPtr] ^ array5[num3];
			}
			Array.Copy(array4, 0, this.block, this.block.Length - this.hLen - num, this.hLen);
			if (this.trailer == 188)
			{
				this.block[this.block.Length - 1] = 188;
			}
			else
			{
				this.block[this.block.Length - 2] = (byte)((uint)this.trailer >> 8);
				this.block[this.block.Length - 1] = (byte)this.trailer;
			}
			(array6 = this.block)[0] = array6[0] & 127;
			byte[] array7 = this.cipher.ProcessBlock(this.block, 0, this.block.Length);
			this.ClearBlock(this.mBuf);
			this.ClearBlock(this.block);
			this.messageLength = 0;
			return array7;
		}

		// Token: 0x06001B40 RID: 6976 RVA: 0x000949D0 File Offset: 0x000939D0
		public virtual bool VerifySignature(byte[] signature)
		{
			byte[] array = new byte[this.hLen];
			this.digest.DoFinal(array, 0);
			if (this.preSig == null)
			{
				try
				{
					this.UpdateWithRecoveredMessage(signature);
					goto IL_004F;
				}
				catch (Exception)
				{
					return false;
				}
			}
			if (!Arrays.AreEqual(this.preSig, signature))
			{
				throw new InvalidOperationException("UpdateWithRecoveredMessage called on different signature");
			}
			IL_004F:
			byte[] array2 = this.preBlock;
			int num = this.preMStart;
			int num2 = this.preTLength;
			this.preSig = null;
			this.preBlock = null;
			byte[] array3 = new byte[8];
			this.LtoOSP((long)(this.recoveredMessage.Length * 8), array3);
			this.digest.BlockUpdate(array3, 0, array3.Length);
			if (this.recoveredMessage.Length != 0)
			{
				this.digest.BlockUpdate(this.recoveredMessage, 0, this.recoveredMessage.Length);
			}
			this.digest.BlockUpdate(array, 0, array.Length);
			if (this.standardSalt != null)
			{
				this.digest.BlockUpdate(this.standardSalt, 0, this.standardSalt.Length);
			}
			else
			{
				this.digest.BlockUpdate(array2, num + this.recoveredMessage.Length, this.saltLength);
			}
			byte[] array4 = new byte[this.digest.GetDigestSize()];
			this.digest.DoFinal(array4, 0);
			int num3 = array2.Length - num2 - array4.Length;
			bool flag = true;
			for (int num4 = 0; num4 != array4.Length; num4++)
			{
				if (array4[num4] != array2[num3 + num4])
				{
					flag = false;
				}
			}
			this.ClearBlock(array2);
			this.ClearBlock(array4);
			if (!flag)
			{
				this.fullMessage = false;
				this.ClearBlock(this.recoveredMessage);
				return false;
			}
			if (this.messageLength != 0)
			{
				if (!this.IsSameAs(this.mBuf, this.recoveredMessage))
				{
					this.ClearBlock(this.mBuf);
					return false;
				}
				this.messageLength = 0;
			}
			this.ClearBlock(this.mBuf);
			return true;
		}

		// Token: 0x06001B41 RID: 6977 RVA: 0x00094BCC File Offset: 0x00093BCC
		public virtual bool HasFullMessage()
		{
			return this.fullMessage;
		}

		// Token: 0x06001B42 RID: 6978 RVA: 0x00094BE0 File Offset: 0x00093BE0
		private void ItoOSP(int i, byte[] sp)
		{
			sp[0] = (byte)((uint)i >> 24);
			sp[1] = (byte)((uint)i >> 16);
			sp[2] = (byte)((uint)i >> 8);
			sp[3] = (byte)i;
		}

		// Token: 0x06001B43 RID: 6979 RVA: 0x00094C0C File Offset: 0x00093C0C
		private void LtoOSP(long l, byte[] sp)
		{
			sp[0] = (byte)((ulong)l >> 56);
			sp[1] = (byte)((ulong)l >> 48);
			sp[2] = (byte)((ulong)l >> 40);
			sp[3] = (byte)((ulong)l >> 32);
			sp[4] = (byte)((ulong)l >> 24);
			sp[5] = (byte)((ulong)l >> 16);
			sp[6] = (byte)((ulong)l >> 8);
			sp[7] = (byte)l;
		}

		// Token: 0x06001B44 RID: 6980 RVA: 0x00094C58 File Offset: 0x00093C58
		private byte[] MaskGeneratorFunction1(byte[] Z, int zOff, int zLen, int length)
		{
			byte[] array = new byte[length];
			byte[] array2 = new byte[this.hLen];
			byte[] array3 = new byte[4];
			int num = 0;
			this.digest.Reset();
			do
			{
				this.ItoOSP(num, array3);
				this.digest.BlockUpdate(Z, zOff, zLen);
				this.digest.BlockUpdate(array3, 0, array3.Length);
				this.digest.DoFinal(array2, 0);
				Array.Copy(array2, 0, array, num * this.hLen, this.hLen);
			}
			while (++num < length / this.hLen);
			if (num * this.hLen < length)
			{
				this.ItoOSP(num, array3);
				this.digest.BlockUpdate(Z, zOff, zLen);
				this.digest.BlockUpdate(array3, 0, array3.Length);
				this.digest.DoFinal(array2, 0);
				Array.Copy(array2, 0, array, num * this.hLen, array.Length - num * this.hLen);
			}
			return array;
		}

		// Token: 0x0400106E RID: 4206
		[Obsolete("Use 'IsoTrailers' instead")]
		public const int TrailerImplicit = 188;

		// Token: 0x0400106F RID: 4207
		[Obsolete("Use 'IsoTrailers' instead")]
		public const int TrailerRipeMD160 = 12748;

		// Token: 0x04001070 RID: 4208
		[Obsolete("Use 'IsoTrailers' instead")]
		public const int TrailerRipeMD128 = 13004;

		// Token: 0x04001071 RID: 4209
		[Obsolete("Use 'IsoTrailers' instead")]
		public const int TrailerSha1 = 13260;

		// Token: 0x04001072 RID: 4210
		[Obsolete("Use 'IsoTrailers' instead")]
		public const int TrailerSha256 = 13516;

		// Token: 0x04001073 RID: 4211
		[Obsolete("Use 'IsoTrailers' instead")]
		public const int TrailerSha512 = 13772;

		// Token: 0x04001074 RID: 4212
		[Obsolete("Use 'IsoTrailers' instead")]
		public const int TrailerSha384 = 14028;

		// Token: 0x04001075 RID: 4213
		[Obsolete("Use 'IsoTrailers' instead")]
		public const int TrailerWhirlpool = 14284;

		// Token: 0x04001076 RID: 4214
		private IDigest digest;

		// Token: 0x04001077 RID: 4215
		private IAsymmetricBlockCipher cipher;

		// Token: 0x04001078 RID: 4216
		private SecureRandom random;

		// Token: 0x04001079 RID: 4217
		private byte[] standardSalt;

		// Token: 0x0400107A RID: 4218
		private int hLen;

		// Token: 0x0400107B RID: 4219
		private int trailer;

		// Token: 0x0400107C RID: 4220
		private int keyBits;

		// Token: 0x0400107D RID: 4221
		private byte[] block;

		// Token: 0x0400107E RID: 4222
		private byte[] mBuf;

		// Token: 0x0400107F RID: 4223
		private int messageLength;

		// Token: 0x04001080 RID: 4224
		private readonly int saltLength;

		// Token: 0x04001081 RID: 4225
		private bool fullMessage;

		// Token: 0x04001082 RID: 4226
		private byte[] recoveredMessage;

		// Token: 0x04001083 RID: 4227
		private byte[] preSig;

		// Token: 0x04001084 RID: 4228
		private byte[] preBlock;

		// Token: 0x04001085 RID: 4229
		private int preMStart;

		// Token: 0x04001086 RID: 4230
		private int preTLength;
	}
}
