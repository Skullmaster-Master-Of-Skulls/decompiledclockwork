using System;
using Org.BouncyCastle.Asn1.Crmf;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x02000033 RID: 51
	public class RevRepContentBuilder
	{
		// Token: 0x06000139 RID: 313 RVA: 0x00006038 File Offset: 0x00005038
		public virtual RevRepContentBuilder Add(PkiStatusInfo status)
		{
			this.status.Add(new Asn1Encodable[] { status });
			return this;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00006060 File Offset: 0x00005060
		public virtual RevRepContentBuilder Add(PkiStatusInfo status, CertId certId)
		{
			if (this.status.Count != this.revCerts.Count)
			{
				throw new InvalidOperationException("status and revCerts sequence must be in common order");
			}
			this.status.Add(new Asn1Encodable[] { status });
			this.revCerts.Add(new Asn1Encodable[] { certId });
			return this;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x000060C0 File Offset: 0x000050C0
		public virtual RevRepContentBuilder AddCrl(CertificateList crl)
		{
			this.crls.Add(new Asn1Encodable[] { crl });
			return this;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x000060E8 File Offset: 0x000050E8
		public virtual RevRepContent Build()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			asn1EncodableVector.Add(new Asn1Encodable[]
			{
				new DerSequence(this.status)
			});
			if (this.revCerts.Count != 0)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 0, new DerSequence(this.revCerts))
				});
			}
			if (this.crls.Count != 0)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 1, new DerSequence(this.crls))
				});
			}
			return RevRepContent.GetInstance(new DerSequence(asn1EncodableVector));
		}

		// Token: 0x040000DF RID: 223
		private readonly Asn1EncodableVector status = new Asn1EncodableVector(new Asn1Encodable[0]);

		// Token: 0x040000E0 RID: 224
		private readonly Asn1EncodableVector revCerts = new Asn1EncodableVector(new Asn1Encodable[0]);

		// Token: 0x040000E1 RID: 225
		private readonly Asn1EncodableVector crls = new Asn1EncodableVector(new Asn1Encodable[0]);
	}
}
