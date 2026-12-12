using System;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000063 RID: 99
	public class TimeStampedDataParser
	{
		// Token: 0x060002B1 RID: 689 RVA: 0x0000B320 File Offset: 0x0000A320
		private TimeStampedDataParser(Asn1SequenceParser parser)
		{
			this.parser = parser;
			this.version = DerInteger.GetInstance(parser.ReadObject());
			Asn1Object asn1Object = parser.ReadObject().ToAsn1Object();
			if (asn1Object is DerIA5String)
			{
				this.dataUri = DerIA5String.GetInstance(asn1Object);
				asn1Object = parser.ReadObject().ToAsn1Object();
			}
			if (asn1Object is Asn1SequenceParser)
			{
				this.metaData = MetaData.GetInstance(asn1Object.ToAsn1Object());
				asn1Object = parser.ReadObject().ToAsn1Object();
			}
			if (asn1Object is Asn1OctetStringParser)
			{
				this.content = (Asn1OctetStringParser)asn1Object;
			}
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000B3B0 File Offset: 0x0000A3B0
		public static TimeStampedDataParser GetInstance(object obj)
		{
			if (obj is Asn1Sequence)
			{
				return new TimeStampedDataParser(((Asn1Sequence)obj).Parser);
			}
			if (obj is Asn1SequenceParser)
			{
				return new TimeStampedDataParser((Asn1SequenceParser)obj);
			}
			return null;
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x0000B3EC File Offset: 0x0000A3EC
		public virtual DerIA5String DataUri
		{
			get
			{
				return this.dataUri;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x0000B400 File Offset: 0x0000A400
		public virtual MetaData MetaData
		{
			get
			{
				return this.metaData;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x0000B414 File Offset: 0x0000A414
		public virtual Asn1OctetStringParser Content
		{
			get
			{
				return this.content;
			}
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000B428 File Offset: 0x0000A428
		public virtual Evidence GetTemporalEvidence()
		{
			if (this.temporalEvidence == null)
			{
				this.temporalEvidence = Evidence.GetInstance(this.parser.ReadObject().ToAsn1Object());
			}
			return this.temporalEvidence;
		}

		// Token: 0x04000181 RID: 385
		private DerInteger version;

		// Token: 0x04000182 RID: 386
		private DerIA5String dataUri;

		// Token: 0x04000183 RID: 387
		private MetaData metaData;

		// Token: 0x04000184 RID: 388
		private Asn1OctetStringParser content;

		// Token: 0x04000185 RID: 389
		private Evidence temporalEvidence;

		// Token: 0x04000186 RID: 390
		private Asn1SequenceParser parser;
	}
}
