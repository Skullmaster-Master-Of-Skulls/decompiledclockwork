using System;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x020004B6 RID: 1206
	public class BufferedStreamCipher : BufferedCipherBase
	{
		// Token: 0x060020FD RID: 8445 RVA: 0x000AC138 File Offset: 0x000AB138
		public BufferedStreamCipher(IStreamCipher cipher)
		{
			if (cipher == null)
			{
				throw new ArgumentNullException("cipher");
			}
			this.cipher = cipher;
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x060020FE RID: 8446 RVA: 0x000AC160 File Offset: 0x000AB160
		public override string AlgorithmName
		{
			get
			{
				return this.cipher.AlgorithmName;
			}
		}

		// Token: 0x060020FF RID: 8447 RVA: 0x000AC178 File Offset: 0x000AB178
		public override void Init(bool forEncryption, ICipherParameters parameters)
		{
			if (parameters is ParametersWithRandom)
			{
				parameters = ((ParametersWithRandom)parameters).Parameters;
			}
			this.cipher.Init(forEncryption, parameters);
		}

		// Token: 0x06002100 RID: 8448 RVA: 0x000AC1A8 File Offset: 0x000AB1A8
		public override int GetBlockSize()
		{
			return 0;
		}

		// Token: 0x06002101 RID: 8449 RVA: 0x000AC1B8 File Offset: 0x000AB1B8
		public override int GetOutputSize(int inputLen)
		{
			return inputLen;
		}

		// Token: 0x06002102 RID: 8450 RVA: 0x000AC1C8 File Offset: 0x000AB1C8
		public override int GetUpdateOutputSize(int inputLen)
		{
			return inputLen;
		}

		// Token: 0x06002103 RID: 8451 RVA: 0x000AC1D8 File Offset: 0x000AB1D8
		public override byte[] ProcessByte(byte input)
		{
			return new byte[] { this.cipher.ReturnByte(input) };
		}

		// Token: 0x06002104 RID: 8452 RVA: 0x000AC1FC File Offset: 0x000AB1FC
		public override int ProcessByte(byte input, byte[] output, int outOff)
		{
			if (outOff >= output.Length)
			{
				throw new DataLengthException("output buffer too short");
			}
			output[outOff] = this.cipher.ReturnByte(input);
			return 1;
		}

		// Token: 0x06002105 RID: 8453 RVA: 0x000AC22C File Offset: 0x000AB22C
		public override byte[] ProcessBytes(byte[] input, int inOff, int length)
		{
			if (length < 1)
			{
				return null;
			}
			byte[] array = new byte[length];
			this.cipher.ProcessBytes(input, inOff, length, array, 0);
			return array;
		}

		// Token: 0x06002106 RID: 8454 RVA: 0x000AC258 File Offset: 0x000AB258
		public override int ProcessBytes(byte[] input, int inOff, int length, byte[] output, int outOff)
		{
			if (length < 1)
			{
				return 0;
			}
			if (length > 0)
			{
				this.cipher.ProcessBytes(input, inOff, length, output, outOff);
			}
			return length;
		}

		// Token: 0x06002107 RID: 8455 RVA: 0x000AC284 File Offset: 0x000AB284
		public override byte[] DoFinal()
		{
			this.Reset();
			return BufferedCipherBase.EmptyBuffer;
		}

		// Token: 0x06002108 RID: 8456 RVA: 0x000AC29C File Offset: 0x000AB29C
		public override byte[] DoFinal(byte[] input, int inOff, int length)
		{
			if (length < 1)
			{
				return BufferedCipherBase.EmptyBuffer;
			}
			byte[] array = this.ProcessBytes(input, inOff, length);
			this.Reset();
			return array;
		}

		// Token: 0x06002109 RID: 8457 RVA: 0x000AC2C4 File Offset: 0x000AB2C4
		public override void Reset()
		{
			this.cipher.Reset();
		}

		// Token: 0x04001497 RID: 5271
		private readonly IStreamCipher cipher;
	}
}
