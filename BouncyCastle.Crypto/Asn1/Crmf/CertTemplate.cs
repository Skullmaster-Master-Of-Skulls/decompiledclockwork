using System;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.Asn1.Crmf
{
	// Token: 0x0200006A RID: 106
	public class CertTemplate : Asn1Encodable
	{
		// Token: 0x060002DF RID: 735 RVA: 0x0000BB78 File Offset: 0x0000AB78
		private CertTemplate(Asn1Sequence seq)
		{
			this.seq = seq;
			foreach (object obj in seq)
			{
				Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)obj;
				switch (asn1TaggedObject.TagNo)
				{
				case 0:
					this.version = DerInteger.GetInstance(asn1TaggedObject, false);
					break;
				case 1:
					this.serialNumber = DerInteger.GetInstance(asn1TaggedObject, false);
					break;
				case 2:
					this.signingAlg = AlgorithmIdentifier.GetInstance(asn1TaggedObject, false);
					break;
				case 3:
					this.issuer = X509Name.GetInstance(asn1TaggedObject, true);
					break;
				case 4:
					this.validity = OptionalValidity.GetInstance(Asn1Sequence.GetInstance(asn1TaggedObject, false));
					break;
				case 5:
					this.subject = X509Name.GetInstance(asn1TaggedObject, true);
					break;
				case 6:
					this.publicKey = SubjectPublicKeyInfo.GetInstance(asn1TaggedObject, false);
					break;
				case 7:
					this.issuerUID = DerBitString.GetInstance(asn1TaggedObject, false);
					break;
				case 8:
					this.subjectUID = DerBitString.GetInstance(asn1TaggedObject, false);
					break;
				case 9:
					this.extensions = X509Extensions.GetInstance(asn1TaggedObject, false);
					break;
				default:
					throw new ArgumentException("unknown tag: " + asn1TaggedObject.TagNo, "seq");
				}
			}
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x0000BCE4 File Offset: 0x0000ACE4
		public static CertTemplate GetInstance(object obj)
		{
			if (obj is CertTemplate)
			{
				return (CertTemplate)obj;
			}
			if (obj != null)
			{
				return new CertTemplate(Asn1Sequence.GetInstance(obj));
			}
			return null;
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x0000BD10 File Offset: 0x0000AD10
		public virtual int Version
		{
			get
			{
				return this.version.Value.IntValue;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x0000BD30 File Offset: 0x0000AD30
		public virtual DerInteger SerialNumber
		{
			get
			{
				return this.serialNumber;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x0000BD44 File Offset: 0x0000AD44
		public virtual AlgorithmIdentifier SigningAlg
		{
			get
			{
				return this.signingAlg;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x0000BD58 File Offset: 0x0000AD58
		public virtual X509Name Issuer
		{
			get
			{
				return this.issuer;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x0000BD6C File Offset: 0x0000AD6C
		public virtual OptionalValidity Validity
		{
			get
			{
				return this.validity;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x0000BD80 File Offset: 0x0000AD80
		public virtual X509Name Subject
		{
			get
			{
				return this.subject;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x0000BD94 File Offset: 0x0000AD94
		public virtual SubjectPublicKeyInfo PublicKey
		{
			get
			{
				return this.publicKey;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x0000BDA8 File Offset: 0x0000ADA8
		public virtual DerBitString IssuerUID
		{
			get
			{
				return this.issuerUID;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x0000BDBC File Offset: 0x0000ADBC
		public virtual DerBitString SubjectUID
		{
			get
			{
				return this.subjectUID;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060002EA RID: 746 RVA: 0x0000BDD0 File Offset: 0x0000ADD0
		public virtual X509Extensions Extensions
		{
			get
			{
				return this.extensions;
			}
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0000BDE4 File Offset: 0x0000ADE4
		public override Asn1Object ToAsn1Object()
		{
			return this.seq;
		}

		// Token: 0x04000193 RID: 403
		private readonly Asn1Sequence seq;

		// Token: 0x04000194 RID: 404
		private readonly DerInteger version;

		// Token: 0x04000195 RID: 405
		private readonly DerInteger serialNumber;

		// Token: 0x04000196 RID: 406
		private readonly AlgorithmIdentifier signingAlg;

		// Token: 0x04000197 RID: 407
		private readonly X509Name issuer;

		// Token: 0x04000198 RID: 408
		private readonly OptionalValidity validity;

		// Token: 0x04000199 RID: 409
		private readonly X509Name subject;

		// Token: 0x0400019A RID: 410
		private readonly SubjectPublicKeyInfo publicKey;

		// Token: 0x0400019B RID: 411
		private readonly DerBitString issuerUID;

		// Token: 0x0400019C RID: 412
		private readonly DerBitString subjectUID;

		// Token: 0x0400019D RID: 413
		private readonly X509Extensions extensions;
	}
}
