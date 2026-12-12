using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Ess
{
	// Token: 0x020000A5 RID: 165
	public class SigningCertificateV2 : Asn1Encodable
	{
		// Token: 0x0600046D RID: 1133 RVA: 0x00011C80 File Offset: 0x00010C80
		public static SigningCertificateV2 GetInstance(object o)
		{
			if (o == null || o is SigningCertificateV2)
			{
				return (SigningCertificateV2)o;
			}
			if (o is Asn1Sequence)
			{
				return new SigningCertificateV2((Asn1Sequence)o);
			}
			throw new ArgumentException("unknown object in 'SigningCertificateV2' factory : " + Platform.GetTypeName(o) + ".");
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00011CD0 File Offset: 0x00010CD0
		private SigningCertificateV2(Asn1Sequence seq)
		{
			if (seq.Count < 1 || seq.Count > 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			this.certs = Asn1Sequence.GetInstance(seq[0].ToAsn1Object());
			if (seq.Count > 1)
			{
				this.policies = Asn1Sequence.GetInstance(seq[1].ToAsn1Object());
			}
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x00011D4C File Offset: 0x00010D4C
		public SigningCertificateV2(EssCertIDv2 cert)
		{
			this.certs = new DerSequence(cert);
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00011D6C File Offset: 0x00010D6C
		public SigningCertificateV2(EssCertIDv2[] certs)
		{
			this.certs = new DerSequence(certs);
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00011D8C File Offset: 0x00010D8C
		public SigningCertificateV2(EssCertIDv2[] certs, PolicyInformation[] policies)
		{
			this.certs = new DerSequence(certs);
			if (policies != null)
			{
				this.policies = new DerSequence(policies);
			}
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x00011DBC File Offset: 0x00010DBC
		public EssCertIDv2[] GetCerts()
		{
			EssCertIDv2[] array = new EssCertIDv2[this.certs.Count];
			for (int num = 0; num != this.certs.Count; num++)
			{
				array[num] = EssCertIDv2.GetInstance(this.certs[num]);
			}
			return array;
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00011E08 File Offset: 0x00010E08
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

		// Token: 0x06000474 RID: 1140 RVA: 0x00011E5C File Offset: 0x00010E5C
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.certs });
			if (this.policies != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.policies });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000273 RID: 627
		private readonly Asn1Sequence certs;

		// Token: 0x04000274 RID: 628
		private readonly Asn1Sequence policies;
	}
}
