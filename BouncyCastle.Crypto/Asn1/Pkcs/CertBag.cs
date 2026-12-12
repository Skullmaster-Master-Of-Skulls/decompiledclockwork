using System;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x020000DE RID: 222
	public class CertBag : Asn1Encodable
	{
		// Token: 0x060005C1 RID: 1473 RVA: 0x00017108 File Offset: 0x00016108
		public CertBag(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Wrong number of elements in sequence", "seq");
			}
			this.certID = DerObjectIdentifier.GetInstance(seq[0]);
			this.certValue = Asn1TaggedObject.GetInstance(seq[1]).GetObject();
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00017160 File Offset: 0x00016160
		public CertBag(DerObjectIdentifier certID, Asn1Object certValue)
		{
			this.certID = certID;
			this.certValue = certValue;
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060005C3 RID: 1475 RVA: 0x00017184 File Offset: 0x00016184
		public DerObjectIdentifier CertID
		{
			get
			{
				return this.certID;
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x00017198 File Offset: 0x00016198
		public Asn1Object CertValue
		{
			get
			{
				return this.certValue;
			}
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x000171AC File Offset: 0x000161AC
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[]
			{
				this.certID,
				new DerTaggedObject(0, this.certValue)
			});
		}

		// Token: 0x040003AC RID: 940
		private readonly DerObjectIdentifier certID;

		// Token: 0x040003AD RID: 941
		private readonly Asn1Object certValue;
	}
}
