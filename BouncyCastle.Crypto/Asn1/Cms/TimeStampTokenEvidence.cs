using System;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000064 RID: 100
	public class TimeStampTokenEvidence : Asn1Encodable
	{
		// Token: 0x060002B7 RID: 695 RVA: 0x0000B460 File Offset: 0x0000A460
		public TimeStampTokenEvidence(TimeStampAndCrl[] timeStampAndCrls)
		{
			this.timeStampAndCrls = timeStampAndCrls;
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000B47C File Offset: 0x0000A47C
		public TimeStampTokenEvidence(TimeStampAndCrl timeStampAndCrl)
		{
			this.timeStampAndCrls = new TimeStampAndCrl[] { timeStampAndCrl };
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000B4A4 File Offset: 0x0000A4A4
		private TimeStampTokenEvidence(Asn1Sequence seq)
		{
			this.timeStampAndCrls = new TimeStampAndCrl[seq.Count];
			int num = 0;
			foreach (object obj in seq)
			{
				Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
				this.timeStampAndCrls[num++] = TimeStampAndCrl.GetInstance(asn1Encodable.ToAsn1Object());
			}
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000B530 File Offset: 0x0000A530
		public static TimeStampTokenEvidence GetInstance(Asn1TaggedObject tagged, bool isExplicit)
		{
			return TimeStampTokenEvidence.GetInstance(Asn1Sequence.GetInstance(tagged, isExplicit));
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000B54C File Offset: 0x0000A54C
		public static TimeStampTokenEvidence GetInstance(object obj)
		{
			if (obj is TimeStampTokenEvidence)
			{
				return (TimeStampTokenEvidence)obj;
			}
			if (obj != null)
			{
				return new TimeStampTokenEvidence(Asn1Sequence.GetInstance(obj));
			}
			return null;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000B578 File Offset: 0x0000A578
		public virtual TimeStampAndCrl[] ToTimeStampAndCrlArray()
		{
			return (TimeStampAndCrl[])this.timeStampAndCrls.Clone();
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000B598 File Offset: 0x0000A598
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(this.timeStampAndCrls);
		}

		// Token: 0x04000187 RID: 391
		private TimeStampAndCrl[] timeStampAndCrls;
	}
}
