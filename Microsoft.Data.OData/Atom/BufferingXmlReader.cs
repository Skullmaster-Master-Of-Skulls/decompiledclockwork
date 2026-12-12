using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Xml;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// XML reader which supports look-ahead.
	/// </summary>
	// Token: 0x02000223 RID: 547
	internal sealed class BufferingXmlReader : XmlReader
	{
		/// <summary>Constructor</summary>
		/// <param name="reader">The reader to wrap.</param>
		/// <param name="parentXmlBaseUri">If this reader is wrapping an inner reader of some kind, this parameter should pass the xml:base effective value of the parent.</param>
		/// <param name="documentBaseUri">The base URI for the document.</param>
		/// <param name="disableXmlBase">Flag to control if the xml:base attributes should be processed when reading.</param>
		/// <param name="maxInnerErrorDepth">The maximum number of recursive internalexception elements to allow when reading in-stream errors.</param>
		/// <param name="odataNamespace">XML namespace for data services.</param>
		// Token: 0x060010FA RID: 4346 RVA: 0x0003FC7C File Offset: 0x0003DE7C
		internal BufferingXmlReader(XmlReader reader, Uri parentXmlBaseUri, Uri documentBaseUri, bool disableXmlBase, int maxInnerErrorDepth, string odataNamespace)
		{
			this.reader = reader;
			this.documentBaseUri = documentBaseUri;
			this.disableXmlBase = disableXmlBase;
			this.maxInnerErrorDepth = maxInnerErrorDepth;
			XmlNameTable nameTable = this.reader.NameTable;
			this.XmlNamespace = nameTable.Add("http://www.w3.org/XML/1998/namespace");
			this.XmlBaseAttributeName = nameTable.Add("base");
			this.XmlLangAttributeName = nameTable.Add("lang");
			this.ODataMetadataNamespace = nameTable.Add("http://schemas.microsoft.com/ado/2007/08/dataservices/metadata");
			this.ODataNamespace = nameTable.Add(odataNamespace);
			this.ODataErrorElementName = nameTable.Add("error");
			this.bufferedNodes = new LinkedList<BufferingXmlReader.BufferedNode>();
			this.currentBufferedNode = null;
			this.endOfInputBufferedNode = BufferingXmlReader.BufferedNode.CreateEndOfInput(this.reader.NameTable);
			this.xmlBaseStack = new Stack<BufferingXmlReader.XmlBaseDefinition>();
			if (parentXmlBaseUri != null)
			{
				this.xmlBaseStack.Push(new BufferingXmlReader.XmlBaseDefinition(parentXmlBaseUri, 0));
			}
		}

		/// <summary>
		/// Returns the type of the current node.
		/// </summary>
		// Token: 0x1700039C RID: 924
		// (get) Token: 0x060010FB RID: 4347 RVA: 0x0003FD6A File Offset: 0x0003DF6A
		public override XmlNodeType NodeType
		{
			get
			{
				if (this.currentBufferedNodeToReport == null)
				{
					return this.reader.NodeType;
				}
				return this.currentBufferedNodeToReport.Value.NodeType;
			}
		}

		/// <summary>
		/// Returns true if the reader is positioned on an empty element.
		/// </summary>
		// Token: 0x1700039D RID: 925
		// (get) Token: 0x060010FC RID: 4348 RVA: 0x0003FD90 File Offset: 0x0003DF90
		public override bool IsEmptyElement
		{
			get
			{
				if (this.currentBufferedNodeToReport == null)
				{
					return this.reader.IsEmptyElement;
				}
				return this.currentBufferedNodeToReport.Value.IsEmptyElement;
			}
		}

		/// <summary>
		/// Returns the local name of the current node.
		/// </summary>
		// Token: 0x1700039E RID: 926
		// (get) Token: 0x060010FD RID: 4349 RVA: 0x0003FDB6 File Offset: 0x0003DFB6
		public override string LocalName
		{
			get
			{
				if (this.currentBufferedNodeToReport == null)
				{
					return this.reader.LocalName;
				}
				return this.currentBufferedNodeToReport.Value.LocalName;
			}
		}

		/// <summary>
		/// Returns the prefix of the current node.
		/// </summary>
		// Token: 0x1700039F RID: 927
		// (get) Token: 0x060010FE RID: 4350 RVA: 0x0003FDDC File Offset: 0x0003DFDC
		public override string Prefix
		{
			get
			{
				if (this.currentBufferedNodeToReport == null)
				{
					return this.reader.Prefix;
				}
				return this.currentBufferedNodeToReport.Value.Prefix;
			}
		}

		/// <summary>
		/// Returns the namespace URI of the current node.
		/// </summary>
		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x060010FF RID: 4351 RVA: 0x0003FE02 File Offset: 0x0003E002
		public override string NamespaceURI
		{
			get
			{
				if (this.currentBufferedNodeToReport == null)
				{
					return this.reader.NamespaceURI;
				}
				return this.currentBufferedNodeToReport.Value.NamespaceUri;
			}
		}

		/// <summary>
		/// Returns the value of the current node.
		/// </summary>
		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06001100 RID: 4352 RVA: 0x0003FE28 File Offset: 0x0003E028
		public override string Value
		{
			get
			{
				if (this.currentBufferedNodeToReport == null)
				{
					return this.reader.Value;
				}
				return this.currentBufferedNodeToReport.Value.Value;
			}
		}

		/// <summary>
		/// Returns the depth of the current node.
		/// </summary>
		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06001101 RID: 4353 RVA: 0x0003FE4E File Offset: 0x0003E04E
		public override int Depth
		{
			get
			{
				if (this.currentBufferedNodeToReport == null)
				{
					return this.reader.Depth;
				}
				return this.currentBufferedNodeToReport.Value.Depth;
			}
		}

		/// <summary>
		/// Returns true if the end of input was reached.
		/// </summary>
		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06001102 RID: 4354 RVA: 0x0003FE74 File Offset: 0x0003E074
		public override bool EOF
		{
			get
			{
				if (this.currentBufferedNodeToReport == null)
				{
					return this.reader.EOF;
				}
				return this.IsEndOfInputNode(this.currentBufferedNodeToReport.Value);
			}
		}

		/// <summary>
		/// Returns the current state of the reader.
		/// </summary>
		/// <remarks>We need to support ReadState in order for Skip to work without us implementing it again.</remarks>
		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06001103 RID: 4355 RVA: 0x0003FE9B File Offset: 0x0003E09B
		public override ReadState ReadState
		{
			get
			{
				if (this.currentBufferedNodeToReport == null)
				{
					return this.reader.ReadState;
				}
				if (this.IsEndOfInputNode(this.currentBufferedNodeToReport.Value))
				{
					return ReadState.EndOfFile;
				}
				if (this.currentBufferedNodeToReport.Value.NodeType != XmlNodeType.None)
				{
					return ReadState.Interactive;
				}
				return ReadState.Initial;
			}
		}

		/// <summary>
		/// Returns the nametable used by the reader.
		/// </summary>
		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06001104 RID: 4356 RVA: 0x0003FEDB File Offset: 0x0003E0DB
		public override XmlNameTable NameTable
		{
			get
			{
				return this.reader.NameTable;
			}
		}

		/// <summary>
		/// Returns the number of attributes on the node.
		/// </summary>
		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06001105 RID: 4357 RVA: 0x0003FEE8 File Offset: 0x0003E0E8
		public override int AttributeCount
		{
			get
			{
				if (this.currentBufferedNodeToReport == null)
				{
					return this.reader.AttributeCount;
				}
				if (this.currentBufferedNodeToReport.Value.AttributeNodes == null)
				{
					return 0;
				}
				return this.currentBufferedNodeToReport.Value.AttributeNodes.Count;
			}
		}

		/// <summary>
		/// Returns the base URI of the node - note that this is not based on the xml:base attribute, just the input streams.
		/// </summary>
		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06001106 RID: 4358 RVA: 0x0003FF27 File Offset: 0x0003E127
		public override string BaseURI
		{
			get
			{
				return null;
			}
		}

		/// <summary>
		/// Returns true if the current node has a value.
		/// </summary>
		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06001107 RID: 4359 RVA: 0x0003FF2C File Offset: 0x0003E12C
		public override bool HasValue
		{
			get
			{
				if (this.currentBufferedNodeToReport != null)
				{
					switch (this.NodeType)
					{
					case XmlNodeType.Attribute:
					case XmlNodeType.Text:
					case XmlNodeType.CDATA:
					case XmlNodeType.ProcessingInstruction:
					case XmlNodeType.Comment:
					case XmlNodeType.DocumentType:
					case XmlNodeType.Whitespace:
					case XmlNodeType.SignificantWhitespace:
					case XmlNodeType.XmlDeclaration:
						return true;
					}
					return false;
				}
				return this.reader.HasValue;
			}
		}

		/// <summary>
		/// The active XML base URI for the current node.
		/// </summary>
		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06001108 RID: 4360 RVA: 0x0003FFA1 File Offset: 0x0003E1A1
		internal Uri XmlBaseUri
		{
			get
			{
				if (this.xmlBaseStack.Count <= 0)
				{
					return null;
				}
				return this.xmlBaseStack.Peek().BaseUri;
			}
		}

		/// <summary>
		/// The active XML base URI for the parent node (parent element) of the current node.
		/// </summary>
		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06001109 RID: 4361 RVA: 0x0003FFC4 File Offset: 0x0003E1C4
		internal Uri ParentXmlBaseUri
		{
			get
			{
				if (this.xmlBaseStack.Count == 0)
				{
					return null;
				}
				BufferingXmlReader.XmlBaseDefinition xmlBaseDefinition = this.xmlBaseStack.Peek();
				if (xmlBaseDefinition.Depth == this.Depth)
				{
					if (this.xmlBaseStack.Count == 1)
					{
						return null;
					}
					xmlBaseDefinition = this.xmlBaseStack.Skip<BufferingXmlReader.XmlBaseDefinition>(1).First<BufferingXmlReader.XmlBaseDefinition>();
				}
				return xmlBaseDefinition.BaseUri;
			}
		}

		/// <summary>
		/// Flag to control whether in-stream errors should be detected when reading.
		/// </summary>
		// Token: 0x170003AB RID: 939
		// (get) Token: 0x0600110A RID: 4362 RVA: 0x00040022 File Offset: 0x0003E222
		// (set) Token: 0x0600110B RID: 4363 RVA: 0x0004002A File Offset: 0x0003E22A
		internal bool DisableInStreamErrorDetection
		{
			get
			{
				return this.disableInStreamErrorDetection;
			}
			set
			{
				this.disableInStreamErrorDetection = value;
			}
		}

		/// <summary>
		/// Reads the next node from the input.
		/// </summary>
		/// <returns>true if another node is available and the reader has moved to it; false if end of input was reached.</returns>
		// Token: 0x0600110C RID: 4364 RVA: 0x00040034 File Offset: 0x0003E234
		public override bool Read()
		{
			if (!this.disableXmlBase && this.xmlBaseStack.Count > 0)
			{
				XmlNodeType xmlNodeType = this.NodeType;
				if (xmlNodeType == XmlNodeType.Attribute)
				{
					this.MoveToElement();
					xmlNodeType = XmlNodeType.Element;
				}
				if (this.xmlBaseStack.Peek().Depth == this.Depth && (xmlNodeType == XmlNodeType.EndElement || (xmlNodeType == XmlNodeType.Element && this.IsEmptyElement)))
				{
					this.xmlBaseStack.Pop();
				}
			}
			bool flag = this.ReadInternal(this.disableInStreamErrorDetection);
			if (flag && !this.disableXmlBase && this.NodeType == XmlNodeType.Element)
			{
				string attributeWithAtomizedName = this.GetAttributeWithAtomizedName(this.XmlBaseAttributeName, this.XmlNamespace);
				if (attributeWithAtomizedName != null)
				{
					Uri uri = new Uri(attributeWithAtomizedName, UriKind.RelativeOrAbsolute);
					if (!uri.IsAbsoluteUri)
					{
						if (this.xmlBaseStack.Count == 0)
						{
							if (this.documentBaseUri == null)
							{
								throw new ODataException(Strings.ODataAtomDeserializer_RelativeUriUsedWithoutBaseUriSpecified(attributeWithAtomizedName));
							}
							uri = UriUtils.UriToAbsoluteUri(this.documentBaseUri, uri);
						}
						else
						{
							uri = UriUtils.UriToAbsoluteUri(this.xmlBaseStack.Peek().BaseUri, uri);
						}
					}
					this.xmlBaseStack.Push(new BufferingXmlReader.XmlBaseDefinition(uri, this.Depth));
				}
			}
			return flag;
		}

		/// <summary>
		/// Moves the reader to the element which owns the current attribute.
		/// </summary>
		/// <returns>true if the reader has moved (that is the current node was an attribute);
		/// false if the reader didn't move (the reader was already positioned on an element or other node).</returns>
		// Token: 0x0600110D RID: 4365 RVA: 0x00040158 File Offset: 0x0003E358
		public override bool MoveToElement()
		{
			if (this.bufferedNodes.Count <= 0)
			{
				return this.reader.MoveToElement();
			}
			this.MoveFromAttributeValueNode();
			if (this.isBuffering)
			{
				if (this.currentBufferedNodeToReport.Value.NodeType == XmlNodeType.Attribute)
				{
					this.currentBufferedNodeToReport = this.currentBufferedNode;
					return true;
				}
				return false;
			}
			else
			{
				if (this.currentBufferedNodeToReport.Value.NodeType == XmlNodeType.Attribute)
				{
					this.currentBufferedNodeToReport = this.bufferedNodes.First;
					return true;
				}
				return false;
			}
		}

		/// <summary>
		/// Moves the reader to the first attribute of the current element.
		/// </summary>
		/// <returns>true if the reader moved to the first attribute; false if there are no attribute for the current node (the reader didn't move).</returns>
		// Token: 0x0600110E RID: 4366 RVA: 0x000401D8 File Offset: 0x0003E3D8
		public override bool MoveToFirstAttribute()
		{
			if (this.bufferedNodes.Count <= 0)
			{
				return this.reader.MoveToFirstAttribute();
			}
			BufferingXmlReader.BufferedNode currentElementNode = this.GetCurrentElementNode();
			if (currentElementNode.NodeType == XmlNodeType.Element && currentElementNode.AttributeNodes.Count > 0)
			{
				this.currentAttributeNode = null;
				this.currentBufferedNodeToReport = currentElementNode.AttributeNodes.First;
				return true;
			}
			return false;
		}

		/// <summary>
		/// Moves the reader to the next attribute on the current element.
		/// </summary>
		/// <returns>true if the reader moved to the next attribute (if the node was an element it moves to the first attribute);
		/// false if the reader didn't move (no attributes for the current node).</returns>
		// Token: 0x0600110F RID: 4367 RVA: 0x00040238 File Offset: 0x0003E438
		public override bool MoveToNextAttribute()
		{
			if (this.bufferedNodes.Count <= 0)
			{
				return this.reader.MoveToNextAttribute();
			}
			LinkedListNode<BufferingXmlReader.BufferedNode> linkedListNode = this.currentAttributeNode;
			if (linkedListNode == null)
			{
				linkedListNode = this.currentBufferedNodeToReport;
			}
			if (linkedListNode.Value.NodeType == XmlNodeType.Attribute)
			{
				if (linkedListNode.Next != null)
				{
					this.currentAttributeNode = null;
					this.currentBufferedNodeToReport = linkedListNode.Next;
					return true;
				}
				return false;
			}
			else
			{
				if (this.currentBufferedNodeToReport.Value.NodeType != XmlNodeType.Element)
				{
					return false;
				}
				if (this.currentBufferedNodeToReport.Value.AttributeNodes.Count > 0)
				{
					this.currentBufferedNodeToReport = this.currentBufferedNodeToReport.Value.AttributeNodes.First;
					return true;
				}
				return false;
			}
		}

		/// <summary>
		/// Reads the next node from the value of an attribute.
		/// </summary>
		/// <returns>true if next node was available; false if end of the attribute value was reached.</returns>
		// Token: 0x06001110 RID: 4368 RVA: 0x000402EC File Offset: 0x0003E4EC
		public override bool ReadAttributeValue()
		{
			if (this.bufferedNodes.Count <= 0)
			{
				return this.reader.ReadAttributeValue();
			}
			if (this.currentBufferedNodeToReport.Value.NodeType != XmlNodeType.Attribute)
			{
				return false;
			}
			if (this.currentAttributeNode != null)
			{
				return false;
			}
			BufferingXmlReader.BufferedNode bufferedNode = new BufferingXmlReader.BufferedNode(this.currentBufferedNodeToReport.Value.Value, this.currentBufferedNodeToReport.Value.Depth, this.NameTable);
			LinkedListNode<BufferingXmlReader.BufferedNode> linkedListNode = new LinkedListNode<BufferingXmlReader.BufferedNode>(bufferedNode);
			this.currentAttributeNode = this.currentBufferedNodeToReport;
			this.currentBufferedNodeToReport = linkedListNode;
			return true;
		}

		/// <summary>
		/// Closes the reader and the underlying input.
		/// </summary>
		// Token: 0x06001111 RID: 4369 RVA: 0x00040379 File Offset: 0x0003E579
		public override void Close()
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Returns the value of an attribute based on its index.
		/// </summary>
		/// <param name="i">The index of the attribute, starts at 0.</param>
		/// <returns>The value of the attribute at index <paramref name="i" />.</returns>
		// Token: 0x06001112 RID: 4370 RVA: 0x00040380 File Offset: 0x0003E580
		public override string GetAttribute(int i)
		{
			if (this.bufferedNodes.Count <= 0)
			{
				return this.reader.GetAttribute(i);
			}
			if (i < 0 || i >= this.AttributeCount)
			{
				throw new ArgumentOutOfRangeException("i");
			}
			LinkedListNode<BufferingXmlReader.BufferedNode> linkedListNode = this.FindAttributeBufferedNode(i);
			if (linkedListNode != null)
			{
				return linkedListNode.Value.Value;
			}
			return null;
		}

		/// <summary>
		/// Returns the value of an attribute based on its fully qualified name.
		/// </summary>
		/// <param name="name">The local name of the attribute.</param>
		/// <param name="namespaceURI">The namespace URI of the attribute.</param>
		/// <returns>The value of the attribute with specified <paramref name="name" /> and <paramref name="namespaceURI" />.</returns>
		// Token: 0x06001113 RID: 4371 RVA: 0x000403D8 File Offset: 0x0003E5D8
		public override string GetAttribute(string name, string namespaceURI)
		{
			if (this.bufferedNodes.Count <= 0)
			{
				return this.reader.GetAttribute(name, namespaceURI);
			}
			LinkedListNode<BufferingXmlReader.BufferedNode> linkedListNode = this.FindAttributeBufferedNode(name, namespaceURI);
			if (linkedListNode != null)
			{
				return linkedListNode.Value.Value;
			}
			return null;
		}

		/// <summary>
		/// Returns the value of an attribute based on its name.
		/// </summary>
		/// <param name="name">The name of the attribute. (prefix:localname)</param>
		/// <returns>The value of the attribute with specified <paramref name="name" />.</returns>
		// Token: 0x06001114 RID: 4372 RVA: 0x0004041C File Offset: 0x0003E61C
		public override string GetAttribute(string name)
		{
			if (this.bufferedNodes.Count <= 0)
			{
				return this.reader.GetAttribute(name);
			}
			LinkedListNode<BufferingXmlReader.BufferedNode> linkedListNode = this.FindAttributeBufferedNode(name);
			if (linkedListNode != null)
			{
				return linkedListNode.Value.Value;
			}
			return null;
		}

		/// <summary>
		/// Looks up a namespace URI based on the prefix.
		/// </summary>
		/// <param name="prefix">The prefix to search for.</param>
		/// <returns>The namespace URI for the specified <paramref name="prefix" />.</returns>
		// Token: 0x06001115 RID: 4373 RVA: 0x0004045C File Offset: 0x0003E65C
		public override string LookupNamespace(string prefix)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Moves the reader to the attribute specified by fully qualified name.
		/// </summary>
		/// <param name="name">The local name of the attribute.</param>
		/// <param name="ns">The namespace URI of the attribute.</param>
		/// <returns>true if the attribute specified by <paramref name="name" /> and <paramref name="ns" /> was found and the reader is positioned on it;
		/// false otherwise.</returns>
		// Token: 0x06001116 RID: 4374 RVA: 0x00040464 File Offset: 0x0003E664
		public override bool MoveToAttribute(string name, string ns)
		{
			if (this.bufferedNodes.Count <= 0)
			{
				return this.reader.MoveToAttribute(name, ns);
			}
			LinkedListNode<BufferingXmlReader.BufferedNode> linkedListNode = this.FindAttributeBufferedNode(name, ns);
			if (linkedListNode != null)
			{
				this.currentAttributeNode = null;
				this.currentBufferedNodeToReport = linkedListNode;
				return true;
			}
			return false;
		}

		/// <summary>
		/// Moves the reader to the attribute specified by name.
		/// </summary>
		/// <param name="name">The name of the attribute (prefix:localname).</param>
		/// <returns>true if the attribute specified by <paramref name="name" /> was found and the reader is positioned on it;
		/// false otherwise.</returns>
		// Token: 0x06001117 RID: 4375 RVA: 0x000404AC File Offset: 0x0003E6AC
		public override bool MoveToAttribute(string name)
		{
			if (this.bufferedNodes.Count <= 0)
			{
				return this.reader.MoveToAttribute(name);
			}
			LinkedListNode<BufferingXmlReader.BufferedNode> linkedListNode = this.FindAttributeBufferedNode(name);
			if (linkedListNode != null)
			{
				this.currentAttributeNode = null;
				this.currentBufferedNodeToReport = linkedListNode;
				return true;
			}
			return false;
		}

		/// <summary>
		/// Resolves the current entity node.
		/// </summary>
		// Token: 0x06001118 RID: 4376 RVA: 0x000404F0 File Offset: 0x0003E6F0
		public override void ResolveEntity()
		{
			throw new InvalidOperationException(Strings.ODataException_GeneralError);
		}

		/// <summary>
		/// Puts the reader into the state where it buffers read nodes.
		/// </summary>
		// Token: 0x06001119 RID: 4377 RVA: 0x000404FC File Offset: 0x0003E6FC
		internal void StartBuffering()
		{
			if (this.bufferedNodes.Count == 0)
			{
				this.bufferedNodes.AddFirst(this.BufferCurrentReaderNode());
			}
			else
			{
				this.removeOnNextRead = false;
			}
			this.currentBufferedNode = this.bufferedNodes.First;
			this.currentBufferedNodeToReport = this.currentBufferedNode;
			int count = this.xmlBaseStack.Count;
			switch (count)
			{
			case 0:
				this.bufferStartXmlBaseStack = new Stack<BufferingXmlReader.XmlBaseDefinition>();
				break;
			case 1:
				this.bufferStartXmlBaseStack = new Stack<BufferingXmlReader.XmlBaseDefinition>();
				this.bufferStartXmlBaseStack.Push(this.xmlBaseStack.Peek());
				break;
			default:
			{
				BufferingXmlReader.XmlBaseDefinition[] array = this.xmlBaseStack.ToArray();
				this.bufferStartXmlBaseStack = new Stack<BufferingXmlReader.XmlBaseDefinition>(count);
				for (int i = count - 1; i >= 0; i--)
				{
					this.bufferStartXmlBaseStack.Push(array[i]);
				}
				break;
			}
			}
			this.isBuffering = true;
		}

		/// <summary>
		/// Puts the reader into the state where no buffering happen on read.
		/// Either buffered nodes are consumed or new nodes are read (and not buffered).
		/// </summary>
		// Token: 0x0600111A RID: 4378 RVA: 0x000405D8 File Offset: 0x0003E7D8
		internal void StopBuffering()
		{
			this.isBuffering = false;
			this.removeOnNextRead = true;
			this.currentBufferedNode = null;
			if (this.bufferedNodes.Count > 0)
			{
				this.currentBufferedNodeToReport = this.bufferedNodes.First;
			}
			this.xmlBaseStack = this.bufferStartXmlBaseStack;
			this.bufferStartXmlBaseStack = null;
		}

		/// <summary>
		/// The actual implementatin of the Read method. Moves the reader to the next node.
		/// </summary>
		/// <param name="ignoreInStreamErrors">true if the reader should not check for in-stream errors; otherwise false.</param>
		/// <returns>true if next node is available and the reader has moved; false if end-of-input was reached.</returns>
		// Token: 0x0600111B RID: 4379 RVA: 0x0004062C File Offset: 0x0003E82C
		private bool ReadInternal(bool ignoreInStreamErrors)
		{
			if (this.removeOnNextRead)
			{
				this.currentBufferedNodeToReport = this.currentBufferedNodeToReport.Next;
				this.bufferedNodes.RemoveFirst();
				this.removeOnNextRead = false;
			}
			bool flag;
			if (this.isBuffering)
			{
				this.MoveFromAttributeValueNode();
				if (this.currentBufferedNode.Next != null)
				{
					this.currentBufferedNode = this.currentBufferedNode.Next;
					this.currentBufferedNodeToReport = this.currentBufferedNode;
					flag = true;
				}
				else if (ignoreInStreamErrors)
				{
					flag = this.reader.Read();
					this.bufferedNodes.AddLast(this.BufferCurrentReaderNode());
					this.currentBufferedNode = this.bufferedNodes.Last;
					this.currentBufferedNodeToReport = this.currentBufferedNode;
				}
				else
				{
					flag = this.ReadNextAndCheckForInStreamError();
				}
			}
			else if (this.bufferedNodes.Count == 0)
			{
				flag = (ignoreInStreamErrors ? this.reader.Read() : this.ReadNextAndCheckForInStreamError());
			}
			else
			{
				this.currentBufferedNodeToReport = this.bufferedNodes.First;
				BufferingXmlReader.BufferedNode value = this.currentBufferedNodeToReport.Value;
				flag = !this.IsEndOfInputNode(value);
				this.removeOnNextRead = true;
			}
			return flag;
		}

		/// <summary>
		/// Reads the next node from the XML reader and if m:error element node is detected starts reading ahead and
		/// tries to parse an in-stream error.
		/// </summary>
		/// <returns>true if a new node was found, or false if end of input was reached.</returns>
		// Token: 0x0600111C RID: 4380 RVA: 0x00040748 File Offset: 0x0003E948
		private bool ReadNextAndCheckForInStreamError()
		{
			bool flag = this.ReadInternal(true);
			if (!this.disableInStreamErrorDetection && this.NodeType == XmlNodeType.Element && this.LocalNameEquals(this.ODataErrorElementName) && this.NamespaceEquals(this.ODataMetadataNamespace))
			{
				ODataError odataError = ODataAtomErrorDeserializer.ReadErrorElement(this, this.maxInnerErrorDepth);
				throw new ODataErrorException(odataError);
			}
			return flag;
		}

		/// <summary>
		/// Determines if the specified node is the end of input node.
		/// </summary>
		/// <param name="node">The buffered node to test.</param>
		/// <returns>true if the node is the special end of input node, false otherwise.</returns>
		// Token: 0x0600111D RID: 4381 RVA: 0x0004079F File Offset: 0x0003E99F
		private bool IsEndOfInputNode(BufferingXmlReader.BufferedNode node)
		{
			return object.ReferenceEquals(node, this.endOfInputBufferedNode);
		}

		/// <summary>
		/// Buffers the current reader state into a node.
		/// </summary>
		/// <returns>The newly created buffered node.</returns>
		// Token: 0x0600111E RID: 4382 RVA: 0x000407B0 File Offset: 0x0003E9B0
		private BufferingXmlReader.BufferedNode BufferCurrentReaderNode()
		{
			if (this.reader.EOF)
			{
				return this.endOfInputBufferedNode;
			}
			BufferingXmlReader.BufferedNode bufferedNode = new BufferingXmlReader.BufferedNode(this.reader);
			if (this.reader.NodeType == XmlNodeType.Element)
			{
				while (this.reader.MoveToNextAttribute())
				{
					bufferedNode.AttributeNodes.AddLast(new BufferingXmlReader.BufferedNode(this.reader));
				}
				this.reader.MoveToElement();
			}
			return bufferedNode;
		}

		/// <summary>
		/// Returns the current element node (or node which acts like an element, it doesn't have to be of type Element).
		/// </summary>
		/// <returns>The current element node.</returns>
		// Token: 0x0600111F RID: 4383 RVA: 0x0004081E File Offset: 0x0003EA1E
		private BufferingXmlReader.BufferedNode GetCurrentElementNode()
		{
			if (this.isBuffering)
			{
				return this.currentBufferedNode.Value;
			}
			return this.bufferedNodes.First.Value;
		}

		/// <summary>
		/// Finds the buffered node for the attribute specified by its index.
		/// </summary>
		/// <param name="index">The index of the attribute.</param>
		/// <returns>The linked list node of the found attribute, or null if no such attribute could be found.</returns>
		// Token: 0x06001120 RID: 4384 RVA: 0x00040844 File Offset: 0x0003EA44
		private LinkedListNode<BufferingXmlReader.BufferedNode> FindAttributeBufferedNode(int index)
		{
			BufferingXmlReader.BufferedNode currentElementNode = this.GetCurrentElementNode();
			if (currentElementNode.NodeType == XmlNodeType.Element && currentElementNode.AttributeNodes.Count > 0)
			{
				LinkedListNode<BufferingXmlReader.BufferedNode> linkedListNode = currentElementNode.AttributeNodes.First;
				int num = 0;
				while (linkedListNode != null)
				{
					if (num == index)
					{
						return linkedListNode;
					}
					num++;
					linkedListNode = linkedListNode.Next;
				}
			}
			return null;
		}

		/// <summary>
		/// Finds the buffered node for the attribute specified by its local name and namespace URI.
		/// </summary>
		/// <param name="localName">The local name of the attribute.</param>
		/// <param name="namespaceUri">The namespace URI of the attribute.</param>
		/// <returns>The linked list node of the found attribute, or null if no such attribute could be found.</returns>
		// Token: 0x06001121 RID: 4385 RVA: 0x00040894 File Offset: 0x0003EA94
		private LinkedListNode<BufferingXmlReader.BufferedNode> FindAttributeBufferedNode(string localName, string namespaceUri)
		{
			BufferingXmlReader.BufferedNode currentElementNode = this.GetCurrentElementNode();
			if (currentElementNode.NodeType == XmlNodeType.Element && currentElementNode.AttributeNodes.Count > 0)
			{
				for (LinkedListNode<BufferingXmlReader.BufferedNode> linkedListNode = currentElementNode.AttributeNodes.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
				{
					BufferingXmlReader.BufferedNode value = linkedListNode.Value;
					if (string.CompareOrdinal(value.NamespaceUri, namespaceUri) == 0 && string.CompareOrdinal(value.LocalName, localName) == 0)
					{
						return linkedListNode;
					}
				}
			}
			return null;
		}

		/// <summary>
		/// Finds the buffered node for the attribute specified by its qualified name.
		/// </summary>
		/// <param name="qualifiedName">The qualified name of the attribute to find, that is prefix:localName.</param>
		/// <returns>The linked list node of the found attribute, or null if no such attribute could be found.</returns>
		// Token: 0x06001122 RID: 4386 RVA: 0x00040900 File Offset: 0x0003EB00
		private LinkedListNode<BufferingXmlReader.BufferedNode> FindAttributeBufferedNode(string qualifiedName)
		{
			BufferingXmlReader.BufferedNode currentElementNode = this.GetCurrentElementNode();
			if (currentElementNode.NodeType == XmlNodeType.Element && currentElementNode.AttributeNodes.Count > 0)
			{
				for (LinkedListNode<BufferingXmlReader.BufferedNode> linkedListNode = currentElementNode.AttributeNodes.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
				{
					BufferingXmlReader.BufferedNode value = linkedListNode.Value;
					bool flag = !string.IsNullOrEmpty(value.Prefix);
					if ((!flag && string.CompareOrdinal(value.LocalName, qualifiedName) == 0) || (flag && string.CompareOrdinal(value.Prefix + ":" + value.LocalName, qualifiedName) == 0))
					{
						return linkedListNode;
					}
				}
			}
			return null;
		}

		/// <summary>
		/// If the reader is positioned on the attribute value node, this moves it to the owning attribute node.
		/// </summary>
		// Token: 0x06001123 RID: 4387 RVA: 0x0004098E File Offset: 0x0003EB8E
		private void MoveFromAttributeValueNode()
		{
			if (this.currentAttributeNode != null)
			{
				this.currentBufferedNodeToReport = this.currentAttributeNode;
				this.currentAttributeNode = null;
			}
		}

		/// <summary>
		/// Returns the value of an attribute based on its fully qualified name.
		/// </summary>
		/// <param name="name">The local name of the attribute. This string must already be atomized against the reader's nametable.</param>
		/// <param name="namespaceURI">The namespace URI of the attribute. This string must already be atomized against the reader's nametable.</param>
		/// <returns>The value of the attribute with specified <paramref name="name" /> and <paramref name="namespaceURI" />.</returns>
		/// <remarks>
		/// Behaves the same as GetAttribute, but it assumes that the parameters are already atomized against our nametable.
		/// This allows the method to be much faster.
		/// </remarks>
		// Token: 0x06001124 RID: 4388 RVA: 0x000409AC File Offset: 0x0003EBAC
		private string GetAttributeWithAtomizedName(string name, string namespaceURI)
		{
			if (this.bufferedNodes.Count > 0)
			{
				for (LinkedListNode<BufferingXmlReader.BufferedNode> linkedListNode = this.GetCurrentElementNode().AttributeNodes.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
				{
					BufferingXmlReader.BufferedNode value = linkedListNode.Value;
					if (object.ReferenceEquals(namespaceURI, value.NamespaceUri) && object.ReferenceEquals(name, value.LocalName))
					{
						return linkedListNode.Value.Value;
					}
				}
				return null;
			}
			string text = null;
			while (this.reader.MoveToNextAttribute())
			{
				if (object.ReferenceEquals(name, this.reader.LocalName) && object.ReferenceEquals(namespaceURI, this.reader.NamespaceURI))
				{
					text = this.reader.Value;
					break;
				}
			}
			this.reader.MoveToElement();
			return text;
		}

		/// <summary>
		/// Validates internal state of the reader - debug only.
		/// </summary>
		// Token: 0x06001125 RID: 4389 RVA: 0x00040A67 File Offset: 0x0003EC67
		[Conditional("DEBUG")]
		private void ValidateInternalState()
		{
		}

		/// <summary>The "http://www.w3.org/XML/1998/namespace" namespace for the "xml" prefix.</summary>
		// Token: 0x0400063C RID: 1596
		internal readonly string XmlNamespace;

		/// <summary>The "base" name for the XML base attribute.</summary>
		// Token: 0x0400063D RID: 1597
		internal readonly string XmlBaseAttributeName;

		/// <summary>The 'lang' attribute local name of the xml:lang attribute.</summary>
		// Token: 0x0400063E RID: 1598
		internal readonly string XmlLangAttributeName;

		/// <summary>XML namespace for data service annotations.</summary>
		// Token: 0x0400063F RID: 1599
		internal readonly string ODataMetadataNamespace;

		/// <summary>XML namespace for data services. This is to provide compatibility with WCF DS client which accepts custom data namespace value.</summary>
		// Token: 0x04000640 RID: 1600
		internal readonly string ODataNamespace;

		/// <summary>The 'error' local name of the error element.</summary>
		// Token: 0x04000641 RID: 1601
		internal readonly string ODataErrorElementName;

		/// <summary>The underlying XML reader this buffering reader is wrapping.</summary>
		// Token: 0x04000642 RID: 1602
		private readonly XmlReader reader;

		/// <summary>The (possibly empty) list of buffered nodes.</summary>
		/// <remarks>This list stores only non-attribute nodes, attributes are stored in a separate list on an element node.</remarks>
		// Token: 0x04000643 RID: 1603
		private readonly LinkedList<BufferingXmlReader.BufferedNode> bufferedNodes;

		/// <summary>
		/// A special buffered node instance which represents the end of input.
		/// We always have just one instance and compare references.
		/// </summary>
		// Token: 0x04000644 RID: 1604
		private readonly BufferingXmlReader.BufferedNode endOfInputBufferedNode;

		/// <summary>Flag to control if the xml:base attributes should be processed when reading.</summary>
		// Token: 0x04000645 RID: 1605
		private readonly bool disableXmlBase;

		/// <summary>The maximumum number of recursive internalexception elements to allow when reading in-stream errors.</summary>
		// Token: 0x04000646 RID: 1606
		private readonly int maxInnerErrorDepth;

		/// <summary>The base URI for the document.</summary>
		// Token: 0x04000647 RID: 1607
		private readonly Uri documentBaseUri;

		/// <summary>A pointer into the bufferedNodes list to track the most recent position of the current buffered node.</summary>
		// Token: 0x04000648 RID: 1608
		private LinkedListNode<BufferingXmlReader.BufferedNode> currentBufferedNode;

		/// <summary>
		/// A pointer into the linked list of attribute nodes which is only used if the currentBufferedNodeToReport is the attribute value node (not the attribute itself).
		/// In that case it points to the current attribute node.
		/// In all other cases this node is null.</summary>
		// Token: 0x04000649 RID: 1609
		private LinkedListNode<BufferingXmlReader.BufferedNode> currentAttributeNode;

		/// <summary>
		/// A pointer either into the bufferedNodes list or into the list of attributes on a buffered element node
		/// which points to the node which should be reported to the user.
		/// </summary>
		// Token: 0x0400064A RID: 1610
		private LinkedListNode<BufferingXmlReader.BufferedNode> currentBufferedNodeToReport;

		/// <summary>A flag indicating whether the reader is in buffering mode or not.</summary>
		// Token: 0x0400064B RID: 1611
		private bool isBuffering;

		/// <summary>
		/// A flag indicating that the last node for non-buffering read was taken from the buffer; we leave the 
		/// node in the buffer until the next Read call.
		/// </summary>
		// Token: 0x0400064C RID: 1612
		private bool removeOnNextRead;

		/// <summary>Flag to control whether in-stream errors should be detected when reading.</summary>
		// Token: 0x0400064D RID: 1613
		private bool disableInStreamErrorDetection;

		/// <summary>The stack of XML base URI definitions.</summary>
		// Token: 0x0400064E RID: 1614
		private Stack<BufferingXmlReader.XmlBaseDefinition> xmlBaseStack;

		/// <summary>The XML base stack state when the buffering started. This is only used when in buffering mode.</summary>
		// Token: 0x0400064F RID: 1615
		private Stack<BufferingXmlReader.XmlBaseDefinition> bufferStartXmlBaseStack;

		/// <summary>
		/// Class representing one buffered XML node
		/// </summary>
		// Token: 0x02000224 RID: 548
		private sealed class BufferedNode
		{
			/// <summary>
			/// Constructor.
			/// </summary>
			/// <param name="reader">The XML reader to get all the interesting values from. The reader
			/// is positioned on the node which the new buffered node should buffer.</param>
			// Token: 0x06001126 RID: 4390 RVA: 0x00040A6C File Offset: 0x0003EC6C
			internal BufferedNode(XmlReader reader)
			{
				this.NodeType = reader.NodeType;
				this.NamespaceUri = reader.NamespaceURI;
				this.LocalName = reader.LocalName;
				this.Prefix = reader.Prefix;
				this.Value = reader.Value;
				this.Depth = reader.Depth;
				this.IsEmptyElement = reader.IsEmptyElement;
			}

			/// <summary>
			/// Constructor for an attribute value node
			/// </summary>
			/// <param name="value">The value of the attribute value node to create.</param>
			/// <param name="depth">The parent attribute depth.</param>
			/// <param name="nametable">The nametable to use.</param>
			// Token: 0x06001127 RID: 4391 RVA: 0x00040AD4 File Offset: 0x0003ECD4
			internal BufferedNode(string value, int depth, XmlNameTable nametable)
			{
				string text = nametable.Add(string.Empty);
				this.NodeType = XmlNodeType.Text;
				this.NamespaceUri = text;
				this.LocalName = text;
				this.Prefix = text;
				this.Value = value;
				this.Depth = depth + 1;
				this.IsEmptyElement = false;
			}

			/// <summary>
			/// Constructor for end of input node.
			/// </summary>
			/// <param name="emptyString">The atomized instance of an empty string.</param>
			// Token: 0x06001128 RID: 4392 RVA: 0x00040B26 File Offset: 0x0003ED26
			private BufferedNode(string emptyString)
			{
				this.NodeType = XmlNodeType.None;
				this.NamespaceUri = emptyString;
				this.LocalName = emptyString;
				this.Prefix = emptyString;
				this.Value = emptyString;
			}

			/// <summary>The type of the buffered node.</summary>
			// Token: 0x170003AC RID: 940
			// (get) Token: 0x06001129 RID: 4393 RVA: 0x00040B51 File Offset: 0x0003ED51
			// (set) Token: 0x0600112A RID: 4394 RVA: 0x00040B59 File Offset: 0x0003ED59
			internal XmlNodeType NodeType { get; private set; }

			/// <summary>The namespace URI of the buffered node.</summary>
			// Token: 0x170003AD RID: 941
			// (get) Token: 0x0600112B RID: 4395 RVA: 0x00040B62 File Offset: 0x0003ED62
			// (set) Token: 0x0600112C RID: 4396 RVA: 0x00040B6A File Offset: 0x0003ED6A
			internal string NamespaceUri { get; private set; }

			/// <summary>The local name of the buffered node.</summary>
			// Token: 0x170003AE RID: 942
			// (get) Token: 0x0600112D RID: 4397 RVA: 0x00040B73 File Offset: 0x0003ED73
			// (set) Token: 0x0600112E RID: 4398 RVA: 0x00040B7B File Offset: 0x0003ED7B
			internal string LocalName { get; private set; }

			/// <summary>The prefix of the buffered node.</summary>
			// Token: 0x170003AF RID: 943
			// (get) Token: 0x0600112F RID: 4399 RVA: 0x00040B84 File Offset: 0x0003ED84
			// (set) Token: 0x06001130 RID: 4400 RVA: 0x00040B8C File Offset: 0x0003ED8C
			internal string Prefix { get; private set; }

			/// <summary>The value of the buffered node.</summary>
			// Token: 0x170003B0 RID: 944
			// (get) Token: 0x06001131 RID: 4401 RVA: 0x00040B95 File Offset: 0x0003ED95
			// (set) Token: 0x06001132 RID: 4402 RVA: 0x00040B9D File Offset: 0x0003ED9D
			internal string Value { get; private set; }

			/// <summary>The depth of the buffered node.</summary>
			// Token: 0x170003B1 RID: 945
			// (get) Token: 0x06001133 RID: 4403 RVA: 0x00040BA6 File Offset: 0x0003EDA6
			// (set) Token: 0x06001134 RID: 4404 RVA: 0x00040BAE File Offset: 0x0003EDAE
			internal int Depth { get; private set; }

			/// <summary>Denotes if the buffered node is an empty element.</summary>
			// Token: 0x170003B2 RID: 946
			// (get) Token: 0x06001135 RID: 4405 RVA: 0x00040BB7 File Offset: 0x0003EDB7
			// (set) Token: 0x06001136 RID: 4406 RVA: 0x00040BBF File Offset: 0x0003EDBF
			internal bool IsEmptyElement { get; private set; }

			/// <summary>List of attributes. If the node is not element, this will be null.</summary>
			// Token: 0x170003B3 RID: 947
			// (get) Token: 0x06001137 RID: 4407 RVA: 0x00040BC8 File Offset: 0x0003EDC8
			internal LinkedList<BufferingXmlReader.BufferedNode> AttributeNodes
			{
				get
				{
					if (this.NodeType == XmlNodeType.Element && this.attributeNodes == null)
					{
						this.attributeNodes = new LinkedList<BufferingXmlReader.BufferedNode>();
					}
					return this.attributeNodes;
				}
			}

			/// <summary>
			/// Creates a special node which represents the end of input.
			/// </summary>
			/// <param name="nametable">The nametable of the underlying reader.</param>
			/// <returns>The newly created node.</returns>
			// Token: 0x06001138 RID: 4408 RVA: 0x00040BEC File Offset: 0x0003EDEC
			internal static BufferingXmlReader.BufferedNode CreateEndOfInput(XmlNameTable nametable)
			{
				string text = nametable.Add(string.Empty);
				return new BufferingXmlReader.BufferedNode(text);
			}

			/// <summary>
			/// The list of attribute nodes, if this node is an element node.
			/// </summary>
			// Token: 0x04000650 RID: 1616
			private LinkedList<BufferingXmlReader.BufferedNode> attributeNodes;
		}

		/// <summary>
		/// Helper class to store XML base URI definition for a specific depth of the reader.
		/// </summary>
		// Token: 0x02000225 RID: 549
		private sealed class XmlBaseDefinition
		{
			/// <summary>
			/// Constructor.
			/// </summary>
			/// <param name="baseUri">The XML base URI for the definition.</param>
			/// <param name="depth">The depth of the XML reader for the definition.</param>
			// Token: 0x06001139 RID: 4409 RVA: 0x00040C0B File Offset: 0x0003EE0B
			internal XmlBaseDefinition(Uri baseUri, int depth)
			{
				this.BaseUri = baseUri;
				this.Depth = depth;
			}

			/// <summary>The base URI for this definition.</summary>
			// Token: 0x170003B4 RID: 948
			// (get) Token: 0x0600113A RID: 4410 RVA: 0x00040C21 File Offset: 0x0003EE21
			// (set) Token: 0x0600113B RID: 4411 RVA: 0x00040C29 File Offset: 0x0003EE29
			internal Uri BaseUri { get; private set; }

			/// <summary>The depth of the XmlReader on which this XML base is defined.</summary>
			// Token: 0x170003B5 RID: 949
			// (get) Token: 0x0600113C RID: 4412 RVA: 0x00040C32 File Offset: 0x0003EE32
			// (set) Token: 0x0600113D RID: 4413 RVA: 0x00040C3A File Offset: 0x0003EE3A
			internal int Depth { get; private set; }
		}
	}
}
