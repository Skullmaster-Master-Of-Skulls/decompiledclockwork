using System;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000061 RID: 97
	public class TimeStampAndCrl : Asn1Encodable
	{
		// Token: 0x060002A3 RID: 675 RVA: 0x0000B054 File Offset: 0x0000A054
		public TimeStampAndCrl(ContentInfo timeStamp)
		{
			this.timeStamp = timeStamp;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000B070 File Offset: 0x0000A070
		private TimeStampAndCrl(Asn1Sequence seq)
		{
			this.timeStamp = ContentInfo.GetInstance(seq[0]);
			if (seq.Count == 2)
			{
				this.crl = CertificateList.GetInstance(seq[1]);
			}
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0000B0B0 File Offset: 0x0000A0B0
		public static TimeStampAndCrl GetInstance(object obj)
		{
			if (obj is TimeStampAndCrl)
			{
				return (TimeStampAndCrl)obj;
			}
			if (obj != null)
			{
				return new TimeStampAndCrl(Asn1Sequence.GetInstance(obj));
			}
			return null;
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x0000B0DC File Offset: 0x0000A0DC
		public virtual ContentInfo TimeStampToken
		{
			get
			{
				return this.timeStamp;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x0000B0F0 File Offset: 0x0000A0F0
		public virtual CertificateList Crl
		{
			get
			{
				return this.crl;
			}
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0000B104 File Offset: 0x0000A104
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.timeStamp });
			asn1EncodableVector.AddOptional(new Asn1Encodable[] { this.crl });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0400017A RID: 378
		private ContentInfo timeStamp;

		// Token: 0x0400017B RID: 379
		private CertificateList crl;
	}
}
