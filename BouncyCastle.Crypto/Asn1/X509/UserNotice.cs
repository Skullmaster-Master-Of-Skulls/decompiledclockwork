using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x0200017F RID: 383
	public class UserNotice : Asn1Encodable
	{
		// Token: 0x06000998 RID: 2456 RVA: 0x00026824 File Offset: 0x00025824
		public UserNotice(NoticeReference noticeRef, DisplayText explicitText)
		{
			this.noticeRef = noticeRef;
			this.explicitText = explicitText;
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x00026848 File Offset: 0x00025848
		public UserNotice(NoticeReference noticeRef, string str)
			: this(noticeRef, new DisplayText(str))
		{
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x00026864 File Offset: 0x00025864
		public UserNotice(Asn1Sequence seq)
		{
			if (seq.Count == 2)
			{
				this.noticeRef = NoticeReference.GetInstance(seq[0]);
				this.explicitText = DisplayText.GetInstance(seq[1]);
				return;
			}
			if (seq.Count != 1)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
			if (seq[0].ToAsn1Object() is Asn1Sequence)
			{
				this.noticeRef = NoticeReference.GetInstance(seq[0]);
				return;
			}
			this.explicitText = DisplayText.GetInstance(seq[0]);
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x00026904 File Offset: 0x00025904
		public static UserNotice GetInstance(object obj)
		{
			if (obj is UserNotice)
			{
				return (UserNotice)obj;
			}
			if (obj == null)
			{
				return null;
			}
			return new UserNotice(Asn1Sequence.GetInstance(obj));
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x0600099C RID: 2460 RVA: 0x00026930 File Offset: 0x00025930
		public virtual NoticeReference NoticeRef
		{
			get
			{
				return this.noticeRef;
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x0600099D RID: 2461 RVA: 0x00026944 File Offset: 0x00025944
		public virtual DisplayText ExplicitText
		{
			get
			{
				return this.explicitText;
			}
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x00026958 File Offset: 0x00025958
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.noticeRef != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.noticeRef });
			}
			if (this.explicitText != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.explicitText });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000656 RID: 1622
		private readonly NoticeReference noticeRef;

		// Token: 0x04000657 RID: 1623
		private readonly DisplayText explicitText;
	}
}
