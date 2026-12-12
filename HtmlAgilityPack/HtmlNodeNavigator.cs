using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.XPath;

namespace HtmlAgilityPack
{
	/// <summary>
	/// Represents an HTML navigator on an HTML document seen as a data store.
	/// </summary>
	// Token: 0x02000010 RID: 16
	public class HtmlNodeNavigator : XPathNavigator
	{
		// Token: 0x0600014D RID: 333 RVA: 0x0000A902 File Offset: 0x00008B02
		internal HtmlNodeNavigator()
		{
			this.Reset();
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0000A928 File Offset: 0x00008B28
		internal HtmlNodeNavigator(HtmlDocument doc, HtmlNode currentNode)
		{
			if (currentNode == null)
			{
				throw new ArgumentNullException("currentNode");
			}
			if (currentNode.OwnerDocument != doc)
			{
				throw new ArgumentException(HtmlDocument.HtmlExceptionRefNotChild);
			}
			this._doc = doc;
			this.Reset();
			this._currentnode = currentNode;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0000A988 File Offset: 0x00008B88
		private HtmlNodeNavigator(HtmlNodeNavigator nav)
		{
			if (nav == null)
			{
				throw new ArgumentNullException("nav");
			}
			this._doc = nav._doc;
			this._currentnode = nav._currentnode;
			this._attindex = nav._attindex;
			this._nametable = nav._nametable;
		}

		/// <summary>
		/// Initializes a new instance of the HtmlNavigator and loads an HTML document from a stream.
		/// </summary>
		/// <param name="stream">The input stream.</param>
		// Token: 0x06000150 RID: 336 RVA: 0x0000A9EF File Offset: 0x00008BEF
		public HtmlNodeNavigator(Stream stream)
		{
			this._doc.Load(stream);
			this.Reset();
		}

		/// <summary>
		/// Initializes a new instance of the HtmlNavigator and loads an HTML document from a stream.
		/// </summary>
		/// <param name="stream">The input stream.</param>
		/// <param name="detectEncodingFromByteOrderMarks">Indicates whether to look for byte order marks at the beginning of the stream.</param>
		// Token: 0x06000151 RID: 337 RVA: 0x0000AA1F File Offset: 0x00008C1F
		public HtmlNodeNavigator(Stream stream, bool detectEncodingFromByteOrderMarks)
		{
			this._doc.Load(stream, detectEncodingFromByteOrderMarks);
			this.Reset();
		}

		/// <summary>
		/// Initializes a new instance of the HtmlNavigator and loads an HTML document from a stream.
		/// </summary>
		/// <param name="stream">The input stream.</param>
		/// <param name="encoding">The character encoding to use.</param>
		// Token: 0x06000152 RID: 338 RVA: 0x0000AA50 File Offset: 0x00008C50
		public HtmlNodeNavigator(Stream stream, Encoding encoding)
		{
			this._doc.Load(stream, encoding);
			this.Reset();
		}

		/// <summary>
		/// Initializes a new instance of the HtmlNavigator and loads an HTML document from a stream.
		/// </summary>
		/// <param name="stream">The input stream.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <param name="detectEncodingFromByteOrderMarks">Indicates whether to look for byte order marks at the beginning of the stream.</param>
		// Token: 0x06000153 RID: 339 RVA: 0x0000AA81 File Offset: 0x00008C81
		public HtmlNodeNavigator(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks)
		{
			this._doc.Load(stream, encoding, detectEncodingFromByteOrderMarks);
			this.Reset();
		}

		/// <summary>
		/// Initializes a new instance of the HtmlNavigator and loads an HTML document from a stream.
		/// </summary>
		/// <param name="stream">The input stream.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <param name="detectEncodingFromByteOrderMarks">Indicates whether to look for byte order marks at the beginning of the stream.</param>
		/// <param name="buffersize">The minimum buffer size.</param>
		// Token: 0x06000154 RID: 340 RVA: 0x0000AAB3 File Offset: 0x00008CB3
		public HtmlNodeNavigator(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int buffersize)
		{
			this._doc.Load(stream, encoding, detectEncodingFromByteOrderMarks, buffersize);
			this.Reset();
		}

		/// <summary>
		/// Initializes a new instance of the HtmlNavigator and loads an HTML document from a TextReader.
		/// </summary>
		/// <param name="reader">The TextReader used to feed the HTML data into the document.</param>
		// Token: 0x06000155 RID: 341 RVA: 0x0000AAE7 File Offset: 0x00008CE7
		public HtmlNodeNavigator(TextReader reader)
		{
			this._doc.Load(reader);
			this.Reset();
		}

		/// <summary>
		/// Initializes a new instance of the HtmlNavigator and loads an HTML document from a file.
		/// </summary>
		/// <param name="path">The complete file path to be read.</param>
		// Token: 0x06000156 RID: 342 RVA: 0x0000AB17 File Offset: 0x00008D17
		public HtmlNodeNavigator(string path)
		{
			this._doc.Load(path);
			this.Reset();
		}

		/// <summary>
		/// Initializes a new instance of the HtmlNavigator and loads an HTML document from a file.
		/// </summary>
		/// <param name="path">The complete file path to be read.</param>
		/// <param name="detectEncodingFromByteOrderMarks">Indicates whether to look for byte order marks at the beginning of the file.</param>
		// Token: 0x06000157 RID: 343 RVA: 0x0000AB47 File Offset: 0x00008D47
		public HtmlNodeNavigator(string path, bool detectEncodingFromByteOrderMarks)
		{
			this._doc.Load(path, detectEncodingFromByteOrderMarks);
			this.Reset();
		}

		/// <summary>
		/// Initializes a new instance of the HtmlNavigator and loads an HTML document from a file.
		/// </summary>
		/// <param name="path">The complete file path to be read.</param>
		/// <param name="encoding">The character encoding to use.</param>
		// Token: 0x06000158 RID: 344 RVA: 0x0000AB78 File Offset: 0x00008D78
		public HtmlNodeNavigator(string path, Encoding encoding)
		{
			this._doc.Load(path, encoding);
			this.Reset();
		}

		/// <summary>
		/// Initializes a new instance of the HtmlNavigator and loads an HTML document from a file.
		/// </summary>
		/// <param name="path">The complete file path to be read.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <param name="detectEncodingFromByteOrderMarks">Indicates whether to look for byte order marks at the beginning of the file.</param>
		// Token: 0x06000159 RID: 345 RVA: 0x0000ABA9 File Offset: 0x00008DA9
		public HtmlNodeNavigator(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks)
		{
			this._doc.Load(path, encoding, detectEncodingFromByteOrderMarks);
			this.Reset();
		}

		/// <summary>
		/// Initializes a new instance of the HtmlNavigator and loads an HTML document from a file.
		/// </summary>
		/// <param name="path">The complete file path to be read.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <param name="detectEncodingFromByteOrderMarks">Indicates whether to look for byte order marks at the beginning of the file.</param>
		/// <param name="buffersize">The minimum buffer size.</param>
		// Token: 0x0600015A RID: 346 RVA: 0x0000ABDB File Offset: 0x00008DDB
		public HtmlNodeNavigator(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks, int buffersize)
		{
			this._doc.Load(path, encoding, detectEncodingFromByteOrderMarks, buffersize);
			this.Reset();
		}

		/// <summary>
		/// Gets the base URI for the current node.
		/// Always returns string.Empty in the case of HtmlNavigator implementation.
		/// </summary>
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600015B RID: 347 RVA: 0x0000AC0F File Offset: 0x00008E0F
		public override string BaseURI
		{
			get
			{
				return this._nametable.GetOrAdd(string.Empty);
			}
		}

		/// <summary>
		/// Gets the current HTML document.
		/// </summary>
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600015C RID: 348 RVA: 0x0000AC21 File Offset: 0x00008E21
		public HtmlDocument CurrentDocument
		{
			get
			{
				return this._doc;
			}
		}

		/// <summary>
		/// Gets the current HTML node.
		/// </summary>
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600015D RID: 349 RVA: 0x0000AC29 File Offset: 0x00008E29
		public HtmlNode CurrentNode
		{
			get
			{
				return this._currentnode;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the current node has child nodes.
		/// </summary>
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600015E RID: 350 RVA: 0x0000AC31 File Offset: 0x00008E31
		public override bool HasAttributes
		{
			get
			{
				return this._currentnode.Attributes.Count > 0;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the current node has child nodes.
		/// </summary>
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600015F RID: 351 RVA: 0x0000AC46 File Offset: 0x00008E46
		public override bool HasChildren
		{
			get
			{
				return this._currentnode.ChildNodes.Count > 0;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the current node is an empty element.
		/// </summary>
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000160 RID: 352 RVA: 0x0000AC5B File Offset: 0x00008E5B
		public override bool IsEmptyElement
		{
			get
			{
				return !this.HasChildren;
			}
		}

		/// <summary>
		/// Gets the name of the current HTML node without the namespace prefix.
		/// </summary>
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000161 RID: 353 RVA: 0x0000AC68 File Offset: 0x00008E68
		public override string LocalName
		{
			get
			{
				if (this._attindex != -1)
				{
					return this._nametable.GetOrAdd(this._currentnode.Attributes[this._attindex].Name);
				}
				return this._nametable.GetOrAdd(this._currentnode.Name);
			}
		}

		/// <summary>
		/// Gets the qualified name of the current node.
		/// </summary>
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000162 RID: 354 RVA: 0x0000ACBB File Offset: 0x00008EBB
		public override string Name
		{
			get
			{
				return this._nametable.GetOrAdd(this._currentnode.Name);
			}
		}

		/// <summary>
		/// Gets the namespace URI (as defined in the W3C Namespace Specification) of the current node.
		/// Always returns string.Empty in the case of HtmlNavigator implementation.
		/// </summary>
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000163 RID: 355 RVA: 0x0000AC0F File Offset: 0x00008E0F
		public override string NamespaceURI
		{
			get
			{
				return this._nametable.GetOrAdd(string.Empty);
			}
		}

		/// <summary>
		/// Gets the <see cref="T:System.Xml.XmlNameTable" /> associated with this implementation.
		/// </summary>
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000164 RID: 356 RVA: 0x0000ACD3 File Offset: 0x00008ED3
		public override XmlNameTable NameTable
		{
			get
			{
				return this._nametable;
			}
		}

		/// <summary>
		/// Gets the type of the current node.
		/// </summary>
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000165 RID: 357 RVA: 0x0000ACDC File Offset: 0x00008EDC
		public override XPathNodeType NodeType
		{
			get
			{
				switch (this._currentnode.NodeType)
				{
				case HtmlNodeType.Document:
					return XPathNodeType.Root;
				case HtmlNodeType.Element:
					if (this._attindex != -1)
					{
						return XPathNodeType.Attribute;
					}
					return XPathNodeType.Element;
				case HtmlNodeType.Comment:
					return XPathNodeType.Comment;
				case HtmlNodeType.Text:
					return XPathNodeType.Text;
				default:
					throw new NotImplementedException("Internal error: Unhandled HtmlNodeType: " + this._currentnode.NodeType);
				}
			}
		}

		/// <summary>
		/// Gets the prefix associated with the current node.
		/// Always returns string.Empty in the case of HtmlNavigator implementation.
		/// </summary>
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000166 RID: 358 RVA: 0x0000AC0F File Offset: 0x00008E0F
		public override string Prefix
		{
			get
			{
				return this._nametable.GetOrAdd(string.Empty);
			}
		}

		/// <summary>
		/// Gets the text value of the current node.
		/// </summary>
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000167 RID: 359 RVA: 0x0000AD40 File Offset: 0x00008F40
		public override string Value
		{
			get
			{
				switch (this._currentnode.NodeType)
				{
				case HtmlNodeType.Document:
					return "";
				case HtmlNodeType.Element:
					if (this._attindex != -1)
					{
						return this._currentnode.Attributes[this._attindex].Value;
					}
					return this._currentnode.InnerText;
				case HtmlNodeType.Comment:
					return ((HtmlCommentNode)this._currentnode).Comment;
				case HtmlNodeType.Text:
					return ((HtmlTextNode)this._currentnode).Text;
				default:
					throw new NotImplementedException("Internal error: Unhandled HtmlNodeType: " + this._currentnode.NodeType);
				}
			}
		}

		/// <summary>
		/// Gets the xml:lang scope for the current node.
		/// Always returns string.Empty in the case of HtmlNavigator implementation.
		/// </summary>
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000168 RID: 360 RVA: 0x0000AC0F File Offset: 0x00008E0F
		public override string XmlLang
		{
			get
			{
				return this._nametable.GetOrAdd(string.Empty);
			}
		}

		/// <summary>
		/// Creates a new HtmlNavigator positioned at the same node as this HtmlNavigator.
		/// </summary>
		/// <returns>A new HtmlNavigator object positioned at the same node as the original HtmlNavigator.</returns>
		// Token: 0x06000169 RID: 361 RVA: 0x0000ADE9 File Offset: 0x00008FE9
		public override XPathNavigator Clone()
		{
			return new HtmlNodeNavigator(this);
		}

		/// <summary>
		/// Gets the value of the HTML attribute with the specified LocalName and NamespaceURI.
		/// </summary>
		/// <param name="localName">The local name of the HTML attribute.</param>
		/// <param name="namespaceURI">The namespace URI of the attribute. Unsupported with the HtmlNavigator implementation.</param>
		/// <returns>The value of the specified HTML attribute. String.Empty or null if a matching attribute is not found or if the navigator is not positioned on an element node.</returns>
		// Token: 0x0600016A RID: 362 RVA: 0x0000ADF4 File Offset: 0x00008FF4
		public override string GetAttribute(string localName, string namespaceURI)
		{
			HtmlAttribute htmlAttribute = this._currentnode.Attributes[localName];
			if (htmlAttribute == null)
			{
				return null;
			}
			return htmlAttribute.Value;
		}

		/// <summary>
		/// Returns the value of the namespace node corresponding to the specified local name.
		/// Always returns string.Empty for the HtmlNavigator implementation.
		/// </summary>
		/// <param name="name">The local name of the namespace node.</param>
		/// <returns>Always returns string.Empty for the HtmlNavigator implementation.</returns>
		// Token: 0x0600016B RID: 363 RVA: 0x0000AE1E File Offset: 0x0000901E
		public override string GetNamespace(string name)
		{
			return string.Empty;
		}

		/// <summary>
		/// Determines whether the current HtmlNavigator is at the same position as the specified HtmlNavigator.
		/// </summary>
		/// <param name="other">The HtmlNavigator that you want to compare against.</param>
		/// <returns>true if the two navigators have the same position, otherwise, false.</returns>
		// Token: 0x0600016C RID: 364 RVA: 0x0000AE28 File Offset: 0x00009028
		public override bool IsSamePosition(XPathNavigator other)
		{
			HtmlNodeNavigator htmlNodeNavigator = other as HtmlNodeNavigator;
			return htmlNodeNavigator != null && htmlNodeNavigator._currentnode == this._currentnode;
		}

		/// <summary>
		/// Moves to the same position as the specified HtmlNavigator.
		/// </summary>
		/// <param name="other">The HtmlNavigator positioned on the node that you want to move to.</param>
		/// <returns>true if successful, otherwise false. If false, the position of the navigator is unchanged.</returns>
		// Token: 0x0600016D RID: 365 RVA: 0x0000AE50 File Offset: 0x00009050
		public override bool MoveTo(XPathNavigator other)
		{
			HtmlNodeNavigator htmlNodeNavigator = other as HtmlNodeNavigator;
			if (htmlNodeNavigator == null)
			{
				return false;
			}
			if (htmlNodeNavigator._doc == this._doc)
			{
				this._currentnode = htmlNodeNavigator._currentnode;
				this._attindex = htmlNodeNavigator._attindex;
				return true;
			}
			return false;
		}

		/// <summary>
		/// Moves to the HTML attribute with matching LocalName and NamespaceURI.
		/// </summary>
		/// <param name="localName">The local name of the HTML attribute.</param>
		/// <param name="namespaceURI">The namespace URI of the attribute. Unsupported with the HtmlNavigator implementation.</param>
		/// <returns>true if the HTML attribute is found, otherwise, false. If false, the position of the navigator does not change.</returns>
		// Token: 0x0600016E RID: 366 RVA: 0x0000AE94 File Offset: 0x00009094
		public override bool MoveToAttribute(string localName, string namespaceURI)
		{
			int attributeIndex = this._currentnode.Attributes.GetAttributeIndex(localName);
			if (attributeIndex == -1)
			{
				return false;
			}
			this._attindex = attributeIndex;
			return true;
		}

		/// <summary>
		/// Moves to the first sibling of the current node.
		/// </summary>
		/// <returns>true if the navigator is successful moving to the first sibling node, false if there is no first sibling or if the navigator is currently positioned on an attribute node.</returns>
		// Token: 0x0600016F RID: 367 RVA: 0x0000AEC1 File Offset: 0x000090C1
		public override bool MoveToFirst()
		{
			if (this._currentnode.ParentNode == null)
			{
				return false;
			}
			if (this._currentnode.ParentNode.FirstChild == null)
			{
				return false;
			}
			this._currentnode = this._currentnode.ParentNode.FirstChild;
			return true;
		}

		/// <summary>
		/// Moves to the first HTML attribute.
		/// </summary>
		/// <returns>true if the navigator is successful moving to the first HTML attribute, otherwise, false.</returns>
		// Token: 0x06000170 RID: 368 RVA: 0x0000AEFD File Offset: 0x000090FD
		public override bool MoveToFirstAttribute()
		{
			if (!this.HasAttributes)
			{
				return false;
			}
			this._attindex = 0;
			return true;
		}

		/// <summary>
		/// Moves to the first child of the current node.
		/// </summary>
		/// <returns>true if there is a first child node, otherwise false.</returns>
		// Token: 0x06000171 RID: 369 RVA: 0x0000AF11 File Offset: 0x00009111
		public override bool MoveToFirstChild()
		{
			if (!this._currentnode.HasChildNodes)
			{
				return false;
			}
			this._currentnode = this._currentnode.ChildNodes[0];
			return true;
		}

		/// <summary>
		/// Moves the XPathNavigator to the first namespace node of the current element.
		/// Always returns false for the HtmlNavigator implementation.
		/// </summary>
		/// <param name="scope">An XPathNamespaceScope value describing the namespace scope.</param>
		/// <returns>Always returns false for the HtmlNavigator implementation.</returns>
		// Token: 0x06000172 RID: 370 RVA: 0x000024AD File Offset: 0x000006AD
		public override bool MoveToFirstNamespace(XPathNamespaceScope scope)
		{
			return false;
		}

		/// <summary>
		/// Moves to the node that has an attribute of type ID whose value matches the specified string.
		/// </summary>
		/// <param name="id">A string representing the ID value of the node to which you want to move. This argument does not need to be atomized.</param>
		/// <returns>true if the move was successful, otherwise false. If false, the position of the navigator is unchanged.</returns>
		// Token: 0x06000173 RID: 371 RVA: 0x0000AF3C File Offset: 0x0000913C
		public override bool MoveToId(string id)
		{
			HtmlNode elementbyId = this._doc.GetElementbyId(id);
			if (elementbyId == null)
			{
				return false;
			}
			this._currentnode = elementbyId;
			return true;
		}

		/// <summary>
		/// Moves the XPathNavigator to the namespace node with the specified local name. 
		/// Always returns false for the HtmlNavigator implementation.
		/// </summary>
		/// <param name="name">The local name of the namespace node.</param>
		/// <returns>Always returns false for the HtmlNavigator implementation.</returns>
		// Token: 0x06000174 RID: 372 RVA: 0x000024AD File Offset: 0x000006AD
		public override bool MoveToNamespace(string name)
		{
			return false;
		}

		/// <summary>
		/// Moves to the next sibling of the current node.
		/// </summary>
		/// <returns>true if the navigator is successful moving to the next sibling node, false if there are no more siblings or if the navigator is currently positioned on an attribute node. If false, the position of the navigator is unchanged.</returns>
		// Token: 0x06000175 RID: 373 RVA: 0x0000AF63 File Offset: 0x00009163
		public override bool MoveToNext()
		{
			if (this._currentnode.NextSibling == null)
			{
				return false;
			}
			this._currentnode = this._currentnode.NextSibling;
			return true;
		}

		/// <summary>
		/// Moves to the next HTML attribute.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000176 RID: 374 RVA: 0x0000AF86 File Offset: 0x00009186
		public override bool MoveToNextAttribute()
		{
			if (this._attindex >= this._currentnode.Attributes.Count - 1)
			{
				return false;
			}
			this._attindex++;
			return true;
		}

		/// <summary>
		/// Moves the XPathNavigator to the next namespace node.
		/// Always returns falsefor the HtmlNavigator implementation.
		/// </summary>
		/// <param name="scope">An XPathNamespaceScope value describing the namespace scope.</param>
		/// <returns>Always returns false for the HtmlNavigator implementation.</returns>
		// Token: 0x06000177 RID: 375 RVA: 0x000024AD File Offset: 0x000006AD
		public override bool MoveToNextNamespace(XPathNamespaceScope scope)
		{
			return false;
		}

		/// <summary>
		/// Moves to the parent of the current node.
		/// </summary>
		/// <returns>true if there is a parent node, otherwise false.</returns>
		// Token: 0x06000178 RID: 376 RVA: 0x0000AFB3 File Offset: 0x000091B3
		public override bool MoveToParent()
		{
			if (this._currentnode.ParentNode == null)
			{
				return false;
			}
			this._currentnode = this._currentnode.ParentNode;
			return true;
		}

		/// <summary>
		/// Moves to the previous sibling of the current node.
		/// </summary>
		/// <returns>true if the navigator is successful moving to the previous sibling node, false if there is no previous sibling or if the navigator is currently positioned on an attribute node.</returns>
		// Token: 0x06000179 RID: 377 RVA: 0x0000AFD6 File Offset: 0x000091D6
		public override bool MoveToPrevious()
		{
			if (this._currentnode.PreviousSibling == null)
			{
				return false;
			}
			this._currentnode = this._currentnode.PreviousSibling;
			return true;
		}

		/// <summary>
		/// Moves to the root node to which the current node belongs.
		/// </summary>
		// Token: 0x0600017A RID: 378 RVA: 0x0000AFF9 File Offset: 0x000091F9
		public override void MoveToRoot()
		{
			this._currentnode = this._doc.DocumentNode;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000B00C File Offset: 0x0000920C
		[Conditional("TRACE")]
		internal void InternalTrace(object traceValue)
		{
			if (!this.Trace)
			{
				return;
			}
			string name = new StackFrame(1).GetMethod().Name;
			string text = ((this._currentnode == null) ? "(null)" : this._currentnode.Name);
			string text2;
			if (this._currentnode == null)
			{
				text2 = "(null)";
			}
			else
			{
				switch (this._currentnode.NodeType)
				{
				case HtmlNodeType.Document:
					text2 = "";
					goto IL_00A9;
				case HtmlNodeType.Comment:
					text2 = ((HtmlCommentNode)this._currentnode).Comment;
					goto IL_00A9;
				case HtmlNodeType.Text:
					text2 = ((HtmlTextNode)this._currentnode).Text;
					goto IL_00A9;
				}
				text2 = this._currentnode.CloneNode(false).OuterHtml;
			}
			IL_00A9:
			HtmlAgilityPack.Trace.WriteLine(string.Format("oid={0},n={1},a={2},v={3},{4}", new object[]
			{
				this.GetHashCode(),
				text,
				this._attindex,
				text2,
				traceValue
			}), "N!" + name);
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000B10A File Offset: 0x0000930A
		private void Reset()
		{
			this._currentnode = this._doc.DocumentNode;
			this._attindex = -1;
		}

		// Token: 0x04000071 RID: 113
		private int _attindex;

		// Token: 0x04000072 RID: 114
		private HtmlNode _currentnode;

		// Token: 0x04000073 RID: 115
		private readonly HtmlDocument _doc = new HtmlDocument();

		// Token: 0x04000074 RID: 116
		private readonly HtmlNameTable _nametable = new HtmlNameTable();

		// Token: 0x04000075 RID: 117
		internal bool Trace;
	}
}
