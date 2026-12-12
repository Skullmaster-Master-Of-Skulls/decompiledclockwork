using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x020004B4 RID: 1204
	public class BufferedAsymmetricBlockCipher : BufferedCipherBase
	{
		// Token: 0x060020E6 RID: 8422 RVA: 0x000ABD84 File Offset: 0x000AAD84
		public BufferedAsymmetricBlockCipher(IAsymmetricBlockCipher cipher)
		{
			this.cipher = cipher;
		}

		// Token: 0x060020E7 RID: 8423 RVA: 0x000ABDA0 File Offset: 0x000AADA0
		internal int GetBufferPosition()
		{
			return this.bufOff;
		}

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x060020E8 RID: 8424 RVA: 0x000ABDB4 File Offset: 0x000AADB4
		public override string AlgorithmName
		{
			get
			{
				return this.cipher.AlgorithmName;
			}
		}

		// Token: 0x060020E9 RID: 8425 RVA: 0x000ABDCC File Offset: 0x000AADCC
		public override int GetBlockSize()
		{
			return this.cipher.GetInputBlockSize();
		}

		// Token: 0x060020EA RID: 8426 RVA: 0x000ABDE4 File Offset: 0x000AADE4
		public override int GetOutputSize(int length)
		{
			return this.cipher.GetOutputBlockSize();
		}

		// Token: 0x060020EB RID: 8427 RVA: 0x000ABDFC File Offset: 0x000AADFC
		public override int GetUpdateOutputSize(int length)
		{
			return 0;
		}

		// Token: 0x060020EC RID: 8428 RVA: 0x000ABE0C File Offset: 0x000AAE0C
		public override void Init(bool forEncryption, ICipherParameters parameters)
		{
			this.Reset();
			this.cipher.Init(forEncryption, parameters);
			this.buffer = new byte[this.cipher.GetInputBlockSize() + (forEncryption ? 1 : 0)];
			this.bufOff = 0;
		}

		// Token: 0x060020ED RID: 8429 RVA: 0x000ABE54 File Offset: 0x000AAE54
		public override byte[] ProcessByte(byte input)
		{
			if (this.bufOff >= this.buffer.Length)
			{
				throw new DataLengthException("attempt to process message to long for cipher");
			}
			this.buffer[this.bufOff++] = input;
			return null;
		}

		// Token: 0x060020EE RID: 8430 RVA: 0x000ABE98 File Offset: 0x000AAE98
		public override byte[] ProcessBytes(byte[] input, int inOff, int length)
		{
			if (length < 1)
			{
				return null;
			}
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (this.bufOff + length > this.buffer.Length)
			{
				throw new DataLengthException("attempt to process message to long for cipher");
			}
			Array.Copy(input, inOff, this.buffer, this.bufOff, length);
			this.bufOff += length;
			return null;
		}

		// Token: 0x060020EF RID: 8431 RVA: 0x000ABEFC File Offset: 0x000AAEFC
		public override byte[] DoFinal()
		{
			byte[] array = ((this.bufOff > 0) ? this.cipher.ProcessBlock(this.buffer, 0, this.bufOff) : BufferedCipherBase.EmptyBuffer);
			this.Reset();
			return array;
		}

		// Token: 0x060020F0 RID: 8432 RVA: 0x000ABF3C File Offset: 0x000AAF3C
		public override byte[] DoFinal(byte[] input, int inOff, int length)
		{
			this.ProcessBytes(input, inOff, length);
			return this.DoFinal();
		}

		// Token: 0x060020F1 RID: 8433 RVA: 0x000ABF5C File Offset: 0x000AAF5C
		public override void Reset()
		{
			if (this.buffer != null)
			{
				Array.Clear(this.buffer, 0, this.buffer.Length);
				this.bufOff = 0;
			}
		}

		// Token: 0x04001491 RID: 5265
		private readonly IAsymmetricBlockCipher cipher;

		// Token: 0x04001492 RID: 5266
		private byte[] buffer;

		// Token: 0x04001493 RID: 5267
		private int bufOff;
	}
}
