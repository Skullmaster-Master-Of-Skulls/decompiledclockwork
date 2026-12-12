using System;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000062 RID: 98
	public class TimeStampedData : Asn1Encodable
	{
		// Token: 0x060002A9 RID: 681 RVA: 0x0000B148 File Offset: 0x0000A148
		public TimeStampedData(DerIA5String dataUri, MetaData metaData, Asn1OctetString content, Evidence temporalEvidence)
		{
			this.version = new DerInteger(1);
			this.dataUri = dataUri;
			this.metaData = metaData;
			this.content = content;
			this.temporalEvidence = temporalEvidence;
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0000B184 File Offset: 0x0000A184
		private TimeStampedData(Asn1Sequence seq)
		{
			this.version = DerInteger.GetInstance(seq[0]);
			int num = 1;
			if (seq[num] is DerIA5String)
			{
				this.dataUri = DerIA5String.GetInstance(seq[num++]);
			}
			if (seq[num] is MetaData || seq[num] is Asn1Sequence)
			{
				this.metaData = MetaData.GetInstance(seq[num++]);
			}
			if (seq[num] is Asn1OctetString)
			{
				this.content = Asn1OctetString.GetInstance(seq[num++]);
			}
			this.temporalEvidence = Evidence.GetInstance(seq[num]);
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000B238 File Offset: 0x0000A238
		public static TimeStampedData GetInstance(object obj)
		{
			if (obj is TimeStampedData)
			{
				return (TimeStampedData)obj;
			}
			if (obj != null)
			{
				return new TimeStampedData(Asn1Sequence.GetInstance(obj));
			}
			return null;
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060002AC RID: 684 RVA: 0x0000B264 File Offset: 0x0000A264
		public virtual DerIA5String DataUri
		{
			get
			{
				return this.dataUri;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060002AD RID: 685 RVA: 0x0000B278 File Offset: 0x0000A278
		public MetaData MetaData
		{
			get
			{
				return this.metaData;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060002AE RID: 686 RVA: 0x0000B28C File Offset: 0x0000A28C
		public Asn1OctetString Content
		{
			get
			{
				return this.content;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060002AF RID: 687 RVA: 0x0000B2A0 File Offset: 0x0000A2A0
		public Evidence TemporalEvidence
		{
			get
			{
				return this.temporalEvidence;
			}
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000B2B4 File Offset: 0x0000A2B4
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.version });
			asn1EncodableVector.AddOptional(new Asn1Encodable[] { this.dataUri, this.metaData, this.content });
			asn1EncodableVector.Add(new Asn1Encodable[] { this.temporalEvidence });
			return new BerSequence(asn1EncodableVector);
		}

		// Token: 0x0400017C RID: 380
		private DerInteger version;

		// Token: 0x0400017D RID: 381
		private DerIA5String dataUri;

		// Token: 0x0400017E RID: 382
		private MetaData metaData;

		// Token: 0x0400017F RID: 383
		private Asn1OctetString content;

		// Token: 0x04000180 RID: 384
		private Evidence temporalEvidence;
	}
}
