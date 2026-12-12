using System;
using Org.BouncyCastle.Crypto.Modes.Gcm;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Utilities;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Modes
{
	// Token: 0x0200037C RID: 892
	public class GcmBlockCipher : IAeadBlockCipher
	{
		// Token: 0x06001838 RID: 6200 RVA: 0x00088F28 File Offset: 0x00087F28
		public GcmBlockCipher(IBlockCipher c)
			: this(c, null)
		{
		}

		// Token: 0x06001839 RID: 6201 RVA: 0x00088F40 File Offset: 0x00087F40
		public GcmBlockCipher(IBlockCipher c, IGcmMultiplier m)
		{
			if (c.GetBlockSize() != 16)
			{
				throw new ArgumentException("cipher required with a block size of " + 16 + ".");
			}
			if (m == null)
			{
				m = new Tables8kGcmMultiplier();
			}
			this.cipher = c;
			this.multiplier = m;
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x0600183A RID: 6202 RVA: 0x00088F94 File Offset: 0x00087F94
		public virtual string AlgorithmName
		{
			get
			{
				return this.cipher.AlgorithmName + "/GCM";
			}
		}

		// Token: 0x0600183B RID: 6203 RVA: 0x00088FB8 File Offset: 0x00087FB8
		public IBlockCipher GetUnderlyingCipher()
		{
			return this.cipher;
		}

		// Token: 0x0600183C RID: 6204 RVA: 0x00088FCC File Offset: 0x00087FCC
		public virtual int GetBlockSize()
		{
			return 16;
		}

		// Token: 0x0600183D RID: 6205 RVA: 0x00088FDC File Offset: 0x00087FDC
		public virtual void Init(bool forEncryption, ICipherParameters parameters)
		{
			this.forEncryption = forEncryption;
			this.macBlock = null;
			KeyParameter keyParameter;
			if (parameters is AeadParameters)
			{
				AeadParameters aeadParameters = (AeadParameters)parameters;
				this.nonce = aeadParameters.GetNonce();
				this.initialAssociatedText = aeadParameters.GetAssociatedText();
				int num = aeadParameters.MacSize;
				if (num < 32 || num > 128 || num % 8 != 0)
				{
					throw new ArgumentException("Invalid value for MAC size: " + num);
				}
				this.macSize = num / 8;
				keyParameter = aeadParameters.Key;
			}
			else
			{
				if (!(parameters is ParametersWithIV))
				{
					throw new ArgumentException("invalid parameters passed to GCM");
				}
				ParametersWithIV parametersWithIV = (ParametersWithIV)parameters;
				this.nonce = parametersWithIV.GetIV();
				this.initialAssociatedText = null;
				this.macSize = 16;
				keyParameter = (KeyParameter)parametersWithIV.Parameters;
			}
			int num2 = (forEncryption ? 16 : (16 + this.macSize));
			this.bufBlock = new byte[num2];
			if (this.nonce == null || this.nonce.Length < 1)
			{
				throw new ArgumentException("IV must be at least 1 byte");
			}
			if (keyParameter != null)
			{
				this.cipher.Init(true, keyParameter);
				this.H = new byte[16];
				this.cipher.ProcessBlock(this.H, 0, this.H, 0);
				this.multiplier.Init(this.H);
				this.exp = null;
			}
			else if (this.H == null)
			{
				throw new ArgumentException("Key must be specified in initial init");
			}
			this.J0 = new byte[16];
			if (this.nonce.Length == 12)
			{
				Array.Copy(this.nonce, 0, this.J0, 0, this.nonce.Length);
				this.J0[15] = 1;
			}
			else
			{
				this.gHASH(this.J0, this.nonce, this.nonce.Length);
				byte[] array = new byte[16];
				Pack.UInt64_To_BE((ulong)((long)this.nonce.Length * 8L), array, 8);
				this.gHASHBlock(this.J0, array);
			}
			this.S = new byte[16];
			this.S_at = new byte[16];
			this.S_atPre = new byte[16];
			this.atBlock = new byte[16];
			this.atBlockPos = 0;
			this.atLength = 0UL;
			this.atLengthPre = 0UL;
			this.counter = Arrays.Clone(this.J0);
			this.bufOff = 0;
			this.totalLength = 0UL;
			if (this.initialAssociatedText != null)
			{
				this.ProcessAadBytes(this.initialAssociatedText, 0, this.initialAssociatedText.Length);
			}
		}

		// Token: 0x0600183E RID: 6206 RVA: 0x00089250 File Offset: 0x00088250
		public virtual byte[] GetMac()
		{
			return Arrays.Clone(this.macBlock);
		}

		// Token: 0x0600183F RID: 6207 RVA: 0x00089268 File Offset: 0x00088268
		public virtual int GetOutputSize(int len)
		{
			int num = len + this.bufOff;
			if (this.forEncryption)
			{
				return num + this.macSize;
			}
			if (num >= this.macSize)
			{
				return num - this.macSize;
			}
			return 0;
		}

		// Token: 0x06001840 RID: 6208 RVA: 0x000892A4 File Offset: 0x000882A4
		public virtual int GetUpdateOutputSize(int len)
		{
			int num = len + this.bufOff;
			if (!this.forEncryption)
			{
				if (num < this.macSize)
				{
					return 0;
				}
				num -= this.macSize;
			}
			return num - num % 16;
		}

		// Token: 0x06001841 RID: 6209 RVA: 0x000892DC File Offset: 0x000882DC
		public virtual void ProcessAadByte(byte input)
		{
			this.atBlock[this.atBlockPos] = input;
			if (++this.atBlockPos == 16)
			{
				this.gHASHBlock(this.S_at, this.atBlock);
				this.atBlockPos = 0;
				this.atLength += 16UL;
			}
		}

		// Token: 0x06001842 RID: 6210 RVA: 0x00089338 File Offset: 0x00088338
		public virtual void ProcessAadBytes(byte[] inBytes, int inOff, int len)
		{
			for (int i = 0; i < len; i++)
			{
				this.atBlock[this.atBlockPos] = inBytes[inOff + i];
				if (++this.atBlockPos == 16)
				{
					this.gHASHBlock(this.S_at, this.atBlock);
					this.atBlockPos = 0;
					this.atLength += 16UL;
				}
			}
		}

		// Token: 0x06001843 RID: 6211 RVA: 0x000893A4 File Offset: 0x000883A4
		private void InitCipher()
		{
			if (this.atLength > 0UL)
			{
				Array.Copy(this.S_at, 0, this.S_atPre, 0, 16);
				this.atLengthPre = this.atLength;
			}
			if (this.atBlockPos > 0)
			{
				this.gHASHPartial(this.S_atPre, this.atBlock, 0, this.atBlockPos);
				this.atLengthPre += (ulong)this.atBlockPos;
			}
			if (this.atLengthPre > 0UL)
			{
				Array.Copy(this.S_atPre, 0, this.S, 0, 16);
			}
		}

		// Token: 0x06001844 RID: 6212 RVA: 0x00089434 File Offset: 0x00088434
		public virtual int ProcessByte(byte input, byte[] output, int outOff)
		{
			this.bufBlock[this.bufOff] = input;
			if (++this.bufOff == this.bufBlock.Length)
			{
				this.OutputBlock(output, outOff);
				return 16;
			}
			return 0;
		}

		// Token: 0x06001845 RID: 6213 RVA: 0x00089478 File Offset: 0x00088478
		public virtual int ProcessBytes(byte[] input, int inOff, int len, byte[] output, int outOff)
		{
			if (input.Length < inOff + len)
			{
				throw new DataLengthException("Input buffer too short");
			}
			int num = 0;
			for (int i = 0; i < len; i++)
			{
				this.bufBlock[this.bufOff] = input[inOff + i];
				if (++this.bufOff == this.bufBlock.Length)
				{
					this.OutputBlock(output, outOff + num);
					num += 16;
				}
			}
			return num;
		}

		// Token: 0x06001846 RID: 6214 RVA: 0x000894E8 File Offset: 0x000884E8
		private void OutputBlock(byte[] output, int offset)
		{
			Check.OutputLength(output, offset, 16, "Output buffer too short");
			if (this.totalLength == 0UL)
			{
				this.InitCipher();
			}
			this.gCTRBlock(this.bufBlock, output, offset);
			if (this.forEncryption)
			{
				this.bufOff = 0;
				return;
			}
			Array.Copy(this.bufBlock, 16, this.bufBlock, 0, this.macSize);
			this.bufOff = this.macSize;
		}

		// Token: 0x06001847 RID: 6215 RVA: 0x00089558 File Offset: 0x00088558
		public int DoFinal(byte[] output, int outOff)
		{
			if (this.totalLength == 0UL)
			{
				this.InitCipher();
			}
			int num = this.bufOff;
			if (this.forEncryption)
			{
				Check.OutputLength(output, outOff, num + this.macSize, "Output buffer too short");
			}
			else
			{
				if (num < this.macSize)
				{
					throw new InvalidCipherTextException("data too short");
				}
				num -= this.macSize;
				Check.OutputLength(output, outOff, num, "Output buffer too short");
			}
			if (num > 0)
			{
				this.gCTRPartial(this.bufBlock, 0, num, output, outOff);
			}
			this.atLength += (ulong)this.atBlockPos;
			if (this.atLength > this.atLengthPre)
			{
				if (this.atBlockPos > 0)
				{
					this.gHASHPartial(this.S_at, this.atBlock, 0, this.atBlockPos);
				}
				if (this.atLengthPre > 0UL)
				{
					GcmUtilities.Xor(this.S_at, this.S_atPre);
				}
				long num2 = (long)(this.totalLength * 8UL + 127UL >> 7);
				byte[] array = new byte[16];
				if (this.exp == null)
				{
					this.exp = new Tables1kGcmExponentiator();
					this.exp.Init(this.H);
				}
				this.exp.ExponentiateX(num2, array);
				GcmUtilities.Multiply(this.S_at, array);
				GcmUtilities.Xor(this.S, this.S_at);
			}
			byte[] array2 = new byte[16];
			Pack.UInt64_To_BE(this.atLength * 8UL, array2, 0);
			Pack.UInt64_To_BE(this.totalLength * 8UL, array2, 8);
			this.gHASHBlock(this.S, array2);
			byte[] array3 = new byte[16];
			this.cipher.ProcessBlock(this.J0, 0, array3, 0);
			GcmUtilities.Xor(array3, this.S);
			int num3 = num;
			this.macBlock = new byte[this.macSize];
			Array.Copy(array3, 0, this.macBlock, 0, this.macSize);
			if (this.forEncryption)
			{
				Array.Copy(this.macBlock, 0, output, outOff + this.bufOff, this.macSize);
				num3 += this.macSize;
			}
			else
			{
				byte[] array4 = new byte[this.macSize];
				Array.Copy(this.bufBlock, num, array4, 0, this.macSize);
				if (!Arrays.ConstantTimeAreEqual(this.macBlock, array4))
				{
					throw new InvalidCipherTextException("mac check in GCM failed");
				}
			}
			this.Reset(false);
			return num3;
		}

		// Token: 0x06001848 RID: 6216 RVA: 0x000897A0 File Offset: 0x000887A0
		public virtual void Reset()
		{
			this.Reset(true);
		}

		// Token: 0x06001849 RID: 6217 RVA: 0x000897B4 File Offset: 0x000887B4
		private void Reset(bool clearMac)
		{
			this.cipher.Reset();
			this.S = new byte[16];
			this.S_at = new byte[16];
			this.S_atPre = new byte[16];
			this.atBlock = new byte[16];
			this.atBlockPos = 0;
			this.atLength = 0UL;
			this.atLengthPre = 0UL;
			this.counter = Arrays.Clone(this.J0);
			this.bufOff = 0;
			this.totalLength = 0UL;
			if (this.bufBlock != null)
			{
				Arrays.Fill(this.bufBlock, 0);
			}
			if (clearMac)
			{
				this.macBlock = null;
			}
			if (this.initialAssociatedText != null)
			{
				this.ProcessAadBytes(this.initialAssociatedText, 0, this.initialAssociatedText.Length);
			}
		}

		// Token: 0x0600184A RID: 6218 RVA: 0x00089874 File Offset: 0x00088874
		private void gCTRBlock(byte[] block, byte[] output, int outOff)
		{
			byte[] nextCounterBlock = this.GetNextCounterBlock();
			GcmUtilities.Xor(nextCounterBlock, block);
			Array.Copy(nextCounterBlock, 0, output, outOff, 16);
			this.gHASHBlock(this.S, this.forEncryption ? nextCounterBlock : block);
			this.totalLength += 16UL;
		}

		// Token: 0x0600184B RID: 6219 RVA: 0x000898C4 File Offset: 0x000888C4
		private void gCTRPartial(byte[] buf, int off, int len, byte[] output, int outOff)
		{
			byte[] nextCounterBlock = this.GetNextCounterBlock();
			GcmUtilities.Xor(nextCounterBlock, buf, off, len);
			Array.Copy(nextCounterBlock, 0, output, outOff, len);
			this.gHASHPartial(this.S, this.forEncryption ? nextCounterBlock : buf, 0, len);
			this.totalLength += (ulong)len;
		}

		// Token: 0x0600184C RID: 6220 RVA: 0x00089918 File Offset: 0x00088918
		private void gHASH(byte[] Y, byte[] b, int len)
		{
			for (int i = 0; i < len; i += 16)
			{
				int num = Math.Min(len - i, 16);
				this.gHASHPartial(Y, b, i, num);
			}
		}

		// Token: 0x0600184D RID: 6221 RVA: 0x00089948 File Offset: 0x00088948
		private void gHASHBlock(byte[] Y, byte[] b)
		{
			GcmUtilities.Xor(Y, b);
			this.multiplier.MultiplyH(Y);
		}

		// Token: 0x0600184E RID: 6222 RVA: 0x00089968 File Offset: 0x00088968
		private void gHASHPartial(byte[] Y, byte[] b, int off, int len)
		{
			GcmUtilities.Xor(Y, b, off, len);
			this.multiplier.MultiplyH(Y);
		}

		// Token: 0x0600184F RID: 6223 RVA: 0x0008998C File Offset: 0x0008898C
		private byte[] GetNextCounterBlock()
		{
			uint num = 1U;
			num += (uint)this.counter[15];
			this.counter[15] = (byte)num;
			num >>= 8;
			num += (uint)this.counter[14];
			this.counter[14] = (byte)num;
			num >>= 8;
			num += (uint)this.counter[13];
			this.counter[13] = (byte)num;
			num >>= 8;
			num += (uint)this.counter[12];
			this.counter[12] = (byte)num;
			byte[] array = new byte[16];
			this.cipher.ProcessBlock(this.counter, 0, array, 0);
			return array;
		}

		// Token: 0x04000F08 RID: 3848
		private const int BlockSize = 16;

		// Token: 0x04000F09 RID: 3849
		private readonly IBlockCipher cipher;

		// Token: 0x04000F0A RID: 3850
		private readonly IGcmMultiplier multiplier;

		// Token: 0x04000F0B RID: 3851
		private IGcmExponentiator exp;

		// Token: 0x04000F0C RID: 3852
		private bool forEncryption;

		// Token: 0x04000F0D RID: 3853
		private int macSize;

		// Token: 0x04000F0E RID: 3854
		private byte[] nonce;

		// Token: 0x04000F0F RID: 3855
		private byte[] initialAssociatedText;

		// Token: 0x04000F10 RID: 3856
		private byte[] H;

		// Token: 0x04000F11 RID: 3857
		private byte[] J0;

		// Token: 0x04000F12 RID: 3858
		private byte[] bufBlock;

		// Token: 0x04000F13 RID: 3859
		private byte[] macBlock;

		// Token: 0x04000F14 RID: 3860
		private byte[] S;

		// Token: 0x04000F15 RID: 3861
		private byte[] S_at;

		// Token: 0x04000F16 RID: 3862
		private byte[] S_atPre;

		// Token: 0x04000F17 RID: 3863
		private byte[] counter;

		// Token: 0x04000F18 RID: 3864
		private int bufOff;

		// Token: 0x04000F19 RID: 3865
		private ulong totalLength;

		// Token: 0x04000F1A RID: 3866
		private byte[] atBlock;

		// Token: 0x04000F1B RID: 3867
		private int atBlockPos;

		// Token: 0x04000F1C RID: 3868
		private ulong atLength;

		// Token: 0x04000F1D RID: 3869
		private ulong atLengthPre;
	}
}
