using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x0200002B RID: 43
	public class PollRepContent : Asn1Encodable
	{
		// Token: 0x0600010A RID: 266 RVA: 0x000056D8 File Offset: 0x000046D8
		private PollRepContent(Asn1Sequence seq)
		{
			this.certReqId = DerInteger.GetInstance(seq[0]);
			this.checkAfter = DerInteger.GetInstance(seq[1]);
			if (seq.Count > 2)
			{
				this.reason = PkiFreeText.GetInstance(seq[2]);
			}
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000572C File Offset: 0x0000472C
		public static PollRepContent GetInstance(object obj)
		{
			if (obj is PollRepContent)
			{
				return (PollRepContent)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new PollRepContent((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600010C RID: 268 RVA: 0x00005778 File Offset: 0x00004778
		public virtual DerInteger CertReqID
		{
			get
			{
				return this.certReqId;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600010D RID: 269 RVA: 0x0000578C File Offset: 0x0000478C
		public virtual DerInteger CheckAfter
		{
			get
			{
				return this.checkAfter;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600010E RID: 270 RVA: 0x000057A0 File Offset: 0x000047A0
		public virtual PkiFreeText Reason
		{
			get
			{
				return this.reason;
			}
		}

		// Token: 0x0600010F RID: 271 RVA: 0x000057B4 File Offset: 0x000047B4
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.certReqId, this.checkAfter });
			asn1EncodableVector.AddOptional(new Asn1Encodable[] { this.reason });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x040000CD RID: 205
		private readonly DerInteger certReqId;

		// Token: 0x040000CE RID: 206
		private readonly DerInteger checkAfter;

		// Token: 0x040000CF RID: 207
		private readonly PkiFreeText reason;
	}
}
