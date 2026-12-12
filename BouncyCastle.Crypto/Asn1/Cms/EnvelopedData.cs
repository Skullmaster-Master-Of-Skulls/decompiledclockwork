using System;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000046 RID: 70
	public class EnvelopedData : Asn1Encodable
	{
		// Token: 0x060001BF RID: 447 RVA: 0x00008034 File Offset: 0x00007034
		public EnvelopedData(OriginatorInfo originatorInfo, Asn1Set recipientInfos, EncryptedContentInfo encryptedContentInfo, Asn1Set unprotectedAttrs)
		{
			this.version = new DerInteger(EnvelopedData.CalculateVersion(originatorInfo, recipientInfos, unprotectedAttrs));
			this.originatorInfo = originatorInfo;
			this.recipientInfos = recipientInfos;
			this.encryptedContentInfo = encryptedContentInfo;
			this.unprotectedAttrs = unprotectedAttrs;
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00008078 File Offset: 0x00007078
		public EnvelopedData(OriginatorInfo originatorInfo, Asn1Set recipientInfos, EncryptedContentInfo encryptedContentInfo, Attributes unprotectedAttrs)
		{
			this.version = new DerInteger(EnvelopedData.CalculateVersion(originatorInfo, recipientInfos, Asn1Set.GetInstance(unprotectedAttrs)));
			this.originatorInfo = originatorInfo;
			this.recipientInfos = recipientInfos;
			this.encryptedContentInfo = encryptedContentInfo;
			this.unprotectedAttrs = Asn1Set.GetInstance(unprotectedAttrs);
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x000080C8 File Offset: 0x000070C8
		[Obsolete("Use 'GetInstance' instead")]
		public EnvelopedData(Asn1Sequence seq)
		{
			int num = 0;
			this.version = (DerInteger)seq[num++];
			object obj = seq[num++];
			if (obj is Asn1TaggedObject)
			{
				this.originatorInfo = OriginatorInfo.GetInstance((Asn1TaggedObject)obj, false);
				obj = seq[num++];
			}
			this.recipientInfos = Asn1Set.GetInstance(obj);
			this.encryptedContentInfo = EncryptedContentInfo.GetInstance(seq[num++]);
			if (seq.Count > num)
			{
				this.unprotectedAttrs = Asn1Set.GetInstance((Asn1TaggedObject)seq[num], false);
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00008168 File Offset: 0x00007168
		public static EnvelopedData GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return EnvelopedData.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00008184 File Offset: 0x00007184
		public static EnvelopedData GetInstance(object obj)
		{
			if (obj is EnvelopedData)
			{
				return (EnvelopedData)obj;
			}
			if (obj == null)
			{
				return null;
			}
			return new EnvelopedData(Asn1Sequence.GetInstance(obj));
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x000081B0 File Offset: 0x000071B0
		public DerInteger Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x000081C4 File Offset: 0x000071C4
		public OriginatorInfo OriginatorInfo
		{
			get
			{
				return this.originatorInfo;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x000081D8 File Offset: 0x000071D8
		public Asn1Set RecipientInfos
		{
			get
			{
				return this.recipientInfos;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x000081EC File Offset: 0x000071EC
		public EncryptedContentInfo EncryptedContentInfo
		{
			get
			{
				return this.encryptedContentInfo;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x00008200 File Offset: 0x00007200
		public Asn1Set UnprotectedAttrs
		{
			get
			{
				return this.unprotectedAttrs;
			}
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00008214 File Offset: 0x00007214
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.version });
			if (this.originatorInfo != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 0, this.originatorInfo)
				});
			}
			asn1EncodableVector.Add(new Asn1Encodable[] { this.recipientInfos, this.encryptedContentInfo });
			if (this.unprotectedAttrs != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 1, this.unprotectedAttrs)
				});
			}
			return new BerSequence(asn1EncodableVector);
		}

		// Token: 0x060001CA RID: 458 RVA: 0x000082AC File Offset: 0x000072AC
		public static int CalculateVersion(OriginatorInfo originatorInfo, Asn1Set recipientInfos, Asn1Set unprotectedAttrs)
		{
			if (originatorInfo != null || unprotectedAttrs != null)
			{
				return 2;
			}
			foreach (object obj in recipientInfos)
			{
				RecipientInfo instance = RecipientInfo.GetInstance(obj);
				if (instance.Version.Value.IntValue != 0)
				{
					return 2;
				}
			}
			return 0;
		}

		// Token: 0x04000126 RID: 294
		private DerInteger version;

		// Token: 0x04000127 RID: 295
		private OriginatorInfo originatorInfo;

		// Token: 0x04000128 RID: 296
		private Asn1Set recipientInfos;

		// Token: 0x04000129 RID: 297
		private EncryptedContentInfo encryptedContentInfo;

		// Token: 0x0400012A RID: 298
		private Asn1Set unprotectedAttrs;
	}
}
