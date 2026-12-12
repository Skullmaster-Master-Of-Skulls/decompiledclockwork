using System;
using System.IO;
using System.Web.Services.Protocols;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000BB RID: 187
	public sealed class SoapPlainFormatter : ISoapFormatter
	{
		// Token: 0x060005F8 RID: 1528 RVA: 0x00018A68 File Offset: 0x00017A68
		string ISoapFormatter.GetContentType(SoapProtocolVersion soapVersion)
		{
			return SoapHelper.GetContentType(soapVersion);
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x00018A70 File Offset: 0x00017A70
		bool ISoapFormatter.MatchContentType(string contentType)
		{
			return SoapHelper.IsSoapContentType(contentType);
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x00018A78 File Offset: 0x00017A78
		void ISoapFormatter.Serialize(SoapEnvelope envelope, Stream stream)
		{
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			envelope.Save(stream);
			stream.Flush();
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x00018AA4 File Offset: 0x00017AA4
		SoapEnvelope ISoapFormatter.Deserialize(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			SoapEnvelope soapEnvelope = new SoapEnvelope();
			soapEnvelope.Load(stream);
			return soapEnvelope;
		}
	}
}
