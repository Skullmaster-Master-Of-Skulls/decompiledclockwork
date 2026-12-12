using System;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000055 RID: 85
	public class OtherRevocationInfoFormat : Asn1Encodable
	{
		// Token: 0x06000238 RID: 568 RVA: 0x0000978C File Offset: 0x0000878C
		public OtherRevocationInfoFormat(DerObjectIdentifier otherRevInfoFormat, Asn1Encodable otherRevInfo)
		{
			this.otherRevInfoFormat = otherRevInfoFormat;
			this.otherRevInfo = otherRevInfo;
		}

		// Token: 0x06000239 RID: 569 RVA: 0x000097B0 File Offset: 0x000087B0
		private OtherRevocationInfoFormat(Asn1Sequence seq)
		{
			this.otherRevInfoFormat = DerObjectIdentifier.GetInstance(seq[0]);
			this.otherRevInfo = seq[1];
		}

		// Token: 0x0600023A RID: 570 RVA: 0x000097E4 File Offset: 0x000087E4
		public static OtherRevocationInfoFormat GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			return OtherRevocationInfoFormat.GetInstance(Asn1Sequence.GetInstance(obj, isExplicit));
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00009800 File Offset: 0x00008800
		public static OtherRevocationInfoFormat GetInstance(object obj)
		{
			if (obj is OtherRevocationInfoFormat)
			{
				return (OtherRevocationInfoFormat)obj;
			}
			if (obj != null)
			{
				return new OtherRevocationInfoFormat(Asn1Sequence.GetInstance(obj));
			}
			return null;
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600023C RID: 572 RVA: 0x0000982C File Offset: 0x0000882C
		public virtual DerObjectIdentifier InfoFormat
		{
			get
			{
				return this.otherRevInfoFormat;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600023D RID: 573 RVA: 0x00009840 File Offset: 0x00008840
		public virtual Asn1Encodable Info
		{
			get
			{
				return this.otherRevInfo;
			}
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00009854 File Offset: 0x00008854
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.otherRevInfoFormat, this.otherRevInfo });
		}

		// Token: 0x04000151 RID: 337
		private readonly DerObjectIdentifier otherRevInfoFormat;

		// Token: 0x04000152 RID: 338
		private readonly Asn1Encodable otherRevInfo;
	}
}
