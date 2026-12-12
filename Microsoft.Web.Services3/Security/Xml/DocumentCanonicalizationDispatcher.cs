using System;
using System.Xml;

namespace Microsoft.Web.Services3.Security.Xml
{
	// Token: 0x0200027B RID: 635
	internal sealed class DocumentCanonicalizationDispatcher : IAncestralNamespaceContextProvider
	{
		// Token: 0x06001247 RID: 4679 RVA: 0x00050984 File Offset: 0x0004F984
		public DocumentCanonicalizationDispatcher(CanonicalEncoder encoder, ExclusiveCanonicalNamespaceManager namespaceManager, CanonicalAttributeManager attributeManager, string inclusiveNamespacesPrefixList, NodeSet nodeSet, bool isNodeListInput)
		{
			this.encoder = encoder;
			this.manager = namespaceManager;
			this.attributesToRender = attributeManager;
			this.nodeSet = nodeSet;
			this.isNodeListInput = isNodeListInput;
			this.docPos = XmlDocumentPosition.BeforeRootElement;
			this.inclusivePrefixes = C14nUtil.TokenizeString(inclusiveNamespacesPrefixList);
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06001248 RID: 4680 RVA: 0x000509D0 File Offset: 0x0004F9D0
		public string CurrentNodeName
		{
			get
			{
				return this.currentNode.Name;
			}
		}

		// Token: 0x06001249 RID: 4681 RVA: 0x000509DD File Offset: 0x0004F9DD
		public string LookupNamespace(string prefix)
		{
			return this.currentNode.GetNamespaceOfPrefix(prefix);
		}

		// Token: 0x0600124A RID: 4682 RVA: 0x000509EB File Offset: 0x0004F9EB
		public void Start(XmlNode node)
		{
			this.Write(node);
		}

		// Token: 0x0600124B RID: 4683 RVA: 0x000509F4 File Offset: 0x0004F9F4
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

		// Token: 0x0600124C RID: 4684 RVA: 0x00050AC7 File Offset: 0x0004FAC7
		private void WriteCData(XmlCDataSection node)
		{
			if (this.nodeSet.Contains(node))
			{
				this.encoder.EncodeWithTranslation(node.Data, CanonicalEncoder.XmlStringType.CDataContent);
			}
		}

		// Token: 0x0600124D RID: 4685 RVA: 0x00050AE9 File Offset: 0x0004FAE9
		private void WriteComment(XmlComment node)
		{
			if (!this.nodeSet.Contains(node))
			{
				return;
			}
			this.encoder.EncodeComment(node.Value, this.docPos);
		}

		// Token: 0x0600124E RID: 4686 RVA: 0x00050B14 File Offset: 0x0004FB14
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

		// Token: 0x0600124F RID: 4687 RVA: 0x00050B64 File Offset: 0x0004FB64
		private void WriteElement(XmlElement node)
		{
			this.manager.EnterElementContext();
			XmlAttributeCollection attributes = node.Attributes;
			bool flag = this.nodeSet.Contains(node);
			this.attributesToRender.Clear();
			if (attributes != null)
			{
				for (int i = attributes.Count - 1; i >= 0; i--)
				{
					XmlAttribute xmlAttribute = attributes[i];
					if (this.nodeSet.Contains(xmlAttribute) || C14nUtil.IsEmptyDefaultNamespaceNode(xmlAttribute))
					{
						string text = null;
						string text2 = null;
						if (C14nUtil.IsNamespaceNode(xmlAttribute, ref text, ref text2))
						{
							this.manager.AddLocalNamespaceIfNotRedundant(text, text2);
						}
						else if (flag)
						{
							this.attributesToRender.Add(xmlAttribute);
						}
					}
				}
			}
			if (flag)
			{
				this.currentNode = node;
				if (this.inclusivePrefixes != null)
				{
					for (int j = 0; j < this.inclusivePrefixes.Length; j++)
					{
						this.manager.MarkToRenderForInclusivePrefix(this.inclusivePrefixes[j], this.renderedDepth == 0 && !this.isNodeListInput, this);
					}
				}
				this.manager.MarkToRenderForVisiblyUsedPrefix(node.Prefix, !this.isNodeListInput, this);
				for (int k = 0; k < this.attributesToRender.Count; k++)
				{
					string prefix = this.attributesToRender.GetPrefix(k);
					if (prefix.Length > 0)
					{
						this.manager.MarkToRenderForVisiblyUsedPrefix(prefix, !this.isNodeListInput, this);
					}
				}
				this.encoder.Encode('<');
				this.encoder.Encode(node.Name);
				this.manager.Render(this.encoder);
				this.attributesToRender.Sort();
				this.attributesToRender.Encode(this.encoder);
				this.encoder.Encode('>');
				this.renderedDepth++;
			}
			for (XmlNode xmlNode = node.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
			{
				this.Write(xmlNode);
			}
			if (flag)
			{
				this.renderedDepth--;
				this.encoder.Encode("</");
				this.encoder.Encode(node.Name);
				this.encoder.Encode('>');
			}
			this.manager.ExitElementContext();
		}

		// Token: 0x06001250 RID: 4688 RVA: 0x00050D8A File Offset: 0x0004FD8A
		private void WriteEntityReference(XmlEntityReference node)
		{
			if (this.nodeSet.Contains(node))
			{
				this.WriteGeneric(node);
			}
		}

		// Token: 0x06001251 RID: 4689 RVA: 0x00050DA4 File Offset: 0x0004FDA4
		private void WriteGeneric(XmlNode node)
		{
			for (XmlNode xmlNode = node.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
			{
				this.Write(xmlNode);
			}
		}

		// Token: 0x06001252 RID: 4690 RVA: 0x00050DCB File Offset: 0x0004FDCB
		private void WriteProcessingInstruction(XmlProcessingInstruction node)
		{
			if (this.nodeSet.Contains(node))
			{
				this.encoder.EncodeProcessingInstruction(node.Name, node.Value, this.docPos);
			}
		}

		// Token: 0x06001253 RID: 4691 RVA: 0x00050DF8 File Offset: 0x0004FDF8
		private void WriteSignificantWhitespace(XmlSignificantWhitespace node)
		{
			if (this.nodeSet.Contains(node) && this.docPos == XmlDocumentPosition.InRootElement)
			{
				this.encoder.EncodeWithLineBreakNormalization(node.Value);
			}
		}

		// Token: 0x06001254 RID: 4692 RVA: 0x00050E22 File Offset: 0x0004FE22
		private void WriteText(XmlText node)
		{
			if (this.nodeSet.Contains(node))
			{
				this.encoder.EncodeWithTranslation(node.Value, CanonicalEncoder.XmlStringType.TextContent);
			}
		}

		// Token: 0x06001255 RID: 4693 RVA: 0x00050E44 File Offset: 0x0004FE44
		private void WriteWhitespace(XmlWhitespace node)
		{
			if (this.nodeSet.Contains(node) && this.docPos == XmlDocumentPosition.InRootElement)
			{
				this.encoder.EncodeWithLineBreakNormalization(node.Value);
			}
		}

		// Token: 0x04000B0A RID: 2826
		private readonly ExclusiveCanonicalNamespaceManager manager;

		// Token: 0x04000B0B RID: 2827
		private XmlDocumentPosition docPos;

		// Token: 0x04000B0C RID: 2828
		private readonly CanonicalEncoder encoder;

		// Token: 0x04000B0D RID: 2829
		private readonly NodeSet nodeSet;

		// Token: 0x04000B0E RID: 2830
		private int renderedDepth;

		// Token: 0x04000B0F RID: 2831
		private readonly CanonicalAttributeManager attributesToRender;

		// Token: 0x04000B10 RID: 2832
		private readonly string[] inclusivePrefixes;

		// Token: 0x04000B11 RID: 2833
		private readonly bool isNodeListInput;

		// Token: 0x04000B12 RID: 2834
		private XmlNode currentNode;
	}
}
