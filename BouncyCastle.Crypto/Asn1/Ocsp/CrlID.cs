using System;

namespace Org.BouncyCastle.Asn1.Ocsp
{
	// Token: 0x020000CB RID: 203
	public class CrlID : Asn1Encodable
	{
		// Token: 0x0600053F RID: 1343 RVA: 0x0001562C File Offset: 0x0001462C
		public CrlID(Asn1Sequence seq)
		{
			foreach (object obj in seq)
			{
				Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)obj;
				switch (asn1TaggedObject.TagNo)
				{
				case 0:
					this.crlUrl = DerIA5String.GetInstance(asn1TaggedObject, true);
					break;
				case 1:
					this.crlNum = DerInteger.GetInstance(asn1TaggedObject, true);
					break;
				case 2:
					this.crlTime = DerGeneralizedTime.GetInstance(asn1TaggedObject, true);
					break;
				default:
					throw new ArgumentException("unknown tag number: " + asn1TaggedObject.TagNo);
				}
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x000156F0 File Offset: 0x000146F0
		public DerIA5String CrlUrl
		{
			get
			{
				return this.crlUrl;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x00015704 File Offset: 0x00014704
		public DerInteger CrlNum
		{
			get
			{
				return this.crlNum;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000542 RID: 1346 RVA: 0x00015718 File Offset: 0x00014718
		public DerGeneralizedTime CrlTime
		{
			get
			{
				return this.crlTime;
			}
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x0001572C File Offset: 0x0001472C
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.crlUrl != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 0, this.crlUrl)
				});
			}
			if (this.crlNum != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 1, this.crlNum)
				});
			}
			if (this.crlTime != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 2, this.crlTime)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000365 RID: 869
		private readonly DerIA5String crlUrl;

		// Token: 0x04000366 RID: 870
		private readonly DerInteger crlNum;

		// Token: 0x04000367 RID: 871
		private readonly DerGeneralizedTime crlTime;
	}
}
