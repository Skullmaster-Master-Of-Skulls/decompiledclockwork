using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.Services.Protocols;
using Microsoft.Web.Services3.Mime;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000BA RID: 186
	public sealed class SoapMtomFormatter : ISoapFormatter
	{
		// Token: 0x060005F0 RID: 1520 RVA: 0x000188B0 File Offset: 0x000178B0
		string ISoapFormatter.GetContentType(SoapProtocolVersion soapVersion)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x000188B7 File Offset: 0x000178B7
		bool ISoapFormatter.MatchContentType(string contentType)
		{
			return MtomHelper.IsXopContentType(contentType);
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x000188C0 File Offset: 0x000178C0
		void ISoapFormatter.Serialize(SoapEnvelope envelope, Stream stream)
		{
			string text = MtomHelper.CreateBoundary();
			string contentIdForPart = MtomHelper.GetContentIdForPart(0);
			string contentType = envelope.Context.ContentType;
			string text2 = MtomHelper.CreateMtomContentType(text, contentIdForPart, contentType);
			string text3 = string.Format(CultureInfo.InvariantCulture, "MIME-Version: 1.0\r\n", new object[0]);
			string text4 = string.Format(CultureInfo.InvariantCulture, "Content-Type: {0}\r\n\r\n", new object[] { text2 });
			SoapMtomFormatter.WriteStringToStream(stream, text3, Encoding.UTF8);
			SoapMtomFormatter.WriteStringToStream(stream, text4, Encoding.UTF8);
			this.SerializeMessage(stream, envelope, text, contentIdForPart);
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x0001894C File Offset: 0x0001794C
		private static void WriteStringToStream(Stream s, string data, Encoding enc)
		{
			byte[] bytes = enc.GetBytes(data);
			s.Write(bytes, 0, bytes.Length);
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x0001896C File Offset: 0x0001796C
		SoapEnvelope ISoapFormatter.Deserialize(Stream stream)
		{
			MimeMessageReader mimeMessageReader = new MimeMessageReader(stream);
			HeaderFieldCollection headerFieldCollection = mimeMessageReader.ReadHeaders();
			HeaderField mimeVersion = headerFieldCollection.MimeVersion;
			HeaderField contentType = headerFieldCollection.ContentType;
			if (mimeVersion == null || mimeVersion.GetEncodedValue() != "1.0")
			{
				throw new ApplicationException(SR.GetString("WSE2131"));
			}
			if (contentType == null)
			{
				throw new ApplicationException(SR.GetString("WSE840", new object[] { "content-type" }));
			}
			return this.DeserializeMessage(mimeMessageReader.GetContentStream(), contentType.GetEncodedValue());
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x000189F4 File Offset: 0x000179F4
		public SoapEnvelope DeserializeMessage(Stream stream, string contentType)
		{
			SoapEnvelope soapEnvelope = new SoapEnvelope(SoapProtocolVersion.Default, null, true);
			string text = soapEnvelope.LoadFromXopPackage(contentType, stream);
			soapEnvelope.Context.SetContentType(text);
			soapEnvelope.CompleteLoadFromXopPackage(true);
			return soapEnvelope;
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x00018A27 File Offset: 0x00017A27
		public void SerializeMessage(Stream stream, SoapEnvelope envelope, string mimeBoundary, string startId)
		{
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			envelope.SaveToXopPackage(stream, envelope.Context.ContentType, mimeBoundary, startId);
			stream.Flush();
		}
	}
}
