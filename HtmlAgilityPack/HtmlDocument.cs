using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.XPath;

namespace HtmlAgilityPack
{
	/// <summary>
	/// Represents a complete HTML document.
	/// </summary>
	// Token: 0x0200000A RID: 10
	public class HtmlDocument : IXPathNavigable
	{
		/// <summary>
		/// Creates an instance of an HTML document.
		/// </summary>
		// Token: 0x06000057 RID: 87 RVA: 0x00002BA0 File Offset: 0x00000DA0
		public HtmlDocument()
		{
			this._documentnode = this.CreateNode(HtmlNodeType.Document, 0);
			this.OptionDefaultStreamEncoding = Encoding.Default;
		}

		/// <summary>Gets the parsed text.</summary>
		/// <value>The parsed text.</value>
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00002C06 File Offset: 0x00000E06
		public string ParsedText
		{
			get
			{
				return this.Text;
			}
		}

		/// <summary>
		/// Defines the max level we would go deep into the html document. If this depth level is exceeded, and exception is
		/// thrown.
		/// </summary>
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00002C0E File Offset: 0x00000E0E
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00002C15 File Offset: 0x00000E15
		public static int MaxDepthLevel
		{
			get
			{
				return HtmlDocument._maxDepthLevel;
			}
			set
			{
				HtmlDocument._maxDepthLevel = value;
			}
		}

		/// <summary>
		/// Gets the document CRC32 checksum if OptionComputeChecksum was set to true before parsing, 0 otherwise.
		/// </summary>
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00002C1D File Offset: 0x00000E1D
		public int CheckSum
		{
			get
			{
				if (this._crc32 != null)
				{
					return (int)this._crc32.CheckSum;
				}
				return 0;
			}
		}

		/// <summary>
		/// Gets the document's declared encoding.
		/// Declared encoding is determined using the meta http-equiv="content-type" content="text/html;charset=XXXXX" html node.
		/// </summary>
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00002C34 File Offset: 0x00000E34
		public Encoding DeclaredEncoding
		{
			get
			{
				return this._declaredencoding;
			}
		}

		/// <summary>
		/// Gets the root node of the document.
		/// </summary>
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00002C3C File Offset: 0x00000E3C
		public HtmlNode DocumentNode
		{
			get
			{
				return this._documentnode;
			}
		}

		/// <summary>
		/// Gets the document's output encoding.
		/// </summary>
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00002C44 File Offset: 0x00000E44
		public Encoding Encoding
		{
			get
			{
				return this.GetOutEncoding();
			}
		}

		/// <summary>
		/// Gets a list of parse errors found in the document.
		/// </summary>
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00002C4C File Offset: 0x00000E4C
		public IEnumerable<HtmlParseError> ParseErrors
		{
			get
			{
				return this._parseerrors;
			}
		}

		/// <summary>
		/// Gets the remaining text.
		/// Will always be null if OptionStopperNodeName is null.
		/// </summary>
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00002C54 File Offset: 0x00000E54
		public string Remainder
		{
			get
			{
				return this._remainder;
			}
		}

		/// <summary>
		/// Gets the offset of Remainder in the original Html text.
		/// If OptionStopperNodeName is null, this will return the length of the original Html text.
		/// </summary>
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00002C5C File Offset: 0x00000E5C
		public int RemainderOffset
		{
			get
			{
				return this._remainderOffset;
			}
		}

		/// <summary>
		/// Gets the document's stream encoding.
		/// </summary>
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00002C64 File Offset: 0x00000E64
		public Encoding StreamEncoding
		{
			get
			{
				return this._streamencoding;
			}
		}

		/// <summary>
		/// Gets a valid XML name.
		/// </summary>
		/// <param name="name">Any text.</param>
		/// <returns>A string that is a valid XML name.</returns>
		// Token: 0x06000063 RID: 99 RVA: 0x00002C6C File Offset: 0x00000E6C
		public static string GetXmlName(string name)
		{
			return HtmlDocument.GetXmlName(name, false);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002C78 File Offset: 0x00000E78
		public static string GetXmlName(string name, bool isAttribute)
		{
			string text = string.Empty;
			bool flag = true;
			for (int i = 0; i < name.Length; i++)
			{
				if ((name[i] >= 'a' && name[i] <= 'z') || (name[i] >= 'A' && name[i] <= 'Z') || (name[i] >= '0' && name[i] <= '9') || (isAttribute && name[i] == ':') || name[i] == '_' || name[i] == '-' || name[i] == '.')
				{
					text += name[i].ToString();
				}
				else
				{
					flag = false;
					byte[] bytes = Encoding.UTF8.GetBytes(new char[] { name[i] });
					for (int j = 0; j < bytes.Length; j++)
					{
						text += bytes[j].ToString("x2");
					}
					text += "_";
				}
			}
			if (flag)
			{
				return text;
			}
			return "_" + text;
		}

		/// <summary>
		/// Applies HTML encoding to a specified string.
		/// </summary>
		/// <param name="html">The input string to encode. May not be null.</param>
		/// <returns>The encoded string.</returns>
		// Token: 0x06000065 RID: 101 RVA: 0x00002D94 File Offset: 0x00000F94
		public static string HtmlEncode(string html)
		{
			return HtmlDocument.HtmlEncodeWithCompatibility(html, true);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002DA0 File Offset: 0x00000FA0
		internal static string HtmlEncodeWithCompatibility(string html, bool backwardCompatibility = true)
		{
			if (html == null)
			{
				throw new ArgumentNullException("html");
			}
			return (backwardCompatibility ? new Regex("&(?!(amp;)|(lt;)|(gt;)|(quot;))", RegexOptions.IgnoreCase) : new Regex("&(?!(amp;)|(lt;)|(gt;)|(quot;)|(nbsp;)|(reg;))", RegexOptions.IgnoreCase)).Replace(html, "&amp;").Replace("<", "&lt;").Replace(">", "&gt;")
				.Replace("\"", "&quot;");
		}

		/// <summary>
		/// Determines if the specified character is considered as a whitespace character.
		/// </summary>
		/// <param name="c">The character to check.</param>
		/// <returns>true if if the specified character is considered as a whitespace character.</returns>
		// Token: 0x06000067 RID: 103 RVA: 0x00002E0E File Offset: 0x0000100E
		public static bool IsWhiteSpace(int c)
		{
			return c == 10 || c == 13 || c == 32 || c == 9;
		}

		/// <summary>
		/// Creates an HTML attribute with the specified name.
		/// </summary>
		/// <param name="name">The name of the attribute. May not be null.</param>
		/// <returns>The new HTML attribute.</returns>
		// Token: 0x06000068 RID: 104 RVA: 0x00002E27 File Offset: 0x00001027
		public HtmlAttribute CreateAttribute(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			HtmlAttribute htmlAttribute = this.CreateAttribute();
			htmlAttribute.Name = name;
			return htmlAttribute;
		}

		/// <summary>
		/// Creates an HTML attribute with the specified name.
		/// </summary>
		/// <param name="name">The name of the attribute. May not be null.</param>
		/// <param name="value">The value of the attribute.</param>
		/// <returns>The new HTML attribute.</returns>
		// Token: 0x06000069 RID: 105 RVA: 0x00002E44 File Offset: 0x00001044
		public HtmlAttribute CreateAttribute(string name, string value)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			HtmlAttribute htmlAttribute = this.CreateAttribute(name);
			htmlAttribute.Value = value;
			return htmlAttribute;
		}

		/// <summary>
		/// Creates an HTML comment node.
		/// </summary>
		/// <returns>The new HTML comment node.</returns>
		// Token: 0x0600006A RID: 106 RVA: 0x00002E62 File Offset: 0x00001062
		public HtmlCommentNode CreateComment()
		{
			return (HtmlCommentNode)this.CreateNode(HtmlNodeType.Comment);
		}

		/// <summary>
		/// Creates an HTML comment node with the specified comment text.
		/// </summary>
		/// <param name="comment">The comment text. May not be null.</param>
		/// <returns>The new HTML comment node.</returns>
		// Token: 0x0600006B RID: 107 RVA: 0x00002E70 File Offset: 0x00001070
		public HtmlCommentNode CreateComment(string comment)
		{
			if (comment == null)
			{
				throw new ArgumentNullException("comment");
			}
			HtmlCommentNode htmlCommentNode = this.CreateComment();
			htmlCommentNode.Comment = comment;
			return htmlCommentNode;
		}

		/// <summary>
		/// Creates an HTML element node with the specified name.
		/// </summary>
		/// <param name="name">The qualified name of the element. May not be null.</param>
		/// <returns>The new HTML node.</returns>
		// Token: 0x0600006C RID: 108 RVA: 0x00002E8D File Offset: 0x0000108D
		public HtmlNode CreateElement(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			HtmlNode htmlNode = this.CreateNode(HtmlNodeType.Element);
			htmlNode.Name = name;
			return htmlNode;
		}

		/// <summary>
		/// Creates an HTML text node.
		/// </summary>
		/// <returns>The new HTML text node.</returns>
		// Token: 0x0600006D RID: 109 RVA: 0x00002EAB File Offset: 0x000010AB
		public HtmlTextNode CreateTextNode()
		{
			return (HtmlTextNode)this.CreateNode(HtmlNodeType.Text);
		}

		/// <summary>
		/// Creates an HTML text node with the specified text.
		/// </summary>
		/// <param name="text">The text of the node. May not be null.</param>
		/// <returns>The new HTML text node.</returns>
		// Token: 0x0600006E RID: 110 RVA: 0x00002EB9 File Offset: 0x000010B9
		public HtmlTextNode CreateTextNode(string text)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			HtmlTextNode htmlTextNode = this.CreateTextNode();
			htmlTextNode.Text = text;
			return htmlTextNode;
		}

