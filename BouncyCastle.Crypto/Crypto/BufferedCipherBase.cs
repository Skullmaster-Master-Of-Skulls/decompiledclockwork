using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x02000377 RID: 887
	public abstract class BufferedCipherBase : IBufferedCipher
	{
		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x060017FC RID: 6140
		public abstract string AlgorithmName { get; }

		// Token: 0x060017FD RID: 6141
		public abstract void Init(bool forEncryption, ICipherParameters parameters);

		// Token: 0x060017FE RID: 6142
		public abstract int GetBlockSize();

		// Token: 0x060017FF RID: 6143
		public abstract int GetOutputSize(int inputLen);

		// Token: 0x06001800 RID: 6144
		public abstract int GetUpdateOutputSize(int inputLen);

		// Token: 0x06001801 RID: 6145
		public abstract byte[] ProcessByte(byte input);

		// Token: 0x06001802 RID: 6146 RVA: 0x00087DBC File Offset: 0x00086DBC
		public virtual int ProcessByte(byte input, byte[] output, int outOff)
		{
			byte[] array = this.ProcessByte(input);
			if (array == null)
			{
				return 0;
			}
			if (outOff + array.Length > output.Length)
			{
				throw new DataLengthException("output buffer too short");
			}
			array.CopyTo(output, outOff);
			return array.Length;
		}

		// Token: 0x06001803 RID: 6147 RVA: 0x00087DF8 File Offset: 0x00086DF8
		public virtual byte[] ProcessBytes(byte[] input)
		{
			return this.ProcessBytes(input, 0, input.Length);
		}

		// Token: 0x06001804 RID: 6148
		public abstract byte[] ProcessBytes(byte[] input, int inOff, int length);

		// Token: 0x06001805 RID: 6149 RVA: 0x00087E10 File Offset: 0x00086E10
		public virtual int ProcessBytes(byte[] input, byte[] output, int outOff)
		{
			return this.ProcessBytes(input, 0, input.Length, output, outOff);
		}

		// Token: 0x06001806 RID: 6150 RVA: 0x00087E2C File Offset: 0x00086E2C
		public virtual int ProcessBytes(byte[] input, int inOff, int length, byte[] output, int outOff)
		{
			byte[] array = this.ProcessBytes(input, inOff, length);
			if (array == null)
			{
				return 0;
			}
			if (outOff + array.Length > output.Length)
			{
				throw new DataLengthException("output buffer too short");
			}
			array.CopyTo(output, outOff);
			return array.Length;
		}

		// Token: 0x06001807 RID: 6151
		public abstract byte[] DoFinal();

		// Token: 0x06001808 RID: 6152 RVA: 0x00087E6C File Offset: 0x00086E6C
		public virtual byte[] DoFinal(byte[] input)
		{
			return this.DoFinal(input, 0, input.Length);
		}

		// Token: 0x06001809 RID: 6153
		public abstract byte[] DoFinal(byte[] input, int inOff, int length);

		// Token: 0x0600180A RID: 6154 RVA: 0x00087E84 File Offset: 0x00086E84
		public virtual int DoFinal(byte[] output, int outOff)
		{
			byte[] array = this.DoFinal();
			if (outOff + array.Length > output.Length)
			{
				throw new DataLengthException("output buffer too short");
			}
			array.CopyTo(output, outOff);
			return array.Length;
		}

		// Token: 0x0600180B RID: 6155 RVA: 0x00087EB8 File Offset: 0x00086EB8
		public virtual int DoFinal(byte[] input, byte[] output, int outOff)
		{
			return this.DoFinal(input, 0, input.Length, output, outOff);
		}

		// Token: 0x0600180C RID: 6156 RVA: 0x00087ED4 File Offset: 0x00086ED4
		public virtual int DoFinal(byte[] input, int inOff, int length, byte[] output, int outOff)
		{
			int num = this.ProcessBytes(input, inOff, length, output, outOff);
			return num + this.DoFinal(output, outOff + num);
		}

		// Token: 0x0600180D RID: 6157
		public abstract void Reset();

		// Token: 0x04000EF2 RID: 3826
		protected static readonly byte[] EmptyBuffer = new byte[0];
	}
}
