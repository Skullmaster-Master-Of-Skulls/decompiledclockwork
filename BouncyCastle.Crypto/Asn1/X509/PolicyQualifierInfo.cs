using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x0200016D RID: 365
	public class PolicyQualifierInfo : Asn1Encodable
	{
		// Token: 0x0600091E RID: 2334 RVA: 0x00024FB0 File Offset: 0x00023FB0
		public PolicyQualifierInfo(DerObjectIdentifier policyQualifierId, Asn1Encodable qualifier)
		{
			this.policyQualifierId = policyQualifierId;
			this.qualifier = qualifier;
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x00024FD4 File Offset: 0x00023FD4
		public PolicyQualifierInfo(string cps)
		{
			this.policyQualifierId = PolicyQualifierID.IdQtCps;
			this.qualifier = new DerIA5String(cps);
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x00025000 File Offset: 0x00024000
		private PolicyQualifierInfo(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			this.policyQualifierId = DerObjectIdentifier.GetInstance(seq[0]);
			this.qualifier = seq[1];
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x0002505C File Offset: 0x0002405C
		public static PolicyQualifierInfo GetInstance(object obj)
		{
			if (obj is PolicyQualifierInfo)
			{
				return (PolicyQualifierInfo)obj;
			}
			if (obj == null)
			{
				return null;
			}
			return new PolicyQualifierInfo(Asn1Sequence.GetInstance(obj));
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000922 RID: 2338 RVA: 0x00025088 File Offset: 0x00024088
		public virtual DerObjectIdentifier PolicyQualifierId
		{
			get
			{
				return this.policyQualifierId;
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000923 RID: 2339 RVA: 0x0002509C File Offset: 0x0002409C
		public virtual Asn1Encodable Qualifier
		{
			get
			{
				return this.qualifier;
			}
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x000250B0 File Offset: 0x000240B0
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.policyQualifierId, this.qualifier });
		}

		// Token: 0x0400061F RID: 1567
		private readonly DerObjectIdentifier policyQualifierId;

		// Token: 0x04000620 RID: 1568
		private readonly Asn1Encodable qualifier;
	}
}