		/// <summary>
		/// Detects the encoding of an HTML stream.
		/// </summary>
		/// <param name="stream">The input stream. May not be null.</param>
		/// <returns>The detected encoding.</returns>
		// Token: 0x0600006F RID: 111 RVA: 0x00002ED6 File Offset: 0x000010D6
		public Encoding DetectEncoding(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			return this.DetectEncoding(new StreamReader(stream));
		}

		/// <summary>
		/// Detects the encoding of an HTML text provided on a TextReader.
		/// </summary>
		/// <param name="reader">The TextReader used to feed the HTML. May not be null.</param>
		/// <returns>The detected encoding.</returns>
		// Token: 0x06000070 RID: 112 RVA: 0x00002EF4 File Offset: 0x000010F4
		public Encoding DetectEncoding(TextReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			this._onlyDetectEncoding = true;
			if (this.OptionCheckSyntax)
			{
				this.Openednodes = new Dictionary<int, HtmlNode>();
			}
			else
			{
				this.Openednodes = null;
			}
			if (this.OptionUseIdAttribute)
			{
				this.Nodesid = new Dictionary<string, HtmlNode>(StringComparer.OrdinalIgnoreCase);
			}
			else
			{
				this.Nodesid = null;
			}
			StreamReader streamReader = reader as StreamReader;
			if (streamReader != null)
			{
				this.Text = streamReader.ReadToEnd();
				this._streamencoding = streamReader.CurrentEncoding;
				return this._streamencoding;
			}
			this._streamencoding = null;
			this._declaredencoding = null;
			this.Text = reader.ReadToEnd();
			this._documentnode = this.CreateNode(HtmlNodeType.Document, 0);
			try
			{
				this.Parse();
			}
			catch (EncodingFoundException ex)
			{
				return ex.Encoding;
			}
			return this._streamencoding;
		}

		/// <summary>
		/// Detects the encoding of an HTML text.
		/// </summary>
		/// <param name="html">The input html text. May not be null.</param>
		/// <returns>The detected encoding.</returns>
		// Token: 0x06000071 RID: 113 RVA: 0x00002FCC File Offset: 0x000011CC
		public Encoding DetectEncodingHtml(string html)
		{
			if (html == null)
			{
				throw new ArgumentNullException("html");
			}
			Encoding encoding;
			using (StringReader stringReader = new StringReader(html))
			{
				encoding = this.DetectEncoding(stringReader);
			}
			return encoding;
		}

		/// <summary>
		/// Gets the HTML node with the specified 'id' attribute value.
		/// </summary>
		/// <param name="id">The attribute id to match. May not be null.</param>
		/// <returns>The HTML node with the matching id or null if not found.</returns>
		// Token: 0x06000072 RID: 114 RVA: 0x00003014 File Offset: 0x00001214
		public HtmlNode GetElementbyId(string id)
		{
			if (id == null)
			{
				throw new ArgumentNullException("id");
			}
			if (this.Nodesid == null)
			{
				throw new Exception(HtmlDocument.HtmlExceptionUseIdAttributeFalse);
			}
			if (!this.Nodesid.ContainsKey(id))
			{
				return null;
			}
			return this.Nodesid[id];
		}

		/// <summary>
		/// Loads an HTML document from a stream.
		/// </summary>
		/// <param name="stream">The input stream.</param>
		// Token: 0x06000073 RID: 115 RVA: 0x00003053 File Offset: 0x00001253
		public void Load(Stream stream)
		{
			this.Load(new StreamReader(stream, this.OptionDefaultStreamEncoding));
		}

		/// <summary>
		/// Loads an HTML document from a stream.
		/// </summary>
		/// <param name="stream">The input stream.</param>
		/// <param name="detectEncodingFromByteOrderMarks">Indicates whether to look for byte order marks at the beginning of the stream.</param>
		// Token: 0x06000074 RID: 116 RVA: 0x00003067 File Offset: 0x00001267
		public void Load(Stream stream, bool detectEncodingFromByteOrderMarks)
		{
			this.Load(new StreamReader(stream, detectEncodingFromByteOrderMarks));
		}

		/// <summary>
		/// Loads an HTML document from a stream.
		/// </summary>
		/// <param name="stream">The input stream.</param>
		/// <param name="encoding">The character encoding to use.</param>
		// Token: 0x06000075 RID: 117 RVA: 0x00003076 File Offset: 0x00001276
		public void Load(Stream stream, Encoding encoding)
		{
			this.Load(new StreamReader(stream, encoding));
		}

		/// <summary>
		/// Loads an HTML document from a stream.
		/// </summary>
		/// <param name="stream">The input stream.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <param name="detectEncodingFromByteOrderMarks">Indicates whether to look for byte order marks at the beginning of the stream.</param>
		// Token: 0x06000076 RID: 118 RVA: 0x00003085 File Offset: 0x00001285
		public void Load(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks)
		{
			this.Load(new StreamReader(stream, encoding, detectEncodingFromByteOrderMarks));
		}

		/// <summary>
		/// Loads an HTML document from a stream.
		/// </summary>
		/// <param name="stream">The input stream.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <param name="detectEncodingFromByteOrderMarks">Indicates whether to look for byte order marks at the beginning of the stream.</param>
		/// <param name="buffersize">The minimum buffer size.</param>
		// Token: 0x06000077 RID: 119 RVA: 0x00003095 File Offset: 0x00001295
		public void Load(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int buffersize)
		{
			this.Load(new StreamReader(stream, encoding, detectEncodingFromByteOrderMarks, buffersize));
		}

		/// <summary>
		/// Loads the HTML document from the specified TextReader.
		/// </summary>
		/// <param name="reader">The TextReader used to feed the HTML data into the document. May not be null.</param>
		// Token: 0x06000078 RID: 120 RVA: 0x000030A8 File Offset: 0x000012A8
		public void Load(TextReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			this._onlyDetectEncoding = false;
			if (this.OptionCheckSyntax)
			{
				this.Openednodes = new Dictionary<int, HtmlNode>();
			}
			else
			{
				this.Openednodes = null;
			}
			if (this.OptionUseIdAttribute)
			{
				this.Nodesid = new Dictionary<string, HtmlNode>(StringComparer.OrdinalIgnoreCase);
			}
			else
			{
				this.Nodesid = null;
			}
			StreamReader streamReader = reader as StreamReader;
			if (streamReader != null)
			{
				try
				{
					streamReader.Peek();
				}
				catch (Exception)
				{
				}
				this._streamencoding = streamReader.CurrentEncoding;
			}
			else
			{
				this._streamencoding = null;
			}
			this._declaredencoding = null;
			this.Text = reader.ReadToEnd();
			this._documentnode = this.CreateNode(HtmlNodeType.Document, 0);
			this.Parse();
			if (!this.OptionCheckSyntax || this.Openednodes == null)
			{
				return;
			}
			foreach (HtmlNode htmlNode in this.Openednodes.Values)
			{
				if (htmlNode._starttag)
				{
					string text;
					if (this.OptionExtractErrorSourceText)
					{
						text = htmlNode.OuterHtml;
						if (text.Length > this.OptionExtractErrorSourceTextMaxLength)
						{
							text = text.Substring(0, this.OptionExtractErrorSourceTextMaxLength);
						}
					}
					else
					{
						text = string.Empty;
					}
					this.AddError(HtmlParseErrorCode.TagNotClosed, htmlNode._line, htmlNode._lineposition, htmlNode._streamposition, text, "End tag </" + htmlNode.Name + "> was not found");
				}
			}
			this.Openednodes.Clear();
		}

