using System;
using Org.BouncyCastle.Asn1.Cmp;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Tsp
{
	// Token: 0x02000136 RID: 310
	public class TimeStampResp : Asn1Encodable
	{
		// Token: 0x0600076D RID: 1901 RVA: 0x0001DDB0 File Offset: 0x0001CDB0
		public static TimeStampResp GetInstance(object o)
		{
			if (o == null || o is TimeStampResp)
			{
				return (TimeStampResp)o;
			}
			if (o is Asn1Sequence)
			{
				return new TimeStampResp((Asn1Sequence)o);
			}
			throw new ArgumentException("Unknown object in 'TimeStampResp' factory: " + Platform.GetTypeName(o));
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x0001DDF8 File Offset: 0x0001CDF8
		private TimeStampResp(Asn1Sequence seq)
		{
			this.pkiStatusInfo = PkiStatusInfo.GetInstance(seq[0]);
			if (seq.Count > 1)
			{
				this.timeStampToken = ContentInfo.GetInstance(seq[1]);
			}
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x0001DE38 File Offset: 0x0001CE38
		public TimeStampResp(PkiStatusInfo pkiStatusInfo, ContentInfo timeStampToken)
		{
			this.pkiStatusInfo = pkiStatusInfo;
			this.timeStampToken = timeStampToken;
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000770 RID: 1904 RVA: 0x0001DE5C File Offset: 0x0001CE5C
		public PkiStatusInfo Status
		{
			get
			{
				return this.pkiStatusInfo;
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000771 RID: 1905 RVA: 0x0001DE70 File Offset: 0x0001CE70
		public ContentInfo TimeStampToken
		{
			get
			{
				return this.timeStampToken;
			}
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x0001DE84 File Offset: 0x0001CE84
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.pkiStatusInfo });
			if (this.timeStampToken != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.timeStampToken });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000555 RID: 1365
		private readonly PkiStatusInfo pkiStatusInfo;

		// Token: 0x04000556 RID: 1366
		private readonly ContentInfo timeStampToken;
	}
}
