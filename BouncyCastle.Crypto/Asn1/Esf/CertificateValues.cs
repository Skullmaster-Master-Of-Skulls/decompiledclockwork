using System;
using System.Collections;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.Asn1.Esf
{
	// Token: 0x02000084 RID: 132
	public class CertificateValues : Asn1Encodable
	{
		// Token: 0x06000394 RID: 916 RVA: 0x0000E468 File Offset: 0x0000D468
		public static CertificateValues GetInstance(object obj)
		{
			if (obj == null || obj is CertificateValues)
			{
				return (CertificateValues)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new CertificateValues((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in 'CertificateValues' factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0000E4B8 File Offset: 0x0000D4B8
		private CertificateValues(Asn1Sequence seq)
		{
			if (seq == null)
			{
				throw new ArgumentNullException("seq");
			}
			foreach (object obj in seq)
			{
				Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
				X509CertificateStructure.GetInstance(asn1Encodable.ToAsn1Object());
			}
			this.certificates = seq;
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0000E538 File Offset: 0x0000D538
		public CertificateValues(params X509CertificateStructure[] certificates)
		{
			if (certificates == null)
			{
				throw new ArgumentNullException("certificates");
			}
			this.certificates = new DerSequence(certificates);
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0000E568 File Offset: 0x0000D568
		public CertificateValues(IEnumerable certificates)
		{
			if (certificates == null)
			{
				throw new ArgumentNullException("certificates");
			}
			if (!CollectionUtilities.CheckElementsAreOfType(certificates, typeof(X509CertificateStructure)))
			{
				throw new ArgumentException("Must contain only 'X509CertificateStructure' objects", "certificates");
			}
			this.certificates = new DerSequence(Asn1EncodableVector.FromEnumerable(certificates));
		}

		// Token: 0x06000398 RID: 920 RVA: 0x0000E5BC File Offset: 0x0000D5BC
		public X509CertificateStructure[] GetCertificates()
		{
			X509CertificateStructure[] array = new X509CertificateStructure[this.certificates.Count];
			for (int i = 0; i < this.certificates.Count; i++)
			{
				array[i] = X509CertificateStructure.GetInstance(this.certificates[i]);
			}
			return array;
		}

		// Token: 0x06000399 RID: 921 RVA: 0x0000E608 File Offset: 0x0000D608
		public override Asn1Object ToAsn1Object()
		{
			return this.certificates;
		}

		// Token: 0x04000221 RID: 545
		private readonly Asn1Sequence certificates;
	}
}
