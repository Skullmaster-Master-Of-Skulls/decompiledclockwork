using System;
using System.IO;
using System.Web.Services.Protocols;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Messaging.Framing;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000AD RID: 173
	public sealed class SoapFramingFormatter : ISoapFormatter
	{
		// Token: 0x06000569 RID: 1385 RVA: 0x000160B4 File Offset: 0x000150B4
		string ISoapFormatter.GetContentType(SoapProtocolVersion soapVersion)
		{
			return "application/framing";
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x000160BB File Offset: 0x000150BB
		bool ISoapFormatter.MatchContentType(string contentType)
		{
			return ContentType.MatchesBase(contentType, "application/framing");
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x000160C8 File Offset: 0x000150C8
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
			FramingWriter framingWriter = new FramingWriter(stream);
			int num = -1;
			FramingRecord framingRecord = framingWriter.NewRecord("urn:uuid:" + Guid.NewGuid().ToString(), envelope.CurrentSoap.NamespaceURI, FramingTypeFormat.AbsoluteUri, num);
			envelope.Save(framingRecord.BodyStream);
			if (framingWriter != null)
			{
				framingWriter.Close();
			}
			stream.Flush();
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x00016148 File Offset: 0x00015148
		SoapEnvelope ISoapFormatter.Deserialize(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			FramingReader framingReader = new FramingReader(stream, WebServicesConfiguration.MessagingConfiguration.MaxMessageLengthInBytes);
			FramingRecord framingRecord = framingReader.ReadRecord();
			if (framingRecord.TypeFormat != FramingTypeFormat.AbsoluteUri)
			{
				throw new FramingFormatException(SR.GetString("WSE313"));
			}
			if (!SoapHelper.IsSoapNamespace(framingRecord.Type))
			{
				throw new FramingFormatException(SR.GetString("WSE331", new object[]
				{
					SoapHelper.Soap11.NamespaceURI,
					SoapHelper.Soap12.NamespaceURI,
					framingRecord.Type
				}));
			}
			SoapEnvelope soapEnvelope = new SoapEnvelope();
			soapEnvelope.Load(framingRecord.BodyStream);
			framingRecord.Close();
			framingReader.Close();
			return soapEnvelope;
		}
	}
}
