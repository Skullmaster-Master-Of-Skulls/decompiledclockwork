using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x020000ED RID: 237
	public class Pfx : Asn1Encodable
	{
		// Token: 0x06000628 RID: 1576 RVA: 0x000184CC File Offset: 0x000174CC
		public Pfx(Asn1Sequence seq)
		{
			BigInteger value = ((DerInteger)seq[0]).Value;
			if (value.IntValue != 3)
			{
				throw new ArgumentException("wrong version for PFX PDU");
			}
			this.contentInfo = ContentInfo.GetInstance(seq[1]);
			if (seq.Count == 3)
			{
				this.macData = MacData.GetInstance(seq[2]);
			}
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00018534 File Offset: 0x00017534
		public Pfx(ContentInfo contentInfo, MacData macData)
		{
			this.contentInfo = contentInfo;
			this.macData = macData;
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x00018558 File Offset: 0x00017558
		public ContentInfo AuthSafe
		{
			get
			{
				return this.contentInfo;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x0600062B RID: 1579 RVA: 0x0001856C File Offset: 0x0001756C
		public MacData MacData
		{
			get
			{
				return this.macData;
			}
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x00018580 File Offset: 0x00017580
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[]
			{
				new DerInteger(3),
				this.contentInfo
			});
			if (this.macData != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.macData });
			}
			return new BerSequence(asn1EncodableVector);
		}

		// Token: 0x040003CD RID: 973
		private ContentInfo contentInfo;

		// Token: 0x040003CE RID: 974
		private MacData macData;
	}
}
