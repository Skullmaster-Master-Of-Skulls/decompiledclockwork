using System;
using System.Collections;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x0200005C RID: 92
	public class SignedData : Asn1Encodable
	{
		// Token: 0x06000274 RID: 628 RVA: 0x0000A2CC File Offset: 0x000092CC
		public static SignedData GetInstance(object obj)
		{
			if (obj is SignedData)
			{
				return (SignedData)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new SignedData((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000A318 File Offset: 0x00009318
		public SignedData(Asn1Set digestAlgorithms, ContentInfo contentInfo, Asn1Set certificates, Asn1Set crls, Asn1Set signerInfos)
		{
			this.version = this.CalculateVersion(contentInfo.ContentType, certificates, crls, signerInfos);
			this.digestAlgorithms = digestAlgorithms;
			this.contentInfo = contentInfo;
			this.certificates = certificates;
			this.crls = crls;
			this.signerInfos = signerInfos;
			this.crlsBer = crls is BerSet;
			this.certsBer = certificates is BerSet;
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000A388 File Offset: 0x00009388
		private DerInteger CalculateVersion(DerObjectIdentifier contentOid, Asn1Set certs, Asn1Set crls, Asn1Set signerInfs)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			if (certs != null)
			{
				foreach (object obj in certs)
				{
					if (obj is Asn1TaggedObject)
					{
						Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)obj;
						if (asn1TaggedObject.TagNo == 1)
						{
							flag3 = true;
						}
						else if (asn1TaggedObject.TagNo == 2)
						{
							flag4 = true;
						}
						else if (asn1TaggedObject.TagNo == 3)
						{
							flag = true;
							break;
						}
					}
				}
			}
			if (flag)
			{
				return SignedData.Version5;
			}
			if (crls != null)
			{
				foreach (object obj2 in crls)
				{
					if (obj2 is Asn1TaggedObject)
					{
						flag2 = true;
						break;
					}
				}
			}
			if (flag2)
			{
				return SignedData.Version5;
			}
			if (flag4)
			{
				return SignedData.Version4;
			}
			if (flag3 || !CmsObjectIdentifiers.Data.Equals(contentOid) || this.CheckForVersion3(signerInfs))
			{
				return SignedData.Version3;
			}
			return SignedData.Version1;
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000A4C8 File Offset: 0x000094C8
		private bool CheckForVersion3(Asn1Set signerInfs)
		{
			foreach (object obj in signerInfs)
			{
				SignerInfo instance = SignerInfo.GetInstance(obj);
				if (instance.Version.Value.IntValue == 3)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000A540 File Offset: 0x00009540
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
				if (asn1Object is Asn1TaggedObject)
				{
					Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)asn1Object;
					switch (asn1TaggedObject.TagNo)
					{
					case 0:
						this.certsBer = asn1TaggedObject is BerTaggedObject;
						this.certificates = Asn1Set.GetInstance(asn1TaggedObject, false);
						break;
					case 1:
						this.crlsBer = asn1TaggedObject is BerTaggedObject;
						this.crls = Asn1Set.GetInstance(asn1TaggedObject, false);
						break;
					default:
						throw new ArgumentException("unknown tag value " + asn1TaggedObject.TagNo);
					}
				}
				else
				{
					this.signerInfos = (Asn1Set)asn1Object;
				}
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000279 RID: 633 RVA: 0x0000A648 File Offset: 0x00009648
		public DerInteger Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600027A RID: 634 RVA: 0x0000A65C File Offset: 0x0000965C
		public Asn1Set DigestAlgorithms
		{
			get
			{
				return this.digestAlgorithms;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600027B RID: 635 RVA: 0x0000A670 File Offset: 0x00009670
		public ContentInfo EncapContentInfo
		{
			get
			{
				return this.contentInfo;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600027C RID: 636 RVA: 0x0000A684 File Offset: 0x00009684
		public Asn1Set Certificates
		{
			get
			{
				return this.certificates;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600027D RID: 637 RVA: 0x0000A698 File Offset: 0x00009698
		public Asn1Set CRLs
		{
			get
			{
				return this.crls;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600027E RID: 638 RVA: 0x0000A6AC File Offset: 0x000096AC
		public Asn1Set SignerInfos
		{
			get
			{
				return this.signerInfos;
			}
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000A6C0 File Offset: 0x000096C0
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.version, this.digestAlgorithms, this.contentInfo });
			if (this.certificates != null)
			{
				if (this.certsBer)
				{
					asn1EncodableVector.Add(new Asn1Encodable[]
					{
						new BerTaggedObject(false, 0, this.certificates)
					});
				}
				else
				{
					asn1EncodableVector.Add(new Asn1Encodable[]
					{
						new DerTaggedObject(false, 0, this.certificates)
					});
				}
			}
			if (this.crls != null)
			{
				if (this.crlsBer)
				{
					asn1EncodableVector.Add(new Asn1Encodable[]
					{
						new BerTaggedObject(false, 1, this.crls)
					});
				}
				else
				{
					asn1EncodableVector.Add(new Asn1Encodable[]
					{
						new DerTaggedObject(false, 1, this.crls)
					});
				}
			}
			asn1EncodableVector.Add(new Asn1Encodable[] { this.signerInfos });
			return new BerSequence(asn1EncodableVector);
		}

		// Token: 0x04000160 RID: 352
		private static readonly DerInteger Version1 = new DerInteger(1);

		// Token: 0x04000161 RID: 353
		private static readonly DerInteger Version3 = new DerInteger(3);

		// Token: 0x04000162 RID: 354
		private static readonly DerInteger Version4 = new DerInteger(4);

		// Token: 0x04000163 RID: 355
		private static readonly DerInteger Version5 = new DerInteger(5);

		// Token: 0x04000164 RID: 356
		private readonly DerInteger version;

		// Token: 0x04000165 RID: 357
		private readonly Asn1Set digestAlgorithms;

		// Token: 0x04000166 RID: 358
		private readonly ContentInfo contentInfo;

		// Token: 0x04000167 RID: 359
		private readonly Asn1Set certificates;

		// Token: 0x04000168 RID: 360
		private readonly Asn1Set crls;

		// Token: 0x04000169 RID: 361
		private readonly Asn1Set signerInfos;

		// Token: 0x0400016A RID: 362
		private readonly bool certsBer;

		// Token: 0x0400016B RID: 363
		private readonly bool crlsBer;
	}
}
