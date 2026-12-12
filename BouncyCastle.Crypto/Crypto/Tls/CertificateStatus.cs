using System;
using System.IO;
using Org.BouncyCastle.Asn1.Ocsp;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000426 RID: 1062
	public class CertificateStatus
	{
		// Token: 0x06001C91 RID: 7313 RVA: 0x00098338 File Offset: 0x00097338
		public CertificateStatus(byte statusType, object response)
		{
			if (!CertificateStatus.IsCorrectType(statusType, response))
			{
				throw new ArgumentException("not an instance of the correct type", "response");
			}
			this.mStatusType = statusType;
			this.mResponse = response;
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06001C92 RID: 7314 RVA: 0x00098374 File Offset: 0x00097374
		public virtual byte StatusType
		{
			get
			{
				return this.mStatusType;
			}
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06001C93 RID: 7315 RVA: 0x00098388 File Offset: 0x00097388
		public virtual object Response
		{
			get
			{
				return this.mResponse;
			}
		}

		// Token: 0x06001C94 RID: 7316 RVA: 0x0009839C File Offset: 0x0009739C
		public virtual OcspResponse GetOcspResponse()
		{
			if (!CertificateStatus.IsCorrectType(1, this.mResponse))
			{
				throw new InvalidOperationException("'response' is not an OcspResponse");
			}
			return (OcspResponse)this.mResponse;
		}

		// Token: 0x06001C95 RID: 7317 RVA: 0x000983D0 File Offset: 0x000973D0
		public virtual void Encode(Stream output)
		{
			TlsUtilities.WriteUint8(this.mStatusType, output);
			byte b = this.mStatusType;
			if (b == 1)
			{
				byte[] encoded = ((OcspResponse)this.mResponse).GetEncoded("DER");
				TlsUtilities.WriteOpaque24(encoded, output);
				return;
			}
			throw new TlsFatalAlert(80);
		}

		// Token: 0x06001C96 RID: 7318 RVA: 0x0009841C File Offset: 0x0009741C
		public static CertificateStatus Parse(Stream input)
		{
			byte b = TlsUtilities.ReadUint8(input);
			byte b2 = b;
			if (b2 == 1)
			{
				byte[] array = TlsUtilities.ReadOpaque24(input);
				object instance = OcspResponse.GetInstance(TlsUtilities.ReadDerObject(array));
				return new CertificateStatus(b, instance);
			}
			throw new TlsFatalAlert(50);
		}

		// Token: 0x06001C97 RID: 7319 RVA: 0x0009845C File Offset: 0x0009745C
		protected static bool IsCorrectType(byte statusType, object response)
		{
			if (statusType == 1)
			{
				return response is OcspResponse;
			}
			throw new ArgumentException("unsupported value", "statusType");
		}

		// Token: 0x04001128 RID: 4392
		protected readonly byte mStatusType;

		// Token: 0x04001129 RID: 4393
		protected readonly object mResponse;
	}
}
