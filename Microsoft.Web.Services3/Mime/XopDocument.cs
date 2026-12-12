using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.Web.Services3.Utilities;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x02000046 RID: 70
	public class XopDocument : XmlDocument
	{
		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000264 RID: 612 RVA: 0x00009AEB File Offset: 0x00008AEB
		// (set) Token: 0x06000265 RID: 613 RVA: 0x00009AF3 File Offset: 0x00008AF3
		internal bool AllowXopIncludeCreation
		{
			get
			{
				return this._allowXopIncludeCreation;
			}
			set
			{
				this._allowXopIncludeCreation = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000266 RID: 614 RVA: 0x00009AFC File Offset: 0x00008AFC
		// (set) Token: 0x06000267 RID: 615 RVA: 0x00009B04 File Offset: 0x00008B04
		internal IMimePartProvider MimePartProvider
		{
			get
			{
				return this._mimePartProvider;
			}
			set
			{
				this._mimePartProvider = value;
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00009B0D File Offset: 0x00008B0D
		private void ClearMimePartState()
		{
			this._mimePartProvider = null;
			this._startPartContents = null;
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00009B1D File Offset: 0x00008B1D
		private void ClearXopState()
		{
			this._xopIncludes = null;
			this._startPartContents = null;
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00009B2D File Offset: 0x00008B2D
		public void CompleteLoadFromXopPackage(bool saveUnreadToMemory)
		{
			if (this._mimePartProvider != null)
			{
				this._mimePartProvider.Close(saveUnreadToMemory);
			}
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00009B43 File Offset: 0x00008B43
		public void CompleteLoadFromXopPackage()
		{
			this.CompleteLoadFromXopPackage(false);
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00009B4C File Offset: 0x00008B4C
		public virtual string LoadFromXopPackage(string contentType, Stream stream)
		{
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this.ClearMimePartState();
			this.ClearXopState();
			XopMimeContentType xopMimeContentType = new XopMimeContentType(contentType);
			MimeReader mimeReader = new MimeReader(stream, xopMimeContentType.Boundary);
			this.MimePartProvider = new MimeReaderMimePartProvider(mimeReader, xopMimeContentType.StartId);
			return this.LoadStartPart(this.MimePartProvider.GetStartPart());
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00009BB8 File Offset: 0x00008BB8
		public virtual void SaveToXopPackage(Stream stream, string infosetContentType, string boundary, string startId)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			XopPackageWriter xopPackageWriter = new XopPackageWriter(stream, this.Encoding, startId, infosetContentType, boundary);
			if (base.DocumentElement.GetAttributeNode("xop", "http://www.w3.org/2000/xmlns/") == null)
			{
				xopPackageWriter.WriteXopDecl = true;
			}
			this.Save(xopPackageWriter);
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00009C09 File Offset: 0x00008C09
		public virtual XmlReader GetDocumentReader()
		{
			return new XopDocumentReader(this);
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00009C11 File Offset: 0x00008C11
		public virtual XmlWriter GetDocumentWriter()
		{
			return this.GetWriterForNode(this);
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00009C1A File Offset: 0x00008C1A
		protected virtual XmlReader GetReaderForNode(XmlNode node)
		{
			return new XopDocumentReader(node);
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00009C24 File Offset: 0x00008C24
		protected virtual XmlWriter GetWriterForNode(XmlNode node)
		{
			this.ClearXopState();
			XopDocumentWriter xopDocumentWriter = new XopDocumentWriter(this, node);
			xopDocumentWriter.OnClosed += this.OnDocumentWriterClosed;
			return xopDocumentWriter;
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00009C54 File Offset: 0x00008C54
		public override XmlElement CreateElement(string prefix, string localName, string namespaceURI)
		{
			XmlElement xmlElement = base.CreateElement(prefix, localName, namespaceURI);
			if (localName == "Include" && namespaceURI == "http://www.w3.org/2004/08/xop/include")
			{
				if (!this.AllowXopIncludeCreation)
				{
					throw new XopDocumentException(SR.GetString("WSE1604", new object[] { "Include", "http://www.w3.org/2004/08/xop/include" }));
				}
				if (this._xopIncludes == null)
				{
					this._xopIncludes = new List<XmlElement>();
				}
				this._xopIncludes.Add(xmlElement);
			}
			return xmlElement;
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00009CD7 File Offset: 0x00008CD7
		public override XmlText CreateTextNode(string text)
		{
			return new XopContentsNode(text, this);
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00009CE0 File Offset: 0x00008CE0
		public virtual XopContentsNode CreateBinaryNode(byte[] bytes)
		{
			return new XopContentsNode(bytes, this);
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00009CE9 File Offset: 0x00008CE9
		public virtual XopContentsNode CreateBinaryNode(Stream stream)
		{
			return new XopContentsNode(stream, this);
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000276 RID: 630 RVA: 0x00009CF2 File Offset: 0x00008CF2
		// (set) Token: 0x06000277 RID: 631 RVA: 0x00009D09 File Offset: 0x00008D09
		public Encoding Encoding
		{
			get
			{
				if (this._encoding == null)
				{
					return new UTF8Encoding(false);
				}
				return this._encoding;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Encoding");
				}
				this._encoding = value;
				if (this._encoding is UTF8Encoding)
				{
					this._encoding = new UTF8Encoding(false);
				}
			}
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00009D3C File Offset: 0x00008D3C
		private string LoadStartPart(MimePart startPart)
		{
			string contentType = startPart.ContentType;
			ContentTypeParser contentTypeParser = new ContentTypeParser(contentType);
			if (contentTypeParser.Base != "application/xop+xml")
			{
				throw new XopDocumentException(SR.GetString("WSE1602", new object[] { contentType }));
			}
			if (!contentTypeParser.Parameters.ContainsKey("type"))
			{
				throw new XopDocumentException(SR.GetString("WSE1603", new object[] { contentType }));
			}
			string text = contentTypeParser.Parameters["type"];
			if (contentTypeParser.Parameters.ContainsKey("charset"))
			{
				this.Encoding = XopDocument.GetEncodingForCharSet(contentTypeParser.Parameters["charset"]);
			}
			this.VerifyStartPart(startPart);
			Stream stream = ((this._startPartContents != null) ? this._startPartContents : startPart.Contents);
			using (StreamReader streamReader = new StreamReader(stream, this.Encoding))
			{
				XmlTextReader xmlTextReader = new XmlTextReader(streamReader);
				xmlTextReader.ProhibitDtd = true;
				try
				{
					this.AllowXopIncludeCreation = true;
					this.Load(xmlTextReader);
				}
				finally
				{
					this.AllowXopIncludeCreation = false;
				}
			}
			this.ReplaceXopIncludeElements();
			return text;
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00009E80 File Offset: 0x00008E80
		private static Encoding GetEncodingForCharSet(string charset)
		{
			Encoding encoding;
			try
			{
				encoding = Encoding.GetEncoding(charset);
			}
			catch (NotSupportedException)
			{
				throw new XopDocumentException(SR.GetString("WSE1607", new object[] { charset }));
			}
			return encoding;
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00009EC4 File Offset: 0x00008EC4
		internal Stream GetStreamForContentId(string cid)
		{
			MimePart mimePartForContentId = this.MimePartProvider.GetMimePartForContentId(cid);
			this.VerifyExtractedPart(mimePartForContentId);
			if (mimePartForContentId != null)
			{
				return mimePartForContentId.Contents;
			}
			return null;
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00009EF0 File Offset: 0x00008EF0
		private void OnDocumentWriterClosed(object source, EventArgs ea)
		{
			XopDocumentWriter xopDocumentWriter = source as XopDocumentWriter;
			xopDocumentWriter.NodeWriter.Close();
			this.SetMimePartProvider(xopDocumentWriter);
			this.ReplaceXopIncludeElements();
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00009F1C File Offset: 0x00008F1C
		private void ReplaceXopIncludeElements()
		{
			if (this._xopIncludes != null)
			{
				List<string> list = new List<string>(this._xopIncludes.Count);
				foreach (XmlElement xmlElement in this._xopIncludes)
				{
					this.VerifyXopInclude(xmlElement);
					string contentIdFromInclude = MtomHelper.GetContentIdFromInclude(xmlElement.Attributes["href"].Value);
					if (list.Contains(contentIdFromInclude))
					{
						throw new XopDocumentException(SR.GetString("WSE1616", new object[] { contentIdFromInclude }));
					}
					list.Add(contentIdFromInclude);
					XmlNode parentNode = xmlElement.ParentNode;
					XopContentsNode xopContentsNode = new XopContentsNode(this, contentIdFromInclude);
					xopContentsNode.HideData = true;
					parentNode.ReplaceChild(xopContentsNode, xmlElement);
					xopContentsNode.HideData = false;
				}
			}
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000A008 File Offset: 0x00009008
		internal void SetEncoding(string contentType, bool throwOnError)
		{
			Encoding encoding = SoapEncodingHelper.GetEncoding(contentType);
			if (this._encoding != null)
			{
				if (encoding != null && this._encoding.EncodingName != encoding.EncodingName && throwOnError)
				{
					throw new WseSoapHeaderException("The message is not a valid SOAP message", SoapException.ClientFaultCode, new Exception(SR.GetString("WSE010")));
				}
			}
			else
			{
				if (encoding == null)
				{
					encoding = Encoding.UTF8;
				}
				this.Encoding = encoding;
			}
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000A071 File Offset: 0x00009071
		private void SetMimePartProvider(IMimePartProvider provider)
		{
			this._mimePartProvider = provider;
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000A07C File Offset: 0x0000907C
		private void VerifyExtractedPart(MimePart part)
		{
			if (part.ContentTransferEncoding == null)
			{
				throw new XopDocumentException(SR.GetString("WSE1610", new object[] { "content-transfer-encoding" }));
			}
			if (string.Compare(part.ContentTransferEncoding.ToLower(CultureInfo.InvariantCulture), "binary", StringComparison.OrdinalIgnoreCase) != 0)
			{
				throw new XopDocumentException(SR.GetString("WSE1614", new object[] { part.ContentTransferEncoding }));
			}
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000A0F0 File Offset: 0x000090F0
		private void VerifyStartPart(MimePart part)
		{
			if (part.ContentTransferEncoding == null)
			{
				throw new XopDocumentException(SR.GetString("WSE1610", new object[] { "content-transfer-encoding" }));
			}
			if (string.Compare(part.ContentTransferEncoding.ToLower(), "binary", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(part.ContentTransferEncoding.ToLower(), "7bit", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(part.ContentTransferEncoding.ToLower(), "8bit", StringComparison.OrdinalIgnoreCase) != 0)
			{
				throw new XopDocumentException(SR.GetString("WSE1619", new object[] { part.ContentTransferEncoding }));
			}
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000A190 File Offset: 0x00009190
		private void VerifyXopInclude(XmlElement xopInclude)
		{
			if (!xopInclude.HasAttribute("href"))
			{
				throw new XopDocumentException(SR.GetString("WSE1605"));
			}
			if (xopInclude.HasAttributes)
			{
				foreach (object obj in xopInclude.Attributes)
				{
					XmlAttribute xmlAttribute = (XmlAttribute)obj;
					if (xmlAttribute.NamespaceURI == "http://www.w3.org/2004/08/xop/include")
					{
						throw new XopDocumentException(SR.GetString("WSE1617"));
					}
				}
			}
			if (xopInclude.HasChildNodes)
			{
				foreach (object obj2 in xopInclude.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj2;
					if (xmlNode.NodeType == XmlNodeType.Element && xmlNode.NamespaceURI == "http://www.w3.org/2004/08/xop/include")
					{
						throw new XopDocumentException(SR.GetString("WSE1618"));
					}
				}
			}
		}

		// Token: 0x040003B6 RID: 950
		private IMimePartProvider _mimePartProvider;

		// Token: 0x040003B7 RID: 951
		private MemoryStream _startPartContents;

		// Token: 0x040003B8 RID: 952
		private List<XmlElement> _xopIncludes;

		// Token: 0x040003B9 RID: 953
		private bool _allowXopIncludeCreation;

		// Token: 0x040003BA RID: 954
		private Encoding _encoding;
	}
}
