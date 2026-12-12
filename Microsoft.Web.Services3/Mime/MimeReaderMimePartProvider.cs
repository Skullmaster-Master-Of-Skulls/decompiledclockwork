using System;
using System.Collections.Generic;
using Microsoft.Web.Services3.Configuration;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x020000EB RID: 235
	internal class MimeReaderMimePartProvider : IMimePartProvider
	{
		// Token: 0x06000765 RID: 1893 RVA: 0x0002030D File Offset: 0x0001F30D
		public MimeReaderMimePartProvider(MimeReader mimeReader, string startId)
		{
			this._mimeReader = mimeReader;
			this._startId = MtomHelper.GetContentIdFromInclude(startId);
			this._exception = null;
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x0002033C File Offset: 0x0001F33C
		public void Close(bool saveUnreadToMemory)
		{
			while (this._mimeReader.ReadNextPart())
			{
				MimePart nextMimePart = this.GetNextMimePart(this._mimeReader, saveUnreadToMemory);
				if (saveUnreadToMemory)
				{
					nextMimePart.SerializeContentsToMemory();
				}
				else
				{
					nextMimePart.Contents.Close();
				}
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000767 RID: 1895 RVA: 0x0002037C File Offset: 0x0001F37C
		internal Exception CachedException
		{
			get
			{
				return this._exception;
			}
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00020384 File Offset: 0x0001F384
		public MimePart GetStartPart()
		{
			if (WebServicesConfiguration.MessagingConfiguration.MtomRequireSoapEnvelopeFirst && this._mimeParts.Count > 1)
			{
				this._exception = new XopDocumentException(SR.GetString("WSE1621"));
				throw this._exception;
			}
			if (this._startPart == null)
			{
				this._startPart = this.GetMimePartForContentId(this._startId);
			}
			if (WebServicesConfiguration.MessagingConfiguration.MtomRequireSoapEnvelopeFirst && this._mimeParts.Count > 1)
			{
				this._exception = new XopDocumentException(SR.GetString("WSE1621"));
				throw this._exception;
			}
			return this._startPart;
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00020420 File Offset: 0x0001F420
		public MimePart GetMimePartForContentId(string cid)
		{
			string text = StringHelper.UnEscapeString(cid);
			if (cid == null)
			{
				if (this._firstPartRead == null)
				{
					if (!this._mimeReader.ReadNextPart())
					{
						throw new XopDocumentException(SR.GetString("WSE1608", new object[] { cid }));
					}
					this._firstPartRead = this.GetNextMimePart(this._mimeReader);
					this._lastPartRead = this._firstPartRead;
				}
				return this._firstPartRead;
			}
			if (this._mimeParts.ContainsKey(text))
			{
				return this._mimeParts[text];
			}
			if (this._lastPartRead != null)
			{
				this._lastPartRead.SerializeContentsToMemory();
				this._lastPartRead = null;
			}
			if (cid == this._startId && WebServicesConfiguration.MessagingConfiguration.MtomRequireSoapEnvelopeFirst && this._mimeParts.Count > 1)
			{
				this._exception = new XopDocumentException(SR.GetString("WSE1621"));
				throw this._exception;
			}
			while (this._mimeReader.ReadNextPart())
			{
				this._lastPartRead = this.GetNextMimePart(this._mimeReader);
				if (StringHelper.UnEscapeString(this._lastPartRead.ContentId) == text)
				{
					return this._lastPartRead;
				}
				if (cid == this._startId && WebServicesConfiguration.MessagingConfiguration.MtomRequireSoapEnvelopeFirst)
				{
					this._exception = new XopDocumentException(SR.GetString("WSE1621"));
					throw this._exception;
				}
				this._lastPartRead.SerializeContentsToMemory();
				this._lastPartRead = null;
			}
			throw new XopDocumentException(SR.GetString("WSE1608", new object[] { cid }));
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x000205B4 File Offset: 0x0001F5B4
		private MimePart GetNextMimePart(MimeReader reader, bool throwIfExceedLimit)
		{
			MimePart mimePart = new MimeReaderMimePart(reader);
			this._mimeParts.Add(StringHelper.UnEscapeString(mimePart.ContentId), mimePart);
			if (throwIfExceedLimit && this._mimeParts.Count > WebServicesConfiguration.MessagingConfiguration.MtomMaxMimeParts)
			{
				this._exception = new XopDocumentException(SR.GetString("WSE1622", new object[] { WebServicesConfiguration.MessagingConfiguration.MtomMaxMimeParts }));
				throw this._exception;
			}
			return mimePart;
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x00020630 File Offset: 0x0001F630
		private MimePart GetNextMimePart(MimeReader reader)
		{
			return this.GetNextMimePart(reader, true);
		}

		// Token: 0x040005D3 RID: 1491
		private MimeReader _mimeReader;

		// Token: 0x040005D4 RID: 1492
		private Dictionary<string, MimePart> _mimeParts = new Dictionary<string, MimePart>();

		// Token: 0x040005D5 RID: 1493
		private MimePart _firstPartRead;

		// Token: 0x040005D6 RID: 1494
		private MimePart _lastPartRead;

		// Token: 0x040005D7 RID: 1495
		private MimePart _startPart;

		// Token: 0x040005D8 RID: 1496
		private string _startId;

		// Token: 0x040005D9 RID: 1497
		private Exception _exception;
	}
}
