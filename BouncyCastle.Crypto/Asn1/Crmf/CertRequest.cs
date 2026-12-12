using System;

namespace Org.BouncyCastle.Asn1.Crmf
{
	// Token: 0x02000069 RID: 105
	public class CertRequest : Asn1Encodable
	{
		// Token: 0x060002D7 RID: 727 RVA: 0x0000BA2C File Offset: 0x0000AA2C
		private CertRequest(Asn1Sequence seq)
		{
			this.certReqId = DerInteger.GetInstance(seq[0]);
			this.certTemplate = CertTemplate.GetInstance(seq[1]);
			if (seq.Count > 2)
			{
				this.controls = Controls.GetInstance(seq[2]);
			}
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0000BA80 File Offset: 0x0000AA80
		public static CertRequest GetInstance(object obj)
		{
			if (obj is CertRequest)
			{
				return (CertRequest)obj;
			}
			if (obj != null)
			{
				return new CertRequest(Asn1Sequence.GetInstance(obj));
			}
			return null;
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0000BAAC File Offset: 0x0000AAAC
		public CertRequest(int certReqId, CertTemplate certTemplate, Controls controls)
			: this(new DerInteger(certReqId), certTemplate, controls)
		{
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0000BAC8 File Offset: 0x0000AAC8
		public CertRequest(DerInteger certReqId, CertTemplate certTemplate, Controls controls)
		{
			this.certReqId = certReqId;
			this.certTemplate = certTemplate;
			this.controls = controls;
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060002DB RID: 731 RVA: 0x0000BAF0 File Offset: 0x0000AAF0
		public virtual DerInteger CertReqID
		{
			get
			{
				return this.certReqId;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060002DC RID: 732 RVA: 0x0000BB04 File Offset: 0x0000AB04
		public virtual CertTemplate CertTemplate
		{
			get
			{
				return this.certTemplate;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060002DD RID: 733 RVA: 0x0000BB18 File Offset: 0x0000AB18
		public virtual Controls Controls
		{
			get
			{
				return this.controls;
			}
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0000BB2C File Offset: 0x0000AB2C
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.certReqId, this.certTemplate });
			asn1EncodableVector.AddOptional(new Asn1Encodable[] { this.controls });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000190 RID: 400
		private readonly DerInteger certReqId;

		// Token: 0x04000191 RID: 401
		private readonly CertTemplate certTemplate;

		// Token: 0x04000192 RID: 402
		private readonly Controls controls;
	}
}
