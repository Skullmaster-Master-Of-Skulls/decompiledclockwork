using System;
using System.IO;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x020004B5 RID: 1205
	public class BufferedIesCipher : BufferedCipherBase
	{
		// Token: 0x060020F2 RID: 8434 RVA: 0x000ABF8C File Offset: 0x000AAF8C
		public BufferedIesCipher(IesEngine engine)
		{
			if (engine == null)
			{
				throw new ArgumentNullException("engine");
			}
			this.engine = engine;
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x060020F3 RID: 8435 RVA: 0x000ABFC0 File Offset: 0x000AAFC0
		public override string AlgorithmName
		{
			get
			{
				return "IES";
			}
		}

		// Token: 0x060020F4 RID: 8436 RVA: 0x000ABFD4 File Offset: 0x000AAFD4
		public override void Init(bool forEncryption, ICipherParameters parameters)
		{
			this.forEncryption = forEncryption;
			throw Platform.CreateNotImplementedException("IES");
		}

		// Token: 0x060020F5 RID: 8437 RVA: 0x000ABFF4 File Offset: 0x000AAFF4
		public override int GetBlockSize()
		{
			return 0;
		}

		// Token: 0x060020F6 RID: 8438 RVA: 0x000AC004 File Offset: 0x000AB004
		public override int GetOutputSize(int inputLen)
		{
			if (this.engine == null)
			{
				throw new InvalidOperationException("cipher not initialised");
			}
			int num = inputLen + (int)this.buffer.Length;
			if (!this.forEncryption)
			{
				return num - 20;
			}
			return num + 20;
		}

		// Token: 0x060020F7 RID: 8439 RVA: 0x000AC044 File Offset: 0x000AB044
		public override int GetUpdateOutputSize(int inputLen)
		{
			return 0;
		}

		// Token: 0x060020F8 RID: 8440 RVA: 0x000AC054 File Offset: 0x000AB054
		public override byte[] ProcessByte(byte input)
		{
			this.buffer.WriteByte(input);
			return null;
		}

		// Token: 0x060020F9 RID: 8441 RVA: 0x000AC070 File Offset: 0x000AB070
		public override byte[] ProcessBytes(byte[] input, int inOff, int length)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (inOff < 0)
			{
				throw new ArgumentException("inOff");
			}
			if (length < 0)
			{
				throw new ArgumentException("length");
			}
			if (inOff + length > input.Length)
			{
				throw new ArgumentException("invalid offset/length specified for input array");
			}
			this.buffer.Write(input, inOff, length);
			return null;
		}

		// Token: 0x060020FA RID: 8442 RVA: 0x000AC0CC File Offset: 0x000AB0CC
		public override byte[] DoFinal()
		{
			byte[] array = this.buffer.ToArray();
			this.Reset();
			return this.engine.ProcessBlock(array, 0, array.Length);
		}

		// Token: 0x060020FB RID: 8443 RVA: 0x000AC0FC File Offset: 0x000AB0FC
		public override byte[] DoFinal(byte[] input, int inOff, int length)
		{
			this.ProcessBytes(input, inOff, length);
			return this.DoFinal();
		}

		// Token: 0x060020FC RID: 8444 RVA: 0x000AC11C File Offset: 0x000AB11C
		public override void Reset()
		{
			this.buffer.SetLength(0L);
		}

		// Token: 0x04001494 RID: 5268
		private readonly IesEngine engine;

		// Token: 0x04001495 RID: 5269
		private bool forEncryption;

		// Token: 0x04001496 RID: 5270
		private MemoryStream buffer = new MemoryStream();
	}
}
