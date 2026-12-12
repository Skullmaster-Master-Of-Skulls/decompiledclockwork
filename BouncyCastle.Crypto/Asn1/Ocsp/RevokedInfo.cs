using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Ocsp
{
	// Token: 0x020000D5 RID: 213
	public class RevokedInfo : Asn1Encodable
	{
		// Token: 0x06000582 RID: 1410 RVA: 0x00016414 File Offset: 0x00015414
		public static RevokedInfo GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return RevokedInfo.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x00016430 File Offset: 0x00015430
		public static RevokedInfo GetInstance(object obj)
		{
			if (obj == null || obj is RevokedInfo)
			{
				return (RevokedInfo)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new RevokedInfo((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00016480 File Offset: 0x00015480
		public RevokedInfo(DerGeneralizedTime revocationTime)
			: this(revocationTime, null)
		{
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x00016498 File Offset: 0x00015498
		public RevokedInfo(DerGeneralizedTime revocationTime, CrlReason revocationReason)
		{
			if (revocationTime == null)
			{
				throw new ArgumentNullException("revocationTime");
			}
			this.revocationTime = revocationTime;
			this.revocationReason = revocationReason;
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x000164C8 File Offset: 0x000154C8
		private RevokedInfo(Asn1Sequence seq)
		{
			this.revocationTime = (DerGeneralizedTime)seq[0];
			if (seq.Count > 1)
			{
				this.revocationReason = new CrlReason(DerEnumerated.GetInstance((Asn1TaggedObject)seq[1], true));
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x00016514 File Offset: 0x00015514
		public DerGeneralizedTime RevocationTime
		{
			get
			{
				return this.revocationTime;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000588 RID: 1416 RVA: 0x00016528 File Offset: 0x00015528
		public CrlReason RevocationReason
		{
			get
			{
				return this.revocationReason;
			}
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x0001653C File Offset: 0x0001553C
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.revocationTime });
			if (this.revocationReason != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 0, this.revocationReason)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000389 RID: 905
		private readonly DerGeneralizedTime revocationTime;

		// Token: 0x0400038A RID: 906
		private readonly CrlReason revocationReason;
	}
}
