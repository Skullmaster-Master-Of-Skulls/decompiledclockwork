using System;
using System.Collections;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.Asn1.Esf
{
	// Token: 0x02000088 RID: 136
	public class CompleteCertificateRefs : Asn1Encodable
	{
		// Token: 0x060003AA RID: 938 RVA: 0x0000E9B4 File Offset: 0x0000D9B4
		public static CompleteCertificateRefs GetInstance(object obj)
		{
			if (obj == null || obj is CompleteCertificateRefs)
			{
				return (CompleteCertificateRefs)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new CompleteCertificateRefs((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in 'CompleteCertificateRefs' factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0000EA04 File Offset: 0x0000DA04
		private CompleteCertificateRefs(Asn1Sequence seq)
		{
			if (seq == null)
			{
				throw new ArgumentNullException("seq");
			}
			foreach (object obj in seq)
			{
				Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
				OtherCertID.GetInstance(asn1Encodable.ToAsn1Object());
			}
			this.otherCertIDs = seq;
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0000EA84 File Offset: 0x0000DA84
		public CompleteCertificateRefs(params OtherCertID[] otherCertIDs)
		{
			if (otherCertIDs == null)
			{
				throw new ArgumentNullException("otherCertIDs");
			}
			this.otherCertIDs = new DerSequence(otherCertIDs);
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0000EAB4 File Offset: 0x0000DAB4
		public CompleteCertificateRefs(IEnumerable otherCertIDs)
		{
			if (otherCertIDs == null)
			{
				throw new ArgumentNullException("otherCertIDs");
			}
			if (!CollectionUtilities.CheckElementsAreOfType(otherCertIDs, typeof(OtherCertID)))
			{
				throw new ArgumentException("Must contain only 'OtherCertID' objects", "otherCertIDs");
			}
			this.otherCertIDs = new DerSequence(Asn1EncodableVector.FromEnumerable(otherCertIDs));
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0000EB08 File Offset: 0x0000DB08
		public OtherCertID[] GetOtherCertIDs()
		{
			OtherCertID[] array = new OtherCertID[this.otherCertIDs.Count];
			for (int i = 0; i < this.otherCertIDs.Count; i++)
			{
				array[i] = OtherCertID.GetInstance(this.otherCertIDs[i].ToAsn1Object());
			}
			return array;
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0000EB58 File Offset: 0x0000DB58
		public override Asn1Object ToAsn1Object()
		{
			return this.otherCertIDs;
		}

		// Token: 0x0400022C RID: 556
		private readonly Asn1Sequence otherCertIDs;
	}
}
