using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Ess
{
	// Token: 0x020000A3 RID: 163
	[Obsolete("Use version in Asn1.Esf instead")]
	public class OtherSigningCertificate : Asn1Encodable
	{
		// Token: 0x06000461 RID: 1121 RVA: 0x000118E8 File Offset: 0x000108E8
		public static OtherSigningCertificate GetInstance(object o)
		{
			if (o == null || o is OtherSigningCertificate)
			{
				return (OtherSigningCertificate)o;
			}
			if (o is Asn1Sequence)
			{
				return new OtherSigningCertificate((Asn1Sequence)o);
			}
			throw new ArgumentException("unknown object in 'OtherSigningCertificate' factory : " + Platform.GetTypeName(o) + ".");
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00011938 File Offset: 0x00010938
		public OtherSigningCertificate(Asn1Sequence seq)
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

		// Token: 0x06000463 RID: 1123 RVA: 0x000119A8 File Offset: 0x000109A8
		public OtherSigningCertificate(OtherCertID otherCertID)
		{
			this.certs = new DerSequence(otherCertID);
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x000119C8 File Offset: 0x000109C8
		public OtherCertID[] GetCerts()
		{
			OtherCertID[] array = new OtherCertID[this.certs.Count];
			for (int num = 0; num != this.certs.Count; num++)
			{
				array[num] = OtherCertID.GetInstance(this.certs[num]);
			}
			return array;
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00011A14 File Offset: 0x00010A14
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

		// Token: 0x06000466 RID: 1126 RVA: 0x00011A68 File Offset: 0x00010A68
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.certs });
			if (this.policies != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.policies });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0400026F RID: 623
		private Asn1Sequence certs;

		// Token: 0x04000270 RID: 624
		private Asn1Sequence policies;
	}
}
