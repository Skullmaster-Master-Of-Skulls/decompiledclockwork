using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Modes
{
	// Token: 0x02000381 RID: 897
	public class SicBlockCipher : IBlockCipher
	{
		// Token: 0x06001887 RID: 6279 RVA: 0x0008B2BC File Offset: 0x0008A2BC
		public SicBlockCipher(IBlockCipher cipher)
		{
			this.cipher = cipher;
			this.blockSize = cipher.GetBlockSize();
			this.counter = new byte[this.blockSize];
			this.counterOut = new byte[this.blockSize];
			this.IV = new byte[this.blockSize];
		}

		// Token: 0x06001888 RID: 6280 RVA: 0x0008B318 File Offset: 0x0008A318
		public virtual IBlockCipher GetUnderlyingCipher()
		{
			return this.cipher;
		}

		// Token: 0x06001889 RID: 6281 RVA: 0x0008B32C File Offset: 0x0008A32C
		public virtual void Init(bool forEncryption, ICipherParameters parameters)
		{
			ParametersWithIV parametersWithIV = parameters as ParametersWithIV;
			if (parametersWithIV == null)
			{
				throw new ArgumentException("CTR/SIC mode requires ParametersWithIV", "parameters");
			}
			this.IV = Arrays.Clone(parametersWithIV.GetIV());
			if (this.blockSize < this.IV.Length)
			{
				throw new ArgumentException("CTR/SIC mode requires IV no greater than: " + this.blockSize + " bytes.");
			}
			int num = Math.Min(8, this.blockSize / 2);
			if (this.blockSize - this.IV.Length > num)
			{
				throw new ArgumentException("CTR/SIC mode requires IV of at least: " + (this.blockSize - num) + " bytes.");
			}
			if (parametersWithIV.Parameters != null)
			{
				this.cipher.Init(true, parametersWithIV.Parameters);
			}
			this.Reset();
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x0600188A RID: 6282 RVA: 0x0008B3F8 File Offset: 0x0008A3F8
		public virtual string AlgorithmName
		{
			get
			{
				return this.cipher.AlgorithmName + "/SIC";
			}
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x0600188B RID: 6283 RVA: 0x0008B41C File Offset: 0x0008A41C
		public virtual bool IsPartialBlockOkay
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600188C RID: 6284 RVA: 0x0008B42C File Offset: 0x0008A42C
		public virtual int GetBlockSize()
		{
			return this.cipher.GetBlockSize();
		}

		// Token: 0x0600188D RID: 6285 RVA: 0x0008B444 File Offset: 0x0008A444
		public virtual int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff)
		{
			this.cipher.ProcessBlock(this.counter, 0, this.counterOut, 0);
			for (int i = 0; i < this.counterOut.Length; i++)
			{
				output[outOff + i] = this.counterOut[i] ^ input[inOff + i];
			}
			int num = this.counter.Length;
			byte[] array;
			IntPtr intPtr;
			while (--num >= 0 && ((array = this.counter)[(int)(intPtr = (IntPtr)num)] = array[(int)intPtr] + 1) == 0)
			{
			}
			return this.counter.Length;
		}

		// Token: 0x0600188E RID: 6286 RVA: 0x0008B4C8 File Offset: 0x0008A4C8
		public virtual void Reset()
		{
			Arrays.Fill(this.counter, 0);
			Array.Copy(this.IV, 0, this.counter, 0, this.IV.Length);
			this.cipher.Reset();
		}

		// Token: 0x04000F4B RID: 3915
		private readonly IBlockCipher cipher;

		// Token: 0x04000F4C RID: 3916
		private readonly int blockSize;

		// Token: 0x04000F4D RID: 3917
		private readonly byte[] counter;

		// Token: 0x04000F4E RID: 3918
		private readonly byte[] counterOut;

		// Token: 0x04000F4F RID: 3919
		private byte[] IV;
	}
}
