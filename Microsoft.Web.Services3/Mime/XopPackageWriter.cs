using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.Web.Services3.Utilities;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x02000105 RID: 261
	internal class XopPackageWriter : XmlWrappingWriter, IStreamXmlWriter
	{
		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000888 RID: 2184 RVA: 0x00024544 File Offset: 0x00023544
		private IList<XopContentsNode> DataQueue
		{
			get
			{
				if (this._binaryDataQ == null)
				{
					this._binaryDataQ = new List<XopContentsNode>(1);
				}
				return this._binaryDataQ;
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000889 RID: 2185 RVA: 0x00024560 File Offset: 0x00023560
		private IList<XopPackageWriter.MimePart> MimeParts
		{
			get
			{
				if (this._mimeParts == null)
				{
					this._mimeParts = new List<XopPackageWriter.MimePart>();
				}
				return this._mimeParts;
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x0002457B File Offset: 0x0002357B
		public string RootContentId
		{
			get
			{
				return this._rootContentId;
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x0600088B RID: 2187 RVA: 0x00024583 File Offset: 0x00023583
		public string RootContentType
		{
			get
			{
				return this._rootPartContentType;
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x0002458B File Offset: 0x0002358B
		public string Boundary
		{
			get
			{
				return this._boundary;
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x0600088D RID: 2189 RVA: 0x00024593 File Offset: 0x00023593
		// (set) Token: 0x0600088E RID: 2190 RVA: 0x0002459B File Offset: 0x0002359B
		public bool WriteXopDecl
		{
			get
			{
				return this._writeXopDecl;
			}
			set
			{
				this._writeXopDecl = value;
			}
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x000245A4 File Offset: 0x000235A4
		public XopPackageWriter(Stream s, Encoding encoding, string startId, string startInfo, string boundary)
		{
			this._boundary = boundary;
			this._encoding = encoding;
			this._startInfo = startInfo;
			this._rootContentId = startId;
			this._mimeWriter = new MimeWriter(s, boundary);
			HeaderFieldCollection headerFieldCollection = this.CreateRootPartHeaders();
			this._mimeWriter.WriteHeaders(headerFieldCollection);
			this._rootContentStream = this._mimeWriter.GetContentStream();
			base.Writer = this.CreateContentsXmlWriter(this._rootContentStream, this._encoding);
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x0002462C File Offset: 0x0002362C
		private XmlWriter CreateContentsXmlWriter(Stream s, Encoding encoding)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s");
			}
			if (encoding == null)
			{
				throw new ArgumentNullException("s");
			}
			return XmlWriter.Create(s, new XmlWriterSettings
			{
				Encoding = encoding,
				Indent = false,
				OmitXmlDeclaration = true,
				NewLineHandling = NewLineHandling.None
			});
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x00024680 File Offset: 0x00023680
		private HeaderFieldCollection CreateRootPartHeaders()
		{
			string text = this._startInfo;
			if (text.Contains("\""))
			{
				text = this._startInfo.Replace("\"", "\\\"");
			}
			this._rootPartContentType = string.Format(CultureInfo.InvariantCulture, "{0}; {1}={2}; {3}=\"{4}\"", new object[]
			{
				"application/xop+xml",
				"charset",
				this._encoding.WebName,
				"type",
				text
			});
			XopPackageWriter.MimePart mimePart = new XopPackageWriter.MimePart();
			mimePart.ContentId = this._rootContentId;
			mimePart.ContentType = this._rootPartContentType;
			HeaderFieldCollection headerFieldCollection = new HeaderFieldCollection();
			mimePart.AddHeadersToCollection(headerFieldCollection);
			return headerFieldCollection;
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x0002472A File Offset: 0x0002372A
		private void IncrementDepth()
		{
			if (this._depth == 0 && this._writeXopDecl)
			{
				this.WriteXmlnsAttribute("xop", "http://www.w3.org/2004/08/xop/include");
			}
			this._depth++;
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x0002475C File Offset: 0x0002375C
		private bool TryInlineBinaryData()
		{
			long num = 0L;
			List<byte[]> list = new List<byte[]>(2);
			foreach (XopContentsNode xopContentsNode in this._binaryDataQ)
			{
				if (xopContentsNode.XopNodeData.Type == XopNodeData.DataType.Stream || xopContentsNode.XopNodeData.Type == XopNodeData.DataType.DemandLoadedStream)
				{
					return false;
				}
				byte[] binaryData = xopContentsNode.BinaryData;
				list.Add(binaryData);
				num += (long)binaryData.Length;
				if (num > 768L)
				{
					return false;
				}
			}
			foreach (byte[] array in list)
			{
				base.Writer.WriteBase64(array, 0, array.Length);
			}
			this._binaryDataQ = null;
			return true;
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x00024850 File Offset: 0x00023850
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			if (buffer != null && index >= 0 && count >= 0 && index + count <= buffer.Length && base.Writer.WriteState == WriteState.Element)
			{
				if (this._tempStream == null)
				{
					this._tempStream = new MemoryStream(count);
				}
				this._tempStream.Write(buffer, index, count);
				return;
			}
			base.Writer.WriteBase64(buffer, index, count);
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x000248AF File Offset: 0x000238AF
		public void WriteBinaryNode(XopContentsNode node)
		{
			if (base.Writer.WriteState == WriteState.Element)
			{
				this.DataQueue.Add(node);
				return;
			}
			throw new InvalidOperationException("WriteBinaryNode should only be invoked when the writer is writing element contents.");
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x000248D6 File Offset: 0x000238D6
		public void WriteStream(Stream stream)
		{
			if (base.Writer.WriteState == WriteState.Element)
			{
				this.DataQueue.Add(new XopContentsNode(stream, this._tempNodeParent));
				return;
			}
			throw new InvalidOperationException("WriteStream should only be invoked when the writer is writing element contents.");
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x00024908 File Offset: 0x00023908
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this.WriteAnyXopInclude();
			base.WriteStartElement(prefix, localName, ns);
			this.IncrementDepth();
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x00024920 File Offset: 0x00023920
		public override void WriteEndElement()
		{
			this.WriteAnyXopInclude();
			base.WriteEndElement();
			if (--this._depth == 0)
			{
				this.WriteAnyExtractedContent();
			}
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x00024954 File Offset: 0x00023954
		public override void WriteFullEndElement()
		{
			this.WriteAnyXopInclude();
			base.WriteFullEndElement();
			if (--this._depth == 0)
			{
				this.WriteAnyExtractedContent();
			}
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x00024988 File Offset: 0x00023988
		private void WriteAnyXopInclude()
		{
			if (this._tempStream != null)
			{
				this._tempStream.Position = 0L;
				this.DataQueue.Add(new XopContentsNode(this._tempStream, this._tempNodeParent));
				this._tempStream = null;
			}
			if (this._binaryDataQ == null)
			{
				return;
			}
			if (this.TryInlineBinaryData())
			{
				return;
			}
			IList<XopPackageWriter.MimePart> mimeParts = this.MimeParts;
			XopPackageWriter.MimePart mimePart = new XopPackageWriter.MimePart(MtomHelper.GetContentIdForPart(mimeParts.Count + 1), this._binaryDataQ);
			mimeParts.Add(mimePart);
			this._binaryDataQ = null;
			base.Writer.WriteStartElement("Include", "http://www.w3.org/2004/08/xop/include");
			base.Writer.WriteStartAttribute("href");
			base.Writer.WriteValue(MtomHelper.GetContentId(mimePart.ContentId));
			base.Writer.WriteEndAttribute();
			base.Writer.WriteEndElement();
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x00024A60 File Offset: 0x00023A60
		private void WriteAnyExtractedContent()
		{
			base.Writer.WriteEndDocument();
			base.Writer.Flush();
			base.Writer.Close();
			this._rootContentStream.Close();
			if (this._mimeParts != null)
			{
				byte[] array = new byte[4096];
				foreach (XopPackageWriter.MimePart mimePart in this._mimeParts)
				{
					mimePart.WriteTo(this._mimeWriter, array);
				}
			}
			this._mimeWriter.Close();
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x00024B04 File Offset: 0x00023B04
		public override void WriteEndDocument()
		{
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x00024B06 File Offset: 0x00023B06
		private void WriteXmlnsAttribute(string prefix, string ns)
		{
			if (prefix == null && this.LookupPrefix(ns) == null)
			{
				return;
			}
			base.Writer.WriteAttributeString("xmlns", prefix, null, ns);
		}

		// Token: 0x04000646 RID: 1606
		private const string BinaryContentTransferEncoding = "binary";

		// Token: 0x04000647 RID: 1607
		public const int InlineBinaryContentThreshold = 768;

		// Token: 0x04000648 RID: 1608
		private Encoding _encoding;

		// Token: 0x04000649 RID: 1609
		private string _startInfo;

		// Token: 0x0400064A RID: 1610
		private string _boundary;

		// Token: 0x0400064B RID: 1611
		private string _rootContentId;

		// Token: 0x0400064C RID: 1612
		private string _rootPartContentType;

		// Token: 0x0400064D RID: 1613
		private MimeWriter _mimeWriter;

		// Token: 0x0400064E RID: 1614
		private int _depth;

		// Token: 0x0400064F RID: 1615
		private bool _writeXopDecl;

		// Token: 0x04000650 RID: 1616
		private List<XopContentsNode> _binaryDataQ;

		// Token: 0x04000651 RID: 1617
		private List<XopPackageWriter.MimePart> _mimeParts;

		// Token: 0x04000652 RID: 1618
		private XopDocument _tempNodeParent = new XopDocument();

		// Token: 0x04000653 RID: 1619
		private MemoryStream _tempStream;

		// Token: 0x04000654 RID: 1620
		private Stream _rootContentStream;

		// Token: 0x02000106 RID: 262
		private class MimePart
		{
			// Token: 0x0600089E RID: 2206 RVA: 0x00024B28 File Offset: 0x00023B28
			public MimePart(string contentId, IList<XopContentsNode> data)
			{
				this.ContentId = contentId;
				this.ContentTransferEncoding = "binary";
				this._dataQ = data;
			}

			// Token: 0x0600089F RID: 2207 RVA: 0x00024B54 File Offset: 0x00023B54
			public MimePart()
				: this(string.Format(CultureInfo.InvariantCulture, "cid:{0}@example.org", new object[] { DateTime.Now.Ticks.ToString(CultureInfo.InvariantCulture) }), null)
			{
			}

			// Token: 0x060008A0 RID: 2208 RVA: 0x00024B9C File Offset: 0x00023B9C
			public void AddHeadersToCollection(HeaderFieldCollection hfc)
			{
				hfc.Add("content-type", this.ContentType);
				hfc.Add("content-transfer-encoding", this.ContentTransferEncoding);
				hfc.Add("content-id", this.ContentId);
			}

			// Token: 0x060008A1 RID: 2209 RVA: 0x00024BD4 File Offset: 0x00023BD4
			public void WriteTo(MimeWriter writer, byte[] writeBuffer)
			{
				if (this._dataQ != null)
				{
					HeaderFieldCollection headerFieldCollection = new HeaderFieldCollection();
					this.AddHeadersToCollection(headerFieldCollection);
					writer.WriteHeaders(headerFieldCollection);
					Stream contentStream = writer.GetContentStream();
					try
					{
						foreach (XopContentsNode xopContentsNode in this._dataQ)
						{
							if (xopContentsNode.XopNodeData.Type == XopNodeData.DataType.ByteArray)
							{
								byte[] binaryData = xopContentsNode.BinaryData;
								contentStream.Write(binaryData, 0, binaryData.Length);
							}
							else
							{
								IOHelper.WriteStreamToStream(xopContentsNode.BinaryStream, contentStream, writeBuffer);
							}
						}
					}
					finally
					{
						contentStream.Close();
					}
				}
			}

			// Token: 0x04000655 RID: 1621
			private IList<XopContentsNode> _dataQ;

			// Token: 0x04000656 RID: 1622
			public string ContentId;

			// Token: 0x04000657 RID: 1623
			public string ContentType = "application/octet-stream";

			// Token: 0x04000658 RID: 1624
			public string ContentTransferEncoding;
		}
	}
}
