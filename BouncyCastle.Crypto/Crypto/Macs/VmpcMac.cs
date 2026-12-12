using System;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Crypto.Macs
{
	// Token: 0x02000369 RID: 873
	public class VmpcMac : IMac
	{
		// Token: 0x06001778 RID: 6008 RVA: 0x000859C4 File Offset: 0x000849C4
		public virtual int DoFinal(byte[] output, int outOff)
		{
			for (int i = 1; i < 25; i++)
			{
				this.s = this.P[(int)((this.s + this.P[(int)(this.n & byte.MaxValue)]) & byte.MaxValue)];
				this.x4 = this.P[((int)(this.x4 + this.x3) + i) & 255];
				this.x3 = this.P[((int)(this.x3 + this.x2) + i) & 255];
				this.x2 = this.P[((int)(this.x2 + this.x1) + i) & 255];
				this.x1 = this.P[((int)(this.x1 + this.s) + i) & 255];
				this.T[(int)(this.g & 31)] = this.T[(int)(this.g & 31)] ^ this.x1;
				this.T[(int)((this.g + 1) & 31)] = this.T[(int)((this.g + 1) & 31)] ^ this.x2;
				this.T[(int)((this.g + 2) & 31)] = this.T[(int)((this.g + 2) & 31)] ^ this.x3;
				this.T[(int)((this.g + 3) & 31)] = this.T[(int)((this.g + 3) & 31)] ^ this.x4;
				this.g = (this.g + 4) & 31;
				byte b = this.P[(int)(this.n & byte.MaxValue)];
				this.P[(int)(this.n & byte.MaxValue)] = this.P[(int)(this.s & byte.MaxValue)];
				this.P[(int)(this.s & byte.MaxValue)] = b;
				this.n = (this.n + 1) & byte.MaxValue;
			}
			for (int j = 0; j < 768; j++)
			{
				this.s = this.P[(int)((this.s + this.P[j & 255] + this.T[j & 31]) & byte.MaxValue)];
				byte b2 = this.P[j & 255];
				this.P[j & 255] = this.P[(int)(this.s & byte.MaxValue)];
				this.P[(int)(this.s & byte.MaxValue)] = b2;
			}
			byte[] array = new byte[20];
			for (int k = 0; k < 20; k++)
			{
				this.s = this.P[(int)((this.s + this.P[k & 255]) & byte.MaxValue)];
				array[k] = this.P[(int)((this.P[(int)(this.P[(int)(this.s & byte.MaxValue)] & byte.MaxValue)] + 1) & byte.MaxValue)];
				byte b3 = this.P[k & 255];
				this.P[k & 255] = this.P[(int)(this.s & byte.MaxValue)];
				this.P[(int)(this.s & byte.MaxValue)] = b3;
			}
			Array.Copy(array, 0, output, outOff, array.Length);
			this.Reset();
			return array.Length;
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06001779 RID: 6009 RVA: 0x00085D24 File Offset: 0x00084D24
		public virtual string AlgorithmName
		{
			get
			{
				return "VMPC-MAC";
			}
		}

		// Token: 0x0600177A RID: 6010 RVA: 0x00085D38 File Offset: 0x00084D38
		public virtual int GetMacSize()
		{
			return 20;
		}

		// Token: 0x0600177B RID: 6011 RVA: 0x00085D48 File Offset: 0x00084D48
		public virtual void Init(ICipherParameters parameters)
		{
			if (!(parameters is ParametersWithIV))
			{
				throw new ArgumentException("VMPC-MAC Init parameters must include an IV", "parameters");
			}
			ParametersWithIV parametersWithIV = (ParametersWithIV)parameters;
			KeyParameter keyParameter = (KeyParameter)parametersWithIV.Parameters;
			if (!(parametersWithIV.Parameters is KeyParameter))
			{
				throw new ArgumentException("VMPC-MAC Init parameters must include a key", "parameters");
			}
			this.workingIV = parametersWithIV.GetIV();
			if (this.workingIV == null || this.workingIV.Length < 1 || this.workingIV.Length > 768)
			{
				throw new ArgumentException("VMPC-MAC requires 1 to 768 bytes of IV", "parameters");
			}
			this.workingKey = keyParameter.GetKey();
			this.Reset();
		}

		// Token: 0x0600177C RID: 6012 RVA: 0x00085DF0 File Offset: 0x00084DF0
		private void initKey(byte[] keyBytes, byte[] ivBytes)
		{
			this.s = 0;
			this.P = new byte[256];
			for (int i = 0; i < 256; i++)
			{
				this.P[i] = (byte)i;
			}
			for (int j = 0; j < 768; j++)
			{
				this.s = this.P[(int)((this.s + this.P[j & 255] + keyBytes[j % keyBytes.Length]) & byte.MaxValue)];
				byte b = this.P[j & 255];
				this.P[j & 255] = this.P[(int)(this.s & byte.MaxValue)];
				this.P[(int)(this.s & byte.MaxValue)] = b;
			}
			for (int k = 0; k < 768; k++)
			{
				this.s = this.P[(int)((this.s + this.P[k & 255] + ivBytes[k % ivBytes.Length]) & byte.MaxValue)];
				byte b2 = this.P[k & 255];
				this.P[k & 255] = this.P[(int)(this.s & byte.MaxValue)];
				this.P[(int)(this.s & byte.MaxValue)] = b2;
			}
			this.n = 0;
		}

		// Token: 0x0600177D RID: 6013 RVA: 0x00085F44 File Offset: 0x00084F44
		public virtual void Reset()
		{
			this.initKey(this.workingKey, this.workingIV);
			this.g = (this.x1 = (this.x2 = (this.x3 = (this.x4 = (this.n = 0)))));
			this.T = new byte[32];
			for (int i = 0; i < 32; i++)
			{
				this.T[i] = 0;
			}
		}

		// Token: 0x0600177E RID: 6014 RVA: 0x00085FBC File Offset: 0x00084FBC
		public virtual void Update(byte input)
		{
			this.s = this.P[(int)((this.s + this.P[(int)(this.n & byte.MaxValue)]) & byte.MaxValue)];
			byte b = input ^ this.P[(int)((this.P[(int)(this.P[(int)(this.s & byte.MaxValue)] & byte.MaxValue)] + 1) & byte.MaxValue)];
			this.x4 = this.P[(int)((this.x4 + this.x3) & byte.MaxValue)];
			this.x3 = this.P[(int)((this.x3 + this.x2) & byte.MaxValue)];
			this.x2 = this.P[(int)((this.x2 + this.x1) & byte.MaxValue)];
			this.x1 = this.P[(int)((this.x1 + this.s + b) & byte.MaxValue)];
			this.T[(int)(this.g & 31)] = this.T[(int)(this.g & 31)] ^ this.x1;
			this.T[(int)((this.g + 1) & 31)] = this.T[(int)((this.g + 1) & 31)] ^ this.x2;
			this.T[(int)((this.g + 2) & 31)] = this.T[(int)((this.g + 2) & 31)] ^ this.x3;
			this.T[(int)((this.g + 3) & 31)] = this.T[(int)((this.g + 3) & 31)] ^ this.x4;
			this.g = (this.g + 4) & 31;
			byte b2 = this.P[(int)(this.n & byte.MaxValue)];
			this.P[(int)(this.n & byte.MaxValue)] = this.P[(int)(this.s & byte.MaxValue)];
			this.P[(int)(this.s & byte.MaxValue)] = b2;
			this.n = (this.n + 1) & byte.MaxValue;
		}

		// Token: 0x0600177F RID: 6015 RVA: 0x000861CC File Offset: 0x000851CC
		public virtual void BlockUpdate(byte[] input, int inOff, int len)
		{
			if (inOff + len > input.Length)
			{
				throw new DataLengthException("input buffer too short");
			}
			for (int i = 0; i < len; i++)
			{
				this.Update(input[inOff + i]);
			}
		}

		// Token: 0x04000EC7 RID: 3783
		private byte g;

		// Token: 0x04000EC8 RID: 3784
		private byte n = 0;

		// Token: 0x04000EC9 RID: 3785
		private byte[] P = null;

		// Token: 0x04000ECA RID: 3786
		private byte s = 0;

		// Token: 0x04000ECB RID: 3787
		private byte[] T;

		// Token: 0x04000ECC RID: 3788
		private byte[] workingIV;

		// Token: 0x04000ECD RID: 3789
		private byte[] workingKey;

		// Token: 0x04000ECE RID: 3790
		private byte x1;

		// Token: 0x04000ECF RID: 3791
		private byte x2;

		// Token: 0x04000ED0 RID: 3792
		private byte x3;

		// Token: 0x04000ED1 RID: 3793
		private byte x4;
	}
}
