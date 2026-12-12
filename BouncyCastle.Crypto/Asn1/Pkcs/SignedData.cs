using System;
using System.Collections;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x020000F6 RID: 246
	public class SignedData : Asn1Encodable
	{
		// Token: 0x0600066E RID: 1646 RVA: 0x00019B70 File Offset: 0x00018B70
		public static SignedData GetInstance(object obj)
		{
			if (obj == null)
			{
				return null;
			}
			SignedData signedData = obj as SignedData;
			if (signedData != null)
			{
				return signedData;
			}
			return new SignedData(Asn1Sequence.GetInstance(obj));
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x00019B9C File Offset: 0x00018B9C
		public SignedData(DerInteger _version, Asn1Set _digestAlgorithms, ContentInfo _contentInfo, Asn1Set _certificates, Asn1Set _crls, Asn1Set _signerInfos)
		{
			this.version = _version;
			this.digestAlgorithms = _digestAlgorithms;
			this.contentInfo = _contentInfo;
			this.certificates = _certificates;
			this.crls = _crls;
			this.signerInfos = _signerInfos;
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x00019BDC File Offset: 0x00018BDC
		private SignedData(Asn1Sequence seq)
		{
			IEnumerator enumerator = seq.GetEnumerator();
			enumerator.MoveNext();
			this.version = (DerInteger)enumerator.Current;
			enumerator.MoveNext();
			this.digestAlgorithms = (Asn1Set)enumerator.Current;
			enumerator.MoveNext();
			this.contentInfo = ContentInfo.GetInstance(enumerator.Current);
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				Asn1Object asn1Object = (Asn1Object)obj;
				if (asn1Object is DerTaggedObject)
				{
					DerTaggedObject derTaggedObject = (DerTaggedObject)asn1Object;
					switch (derTaggedObject.TagNo)
					{
					case 0:
						this.certificates = Asn1Set.GetInstance(derTaggedObject, false);
						break;
					case 1:
						this.crls = Asn1Set.GetInstance(derTaggedObject, false);
						break;
					default:
						throw new ArgumentException("unknown tag value " + derTaggedObject.TagNo);
					}
				}
				else
				{
					this.signerInfos = (Asn1Set)asn1Object;
				}
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x00019CC0 File Offset: 0x00018CC0
		public DerInteger Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000672 RID: 1650 RVA: 0x00019CD4 File Offset: 0x00018CD4
		public Asn1Set DigestAlgorithms
		{
			get
			{
				return this.digestAlgorithms;
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000673 RID: 1651 RVA: 0x00019CE8 File Offset: 0x00018CE8
		public ContentInfo ContentInfo
		{
			get
			{
				return this.contentInfo;
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000674 RID: 1652 RVA: 0x00019CFC File Offset: 0x00018CFC
		public Asn1Set Certificates
		{
			get
			{
				return this.certificates;
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x00019D10 File Offset: 0x00018D10
		public Asn1Set Crls
		{
			get
			{
				return this.crls;
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000676 RID: 1654 RVA: 0x00019D24 File Offset: 0x00018D24
		public Asn1Set SignerInfos
		{
			get
			{
				return this.signerInfos;
			}
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x00019D38 File Offset: 0x00018D38
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.version, this.digestAlgorithms, this.contentInfo });
			if (this.certificates != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 0, this.certificates)
				});
			}
			if (this.crls != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 1, this.crls)
				});
			}
			asn1EncodableVector.Add(new Asn1Encodable[] { this.signerInfos });
			return new BerSequence(asn1EncodableVector);
		}

		// Token: 0x04000476 RID: 1142
		private readonly DerInteger version;

		// Token: 0x04000477 RID: 1143
		private readonly Asn1Set digestAlgorithms;

		// Token: 0x04000478 RID: 1144
		private readonly ContentInfo contentInfo;

		// Token: 0x04000479 RID: 1145
		private readonly Asn1Set certificates;

		// Token: 0x0400047A RID: 1146
		private readonly Asn1Set crls;

		// Token: 0x0400047B RID: 1147
		private readonly Asn1Set signerInfos;
	}
}
