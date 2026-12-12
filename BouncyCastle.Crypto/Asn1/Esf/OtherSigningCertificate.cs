using System;
using System.Collections;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.Asn1.Esf
{
	// Token: 0x02000097 RID: 151
	public class OtherSigningCertificate : Asn1Encodable
	{
		// Token: 0x06000408 RID: 1032 RVA: 0x000101A4 File Offset: 0x0000F1A4
		public static OtherSigningCertificate GetInstance(object obj)
		{
			if (obj == null || obj is OtherSigningCertificate)
			{
				return (OtherSigningCertificate)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new OtherSigningCertificate((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in 'OtherSigningCertificate' factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x000101F4 File Offset: 0x0000F1F4
		private OtherSigningCertificate(Asn1Sequence seq)
		{
			if (seq == null)
			{
				throw new ArgumentNullException("seq");
			}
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

		// Token: 0x0600040A RID: 1034 RVA: 0x00010280 File Offset: 0x0000F280
		public OtherSigningCertificate(params OtherCertID[] certs)
			: this(certs, null)
		{
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x00010298 File Offset: 0x0000F298
		public OtherSigningCertificate(OtherCertID[] certs, params PolicyInformation[] policies)
		{
			if (certs == null)
			{
				throw new ArgumentNullException("certs");
			}
			this.certs = new DerSequence(certs);
			if (policies != null)
			{
				this.policies = new DerSequence(policies);
			}
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x000102D4 File Offset: 0x0000F2D4
		public OtherSigningCertificate(IEnumerable certs)
			: this(certs, null)
		{
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x000102EC File Offset: 0x0000F2EC
		public OtherSigningCertificate(IEnumerable certs, IEnumerable policies)
		{
			if (certs == null)
			{
				throw new ArgumentNullException("certs");
			}
			if (!CollectionUtilities.CheckElementsAreOfType(certs, typeof(OtherCertID)))
			{
				throw new ArgumentException("Must contain only 'OtherCertID' objects", "certs");
			}
			this.certs = new DerSequence(Asn1EncodableVector.FromEnumerable(certs));
			if (policies != null)
			{
				if (!CollectionUtilities.CheckElementsAreOfType(policies, typeof(PolicyInformation)))
				{
					throw new ArgumentException("Must contain only 'PolicyInformation' objects", "policies");
				}
				this.policies = new DerSequence(Asn1EncodableVector.FromEnumerable(policies));
			}
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00010378 File Offset: 0x0000F378
		public OtherCertID[] GetCerts()
		{
			OtherCertID[] array = new OtherCertID[this.certs.Count];
			for (int i = 0; i < this.certs.Count; i++)
			{
				array[i] = OtherCertID.GetInstance(this.certs[i].ToAsn1Object());
			}
			return array;
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x000103C8 File Offset: 0x0000F3C8
		public PolicyInformation[] GetPolicies()
		{
			if (this.policies == null)
			{
				return null;
			}
			PolicyInformation[] array = new PolicyInformation[this.policies.Count];
			for (int i = 0; i < this.policies.Count; i++)
			{
				array[i] = PolicyInformation.GetInstance(this.policies[i].ToAsn1Object());
			}
			return array;
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x00010420 File Offset: 0x0000F420
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.certs });
			if (this.policies != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.policies });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000254 RID: 596
		private readonly Asn1Sequence certs;

		// Token: 0x04000255 RID: 597
		private readonly Asn1Sequence policies;
	}
}
