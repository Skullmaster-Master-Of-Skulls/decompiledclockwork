using System;
using System.Collections;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000168 RID: 360
	public class NoticeReference : Asn1Encodable
	{
		// Token: 0x060008FF RID: 2303 RVA: 0x000248EC File Offset: 0x000238EC
		private static Asn1EncodableVector ConvertVector(IList numbers)
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			foreach (object obj in numbers)
			{
				DerInteger derInteger;
				if (obj is BigInteger)
				{
					derInteger = new DerInteger((BigInteger)obj);
				}
				else
				{
					if (!(obj is int))
					{
						throw new ArgumentException();
					}
					derInteger = new DerInteger((int)obj);
				}
				asn1EncodableVector.Add(new Asn1Encodable[] { derInteger });
			}
			return asn1EncodableVector;
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x00024998 File Offset: 0x00023998
		public NoticeReference(string organization, IList numbers)
			: this(organization, NoticeReference.ConvertVector(numbers))
		{
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x000249B4 File Offset: 0x000239B4
		public NoticeReference(string organization, Asn1EncodableVector noticeNumbers)
			: this(new DisplayText(organization), noticeNumbers)
		{
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x000249D0 File Offset: 0x000239D0
		public NoticeReference(DisplayText organization, Asn1EncodableVector noticeNumbers)
		{
			this.organization = organization;
			this.noticeNumbers = new DerSequence(noticeNumbers);
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x000249F8 File Offset: 0x000239F8
		private NoticeReference(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			this.organization = DisplayText.GetInstance(seq[0]);
			this.noticeNumbers = Asn1Sequence.GetInstance(seq[1]);
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x00024A58 File Offset: 0x00023A58
		public static NoticeReference GetInstance(object obj)
		{
			if (obj is NoticeReference)
			{
				return (NoticeReference)obj;
			}
			if (obj == null)
			{
				return null;
			}
			return new NoticeReference(Asn1Sequence.GetInstance(obj));
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000905 RID: 2309 RVA: 0x00024A84 File Offset: 0x00023A84
		public virtual DisplayText Organization
		{
			get
			{
				return this.organization;
			}
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x00024A98 File Offset: 0x00023A98
		public virtual DerInteger[] GetNoticeNumbers()
		{
			DerInteger[] array = new DerInteger[this.noticeNumbers.Count];
			for (int num = 0; num != this.noticeNumbers.Count; num++)
			{
				array[num] = DerInteger.GetInstance(this.noticeNumbers[num]);
			}
			return array;
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x00024AE4 File Offset: 0x00023AE4
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.organization, this.noticeNumbers });
		}

		// Token: 0x04000610 RID: 1552
		private readonly DisplayText organization;

		// Token: 0x04000611 RID: 1553
		private readonly Asn1Sequence noticeNumbers;
	}
}
