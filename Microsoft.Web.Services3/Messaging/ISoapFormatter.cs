using System;
using System.IO;
using System.Web.Services.Protocols;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x0200009B RID: 155
	public interface ISoapFormatter
	{
		// Token: 0x060004D7 RID: 1239
		string GetContentType(SoapProtocolVersion soapVersion);

		// Token: 0x060004D8 RID: 1240
		bool MatchContentType(string contentType);

		// Token: 0x060004D9 RID: 1241
		void Serialize(SoapEnvelope envelope, Stream stream);

		// Token: 0x060004DA RID: 1242
		SoapEnvelope Deserialize(Stream stream);
	}
}
