using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x0200000F RID: 15
	public class CertResponse : Asn1Encodable
	{
		// Token: 0x0600003C RID: 60 RVA: 0x00002D18 File Offset: 0x00001D18
		private CertResponse(Asn1Sequence seq)
		{
			this.certReqId = DerInteger.GetInstance(seq[0]);
			this.status = PkiStatusInfo.GetInstance(seq[1]);
			if (seq.Count >= 3)
			{
				if (seq.Count == 3)
				{
					Asn1Encodable asn1Encodable = seq[2];
					if (asn1Encodable is Asn1OctetString)
					{
						this.rspInfo = Asn1OctetString.GetInstance(asn1Encodable);
						return;
					}
					this.certifiedKeyPair = CertifiedKeyPair.GetInstance(asn1Encodable);
					return;
				}
				else
				{
					this.certifiedKeyPair = CertifiedKeyPair.GetInstance(seq[2]);
					this.rspInfo = Asn1OctetString.GetInstance(seq[3]);
				}
			}
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002DB0 File Offset: 0x00001DB0
		public static CertResponse GetInstance(object obj)
		{
			if (obj is CertResponse)
			{
				return (CertResponse)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new CertResponse((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002DFC File Offset: 0x00001DFC
		public CertResponse(DerInteger certReqId, PkiStatusInfo status)
			: this(certReqId, status, null, null)
		{
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002E14 File Offset: 0x00001E14
		public CertResponse(DerInteger certReqId, PkiStatusInfo status, CertifiedKeyPair certifiedKeyPair, Asn1OctetString rspInfo)
		{
			if (certReqId == null)
			{
				throw new ArgumentNullException("certReqId");
			}
			if (status == null)
			{
				throw new ArgumentNullException("status");
			}
			this.certReqId = certReqId;
			this.status = status;
			this.certifiedKeyPair = certifiedKeyPair;
			this.rspInfo = rspInfo;
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002E60 File Offset: 0x00001E60
		public virtual DerInteger CertReqID
		{
			get
			{
				return this.certReqId;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00002E74 File Offset: 0x00001E74
		public virtual PkiStatusInfo Status
		{
			get
			{
				return this.status;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002E88 File Offset: 0x00001E88
		public virtual CertifiedKeyPair CertifiedKeyPair
		{
			get
			{
				return this.certifiedKeyPair;
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002E9C File Offset: 0x00001E9C
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.certReqId, this.status });
			asn1EncodableVector.AddOptional(new Asn1Encodable[] { this.certifiedKeyPair, this.rspInfo });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000025 RID: 37
		private readonly DerInteger certReqId;

		// Token: 0x04000026 RID: 38
		private readonly PkiStatusInfo status;

		// Token: 0x04000027 RID: 39
		private readonly CertifiedKeyPair certifiedKeyPair;

		// Token: 0x04000028 RID: 40
		private readonly Asn1OctetString rspInfo;
	}
}