		/// <summary>
		/// Loads the HTML document from the specified string.
		/// </summary>
		/// <param name="html">String containing the HTML document to load. May not be null.</param>
		// Token: 0x06000079 RID: 121 RVA: 0x00003230 File Offset: 0x00001430
		public void LoadHtml(string html)
		{
			if (html == null)
			{
				throw new ArgumentNullException("html");
			}
			using (StringReader stringReader = new StringReader(html))
			{
				this.Load(stringReader);
			}
		}

		/// <summary>
		/// Saves the HTML document to the specified stream.
		/// </summary>
		/// <param name="outStream">The stream to which you want to save.</param>
		// Token: 0x0600007A RID: 122 RVA: 0x00003278 File Offset: 0x00001478
		public void Save(Stream outStream)
		{
			StreamWriter streamWriter = new StreamWriter(outStream, this.GetOutEncoding());
			this.Save(streamWriter);
		}

		/// <summary>
		/// Saves the HTML document to the specified stream.
		/// </summary>
		/// <param name="outStream">The stream to which you want to save. May not be null.</param>
		/// <param name="encoding">The character encoding to use. May not be null.</param>
		// Token: 0x0600007B RID: 123 RVA: 0x0000329C File Offset: 0x0000149C
		public void Save(Stream outStream, Encoding encoding)
		{
			if (outStream == null)
			{
				throw new ArgumentNullException("outStream");
			}
			if (encoding == null)
			{
				throw new ArgumentNullException("encoding");
			}
			StreamWriter streamWriter = new StreamWriter(outStream, encoding);
			this.Save(streamWriter);
		}

		/// <summary>
		/// Saves the HTML document to the specified StreamWriter.
		/// </summary>
		/// <param name="writer">The StreamWriter to which you want to save.</param>
		// Token: 0x0600007C RID: 124 RVA: 0x000032D4 File Offset: 0x000014D4
		public void Save(StreamWriter writer)
		{
			this.Save(writer);
		}

		/// <summary>
		/// Saves the HTML document to the specified TextWriter.
		/// </summary>
		/// <param name="writer">The TextWriter to which you want to save. May not be null.</param>
		// Token: 0x0600007D RID: 125 RVA: 0x000032DD File Offset: 0x000014DD
		public void Save(TextWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			this.DocumentNode.WriteTo(writer, 0);
			writer.Flush();
		}

