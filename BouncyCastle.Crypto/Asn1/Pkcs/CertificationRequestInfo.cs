using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x020000E0 RID: 224
	public class CertificationRequestInfo : Asn1Encodable
	{
		// Token: 0x060005CF RID: 1487 RVA: 0x00017338 File Offset: 0x00016338
		public static CertificationRequestInfo GetInstance(object obj)
		{
			if (obj is CertificationRequestInfo)
			{
				return (CertificationRequestInfo)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new CertificationRequestInfo((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00017384 File Offset: 0x00016384
		public CertificationRequestInfo(X509Name subject, SubjectPublicKeyInfo pkInfo, Asn1Set attributes)
		{
			this.subject = subject;
			this.subjectPKInfo = pkInfo;
			this.attributes = attributes;
			if (subject == null || this.version == null || this.subjectPKInfo == null)
			{
				throw new ArgumentException("Not all mandatory fields set in CertificationRequestInfo generator.");
			}
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x000173D8 File Offset: 0x000163D8
		private CertificationRequestInfo(Asn1Sequence seq)
		{
			this.version = (DerInteger)seq[0];
			this.subject = X509Name.GetInstance(seq[1]);
			this.subjectPKInfo = SubjectPublicKeyInfo.GetInstance(seq[2]);
			if (seq.Count > 3)
			{
				DerTaggedObject derTaggedObject = (DerTaggedObject)seq[3];
				this.attributes = Asn1Set.GetInstance(derTaggedObject, false);
			}
			if (this.subject == null || this.version == null || this.subjectPKInfo == null)
			{
				throw new ArgumentException("Not all mandatory fields set in CertificationRequestInfo generator.");
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060005D2 RID: 1490 RVA: 0x00017474 File Offset: 0x00016474
		public DerInteger Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060005D3 RID: 1491 RVA: 0x00017488 File Offset: 0x00016488
		public X509Name Subject
		{
			get
			{
				return this.subject;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060005D4 RID: 1492 RVA: 0x0001749C File Offset: 0x0001649C
		public SubjectPublicKeyInfo SubjectPublicKeyInfo
		{
			get
			{
				return this.subjectPKInfo;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x000174B0 File Offset: 0x000164B0
		public Asn1Set Attributes
		{
			get
			{
				return this.attributes;
			}
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x000174C4 File Offset: 0x000164C4
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.version, this.subject, this.subjectPKInfo });
			if (this.attributes != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 0, this.attributes)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x040003B1 RID: 945
		internal DerInteger version = new DerInteger(0);

		// Token: 0x040003B2 RID: 946
		internal X509Name subject;

		// Token: 0x040003B3 RID: 947
		internal SubjectPublicKeyInfo subjectPKInfo;

		// Token: 0x040003B4 RID: 948
		internal Asn1Set attributes;
	}
}
