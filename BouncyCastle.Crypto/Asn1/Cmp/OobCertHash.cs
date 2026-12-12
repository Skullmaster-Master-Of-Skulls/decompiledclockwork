using System;
using Org.BouncyCastle.Asn1.Crmf;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x0200001A RID: 26
	public class OobCertHash : Asn1Encodable
	{
		// Token: 0x0600007E RID: 126 RVA: 0x00003C00 File Offset: 0x00002C00
		private OobCertHash(Asn1Sequence seq)
		{
			int num = seq.Count - 1;
			this.hashVal = DerBitString.GetInstance(seq[num--]);
			for (int i = num; i >= 0; i--)
			{
				Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)seq[i];
				if (asn1TaggedObject.TagNo == 0)
				{
					this.hashAlg = AlgorithmIdentifier.GetInstance(asn1TaggedObject, true);
				}
				else
				{
					this.certId = CertId.GetInstance(asn1TaggedObject, true);
				}
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00003C70 File Offset: 0x00002C70
		public static OobCertHash GetInstance(object obj)
		{
			if (obj is OobCertHash)
			{
				return (OobCertHash)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new OobCertHash((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00003CBC File Offset: 0x00002CBC
		public virtual AlgorithmIdentifier HashAlg
		{
			get
			{
				return this.hashAlg;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000081 RID: 129 RVA: 0x00003CD0 File Offset: 0x00002CD0
		public virtual CertId CertID
		{
			get
			{
				return this.certId;
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00003CE4 File Offset: 0x00002CE4
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			this.AddOptional(asn1EncodableVector, 0, this.hashAlg);
			this.AddOptional(asn1EncodableVector, 1, this.certId);
			asn1EncodableVector.Add(new Asn1Encodable[] { this.hashVal });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00003D38 File Offset: 0x00002D38
		private void AddOptional(Asn1EncodableVector v, int tagNo, Asn1Encodable obj)
		{
			if (obj != null)
			{
				v.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, tagNo, obj)
				});
			}
		}

		// Token: 0x04000057 RID: 87
		private readonly AlgorithmIdentifier hashAlg;

		// Token: 0x04000058 RID: 88
		private readonly CertId certId;

		// Token: 0x04000059 RID: 89
		private readonly DerBitString hashVal;
	}
}