		/// <summary>
		/// Saves the HTML document to the specified XmlWriter.
		/// </summary>
		/// <param name="writer">The XmlWriter to which you want to save.</param>
		// Token: 0x0600007E RID: 126 RVA: 0x00003300 File Offset: 0x00001500
		public void Save(XmlWriter writer)
		{
			this.DocumentNode.WriteTo(writer);
			writer.Flush();
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00003314 File Offset: 0x00001514
		internal HtmlAttribute CreateAttribute()
		{
			return new HtmlAttribute(this);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x0000331C File Offset: 0x0000151C
		internal HtmlNode CreateNode(HtmlNodeType type)
		{
			return this.CreateNode(type, -1);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00003326 File Offset: 0x00001526
		internal HtmlNode CreateNode(HtmlNodeType type, int index)
		{
			if (type == HtmlNodeType.Comment)
			{
				return new HtmlCommentNode(this, index);
			}
			if (type != HtmlNodeType.Text)
			{
				return new HtmlNode(type, this, index);
			}
			return new HtmlTextNode(this, index);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000334A File Offset: 0x0000154A
		internal Encoding GetOutEncoding()
		{
			Encoding encoding;
			if ((encoding = this._declaredencoding) == null)
			{
				encoding = this._streamencoding ?? this.OptionDefaultStreamEncoding;
			}
			return encoding;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00003368 File Offset: 0x00001568
		internal HtmlNode GetXmlDeclaration()
		{
			if (!this._documentnode.HasChildNodes)
			{
				return null;
			}
			foreach (HtmlNode htmlNode in ((IEnumerable<HtmlNode>)this._documentnode._childnodes))
			{
				if (htmlNode.Name == "?xml")
				{
					return htmlNode;
				}
			}
			return null;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x000033DC File Offset: 0x000015DC
		internal void SetIdForNode(HtmlNode node, string id)
		{
			if (!this.OptionUseIdAttribute)
			{
				return;
			}
			if (this.Nodesid == null || id == null)
			{
				return;
			}
			if (node == null)
			{
				this.Nodesid.Remove(id);
				return;
			}
			this.Nodesid[id] = node;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00003414 File Offset: 0x00001614
		internal void UpdateLastParentNode()
		{
			do
			{
				if (this._lastparentnode.Closed)
				{
					this._lastparentnode = this._lastparentnode.ParentNode;
				}
			}
			while (this._lastparentnode != null && this._lastparentnode.Closed);
			if (this._lastparentnode == null)
			{
				this._lastparentnode = this._documentnode;
			}
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00003468 File Offset: 0x00001668
		private void AddError(HtmlParseErrorCode code, int line, int linePosition, int streamPosition, string sourceText, string reason)
		{
			HtmlParseError htmlParseError = new HtmlParseError(code, line, linePosition, streamPosition, sourceText, reason);
			this._parseerrors.Add(htmlParseError);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00003490 File Offset: 0x00001690
		private void CloseCurrentNode()
		{
			if (this._currentnode.Closed)
			{
				return;
			}
			bool flag = false;
			HtmlNode dictionaryValueOrNull = Utilities.GetDictionaryValueOrNull<string, HtmlNode>(this.Lastnodes, this._currentnode.Name);
			if (dictionaryValueOrNull == null)
			{
				if (HtmlNode.IsClosedElement(this._currentnode.Name))
				{
					this._currentnode.CloseNode(this._currentnode, 0);
					if (this._lastparentnode != null)
					{
						HtmlNode htmlNode = null;
						Stack<HtmlNode> stack = new Stack<HtmlNode>();
						for (HtmlNode htmlNode2 = this._lastparentnode.LastChild; htmlNode2 != null; htmlNode2 = htmlNode2.PreviousSibling)
						{
							if (htmlNode2.Name == this._currentnode.Name && !htmlNode2.HasChildNodes)
							{
								htmlNode = htmlNode2;
								break;
							}
							stack.Push(htmlNode2);
						}
						if (htmlNode != null)
						{
							while (stack.Count != 0)
							{
								HtmlNode htmlNode3 = stack.Pop();
								this._lastparentnode.RemoveChild(htmlNode3);
								htmlNode.AppendChild(htmlNode3);
							}
						}
						else
						{
							this._lastparentnode.AppendChild(this._currentnode);
						}
					}
				}
				else if (HtmlNode.CanOverlapElement(this._currentnode.Name))
				{
					HtmlNode htmlNode4 = this.CreateNode(HtmlNodeType.Text, this._currentnode._outerstartindex);
					htmlNode4._outerlength = this._currentnode._outerlength;
					((HtmlTextNode)htmlNode4).Text = ((HtmlTextNode)htmlNode4).Text.ToLower();
					if (this._lastparentnode != null)
					{
						this._lastparentnode.AppendChild(htmlNode4);
					}
				}
				else if (HtmlNode.IsEmptyElement(this._currentnode.Name))
				{
					this.AddError(HtmlParseErrorCode.EndTagNotRequired, this._currentnode._line, this._currentnode._lineposition, this._currentnode._streamposition, this._currentnode.OuterHtml, "End tag </" + this._currentnode.Name + "> is not required");
				}
				else
				{
					this.AddError(HtmlParseErrorCode.TagNotOpened, this._currentnode._line, this._currentnode._lineposition, this._currentnode._streamposition, this._currentnode.OuterHtml, "Start tag <" + this._currentnode.Name + "> was not found");
					flag = true;
				}
			}
			else
			{
				if (this.OptionFixNestedTags && this.FindResetterNodes(dictionaryValueOrNull, this.GetResetters(this._currentnode.Name)))
				{
					this.AddError(HtmlParseErrorCode.EndTagInvalidHere, this._currentnode._line, this._currentnode._lineposition, this._currentnode._streamposition, this._currentnode.OuterHtml, "End tag </" + this._currentnode.Name + "> invalid here");
					flag = true;
				}
				if (!flag)
				{
					this.Lastnodes[this._currentnode.Name] = dictionaryValueOrNull._prevwithsamename;
					dictionaryValueOrNull.CloseNode(this._currentnode, 0);
				}
			}
			if (!flag && this._lastparentnode != null && (!HtmlNode.IsClosedElement(this._currentnode.Name) || this._currentnode._starttag))
			{
				this.UpdateLastParentNode();
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000378F File Offset: 0x0000198F
		private string CurrentNodeName()
		{
			return this.Text.Substring(this._currentnode._namestartindex, this._currentnode._namelength);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x000037B4 File Offset: 0x000019B4
		private void DecrementPosition()
		{
			this._index--;
			if (this._lineposition == 1)
			{
				this._lineposition = this._maxlineposition;
				this._line--;
				return;
			}
			this._lineposition--;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00003804 File Offset: 0x00001A04
		private HtmlNode FindResetterNode(HtmlNode node, string name)
		{
			HtmlNode dictionaryValueOrNull = Utilities.GetDictionaryValueOrNull<string, HtmlNode>(this.Lastnodes, name);
			if (dictionaryValueOrNull == null)
			{
				return null;
			}
			if (dictionaryValueOrNull.Closed)
			{
				return null;
			}
			if (dictionaryValueOrNull._streamposition < node._streamposition)
			{
				return null;
			}
			return dictionaryValueOrNull;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00003840 File Offset: 0x00001A40
		private bool FindResetterNodes(HtmlNode node, string[] names)
		{
			if (names == null)
			{
				return false;
			}
			for (int i = 0; i < names.Length; i++)
			{
				if (this.FindResetterNode(node, names[i]) != null)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00003870 File Offset: 0x00001A70
		private void FixNestedTag(string name, string[] resetters)
		{
			if (resetters == null)
			{
				return;
			}
			HtmlNode dictionaryValueOrNull = Utilities.GetDictionaryValueOrNull<string, HtmlNode>(this.Lastnodes, this._currentnode.Name);
			if (dictionaryValueOrNull == null || this.Lastnodes[name].Closed)
			{
				return;
			}
			if (this.FindResetterNodes(dictionaryValueOrNull, resetters))
			{
				return;
			}
			HtmlNode htmlNode = new HtmlNode(dictionaryValueOrNull.NodeType, this, -1);
			htmlNode._endnode = htmlNode;
			dictionaryValueOrNull.CloseNode(htmlNode, 0);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000038D8 File Offset: 0x00001AD8
		private void FixNestedTags()
		{
			if (!this._currentnode._starttag)
			{
				return;
			}
			string text = this.CurrentNodeName();
			this.FixNestedTag(text, this.GetResetters(text));
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00003908 File Offset: 0x00001B08
		private string[] GetResetters(string name)
		{
			if (name == "li")
			{
				return new string[] { "ul", "ol" };
			}
			if (name == "tr")
			{
				return new string[] { "table" };
			}
			if (!(name == "th") && !(name == "td"))
			{
				return null;
			}
			return new string[] { "tr", "table" };
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000398C File Offset: 0x00001B8C
		private void IncrementPosition()
		{
			if (this._crc32 != null)
			{
				this._crc32.AddToCRC32(this._c);
			}
			this._index++;
			this._maxlineposition = this._lineposition;
			if (this._c == 10)
			{
				this._lineposition = 1;
				this._line++;
				return;
			}
			this._lineposition++;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x000039FC File Offset: 0x00001BFC
		private bool IsValidTag()
		{
			return this._c == 60 && this._index < this.Text.Length && (char.IsLetter(this.Text[this._index]) || this.Text[this._index] == '/' || this.Text[this._index] == '!' || this.Text[this._index] == '%');
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00003A84 File Offset: 0x00001C84
		private bool NewCheck()
		{
			if (this._c != 60 || !this.IsValidTag())
			{
				return false;
			}
			if (this._index < this.Text.Length && this.Text[this._index] == '%')
			{
				if (this.DisableServerSideCode)
				{
					return false;
				}
				HtmlDocument.ParseState state = this._state;
				if (state != HtmlDocument.ParseState.WhichTag)
				{
					if (state != HtmlDocument.ParseState.BetweenAttributes)
					{
						if (state == HtmlDocument.ParseState.AttributeAfterEquals)
						{
							this.PushAttributeValueStart(this._index - 1);
						}
					}
					else
					{
						this.PushAttributeNameStart(this._index - 1);
					}
				}
				else
				{
					this.PushNodeNameStart(true, this._index - 1);
					this._state = HtmlDocument.ParseState.Tag;
				}
				this._oldstate = this._state;
				this._state = HtmlDocument.ParseState.ServerSideCode;
				return true;
			}
			else
			{
				if (!this.PushNodeEnd(this._index - 1, true))
				{
					this._index = this.Text.Length;
					return true;
				}
				this._state = HtmlDocument.ParseState.WhichTag;
				if (this._index - 1 <= this.Text.Length - 2 && this.Text[this._index] == '!')
				{
					this.PushNodeStart(HtmlNodeType.Comment, this._index - 1);
					this.PushNodeNameStart(true, this._index);
					this.PushNodeNameEnd(this._index + 1);
					this._state = HtmlDocument.ParseState.Comment;
					if (this._index < this.Text.Length - 2)
					{
						if (this.Text[this._index + 1] == '-' && this.Text[this._index + 2] == '-')
						{
							this._fullcomment = true;
						}
						else
						{
							this._fullcomment = false;
						}
					}
					return true;
				}
				this.PushNodeStart(HtmlNodeType.Element, this._index - 1);
				return true;
			}
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00003C2C File Offset: 0x00001E2C
		private void Parse()
		{
			int num = 0;
			if (this.OptionComputeChecksum)
			{
				this._crc32 = new Crc32();
			}
			this.Lastnodes = new Dictionary<string, HtmlNode>();
			this._c = 0;
			this._fullcomment = false;
			this._parseerrors = new List<HtmlParseError>();
			this._line = 1;
			this._lineposition = 1;
			this._maxlineposition = 1;
			this._state = HtmlDocument.ParseState.Text;
			this._oldstate = this._state;
			this._documentnode._innerlength = this.Text.Length;
			this._documentnode._outerlength = this.Text.Length;
			this._remainderOffset = this.Text.Length;
			this._lastparentnode = this._documentnode;
			this._currentnode = this.CreateNode(HtmlNodeType.Text, 0);
			this._currentattribute = null;
			this._index = 0;
			this.PushNodeStart(HtmlNodeType.Text, 0);
			while (this._index < this.Text.Length)
			{
				this._c = (int)this.Text[this._index];
				this.IncrementPosition();
				switch (this._state)
				{
				case HtmlDocument.ParseState.Text:
					if (this.NewCheck())
					{
					}
					break;
				case HtmlDocument.ParseState.WhichTag:
					if (!this.NewCheck())
					{
						if (this._c == 47)
						{
							this.PushNodeNameStart(false, this._index);
						}
						else
						{
							this.PushNodeNameStart(true, this._index - 1);
							this.DecrementPosition();
						}
						this._state = HtmlDocument.ParseState.Tag;
					}
					break;
				case HtmlDocument.ParseState.Tag:
					if (!this.NewCheck())
					{
						if (HtmlDocument.IsWhiteSpace(this._c))
						{
							if (this.IsParentImplicitEnd())
							{
								this.CloseParentImplicitEnd();
							}
							if (this.IsParentExplicitEnd())
							{
								this.CloseParentExplicitEnd();
							}
							this.PushNodeNameEnd(this._index - 1);
							if (this._state == HtmlDocument.ParseState.Tag)
							{
								this._state = HtmlDocument.ParseState.BetweenAttributes;
							}
						}
						else if (this._c == 47)
						{
							if (this.IsParentImplicitEnd())
							{
								this.CloseParentImplicitEnd();
							}
							if (this.IsParentExplicitEnd())
							{
								this.CloseParentExplicitEnd();
							}
							this.PushNodeNameEnd(this._index - 1);
							if (this._state == HtmlDocument.ParseState.Tag)
							{
								this._state = HtmlDocument.ParseState.EmptyTag;
							}
						}
						else if (this._c == 62)
						{
							if (this.IsParentImplicitEnd())
							{
								this.CloseParentImplicitEnd();
							}
							if (this.IsParentExplicitEnd())
							{
								this.CloseParentExplicitEnd();
							}
							this.PushNodeNameEnd(this._index - 1);
							if (this._state == HtmlDocument.ParseState.Tag)
							{
								if (!this.PushNodeEnd(this._index, false))
								{
									this._index = this.Text.Length;
								}
								else if (this._state == HtmlDocument.ParseState.Tag)
								{
									this._state = HtmlDocument.ParseState.Text;
									this.PushNodeStart(HtmlNodeType.Text, this._index);
								}
							}
						}
					}
					break;
				case HtmlDocument.ParseState.BetweenAttributes:
					if (!this.NewCheck() && !HtmlDocument.IsWhiteSpace(this._c))
					{
						if (this._c == 47 || this._c == 63)
						{
							this._state = HtmlDocument.ParseState.EmptyTag;
						}
						else if (this._c == 62)
						{
							if (!this.PushNodeEnd(this._index, false))
							{
								this._index = this.Text.Length;
							}
							else if (this._state == HtmlDocument.ParseState.BetweenAttributes)
							{
								this._state = HtmlDocument.ParseState.Text;
								this.PushNodeStart(HtmlNodeType.Text, this._index);
							}
						}
						else
						{
							this.PushAttributeNameStart(this._index - 1);
							this._state = HtmlDocument.ParseState.AttributeName;
						}
					}
					break;
				case HtmlDocument.ParseState.EmptyTag:
					if (!this.NewCheck())
					{
						if (this._c == 62)
						{
							if (!this.PushNodeEnd(this._index, true))
							{
								this._index = this.Text.Length;
							}
							else if (this._state == HtmlDocument.ParseState.EmptyTag)
							{
								this._state = HtmlDocument.ParseState.Text;
								this.PushNodeStart(HtmlNodeType.Text, this._index);
							}
						}
						else if (!HtmlDocument.IsWhiteSpace(this._c))
						{
							this.DecrementPosition();
							this._state = HtmlDocument.ParseState.BetweenAttributes;
						}
						else
						{
							this._state = HtmlDocument.ParseState.BetweenAttributes;
						}
					}
					break;
				case HtmlDocument.ParseState.AttributeName:
					if (!this.NewCheck())
					{
						if (HtmlDocument.IsWhiteSpace(this._c))
						{
							this.PushAttributeNameEnd(this._index - 1);
							this._state = HtmlDocument.ParseState.AttributeBeforeEquals;
						}
						else if (this._c == 61)
						{
							this.PushAttributeNameEnd(this._index - 1);
							this._state = HtmlDocument.ParseState.AttributeAfterEquals;
						}
						else if (this._c == 62)
						{
							this.PushAttributeNameEnd(this._index - 1);
							if (!this.PushNodeEnd(this._index, false))
							{
								this._index = this.Text.Length;
							}
							else if (this._state == HtmlDocument.ParseState.AttributeName)
							{
								this._state = HtmlDocument.ParseState.Text;
								this.PushNodeStart(HtmlNodeType.Text, this._index);
							}
						}
					}
					break;
				case HtmlDocument.ParseState.AttributeBeforeEquals:
					if (!this.NewCheck() && !HtmlDocument.IsWhiteSpace(this._c))
					{
						if (this._c == 62)
						{
							if (!this.PushNodeEnd(this._index, false))
							{
								this._index = this.Text.Length;
							}
							else if (this._state == HtmlDocument.ParseState.AttributeBeforeEquals)
							{
								this._state = HtmlDocument.ParseState.Text;
								this.PushNodeStart(HtmlNodeType.Text, this._index);
							}
						}
						else if (this._c == 61)
						{
							this._state = HtmlDocument.ParseState.AttributeAfterEquals;
						}
						else
						{
							this._state = HtmlDocument.ParseState.BetweenAttributes;
							this.DecrementPosition();
						}
					}
					break;
				case HtmlDocument.ParseState.AttributeAfterEquals:
					if (!this.NewCheck() && !HtmlDocument.IsWhiteSpace(this._c))
					{
						if (this._c == 39 || this._c == 34)
						{
							this._state = HtmlDocument.ParseState.QuotedAttributeValue;
							this.PushAttributeValueStart(this._index, this._c);
							num = this._c;
						}
						else if (this._c == 62)
						{
							if (!this.PushNodeEnd(this._index, false))
							{
								this._index = this.Text.Length;
							}
							else if (this._state == HtmlDocument.ParseState.AttributeAfterEquals)
							{
								this._state = HtmlDocument.ParseState.Text;
								this.PushNodeStart(HtmlNodeType.Text, this._index);
							}
						}
						else
						{
							this.PushAttributeValueStart(this._index - 1);
							this._state = HtmlDocument.ParseState.AttributeValue;
						}
					}
					break;
				case HtmlDocument.ParseState.AttributeValue:
					if (!this.NewCheck())
					{
						if (HtmlDocument.IsWhiteSpace(this._c))
						{
							this.PushAttributeValueEnd(this._index - 1);
							this._state = HtmlDocument.ParseState.BetweenAttributes;
						}
						else if (this._c == 62)
						{
							this.PushAttributeValueEnd(this._index - 1);
							if (!this.PushNodeEnd(this._index, false))
							{
								this._index = this.Text.Length;
							}
							else if (this._state == HtmlDocument.ParseState.AttributeValue)
							{
								this._state = HtmlDocument.ParseState.Text;
								this.PushNodeStart(HtmlNodeType.Text, this._index);
							}
						}
					}
					break;
				case HtmlDocument.ParseState.Comment:
					if (this._c == 62 && (!this._fullcomment || (this.Text[this._index - 2] == '-' && this.Text[this._index - 3] == '-')))
					{
						if (!this.PushNodeEnd(this._index, false))
						{
							this._index = this.Text.Length;
						}
						else
						{
							this._state = HtmlDocument.ParseState.Text;
							this.PushNodeStart(HtmlNodeType.Text, this._index);
						}
					}
					break;
				case HtmlDocument.ParseState.QuotedAttributeValue:
					if (this._c == num)
					{
						this.PushAttributeValueEnd(this._index - 1);
						this._state = HtmlDocument.ParseState.BetweenAttributes;
					}
					else if (this._c == 60 && this._index < this.Text.Length && this.Text[this._index] == '%')
					{
						this._oldstate = this._state;
						this._state = HtmlDocument.ParseState.ServerSideCode;
					}
					break;
				case HtmlDocument.ParseState.ServerSideCode:
					if (this._c == 37 && this._index < this.Text.Length && this.Text[this._index] == '>')
					{
						HtmlDocument.ParseState oldstate = this._oldstate;
						if (oldstate != HtmlDocument.ParseState.BetweenAttributes)
						{
							if (oldstate == HtmlDocument.ParseState.AttributeAfterEquals)
							{
								this._state = HtmlDocument.ParseState.AttributeValue;
							}
							else
							{
								this._state = this._oldstate;
							}
						}
						else
						{
							this.PushAttributeNameEnd(this._index + 1);
							this._state = HtmlDocument.ParseState.BetweenAttributes;
						}
						this.IncrementPosition();
					}
					break;
				case HtmlDocument.ParseState.PcData:
					if (this._currentnode._namelength + 3 <= this.Text.Length - (this._index - 1) && string.Compare(this.Text.Substring(this._index - 1, this._currentnode._namelength + 2), "</" + this._currentnode.Name, StringComparison.OrdinalIgnoreCase) == 0)
					{
						int num2 = (int)this.Text[this._index - 1 + 2 + this._currentnode.Name.Length];
						if (num2 == 62 || HtmlDocument.IsWhiteSpace(num2))
						{
							HtmlNode htmlNode = this.CreateNode(HtmlNodeType.Text, this._currentnode._outerstartindex + this._currentnode._outerlength);
							htmlNode._outerlength = this._index - 1 - htmlNode._outerstartindex;
							this._currentnode.AppendChild(htmlNode);
							this.PushNodeStart(HtmlNodeType.Element, this._index - 1);
							this.PushNodeNameStart(false, this._index - 1 + 2);
							this._state = HtmlDocument.ParseState.Tag;
							this.IncrementPosition();
						}
					}
					break;
				}
			}
			if (this._currentnode._namestartindex > 0)
			{
				this.PushNodeNameEnd(this._index);
			}
			this.PushNodeEnd(this._index, false);
			this.Lastnodes.Clear();
		}

		// Token: 0x06000093 RID: 147 RVA: 0x000045A6 File Offset: 0x000027A6
		private void PushAttributeNameEnd(int index)
		{
			this._currentattribute._namelength = index - this._currentattribute._namestartindex;
			this._currentnode.Attributes.Append(this._currentattribute);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x000045D8 File Offset: 0x000027D8
		private void PushAttributeNameStart(int index)
		{
			this._currentattribute = this.CreateAttribute();
			this._currentattribute._namestartindex = index;
			this._currentattribute.Line = this._line;
			this._currentattribute._lineposition = this._lineposition;
			this._currentattribute._streamposition = index;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000462B File Offset: 0x0000282B
		private void PushAttributeValueEnd(int index)
		{
			this._currentattribute._valuelength = index - this._currentattribute._valuestartindex;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00004645 File Offset: 0x00002845
		private void PushAttributeValueStart(int index)
		{
			this.PushAttributeValueStart(index, 0);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00004650 File Offset: 0x00002850
		private bool IsParentImplicitEnd()
		{
			if (!this._currentnode._starttag)
			{
				return false;
			}
			bool flag = false;
			string name = this._lastparentnode.Name;
			string text = this.Text.Substring(this._currentnode._namestartindex, this._index - this._currentnode._namestartindex - 1);
			if (!(name == "a"))
			{
				if (!(name == "dd"))
				{
					if (!(name == "dt"))
					{
						if (!(name == "p"))
						{
							if (name == "option")
							{
								flag = text == "option";
							}
						}
						else
						{
							flag = text == "p";
						}
					}
					else
					{
						flag = text == "dt" || text == "dd";
					}
				}
				else
				{
					flag = text == "dt" || text == "dd";
				}
			}
			else
			{
				flag = text == "a";
			}
			return flag;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00004750 File Offset: 0x00002950
		private bool IsParentExplicitEnd()
		{
			if (!this._currentnode._starttag)
			{
				return false;
			}
			bool flag = false;
			string name = this._lastparentnode.Name;
			string text = this.Text.Substring(this._currentnode._namestartindex, this._index - this._currentnode._namestartindex - 1);
			if (!(name == "title"))
			{
				if (!(name == "h1"))
				{
					if (!(name == "h2"))
					{
						if (!(name == "h3"))
						{
							if (!(name == "h4"))
							{
								if (name == "h5")
								{
									flag = text == "h1" || text == "h2" || text == "h3" || text == "h4";
								}
							}
							else
							{
								flag = text == "h1" || text == "h2" || text == "h3" || text == "h5";
							}
						}
						else
						{
							flag = text == "h1" || text == "h2" || text == "h4" || text == "h5";
						}
					}
					else
					{
						flag = text == "h1" || text == "h3" || text == "h4" || text == "h5";
					}
				}
				else
				{
					flag = text == "h2" || text == "h3" || text == "h4" || text == "h5";
				}
			}
			else
			{
				flag = text == "title";
			}
			return flag;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00004934 File Offset: 0x00002B34
		private void CloseParentImplicitEnd()
		{
			HtmlNode htmlNode = new HtmlNode(this._lastparentnode.NodeType, this, -1);
			htmlNode._endnode = htmlNode;
			htmlNode._isImplicitEnd = true;
			this._lastparentnode._isImplicitEnd = true;
			this._lastparentnode.CloseNode(htmlNode, 0);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000497C File Offset: 0x00002B7C
		private void CloseParentExplicitEnd()
		{
			HtmlNode htmlNode = new HtmlNode(this._lastparentnode.NodeType, this, -1);
			htmlNode._endnode = htmlNode;
			this._lastparentnode.CloseNode(htmlNode, 0);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000049B0 File Offset: 0x00002BB0
		private void PushAttributeValueStart(int index, int quote)
		{
			this._currentattribute._valuestartindex = index;
			if (quote == 39)
			{
				this._currentattribute.QuoteType = AttributeValueQuote.SingleQuote;
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000049D0 File Offset: 0x00002BD0
		private bool PushNodeEnd(int index, bool close)
		{
			this._currentnode._outerlength = index - this._currentnode._outerstartindex;
			if (this._currentnode._nodetype == HtmlNodeType.Text || this._currentnode._nodetype == HtmlNodeType.Comment)
			{
				if (this._currentnode._outerlength > 0)
				{
					this._currentnode._innerlength = this._currentnode._outerlength;
					this._currentnode._innerstartindex = this._currentnode._outerstartindex;
					if (this._lastparentnode != null)
					{
						this._lastparentnode.AppendChild(this._currentnode);
					}
				}
			}
			else if (this._currentnode._starttag && this._lastparentnode != this._currentnode)
			{
				if (this._lastparentnode != null)
				{
					this._lastparentnode.AppendChild(this._currentnode);
				}
				this.ReadDocumentEncoding(this._currentnode);
				HtmlNode dictionaryValueOrNull = Utilities.GetDictionaryValueOrNull<string, HtmlNode>(this.Lastnodes, this._currentnode.Name);
				this._currentnode._prevwithsamename = dictionaryValueOrNull;
				this.Lastnodes[this._currentnode.Name] = this._currentnode;
				if (this._currentnode.NodeType == HtmlNodeType.Document || this._currentnode.NodeType == HtmlNodeType.Element)
				{
					this._lastparentnode = this._currentnode;
				}
				if (HtmlNode.IsCDataElement(this.CurrentNodeName()))
				{
					this._state = HtmlDocument.ParseState.PcData;
					return true;
				}
				if (HtmlNode.IsClosedElement(this._currentnode.Name) || HtmlNode.IsEmptyElement(this._currentnode.Name))
				{
					close = true;
				}
			}
			if (close || !this._currentnode._starttag)
			{
				if (this.OptionStopperNodeName != null && this._remainder == null && string.Compare(this._currentnode.Name, this.OptionStopperNodeName, StringComparison.OrdinalIgnoreCase) == 0)
				{
					this._remainderOffset = index;
					this._remainder = this.Text.Substring(this._remainderOffset);
					this.CloseCurrentNode();
					return false;
				}
				this.CloseCurrentNode();
			}
			return true;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004BC1 File Offset: 0x00002DC1
		private void PushNodeNameEnd(int index)
		{
			this._currentnode._namelength = index - this._currentnode._namestartindex;
			if (this.OptionFixNestedTags)
			{
				this.FixNestedTags();
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00004BE9 File Offset: 0x00002DE9
		private void PushNodeNameStart(bool starttag, int index)
		{
			this._currentnode._starttag = starttag;
			this._currentnode._namestartindex = index;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00004C04 File Offset: 0x00002E04
		private void PushNodeStart(HtmlNodeType type, int index)
		{
			this._currentnode = this.CreateNode(type, index);
			this._currentnode._line = this._line;
			this._currentnode._lineposition = this._lineposition;
			if (type == HtmlNodeType.Element)
			{
				this._currentnode._lineposition--;
			}
			this._currentnode._streamposition = index;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004C64 File Offset: 0x00002E64
		private void ReadDocumentEncoding(HtmlNode node)
		{
			if (!this.OptionReadEncoding)
			{
				return;
			}
			if (node._namelength != 4)
			{
				return;
			}
			if (node.Name != "meta")
			{
				return;
			}
			HtmlAttribute htmlAttribute = node.Attributes["http-equiv"];
			if (htmlAttribute == null)
			{
				return;
			}
			if (string.Compare(htmlAttribute.Value, "content-type", StringComparison.OrdinalIgnoreCase) != 0)
			{
				return;
			}
			HtmlAttribute htmlAttribute2 = node.Attributes["content"];
			if (htmlAttribute2 != null)
			{
				string text = NameValuePairList.GetNameValuePairsValue(htmlAttribute2.Value, "charset");
				if (!string.IsNullOrEmpty(text))
				{
					if (string.Equals(text, "utf8", StringComparison.OrdinalIgnoreCase))
					{
						text = "utf-8";
					}
					try
					{
						this._declaredencoding = Encoding.GetEncoding(text);
					}
					catch (ArgumentException)
					{
						this._declaredencoding = null;
					}
					if (this._onlyDetectEncoding)
					{
						throw new EncodingFoundException(this._declaredencoding);
					}
					if (this._streamencoding != null && this._declaredencoding != null && this._declaredencoding.CodePage != this._streamencoding.CodePage)
					{
						this.AddError(HtmlParseErrorCode.CharsetMismatch, this._line, this._lineposition, this._index, node.OuterHtml, "Encoding mismatch between StreamEncoding: " + this._streamencoding.WebName + " and DeclaredEncoding: " + this._declaredencoding.WebName);
					}
				}
			}
		}

		/// <summary>
		/// Detects the encoding of an HTML document from a file first, and then loads the file.
		/// </summary>
		/// <param name="path">The complete file path to be read.</param>
		// Token: 0x060000A1 RID: 161 RVA: 0x00004DB0 File Offset: 0x00002FB0
		public void DetectEncodingAndLoad(string path)
		{
			this.DetectEncodingAndLoad(path, true);
		}

		/// <summary>
		/// Detects the encoding of an HTML document from a file first, and then loads the file.
		/// </summary>
		/// <param name="path">The complete file path to be read. May not be null.</param>
		/// <param name="detectEncoding">true to detect encoding, false otherwise.</param>
		// Token: 0x060000A2 RID: 162 RVA: 0x00004DBC File Offset: 0x00002FBC
		public void DetectEncodingAndLoad(string path, bool detectEncoding)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			Encoding encoding;
			if (detectEncoding)
			{
				encoding = this.DetectEncoding(path);
			}
			else
			{
				encoding = null;
			}
			if (encoding == null)
			{
				this.Load(path);
				return;
			}
			this.Load(path, encoding);
		}

		/// <summary>
		/// Detects the encoding of an HTML file.
		/// </summary>
		/// <param name="path">Path for the file containing the HTML document to detect. May not be null.</param>
		/// <returns>The detected encoding.</returns>
		// Token: 0x060000A3 RID: 163 RVA: 0x00004DFC File Offset: 0x00002FFC
		public Encoding DetectEncoding(string path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			Encoding encoding;
			using (StreamReader streamReader = new StreamReader(path, this.OptionDefaultStreamEncoding))
			{
				encoding = this.DetectEncoding(streamReader);
			}
			return encoding;
		}

		/// <summary>
		/// Loads an HTML document from a file.
		/// </summary>
		/// <param name="path">The complete file path to be read. May not be null.</param>
		// Token: 0x060000A4 RID: 164 RVA: 0x00004E4C File Offset: 0x0000304C
		public void Load(string path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			using (StreamReader streamReader = new StreamReader(path, this.OptionDefaultStreamEncoding))
			{
				this.Load(streamReader);
			}
		}

		/// <summary>
		/// Loads an HTML document from a file.
		/// </summary>
		/// <param name="path">The complete file path to be read. May not be null.</param>
		/// <param name="detectEncodingFromByteOrderMarks">Indicates whether to look for byte order marks at the beginning of the file.</param>
		// Token: 0x060000A5 RID: 165 RVA: 0x00004E98 File Offset: 0x00003098
		public void Load(string path, bool detectEncodingFromByteOrderMarks)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			using (StreamReader streamReader = new StreamReader(path, detectEncodingFromByteOrderMarks))
			{
				this.Load(streamReader);
			}
		}

		/// <summary>
		/// Loads an HTML document from a file.
		/// </summary>
		/// <param name="path">The complete file path to be read. May not be null.</param>
		/// <param name="encoding">The character encoding to use. May not be null.</param>
		// Token: 0x060000A6 RID: 166 RVA: 0x00004EE0 File Offset: 0x000030E0
		public void Load(string path, Encoding encoding)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (encoding == null)
			{
				throw new ArgumentNullException("encoding");
			}
			using (StreamReader streamReader = new StreamReader(path, encoding))
			{
				this.Load(streamReader);
			}
		}

		/// <summary>
		/// Loads an HTML document from a file.
		/// </summary>
		/// <param name="path">The complete file path to be read. May not be null.</param>
		/// <param name="encoding">The character encoding to use. May not be null.</param>
		/// <param name="detectEncodingFromByteOrderMarks">Indicates whether to look for byte order marks at the beginning of the file.</param>
		// Token: 0x060000A7 RID: 167 RVA: 0x00004F34 File Offset: 0x00003134
		public void Load(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (encoding == null)
			{
				throw new ArgumentNullException("encoding");
			}
			using (StreamReader streamReader = new StreamReader(path, encoding, detectEncodingFromByteOrderMarks))
			{
				this.Load(streamReader);
			}
		}

		/// <summary>
		/// Loads an HTML document from a file.
		/// </summary>
		/// <param name="path">The complete file path to be read. May not be null.</param>
		/// <param name="encoding">The character encoding to use. May not be null.</param>
		/// <param name="detectEncodingFromByteOrderMarks">Indicates whether to look for byte order marks at the beginning of the file.</param>
		/// <param name="buffersize">The minimum buffer size.</param>
		// Token: 0x060000A8 RID: 168 RVA: 0x00004F8C File Offset: 0x0000318C
		public void Load(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks, int buffersize)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (encoding == null)
			{
				throw new ArgumentNullException("encoding");
			}
			using (StreamReader streamReader = new StreamReader(path, encoding, detectEncodingFromByteOrderMarks, buffersize))
			{
				this.Load(streamReader);
			}
		}

		/// <summary>
		/// Saves the mixed document to the specified file.
		/// </summary>
		/// <param name="filename">The location of the file where you want to save the document.</param>
		// Token: 0x060000A9 RID: 169 RVA: 0x00004FE4 File Offset: 0x000031E4
		public void Save(string filename)
		{
			using (StreamWriter streamWriter = new StreamWriter(filename, false, this.GetOutEncoding()))
			{
				this.Save(streamWriter);
			}
		}

		/// <summary>
		/// Saves the mixed document to the specified file.
		/// </summary>
		/// <param name="filename">The location of the file where you want to save the document. May not be null.</param>
		/// <param name="encoding">The character encoding to use. May not be null.</param>
		// Token: 0x060000AA RID: 170 RVA: 0x00005024 File Offset: 0x00003224
		public void Save(string filename, Encoding encoding)
		{
			if (filename == null)
			{
				throw new ArgumentNullException("filename");
			}
			if (encoding == null)
			{
				throw new ArgumentNullException("encoding");
			}
			using (StreamWriter streamWriter = new StreamWriter(filename, false, encoding))
			{
				this.Save(streamWriter);
			}
		}

		/// <summary>
		/// Creates a new XPathNavigator object for navigating this HTML document.
		/// </summary>
		/// <returns>An XPathNavigator object. The XPathNavigator is positioned on the root of the document.</returns>
		// Token: 0x060000AB RID: 171 RVA: 0x0000507C File Offset: 0x0000327C
		public XPathNavigator CreateNavigator()
		{
			return new HtmlNodeNavigator(this, this._documentnode);
		}

		/// <summary>True to disable, false to enable the behavaior tag p.</summary>
		// Token: 0x04000018 RID: 24
		public static bool DisableBehavaiorTagP;

		/// <summary>
		/// Defines the max level we would go deep into the html document
		/// </summary>
		// Token: 0x04000019 RID: 25
		private static int _maxDepthLevel = int.MaxValue;

		// Token: 0x0400001A RID: 26
		private int _c;

		// Token: 0x0400001B RID: 27
		private Crc32 _crc32;

		// Token: 0x0400001C RID: 28
		private HtmlAttribute _currentattribute;

		// Token: 0x0400001D RID: 29
		private HtmlNode _currentnode;

		// Token: 0x0400001E RID: 30
		private Encoding _declaredencoding;

		// Token: 0x0400001F RID: 31
		private HtmlNode _documentnode;

		// Token: 0x04000020 RID: 32
		private bool _fullcomment;

		// Token: 0x04000021 RID: 33
		private int _index;

		// Token: 0x04000022 RID: 34
		internal Dictionary<string, HtmlNode> Lastnodes = new Dictionary<string, HtmlNode>();

		// Token: 0x04000023 RID: 35
		private HtmlNode _lastparentnode;

		// Token: 0x04000024 RID: 36
		private int _line;

		// Token: 0x04000025 RID: 37
		private int _lineposition;

		// Token: 0x04000026 RID: 38
		private int _maxlineposition;

		// Token: 0x04000027 RID: 39
		internal Dictionary<string, HtmlNode> Nodesid;

		// Token: 0x04000028 RID: 40
		private HtmlDocument.ParseState _oldstate;

		// Token: 0x04000029 RID: 41
		private bool _onlyDetectEncoding;

		// Token: 0x0400002A RID: 42
		internal Dictionary<int, HtmlNode> Openednodes;

		// Token: 0x0400002B RID: 43
		private List<HtmlParseError> _parseerrors = new List<HtmlParseError>();

		// Token: 0x0400002C RID: 44
		private string _remainder;

		// Token: 0x0400002D RID: 45
		private int _remainderOffset;

		// Token: 0x0400002E RID: 46
		private HtmlDocument.ParseState _state;

		// Token: 0x0400002F RID: 47
		private Encoding _streamencoding;

		// Token: 0x04000030 RID: 48
		internal string Text;

		/// <summary>True to stay backward compatible with previous version of HAP. This option does not guarantee 100% compatibility.</summary>
		// Token: 0x04000031 RID: 49
		public bool BackwardCompatibility = true;

		/// <summary>
		/// Adds Debugging attributes to node. Default is false.
		/// </summary>
		// Token: 0x04000032 RID: 50
		public bool OptionAddDebuggingAttributes;

		/// <summary>
		/// Defines if closing for non closed nodes must be done at the end or directly in the document.
		/// Setting this to true can actually change how browsers render the page. Default is false.
		/// </summary>
		// Token: 0x04000033 RID: 51
		public bool OptionAutoCloseOnEnd;

		/// <summary>
		/// Defines if non closed nodes will be checked at the end of parsing. Default is true.
		/// </summary>
		// Token: 0x04000034 RID: 52
		public bool OptionCheckSyntax = true;

		/// <summary>
		/// Defines if a checksum must be computed for the document while parsing. Default is false.
		/// </summary>
		// Token: 0x04000035 RID: 53
		public bool OptionComputeChecksum;

		/// <summary>
		/// Defines if SelectNodes method will return null or empty collection when no node matched the XPath expression.
		/// Setting this to true will return empty collection and false will return null. Default is false.
		/// </summary>
		// Token: 0x04000036 RID: 54
		public bool OptionEmptyCollection;

		/// <summary>True to disable, false to enable the server side code.</summary>
		// Token: 0x04000037 RID: 55
		public bool DisableServerSideCode;

		/// <summary>
		/// Defines the default stream encoding to use. Default is System.Text.Encoding.Default.
		/// </summary>
		// Token: 0x04000038 RID: 56
		public Encoding OptionDefaultStreamEncoding;

		/// <summary>
		/// Defines if source text must be extracted while parsing errors.
		/// If the document has a lot of errors, or cascading errors, parsing performance can be dramatically affected if set to true.
		/// Default is false.
		/// </summary>
		// Token: 0x04000039 RID: 57
		public bool OptionExtractErrorSourceText;

		/// <summary>
		/// Defines the maximum length of source text or parse errors. Default is 100.
		/// </summary>
		// Token: 0x0400003A RID: 58
		public int OptionExtractErrorSourceTextMaxLength = 100;

		/// <summary>
		/// Defines if LI, TR, TH, TD tags must be partially fixed when nesting errors are detected. Default is false.
		/// </summary>
		// Token: 0x0400003B RID: 59
		public bool OptionFixNestedTags;

		/// <summary>
		/// Defines if output must conform to XML, instead of HTML.
		/// </summary>
		// Token: 0x0400003C RID: 60
		public bool OptionOutputAsXml;

		/// <summary>
		/// Defines if attribute value output must be optimized (not bound with double quotes if it is possible). Default is false.
		/// </summary>
		// Token: 0x0400003D RID: 61
		public bool OptionOutputOptimizeAttributeValues;

		/// <summary>
		/// Defines if name must be output with it's original case. Useful for asp.net tags and attributes
		/// </summary>
		// Token: 0x0400003E RID: 62
		public bool OptionOutputOriginalCase;

		/// <summary>
		/// Defines if name must be output in uppercase. Default is false.
		/// </summary>
		// Token: 0x0400003F RID: 63
		public bool OptionOutputUpperCase;

		/// <summary>
		/// Defines if declared encoding must be read from the document.
		/// Declared encoding is determined using the meta http-equiv="content-type" content="text/html;charset=XXXXX" html node.
		/// Default is true.
		/// </summary>
		// Token: 0x04000040 RID: 64
		public bool OptionReadEncoding = true;

		/// <summary>
		/// Defines the name of a node that will throw the StopperNodeException when found as an end node. Default is null.
		/// </summary>
		// Token: 0x04000041 RID: 65
		public string OptionStopperNodeName;

		/// <summary>
		/// Defines if the 'id' attribute must be specifically used. Default is true.
		/// </summary>
		// Token: 0x04000042 RID: 66
		public bool OptionUseIdAttribute = true;

		/// <summary>
		/// Defines if empty nodes must be written as closed during output. Default is false.
		/// </summary>
		// Token: 0x04000043 RID: 67
		public bool OptionWriteEmptyNodes;

		// Token: 0x04000044 RID: 68
		internal static readonly string HtmlExceptionRefNotChild = "Reference node must be a child of this node";

		// Token: 0x04000045 RID: 69
		internal static readonly string HtmlExceptionUseIdAttributeFalse = "You need to set UseIdAttribute property to true to enable this feature";

		// Token: 0x04000046 RID: 70
		internal static readonly string HtmlExceptionClassDoesNotExist = "Class name doesn't exist";

		// Token: 0x04000047 RID: 71
		internal static readonly string HtmlExceptionClassExists = "Class name already exists";

		// Token: 0x02000025 RID: 37
		private enum ParseState
		{
			// Token: 0x040000C7 RID: 199
			Text,
			// Token: 0x040000C8 RID: 200
			WhichTag,
			// Token: 0x040000C9 RID: 201
			Tag,
			// Token: 0x040000CA RID: 202
			BetweenAttributes,
			// Token: 0x040000CB RID: 203
			EmptyTag,
			// Token: 0x040000CC RID: 204
			AttributeName,
			// Token: 0x040000CD RID: 205
			AttributeBeforeEquals,
			// Token: 0x040000CE RID: 206
			AttributeAfterEquals,
			// Token: 0x040000CF RID: 207
			AttributeValue,
			// Token: 0x040000D0 RID: 208
			Comment,
			// Token: 0x040000D1 RID: 209
			QuotedAttributeValue,
			// Token: 0x040000D2 RID: 210
			ServerSideCode,
			// Token: 0x040000D3 RID: 211
			PcData
		}
	}
}
