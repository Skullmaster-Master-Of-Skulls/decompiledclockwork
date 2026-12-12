using System;
using System.IO;
using System.Web.Services.Protocols;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Messaging.Framing;
using Microsoft.Web.Services3.Mime;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000B9 RID: 185
	internal sealed class SoapMtomFormatterWithFraming : ISoapFormatter
	{
		// Token: 0x060005EB RID: 1515 RVA: 0x00018741 File Offset: 0x00017741
		string ISoapFormatter.GetContentType(SoapProtocolVersion soapVersion)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x00018748 File Offset: 0x00017748
		bool ISoapFormatter.MatchContentType(string contentType)
		{
			return MtomHelper.IsXopContentType(contentType);
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x00018750 File Offset: 0x00017750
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
			ISoapFormatter soapFormatter = new SoapMtomFormatter();
			soapFormatter.Serialize(envelope, framingRecord.BodyStream);
			if (framingWriter != null)
			{
				framingWriter.Close();
			}
			stream.Flush();
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x000187D8 File Offset: 0x000177D8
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
			SoapEnvelope soapEnvelope;
			try
			{
				ISoapFormatter soapFormatter = new SoapMtomFormatter();
				soapEnvelope = soapFormatter.Deserialize(framingRecord.BodyStream);
			}
			finally
			{
				framingRecord.Close();
				framingReader.Close();
			}
			return soapEnvelope;
		}
	}
}
