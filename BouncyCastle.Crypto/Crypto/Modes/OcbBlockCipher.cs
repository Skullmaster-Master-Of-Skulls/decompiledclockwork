using System;
using System.Collections;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Modes
{
	// Token: 0x0200037E RID: 894
	public class OcbBlockCipher : IAeadBlockCipher
	{
		// Token: 0x0600185A RID: 6234 RVA: 0x00089DC4 File Offset: 0x00088DC4
		public OcbBlockCipher(IBlockCipher hashCipher, IBlockCipher mainCipher)
		{
			if (hashCipher == null)
			{
				throw new ArgumentNullException("hashCipher");
			}
			if (hashCipher.GetBlockSize() != 16)
			{
				throw new ArgumentException("must have a block size of " + 16, "hashCipher");
			}
			if (mainCipher == null)
			{
				throw new ArgumentNullException("mainCipher");
			}
			if (mainCipher.GetBlockSize() != 16)
			{
				throw new ArgumentException("must have a block size of " + 16, "mainCipher");
			}
			if (!hashCipher.AlgorithmName.Equals(mainCipher.AlgorithmName))
			{
				throw new ArgumentException("'hashCipher' and 'mainCipher' must be the same algorithm");
			}
			this.hashCipher = hashCipher;
			this.mainCipher = mainCipher;
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x00089E9C File Offset: 0x00088E9C
		public virtual IBlockCipher GetUnderlyingCipher()
		{
			return this.mainCipher;
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x0600185C RID: 6236 RVA: 0x00089EB0 File Offset: 0x00088EB0
		public virtual string AlgorithmName
		{
			get
			{
				return this.mainCipher.AlgorithmName + "/OCB";
			}
		}

		// Token: 0x0600185D RID: 6237 RVA: 0x00089ED4 File Offset: 0x00088ED4
		public virtual void Init(bool forEncryption, ICipherParameters parameters)
		{
			bool flag = this.forEncryption;
			this.forEncryption = forEncryption;
			this.macBlock = null;
			byte[] array;
			KeyParameter keyParameter;
			if (parameters is AeadParameters)
			{
				AeadParameters aeadParameters = (AeadParameters)parameters;
				array = aeadParameters.GetNonce();
				this.initialAssociatedText = aeadParameters.GetAssociatedText();
				int num = aeadParameters.MacSize;
				if (num < 64 || num > 128 || num % 8 != 0)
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
					throw new ArgumentException("invalid parameters passed to OCB");
				}
				ParametersWithIV parametersWithIV = (ParametersWithIV)parameters;
				array = parametersWithIV.GetIV();
				this.initialAssociatedText = null;
				this.macSize = 16;
				keyParameter = (KeyParameter)parametersWithIV.Parameters;
			}
			this.hashBlock = new byte[16];
			this.mainBlock = new byte[forEncryption ? 16 : (16 + this.macSize)];
			if (array == null)
			{
				array = new byte[0];
			}
			if (array.Length > 15)
			{
				throw new ArgumentException("IV must be no more than 15 bytes");
			}
			if (keyParameter != null)
			{
				this.hashCipher.Init(true, keyParameter);
				this.mainCipher.Init(forEncryption, keyParameter);
				this.KtopInput = null;
			}
			else if (flag != forEncryption)
			{
				throw new ArgumentException("cannot change encrypting state without providing key.");
			}
			this.L_Asterisk = new byte[16];
			this.hashCipher.ProcessBlock(this.L_Asterisk, 0, this.L_Asterisk, 0);
			this.L_Dollar = OcbBlockCipher.OCB_double(this.L_Asterisk);
			this.L = Platform.CreateArrayList();
			this.L.Add(OcbBlockCipher.OCB_double(this.L_Dollar));
			int num2 = this.ProcessNonce(array);
			int num3 = num2 % 8;
			int num4 = num2 / 8;
			if (num3 == 0)
			{
				Array.Copy(this.Stretch, num4, this.OffsetMAIN_0, 0, 16);
			}
			else
			{
				for (int i = 0; i < 16; i++)
				{
					uint num5 = (uint)this.Stretch[num4];
					uint num6 = (uint)this.Stretch[++num4];
					this.OffsetMAIN_0[i] = (byte)((num5 << num3) | (num6 >> 8 - num3));
				}
			}
			this.hashBlockPos = 0;
			this.mainBlockPos = 0;
			this.hashBlockCount = 0L;
			this.mainBlockCount = 0L;
			this.OffsetHASH = new byte[16];
			this.Sum = new byte[16];
			Array.Copy(this.OffsetMAIN_0, 0, this.OffsetMAIN, 0, 16);
			this.Checksum = new byte[16];
			if (this.initialAssociatedText != null)
			{
				this.ProcessAadBytes(this.initialAssociatedText, 0, this.initialAssociatedText.Length);
			}
		}

		// Token: 0x0600185E RID: 6238 RVA: 0x0008A164 File Offset: 0x00089164
		protected virtual int ProcessNonce(byte[] N)
		{
			byte[] array = new byte[16];
			Array.Copy(N, 0, array, array.Length - N.Length, N.Length);
			array[0] = (byte)(this.macSize << 4);
			byte[] array2;
			IntPtr intPtr;
			(array2 = array)[(int)(intPtr = (IntPtr)(15 - N.Length))] = array2[(int)intPtr] | 1;
			int num = (int)(array[15] & 63);
			(array2 = array)[15] = array2[15] & 192;
			if (this.KtopInput == null || !Arrays.AreEqual(array, this.KtopInput))
			{
				byte[] array3 = new byte[16];
				this.KtopInput = array;
				this.hashCipher.ProcessBlock(this.KtopInput, 0, array3, 0);
				Array.Copy(array3, 0, this.Stretch, 0, 16);
				for (int i = 0; i < 8; i++)
				{
					this.Stretch[16 + i] = array3[i] ^ array3[i + 1];
				}
			}
			return num;
		}

		// Token: 0x0600185F RID: 6239 RVA: 0x0008A234 File Offset: 0x00089234
		public virtual int GetBlockSize()
		{
			return 16;
		}

		// Token: 0x06001860 RID: 6240 RVA: 0x0008A244 File Offset: 0x00089244
		public virtual byte[] GetMac()
		{
			return Arrays.Clone(this.macBlock);
		}

		// Token: 0x06001861 RID: 6241 RVA: 0x0008A25C File Offset: 0x0008925C
		public virtual int GetOutputSize(int len)
		{
			int num = len + this.mainBlockPos;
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

		// Token: 0x06001862 RID: 6242 RVA: 0x0008A298 File Offset: 0x00089298
		public virtual int GetUpdateOutputSize(int len)
		{
			int num = len + this.mainBlockPos;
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

		// Token: 0x06001863 RID: 6243 RVA: 0x0008A2D0 File Offset: 0x000892D0
		public virtual void ProcessAadByte(byte input)
		{
			this.hashBlock[this.hashBlockPos] = input;
			if (++this.hashBlockPos == this.hashBlock.Length)
			{
				this.ProcessHashBlock();
			}
		}

		// Token: 0x06001864 RID: 6244 RVA: 0x0008A30C File Offset: 0x0008930C
		public virtual void ProcessAadBytes(byte[] input, int off, int len)
		{
			for (int i = 0; i < len; i++)
			{
				this.hashBlock[this.hashBlockPos] = input[off + i];
				if (++this.hashBlockPos == this.hashBlock.Length)
				{
					this.ProcessHashBlock();
				}
			}
		}

		// Token: 0x06001865 RID: 6245 RVA: 0x0008A358 File Offset: 0x00089358
		public virtual int ProcessByte(byte input, byte[] output, int outOff)
		{
			this.mainBlock[this.mainBlockPos] = input;
			if (++this.mainBlockPos == this.mainBlock.Length)
			{
				this.ProcessMainBlock(output, outOff);
				return 16;
			}
			return 0;
		}

		// Token: 0x06001866 RID: 6246 RVA: 0x0008A39C File Offset: 0x0008939C
		public virtual int ProcessBytes(byte[] input, int inOff, int len, byte[] output, int outOff)
		{
			int num = 0;
			for (int i = 0; i < len; i++)
			{
				this.mainBlock[this.mainBlockPos] = input[inOff + i];
				if (++this.mainBlockPos == this.mainBlock.Length)
				{
					this.ProcessMainBlock(output, outOff + num);
					num += 16;
				}
			}
			return num;
		}

		// Token: 0x06001867 RID: 6247 RVA: 0x0008A3F8 File Offset: 0x000893F8
		public virtual int DoFinal(byte[] output, int outOff)
		{
			byte[] array = null;
			if (!this.forEncryption)
			{
				if (this.mainBlockPos < this.macSize)
				{
					throw new InvalidCipherTextException("data too short");
				}
				this.mainBlockPos -= this.macSize;
				array = new byte[this.macSize];
				Array.Copy(this.mainBlock, this.mainBlockPos, array, 0, this.macSize);
			}
			if (this.hashBlockPos > 0)
			{
				OcbBlockCipher.OCB_extend(this.hashBlock, this.hashBlockPos);
				this.UpdateHASH(this.L_Asterisk);
			}
			if (this.mainBlockPos > 0)
			{
				if (this.forEncryption)
				{
					OcbBlockCipher.OCB_extend(this.mainBlock, this.mainBlockPos);
					OcbBlockCipher.Xor(this.Checksum, this.mainBlock);
				}
				OcbBlockCipher.Xor(this.OffsetMAIN, this.L_Asterisk);
				byte[] array2 = new byte[16];
				this.hashCipher.ProcessBlock(this.OffsetMAIN, 0, array2, 0);
				OcbBlockCipher.Xor(this.mainBlock, array2);
				Check.OutputLength(output, outOff, this.mainBlockPos, "Output buffer too short");
				Array.Copy(this.mainBlock, 0, output, outOff, this.mainBlockPos);
				if (!this.forEncryption)
				{
					OcbBlockCipher.OCB_extend(this.mainBlock, this.mainBlockPos);
					OcbBlockCipher.Xor(this.Checksum, this.mainBlock);
				}
			}
			OcbBlockCipher.Xor(this.Checksum, this.OffsetMAIN);
			OcbBlockCipher.Xor(this.Checksum, this.L_Dollar);
			this.hashCipher.ProcessBlock(this.Checksum, 0, this.Checksum, 0);
			OcbBlockCipher.Xor(this.Checksum, this.Sum);
			this.macBlock = new byte[this.macSize];
			Array.Copy(this.Checksum, 0, this.macBlock, 0, this.macSize);
			int num = this.mainBlockPos;
			if (this.forEncryption)
			{
				Check.OutputLength(output, outOff, num + this.macSize, "Output buffer too short");
				Array.Copy(this.macBlock, 0, output, outOff + num, this.macSize);
				num += this.macSize;
			}
			else if (!Arrays.ConstantTimeAreEqual(this.macBlock, array))
			{
				throw new InvalidCipherTextException("mac check in OCB failed");
			}
			this.Reset(false);
			return num;
		}

		// Token: 0x06001868 RID: 6248 RVA: 0x0008A624 File Offset: 0x00089624
		public virtual void Reset()
		{
			this.Reset(true);
		}

		// Token: 0x06001869 RID: 6249 RVA: 0x0008A638 File Offset: 0x00089638
		protected virtual void Clear(byte[] bs)
		{
			if (bs != null)
			{
				Array.Clear(bs, 0, bs.Length);
			}
		}

		// Token: 0x0600186A RID: 6250 RVA: 0x0008A654 File Offset: 0x00089654
		protected virtual byte[] GetLSub(int n)
		{
			while (n >= this.L.Count)
			{
				this.L.Add(OcbBlockCipher.OCB_double((byte[])this.L[this.L.Count - 1]));
			}
			return (byte[])this.L[n];
		}

		// Token: 0x0600186B RID: 6251 RVA: 0x0008A6B0 File Offset: 0x000896B0
		protected virtual void ProcessHashBlock()
		{
			this.UpdateHASH(this.GetLSub(OcbBlockCipher.OCB_ntz(this.hashBlockCount += 1L)));
			this.hashBlockPos = 0;
		}

		// Token: 0x0600186C RID: 6252 RVA: 0x0008A6E8 File Offset: 0x000896E8
		protected virtual void ProcessMainBlock(byte[] output, int outOff)
		{
			Check.DataLength(output, outOff, 16, "Output buffer too short");
			if (this.forEncryption)
			{
				OcbBlockCipher.Xor(this.Checksum, this.mainBlock);
				this.mainBlockPos = 0;
			}
			OcbBlockCipher.Xor(this.OffsetMAIN, this.GetLSub(OcbBlockCipher.OCB_ntz(this.mainBlockCount += 1L)));
			OcbBlockCipher.Xor(this.mainBlock, this.OffsetMAIN);
			this.mainCipher.ProcessBlock(this.mainBlock, 0, this.mainBlock, 0);
			OcbBlockCipher.Xor(this.mainBlock, this.OffsetMAIN);
			Array.Copy(this.mainBlock, 0, output, outOff, 16);
			if (!this.forEncryption)
			{
				OcbBlockCipher.Xor(this.Checksum, this.mainBlock);
				Array.Copy(this.mainBlock, 16, this.mainBlock, 0, this.macSize);
				this.mainBlockPos = this.macSize;
			}
		}

		// Token: 0x0600186D RID: 6253 RVA: 0x0008A7D8 File Offset: 0x000897D8
		protected virtual void Reset(bool clearMac)
		{
			this.hashCipher.Reset();
			this.mainCipher.Reset();
			this.Clear(this.hashBlock);
			this.Clear(this.mainBlock);
			this.hashBlockPos = 0;
			this.mainBlockPos = 0;
			this.hashBlockCount = 0L;
			this.mainBlockCount = 0L;
			this.Clear(this.OffsetHASH);
			this.Clear(this.Sum);
			Array.Copy(this.OffsetMAIN_0, 0, this.OffsetMAIN, 0, 16);
			this.Clear(this.Checksum);
			if (clearMac)
			{
				this.macBlock = null;
			}
			if (this.initialAssociatedText != null)
			{
				this.ProcessAadBytes(this.initialAssociatedText, 0, this.initialAssociatedText.Length);
			}
		}

		// Token: 0x0600186E RID: 6254 RVA: 0x0008A894 File Offset: 0x00089894
		protected virtual void UpdateHASH(byte[] LSub)
		{
			OcbBlockCipher.Xor(this.OffsetHASH, LSub);
			OcbBlockCipher.Xor(this.hashBlock, this.OffsetHASH);
			this.hashCipher.ProcessBlock(this.hashBlock, 0, this.hashBlock, 0);
			OcbBlockCipher.Xor(this.Sum, this.hashBlock);
		}

		// Token: 0x0600186F RID: 6255 RVA: 0x0008A8EC File Offset: 0x000898EC
		protected static byte[] OCB_double(byte[] block)
		{
			byte[] array = new byte[16];
			int num = OcbBlockCipher.ShiftLeft(block, array);
			byte[] array2;
			(array2 = array)[15] = array2[15] ^ (byte)(135 >> (1 - num << 3));
			return array;
		}

		// Token: 0x06001870 RID: 6256 RVA: 0x0008A928 File Offset: 0x00089928
		protected static void OCB_extend(byte[] block, int pos)
		{
			block[pos] = 128;
			while (++pos < 16)
			{
				block[pos] = 0;
			}
		}

		// Token: 0x06001871 RID: 6257 RVA: 0x0008A950 File Offset: 0x00089950
		protected static int OCB_ntz(long x)
		{
			if (x == 0L)
			{
				return 64;
			}
			int num = 0;
			ulong num2 = (ulong)x;
			while ((num2 & 1UL) == 0UL)
			{
				num++;
				num2 >>= 1;
			}
			return num;
		}

		// Token: 0x06001872 RID: 6258 RVA: 0x0008A97C File Offset: 0x0008997C
		protected static int ShiftLeft(byte[] block, byte[] output)
		{
			int num = 16;
			uint num2 = 0U;
			while (--num >= 0)
			{
				uint num3 = (uint)block[num];
				output[num] = (byte)((num3 << 1) | num2);
				num2 = (num3 >> 7) & 1U;
			}
			return (int)num2;
		}

		// Token: 0x06001873 RID: 6259 RVA: 0x0008A9AC File Offset: 0x000899AC
		protected static void Xor(byte[] block, byte[] val)
		{
			for (int i = 15; i >= 0; i--)
			{
				IntPtr intPtr;
				block[(int)(intPtr = (IntPtr)i)] = block[(int)intPtr] ^ val[i];
			}
		}

		// Token: 0x04000F28 RID: 3880
		private const int BLOCK_SIZE = 16;

		// Token: 0x04000F29 RID: 3881
		private readonly IBlockCipher hashCipher;

		// Token: 0x04000F2A RID: 3882
		private readonly IBlockCipher mainCipher;

		// Token: 0x04000F2B RID: 3883
		private bool forEncryption;

		// Token: 0x04000F2C RID: 3884
		private int macSize;

		// Token: 0x04000F2D RID: 3885
		private byte[] initialAssociatedText;

		// Token: 0x04000F2E RID: 3886
		private IList L;

		// Token: 0x04000F2F RID: 3887
		private byte[] L_Asterisk;

		// Token: 0x04000F30 RID: 3888
		private byte[] L_Dollar;

		// Token: 0x04000F31 RID: 3889
		private byte[] KtopInput = null;

		// Token: 0x04000F32 RID: 3890
		private byte[] Stretch = new byte[24];

		// Token: 0x04000F33 RID: 3891
		private byte[] OffsetMAIN_0 = new byte[16];

		// Token: 0x04000F34 RID: 3892
		private byte[] hashBlock;

		// Token: 0x04000F35 RID: 3893
		private byte[] mainBlock;

		// Token: 0x04000F36 RID: 3894
		private int hashBlockPos;

		// Token: 0x04000F37 RID: 3895
		private int mainBlockPos;

		// Token: 0x04000F38 RID: 3896
		private long hashBlockCount;

		// Token: 0x04000F39 RID: 3897
		private long mainBlockCount;

		// Token: 0x04000F3A RID: 3898
		private byte[] OffsetHASH;

		// Token: 0x04000F3B RID: 3899
		private byte[] Sum;

		// Token: 0x04000F3C RID: 3900
		private byte[] OffsetMAIN = new byte[16];

		// Token: 0x04000F3D RID: 3901
		private byte[] Checksum;

		// Token: 0x04000F3E RID: 3902
		private byte[] macBlock;
	}
}
