using System;
using System.Web.Services.Protocols;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x0200019E RID: 414
	[Serializable]
	public class SecurityFormatException : WseSoapHeaderException
	{
		// Token: 0x06000D22 RID: 3362 RVA: 0x0003B495 File Offset: 0x0003A495
		public SecurityFormatException(string message)
			: base(message, SoapException.ClientFaultCode)
		{
		}

		// Token: 0x06000D23 RID: 3363 RVA: 0x0003B4A3 File Offset: 0x0003A4A3
		public SecurityFormatException(string message, Exception ex)
			: base(message, SoapException.ClientFaultCode, ex)
		{
		}

		// Token: 0x040007E4 RID: 2020
		public static readonly string InvalidKeyGenerationAlgorithm = SR.GetString("WSE549");

		// Token: 0x040007E5 RID: 2021
		public static readonly string EitherGenerationOrOffset = SR.GetString("WSE544");

		// Token: 0x040007E6 RID: 2022
		public static readonly string InvalidSecurityContextToken = SR.GetString("WSE546");

		// Token: 0x040007E7 RID: 2023
		public static readonly string InvalidNonce = SR.GetString("WSE548");

		// Token: 0x040007E8 RID: 2024
		public static readonly string InvalidCreated = SR.GetString("WSE547");

		// Token: 0x040007E9 RID: 2025
		public static readonly string InvalidSecurityTokenReferenceInTransform = SR.GetString("WSE508");
	}
}
