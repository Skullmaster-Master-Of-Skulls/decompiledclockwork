using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x0200016A RID: 362
	public class PolicyInformation : Asn1Encodable
	{
		// Token: 0x06000911 RID: 2321 RVA: 0x00024D18 File Offset: 0x00023D18
		private PolicyInformation(Asn1Sequence seq)
		{
			if (seq.Count < 1 || seq.Count > 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
			this.policyIdentifier = DerObjectIdentifier.GetInstance(seq[0]);
			if (seq.Count > 1)
			{
				this.policyQualifiers = Asn1Sequence.GetInstance(seq[1]);
			}
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x00024D88 File Offset: 0x00023D88
		public PolicyInformation(DerObjectIdentifier policyIdentifier)
		{
			this.policyIdentifier = policyIdentifier;
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x00024DA4 File Offset: 0x00023DA4
		public PolicyInformation(DerObjectIdentifier policyIdentifier, Asn1Sequence policyQualifiers)
		{
			this.policyIdentifier = policyIdentifier;
			this.policyQualifiers = policyQualifiers;
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x00024DC8 File Offset: 0x00023DC8
		public static PolicyInformation GetInstance(object obj)
		{
			if (obj == null || obj is PolicyInformation)
			{
				return (PolicyInformation)obj;
			}
			return new PolicyInformation(Asn1Sequence.GetInstance(obj));
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000915 RID: 2325 RVA: 0x00024DF4 File Offset: 0x00023DF4
		public DerObjectIdentifier PolicyIdentifier
		{
			get
			{
				return this.policyIdentifier;
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000916 RID: 2326 RVA: 0x00024E08 File Offset: 0x00023E08
		public Asn1Sequence PolicyQualifiers
		{
			get
			{
				return this.policyQualifiers;
			}
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x00024E1C File Offset: 0x00023E1C
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.policyIdentifier });
			if (this.policyQualifiers != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.policyQualifiers });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000619 RID: 1561
		private readonly DerObjectIdentifier policyIdentifier;

		// Token: 0x0400061A RID: 1562
		private readonly Asn1Sequence policyQualifiers;
	}
}
