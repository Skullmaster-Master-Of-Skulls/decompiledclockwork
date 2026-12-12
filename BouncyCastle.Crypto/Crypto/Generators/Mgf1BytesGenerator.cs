using System;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Crypto.Generators
{
	// Token: 0x0200034E RID: 846
	public class Mgf1BytesGenerator : IDerivationFunction
	{
		// Token: 0x0600165E RID: 5726 RVA: 0x00080784 File Offset: 0x0007F784
		public Mgf1BytesGenerator(IDigest digest)
		{
			this.digest = digest;
			this.hLen = digest.GetDigestSize();
		}

		// Token: 0x0600165F RID: 5727 RVA: 0x000807AC File Offset: 0x0007F7AC
		public void Init(IDerivationParameters parameters)
		{
			if (!typeof(MgfParameters).IsInstanceOfType(parameters))
			{
				throw new ArgumentException("MGF parameters required for MGF1Generator");
			}
			MgfParameters mgfParameters = (MgfParameters)parameters;
			this.seed = mgfParameters.GetSeed();
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06001660 RID: 5728 RVA: 0x000807EC File Offset: 0x0007F7EC
		public IDigest Digest
		{
			get
			{
				return this.digest;
			}
		}

		// Token: 0x06001661 RID: 5729 RVA: 0x00080800 File Offset: 0x0007F800
		private void ItoOSP(int i, byte[] sp)
		{
			sp[0] = (byte)((uint)i >> 24);
			sp[1] = (byte)((uint)i >> 16);
			sp[2] = (byte)((uint)i >> 8);
			sp[3] = (byte)i;
		}

		// Token: 0x06001662 RID: 5730 RVA: 0x0008082C File Offset: 0x0007F82C
		public int GenerateBytes(byte[] output, int outOff, int length)
		{
			if (output.Length - length < outOff)
			{
				throw new DataLengthException("output buffer too small");
			}
			byte[] array = new byte[this.hLen];
			byte[] array2 = new byte[4];
			int num = 0;
			this.digest.Reset();
			if (length > this.hLen)
			{
				do
				{
					this.ItoOSP(num, array2);
					this.digest.BlockUpdate(this.seed, 0, this.seed.Length);
					this.digest.BlockUpdate(array2, 0, array2.Length);
					this.digest.DoFinal(array, 0);
					Array.Copy(array, 0, output, outOff + num * this.hLen, this.hLen);
				}
				while (++num < length / this.hLen);
			}
			if (num * this.hLen < length)
			{
				this.ItoOSP(num, array2);
				this.digest.BlockUpdate(this.seed, 0, this.seed.Length);
				this.digest.BlockUpdate(array2, 0, array2.Length);
				this.digest.DoFinal(array, 0);
				Array.Copy(array, 0, output, outOff + num * this.hLen, length - num * this.hLen);
			}
			return length;
		}

		// Token: 0x04000E3F RID: 3647
		private IDigest digest;

		// Token: 0x04000E40 RID: 3648
		private byte[] seed;

		// Token: 0x04000E41 RID: 3649
		private int hLen;
	}
}
