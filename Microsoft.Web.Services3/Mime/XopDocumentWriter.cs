using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x02000100 RID: 256
	internal class XopDocumentWriter : XmlWrappingWriter, IMimePartProvider, IStreamXmlWriter
	{
		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000864 RID: 2148 RVA: 0x00023D4B File Offset: 0x00022D4B
		public XmlWriter NodeWriter
		{
			get
			{
				return base.Writer;
			}
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x00023D53 File Offset: 0x00022D53
		private static bool ShouldIgnoreDocOps(XopDocument doc, XmlNode node)
		{
			return node != doc;
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x00023D5C File Offset: 0x00022D5C
		public XopDocumentWriter(XopDocument doc, XmlNode node)
			: base(node.CreateNavigator().AppendChild(), XopDocumentWriter.ShouldIgnoreDocOps(doc, node), true)
		{
			this._doc = doc;
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x00023D89 File Offset: 0x00022D89
		public override void Close()
		{
			this.Finish();
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x00023D94 File Offset: 0x00022D94
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (count > buffer.Length - index)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this._userStream != null)
			{
				throw new XopDocumentException(SR.GetString("WSE1606"));
			}
			if (this._currentMemoryStream == null)
			{
				this._currentMemoryStream = new MemoryStream();
			}
			this._currentMemoryStream.Write(buffer, index, count);
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x00023E1C File Offset: 0x00022E1C
		public void WriteStream(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (this._currentMemoryStream != null)
			{
				throw new XopDocumentException(SR.GetString("WSE1606"));
			}
			if (this._userStream != null)
			{
				throw new XopDocumentException(SR.GetString("WSE1615"));
			}
			this._userStream = stream;
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x00023E6E File Offset: 0x00022E6E
		public override void WriteFullEndElement()
		{
			this.WriteXopIncludes();
			base.WriteFullEndElement();
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x00023E7C File Offset: 0x00022E7C
		public override void WriteEndElement()
		{
			this.WriteXopIncludes();
			base.WriteEndElement();
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x00023E8C File Offset: 0x00022E8C
		private void WriteXopIncludes()
		{
			if (this._currentMemoryStream != null || this._userStream != null)
			{
				Stream stream;
				if (this._currentMemoryStream != null)
				{
					this._currentMemoryStream.Position = 0L;
					stream = this._currentMemoryStream;
				}
				else
				{
					stream = this._userStream;
				}
				if (XopDocumentWriter.ShouldInlineStream(stream))
				{
					this.WriteInlineStream(stream);
				}
				else
				{
					this.WriteXopStream(stream);
				}
				this._currentMemoryStream = null;
				this._userStream = null;
			}
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x00023EF8 File Offset: 0x00022EF8
		private static bool ShouldInlineStream(Stream stream)
		{
			try
			{
				if (stream.CanSeek && stream.Length <= 768L)
				{
					return true;
				}
			}
			catch (NotSupportedException)
			{
			}
			return false;
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x00023F38 File Offset: 0x00022F38
		private void WriteInlineStream(Stream stream)
		{
			byte[] array = new byte[256];
			int num;
			do
			{
				num = stream.Read(array, 0, array.Length);
				if (num > 0)
				{
					base.WriteBase64(array, 0, num);
				}
			}
			while (num > 0);
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x00023F70 File Offset: 0x00022F70
		private void WriteXopStream(Stream stream)
		{
			string contentIdForPart = MtomHelper.GetContentIdForPart(this._binaryStreamsWritten++);
			MimePart mimePart = new XopDocumentWriter.PseudoMimePart(contentIdForPart, stream);
			this._mimeParts.Add(contentIdForPart, mimePart);
			try
			{
				this._doc.AllowXopIncludeCreation = true;
				base.Writer.WriteStartElement("Include", "http://www.w3.org/2004/08/xop/include");
				base.Writer.WriteStartAttribute("href");
				base.Writer.WriteValue(MtomHelper.GetContentId(contentIdForPart));
				base.Writer.WriteEndAttribute();
				base.Writer.WriteEndElement();
			}
			finally
			{
				this._doc.AllowXopIncludeCreation = false;
			}
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x00024020 File Offset: 0x00023020
		void IMimePartProvider.Close(bool saveUnreadToMemory)
		{
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x00024022 File Offset: 0x00023022
		MimePart IMimePartProvider.GetStartPart()
		{
			throw new NotSupportedException(SR.GetString("WSE2213"));
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x00024033 File Offset: 0x00023033
		MimePart IMimePartProvider.GetMimePartForContentId(string cid)
		{
			return this._mimeParts[cid];
		}

		// Token: 0x04000632 RID: 1586
		private XopDocument _doc;

		// Token: 0x04000633 RID: 1587
		private Dictionary<string, MimePart> _mimeParts = new Dictionary<string, MimePart>();

		// Token: 0x04000634 RID: 1588
		private MemoryStream _currentMemoryStream;

		// Token: 0x04000635 RID: 1589
		private Stream _userStream;

		// Token: 0x04000636 RID: 1590
		private int _binaryStreamsWritten;

		// Token: 0x02000101 RID: 257
		private class PseudoMimePart : MimePart
		{
			// Token: 0x06000873 RID: 2163 RVA: 0x00024041 File Offset: 0x00023041
			public PseudoMimePart(string cid, Stream ms)
			{
				this._contentId = cid;
				this._contents = ms;
			}
		}
	}
}
