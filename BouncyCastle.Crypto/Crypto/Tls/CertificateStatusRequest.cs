using System;
using System.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000427 RID: 1063
	public class CertificateStatusRequest
	{
		// Token: 0x06001C98 RID: 7320 RVA: 0x00098488 File Offset: 0x00097488
		public CertificateStatusRequest(byte statusType, object request)
		{
			if (!CertificateStatusRequest.IsCorrectType(statusType, request))
			{
				throw new ArgumentException("not an instance of the correct type", "request");
			}
			this.mStatusType = statusType;
			this.mRequest = request;
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06001C99 RID: 7321 RVA: 0x000984C4 File Offset: 0x000974C4
		public virtual byte StatusType
		{
			get
			{
				return this.mStatusType;
			}
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06001C9A RID: 7322 RVA: 0x000984D8 File Offset: 0x000974D8
		public virtual object Request
		{
			get
			{
				return this.mRequest;
			}
		}

		// Token: 0x06001C9B RID: 7323 RVA: 0x000984EC File Offset: 0x000974EC
		public virtual OcspStatusRequest GetOcspStatusRequest()
		{
			if (!CertificateStatusRequest.IsCorrectType(1, this.mRequest))
			{
				throw new InvalidOperationException("'request' is not an OCSPStatusRequest");
			}
			return (OcspStatusRequest)this.mRequest;
		}

		// Token: 0x06001C9C RID: 7324 RVA: 0x00098520 File Offset: 0x00097520
		public virtual void Encode(Stream output)
		{
			TlsUtilities.WriteUint8(this.mStatusType, output);
			byte b = this.mStatusType;
			if (b == 1)
			{
				((OcspStatusRequest)this.mRequest).Encode(output);
				return;
			}
			throw new TlsFatalAlert(80);
		}

		// Token: 0x06001C9D RID: 7325 RVA: 0x00098560 File Offset: 0x00097560
		public static CertificateStatusRequest Parse(Stream input)
		{
			byte b = TlsUtilities.ReadUint8(input);
			byte b2 = b;
			if (b2 == 1)
			{
				object obj = OcspStatusRequest.Parse(input);
				return new CertificateStatusRequest(b, obj);
			}
			throw new TlsFatalAlert(50);
		}

		// Token: 0x06001C9E RID: 7326 RVA: 0x00098594 File Offset: 0x00097594
		protected static bool IsCorrectType(byte statusType, object request)
		{
			if (statusType == 1)
			{
				return request is OcspStatusRequest;
			}
			throw new ArgumentException("unsupported value", "statusType");
		}

		// Token: 0x0400112A RID: 4394
		protected readonly byte mStatusType;

		// Token: 0x0400112B RID: 4395
		protected readonly object mRequest;
	}
}
