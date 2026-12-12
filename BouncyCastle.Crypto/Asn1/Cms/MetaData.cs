using System;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x0200004F RID: 79
	public class MetaData : Asn1Encodable
	{
		// Token: 0x06000207 RID: 519 RVA: 0x00008EB0 File Offset: 0x00007EB0
		public MetaData(DerBoolean hashProtected, DerUtf8String fileName, DerIA5String mediaType, Attributes otherMetaData)
		{
			this.hashProtected = hashProtected;
			this.fileName = fileName;
			this.mediaType = mediaType;
			this.otherMetaData = otherMetaData;
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00008EE0 File Offset: 0x00007EE0
		private MetaData(Asn1Sequence seq)
		{
			this.hashProtected = DerBoolean.GetInstance(seq[0]);
			int num = 1;
			if (num < seq.Count && seq[num] is DerUtf8String)
			{
				this.fileName = DerUtf8String.GetInstance(seq[num++]);
			}
			if (num < seq.Count && seq[num] is DerIA5String)
			{
				this.mediaType = DerIA5String.GetInstance(seq[num++]);
			}
			if (num < seq.Count)
			{
				this.otherMetaData = Attributes.GetInstance(seq[num++]);
			}
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00008F80 File Offset: 0x00007F80
		public static MetaData GetInstance(object obj)
		{
			if (obj is MetaData)
			{
				return (MetaData)obj;
			}
			if (obj != null)
			{
				return new MetaData(Asn1Sequence.GetInstance(obj));
			}
			return null;
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00008FAC File Offset: 0x00007FAC
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.hashProtected });
			asn1EncodableVector.AddOptional(new Asn1Encodable[] { this.fileName, this.mediaType, this.otherMetaData });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600020B RID: 523 RVA: 0x00009000 File Offset: 0x00008000
		public virtual bool IsHashProtected
		{
			get
			{
				return this.hashProtected.IsTrue;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600020C RID: 524 RVA: 0x00009018 File Offset: 0x00008018
		public virtual DerUtf8String FileName
		{
			get
			{
				return this.fileName;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600020D RID: 525 RVA: 0x0000902C File Offset: 0x0000802C
		public virtual DerIA5String MediaType
		{
			get
			{
				return this.mediaType;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600020E RID: 526 RVA: 0x00009040 File Offset: 0x00008040
		public virtual Attributes OtherMetaData
		{
			get
			{
				return this.otherMetaData;
			}
		}

		// Token: 0x04000144 RID: 324
		private DerBoolean hashProtected;

		// Token: 0x04000145 RID: 325
		private DerUtf8String fileName;

		// Token: 0x04000146 RID: 326
		private DerIA5String mediaType;

		// Token: 0x04000147 RID: 327
		private Attributes otherMetaData;
	}
}
