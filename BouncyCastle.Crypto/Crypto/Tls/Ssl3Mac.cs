using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000480 RID: 1152
	public class Ssl3Mac : IMac
	{
		// Token: 0x06001E73 RID: 7795 RVA: 0x0009F970 File Offset: 0x0009E970
		public Ssl3Mac(IDigest digest)
		{
			this.digest = digest;
			if (digest.GetDigestSize() == 20)
			{
				this.padLength = 40;
				return;
			}
			this.padLength = 48;
		}

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06001E74 RID: 7796 RVA: 0x0009F9A8 File Offset: 0x0009E9A8
		public virtual string AlgorithmName
		{
			get
			{
				return this.digest.AlgorithmName + "/SSL3MAC";
			}
		}

		// Token: 0x06001E75 RID: 7797 RVA: 0x0009F9CC File Offset: 0x0009E9CC
		public virtual void Init(ICipherParameters parameters)
		{
			this.secret = Arrays.Clone(((KeyParameter)parameters).GetKey());
			this.Reset();
		}

		// Token: 0x06001E76 RID: 7798 RVA: 0x0009F9F8 File Offset: 0x0009E9F8
		public virtual int GetMacSize()
		{
			return this.digest.GetDigestSize();
		}

		// Token: 0x06001E77 RID: 7799 RVA: 0x0009FA10 File Offset: 0x0009EA10
		public virtual void Update(byte input)
		{
			this.digest.Update(input);
		}

		// Token: 0x06001E78 RID: 7800 RVA: 0x0009FA2C File Offset: 0x0009EA2C
		public virtual void BlockUpdate(byte[] input, int inOff, int len)
		{
			this.digest.BlockUpdate(input, inOff, len);
		}

		// Token: 0x06001E79 RID: 7801 RVA: 0x0009FA48 File Offset: 0x0009EA48
		public virtual int DoFinal(byte[] output, int outOff)
		{
			byte[] array = new byte[this.digest.GetDigestSize()];
			this.digest.DoFinal(array, 0);
			this.digest.BlockUpdate(this.secret, 0, this.secret.Length);
			this.digest.BlockUpdate(Ssl3Mac.OPAD, 0, this.padLength);
			this.digest.BlockUpdate(array, 0, array.Length);
			int num = this.digest.DoFinal(output, outOff);
			this.Reset();
			return num;
		}

		// Token: 0x06001E7A RID: 7802 RVA: 0x0009FACC File Offset: 0x0009EACC
		public virtual void Reset()
		{
			this.digest.Reset();
			this.digest.BlockUpdate(this.secret, 0, this.secret.Length);
			this.digest.BlockUpdate(Ssl3Mac.IPAD, 0, this.padLength);
		}

		// Token: 0x06001E7B RID: 7803 RVA: 0x0009FB18 File Offset: 0x0009EB18
		private static byte[] GenPad(byte b, int count)
		{
			byte[] array = new byte[count];
			Arrays.Fill(array, b);
			return array;
		}

		// Token: 0x040013CD RID: 5069
		private const byte IPAD_BYTE = 54;

		// Token: 0x040013CE RID: 5070
		private const byte OPAD_BYTE = 92;

		// Token: 0x040013CF RID: 5071
		internal static readonly byte[] IPAD = Ssl3Mac.GenPad(54, 48);

		// Token: 0x040013D0 RID: 5072
		internal static readonly byte[] OPAD = Ssl3Mac.GenPad(92, 48);

		// Token: 0x040013D1 RID: 5073
		private readonly IDigest digest;

		// Token: 0x040013D2 RID: 5074
		private readonly int padLength;

		// Token: 0x040013D3 RID: 5075
		private byte[] secret;
	}
}
