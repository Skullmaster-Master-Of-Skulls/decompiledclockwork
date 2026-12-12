using System;
using System.Xml;

namespace Microsoft.Web.Services3.Security.Xml
{
	// Token: 0x02000279 RID: 633
	internal sealed class ReaderCanonicalizationDispatcher : IAncestralNamespaceContextProvider
	{
		// Token: 0x0600122C RID: 4652 RVA: 0x0004FE88 File Offset: 0x0004EE88
		public ReaderCanonicalizationDispatcher(CanonicalEncoder encoder, ExclusiveCanonicalNamespaceManager namespaceManager, CanonicalAttributeManager attributeManager, string inclusiveNamespacesPrefixList, bool includeComments, bool isFullDocument)
		{
			this.encoder = encoder;
			this.manager = namespaceManager;
			this.attributesToRender = attributeManager;
			this.docPos = XmlDocumentPosition.BeforeRootElement;
			this.inclusivePrefixes = C14nUtil.TokenizeString(inclusiveNamespacesPrefixList);
			this.includeComments = includeComments;
			this.isFullDocument = isFullDocument;
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x0600122D RID: 4653 RVA: 0x0004FED4 File Offset: 0x0004EED4
		public string CurrentNodeName
		{
			get
			{
				return this._reader.Name;
			}
		}

		// Token: 0x0600122E RID: 4654 RVA: 0x0004FEE1 File Offset: 0x0004EEE1
		public string LookupNamespace(string prefix)
		{
			return this._reader.LookupNamespace(prefix);
		}

		// Token: 0x0600122F RID: 4655 RVA: 0x0004FEF0 File Offset: 0x0004EEF0
		public void Start(XmlReader reader)
		{
			if (reader.ReadState == ReadState.Initial)
			{
				reader.Read();
			}
			else if (reader.ReadState != ReadState.Interactive)
			{
				throw new InvalidOperationException(SR.GetString("WSE2460") + reader.ReadState);
			}
			this._reader = reader;
			if (this.isFullDocument)
			{
				while (reader.ReadState == ReadState.Interactive)
				{
					this.Write();
				}
				return;
			}
			bool flag;
			do
			{
				flag = reader.NodeType == XmlNodeType.Element;
				this.Write();
			}
			while (!flag);
		}

		// Token: 0x06001230 RID: 4656 RVA: 0x0004FF6C File Offset: 0x0004EF6C
		private void Write()
		{
			switch (this._reader.NodeType)
			{
			case XmlNodeType.Element:
				this.WriteElement();
				return;
			case XmlNodeType.Attribute:
				return;
			case XmlNodeType.Text:
				this.WriteText();
				return;
			case XmlNodeType.CDATA:
				this.WriteCData();
				return;
			case XmlNodeType.ProcessingInstruction:
				this.WriteProcessingInstruction();
				return;
			case XmlNodeType.Comment:
				this.WriteComment();
				return;
			case XmlNodeType.DocumentType:
			case XmlNodeType.XmlDeclaration:
				this._reader.Read();
				return;
			case XmlNodeType.Whitespace:
				this.WriteWhitespace();
				return;
			case XmlNodeType.SignificantWhitespace:
				this.WriteSignificantWhitespace();
				return;
			}
			if (this._reader.EOF)
			{
				throw new XmlException(SR.GetString("WSE2461"));
			}
			throw new XmlException(SR.GetString("WSE2462") + this._reader.NodeType + this._reader.Name);
		}

		// Token: 0x06001231 RID: 4657 RVA: 0x0005005E File Offset: 0x0004F05E
		private void WriteCData()
		{
			this.encoder.EncodeWithTranslation(this._reader.Value, CanonicalEncoder.XmlStringType.CDataContent);
			this._reader.Read();
		}

		// Token: 0x06001232 RID: 4658 RVA: 0x00050083 File Offset: 0x0004F083
		private void WriteComment()
		{
			if (this.includeComments)
			{
				this.encoder.EncodeComment(this._reader.Value, this.docPos);
			}
			this._reader.Read();
		}

		// Token: 0x06001233 RID: 4659 RVA: 0x000500B8 File Offset: 0x0004F0B8
		private void WriteElement()
		{
			this.manager.EnterElementContext();
			this.attributesToRender.Clear();
			bool isEmptyElement = this._reader.IsEmptyElement;
			string prefix = this._reader.Prefix;
			string localName = this._reader.LocalName;
			if (this._reader.MoveToFirstAttribute())
			{
				do
				{
					string prefix2 = this._reader.Prefix;
					string value = this._reader.Value;
					string localName2 = this._reader.LocalName;
					string namespaceURI = this._reader.NamespaceURI;
					string text;
					if (C14nUtil.IsNamespaceNode(prefix2, localName2, out text))
					{
						this.manager.AddLocalNamespaceIfNotRedundant(text, value);
					}
					else
					{
						this.attributesToRender.Add(prefix2, localName2, namespaceURI, value);
					}
				}
				while (this._reader.MoveToNextAttribute());
			}
			if (this.inclusivePrefixes != null)
			{
				for (int i = 0; i < this.inclusivePrefixes.Length; i++)
				{
					this.manager.MarkToRenderForInclusivePrefix(this.inclusivePrefixes[i], this.renderedDepth == 0, this);
				}
			}
			this.manager.MarkToRenderForVisiblyUsedPrefix(prefix, true, this);
			for (int j = 0; j < this.attributesToRender.Count; j++)
			{
				string prefix3 = this.attributesToRender.GetPrefix(j);
				if (prefix3.Length > 0)
				{
					this.manager.MarkToRenderForVisiblyUsedPrefix(prefix3, true, this);
				}
			}
			this.encoder.Encode('<');
			if (prefix.Length != 0)
			{
				this.encoder.Encode(prefix);
				this.encoder.Encode(':');
			}
			this.encoder.Encode(localName);
			this.manager.Render(this.encoder);
			this.attributesToRender.Sort();
			this.attributesToRender.Encode(this.encoder);
			this.encoder.Encode('>');
			this._reader.Read();
			if (!isEmptyElement)
			{
				this.renderedDepth++;
				bool flag = this.docPos == XmlDocumentPosition.BeforeRootElement;
				if (flag)
				{
					this.docPos = XmlDocumentPosition.InRootElement;
				}
				while (this._reader.ReadState == ReadState.Interactive && this._reader.NodeType != XmlNodeType.EndElement)
				{
					this.Write();
				}
				this._reader.ReadEndElement();
				if (flag)
				{
					this.docPos = XmlDocumentPosition.AfterRootElement;
				}
				this.renderedDepth--;
			}
			this.encoder.Encode("</");
			if (prefix.Length != 0)
			{
				this.encoder.Encode(prefix);
				this.encoder.Encode(':');
			}
			this.encoder.Encode(localName);
			this.encoder.Encode('>');
			this.manager.ExitElementContext();
		}

		// Token: 0x06001234 RID: 4660 RVA: 0x0005034D File Offset: 0x0004F34D
		private void WriteProcessingInstruction()
		{
			this.encoder.EncodeProcessingInstruction(this._reader.Name, this._reader.Value, this.docPos);
			this._reader.Read();
		}

		// Token: 0x06001235 RID: 4661 RVA: 0x00050382 File Offset: 0x0004F382
		private void WriteSignificantWhitespace()
		{
			if (this.docPos == XmlDocumentPosition.InRootElement)
			{
				this.encoder.EncodeWithLineBreakNormalization(this._reader.Value);
			}
			this._reader.Read();
		}

		// Token: 0x06001236 RID: 4662 RVA: 0x000503AF File Offset: 0x0004F3AF
		private void WriteText()
		{
			this.encoder.EncodeWithTranslation(this._reader.Value, CanonicalEncoder.XmlStringType.TextContent);
			this._reader.Read();
		}

		// Token: 0x06001237 RID: 4663 RVA: 0x000503D4 File Offset: 0x0004F3D4
		private void WriteWhitespace()
		{
			if (this.docPos == XmlDocumentPosition.InRootElement)
			{
				this.encoder.EncodeWithLineBreakNormalization(this._reader.Value);
			}
			this._reader.Read();
		}

		// Token: 0x04000AF9 RID: 2809
		private readonly ExclusiveCanonicalNamespaceManager manager;

		// Token: 0x04000AFA RID: 2810
		private XmlDocumentPosition docPos;

		// Token: 0x04000AFB RID: 2811
		private readonly CanonicalEncoder encoder;

		// Token: 0x04000AFC RID: 2812
		private int renderedDepth;

		// Token: 0x04000AFD RID: 2813
		private readonly CanonicalAttributeManager attributesToRender;

		// Token: 0x04000AFE RID: 2814
		private readonly string[] inclusivePrefixes;

		// Token: 0x04000AFF RID: 2815
		private readonly bool includeComments;

		// Token: 0x04000B00 RID: 2816
		private readonly bool isFullDocument;

		// Token: 0x04000B01 RID: 2817
		private XmlReader _reader;
	}
}
