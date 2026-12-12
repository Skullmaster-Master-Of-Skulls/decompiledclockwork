using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Utilities;

namespace Org.BouncyCastle.Crypto.Generators
{
	// Token: 0x0200033B RID: 827
	public class BaseKdfBytesGenerator : IDerivationFunction
	{
		// Token: 0x06001609 RID: 5641 RVA: 0x0007E4DC File Offset: 0x0007D4DC
		public BaseKdfBytesGenerator(int counterStart, IDigest digest)
		{
			this.counterStart = counterStart;
			this.digest = digest;
		}

		// Token: 0x0600160A RID: 5642 RVA: 0x0007E500 File Offset: 0x0007D500
		public virtual void Init(IDerivationParameters parameters)
		{
			if (parameters is KdfParameters)
			{
				KdfParameters kdfParameters = (KdfParameters)parameters;
				this.shared = kdfParameters.GetSharedSecret();
				this.iv = kdfParameters.GetIV();
				return;
			}
			if (parameters is Iso18033KdfParameters)
			{
				Iso18033KdfParameters iso18033KdfParameters = (Iso18033KdfParameters)parameters;
				this.shared = iso18033KdfParameters.GetSeed();
				this.iv = null;
				return;
			}
			throw new ArgumentException("KDF parameters required for KDF Generator");
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x0600160B RID: 5643 RVA: 0x0007E564 File Offset: 0x0007D564
		public virtual IDigest Digest
		{
			get
			{
				return this.digest;
			}
		}

		// Token: 0x0600160C RID: 5644 RVA: 0x0007E578 File Offset: 0x0007D578
		public virtual int GenerateBytes(byte[] output, int outOff, int length)
		{
			if (output.Length - length < outOff)
			{
				throw new DataLengthException("output buffer too small");
			}
			long num = (long)length;
			int digestSize = this.digest.GetDigestSize();
			if (num > 8589934591L)
			{
				throw new ArgumentException("Output length too large");
			}
			int num2 = (int)((num + (long)digestSize - 1L) / (long)digestSize);
			byte[] array = new byte[this.digest.GetDigestSize()];
			byte[] array2 = new byte[4];
			Pack.UInt32_To_BE((uint)this.counterStart, array2, 0);
			uint num3 = (uint)(this.counterStart & -256);
			for (int i = 0; i < num2; i++)
			{
				this.digest.BlockUpdate(this.shared, 0, this.shared.Length);
				this.digest.BlockUpdate(array2, 0, 4);
				if (this.iv != null)
				{
					this.digest.BlockUpdate(this.iv, 0, this.iv.Length);
				}
				this.digest.DoFinal(array, 0);
				if (length > digestSize)
				{
					Array.Copy(array, 0, output, outOff, digestSize);
					outOff += digestSize;
					length -= digestSize;
				}
				else
				{
					Array.Copy(array, 0, output, outOff, length);
				}
				byte[] array3;
				if (((array3 = array2)[3] = array3[3] + 1) == 0)
				{
					num3 += 256U;
					Pack.UInt32_To_BE(num3, array2, 0);
				}
			}
			this.digest.Reset();
			return (int)num;
		}

		// Token: 0x04000E18 RID: 3608
		private int counterStart;

		// Token: 0x04000E19 RID: 3609
		private IDigest digest;

		// Token: 0x04000E1A RID: 3610
		private byte[] shared;

		// Token: 0x04000E1B RID: 3611
		private byte[] iv;
	}
}
