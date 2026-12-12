using System;

namespace Org.BouncyCastle.Asn1.Crmf
{
	// Token: 0x02000068 RID: 104
	public class CertReqMsg : Asn1Encodable
	{
		// Token: 0x060002D0 RID: 720 RVA: 0x0000B898 File Offset: 0x0000A898
		private CertReqMsg(Asn1Sequence seq)
		{
			this.certReq = CertRequest.GetInstance(seq[0]);
			for (int i = 1; i < seq.Count; i++)
			{
				object obj = seq[i];
				if (obj is Asn1TaggedObject || obj is ProofOfPossession)
				{
					this.popo = ProofOfPossession.GetInstance(obj);
				}
				else
				{
					this.regInfo = Asn1Sequence.GetInstance(obj);
				}
			}
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000B900 File Offset: 0x0000A900
		public static CertReqMsg GetInstance(object obj)
		{
			if (obj is CertReqMsg)
			{
				return (CertReqMsg)obj;
			}
			if (obj != null)
			{
				return new CertReqMsg(Asn1Sequence.GetInstance(obj));
			}
			return null;
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000B92C File Offset: 0x0000A92C
		public CertReqMsg(CertRequest certReq, ProofOfPossession popo, AttributeTypeAndValue[] regInfo)
		{
			if (certReq == null)
			{
				throw new ArgumentNullException("certReq");
			}
			this.certReq = certReq;
			this.popo = popo;
			if (regInfo != null)
			{
				this.regInfo = new DerSequence(regInfo);
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x0000B96C File Offset: 0x0000A96C
		public virtual CertRequest CertReq
		{
			get
			{
				return this.certReq;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060002D4 RID: 724 RVA: 0x0000B980 File Offset: 0x0000A980
		public virtual ProofOfPossession Popo
		{
			get
			{
				return this.popo;
			}
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0000B994 File Offset: 0x0000A994
		public virtual AttributeTypeAndValue[] GetRegInfo()
		{
			if (this.regInfo == null)
			{
				return null;
			}
			AttributeTypeAndValue[] array = new AttributeTypeAndValue[this.regInfo.Count];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = AttributeTypeAndValue.GetInstance(this.regInfo[num]);
			}
			return array;
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0000B9E0 File Offset: 0x0000A9E0
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.certReq });
			asn1EncodableVector.AddOptional(new Asn1Encodable[] { this.popo, this.regInfo });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0400018D RID: 397
		private readonly CertRequest certReq;

		// Token: 0x0400018E RID: 398
		private readonly ProofOfPossession popo;

		// Token: 0x0400018F RID: 399
		private readonly Asn1Sequence regInfo;
	}
}
