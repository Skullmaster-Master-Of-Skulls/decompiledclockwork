using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Utilities;

namespace Org.BouncyCastle.Crypto.Agreement.Kdf
{
	// Token: 0x020002AC RID: 684
	public class ECDHKekGenerator : IDerivationFunction
	{
		// Token: 0x060010C5 RID: 4293 RVA: 0x00043E5C File Offset: 0x00042E5C
		public ECDHKekGenerator(IDigest digest)
		{
			this.kdf = new Kdf2BytesGenerator(digest);
		}

		// Token: 0x060010C6 RID: 4294 RVA: 0x00043E7C File Offset: 0x00042E7C
		public virtual void Init(IDerivationParameters param)
		{
			DHKdfParameters dhkdfParameters = (DHKdfParameters)param;
			this.algorithm = dhkdfParameters.Algorithm;
			this.keySize = dhkdfParameters.KeySize;
			this.z = dhkdfParameters.GetZ();
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x060010C7 RID: 4295 RVA: 0x00043EB4 File Offset: 0x00042EB4
		public virtual IDigest Digest
		{
			get
			{
				return this.kdf.Digest;
			}
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x00043ECC File Offset: 0x00042ECC
		public virtual int GenerateBytes(byte[] outBytes, int outOff, int len)
		{
			DerSequence derSequence = new DerSequence(new Asn1Encodable[]
			{
				new AlgorithmIdentifier(this.algorithm, DerNull.Instance),
				new DerTaggedObject(true, 2, new DerOctetString(Pack.UInt32_To_BE((uint)this.keySize)))
			});
			this.kdf.Init(new KdfParameters(this.z, derSequence.GetDerEncoded()));
			return this.kdf.GenerateBytes(outBytes, outOff, len);
		}

		// Token: 0x04000A47 RID: 2631
		private readonly IDerivationFunction kdf;

		// Token: 0x04000A48 RID: 2632
		private DerObjectIdentifier algorithm;

		// Token: 0x04000A49 RID: 2633
		private int keySize;

		// Token: 0x04000A4A RID: 2634
		private byte[] z;
	}
}
