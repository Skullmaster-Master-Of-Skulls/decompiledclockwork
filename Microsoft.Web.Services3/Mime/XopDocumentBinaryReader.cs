using System;
using System.Globalization;
using System.IO;
using System.Xml;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x020000F6 RID: 246
	internal class XopDocumentBinaryReader
	{
		// Token: 0x060007A7 RID: 1959 RVA: 0x000210CF File Offset: 0x000200CF
		internal XopDocumentBinaryReader(XopDocumentReader reader)
		{
			this.reader = reader;
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x000210DE File Offset: 0x000200DE
		public static XopDocumentBinaryReader CreateOrReset(XopDocumentBinaryReader helper, XopDocumentReader reader)
		{
			if (helper == null)
			{
				return new XopDocumentBinaryReader(reader);
			}
			helper.Reset();
			return helper;
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x000210F4 File Offset: 0x000200F4
		private static void VerifyParameters(byte[] buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (buffer.Length - index < count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x00021140 File Offset: 0x00020140
		public int ReadContentAsBase64(byte[] buffer, int index, int count)
		{
			XopDocumentBinaryReader.VerifyParameters(buffer, index, count);
			switch (this.state)
			{
			case XopDocumentBinaryReader.State.None:
				if (!XopDocumentBinaryReader.CanReadContentAs(this.reader.NodeType))
				{
					throw this.CreateReadContentAsException("ReadContentAsBase64", this.reader.NodeType);
				}
				if (!this.Init())
				{
					return 0;
				}
				return this.ReadContentAsBinary(buffer, index, count);
			case XopDocumentBinaryReader.State.InReadContent:
				return this.ReadContentAsBinary(buffer, index, count);
			case XopDocumentBinaryReader.State.InReadElementContent:
				throw new InvalidOperationException(SR.GetString("WSE2208"));
			default:
				return 0;
			}
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x000211C8 File Offset: 0x000201C8
		public int ReadElementContentAsBase64(byte[] buffer, int index, int count)
		{
			XopDocumentBinaryReader.VerifyParameters(buffer, index, count);
			switch (this.state)
			{
			case XopDocumentBinaryReader.State.None:
				if (this.reader.NodeType != XmlNodeType.Element)
				{
					throw this.CreateReadElementContentAsException("ReadElementContentAsBase64", this.reader.NodeType);
				}
				if (!this.InitOnElement())
				{
					return 0;
				}
				return this.ReadElementContentAsBinary(buffer, index, count);
			case XopDocumentBinaryReader.State.InReadContent:
				throw new InvalidOperationException(SR.GetString("WSE2210"));
			case XopDocumentBinaryReader.State.InReadElementContent:
				return this.ReadElementContentAsBinary(buffer, index, count);
			default:
				return 0;
			}
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x0002124C File Offset: 0x0002024C
		public void Finish()
		{
			if (this.state != XopDocumentBinaryReader.State.None)
			{
				while (this.MoveToNextContentNode(true))
				{
				}
				if (this.state == XopDocumentBinaryReader.State.InReadElementContent)
				{
					if (this.reader.NodeType != XmlNodeType.EndElement)
					{
						throw new XmlException(string.Format(CultureInfo.InvariantCulture, "'{0}' is an invalid XmlNodeType.", new object[] { this.reader.NodeType.ToString() }));
					}
					this.reader.Read();
				}
			}
			this.Reset();
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x000212C9 File Offset: 0x000202C9
		internal void Reset()
		{
			this.state = XopDocumentBinaryReader.State.None;
			this.isEnd = false;
			this._currentNodeStream = null;
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x000212E0 File Offset: 0x000202E0
		private Stream GetStreamForNode(XopContentsNode node)
		{
			switch (node.XopNodeData.Type)
			{
			case XopNodeData.DataType.String:
			case XopNodeData.DataType.ByteArray:
				if (this._currentNodeStream == null)
				{
					byte[] binaryData = node.BinaryData;
					this._currentNodeStream = new MemoryStream(binaryData, false);
				}
				return this._currentNodeStream;
			case XopNodeData.DataType.Stream:
			case XopNodeData.DataType.DemandLoadedStream:
				return node.BinaryStream;
			default:
				return null;
			}
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x0002133C File Offset: 0x0002033C
		private bool Init()
		{
			if (!this.MoveToNextContentNode(false))
			{
				return false;
			}
			this.state = XopDocumentBinaryReader.State.InReadContent;
			this.isEnd = false;
			return true;
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x00021358 File Offset: 0x00020358
		private bool InitOnElement()
		{
			bool isEmptyElement = this.reader.IsEmptyElement;
			this.reader.Read();
			if (isEmptyElement)
			{
				return false;
			}
			if (this.MoveToNextContentNode(false))
			{
				this.state = XopDocumentBinaryReader.State.InReadElementContent;
				this.isEnd = false;
				return true;
			}
			if (this.reader.NodeType != XmlNodeType.EndElement)
			{
				throw new XmlException(string.Format(CultureInfo.InvariantCulture, "'{0}' is an invalid XmlNodeType.", new object[] { this.reader.NodeType.ToString() }));
			}
			this.reader.Read();
			return false;
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x000213EC File Offset: 0x000203EC
		private int ReadContentAsBinary(byte[] buffer, int index, int count)
		{
			if (this.isEnd)
			{
				this.Reset();
				return 0;
			}
			if (count == 0)
			{
				return 0;
			}
			int num = 0;
			for (;;)
			{
				XopContentsNode xopContentsNode = this.reader.CurrentNode as XopContentsNode;
				if (xopContentsNode == null)
				{
					break;
				}
				Stream streamForNode = this.GetStreamForNode(xopContentsNode);
				num = XopDocumentBinaryReader.FillBufferFromStream(buffer, index + num, count - num, streamForNode);
				if (num == count)
				{
					return num;
				}
				if (!this.MoveToNextContentNode(true))
				{
					goto Block_5;
				}
			}
			throw new XmlException(SR.GetString("WSE2209"));
			Block_5:
			this.isEnd = true;
			return num;
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x00021464 File Offset: 0x00020464
		private static int FillBufferFromStream(byte[] buffer, int index, int count, Stream s)
		{
			int num = 0;
			int num2;
			do
			{
				num2 = s.Read(buffer, index + num, count - num);
				num += num2;
			}
			while (num2 > 0 && count > num);
			return num;
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x00021490 File Offset: 0x00020490
		private int ReadElementContentAsBinary(byte[] buffer, int index, int count)
		{
			if (count == 0)
			{
				return 0;
			}
			int num = this.ReadContentAsBinary(buffer, index, count);
			if (num > 0)
			{
				return num;
			}
			if (this.reader.NodeType != XmlNodeType.EndElement)
			{
				throw new XmlException(string.Format(CultureInfo.InvariantCulture, "'{0}' is an invalid XmlNodeType.", new object[] { this.reader.NodeType.ToString() }));
			}
			this.reader.Read();
			this.state = XopDocumentBinaryReader.State.None;
			return 0;
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x0002150C File Offset: 0x0002050C
		private bool MoveToNextContentNode(bool moveIfOnContentNode)
		{
			for (;;)
			{
				switch (this.reader.NodeType)
				{
				case XmlNodeType.Attribute:
					goto IL_0052;
				case XmlNodeType.Text:
				case XmlNodeType.CDATA:
				case XmlNodeType.Whitespace:
				case XmlNodeType.SignificantWhitespace:
					if (!moveIfOnContentNode)
					{
						return true;
					}
					goto IL_0078;
				case XmlNodeType.EntityReference:
					if (this.reader.CanResolveEntity)
					{
						this.reader.ResolveEntity();
						goto IL_0078;
					}
					break;
				case XmlNodeType.ProcessingInstruction:
				case XmlNodeType.Comment:
				case XmlNodeType.EndEntity:
					goto IL_0078;
				}
				break;
				IL_0078:
				moveIfOnContentNode = false;
				if (!this.reader.Read())
				{
					return false;
				}
			}
			return false;
			IL_0052:
			return !moveIfOnContentNode;
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x000215A5 File Offset: 0x000205A5
		internal static bool CanReadContentAs(XmlNodeType nodeType)
		{
			return 0UL != ((ulong)XopDocumentBinaryReader.CanReadContentAsBitmap & (ulong)(1L << (int)(nodeType & (XmlNodeType)31)));
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x000215BC File Offset: 0x000205BC
		private Exception CreateReadContentAsException(string methodName, XmlNodeType nodeType)
		{
			return new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The {0} method is not supported on node type {1}. If you want to read typed content of an element, use the ReadElementContentAs method.", new object[]
			{
				methodName,
				nodeType.ToString()
			}));
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x000215F8 File Offset: 0x000205F8
		private Exception CreateReadElementContentAsException(string methodName, XmlNodeType nodeType)
		{
			return new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The {0} method is not supported on node type {1}.", new object[]
			{
				methodName,
				nodeType.ToString()
			}));
		}

		// Token: 0x04000600 RID: 1536
		private XopDocumentReader reader;

		// Token: 0x04000601 RID: 1537
		private XopDocumentBinaryReader.State state;

		// Token: 0x04000602 RID: 1538
		private bool isEnd;

		// Token: 0x04000603 RID: 1539
		private Stream _currentNodeStream;

		// Token: 0x04000604 RID: 1540
		private static uint CanReadContentAsBitmap = 123324U;

		// Token: 0x020000F7 RID: 247
		private enum State
		{
			// Token: 0x04000606 RID: 1542
			None,
			// Token: 0x04000607 RID: 1543
			InReadContent,
			// Token: 0x04000608 RID: 1544
			InReadElementContent
		}
	}
}
