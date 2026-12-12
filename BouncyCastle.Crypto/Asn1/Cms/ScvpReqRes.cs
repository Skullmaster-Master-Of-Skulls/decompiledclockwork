using System;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x0200005B RID: 91
	public class ScvpReqRes : Asn1Encodable
	{
		// Token: 0x0600026D RID: 621 RVA: 0x0000A178 File Offset: 0x00009178
		public static ScvpReqRes GetInstance(object obj)
		{
			if (obj is ScvpReqRes)
			{
				return (ScvpReqRes)obj;
			}
			if (obj != null)
			{
				return new ScvpReqRes(Asn1Sequence.GetInstance(obj));
			}
			return null;
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0000A1A4 File Offset: 0x000091A4
		private ScvpReqRes(Asn1Sequence seq)
		{
			if (seq[0] is Asn1TaggedObject)
			{
				this.request = ContentInfo.GetInstance(Asn1TaggedObject.GetInstance(seq[0]), true);
				this.response = ContentInfo.GetInstance(seq[1]);
				return;
			}
			this.request = null;
			this.response = ContentInfo.GetInstance(seq[0]);
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000A20C File Offset: 0x0000920C
		public ScvpReqRes(ContentInfo response)
			: this(null, response)
		{
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000A224 File Offset: 0x00009224
		public ScvpReqRes(ContentInfo request, ContentInfo response)
		{
			this.request = request;
			this.response = response;
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000271 RID: 625 RVA: 0x0000A248 File Offset: 0x00009248
		public virtual ContentInfo Request
		{
			get
			{
				return this.request;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000272 RID: 626 RVA: 0x0000A25C File Offset: 0x0000925C
		public virtual ContentInfo Response
		{
			get
			{
				return this.response;
			}
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000A270 File Offset: 0x00009270
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.request != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 0, this.request)
				});
			}
			asn1EncodableVector.Add(new Asn1Encodable[] { this.response });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0400015E RID: 350
		private readonly ContentInfo request;

		// Token: 0x0400015F RID: 351
		private readonly ContentInfo response;
	}
}
