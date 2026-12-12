using System;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x020000EA RID: 234
	internal class MimeReaderMimePart : MimePart
	{
		// Token: 0x06000764 RID: 1892 RVA: 0x0002025C File Offset: 0x0001F25C
		public MimeReaderMimePart(MimeReader mimeReader)
		{
			HeaderFieldCollection headerFieldCollection = mimeReader.ReadHeaders();
			HeaderField headerField = headerFieldCollection.ContentType;
			if (headerField == null)
			{
				throw new XopDocumentException(SR.GetString("WSE1610", new object[] { "content-type" }));
			}
			this._contentType = headerField.GetEncodedValue();
			headerField = headerFieldCollection.ContentID;
			if (headerField == null)
			{
				throw new XopDocumentException(SR.GetString("WSE1610", new object[] { "content-id" }));
			}
			this._contentId = headerField.GetEncodedValue();
			headerField = headerFieldCollection.ContentTransferEncoding;
			if (headerField != null)
			{
				this._contentTransferEncoding = headerField.GetEncodedValue();
			}
			else
			{
				this._contentTransferEncoding = null;
			}
			this._contents = mimeReader.GetContentStream();
		}
	}
}
