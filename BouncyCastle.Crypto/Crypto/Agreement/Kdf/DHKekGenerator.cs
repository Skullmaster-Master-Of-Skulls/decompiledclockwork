using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Crypto.Utilities;

namespace Org.BouncyCastle.Crypto.Agreement.Kdf
{
	// Token: 0x020002AB RID: 683
	public class DHKekGenerator : IDerivationFunction
	{
		// Token: 0x060010C1 RID: 4289 RVA: 0x00043C50 File Offset: 0x00042C50
		public DHKekGenerator(IDigest digest)
		{
			this.digest = digest;
		}

		// Token: 0x060010C2 RID: 4290 RVA: 0x00043C6C File Offset: 0x00042C6C
		public virtual void Init(IDerivationParameters param)
		{
			DHKdfParameters dhkdfParameters = (DHKdfParameters)param;
			this.algorithm = dhkdfParameters.Algorithm;
			this.keySize = dhkdfParameters.KeySize;
			this.z = dhkdfParameters.GetZ();
			this.partyAInfo = dhkdfParameters.GetExtraInfo();
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x060010C3 RID: 4291 RVA: 0x00043CB0 File Offset: 0x00042CB0
		public virtual IDigest Digest
		{
			get
			{
				return this.digest;
			}
		}

		// Token: 0x060010C4 RID: 4292 RVA: 0x00043CC4 File Offset: 0x00042CC4
		public virtual int GenerateBytes(byte[] outBytes, int outOff, int len)
		{
			if (outBytes.Length - len < outOff)
			{
				throw new DataLengthException("output buffer too small");
			}
			long num = (long)len;
			int digestSize = this.digest.GetDigestSize();
			if (num > 8589934591L)
			{
				throw new ArgumentException("Output length too large");
			}
			int num2 = (int)((num + (long)digestSize - 1L) / (long)digestSize);
			byte[] array = new byte[this.digest.GetDigestSize()];
			uint num3 = 1U;
			for (int i = 0; i < num2; i++)
			{
				this.digest.BlockUpdate(this.z, 0, this.z.Length);
				DerSequence derSequence = new DerSequence(new Asn1Encodable[]
				{
					this.algorithm,
					new DerOctetString(Pack.UInt32_To_BE(num3))
				});
				Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { derSequence });
				if (this.partyAInfo != null)
				{
					asn1EncodableVector.Add(new Asn1Encodable[]
					{
						new DerTaggedObject(true, 0, new DerOctetString(this.partyAInfo))
					});
				}
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 2, new DerOctetString(Pack.UInt32_To_BE((uint)this.keySize)))
				});
				byte[] derEncoded = new DerSequence(asn1EncodableVector).GetDerEncoded();
				this.digest.BlockUpdate(derEncoded, 0, derEncoded.Length);
				this.digest.DoFinal(array, 0);
				if (len > digestSize)
				{
					Array.Copy(array, 0, outBytes, outOff, digestSize);
					outOff += digestSize;
					len -= digestSize;
				}
				else
				{
					Array.Copy(array, 0, outBytes, outOff, len);
				}
				num3 += 1U;
			}
			this.digest.Reset();
			return (int)num;
		}

		// Token: 0x04000A42 RID: 2626
		private readonly IDigest digest;

		// Token: 0x04000A43 RID: 2627
		private DerObjectIdentifier algorithm;

		// Token: 0x04000A44 RID: 2628
		private int keySize;

		// Token: 0x04000A45 RID: 2629
		private byte[] z;

		// Token: 0x04000A46 RID: 2630
		private byte[] partyAInfo;
	}
}
