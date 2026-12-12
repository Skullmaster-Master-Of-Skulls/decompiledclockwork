using System;
using System.Xml;

namespace Microsoft.Web.Services3.Security.Xml
{
	// Token: 0x0200027A RID: 634
	internal sealed class ElementCanonicalizationDispatcher : IAncestralNamespaceContextProvider
	{
		// Token: 0x06001238 RID: 4664 RVA: 0x00050401 File Offset: 0x0004F401
		public ElementCanonicalizationDispatcher(CanonicalEncoder encoder, ExclusiveCanonicalNamespaceManager namespaceManager, CanonicalAttributeManager attributeManager, string inclusiveNamespacesPrefixList, bool includeComments)
		{
			this.encoder = encoder;
			this.manager = namespaceManager;
			this.attributesToRender = attributeManager;
			this.docPos = XmlDocumentPosition.BeforeRootElement;
			this.inclusivePrefixes = C14nUtil.TokenizeString(inclusiveNamespacesPrefixList);
			this.includeComments = includeComments;
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06001239 RID: 4665 RVA: 0x0005043A File Offset: 0x0004F43A
		public string CurrentNodeName
		{
			get
			{
				return this.currentNode.Name;
			}
		}

		// Token: 0x0600123A RID: 4666 RVA: 0x00050448 File Offset: 0x0004F448
		public string LookupNamespace(string prefix)
		{
			string text = null;
			if (prefix.Length > 0)
			{
				if (this.currentNode.Prefix == prefix)
				{
					text = this.currentNode.NamespaceURI;
				}
				else if (this.currentNode is XmlElement && ((XmlElement)this.currentNode).HasAttributes)
				{
					foreach (object obj in this.currentNode.Attributes)
					{
						XmlAttribute xmlAttribute = (XmlAttribute)obj;
						if (xmlAttribute.Prefix == prefix)
						{
							text = xmlAttribute.NamespaceURI;
						}
					}
				}
			}
			if (text == null)
			{
				text = this.currentNode.GetNamespaceOfPrefix(prefix);
			}
			return text;
		}

		// Token: 0x0600123B RID: 4667 RVA: 0x00050514 File Offset: 0x0004F514
		public void Start(XmlNode node)
		{
			this.Write(node);
		}

		// Token: 0x0600123C RID: 4668 RVA: 0x00050520 File Offset: 0x0004F520
		private void Write(XmlNode node)
		{
			switch (node.NodeType)
			{
			case XmlNodeType.Element:
				this.WriteElement(node as XmlElement);
				return;
			case XmlNodeType.Attribute:
				return;
			case XmlNodeType.Text:
				this.WriteText(node as XmlText);
				return;
			case XmlNodeType.CDATA:
				this.WriteCData(node as XmlCDataSection);
				return;
			case XmlNodeType.EntityReference:
				this.WriteEntityReference(node as XmlEntityReference);
				return;
			case XmlNodeType.ProcessingInstruction:
				this.WriteProcessingInstruction(node as XmlProcessingInstruction);
				return;
			case XmlNodeType.Comment:
				this.WriteComment(node as XmlComment);
				return;
			case XmlNodeType.Document:
				this.WriteDocument(node as XmlDocument);
				return;
			case XmlNodeType.Whitespace:
				this.WriteWhitespace(node as XmlWhitespace);
				return;
			case XmlNodeType.SignificantWhitespace:
				this.WriteSignificantWhitespace(node as XmlSignificantWhitespace);
				return;
			}
			this.WriteGeneric(node);
		}

		// Token: 0x0600123D RID: 4669 RVA: 0x000505F3 File Offset: 0x0004F5F3
		private void WriteCData(XmlCDataSection node)
		{
			this.encoder.EncodeWithTranslation(node.Data, CanonicalEncoder.XmlStringType.CDataContent);
		}

		// Token: 0x0600123E RID: 4670 RVA: 0x00050607 File Offset: 0x0004F607
		private void WriteComment(XmlComment node)
		{
			if (this.includeComments)
			{
				this.encoder.EncodeComment(node.Value, this.docPos);
			}
		}

		// Token: 0x0600123F RID: 4671 RVA: 0x00050628 File Offset: 0x0004F628
		private void WriteDocument(XmlDocument node)
		{
			this.docPos = XmlDocumentPosition.BeforeRootElement;
			for (XmlNode xmlNode = node.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
			{
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					this.docPos = XmlDocumentPosition.InRootElement;
					this.Write(xmlNode);
					this.docPos = XmlDocumentPosition.AfterRootElement;
				}
				else
				{
					this.Write(xmlNode);
				}
			}
		}

		// Token: 0x06001240 RID: 4672 RVA: 0x00050678 File Offset: 0x0004F678
		private void WriteElement(XmlElement node)
		{
			this.docPos = XmlDocumentPosition.InRootElement;
			this.manager.EnterElementContext();
			this.attributesToRender.Clear();
			if (node.HasAttributes)
			{
				XmlAttributeCollection attributes = node.Attributes;
				for (int i = attributes.Count - 1; i >= 0; i--)
				{
					XmlAttribute xmlAttribute = attributes[i];
					string text = null;
					string text2 = null;
					if (C14nUtil.IsNamespaceNode(xmlAttribute, ref text, ref text2))
					{
						this.manager.AddLocalNamespaceIfNotRedundant(text, text2);
					}
					else
					{
						if ((xmlAttribute.Prefix == null || xmlAttribute.Prefix.Length == 0) && xmlAttribute.NamespaceURI.Length > 0)
						{
							text = node.GetPrefixOfNamespace(xmlAttribute.NamespaceURI);
							XmlAttribute xmlAttribute2 = node.OwnerDocument.CreateAttribute(text, xmlAttribute.LocalName, xmlAttribute.NamespaceURI);
							xmlAttribute2.InnerText = xmlAttribute.InnerText;
							xmlAttribute = xmlAttribute2;
						}
						this.attributesToRender.Add(xmlAttribute);
					}
				}
			}
			if (node.Prefix != null && node.Prefix.Length == 0)
			{
				this.manager.AddLocalNamespaceIfNotRedundant(node.Prefix, node.NamespaceURI);
			}
			this.currentNode = node;
			if (this.inclusivePrefixes != null)
			{
				for (int j = 0; j < this.inclusivePrefixes.Length; j++)
				{
					this.manager.MarkToRenderForInclusivePrefix(this.inclusivePrefixes[j], true, this);
				}
			}
			this.manager.MarkToRenderForVisiblyUsedPrefix(node.Prefix, true, this);
			for (int k = 0; k < this.attributesToRender.Count; k++)
			{
				string prefix = this.attributesToRender.GetPrefix(k);
				if (prefix.Length > 0)
				{
					this.manager.MarkToRenderForVisiblyUsedPrefix(prefix, true, this);
				}
			}
			this.encoder.Encode('<');
			this.encoder.Encode(node.Name);
			this.manager.Render(this.encoder);
			this.attributesToRender.Sort();
			this.attributesToRender.Encode(this.encoder);
			this.encoder.Encode('>');
			this.renderedDepth++;
			for (XmlNode xmlNode = node.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
			{
				this.Write(xmlNode);
			}
			this.renderedDepth--;
			this.encoder.Encode("</");
			this.encoder.Encode(node.Name);
			this.encoder.Encode('>');
			this.manager.ExitElementContext();
		}

		// Token: 0x06001241 RID: 4673 RVA: 0x000508E5 File Offset: 0x0004F8E5
		private void WriteEntityReference(XmlEntityReference node)
		{
			this.WriteGeneric(node);
		}

		// Token: 0x06001242 RID: 4674 RVA: 0x000508F0 File Offset: 0x0004F8F0
		private void WriteGeneric(XmlNode node)
		{
			for (XmlNode xmlNode = node.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
			{
				this.Write(xmlNode);
			}
		}

		// Token: 0x06001243 RID: 4675 RVA: 0x00050917 File Offset: 0x0004F917
		private void WriteProcessingInstruction(XmlProcessingInstruction node)
		{
			this.encoder.EncodeProcessingInstruction(node.Name, node.Value, this.docPos);
		}

		// Token: 0x06001244 RID: 4676 RVA: 0x00050936 File Offset: 0x0004F936
		private void WriteSignificantWhitespace(XmlSignificantWhitespace node)
		{
			if (this.docPos == XmlDocumentPosition.InRootElement)
			{
				this.encoder.EncodeWithLineBreakNormalization(node.Value);
			}
		}

		// Token: 0x06001245 RID: 4677 RVA: 0x00050952 File Offset: 0x0004F952
		private void WriteText(XmlText node)
		{
			this.encoder.EncodeWithTranslation(node.Value, CanonicalEncoder.XmlStringType.TextContent);
		}

		// Token: 0x06001246 RID: 4678 RVA: 0x00050966 File Offset: 0x0004F966
		private void WriteWhitespace(XmlWhitespace node)
		{
			if (this.docPos == XmlDocumentPosition.InRootElement)
			{
				this.encoder.EncodeWithLineBreakNormalization(node.Value);
			}
		}

		// Token: 0x04000B02 RID: 2818
		private readonly ExclusiveCanonicalNamespaceManager manager;

		// Token: 0x04000B03 RID: 2819
		private XmlDocumentPosition docPos;

		// Token: 0x04000B04 RID: 2820
		private readonly CanonicalEncoder encoder;

		// Token: 0x04000B05 RID: 2821
		private int renderedDepth;

		// Token: 0x04000B06 RID: 2822
		private readonly CanonicalAttributeManager attributesToRender;

		// Token: 0x04000B07 RID: 2823
		private readonly string[] inclusivePrefixes;

		// Token: 0x04000B08 RID: 2824
		private XmlNode currentNode;

		// Token: 0x04000B09 RID: 2825
		private bool includeComments;
	}
}
