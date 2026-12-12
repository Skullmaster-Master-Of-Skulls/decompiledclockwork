using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Ocsp;

namespace Org.BouncyCastle.Ocsp
{
	// Token: 0x0200057A RID: 1402
	public class OCSPRespGenerator
	{
		// Token: 0x06002BF8 RID: 11256 RVA: 0x000E727C File Offset: 0x000E627C
		public OcspResp Generate(int status, object response)
		{
			if (response == null)
			{
				return new OcspResp(new OcspResponse(new OcspResponseStatus(status), null));
			}
			if (response is BasicOcspResp)
			{
				BasicOcspResp basicOcspResp = (BasicOcspResp)response;
				Asn1OctetString asn1OctetString;
				try
				{
					asn1OctetString = new DerOctetString(basicOcspResp.GetEncoded());
				}
				catch (Exception ex)
				{
					throw new OcspException("can't encode object.", ex);
				}
				ResponseBytes responseBytes = new ResponseBytes(OcspObjectIdentifiers.PkixOcspBasic, asn1OctetString);
				return new OcspResp(new OcspResponse(new OcspResponseStatus(status), responseBytes));
			}
			throw new OcspException("unknown response object");
		}

		// Token: 0x0400160E RID: 5646
		public const int Successful = 0;

		// Token: 0x0400160F RID: 5647
		public const int MalformedRequest = 1;

		// Token: 0x04001610 RID: 5648
		public const int InternalError = 2;

		// Token: 0x04001611 RID: 5649
		public const int TryLater = 3;

		// Token: 0x04001612 RID: 5650
		public const int SigRequired = 5;

		// Token: 0x04001613 RID: 5651
		public const int Unauthorized = 6;
	}
}
