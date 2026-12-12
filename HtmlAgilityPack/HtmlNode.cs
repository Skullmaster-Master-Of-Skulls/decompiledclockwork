using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.XPath;

namespace HtmlAgilityPack
{
	/// <summary>
	/// Represents an HTML node.
	/// </summary>
	// Token: 0x0200000E RID: 14
	[DebuggerDisplay("Name: {OriginalName}")]
	public class HtmlNode : IXPathNavigable
	{
		/// <summary>
		/// Initialize HtmlNode. Builds a list of all tags that have special allowances
		/// </summary>
		// Token: 0x060000BE RID: 190 RVA: 0x00007D14 File Offset: 0x00005F14
		static HtmlNode()
		{
			HtmlNode.ElementsFlags.Add("script", HtmlElementFlag.CData);
			HtmlNode.ElementsFlags.Add("style", HtmlElementFlag.CData);
			HtmlNode.ElementsFlags.Add("noxhtml", HtmlElementFlag.CData);
			HtmlNode.ElementsFlags.Add("base", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("link", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("meta", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("isindex", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("hr", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("col", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("img", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("param", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("embed", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("frame", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("wbr", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("bgsound", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("spacer", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("keygen", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("area", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("input", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("basefont", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("source", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("form", HtmlElementFlag.CanOverlap);
			HtmlNode.ElementsFlags.Add("br", HtmlElementFlag.Empty | HtmlElementFlag.Closed);
			if (!HtmlDocument.DisableBehavaiorTagP)
			{
				HtmlNode.ElementsFlags.Add("p", HtmlElementFlag.Empty | HtmlElementFlag.Closed);
			}
		}

		/// <summary>
		/// Initializes HtmlNode, providing type, owner and where it exists in a collection
		/// </summary>
		/// <param name="type"></param>
		/// <param name="ownerdocument"></param>
		/// <param name="index"></param>
		// Token: 0x060000BF RID: 191 RVA: 0x00007ED8 File Offset: 0x000060D8
		public HtmlNode(HtmlNodeType type, HtmlDocument ownerdocument, int index)
		{
			this._nodetype = type;
			this._ownerdocument = ownerdocument;
			this._outerstartindex = index;
			switch (type)
			{
			case HtmlNodeType.Document:
				this.Name = HtmlNode.HtmlNodeTypeNameDocument;
				this._endnode = this;
				break;
			case HtmlNodeType.Comment:
				this.Name = HtmlNode.HtmlNodeTypeNameComment;
				this._endnode = this;
				break;
			case HtmlNodeType.Text:
				this.Name = HtmlNode.HtmlNodeTypeNameText;
				this._endnode = this;
				break;
			}
			if (this._ownerdocument.Openednodes != null && !this.Closed && -1 != index)
			{
				this._ownerdocument.Openednodes.Add(index, this);
			}
			if (-1 != index || type == HtmlNodeType.Comment || type == HtmlNodeType.Text)
			{
				return;
			}
			this.SetChanged();
		}

		/// <summary>
		/// Gets the collection of HTML attributes for this node. May not be null.
		/// </summary>
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00007F90 File Offset: 0x00006190
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x00007FAC File Offset: 0x000061AC
		public HtmlAttributeCollection Attributes
		{
			get
			{
				if (!this.HasAttributes)
				{
					this._attributes = new HtmlAttributeCollection(this);
				}
				return this._attributes;
			}
			internal set
			{
				this._attributes = value;
			}
		}

		/// <summary>
		/// Gets all the children of the node.
		/// </summary>
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00007FB8 File Offset: 0x000061B8
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x00007FDE File Offset: 0x000061DE
		public HtmlNodeCollection ChildNodes
		{
			get
			{
				HtmlNodeCollection htmlNodeCollection;
				if ((htmlNodeCollection = this._childnodes) == null)
				{
					htmlNodeCollection = (this._childnodes = new HtmlNodeCollection(this));
				}
				return htmlNodeCollection;
			}
			internal set
			{
				this._childnodes = value;
			}
		}

		/// <summary>
		/// Gets a value indicating if this node has been closed or not.
		/// </summary>
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00007FE7 File Offset: 0x000061E7
		public bool Closed
		{
			get
			{
				return this._endnode != null;
			}
		}

		/// <summary>
		/// Gets the collection of HTML attributes for the closing tag. May not be null.
		/// </summary>
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00007FF2 File Offset: 0x000061F2
		public HtmlAttributeCollection ClosingAttributes
		{
			get
			{
				if (this.HasClosingAttributes)
				{
					return this._endnode.Attributes;
				}
				return new HtmlAttributeCollection(this);
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x0000800E File Offset: 0x0000620E
		internal HtmlNode EndNode
		{
			get
			{
				return this._endnode;
			}
		}

		/// <summary>
		/// Gets the first child of the node.
		/// </summary>
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00008016 File Offset: 0x00006216
		public HtmlNode FirstChild
		{
			get
			{
				if (this.HasChildNodes)
				{
					return this._childnodes[0];
				}
				return null;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the current node has any attributes.
		/// </summary>
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x0000802E File Offset: 0x0000622E
		public bool HasAttributes
		{
			get
			{
				return this._attributes != null && this._attributes.Count > 0;
			}
		}

		/// <summary>
		/// Gets a value indicating whether this node has any child nodes.
		/// </summary>
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x0000804B File Offset: 0x0000624B
		public bool HasChildNodes
		{
			get
			{
				return this._childnodes != null && this._childnodes.Count > 0;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the current node has any attributes on the closing tag.
		/// </summary>
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00008068 File Offset: 0x00006268
		public bool HasClosingAttributes
		{
			get
			{
				return this._endnode != null && this._endnode != this && this._endnode._attributes != null && this._endnode._attributes.Count > 0;
			}
		}

		/// <summary>
		/// Gets or sets the value of the 'id' HTML attribute. The document must have been parsed using the OptionUseIdAttribute set to true.
		/// </summary>
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000CB RID: 203 RVA: 0x000080A2 File Offset: 0x000062A2
		// (set) Token: 0x060000CC RID: 204 RVA: 0x000080C2 File Offset: 0x000062C2
		public string Id
		{
			get
			{
				if (this._ownerdocument.Nodesid == null)
				{
					throw new Exception(HtmlDocument.HtmlExceptionUseIdAttributeFalse);
				}
				return this.GetId();
			}
			set
			{
				if (this._ownerdocument.Nodesid == null)
				{
					throw new Exception(HtmlDocument.HtmlExceptionUseIdAttributeFalse);
				}
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.SetId(value);
			}
		}

		/// <summary>
		/// Gets or Sets the HTML between the start and end tags of the object.
		/// </summary>
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000CD RID: 205 RVA: 0x000080F4 File Offset: 0x000062F4
		// (set) Token: 0x060000CE RID: 206 RVA: 0x00008150 File Offset: 0x00006350
		public virtual string InnerHtml
		{
			get
			{
				if (this._changed)
				{
					this.UpdateHtml();
					return this._innerhtml;
				}
				if (this._innerhtml != null)
				{
					return this._innerhtml;
				}
				if (this._innerstartindex < 0)
				{
					return string.Empty;
				}
				return this._ownerdocument.Text.Substring(this._innerstartindex, this._innerlength);
			}
			set
			{
				HtmlDocument htmlDocument = new HtmlDocument();
				htmlDocument.LoadHtml(value);
				this.RemoveAllChildren();
				this.AppendChildren(htmlDocument.DocumentNode.ChildNodes);
			}
		}

		/// <summary>
		/// Gets or Sets the text between the start and end tags of the object.
		/// </summary>
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00008184 File Offset: 0x00006384
		public virtual string InnerText
		{
			get
			{
				if (!this._ownerdocument.BackwardCompatibility)
				{
					if (this.HasChildNodes)
					{
						StringBuilder stringBuilder = new StringBuilder();
						this.AppendInnerText(stringBuilder);
						return stringBuilder.ToString();
					}
					return this.GetCurrentNodeText();
				}
				else
				{
					if (this._nodetype == HtmlNodeType.Text)
					{
						return ((HtmlTextNode)this).Text;
					}
					if (this._nodetype == HtmlNodeType.Comment)
					{
						return "";
					}
					if (!this.HasChildNodes)
					{
						return string.Empty;
					}
					string text = null;
					foreach (HtmlNode htmlNode in ((IEnumerable<HtmlNode>)this.ChildNodes))
					{
						text += htmlNode.InnerText;
					}
					return text;
				}
			}
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000823C File Offset: 0x0000643C
		internal string GetCurrentNodeText()
		{
			if (this._nodetype == HtmlNodeType.Text)
			{
				string text = ((HtmlTextNode)this).Text;
				if (this.ParentNode.Name != "pre")
				{
					text = text.Replace("\n", "").Replace("\r", "").Replace("\t", "");
				}
				return text;
			}
			return "";
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x000082AC File Offset: 0x000064AC
		internal void AppendInnerText(StringBuilder sb)
		{
			if (this._nodetype == HtmlNodeType.Text)
			{
				sb.Append(this.GetCurrentNodeText());
			}
			if (!this.HasChildNodes)
			{
				return;
			}
			foreach (HtmlNode htmlNode in ((IEnumerable<HtmlNode>)this.ChildNodes))
			{
				htmlNode.AppendInnerText(sb);
			}
		}

		/// <summary>
		/// Gets the last child of the node.
		/// </summary>
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00008318 File Offset: 0x00006518
		public HtmlNode LastChild
		{
			get
			{
				if (this.HasChildNodes)
				{
					return this._childnodes[this._childnodes.Count - 1];
				}
				return null;
			}
		}

		/// <summary>
		/// Gets the line number of this node in the document.
		/// </summary>
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x0000833C File Offset: 0x0000653C
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x00008344 File Offset: 0x00006544
		public int Line
		{
			get
			{
				return this._line;
			}
			internal set
			{
				this._line = value;
			}
		}

		/// <summary>
		/// Gets the column number of this node in the document.
		/// </summary>
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x0000834D File Offset: 0x0000654D
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x00008355 File Offset: 0x00006555
		public int LinePosition
		{
			get
			{
				return this._lineposition;
			}
			internal set
			{
				this._lineposition = value;
			}
		}

		/// <summary>
		/// Gets or sets this node's name.
		/// </summary>
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00008360 File Offset: 0x00006560
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x000083CB File Offset: 0x000065CB
		public string Name
		{
			get
			{
				if (this._optimizedName == null)
				{
					if (this._name == null)
					{
						this.Name = this._ownerdocument.Text.Substring(this._namestartindex, this._namelength);
					}
					if (this._name == null)
					{
						this._optimizedName = string.Empty;
					}
					else
					{
						this._optimizedName = this._name.ToLower();
					}
				}
				return this._optimizedName;
			}
			set
			{
				this._name = value;
				this._optimizedName = null;
			}
		}

		/// <summary>
		/// Gets the HTML node immediately following this element.
		/// </summary>
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x000083DB File Offset: 0x000065DB
		// (set) Token: 0x060000DA RID: 218 RVA: 0x000083E3 File Offset: 0x000065E3
		public HtmlNode NextSibling
		{
			get
			{
				return this._nextnode;
			}
			internal set
			{
				this._nextnode = value;
			}
		}

		/// <summary>
		/// Gets the type of this node.
		/// </summary>
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000DB RID: 219 RVA: 0x000083EC File Offset: 0x000065EC
		// (set) Token: 0x060000DC RID: 220 RVA: 0x000083F4 File Offset: 0x000065F4
		public HtmlNodeType NodeType
		{
			get
			{
				return this._nodetype;
			}
			internal set
			{
				this._nodetype = value;
			}
		}

		/// <summary>
		/// The original unaltered name of the tag
		/// </summary>
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000DD RID: 221 RVA: 0x000083FD File Offset: 0x000065FD
		public string OriginalName
		{
			get
			{
				return this._name;
			}
		}

		/// <summary>
		/// Gets or Sets the object and its content in HTML.
		/// </summary>
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00008408 File Offset: 0x00006608
		public virtual string OuterHtml
		{
			get
			{
				if (this._changed)
				{
					this.UpdateHtml();
					return this._outerhtml;
				}
				if (this._outerhtml != null)
				{
					return this._outerhtml;
				}
				if (this._outerstartindex < 0)
				{
					return string.Empty;
				}
				return this._ownerdocument.Text.Substring(this._outerstartindex, this._outerlength);
			}
		}

		/// <summary>
		/// Gets the <see cref="T:HtmlAgilityPack.HtmlDocument" /> to which this node belongs.
		/// </summary>
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00008464 File Offset: 0x00006664
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x0000846C File Offset: 0x0000666C
		public HtmlDocument OwnerDocument
		{
			get
			{
				return this._ownerdocument;
			}
			internal set
			{
				this._ownerdocument = value;
			}
		}

		/// <summary>
		/// Gets the parent of this node (for nodes that can have parents).
		/// </summary>
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00008475 File Offset: 0x00006675
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x0000847D File Offset: 0x0000667D
		public HtmlNode ParentNode
		{
			get
			{
				return this._parentnode;
			}
			internal set
			{
				this._parentnode = value;
			}
		}

		/// <summary>
		/// Gets the node immediately preceding this node.
		/// </summary>
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00008486 File Offset: 0x00006686
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x0000848E File Offset: 0x0000668E
		public HtmlNode PreviousSibling
		{
			get
			{
				return this._prevnode;
			}
			internal set
			{
				this._prevnode = value;
			}
		}

		/// <summary>
		/// Gets the stream position of this node in the document, relative to the start of the document.
		/// </summary>
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00008497 File Offset: 0x00006697
		public int StreamPosition
		{
			get
			{
				return this._streamposition;
			}
		}

		/// <summary>
		/// Gets a valid XPath string that points to this node
		/// </summary>
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x0000849F File Offset: 0x0000669F
		public string XPath
		{
			get
			{
				return ((this.ParentNode == null || this.ParentNode.NodeType == HtmlNodeType.Document) ? "/" : (this.ParentNode.XPath + "/")) + this.GetRelativeXpath();
			}
		}

		/// <summary>
		/// Determines if an element node can be kept overlapped.
		/// </summary>
		/// <param name="name">The name of the element node to check. May not be <c>null</c>.</param>
		/// <returns>true if the name is the name of an element node that can be kept overlapped, <c>false</c> otherwise.</returns>
		// Token: 0x060000E7 RID: 231 RVA: 0x000084DD File Offset: 0x000066DD
		public static bool CanOverlapElement(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return HtmlNode.ElementsFlags.ContainsKey(name) && (HtmlNode.ElementsFlags[name] & HtmlElementFlag.CanOverlap) > (HtmlElementFlag)0;
		}

		/// <summary>
		/// Creates an HTML node from a string representing literal HTML.
		/// </summary>
		/// <param name="html">The HTML text.</param>
		/// <returns>The newly created node instance.</returns>
		// Token: 0x060000E8 RID: 232 RVA: 0x0000850C File Offset: 0x0000670C
		public static HtmlNode CreateNode(string html)
		{
			HtmlDocument htmlDocument = new HtmlDocument();
			htmlDocument.LoadHtml(html);
			if (!htmlDocument.DocumentNode.IsSingleElementNode())
			{
				throw new Exception("Multiple node elments can't be created.");
			}
			for (HtmlNode htmlNode = htmlDocument.DocumentNode.FirstChild; htmlNode != null; htmlNode = htmlNode.NextSibling)
			{
				if (htmlNode.NodeType == HtmlNodeType.Element && htmlNode.OuterHtml != "\r\n")
				{
					return htmlNode;
				}
			}
			return htmlDocument.DocumentNode.FirstChild;
		}

		/// <summary>
		/// Determines if an element node is a CDATA element node.
		/// </summary>
		/// <param name="name">The name of the element node to check. May not be null.</param>
		/// <returns>true if the name is the name of a CDATA element node, false otherwise.</returns>
		// Token: 0x060000E9 RID: 233 RVA: 0x0000857E File Offset: 0x0000677E
		public static bool IsCDataElement(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return HtmlNode.ElementsFlags.ContainsKey(name) && (HtmlNode.ElementsFlags[name] & HtmlElementFlag.CData) > (HtmlElementFlag)0;
		}

		/// <summary>
		/// Determines if an element node is closed.
		/// </summary>
		/// <param name="name">The name of the element node to check. May not be null.</param>
		/// <returns>true if the name is the name of a closed element node, false otherwise.</returns>
		// Token: 0x060000EA RID: 234 RVA: 0x000085AD File Offset: 0x000067AD
		public static bool IsClosedElement(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return HtmlNode.ElementsFlags.ContainsKey(name) && (HtmlNode.ElementsFlags[name] & HtmlElementFlag.Closed) > (HtmlElementFlag)0;
		}

		/// <summary>
		/// Determines if an element node is defined as empty.
		/// </summary>
		/// <param name="name">The name of the element node to check. May not be null.</param>
		/// <returns>true if the name is the name of an empty element node, false otherwise.</returns>
		// Token: 0x060000EB RID: 235 RVA: 0x000085DC File Offset: 0x000067DC
		public static bool IsEmptyElement(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return name.Length == 0 || '!' == name[0] || '?' == name[0] || (HtmlNode.ElementsFlags.ContainsKey(name) && (HtmlNode.ElementsFlags[name] & HtmlElementFlag.Empty) > (HtmlElementFlag)0);
		}

		/// <summary>
		/// Determines if a text corresponds to the closing tag of an node that can be kept overlapped.
		/// </summary>
		/// <param name="text">The text to check. May not be null.</param>
		/// <returns>true or false.</returns>
		// Token: 0x060000EC RID: 236 RVA: 0x0000863C File Offset: 0x0000683C
		public static bool IsOverlappedClosingElement(string text)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			return text.Length > 4 && text[0] == '<' && text[text.Length - 1] == '>' && text[1] == '/' && HtmlNode.CanOverlapElement(text.Substring(2, text.Length - 3));
		}

		/// <summary>
		/// Returns a collection of all ancestor nodes of this element.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060000ED RID: 237 RVA: 0x000086A0 File Offset: 0x000068A0
		public IEnumerable<HtmlNode> Ancestors()
		{
			HtmlNode node = this.ParentNode;
			if (node != null)
			{
				yield return node;
				while (node.ParentNode != null)
				{
					yield return node.ParentNode;
					node = node.ParentNode;
				}
			}
			yield break;
		}

		/// <summary>
		/// Get Ancestors with matching name
		/// </summary>
		/// <param name="name"></param>
		/// <returns></returns>
		// Token: 0x060000EE RID: 238 RVA: 0x000086B0 File Offset: 0x000068B0
		public IEnumerable<HtmlNode> Ancestors(string name)
		{
			HtmlNode i;
			for (i = this.ParentNode; i != null; i = i.ParentNode)
			{
				if (i.Name == name)
				{
					yield return i;
				}
			}
			i = null;
			yield break;
		}

		/// <summary>
		/// Returns a collection of all ancestor nodes of this element.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060000EF RID: 239 RVA: 0x000086C7 File Offset: 0x000068C7
		public IEnumerable<HtmlNode> AncestorsAndSelf()
		{
			HtmlNode i;
			for (i = this; i != null; i = i.ParentNode)
			{
				yield return i;
			}
			i = null;
			yield break;
		}

		/// <summary>
		/// Gets all anscestor nodes and the current node
		/// </summary>
		/// <param name="name"></param>
		/// <returns></returns>
		// Token: 0x060000F0 RID: 240 RVA: 0x000086D7 File Offset: 0x000068D7
		public IEnumerable<HtmlNode> AncestorsAndSelf(string name)
		{
			HtmlNode i;
			for (i = this; i != null; i = i.ParentNode)
			{
				if (i.Name == name)
				{
					yield return i;
				}
			}
			i = null;
			yield break;
		}

		/// <summary>
		/// Adds the specified node to the end of the list of children of this node.
		/// </summary>
		/// <param name="newChild">The node to add. May not be null.</param>
		/// <returns>The node added.</returns>
		// Token: 0x060000F1 RID: 241 RVA: 0x000086EE File Offset: 0x000068EE
		public HtmlNode AppendChild(HtmlNode newChild)
		{
			if (newChild == null)
			{
				throw new ArgumentNullException("newChild");
			}
			this.ChildNodes.Append(newChild);
			this._ownerdocument.SetIdForNode(newChild, newChild.GetId());
			this.SetChanged();
			return newChild;
		}

		/// <summary>
		/// Adds the specified node to the end of the list of children of this node.
		/// </summary>
		/// <param name="newChildren">The node list to add. May not be null.</param>
		// Token: 0x060000F2 RID: 242 RVA: 0x00008724 File Offset: 0x00006924
		public void AppendChildren(HtmlNodeCollection newChildren)
		{
			if (newChildren == null)
			{
				throw new ArgumentNullException("newChildren");
			}
			foreach (HtmlNode htmlNode in ((IEnumerable<HtmlNode>)newChildren))
			{
				this.AppendChild(htmlNode);
			}
		}

		/// <summary>
		/// Gets all Attributes with name
		/// </summary>
		/// <param name="name"></param>
		/// <returns></returns>
		// Token: 0x060000F3 RID: 243 RVA: 0x0000877C File Offset: 0x0000697C
		public IEnumerable<HtmlAttribute> ChildAttributes(string name)
		{
			return this.Attributes.AttributesWithName(name);
		}

		/// <summary>
		/// Creates a duplicate of the node
		/// </summary>
		/// <returns></returns>
		// Token: 0x060000F4 RID: 244 RVA: 0x0000878A File Offset: 0x0000698A
		public HtmlNode Clone()
		{
			return this.CloneNode(true);
		}

		/// <summary>
		/// Creates a duplicate of the node and changes its name at the same time.
		/// </summary>
		/// <param name="newName">The new name of the cloned node. May not be <c>null</c>.</param>
		/// <returns>The cloned node.</returns>
		// Token: 0x060000F5 RID: 245 RVA: 0x00008793 File Offset: 0x00006993
		public HtmlNode CloneNode(string newName)
		{
			return this.CloneNode(newName, true);
		}

		/// <summary>
		/// Creates a duplicate of the node and changes its name at the same time.
		/// </summary>
		/// <param name="newName">The new name of the cloned node. May not be null.</param>
		/// <param name="deep">true to recursively clone the subtree under the specified node; false to clone only the node itself.</param>
		/// <returns>The cloned node.</returns>
		// Token: 0x060000F6 RID: 246 RVA: 0x0000879D File Offset: 0x0000699D
		public HtmlNode CloneNode(string newName, bool deep)
		{
			if (newName == null)
			{
				throw new ArgumentNullException("newName");
			}
			HtmlNode htmlNode = this.CloneNode(deep);
			htmlNode.Name = newName;
			return htmlNode;
		}

		/// <summary>
		/// Creates a duplicate of the node.
		/// </summary>
		/// <param name="deep">true to recursively clone the subtree under the specified node; false to clone only the node itself.</param>
		/// <returns>The cloned node.</returns>
		// Token: 0x060000F7 RID: 247 RVA: 0x000087BC File Offset: 0x000069BC
		public HtmlNode CloneNode(bool deep)
		{
			HtmlNode htmlNode = this._ownerdocument.CreateNode(this._nodetype);
			htmlNode.Name = this.Name;
			HtmlNodeType nodetype = this._nodetype;
			if (nodetype == HtmlNodeType.Comment)
			{
				((HtmlCommentNode)htmlNode).Comment = ((HtmlCommentNode)this).Comment;
				return htmlNode;
			}
			if (nodetype == HtmlNodeType.Text)
			{
				((HtmlTextNode)htmlNode).Text = ((HtmlTextNode)this).Text;
				return htmlNode;
			}
			if (this.HasAttributes)
			{
				foreach (HtmlAttribute htmlAttribute in ((IEnumerable<HtmlAttribute>)this._attributes))
				{
					HtmlAttribute htmlAttribute2 = htmlAttribute.Clone();
					htmlNode.Attributes.Append(htmlAttribute2);
				}
			}
			if (this.HasClosingAttributes)
			{
				htmlNode._endnode = this._endnode.CloneNode(false);
				foreach (HtmlAttribute htmlAttribute3 in ((IEnumerable<HtmlAttribute>)this._endnode._attributes))
				{
					HtmlAttribute htmlAttribute4 = htmlAttribute3.Clone();
					htmlNode._endnode._attributes.Append(htmlAttribute4);
				}
			}
			if (!deep)
			{
				return htmlNode;
			}
			if (!this.HasChildNodes)
			{
				return htmlNode;
			}
			foreach (HtmlNode htmlNode2 in ((IEnumerable<HtmlNode>)this._childnodes))
			{
				HtmlNode htmlNode3 = htmlNode2.Clone();
				htmlNode.AppendChild(htmlNode3);
			}
			return htmlNode;
		}

		/// <summary>
		/// Creates a duplicate of the node and the subtree under it.
		/// </summary>
		/// <param name="node">The node to duplicate. May not be <c>null</c>.</param>
		// Token: 0x060000F8 RID: 248 RVA: 0x00008944 File Offset: 0x00006B44
		public void CopyFrom(HtmlNode node)
		{
			this.CopyFrom(node, true);
		}

		/// <summary>
		/// Creates a duplicate of the node.
		/// </summary>
		/// <param name="node">The node to duplicate. May not be <c>null</c>.</param>
		/// <param name="deep">true to recursively clone the subtree under the specified node, false to clone only the node itself.</param>
		// Token: 0x060000F9 RID: 249 RVA: 0x00008950 File Offset: 0x00006B50
		public void CopyFrom(HtmlNode node, bool deep)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			this.Attributes.RemoveAll();
			if (node.HasAttributes)
			{
				foreach (HtmlAttribute htmlAttribute in ((IEnumerable<HtmlAttribute>)node.Attributes))
				{
					HtmlAttribute htmlAttribute2 = htmlAttribute.Clone();
					this.Attributes.Append(htmlAttribute2);
				}
			}
			if (deep)
			{
				this.RemoveAllChildren();
				if (node.HasChildNodes)
				{
					foreach (HtmlNode htmlNode in ((IEnumerable<HtmlNode>)node.ChildNodes))
					{
						this.AppendChild(htmlNode.CloneNode(true));
					}
				}
			}
		}

		/// <summary>
		/// Gets all Descendant nodes for this node and each of child nodes
		/// </summary>
		/// <param name="level">The depth level of the node to parse in the html tree</param>
		/// <returns>the current element as an HtmlNode</returns>
		// Token: 0x060000FA RID: 250 RVA: 0x00008A20 File Offset: 0x00006C20
		[Obsolete("Use Descendants() instead, the results of this function will change in a future version")]
		public IEnumerable<HtmlNode> DescendantNodes(int level = 0)
		{
			if (level > HtmlDocument.MaxDepthLevel)
			{
				throw new ArgumentException("The document is too complex to parse");
			}
			foreach (HtmlNode node in ((IEnumerable<HtmlNode>)this.ChildNodes))
			{
				yield return node;
				foreach (HtmlNode htmlNode in node.DescendantNodes(level + 1))
				{
					yield return htmlNode;
				}
				IEnumerator<HtmlNode> enumerator2 = null;
				node = null;
			}
			IEnumerator<HtmlNode> enumerator = null;
			yield break;
			yield break;
		}

		/// <summary>
		/// Returns a collection of all descendant nodes of this element, in document order
		/// </summary>
		/// <returns></returns>
		// Token: 0x060000FB RID: 251 RVA: 0x00008A37 File Offset: 0x00006C37
		[Obsolete("Use DescendantsAndSelf() instead, the results of this function will change in a future version")]
		public IEnumerable<HtmlNode> DescendantNodesAndSelf()
		{
			return this.DescendantsAndSelf();
		}

		/// <summary>
		/// Gets all Descendant nodes in enumerated list
		/// </summary>
		/// <returns></returns>
		// Token: 0x060000FC RID: 252 RVA: 0x00008A3F File Offset: 0x00006C3F
		public IEnumerable<HtmlNode> Descendants()
		{
			return this.Descendants(0);
		}

		/// <summary>
		/// Gets all Descendant nodes in enumerated list
		/// </summary>
		/// <returns></returns>
		// Token: 0x060000FD RID: 253 RVA: 0x00008A48 File Offset: 0x00006C48
		public IEnumerable<HtmlNode> Descendants(int level)
		{
			if (level > HtmlDocument.MaxDepthLevel)
			{
				throw new ArgumentException("The document is too complex to parse");
			}
			foreach (HtmlNode node in ((IEnumerable<HtmlNode>)this.ChildNodes))
			{
				yield return node;
				foreach (HtmlNode htmlNode in node.Descendants(level + 1))
				{
					yield return htmlNode;
				}
				IEnumerator<HtmlNode> enumerator2 = null;
				node = null;
			}
			IEnumerator<HtmlNode> enumerator = null;
			yield break;
			yield break;
		}

		/// <summary>
		/// Get all descendant nodes with matching name
		/// </summary>
		/// <param name="name"></param>
		/// <returns></returns>
		// Token: 0x060000FE RID: 254 RVA: 0x00008A5F File Offset: 0x00006C5F
		public IEnumerable<HtmlNode> Descendants(string name)
		{
			name = name.ToLowerInvariant();
			foreach (HtmlNode htmlNode in this.Descendants())
			{
				if (htmlNode.Name.Equals(name))
				{
					yield return htmlNode;
				}
			}
			IEnumerator<HtmlNode> enumerator = null;
			yield break;
			yield break;
		}

		/// <summary>
		/// Returns a collection of all descendant nodes of this element, in document order
		/// </summary>
		/// <returns></returns>
		// Token: 0x060000FF RID: 255 RVA: 0x00008A76 File Offset: 0x00006C76
		public IEnumerable<HtmlNode> DescendantsAndSelf()
		{
			yield return this;
			foreach (HtmlNode htmlNode in this.Descendants())
			{
				if (htmlNode != null)
				{
					yield return htmlNode;
				}
			}
			IEnumerator<HtmlNode> enumerator = null;
			yield break;
			yield break;
		}

		/// <summary>
		/// Gets all descendant nodes including this node
		/// </summary>
		/// <param name="name"></param>
		/// <returns></returns>
		// Token: 0x06000100 RID: 256 RVA: 0x00008A86 File Offset: 0x00006C86
		public IEnumerable<HtmlNode> DescendantsAndSelf(string name)
		{
			yield return this;
			foreach (HtmlNode htmlNode in this.Descendants())
			{
				if (htmlNode.Name == name)
				{
					yield return htmlNode;
				}
			}
			IEnumerator<HtmlNode> enumerator = null;
			yield break;
			yield break;
		}

		/// <summary>
		/// Gets first generation child node matching name
		/// </summary>
		/// <param name="name"></param>
		/// <returns></returns>
		// Token: 0x06000101 RID: 257 RVA: 0x00008AA0 File Offset: 0x00006CA0
		public HtmlNode Element(string name)
		{
			foreach (HtmlNode htmlNode in ((IEnumerable<HtmlNode>)this.ChildNodes))
			{
				if (htmlNode.Name == name)
				{
					return htmlNode;
				}
			}
			return null;
		}

		/// <summary>
		/// Gets matching first generation child nodes matching name
		/// </summary>
		/// <param name="name"></param>
		/// <returns></returns>
		// Token: 0x06000102 RID: 258 RVA: 0x00008AFC File Offset: 0x00006CFC
		public IEnumerable<HtmlNode> Elements(string name)
		{
			foreach (HtmlNode htmlNode in ((IEnumerable<HtmlNode>)this.ChildNodes))
			{
				if (htmlNode.Name == name)
				{
					yield return htmlNode;
				}
			}
			IEnumerator<HtmlNode> enumerator = null;
			yield break;
			yield break;
		}

		/// <summary>
		/// Helper method to get the value of an attribute of this node. If the attribute is not found, the default value will be returned.
		/// </summary>
		/// <param name="name">The name of the attribute to get. May not be <c>null</c>.</param>
		/// <param name="def">The default value to return if not found.</param>
		/// <returns>The value of the attribute if found, the default value if not found.</returns>
		// Token: 0x06000103 RID: 259 RVA: 0x00008B14 File Offset: 0x00006D14
		public string GetAttributeValue(string name, string def)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (!this.HasAttributes)
			{
				return def;
			}
			HtmlAttribute htmlAttribute = this.Attributes[name];
			if (htmlAttribute == null)
			{
				return def;
			}
			return htmlAttribute.Value;
		}

		/// <summary>
		/// Helper method to get the value of an attribute of this node. If the attribute is not found, the default value will be returned.
		/// </summary>
		/// <param name="name">The name of the attribute to get. May not be <c>null</c>.</param>
		/// <param name="def">The default value to return if not found.</param>
		/// <returns>The value of the attribute if found, the default value if not found.</returns>
		// Token: 0x06000104 RID: 260 RVA: 0x00008B54 File Offset: 0x00006D54
		public int GetAttributeValue(string name, int def)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (!this.HasAttributes)
			{
				return def;
			}
			HtmlAttribute htmlAttribute = this.Attributes[name];
			if (htmlAttribute == null)
			{
				return def;
			}
			int num;
			try
			{
				num = Convert.ToInt32(htmlAttribute.Value);
			}
			catch
			{
				num = def;
			}
			return num;
		}

		/// <summary>
		/// Helper method to get the value of an attribute of this node. If the attribute is not found, the default value will be returned.
		/// </summary>
		/// <param name="name">The name of the attribute to get. May not be <c>null</c>.</param>
		/// <param name="def">The default value to return if not found.</param>
		/// <returns>The value of the attribute if found, the default value if not found.</returns>
		// Token: 0x06000105 RID: 261 RVA: 0x00008BB0 File Offset: 0x00006DB0
		public bool GetAttributeValue(string name, bool def)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (!this.HasAttributes)
			{
				return def;
			}
			HtmlAttribute htmlAttribute = this.Attributes[name];
			if (htmlAttribute == null)
			{
				return def;
			}
			bool flag;
			try
			{
				flag = Convert.ToBoolean(htmlAttribute.Value);
			}
			catch
			{
				flag = def;
			}
			return flag;
		}

		/// <summary>
		/// Inserts the specified node immediately after the specified reference node.
		/// </summary>
		/// <param name="newChild">The node to insert. May not be <c>null</c>.</param>
		/// <param name="refChild">The node that is the reference node. The newNode is placed after the refNode.</param>
		/// <returns>The node being inserted.</returns>
		// Token: 0x06000106 RID: 262 RVA: 0x00008C0C File Offset: 0x00006E0C
		public HtmlNode InsertAfter(HtmlNode newChild, HtmlNode refChild)
		{
			if (newChild == null)
			{
				throw new ArgumentNullException("newChild");
			}
			if (refChild == null)
			{
				return this.PrependChild(newChild);
			}
			if (newChild == refChild)
			{
				return newChild;
			}
			int num = -1;
			if (this._childnodes != null)
			{
				num = this._childnodes[refChild];
			}
			if (num == -1)
			{
				throw new ArgumentException(HtmlDocument.HtmlExceptionRefNotChild);
			}
			if (this._childnodes != null)
			{
				this._childnodes.Insert(num + 1, newChild);
			}
			this._ownerdocument.SetIdForNode(newChild, newChild.GetId());
			this.SetChanged();
			return newChild;
		}

		/// <summary>
		/// Inserts the specified node immediately before the specified reference node.
		/// </summary>
		/// <param name="newChild">The node to insert. May not be <c>null</c>.</param>
		/// <param name="refChild">The node that is the reference node. The newChild is placed before this node.</param>
		/// <returns>The node being inserted.</returns>
		// Token: 0x06000107 RID: 263 RVA: 0x00008C90 File Offset: 0x00006E90
		public HtmlNode InsertBefore(HtmlNode newChild, HtmlNode refChild)
		{
			if (newChild == null)
			{
				throw new ArgumentNullException("newChild");
			}
			if (refChild == null)
			{
				return this.AppendChild(newChild);
			}
			if (newChild == refChild)
			{
				return newChild;
			}
			int num = -1;
			if (this._childnodes != null)
			{
				num = this._childnodes[refChild];
			}
			if (num == -1)
			{
				throw new ArgumentException(HtmlDocument.HtmlExceptionRefNotChild);
			}
			if (this._childnodes != null)
			{
				this._childnodes.Insert(num, newChild);
			}
			this._ownerdocument.SetIdForNode(newChild, newChild.GetId());
			this.SetChanged();
			return newChild;
		}

		/// <summary>
		/// Adds the specified node to the beginning of the list of children of this node.
		/// </summary>
		/// <param name="newChild">The node to add. May not be <c>null</c>.</param>
		/// <returns>The node added.</returns>
		// Token: 0x06000108 RID: 264 RVA: 0x00008D10 File Offset: 0x00006F10
		public HtmlNode PrependChild(HtmlNode newChild)
		{
			if (newChild == null)
			{
				throw new ArgumentNullException("newChild");
			}
			this.ChildNodes.Prepend(newChild);
			this._ownerdocument.SetIdForNode(newChild, newChild.GetId());
			this.SetChanged();
			return newChild;
		}

		/// <summary>
		/// Adds the specified node list to the beginning of the list of children of this node.
		/// </summary>
		/// <param name="newChildren">The node list to add. May not be <c>null</c>.</param>
		// Token: 0x06000109 RID: 265 RVA: 0x00008D48 File Offset: 0x00006F48
		public void PrependChildren(HtmlNodeCollection newChildren)
		{
			if (newChildren == null)
			{
				throw new ArgumentNullException("newChildren");
			}
			foreach (HtmlNode htmlNode in ((IEnumerable<HtmlNode>)newChildren))
			{
				this.PrependChild(htmlNode);
			}
		}

		/// <summary>
		/// Removes node from parent collection
		/// </summary>
		// Token: 0x0600010A RID: 266 RVA: 0x00008DA0 File Offset: 0x00006FA0
		public void Remove()
		{
			if (this.ParentNode != null)
			{
				this.ParentNode.ChildNodes.Remove(this);
			}
		}

		/// <summary>
		/// Removes all the children and/or attributes of the current node.
		/// </summary>
		// Token: 0x0600010B RID: 267 RVA: 0x00008DBC File Offset: 0x00006FBC
		public void RemoveAll()
		{
			this.RemoveAllChildren();
			if (this.HasAttributes)
			{
				this._attributes.Clear();
			}
			if (this._endnode != null && this._endnode != this && this._endnode._attributes != null)
			{
				this._endnode._attributes.Clear();
			}
			this.SetChanged();
		}

		/// <summary>
		/// Removes all the children of the current node.
		/// </summary>
		// Token: 0x0600010C RID: 268 RVA: 0x00008E18 File Offset: 0x00007018
		public void RemoveAllChildren()
		{
			if (!this.HasChildNodes)
			{
				return;
			}
			if (this._ownerdocument.OptionUseIdAttribute)
			{
				foreach (HtmlNode htmlNode in ((IEnumerable<HtmlNode>)this._childnodes))
				{
					this._ownerdocument.SetIdForNode(null, htmlNode.GetId());
				}
			}
			this._childnodes.Clear();
			this.SetChanged();
		}

		/// <summary>
		/// Removes the specified child node.
		/// </summary>
		/// <param name="oldChild">The node being removed. May not be <c>null</c>.</param>
		/// <returns>The node removed.</returns>
		// Token: 0x0600010D RID: 269 RVA: 0x00008E98 File Offset: 0x00007098
		public HtmlNode RemoveChild(HtmlNode oldChild)
		{
			if (oldChild == null)
			{
				throw new ArgumentNullException("oldChild");
			}
			int num = -1;
			if (this._childnodes != null)
			{
				num = this._childnodes[oldChild];
			}
			if (num == -1)
			{
				throw new ArgumentException(HtmlDocument.HtmlExceptionRefNotChild);
			}
			if (this._childnodes != null)
			{
				this._childnodes.Remove(num);
			}
			this._ownerdocument.SetIdForNode(null, oldChild.GetId());
			this.SetChanged();
			return oldChild;
		}

		/// <summary>
		/// Removes the specified child node.
		/// </summary>
		/// <param name="oldChild">The node being removed. May not be <c>null</c>.</param>
		/// <param name="keepGrandChildren">true to keep grand children of the node, false otherwise.</param>
		/// <returns>The node removed.</returns>
		// Token: 0x0600010E RID: 270 RVA: 0x00008F08 File Offset: 0x00007108
		public HtmlNode RemoveChild(HtmlNode oldChild, bool keepGrandChildren)
		{
			if (oldChild == null)
			{
				throw new ArgumentNullException("oldChild");
			}
			if (oldChild._childnodes != null && keepGrandChildren)
			{
				HtmlNode htmlNode = oldChild.PreviousSibling;
				foreach (HtmlNode htmlNode2 in ((IEnumerable<HtmlNode>)oldChild._childnodes))
				{
					htmlNode = this.InsertAfter(htmlNode2, htmlNode);
				}
			}
			this.RemoveChild(oldChild);
			this.SetChanged();
			return oldChild;
		}

		/// <summary>
		/// Replaces the child node oldChild with newChild node.
		/// </summary>
		/// <param name="newChild">The new node to put in the child list.</param>
		/// <param name="oldChild">The node being replaced in the list.</param>
		/// <returns>The node replaced.</returns>
		// Token: 0x0600010F RID: 271 RVA: 0x00008F88 File Offset: 0x00007188
		public HtmlNode ReplaceChild(HtmlNode newChild, HtmlNode oldChild)
		{
			if (newChild == null)
			{
				return this.RemoveChild(oldChild);
			}
			if (oldChild == null)
			{
				return this.AppendChild(newChild);
			}
			int num = -1;
			if (this._childnodes != null)
			{
				num = this._childnodes[oldChild];
			}
			if (num == -1)
			{
				throw new ArgumentException(HtmlDocument.HtmlExceptionRefNotChild);
			}
			if (this._childnodes != null)
			{
				this._childnodes.Replace(num, newChild);
			}
			this._ownerdocument.SetIdForNode(null, oldChild.GetId());
			this._ownerdocument.SetIdForNode(newChild, newChild.GetId());
			this.SetChanged();
			return newChild;
		}

		/// <summary>
		/// Helper method to set the value of an attribute of this node. If the attribute is not found, it will be created automatically.
		/// </summary>
		/// <param name="name">The name of the attribute to set. May not be null.</param>
		/// <param name="value">The value for the attribute.</param>
		/// <returns>The corresponding attribute instance.</returns>
		// Token: 0x06000110 RID: 272 RVA: 0x00009014 File Offset: 0x00007214
		public HtmlAttribute SetAttributeValue(string name, string value)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			HtmlAttribute htmlAttribute = this.Attributes[name];
			if (htmlAttribute == null)
			{
				return this.Attributes.Append(this._ownerdocument.CreateAttribute(name, value));
			}
			htmlAttribute.Value = value;
			return htmlAttribute;
		}

		/// <summary>
		/// Saves all the children of the node to the specified TextWriter.
		/// </summary>
		/// <param name="outText">The TextWriter to which you want to save.</param>
		/// <param name="level">Identifies the level we are in starting at root with 0</param>
		// Token: 0x06000111 RID: 273 RVA: 0x00009060 File Offset: 0x00007260
		public void WriteContentTo(TextWriter outText, int level = 0)
		{
			if (level > HtmlDocument.MaxDepthLevel)
			{
				throw new ArgumentException("The document is too complex to parse");
			}
			if (this._childnodes == null)
			{
				return;
			}
			foreach (HtmlNode htmlNode in ((IEnumerable<HtmlNode>)this._childnodes))
			{
				htmlNode.WriteTo(outText, level + 1);
			}
		}

		/// <summary>
		/// Saves all the children of the node to a string.
		/// </summary>
		/// <returns>The saved string.</returns>
		// Token: 0x06000112 RID: 274 RVA: 0x000090CC File Offset: 0x000072CC
		public string WriteContentTo()
		{
			StringWriter stringWriter = new StringWriter();
			this.WriteContentTo(stringWriter, 0);
			stringWriter.Flush();
			return stringWriter.ToString();
		}

		/// <summary>
		/// Saves the current node to the specified TextWriter.
		/// </summary>
		/// <param name="outText">The TextWriter to which you want to save.</param>
		/// <param name="level">identifies the level we are in starting at root with 0</param>
		// Token: 0x06000113 RID: 275 RVA: 0x000090F4 File Offset: 0x000072F4
		public void WriteTo(TextWriter outText, int level = 0)
		{
			switch (this._nodetype)
			{
			case HtmlNodeType.Document:
				if (this._ownerdocument.OptionOutputAsXml)
				{
					outText.Write("<?xml version=\"1.0\" encoding=\"" + this._ownerdocument.GetOutEncoding().BodyName + "\"?>");
					if (this._ownerdocument.DocumentNode.HasChildNodes)
					{
						int num = this._ownerdocument.DocumentNode._childnodes.Count;
						if (num > 0)
						{
							if (this._ownerdocument.GetXmlDeclaration() != null)
							{
								num--;
							}
							if (num > 1)
							{
								if (!this._ownerdocument.BackwardCompatibility)
								{
									this.WriteContentTo(outText, level);
									return;
								}
								if (this._ownerdocument.OptionOutputUpperCase)
								{
									outText.Write("<SPAN>");
									this.WriteContentTo(outText, level);
									outText.Write("</SPAN>");
									return;
								}
								outText.Write("<span>");
								this.WriteContentTo(outText, level);
								outText.Write("</span>");
								return;
							}
						}
					}
				}
				this.WriteContentTo(outText, level);
				return;
			case HtmlNodeType.Element:
			{
				string text = (this._ownerdocument.OptionOutputUpperCase ? this.Name.ToUpper() : this.Name);
				if (this._ownerdocument.OptionOutputOriginalCase)
				{
					text = this.OriginalName;
				}
				if (this._ownerdocument.OptionOutputAsXml)
				{
					if (text.Length <= 0 || text[0] == '?' || text.Trim().Length == 0)
					{
						return;
					}
					text = HtmlDocument.GetXmlName(text);
				}
				outText.Write("<" + text);
				this.WriteAttributes(outText, false);
				if (this.HasChildNodes)
				{
					outText.Write(">");
					bool flag = false;
					if (this._ownerdocument.OptionOutputAsXml && HtmlNode.IsCDataElement(this.Name))
					{
						flag = true;
						outText.Write("\r\n//<![CDATA[\r\n");
					}
					if (flag)
					{
						if (this.HasChildNodes)
						{
							this.ChildNodes[0].WriteTo(outText, level);
						}
						outText.Write("\r\n//]]>//\r\n");
					}
					else
					{
						this.WriteContentTo(outText, level);
					}
					if (!this._isImplicitEnd)
					{
						outText.Write("</" + text);
						if (!this._ownerdocument.OptionOutputAsXml)
						{
							this.WriteAttributes(outText, true);
						}
						outText.Write(">");
						return;
					}
				}
				else if (HtmlNode.IsEmptyElement(this.Name))
				{
					if (this._ownerdocument.OptionWriteEmptyNodes || this._ownerdocument.OptionOutputAsXml)
					{
						outText.Write(" />");
						return;
					}
					if (this.Name.Length > 0 && this.Name[0] == '?')
					{
						outText.Write("?");
					}
					outText.Write(">");
					return;
				}
				else if (!this._isImplicitEnd)
				{
					outText.Write("></" + text + ">");
				}
				return;
			}
			case HtmlNodeType.Comment:
			{
				string text2 = ((HtmlCommentNode)this).Comment;
				if (!this._ownerdocument.OptionOutputAsXml)
				{
					outText.Write(text2);
					return;
				}
				HtmlCommentNode htmlCommentNode = (HtmlCommentNode)this;
				if (!this._ownerdocument.BackwardCompatibility && htmlCommentNode.Comment.ToLowerInvariant().StartsWith("<!doctype"))
				{
					outText.Write(htmlCommentNode.Comment);
					return;
				}
				outText.Write("<!--" + HtmlNode.GetXmlComment(htmlCommentNode) + " -->");
				return;
			}
			case HtmlNodeType.Text:
			{
				string text2 = ((HtmlTextNode)this).Text;
				outText.Write(this._ownerdocument.OptionOutputAsXml ? HtmlDocument.HtmlEncodeWithCompatibility(text2, this._ownerdocument.BackwardCompatibility) : text2);
				return;
			}
			default:
				return;
			}
		}

		/// <summary>
		/// Saves the current node to the specified XmlWriter.
		/// </summary>
		/// <param name="writer">The XmlWriter to which you want to save.</param>
		// Token: 0x06000114 RID: 276 RVA: 0x00009474 File Offset: 0x00007674
		public void WriteTo(XmlWriter writer)
		{
			switch (this._nodetype)
			{
			case HtmlNodeType.Document:
			{
				writer.WriteProcessingInstruction("xml", "version=\"1.0\" encoding=\"" + this._ownerdocument.GetOutEncoding().BodyName + "\"");
				if (!this.HasChildNodes)
				{
					return;
				}
				using (IEnumerator<HtmlNode> enumerator = ((IEnumerable<HtmlNode>)this.ChildNodes).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						HtmlNode htmlNode = enumerator.Current;
						htmlNode.WriteTo(writer);
					}
					return;
				}
				break;
			}
			case HtmlNodeType.Element:
			{
				string text = (this._ownerdocument.OptionOutputUpperCase ? this.Name.ToUpper() : this.Name);
				if (this._ownerdocument.OptionOutputOriginalCase)
				{
					text = this.OriginalName;
				}
				writer.WriteStartElement(text);
				HtmlNode.WriteAttributes(writer, this);
				if (this.HasChildNodes)
				{
					foreach (HtmlNode htmlNode2 in ((IEnumerable<HtmlNode>)this.ChildNodes))
					{
						htmlNode2.WriteTo(writer);
					}
				}
				writer.WriteEndElement();
				return;
			}
			case HtmlNodeType.Comment:
				writer.WriteComment(HtmlNode.GetXmlComment((HtmlCommentNode)this));
				return;
			case HtmlNodeType.Text:
				break;
			default:
				return;
			}
			string text2 = ((HtmlTextNode)this).Text;
			writer.WriteString(text2);
		}

		/// <summary>
		/// Saves the current node to a string.
		/// </summary>
		/// <returns>The saved string.</returns>
		// Token: 0x06000115 RID: 277 RVA: 0x000095C8 File Offset: 0x000077C8
		public string WriteTo()
		{
			string text;
			using (StringWriter stringWriter = new StringWriter())
			{
				this.WriteTo(stringWriter, 0);
				stringWriter.Flush();
				text = stringWriter.ToString();
			}
			return text;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00009610 File Offset: 0x00007810
		internal void SetChanged()
		{
			this._changed = true;
			if (this.ParentNode != null)
			{
				this.ParentNode.SetChanged();
			}
		}

		// Token: 0x06000117 RID: 279 RVA: 0x0000962C File Offset: 0x0000782C
		private void UpdateHtml()
		{
			this._innerhtml = this.WriteContentTo();
			this._outerhtml = this.WriteTo();
			this._changed = false;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00009650 File Offset: 0x00007850
		internal static string GetXmlComment(HtmlCommentNode comment)
		{
			string comment2 = comment.Comment;
			return comment2.Substring(4, comment2.Length - 7).Replace("--", " - -");
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00009684 File Offset: 0x00007884
		internal static void WriteAttributes(XmlWriter writer, HtmlNode node)
		{
			if (!node.HasAttributes)
			{
				return;
			}
			foreach (HtmlAttribute htmlAttribute in node.Attributes.Hashitems.Values)
			{
				writer.WriteAttributeString(htmlAttribute.XmlName, htmlAttribute.Value);
			}
		}

		// Token: 0x0600011A RID: 282 RVA: 0x000096F8 File Offset: 0x000078F8
		internal void CloseNode(HtmlNode endnode, int level = 0)
		{
			if (level > HtmlDocument.MaxDepthLevel)
			{
				throw new ArgumentException("The document is too complex to parse");
			}
			if (!this._ownerdocument.OptionAutoCloseOnEnd && this._childnodes != null)
			{
				foreach (HtmlNode htmlNode in ((IEnumerable<HtmlNode>)this._childnodes))
				{
					if (!htmlNode.Closed)
					{
						HtmlNode htmlNode2 = new HtmlNode(this.NodeType, this._ownerdocument, -1);
						htmlNode2._endnode = htmlNode2;
						htmlNode.CloseNode(htmlNode2, level + 1);
					}
				}
			}
			if (!this.Closed)
			{
				this._endnode = endnode;
				if (this._ownerdocument.Openednodes != null)
				{
					this._ownerdocument.Openednodes.Remove(this._outerstartindex);
				}
				if (Utilities.GetDictionaryValueOrNull<string, HtmlNode>(this._ownerdocument.Lastnodes, this.Name) == this)
				{
					this._ownerdocument.Lastnodes.Remove(this.Name);
					this._ownerdocument.UpdateLastParentNode();
				}
				if (endnode == this)
				{
					return;
				}
				this._innerstartindex = this._outerstartindex + this._outerlength;
				this._innerlength = endnode._outerstartindex - this._innerstartindex;
				this._outerlength = endnode._outerstartindex + endnode._outerlength - this._outerstartindex;
			}
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00009848 File Offset: 0x00007A48
		internal string GetId()
		{
			HtmlAttribute htmlAttribute = this.Attributes["id"];
			if (htmlAttribute != null)
			{
				return htmlAttribute.Value;
			}
			return string.Empty;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00009878 File Offset: 0x00007A78
		internal void SetId(string id)
		{
			HtmlAttribute htmlAttribute = this.Attributes["id"] ?? this._ownerdocument.CreateAttribute("id");
			htmlAttribute.Value = id;
			this._ownerdocument.SetIdForNode(this, htmlAttribute.Value);
			this.SetChanged();
		}

		// Token: 0x0600011D RID: 285 RVA: 0x000098CC File Offset: 0x00007ACC
		internal void WriteAttribute(TextWriter outText, HtmlAttribute att)
		{
			if (att.Value == null)
			{
				return;
			}
			string text = ((att.QuoteType == AttributeValueQuote.DoubleQuote) ? "\"" : "'");
			string text2;
			if (this._ownerdocument.OptionOutputAsXml)
			{
				text2 = (this._ownerdocument.OptionOutputUpperCase ? att.XmlName.ToUpper() : att.XmlName);
				if (this._ownerdocument.OptionOutputOriginalCase)
				{
					text2 = att.OriginalName;
				}
				outText.Write(string.Concat(new string[]
				{
					" ",
					text2,
					"=",
					text,
					HtmlDocument.HtmlEncodeWithCompatibility(att.XmlValue, this._ownerdocument.BackwardCompatibility),
					text
				}));
				return;
			}
			text2 = (this._ownerdocument.OptionOutputUpperCase ? att.Name.ToUpper() : att.Name);
			if (this._ownerdocument.OptionOutputOriginalCase)
			{
				text2 = att.OriginalName;
			}
			if (att.Name.Length >= 4 && att.Name[0] == '<' && att.Name[1] == '%' && att.Name[att.Name.Length - 1] == '>' && att.Name[att.Name.Length - 2] == '%')
			{
				outText.Write(" " + text2);
				return;
			}
			if (!this._ownerdocument.OptionOutputOptimizeAttributeValues)
			{
				outText.Write(string.Concat(new string[] { " ", text2, "=", text, att.Value, text }));
				return;
			}
			if (att.Value.IndexOfAny(new char[] { '\n', '\r', '\t', ' ' }) < 0)
			{
				outText.Write(" " + text2 + "=" + att.Value);
				return;
			}
			outText.Write(string.Concat(new string[] { " ", text2, "=", text, att.Value, text }));
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00009AE4 File Offset: 0x00007CE4
		internal void WriteAttributes(TextWriter outText, bool closing)
		{
			if (!this._ownerdocument.OptionOutputAsXml)
			{
				if (!closing)
				{
					if (this._attributes != null)
					{
						foreach (HtmlAttribute htmlAttribute in ((IEnumerable<HtmlAttribute>)this._attributes))
						{
							this.WriteAttribute(outText, htmlAttribute);
						}
					}
					if (!this._ownerdocument.OptionAddDebuggingAttributes)
					{
						return;
					}
					this.WriteAttribute(outText, this._ownerdocument.CreateAttribute("_closed", this.Closed.ToString()));
					this.WriteAttribute(outText, this._ownerdocument.CreateAttribute("_children", this.ChildNodes.Count.ToString()));
					int num = 0;
					using (IEnumerator<HtmlNode> enumerator2 = ((IEnumerable<HtmlNode>)this.ChildNodes).GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							HtmlNode htmlNode = enumerator2.Current;
							this.WriteAttribute(outText, this._ownerdocument.CreateAttribute("_child_" + num, htmlNode.Name));
							num++;
						}
						return;
					}
				}
				if (this._endnode == null || this._endnode._attributes == null || this._endnode == this)
				{
					return;
				}
				foreach (HtmlAttribute htmlAttribute2 in ((IEnumerable<HtmlAttribute>)this._endnode._attributes))
				{
					this.WriteAttribute(outText, htmlAttribute2);
				}
				if (!this._ownerdocument.OptionAddDebuggingAttributes)
				{
					return;
				}
				this.WriteAttribute(outText, this._ownerdocument.CreateAttribute("_closed", this.Closed.ToString()));
				this.WriteAttribute(outText, this._ownerdocument.CreateAttribute("_children", this.ChildNodes.Count.ToString()));
				return;
			}
			if (this._attributes == null)
			{
				return;
			}
			foreach (HtmlAttribute htmlAttribute3 in this._attributes.Hashitems.Values)
			{
				this.WriteAttribute(outText, htmlAttribute3);
			}
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00009D34 File Offset: 0x00007F34
		private string GetRelativeXpath()
		{
			if (this.ParentNode == null)
			{
				return this.Name;
			}
			if (this.NodeType == HtmlNodeType.Document)
			{
				return string.Empty;
			}
			int num = 1;
			foreach (HtmlNode htmlNode in ((IEnumerable<HtmlNode>)this.ParentNode.ChildNodes))
			{
				if (!(htmlNode.Name != this.Name))
				{
					if (htmlNode == this)
					{
						break;
					}
					num++;
				}
			}
			return string.Concat(new object[] { this.Name, "[", num, "]" });
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00009DE8 File Offset: 0x00007FE8
		private bool IsSingleElementNode()
		{
			int num = 0;
			for (HtmlNode htmlNode = this.FirstChild; htmlNode != null; htmlNode = htmlNode.NextSibling)
			{
				if (htmlNode.NodeType == HtmlNodeType.Element && htmlNode.OuterHtml != "\r\n")
				{
					num++;
				}
			}
			return num <= 1;
		}

		/// <summary>
		/// Adds one or more classes to this node.
		/// </summary>
		/// <param name="name">The node list to add. May not be null.</param>
		// Token: 0x06000121 RID: 289 RVA: 0x00009E30 File Offset: 0x00008030
		public void AddClass(string name)
		{
			this.AddClass(name, false);
		}

		/// <summary>
		/// Adds one or more classes to this node.
		/// </summary>
		/// <param name="name">The node list to add. May not be null.</param>
		/// <param name="throwError">true to throw Error if class name exists, false otherwise.</param>
		// Token: 0x06000122 RID: 290 RVA: 0x00009E3C File Offset: 0x0000803C
		public void AddClass(string name, bool throwError)
		{
			IEnumerable<HtmlAttribute> enumerable = this.Attributes.AttributesWithName("class");
			if (!this.IsEmpty(enumerable))
			{
				using (IEnumerator<HtmlAttribute> enumerator = enumerable.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						HtmlAttribute htmlAttribute = enumerator.Current;
						if (htmlAttribute.Value.Equals(name) || htmlAttribute.Value.Contains(name))
						{
							if (throwError)
							{
								throw new Exception(HtmlDocument.HtmlExceptionClassExists);
							}
						}
						else
						{
							this.SetAttributeValue(htmlAttribute.Name, htmlAttribute.Value + " " + name);
						}
					}
					return;
				}
			}
			HtmlAttribute htmlAttribute2 = this._ownerdocument.CreateAttribute("class", name);
			this.Attributes.Append(htmlAttribute2);
		}

		/// <summary>
		/// Removes the class attribute from the node.
		/// </summary>
		// Token: 0x06000123 RID: 291 RVA: 0x00009F00 File Offset: 0x00008100
		public void RemoveClass()
		{
			this.RemoveClass(false);
		}

		/// <summary>
		/// Removes the class attribute from the node.
		/// </summary>
		/// <param name="throwError">true to throw Error if class name doesn't exist, false otherwise.</param>
		// Token: 0x06000124 RID: 292 RVA: 0x00009F0C File Offset: 0x0000810C
		public void RemoveClass(bool throwError)
		{
			IEnumerable<HtmlAttribute> enumerable = this.Attributes.AttributesWithName("class");
			if (this.IsEmpty(enumerable) && throwError)
			{
				throw new Exception(HtmlDocument.HtmlExceptionClassDoesNotExist);
			}
			foreach (HtmlAttribute htmlAttribute in enumerable)
			{
				this.Attributes.Remove(htmlAttribute);
			}
		}

		/// <summary>
		/// Removes the specified class from the node.
		/// </summary>
		/// <param name="name">The class being removed. May not be <c>null</c>.</param>
		// Token: 0x06000125 RID: 293 RVA: 0x00009F80 File Offset: 0x00008180
		public void RemoveClass(string name)
		{
			this.RemoveClass(name, false);
		}

		/// <summary>
		/// Removes the specified class from the node.
		/// </summary>
		/// <param name="name">The class being removed. May not be <c>null</c>.</param>
		/// <param name="throwError">true to throw Error if class name doesn't exist, false otherwise.</param>
		// Token: 0x06000126 RID: 294 RVA: 0x00009F8C File Offset: 0x0000818C
		public void RemoveClass(string name, bool throwError)
		{
			IEnumerable<HtmlAttribute> enumerable = this.Attributes.AttributesWithName("class");
			if (this.IsEmpty(enumerable) && throwError)
			{
				throw new Exception(HtmlDocument.HtmlExceptionClassDoesNotExist);
			}
			foreach (HtmlAttribute htmlAttribute in enumerable)
			{
				if (htmlAttribute.Value != null)
				{
					if (htmlAttribute.Value.Equals(name))
					{
						this.Attributes.Remove(htmlAttribute);
					}
					else if (htmlAttribute.Value.Contains(name))
					{
						string[] array = htmlAttribute.Value.Split(new char[] { ' ' });
						string text = "";
						foreach (string text2 in array)
						{
							if (!text2.Equals(name))
							{
								text = text + text2 + " ";
							}
						}
						text = text.Trim();
						this.SetAttributeValue(htmlAttribute.Name, text);
					}
					else if (throwError)
					{
						throw new Exception(HtmlDocument.HtmlExceptionClassDoesNotExist);
					}
					if (string.IsNullOrEmpty(htmlAttribute.Value))
					{
						this.Attributes.Remove(htmlAttribute);
					}
				}
			}
		}

		/// <summary>
		/// Replaces the class name oldClass with newClass name.
		/// </summary>
		/// <param name="newClass">The new class name.</param>
		/// <param name="oldClass">The class being replaced.</param>
		// Token: 0x06000127 RID: 295 RVA: 0x0000A0C0 File Offset: 0x000082C0
		public void ReplaceClass(string newClass, string oldClass)
		{
			this.ReplaceClass(newClass, oldClass, false);
		}

		/// <summary>
		/// Replaces the class name oldClass with newClass name.
		/// </summary>
		/// <param name="newClass">The new class name.</param>
		/// <param name="oldClass">The class being replaced.</param>
		/// <param name="throwError">true to throw Error if class name doesn't exist, false otherwise.</param>
		// Token: 0x06000128 RID: 296 RVA: 0x0000A0CC File Offset: 0x000082CC
		public void ReplaceClass(string newClass, string oldClass, bool throwError)
		{
			if (string.IsNullOrEmpty(newClass))
			{
				this.RemoveClass(oldClass);
			}
			if (string.IsNullOrEmpty(oldClass))
			{
				this.AddClass(newClass);
			}
			IEnumerable<HtmlAttribute> enumerable = this.Attributes.AttributesWithName("class");
			if (this.IsEmpty(enumerable) && throwError)
			{
				throw new Exception(HtmlDocument.HtmlExceptionClassDoesNotExist);
			}
			foreach (HtmlAttribute htmlAttribute in enumerable)
			{
				if (htmlAttribute.Value != null)
				{
					if (htmlAttribute.Value.Equals(oldClass) || htmlAttribute.Value.Contains(oldClass))
					{
						string text = htmlAttribute.Value.Replace(oldClass, newClass);
						this.SetAttributeValue(htmlAttribute.Name, text);
					}
					else if (throwError)
					{
						throw new Exception(HtmlDocument.HtmlExceptionClassDoesNotExist);
					}
				}
			}
		}

		/// <summary>Gets the CSS Class from the node.</summary>
		/// <returns>
		///     The CSS Class from the node
		/// </returns>
		// Token: 0x06000129 RID: 297 RVA: 0x0000A1A4 File Offset: 0x000083A4
		public IEnumerable<string> GetClasses()
		{
			IEnumerable<HtmlAttribute> enumerable = this.Attributes.AttributesWithName("class");
			foreach (HtmlAttribute htmlAttribute in enumerable)
			{
				string[] array = htmlAttribute.Value.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
				foreach (string text in array)
				{
					yield return text;
				}
				string[] array2 = null;
			}
			IEnumerator<HtmlAttribute> enumerator = null;
			yield break;
			yield break;
		}

		/// <summary>Check if the node class has the parameter class.</summary>
		/// <param name="class">The class.</param>
		/// <returns>True if node class has the parameter class, false if not.</returns>
		// Token: 0x0600012A RID: 298 RVA: 0x0000A1B4 File Offset: 0x000083B4
		public bool HasClass(string className)
		{
			foreach (string text in this.GetClasses())
			{
				string[] array = text.Split(new char[] { ' ' });
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] == className)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000A22C File Offset: 0x0000842C
		private bool IsEmpty(IEnumerable en)
		{
			using (IEnumerator enumerator = en.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					return false;
				}
			}
			return true;
		}

		/// <summary>
		/// Creates a new XPathNavigator object for navigating this HTML node.
		/// </summary>
		/// <returns>An XPathNavigator object. The XPathNavigator is positioned on the node from which the method was called. It is not positioned on the root of the document.</returns>
		// Token: 0x0600012C RID: 300 RVA: 0x0000A27C File Offset: 0x0000847C
		public XPathNavigator CreateNavigator()
		{
			return new HtmlNodeNavigator(this.OwnerDocument, this);
		}

		/// <summary>
		/// Creates an XPathNavigator using the root of this document.
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600012D RID: 301 RVA: 0x0000A28A File Offset: 0x0000848A
		public XPathNavigator CreateRootNavigator()
		{
			return new HtmlNodeNavigator(this.OwnerDocument, this.OwnerDocument.DocumentNode);
		}

		/// <summary>
		/// Selects a list of nodes matching the <see cref="P:HtmlAgilityPack.HtmlNode.XPath" /> expression.
		/// </summary>
		/// <param name="xpath">The XPath expression.</param>
		/// <returns>An <see cref="T:HtmlAgilityPack.HtmlNodeCollection" /> containing a collection of nodes matching the <see cref="P:HtmlAgilityPack.HtmlNode.XPath" /> query, or <c>null</c> if no node matched the XPath expression.</returns>
		// Token: 0x0600012E RID: 302 RVA: 0x0000A2A4 File Offset: 0x000084A4
		public HtmlNodeCollection SelectNodes(string xpath)
		{
			HtmlNodeCollection htmlNodeCollection = new HtmlNodeCollection(null);
			XPathNodeIterator xpathNodeIterator = new HtmlNodeNavigator(this.OwnerDocument, this).Select(xpath);
			while (xpathNodeIterator.MoveNext())
			{
				XPathNavigator xpathNavigator = xpathNodeIterator.Current;
				HtmlNodeNavigator htmlNodeNavigator = (HtmlNodeNavigator)xpathNavigator;
				htmlNodeCollection.Add(htmlNodeNavigator.CurrentNode);
			}
			if (htmlNodeCollection.Count == 0 && !this.OwnerDocument.OptionEmptyCollection)
			{
				return null;
			}
			return htmlNodeCollection;
		}

		/// <summary>
		/// Selects the first XmlNode that matches the XPath expression.
		/// </summary>
		/// <param name="xpath">The XPath expression. May not be null.</param>
		/// <returns>The first <see cref="T:HtmlAgilityPack.HtmlNode" /> that matches the XPath query or a null reference if no matching node was found.</returns>
		// Token: 0x0600012F RID: 303 RVA: 0x0000A308 File Offset: 0x00008508
		public HtmlNode SelectSingleNode(string xpath)
		{
			if (xpath == null)
			{
				throw new ArgumentNullException("xpath");
			}
			XPathNodeIterator xpathNodeIterator = new HtmlNodeNavigator(this.OwnerDocument, this).Select(xpath);
			if (!xpathNodeIterator.MoveNext())
			{
				return null;
			}
			return ((HtmlNodeNavigator)xpathNodeIterator.Current).CurrentNode;
		}

		// Token: 0x04000051 RID: 81
		internal const string DepthLevelExceptionMessage = "The document is too complex to parse";

		// Token: 0x04000052 RID: 82
		internal HtmlAttributeCollection _attributes;

		// Token: 0x04000053 RID: 83
		internal HtmlNodeCollection _childnodes;

		// Token: 0x04000054 RID: 84
		internal HtmlNode _endnode;

		// Token: 0x04000055 RID: 85
		private bool _changed;

		// Token: 0x04000056 RID: 86
		internal string _innerhtml;

		// Token: 0x04000057 RID: 87
		internal int _innerlength;

		// Token: 0x04000058 RID: 88
		internal int _innerstartindex;

		// Token: 0x04000059 RID: 89
		internal int _line;

		// Token: 0x0400005A RID: 90
		internal int _lineposition;

		// Token: 0x0400005B RID: 91
		private string _name;

		// Token: 0x0400005C RID: 92
		internal int _namelength;

		// Token: 0x0400005D RID: 93
		internal int _namestartindex;

		// Token: 0x0400005E RID: 94
		internal HtmlNode _nextnode;

		// Token: 0x0400005F RID: 95
		internal HtmlNodeType _nodetype;

		// Token: 0x04000060 RID: 96
		internal string _outerhtml;

		// Token: 0x04000061 RID: 97
		internal int _outerlength;

		// Token: 0x04000062 RID: 98
		internal int _outerstartindex;

		// Token: 0x04000063 RID: 99
		private string _optimizedName;

		// Token: 0x04000064 RID: 100
		internal HtmlDocument _ownerdocument;

		// Token: 0x04000065 RID: 101
		internal HtmlNode _parentnode;

		// Token: 0x04000066 RID: 102
		internal HtmlNode _prevnode;

		// Token: 0x04000067 RID: 103
		internal HtmlNode _prevwithsamename;

		// Token: 0x04000068 RID: 104
		internal bool _starttag;

		// Token: 0x04000069 RID: 105
		internal int _streamposition;

		// Token: 0x0400006A RID: 106
		internal bool _isImplicitEnd;

		/// <summary>
		/// Gets the name of a comment node. It is actually defined as '#comment'.
		/// </summary>
		// Token: 0x0400006B RID: 107
		public static readonly string HtmlNodeTypeNameComment = "#comment";

		/// <summary>
		/// Gets the name of the document node. It is actually defined as '#document'.
		/// </summary>
		// Token: 0x0400006C RID: 108
		public static readonly string HtmlNodeTypeNameDocument = "#document";

		/// <summary>
		/// Gets the name of a text node. It is actually defined as '#text'.
		/// </summary>
		// Token: 0x0400006D RID: 109
		public static readonly string HtmlNodeTypeNameText = "#text";

		/// <summary>
		/// Gets a collection of flags that define specific behaviors for specific element nodes.
		/// The table contains a DictionaryEntry list with the lowercase tag name as the Key, and a combination of HtmlElementFlags as the Value.
		/// </summary>
		// Token: 0x0400006E RID: 110
		public static Dictionary<string, HtmlElementFlag> ElementsFlags = new Dictionary<string, HtmlElementFlag>(StringComparer.OrdinalIgnoreCase);
	}
}
