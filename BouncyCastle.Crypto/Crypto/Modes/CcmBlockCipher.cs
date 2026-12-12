using System;
using System.IO;
using Org.BouncyCastle.Crypto.Macs;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Modes
{
	// Token: 0x02000374 RID: 884
	public class CcmBlockCipher : IAeadBlockCipher
	{
		// Token: 0x060017CC RID: 6092 RVA: 0x0008727C File Offset: 0x0008627C
		public CcmBlockCipher(IBlockCipher cipher)
		{
			this.cipher = cipher;
			this.macBlock = new byte[CcmBlockCipher.BlockSize];
			if (cipher.GetBlockSize() != CcmBlockCipher.BlockSize)
			{
				throw new ArgumentException("cipher required with a block size of " + CcmBlockCipher.BlockSize + ".");
			}
		}

		// Token: 0x060017CD RID: 6093 RVA: 0x000872E8 File Offset: 0x000862E8
		public virtual IBlockCipher GetUnderlyingCipher()
		{
			return this.cipher;
		}

		// Token: 0x060017CE RID: 6094 RVA: 0x000872FC File Offset: 0x000862FC
		public virtual void Init(bool forEncryption, ICipherParameters parameters)
		{
			this.forEncryption = forEncryption;
			ICipherParameters cipherParameters;
			if (parameters is AeadParameters)
			{
				AeadParameters aeadParameters = (AeadParameters)parameters;
				this.nonce = aeadParameters.GetNonce();
				this.initialAssociatedText = aeadParameters.GetAssociatedText();
				this.macSize = aeadParameters.MacSize / 8;
				cipherParameters = aeadParameters.Key;
			}
			else
			{
				if (!(parameters is ParametersWithIV))
				{
					throw new ArgumentException("invalid parameters passed to CCM");
				}
				ParametersWithIV parametersWithIV = (ParametersWithIV)parameters;
				this.nonce = parametersWithIV.GetIV();
				this.initialAssociatedText = null;
				this.macSize = this.macBlock.Length / 2;
				cipherParameters = parametersWithIV.Parameters;
			}
			if (cipherParameters != null)
			{
				this.keyParam = cipherParameters;
			}
			if (this.nonce == null || this.nonce.Length < 7 || this.nonce.Length > 13)
			{
				throw new ArgumentException("nonce must have length from 7 to 13 octets");
			}
			this.Reset();
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x060017CF RID: 6095 RVA: 0x000873D0 File Offset: 0x000863D0
		public virtual string AlgorithmName
		{
			get
			{
				return this.cipher.AlgorithmName + "/CCM";
			}
		}

		// Token: 0x060017D0 RID: 6096 RVA: 0x000873F4 File Offset: 0x000863F4
		public virtual int GetBlockSize()
		{
			return this.cipher.GetBlockSize();
		}

		// Token: 0x060017D1 RID: 6097 RVA: 0x0008740C File Offset: 0x0008640C
		public virtual void ProcessAadByte(byte input)
		{
			this.associatedText.WriteByte(input);
		}

		// Token: 0x060017D2 RID: 6098 RVA: 0x00087428 File Offset: 0x00086428
		public virtual void ProcessAadBytes(byte[] inBytes, int inOff, int len)
		{
			this.associatedText.Write(inBytes, inOff, len);
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x00087444 File Offset: 0x00086444
		public virtual int ProcessByte(byte input, byte[] outBytes, int outOff)
		{
			this.data.WriteByte(input);
			return 0;
		}

		// Token: 0x060017D4 RID: 6100 RVA: 0x00087460 File Offset: 0x00086460
		public virtual int ProcessBytes(byte[] inBytes, int inOff, int inLen, byte[] outBytes, int outOff)
		{
			Check.DataLength(inBytes, inOff, inLen, "Input buffer too short");
			this.data.Write(inBytes, inOff, inLen);
			return 0;
		}

		// Token: 0x060017D5 RID: 6101 RVA: 0x0008748C File Offset: 0x0008648C
		public virtual int DoFinal(byte[] outBytes, int outOff)
		{
			byte[] buffer = this.data.GetBuffer();
			int num = (int)this.data.Position;
			int num2 = this.ProcessPacket(buffer, 0, num, outBytes, outOff);
			this.Reset();
			return num2;
		}

		// Token: 0x060017D6 RID: 6102 RVA: 0x000874C8 File Offset: 0x000864C8
		public virtual void Reset()
		{
			this.cipher.Reset();
			this.associatedText.SetLength(0L);
			this.data.SetLength(0L);
		}

		// Token: 0x060017D7 RID: 6103 RVA: 0x000874FC File Offset: 0x000864FC
		public virtual byte[] GetMac()
		{
			return Arrays.CopyOfRange(this.macBlock, 0, this.macSize);
		}

		// Token: 0x060017D8 RID: 6104 RVA: 0x0008751C File Offset: 0x0008651C
		public virtual int GetUpdateOutputSize(int len)
		{
			return 0;
		}

		// Token: 0x060017D9 RID: 6105 RVA: 0x0008752C File Offset: 0x0008652C
		public virtual int GetOutputSize(int len)
		{
			int num = (int)this.data.Length + len;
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

		// Token: 0x060017DA RID: 6106 RVA: 0x0008756C File Offset: 0x0008656C
		public virtual byte[] ProcessPacket(byte[] input, int inOff, int inLen)
		{
			byte[] array;
			if (this.forEncryption)
			{
				array = new byte[inLen + this.macSize];
			}
			else
			{
				if (inLen < this.macSize)
				{
					throw new InvalidCipherTextException("data too short");
				}
				array = new byte[inLen - this.macSize];
			}
			this.ProcessPacket(input, inOff, inLen, array, 0);
			return array;
		}

		// Token: 0x060017DB RID: 6107 RVA: 0x000875C0 File Offset: 0x000865C0
		public virtual int ProcessPacket(byte[] input, int inOff, int inLen, byte[] output, int outOff)
		{
			if (this.keyParam == null)
			{
				throw new InvalidOperationException("CCM cipher unitialized.");
			}
			int num = this.nonce.Length;
			int num2 = 15 - num;
			if (num2 < 4)
			{
				int num3 = 1 << 8 * num2;
				if (inLen >= num3)
				{
					throw new InvalidOperationException("CCM packet too large for choice of q.");
				}
			}
			byte[] array = new byte[CcmBlockCipher.BlockSize];
			array[0] = (byte)((num2 - 1) & 7);
			this.nonce.CopyTo(array, 1);
			IBlockCipher blockCipher = new SicBlockCipher(this.cipher);
			blockCipher.Init(this.forEncryption, new ParametersWithIV(this.keyParam, array));
			int i = inOff;
			int num4 = outOff;
			int num5;
			if (this.forEncryption)
			{
				num5 = inLen + this.macSize;
				Check.OutputLength(output, outOff, num5, "Output buffer too short.");
				this.CalculateMac(input, inOff, inLen, this.macBlock);
				byte[] array2 = new byte[CcmBlockCipher.BlockSize];
				blockCipher.ProcessBlock(this.macBlock, 0, array2, 0);
				while (i < inOff + inLen - CcmBlockCipher.BlockSize)
				{
					blockCipher.ProcessBlock(input, i, output, num4);
					num4 += CcmBlockCipher.BlockSize;
					i += CcmBlockCipher.BlockSize;
				}
				byte[] array3 = new byte[CcmBlockCipher.BlockSize];
				Array.Copy(input, i, array3, 0, inLen + inOff - i);
				blockCipher.ProcessBlock(array3, 0, array3, 0);
				Array.Copy(array3, 0, output, num4, inLen + inOff - i);
				Array.Copy(array2, 0, output, outOff + inLen, this.macSize);
			}
			else
			{
				if (inLen < this.macSize)
				{
					throw new InvalidCipherTextException("data too short");
				}
				num5 = inLen - this.macSize;
				Check.OutputLength(output, outOff, num5, "Output buffer too short.");
				Array.Copy(input, inOff + num5, this.macBlock, 0, this.macSize);
				blockCipher.ProcessBlock(this.macBlock, 0, this.macBlock, 0);
				for (int num6 = this.macSize; num6 != this.macBlock.Length; num6++)
				{
					this.macBlock[num6] = 0;
				}
				while (i < inOff + num5 - CcmBlockCipher.BlockSize)
				{
					blockCipher.ProcessBlock(input, i, output, num4);
					num4 += CcmBlockCipher.BlockSize;
					i += CcmBlockCipher.BlockSize;
				}
				byte[] array4 = new byte[CcmBlockCipher.BlockSize];
				Array.Copy(input, i, array4, 0, num5 - (i - inOff));
				blockCipher.ProcessBlock(array4, 0, array4, 0);
				Array.Copy(array4, 0, output, num4, num5 - (i - inOff));
				byte[] array5 = new byte[CcmBlockCipher.BlockSize];
				this.CalculateMac(output, outOff, num5, array5);
				if (!Arrays.ConstantTimeAreEqual(this.macBlock, array5))
				{
					throw new InvalidCipherTextException("mac check in CCM failed");
				}
			}
			return num5;
		}

		// Token: 0x060017DC RID: 6108 RVA: 0x00087860 File Offset: 0x00086860
		private int CalculateMac(byte[] data, int dataOff, int dataLen, byte[] macBlock)
		{
			IMac mac = new CbcBlockCipherMac(this.cipher, this.macSize * 8);
			mac.Init(this.keyParam);
			byte[] array = new byte[16];
			byte[] array2;
			if (this.HasAssociatedText())
			{
				(array2 = array)[0] = array2[0] | 64;
			}
			(array2 = array)[0] = array2[0] | (byte)((((mac.GetMacSize() - 2) / 2) & 7) << 3);
			(array2 = array)[0] = array2[0] | (byte)((15 - this.nonce.Length - 1) & 7);
			Array.Copy(this.nonce, 0, array, 1, this.nonce.Length);
			int i = dataLen;
			int num = 1;
			while (i > 0)
			{
				array[array.Length - num] = (byte)(i & 255);
				i >>= 8;
				num++;
			}
			mac.BlockUpdate(array, 0, array.Length);
			if (this.HasAssociatedText())
			{
				int associatedTextLength = this.GetAssociatedTextLength();
				int num2;
				if (associatedTextLength < 65280)
				{
					mac.Update((byte)(associatedTextLength >> 8));
					mac.Update((byte)associatedTextLength);
					num2 = 2;
				}
				else
				{
					mac.Update(byte.MaxValue);
					mac.Update(254);
					mac.Update((byte)(associatedTextLength >> 24));
					mac.Update((byte)(associatedTextLength >> 16));
					mac.Update((byte)(associatedTextLength >> 8));
					mac.Update((byte)associatedTextLength);
					num2 = 6;
				}
				if (this.initialAssociatedText != null)
				{
					mac.BlockUpdate(this.initialAssociatedText, 0, this.initialAssociatedText.Length);
				}
				if (this.associatedText.Position > 0L)
				{
					byte[] buffer = this.associatedText.GetBuffer();
					int num3 = (int)this.associatedText.Position;
					mac.BlockUpdate(buffer, 0, num3);
				}
				num2 = (num2 + associatedTextLength) % 16;
				if (num2 != 0)
				{
					for (int j = num2; j < 16; j++)
					{
						mac.Update(0);
					}
				}
			}
			mac.BlockUpdate(data, dataOff, dataLen);
			return mac.DoFinal(macBlock, 0);
		}

		// Token: 0x060017DD RID: 6109 RVA: 0x00087A2C File Offset: 0x00086A2C
		private int GetAssociatedTextLength()
		{
			return (int)this.associatedText.Length + ((this.initialAssociatedText == null) ? 0 : this.initialAssociatedText.Length);
		}

		// Token: 0x060017DE RID: 6110 RVA: 0x00087A5C File Offset: 0x00086A5C
		private bool HasAssociatedText()
		{
			return this.GetAssociatedTextLength() > 0;
		}

		// Token: 0x04000EE2 RID: 3810
		private static readonly int BlockSize = 16;

		// Token: 0x04000EE3 RID: 3811
		private readonly IBlockCipher cipher;

		// Token: 0x04000EE4 RID: 3812
		private readonly byte[] macBlock;

		// Token: 0x04000EE5 RID: 3813
		private bool forEncryption;

		// Token: 0x04000EE6 RID: 3814
		private byte[] nonce;

		// Token: 0x04000EE7 RID: 3815
		private byte[] initialAssociatedText;

		// Token: 0x04000EE8 RID: 3816
		private int macSize;

		// Token: 0x04000EE9 RID: 3817
		private ICipherParameters keyParam;

		// Token: 0x04000EEA RID: 3818
		private readonly MemoryStream associatedText = new MemoryStream();

		// Token: 0x04000EEB RID: 3819
		private readonly MemoryStream data = new MemoryStream();
	}
}
