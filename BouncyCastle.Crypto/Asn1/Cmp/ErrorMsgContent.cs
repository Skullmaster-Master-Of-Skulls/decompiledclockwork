using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x02000015 RID: 21
	public class ErrorMsgContent : Asn1Encodable
	{
		// Token: 0x0600005D RID: 93 RVA: 0x0000352C File Offset: 0x0000252C
		private ErrorMsgContent(Asn1Sequence seq)
		{
			this.pkiStatusInfo = PkiStatusInfo.GetInstance(seq[0]);
			for (int i = 1; i < seq.Count; i++)
			{
				Asn1Encodable asn1Encodable = seq[i];
				if (asn1Encodable is DerInteger)
				{
					this.errorCode = DerInteger.GetInstance(asn1Encodable);
				}
				else
				{
					this.errorDetails = PkiFreeText.GetInstance(asn1Encodable);
				}
			}
		}

		// Token: 0x0600005E RID: 94 RVA: 0x0000358C File Offset: 0x0000258C
		public static ErrorMsgContent GetInstance(object obj)
		{
			if (obj is ErrorMsgContent)
			{
				return (ErrorMsgContent)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new ErrorMsgContent((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x0600005F RID: 95 RVA: 0x000035D8 File Offset: 0x000025D8
		public ErrorMsgContent(PkiStatusInfo pkiStatusInfo)
			: this(pkiStatusInfo, null, null)
		{
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000035F0 File Offset: 0x000025F0
		public ErrorMsgContent(PkiStatusInfo pkiStatusInfo, DerInteger errorCode, PkiFreeText errorDetails)
		{
			if (pkiStatusInfo == null)
			{
				throw new ArgumentNullException("pkiStatusInfo");
			}
			this.pkiStatusInfo = pkiStatusInfo;
			this.errorCode = errorCode;
			this.errorDetails = errorDetails;
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00003628 File Offset: 0x00002628
		public virtual PkiStatusInfo PkiStatusInfo
		{
			get
			{
				return this.pkiStatusInfo;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000062 RID: 98 RVA: 0x0000363C File Offset: 0x0000263C
		public virtual DerInteger ErrorCode
		{
			get
			{
				return this.errorCode;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00003650 File Offset: 0x00002650
		public virtual PkiFreeText ErrorDetails
		{
			get
			{
				return this.errorDetails;
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00003664 File Offset: 0x00002664
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.pkiStatusInfo });
			asn1EncodableVector.AddOptional(new Asn1Encodable[] { this.errorCode, this.errorDetails });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0400004C RID: 76
		private readonly PkiStatusInfo pkiStatusInfo;

		// Token: 0x0400004D RID: 77
		private readonly DerInteger errorCode;

		// Token: 0x0400004E RID: 78
		private readonly PkiFreeText errorDetails;
	}
}
