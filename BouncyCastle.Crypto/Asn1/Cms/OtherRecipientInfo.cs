using System;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000054 RID: 84
	public class OtherRecipientInfo : Asn1Encodable
	{
		// Token: 0x06000231 RID: 561 RVA: 0x00009698 File Offset: 0x00008698
		public OtherRecipientInfo(DerObjectIdentifier oriType, Asn1Encodable oriValue)
		{
			this.oriType = oriType;
			this.oriValue = oriValue;
		}

		// Token: 0x06000232 RID: 562 RVA: 0x000096BC File Offset: 0x000086BC
		[Obsolete("Use GetInstance() instead")]
		public OtherRecipientInfo(Asn1Sequence seq)
		{
			this.oriType = DerObjectIdentifier.GetInstance(seq[0]);
			this.oriValue = seq[1];
		}

		// Token: 0x06000233 RID: 563 RVA: 0x000096F0 File Offset: 0x000086F0
		public static OtherRecipientInfo GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return OtherRecipientInfo.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000970C File Offset: 0x0000870C
		public static OtherRecipientInfo GetInstance(object obj)
		{
			if (obj == null)
			{
				return null;
			}
			OtherRecipientInfo otherRecipientInfo = obj as OtherRecipientInfo;
			if (otherRecipientInfo != null)
			{
				return otherRecipientInfo;
			}
			return new OtherRecipientInfo(Asn1Sequence.GetInstance(obj));
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000235 RID: 565 RVA: 0x00009738 File Offset: 0x00008738
		public virtual DerObjectIdentifier OriType
		{
			get
			{
				return this.oriType;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000236 RID: 566 RVA: 0x0000974C File Offset: 0x0000874C
		public virtual Asn1Encodable OriValue
		{
			get
			{
				return this.oriValue;
			}
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00009760 File Offset: 0x00008760
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.oriType, this.oriValue });
		}

		// Token: 0x0400014F RID: 335
		private readonly DerObjectIdentifier oriType;

		// Token: 0x04000150 RID: 336
		private readonly Asn1Encodable oriValue;
	}
}
