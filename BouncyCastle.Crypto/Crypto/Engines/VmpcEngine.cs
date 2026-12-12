using System;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x02000337 RID: 823
	public class VmpcEngine : IStreamCipher
	{
		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x060015F1 RID: 5617 RVA: 0x0007DAA0 File Offset: 0x0007CAA0
		public virtual string AlgorithmName
		{
			get
			{
				return "VMPC";
			}
		}

		// Token: 0x060015F2 RID: 5618 RVA: 0x0007DAB4 File Offset: 0x0007CAB4
		public virtual void Init(bool forEncryption, ICipherParameters parameters)
		{
			if (!(parameters is ParametersWithIV))
			{
				throw new ArgumentException("VMPC Init parameters must include an IV");
			}
			ParametersWithIV parametersWithIV = (ParametersWithIV)parameters;
			if (!(parametersWithIV.Parameters is KeyParameter))
			{
				throw new ArgumentException("VMPC Init parameters must include a key");
			}
			KeyParameter keyParameter = (KeyParameter)parametersWithIV.Parameters;
			this.workingIV = parametersWithIV.GetIV();
			if (this.workingIV == null || this.workingIV.Length < 1 || this.workingIV.Length > 768)
			{
				throw new ArgumentException("VMPC requires 1 to 768 bytes of IV");
			}
			this.workingKey = keyParameter.GetKey();
			this.InitKey(this.workingKey, this.workingIV);
		}

		// Token: 0x060015F3 RID: 5619 RVA: 0x0007DB58 File Offset: 0x0007CB58
		protected virtual void InitKey(byte[] keyBytes, byte[] ivBytes)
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

		// Token: 0x060015F4 RID: 5620 RVA: 0x0007DCAC File Offset: 0x0007CCAC
		public virtual void ProcessBytes(byte[] input, int inOff, int len, byte[] output, int outOff)
		{
			Check.DataLength(input, inOff, len, "input buffer too short");
			Check.OutputLength(output, outOff, len, "output buffer too short");
			for (int i = 0; i < len; i++)
			{
				this.s = this.P[(int)((this.s + this.P[(int)(this.n & byte.MaxValue)]) & byte.MaxValue)];
				byte b = this.P[(int)((this.P[(int)(this.P[(int)(this.s & byte.MaxValue)] & byte.MaxValue)] + 1) & byte.MaxValue)];
				byte b2 = this.P[(int)(this.n & byte.MaxValue)];
				this.P[(int)(this.n & byte.MaxValue)] = this.P[(int)(this.s & byte.MaxValue)];
				this.P[(int)(this.s & byte.MaxValue)] = b2;
				this.n = (this.n + 1) & byte.MaxValue;
				output[i + outOff] = input[i + inOff] ^ b;
			}
		}

		// Token: 0x060015F5 RID: 5621 RVA: 0x0007DDB8 File Offset: 0x0007CDB8
		public virtual void Reset()
		{
			this.InitKey(this.workingKey, this.workingIV);
		}

		// Token: 0x060015F6 RID: 5622 RVA: 0x0007DDD8 File Offset: 0x0007CDD8
		public virtual byte ReturnByte(byte input)
		{
			this.s = this.P[(int)((this.s + this.P[(int)(this.n & byte.MaxValue)]) & byte.MaxValue)];
			byte b = this.P[(int)((this.P[(int)(this.P[(int)(this.s & byte.MaxValue)] & byte.MaxValue)] + 1) & byte.MaxValue)];
			byte b2 = this.P[(int)(this.n & byte.MaxValue)];
			this.P[(int)(this.n & byte.MaxValue)] = this.P[(int)(this.s & byte.MaxValue)];
			this.P[(int)(this.s & byte.MaxValue)] = b2;
			this.n = (this.n + 1) & byte.MaxValue;
			return input ^ b;
		}

		// Token: 0x04000E0B RID: 3595
		protected byte n = 0;

		// Token: 0x04000E0C RID: 3596
		protected byte[] P = null;

		// Token: 0x04000E0D RID: 3597
		protected byte s = 0;

		// Token: 0x04000E0E RID: 3598
		protected byte[] workingIV;

		// Token: 0x04000E0F RID: 3599
		protected byte[] workingKey;
	}
}
