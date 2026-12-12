using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Ess
{
	// Token: 0x020000A4 RID: 164
	public class SigningCertificate : Asn1Encodable
	{
		// Token: 0x06000467 RID: 1127 RVA: 0x00011AB4 File Offset: 0x00010AB4
		public static SigningCertificate GetInstance(object o)
		{
			if (o == null || o is SigningCertificate)
			{
				return (SigningCertificate)o;
			}
			if (o is Asn1Sequence)
			{
				return new SigningCertificate((Asn1Sequence)o);
			}
			throw new ArgumentException("unknown object in 'SigningCertificate' factory : " + Platform.GetTypeName(o) + ".");
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x00011B04 File Offset: 0x00010B04
		public SigningCertificate(Asn1Sequence seq)
		{
			if (seq.Count < 1 || seq.Count > 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
			this.certs = Asn1Sequence.GetInstance(seq[0]);
			if (seq.Count > 1)
			{
				this.policies = Asn1Sequence.GetInstance(seq[1]);
			}
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00011B74 File Offset: 0x00010B74
		public SigningCertificate(EssCertID essCertID)
		{
			this.certs = new DerSequence(essCertID);
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00011B94 File Offset: 0x00010B94
		public EssCertID[] GetCerts()
		{
			EssCertID[] array = new EssCertID[this.certs.Count];
			for (int num = 0; num != this.certs.Count; num++)
			{
				array[num] = EssCertID.GetInstance(this.certs[num]);
			}
			return array;
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00011BE0 File Offset: 0x00010BE0
		public PolicyInformation[] GetPolicies()
		{
			if (this.policies == null)
			{
				return null;
			}
			PolicyInformation[] array = new PolicyInformation[this.policies.Count];
			for (int num = 0; num != this.policies.Count; num++)
			{
				array[num] = PolicyInformation.GetInstance(this.policies[num]);
			}
			return array;
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00011C34 File Offset: 0x00010C34
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.certs });
			if (this.policies != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.policies });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000271 RID: 625
		private Asn1Sequence certs;

		// Token: 0x04000272 RID: 626
		private Asn1Sequence policies;
	}
}
