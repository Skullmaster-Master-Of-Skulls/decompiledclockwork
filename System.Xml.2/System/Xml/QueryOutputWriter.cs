using System;
using System.Collections.Generic;

namespace System.Xml
{
	// Token: 0x020000B6 RID: 182
	internal class QueryOutputWriter : XmlRawWriter
	{
		// Token: 0x06000629 RID: 1577 RVA: 0x00016300 File Offset: 0x00014500
		public QueryOutputWriter(XmlRawWriter writer, XmlWriterSettings settings)
		{
			this.wrapped = writer;
			this.systemId = settings.DocTypeSystem;
			this.publicId = settings.DocTypePublic;
			if (settings.OutputMethod == XmlOutputMethod.Xml)
			{
				if (this.systemId != null)
				{
					this.outputDocType = true;
					this.checkWellFormedDoc = true;
				}
				if (settings.AutoXmlDeclaration && settings.Standalone == XmlStandalone.Yes)
				{
					this.checkWellFormedDoc = true;
				}
				if (settings.CDataSectionElements.Count > 0)
				{
					this.bitsCData = new BitStack();
					this.lookupCDataElems = new Dictionary<XmlQualifiedName, int>();
					this.qnameCData = new XmlQualifiedName();
					foreach (XmlQualifiedName xmlQualifiedName in settings.CDataSectionElements)
					{
						this.lookupCDataElems[xmlQualifiedName] = 0;
					}
					this.bitsCData.PushBit(false);
					return;
				}
			}
			else if (settings.OutputMethod == XmlOutputMethod.Html && (this.systemId != null || this.publicId != null))
			{
				this.outputDocType = true;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x00016418 File Offset: 0x00014618
		// (set) Token: 0x0600062B RID: 1579 RVA: 0x00016420 File Offset: 0x00014620
		internal override IXmlNamespaceResolver NamespaceResolver
		{
			get
			{
				return this.resolver;
			}
			set
			{
				this.resolver = value;
				this.wrapped.NamespaceResolver = value;
			}
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x00016435 File Offset: 0x00014635
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
			this.wrapped.WriteXmlDeclaration(standalone);
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x00016443 File Offset: 0x00014643
		internal override void WriteXmlDeclaration(string xmldecl)
		{
			this.wrapped.WriteXmlDeclaration(xmldecl);
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x00016454 File Offset: 0x00014654
		public override XmlWriterSettings Settings
		{
			get
			{
				XmlWriterSettings settings = this.wrapped.Settings;
				settings.ReadOnly = false;
				settings.DocTypeSystem = this.systemId;
				settings.DocTypePublic = this.publicId;
				settings.ReadOnly = true;
				return settings;
			}
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x00016494 File Offset: 0x00014694
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			if (this.publicId == null && this.systemId == null)
			{
				this.wrapped.WriteDocType(name, pubid, sysid, subset);
			}
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x000164B8 File Offset: 0x000146B8
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this.EndCDataSection();
			if (this.checkWellFormedDoc)
			{
				if (this.depth == 0 && this.hasDocElem)
				{
					throw new XmlException("Xml_NoMultipleRoots", string.Empty);
				}
				this.depth++;
				this.hasDocElem = true;
			}
			if (this.outputDocType)
			{
				this.wrapped.WriteDocType((prefix.Length != 0) ? (prefix + ":" + localName) : localName, this.publicId, this.systemId, null);
				this.outputDocType = false;
			}
			this.wrapped.WriteStartElement(prefix, localName, ns);
			if (this.lookupCDataElems != null)
			{
				this.qnameCData.Init(localName, ns);
				this.bitsCData.PushBit(this.lookupCDataElems.ContainsKey(this.qnameCData));
			}
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x00016585 File Offset: 0x00014785
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
			this.EndCDataSection();
			this.wrapped.WriteEndElement(prefix, localName, ns);
			if (this.checkWellFormedDoc)
			{
				this.depth--;
			}
			if (this.lookupCDataElems != null)
			{
				this.bitsCData.PopBit();
			}
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x000165C5 File Offset: 0x000147C5
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
			this.EndCDataSection();
			this.wrapped.WriteFullEndElement(prefix, localName, ns);
			if (this.checkWellFormedDoc)
			{
				this.depth--;
			}
			if (this.lookupCDataElems != null)
			{
				this.bitsCData.PopBit();
			}
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x00016605 File Offset: 0x00014805
		internal override void StartElementContent()
		{
			this.wrapped.StartElementContent();
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x00016612 File Offset: 0x00014812
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this.inAttr = true;
			this.wrapped.WriteStartAttribute(prefix, localName, ns);
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00016629 File Offset: 0x00014829
		public override void WriteEndAttribute()
		{
			this.inAttr = false;
			this.wrapped.WriteEndAttribute();
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0001663D File Offset: 0x0001483D
		internal override void WriteNamespaceDeclaration(string prefix, string ns)
		{
			this.wrapped.WriteNamespaceDeclaration(prefix, ns);
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x0001664C File Offset: 0x0001484C
		internal override bool SupportsNamespaceDeclarationInChunks
		{
			get
			{
				return this.wrapped.SupportsNamespaceDeclarationInChunks;
			}
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x00016659 File Offset: 0x00014859
		internal override void WriteStartNamespaceDeclaration(string prefix)
		{
			this.wrapped.WriteStartNamespaceDeclaration(prefix);
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x00016667 File Offset: 0x00014867
		internal override void WriteEndNamespaceDeclaration()
		{
			this.wrapped.WriteEndNamespaceDeclaration();
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x00016674 File Offset: 0x00014874
		public override void WriteCData(string text)
		{
			this.wrapped.WriteCData(text);
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x00016682 File Offset: 0x00014882
		public override void WriteComment(string text)
		{
			this.EndCDataSection();
			this.wrapped.WriteComment(text);
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x00016696 File Offset: 0x00014896
		public override void WriteProcessingInstruction(string name, string text)
		{
			this.EndCDataSection();
			this.wrapped.WriteProcessingInstruction(name, text);
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x000166AB File Offset: 0x000148AB
		public override void WriteWhitespace(string ws)
		{
			if (!this.inAttr && (this.inCDataSection || this.StartCDataSection()))
			{
				this.wrapped.WriteCData(ws);
				return;
			}
			this.wrapped.WriteWhitespace(ws);
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x000166DE File Offset: 0x000148DE
		public override void WriteString(string text)
		{
			if (!this.inAttr && (this.inCDataSection || this.StartCDataSection()))
			{
				this.wrapped.WriteCData(text);
				return;
			}
			this.wrapped.WriteString(text);
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00016711 File Offset: 0x00014911
		public override void WriteChars(char[] buffer, int index, int count)
		{
			if (!this.inAttr && (this.inCDataSection || this.StartCDataSection()))
			{
				this.wrapped.WriteCData(new string(buffer, index, count));
				return;
			}
			this.wrapped.WriteChars(buffer, index, count);
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x0001674D File Offset: 0x0001494D
		public override void WriteEntityRef(string name)
		{
			this.EndCDataSection();
			this.wrapped.WriteEntityRef(name);
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x00016761 File Offset: 0x00014961
		public override void WriteCharEntity(char ch)
		{
			this.EndCDataSection();
			this.wrapped.WriteCharEntity(ch);
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00016775 File Offset: 0x00014975
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			this.EndCDataSection();
			this.wrapped.WriteSurrogateCharEntity(lowChar, highChar);
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x0001678A File Offset: 0x0001498A
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			if (!this.inAttr && (this.inCDataSection || this.StartCDataSection()))
			{
				this.wrapped.WriteCData(new string(buffer, index, count));
				return;
			}
			this.wrapped.WriteRaw(buffer, index, count);
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x000167C6 File Offset: 0x000149C6
		public override void WriteRaw(string data)
		{
			if (!this.inAttr && (this.inCDataSection || this.StartCDataSection()))
			{
				this.wrapped.WriteCData(data);
				return;
			}
			this.wrapped.WriteRaw(data);
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x000167F9 File Offset: 0x000149F9
		public override void Close()
		{
			this.wrapped.Close();
			if (this.checkWellFormedDoc && !this.hasDocElem)
			{
				throw new XmlException("Xml_NoRoot", string.Empty);
			}
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x00016826 File Offset: 0x00014A26
		public override void Flush()
		{
			this.wrapped.Flush();
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x00016833 File Offset: 0x00014A33
		private bool StartCDataSection()
		{
			if (this.lookupCDataElems != null && this.bitsCData.PeekBit())
			{
				this.inCDataSection = true;
				return true;
			}
			return false;
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x00016854 File Offset: 0x00014A54
		private void EndCDataSection()
		{
			this.inCDataSection = false;
		}

		// Token: 0x04000287 RID: 647
		private XmlRawWriter wrapped;

		// Token: 0x04000288 RID: 648
		private bool inCDataSection;

		// Token: 0x04000289 RID: 649
		private Dictionary<XmlQualifiedName, int> lookupCDataElems;

		// Token: 0x0400028A RID: 650
		private BitStack bitsCData;

		// Token: 0x0400028B RID: 651
		private XmlQualifiedName qnameCData;

		// Token: 0x0400028C RID: 652
		private bool outputDocType;

		// Token: 0x0400028D RID: 653
		private bool checkWellFormedDoc;

		// Token: 0x0400028E RID: 654
		private bool hasDocElem;

		// Token: 0x0400028F RID: 655
		private bool inAttr;

		// Token: 0x04000290 RID: 656
		private string systemId;

		// Token: 0x04000291 RID: 657
		private string publicId;

		// Token: 0x04000292 RID: 658
		private int depth;
	}
}
