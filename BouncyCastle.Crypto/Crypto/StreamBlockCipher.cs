using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x020004BD RID: 1213
	public class StreamBlockCipher : IStreamCipher
	{
		// Token: 0x0600211D RID: 8477 RVA: 0x000AC480 File Offset: 0x000AB480
		public StreamBlockCipher(IBlockCipher cipher)
		{
			if (cipher == null)
			{
				throw new ArgumentNullException("cipher");
			}
			if (cipher.GetBlockSize() != 1)
			{
				throw new ArgumentException("block cipher block size != 1.", "cipher");
			}
			this.cipher = cipher;
		}

		// Token: 0x0600211E RID: 8478 RVA: 0x000AC4D0 File Offset: 0x000AB4D0
		public void Init(bool forEncryption, ICipherParameters parameters)
		{
			this.cipher.Init(forEncryption, parameters);
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x0600211F RID: 8479 RVA: 0x000AC4EC File Offset: 0x000AB4EC
		public string AlgorithmName
		{
			get
			{
				return this.cipher.AlgorithmName;
			}
		}

		// Token: 0x06002120 RID: 8480 RVA: 0x000AC504 File Offset: 0x000AB504
		public byte ReturnByte(byte input)
		{
			this.oneByte[0] = input;
			this.cipher.ProcessBlock(this.oneByte, 0, this.oneByte, 0);
			return this.oneByte[0];
		}

		// Token: 0x06002121 RID: 8481 RVA: 0x000AC53C File Offset: 0x000AB53C
		public void ProcessBytes(byte[] input, int inOff, int length, byte[] output, int outOff)
		{
			if (outOff + length > output.Length)
			{
				throw new DataLengthException("output buffer too small in ProcessBytes()");
			}
			for (int num = 0; num != length; num++)
			{
				this.cipher.ProcessBlock(input, inOff + num, output, outOff + num);
			}
		}

		// Token: 0x06002122 RID: 8482 RVA: 0x000AC580 File Offset: 0x000AB580
		public void Reset()
		{
			this.cipher.Reset();
		}

		// Token: 0x04001498 RID: 5272
		private readonly IBlockCipher cipher;

		// Token: 0x04001499 RID: 5273
		private readonly byte[] oneByte = new byte[1];
	}
}
