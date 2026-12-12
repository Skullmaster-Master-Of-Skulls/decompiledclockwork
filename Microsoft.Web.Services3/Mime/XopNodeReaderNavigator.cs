using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Schema;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x020000FA RID: 250
	internal class XopNodeReaderNavigator
	{
		// Token: 0x060007BF RID: 1983 RVA: 0x000216E4 File Offset: 0x000206E4
		public XopNodeReaderNavigator(XmlNode node)
		{
			this.curNode = node;
			this.logNode = node;
			XmlNodeType nodeType = this.curNode.NodeType;
			if (nodeType == XmlNodeType.Attribute)
			{
				this.elemNode = null;
				this._attrIndex = -1;
				this.bCreatedOnAttribute = true;
			}
			else
			{
				this.elemNode = node;
				this._attrIndex = -1;
				this.bCreatedOnAttribute = false;
			}
			if (nodeType == XmlNodeType.Document)
			{
				this.doc = (XmlDocument)this.curNode;
			}
			else
			{
				this.doc = node.OwnerDocument;
			}
			this.nameTable = this.doc.NameTable;
			this.nAttrInd = -1;
			this.nDeclarationAttrCount = -1;
			this.nDocTypeAttrCount = -1;
			this.bOnAttrVal = false;
			this.bLogOnAttrVal = false;
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060007C0 RID: 1984 RVA: 0x00021814 File Offset: 0x00020814
		public XmlNode CurrentNode
		{
			get
			{
				return this.curNode;
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060007C1 RID: 1985 RVA: 0x0002181C File Offset: 0x0002081C
		public XmlNodeType NodeType
		{
			get
			{
				XmlNodeType nodeType = this.curNode.NodeType;
				if (this.nAttrInd == -1)
				{
					return nodeType;
				}
				if (this.bOnAttrVal)
				{
					return XmlNodeType.Text;
				}
				return XmlNodeType.Attribute;
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060007C2 RID: 1986 RVA: 0x0002184B File Offset: 0x0002084B
		public string NamespaceURI
		{
			get
			{
				return this.curNode.NamespaceURI;
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x060007C3 RID: 1987 RVA: 0x00021858 File Offset: 0x00020858
		public string Name
		{
			get
			{
				if (this.nAttrInd != -1)
				{
					if (this.bOnAttrVal)
					{
						return string.Empty;
					}
					if (this.curNode.NodeType == XmlNodeType.XmlDeclaration)
					{
						return this.decNodeAttributes[this.nAttrInd].name;
					}
					return this.docTypeNodeAttributes[this.nAttrInd].name;
				}
				else
				{
					if (this.IsLocalNameEmpty(this.curNode.NodeType))
					{
						return string.Empty;
					}
					return this.curNode.Name;
				}
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060007C4 RID: 1988 RVA: 0x000218DD File Offset: 0x000208DD
		public string LocalName
		{
			get
			{
				if (this.nAttrInd != -1)
				{
					return this.Name;
				}
				if (this.IsLocalNameEmpty(this.curNode.NodeType))
				{
					return string.Empty;
				}
				return this.curNode.LocalName;
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060007C5 RID: 1989 RVA: 0x00021913 File Offset: 0x00020913
		internal bool IsOnAttrVal
		{
			get
			{
				return this.bOnAttrVal;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x0002191B File Offset: 0x0002091B
		internal XmlNode OwnerElementNode
		{
			get
			{
				if (this.bCreatedOnAttribute)
				{
					return null;
				}
				return this.elemNode;
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060007C7 RID: 1991 RVA: 0x0002192D File Offset: 0x0002092D
		internal bool CreatedOnAttribute
		{
			get
			{
				return this.bCreatedOnAttribute;
			}
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x00021938 File Offset: 0x00020938
		private bool IsLocalNameEmpty(XmlNodeType nt)
		{
			switch (nt)
			{
			case XmlNodeType.None:
			case XmlNodeType.Text:
			case XmlNodeType.CDATA:
			case XmlNodeType.Comment:
			case XmlNodeType.Document:
			case XmlNodeType.DocumentFragment:
			case XmlNodeType.Whitespace:
			case XmlNodeType.SignificantWhitespace:
			case XmlNodeType.EndElement:
			case XmlNodeType.EndEntity:
				return true;
			case XmlNodeType.Element:
			case XmlNodeType.Attribute:
			case XmlNodeType.EntityReference:
			case XmlNodeType.Entity:
			case XmlNodeType.ProcessingInstruction:
			case XmlNodeType.DocumentType:
			case XmlNodeType.Notation:
			case XmlNodeType.XmlDeclaration:
				return false;
			default:
				return true;
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060007C9 RID: 1993 RVA: 0x0002199C File Offset: 0x0002099C
		public string Prefix
		{
			get
			{
				return this.curNode.Prefix;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060007CA RID: 1994 RVA: 0x000219A9 File Offset: 0x000209A9
		public bool HasValue
		{
			get
			{
				return this.nAttrInd != -1 || (this.curNode.Value != null || this.curNode.NodeType == XmlNodeType.DocumentType);
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060007CB RID: 1995 RVA: 0x000219D8 File Offset: 0x000209D8
		public string Value
		{
			get
			{
				XmlNodeType nodeType = this.curNode.NodeType;
				if (this.nAttrInd != -1)
				{
					if (this.curNode.NodeType == XmlNodeType.XmlDeclaration)
					{
						return this.decNodeAttributes[this.nAttrInd].value;
					}
					return this.docTypeNodeAttributes[this.nAttrInd].value;
				}
				else
				{
					string text;
					if (nodeType == XmlNodeType.DocumentType)
					{
						text = ((XmlDocumentType)this.curNode).InternalSubset;
					}
					else if (nodeType == XmlNodeType.XmlDeclaration)
					{
						StringBuilder stringBuilder = new StringBuilder(string.Empty);
						if (this.nDeclarationAttrCount == -1)
						{
							this.InitDecAttr();
						}
						for (int i = 0; i < this.nDeclarationAttrCount; i++)
						{
							stringBuilder.Append(this.decNodeAttributes[i].name + "=\"" + this.decNodeAttributes[i].value + "\"");
							if (i != this.nDeclarationAttrCount - 1)
							{
								stringBuilder.Append(" ");
							}
						}
						text = stringBuilder.ToString();
					}
					else
					{
						text = this.curNode.Value;
					}
					if (text != null)
					{
						return text;
					}
					return string.Empty;
				}
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060007CC RID: 1996 RVA: 0x00021AF5 File Offset: 0x00020AF5
		public string BaseURI
		{
			get
			{
				return this.curNode.BaseURI;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060007CD RID: 1997 RVA: 0x00021B02 File Offset: 0x00020B02
		public bool IsEmptyElement
		{
			get
			{
				return this.curNode.NodeType == XmlNodeType.Element && ((XmlElement)this.curNode).IsEmpty;
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060007CE RID: 1998 RVA: 0x00021B24 File Offset: 0x00020B24
		public bool IsDefault
		{
			get
			{
				return this.curNode.NodeType == XmlNodeType.Attribute && !((XmlAttribute)this.curNode).Specified;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060007CF RID: 1999 RVA: 0x00021B49 File Offset: 0x00020B49
		public IXmlSchemaInfo SchemaInfo
		{
			get
			{
				return this.curNode.SchemaInfo;
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060007D0 RID: 2000 RVA: 0x00021B56 File Offset: 0x00020B56
		public XmlNameTable NameTable
		{
			get
			{
				return this.nameTable;
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060007D1 RID: 2001 RVA: 0x00021B60 File Offset: 0x00020B60
		public int AttributeCount
		{
			get
			{
				if (this.bCreatedOnAttribute)
				{
					return 0;
				}
				XmlNodeType nodeType = this.curNode.NodeType;
				if (nodeType == XmlNodeType.Element)
				{
					return ((XmlElement)this.curNode).Attributes.Count;
				}
				if (nodeType == XmlNodeType.Attribute || (this.bOnAttrVal && nodeType != XmlNodeType.XmlDeclaration && nodeType != XmlNodeType.DocumentType))
				{
					return this.elemNode.Attributes.Count;
				}
				if (nodeType == XmlNodeType.XmlDeclaration)
				{
					if (this.nDeclarationAttrCount != -1)
					{
						return this.nDeclarationAttrCount;
					}
					this.InitDecAttr();
					return this.nDeclarationAttrCount;
				}
				else
				{
					if (nodeType != XmlNodeType.DocumentType)
					{
						return 0;
					}
					if (this.nDocTypeAttrCount != -1)
					{
						return this.nDocTypeAttrCount;
					}
					this.InitDocTypeAttr();
					return this.nDocTypeAttrCount;
				}
			}
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x00021C0C File Offset: 0x00020C0C
		private string WriteAttributeContent(string prefix, string localName, string ns, string value, bool bMarkup)
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			XmlDOMTextWriter xmlDOMTextWriter = new XmlDOMTextWriter(stringWriter);
			try
			{
				if (bMarkup)
				{
					xmlDOMTextWriter.WriteStartAttribute(prefix, localName, ns);
				}
				xmlDOMTextWriter.WriteString(value);
				if (bMarkup)
				{
					xmlDOMTextWriter.WriteEndAttribute();
				}
			}
			finally
			{
				xmlDOMTextWriter.Close();
			}
			return stringWriter.ToString();
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x060007D3 RID: 2003 RVA: 0x00021C6C File Offset: 0x00020C6C
		public string InnerXml
		{
			get
			{
				XmlNodeType nodeType = this.curNode.NodeType;
				if (this.nAttrInd != -1)
				{
					if (nodeType == XmlNodeType.XmlDeclaration)
					{
						return this.decNodeAttributes[this.nAttrInd].value;
					}
					if (nodeType == XmlNodeType.DocumentType)
					{
						return this.docTypeNodeAttributes[this.nAttrInd].value;
					}
				}
				return this.curNode.InnerXml;
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060007D4 RID: 2004 RVA: 0x00021CD4 File Offset: 0x00020CD4
		public string OuterXml
		{
			get
			{
				XmlNodeType nodeType = this.curNode.NodeType;
				if (this.nAttrInd != -1)
				{
					if (nodeType == XmlNodeType.XmlDeclaration)
					{
						return this.WriteAttributeContent(string.Empty, this.decNodeAttributes[this.nAttrInd].name, string.Empty, this.decNodeAttributes[this.nAttrInd].value, true);
					}
					if (nodeType == XmlNodeType.DocumentType)
					{
						return this.WriteAttributeContent(string.Empty, this.docTypeNodeAttributes[this.nAttrInd].name, string.Empty, this.docTypeNodeAttributes[this.nAttrInd].value, true);
					}
				}
				return this.curNode.OuterXml;
			}
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x00021D8A File Offset: 0x00020D8A
		private void CheckIndexCondition(int attributeIndex)
		{
			if (attributeIndex < 0 || attributeIndex >= this.AttributeCount)
			{
				throw new ArgumentOutOfRangeException("attributeIndex");
			}
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x00021DA4 File Offset: 0x00020DA4
		private static XmlDeclaration DocDeclarationShim(XmlDocument doc)
		{
			if (doc.HasChildNodes)
			{
				return doc.FirstChild as XmlDeclaration;
			}
			return null;
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x00021DC8 File Offset: 0x00020DC8
		private static string DocVersionShim(XmlDocument doc)
		{
			XmlDeclaration xmlDeclaration = XopNodeReaderNavigator.DocDeclarationShim(doc);
			if (xmlDeclaration != null)
			{
				return xmlDeclaration.Version;
			}
			return null;
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x00021DE8 File Offset: 0x00020DE8
		private static string DocEncodingShim(XmlDocument doc)
		{
			XmlDeclaration xmlDeclaration = XopNodeReaderNavigator.DocDeclarationShim(doc);
			if (xmlDeclaration != null)
			{
				return xmlDeclaration.Encoding;
			}
			return null;
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x00021E08 File Offset: 0x00020E08
		private static string DocStandaloneShim(XmlDocument doc)
		{
			XmlDeclaration xmlDeclaration = XopNodeReaderNavigator.DocDeclarationShim(doc);
			if (xmlDeclaration != null)
			{
				return xmlDeclaration.Standalone;
			}
			return null;
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x00021E28 File Offset: 0x00020E28
		private void InitDecAttr()
		{
			int num = 0;
			string text = XopNodeReaderNavigator.DocVersionShim(this.doc);
			if (text != null && text.Length != 0)
			{
				this.decNodeAttributes[num].name = "version";
				this.decNodeAttributes[num].value = text;
				num++;
			}
			text = XopNodeReaderNavigator.DocEncodingShim(this.doc);
			if (text != null && text.Length != 0)
			{
				this.decNodeAttributes[num].name = "encoding";
				this.decNodeAttributes[num].value = text;
				num++;
			}
			text = XopNodeReaderNavigator.DocStandaloneShim(this.doc);
			if (text != null && text.Length != 0)
			{
				this.decNodeAttributes[num].name = "standalone";
				this.decNodeAttributes[num].value = text;
				num++;
			}
			this.nDeclarationAttrCount = num;
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x00021F07 File Offset: 0x00020F07
		public string GetDeclarationAttr(XmlDeclaration decl, string name)
		{
			if (name == "version")
			{
				return decl.Version;
			}
			if (name == "encoding")
			{
				return decl.Encoding;
			}
			if (name == "standalone")
			{
				return decl.Standalone;
			}
			return null;
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x00021F46 File Offset: 0x00020F46
		public string GetDeclarationAttr(int i)
		{
			if (this.nDeclarationAttrCount == -1)
			{
				this.InitDecAttr();
			}
			return this.decNodeAttributes[i].value;
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x00021F68 File Offset: 0x00020F68
		public int GetDecAttrInd(string name)
		{
			if (this.nDeclarationAttrCount == -1)
			{
				this.InitDecAttr();
			}
			for (int i = 0; i < this.nDeclarationAttrCount; i++)
			{
				if (this.decNodeAttributes[i].name == name)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x00021FB4 File Offset: 0x00020FB4
		private void InitDocTypeAttr()
		{
			int num = 0;
			XmlDocumentType documentType = this.doc.DocumentType;
			if (documentType == null)
			{
				this.nDocTypeAttrCount = 0;
				return;
			}
			string text = documentType.PublicId;
			if (text != null)
			{
				this.docTypeNodeAttributes[num].name = "PUBLIC";
				this.docTypeNodeAttributes[num].value = text;
				num++;
			}
			text = documentType.SystemId;
			if (text != null)
			{
				this.docTypeNodeAttributes[num].name = "SYSTEM";
				this.docTypeNodeAttributes[num].value = text;
				num++;
			}
			this.nDocTypeAttrCount = num;
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x0002204D File Offset: 0x0002104D
		public string GetDocumentTypeAttr(XmlDocumentType docType, string name)
		{
			if (name == "PUBLIC")
			{
				return docType.PublicId;
			}
			if (name == "SYSTEM")
			{
				return docType.SystemId;
			}
			return null;
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x00022078 File Offset: 0x00021078
		public string GetDocumentTypeAttr(int i)
		{
			if (this.nDocTypeAttrCount == -1)
			{
				this.InitDocTypeAttr();
			}
			return this.docTypeNodeAttributes[i].value;
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x0002209C File Offset: 0x0002109C
		public int GetDocTypeAttrInd(string name)
		{
			if (this.nDocTypeAttrCount == -1)
			{
				this.InitDocTypeAttr();
			}
			for (int i = 0; i < this.nDocTypeAttrCount; i++)
			{
				if (this.docTypeNodeAttributes[i].name == name)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x000220E8 File Offset: 0x000210E8
		private string GetAttributeFromElement(XmlElement elem, string name)
		{
			XmlAttribute attributeNode = elem.GetAttributeNode(name);
			if (attributeNode != null)
			{
				return attributeNode.Value;
			}
			return null;
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x00022108 File Offset: 0x00021108
		public string GetAttribute(string name)
		{
			if (this.bCreatedOnAttribute)
			{
				return null;
			}
			XmlNodeType nodeType = this.curNode.NodeType;
			switch (nodeType)
			{
			case XmlNodeType.Element:
				return this.GetAttributeFromElement((XmlElement)this.curNode, name);
			case XmlNodeType.Attribute:
				return this.GetAttributeFromElement((XmlElement)this.elemNode, name);
			default:
				if (nodeType == XmlNodeType.DocumentType)
				{
					return this.GetDocumentTypeAttr((XmlDocumentType)this.curNode, name);
				}
				if (nodeType != XmlNodeType.XmlDeclaration)
				{
					return null;
				}
				return this.GetDeclarationAttr((XmlDeclaration)this.curNode, name);
			}
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x00022194 File Offset: 0x00021194
		private string GetAttributeFromElement(XmlElement elem, string name, string ns)
		{
			XmlAttribute attributeNode = elem.GetAttributeNode(name, ns);
			if (attributeNode != null)
			{
				return attributeNode.Value;
			}
			return null;
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x000221B8 File Offset: 0x000211B8
		public string GetAttribute(string name, string ns)
		{
			if (this.bCreatedOnAttribute)
			{
				return null;
			}
			XmlNodeType nodeType = this.curNode.NodeType;
			switch (nodeType)
			{
			case XmlNodeType.Element:
				return this.GetAttributeFromElement((XmlElement)this.curNode, name, ns);
			case XmlNodeType.Attribute:
				return this.GetAttributeFromElement((XmlElement)this.elemNode, name, ns);
			default:
				if (nodeType != XmlNodeType.DocumentType)
				{
					if (nodeType != XmlNodeType.XmlDeclaration)
					{
						return null;
					}
					if (ns.Length != 0)
					{
						return null;
					}
					return this.GetDeclarationAttr((XmlDeclaration)this.curNode, name);
				}
				else
				{
					if (ns.Length != 0)
					{
						return null;
					}
					return this.GetDocumentTypeAttr((XmlDocumentType)this.curNode, name);
				}
				break;
			}
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x0002225C File Offset: 0x0002125C
		public string GetAttribute(int attributeIndex)
		{
			if (this.bCreatedOnAttribute)
			{
				return null;
			}
			XmlNodeType nodeType = this.curNode.NodeType;
			switch (nodeType)
			{
			case XmlNodeType.Element:
				this.CheckIndexCondition(attributeIndex);
				return ((XmlElement)this.curNode).Attributes[attributeIndex].Value;
			case XmlNodeType.Attribute:
				this.CheckIndexCondition(attributeIndex);
				return ((XmlElement)this.elemNode).Attributes[attributeIndex].Value;
			default:
				if (nodeType == XmlNodeType.DocumentType)
				{
					this.CheckIndexCondition(attributeIndex);
					return this.GetDocumentTypeAttr(attributeIndex);
				}
				if (nodeType != XmlNodeType.XmlDeclaration)
				{
					throw new ArgumentOutOfRangeException("attributeIndex");
				}
				this.CheckIndexCondition(attributeIndex);
				return this.GetDeclarationAttr(attributeIndex);
			}
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x00022309 File Offset: 0x00021309
		public void LogMove(int level)
		{
			this.logNode = this.curNode;
			this.nLogLevel = level;
			this.nLogAttrInd = this.nAttrInd;
			this.logAttrIndex = this._attrIndex;
			this.bLogOnAttrVal = this.bOnAttrVal;
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x00022342 File Offset: 0x00021342
		public void RollBackMove(ref int level)
		{
			this.curNode = this.logNode;
			level = this.nLogLevel;
			this.nAttrInd = this.nLogAttrInd;
			this._attrIndex = this.logAttrIndex;
			this.bOnAttrVal = this.bLogOnAttrVal;
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060007E9 RID: 2025 RVA: 0x0002237C File Offset: 0x0002137C
		private bool IsOnDeclOrDocType
		{
			get
			{
				XmlNodeType nodeType = this.curNode.NodeType;
				return nodeType == XmlNodeType.XmlDeclaration || nodeType == XmlNodeType.DocumentType;
			}
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x000223A4 File Offset: 0x000213A4
		public void ResetToAttribute(ref int level)
		{
			if (this.bCreatedOnAttribute)
			{
				return;
			}
			if (this.bOnAttrVal)
			{
				if (this.IsOnDeclOrDocType)
				{
					level -= 2;
				}
				else
				{
					while (this.curNode.NodeType != XmlNodeType.Attribute && (this.curNode = this.curNode.ParentNode) != null)
					{
						level--;
					}
				}
				this.bOnAttrVal = false;
			}
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x00022404 File Offset: 0x00021404
		public void ResetMove(ref int level, ref XmlNodeType nt)
		{
			this.LogMove(level);
			if (this.bCreatedOnAttribute)
			{
				return;
			}
			if (this.nAttrInd != -1)
			{
				if (this.bOnAttrVal)
				{
					level--;
					this.bOnAttrVal = false;
				}
				this.nLogAttrInd = this.nAttrInd;
				level--;
				this.nAttrInd = -1;
				nt = this.curNode.NodeType;
				return;
			}
			if (this.bOnAttrVal && this.curNode.NodeType != XmlNodeType.Attribute)
			{
				this.ResetToAttribute(ref level);
			}
			if (this.curNode.NodeType == XmlNodeType.Attribute)
			{
				this.curNode = ((XmlAttribute)this.curNode).OwnerElement;
				this._attrIndex = -1;
				level--;
				nt = XmlNodeType.Element;
			}
			if (this.curNode.NodeType == XmlNodeType.Element)
			{
				this.elemNode = this.curNode;
			}
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x000224D2 File Offset: 0x000214D2
		public bool MoveToAttribute(string name)
		{
			return this.MoveToAttribute(name, string.Empty);
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x000224E0 File Offset: 0x000214E0
		private bool MoveToAttributeFromElement(XmlElement elem, string name, string ns)
		{
			XmlAttribute xmlAttribute;
			if (ns.Length == 0)
			{
				xmlAttribute = elem.GetAttributeNode(name);
			}
			else
			{
				xmlAttribute = elem.GetAttributeNode(name, ns);
			}
			if (xmlAttribute != null)
			{
				this.bOnAttrVal = false;
				this.elemNode = elem;
				this.curNode = xmlAttribute;
				this._attrIndex = this.FindNodeOffsetNS(elem.Attributes, xmlAttribute);
				if (this._attrIndex != -1)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x00022544 File Offset: 0x00021544
		private int FindNodeOffsetNS(XmlAttributeCollection attributes, XmlAttribute attr)
		{
			for (int i = 0; i < attributes.Count; i++)
			{
				XmlAttribute xmlAttribute = attributes[i];
				if (xmlAttribute.LocalName == attr.LocalName && xmlAttribute.NamespaceURI == attr.NamespaceURI)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x00022594 File Offset: 0x00021594
		public bool MoveToAttribute(string name, string namespaceURI)
		{
			if (this.bCreatedOnAttribute)
			{
				return false;
			}
			XmlNodeType nodeType = this.curNode.NodeType;
			if (nodeType == XmlNodeType.Element)
			{
				return this.MoveToAttributeFromElement((XmlElement)this.curNode, name, namespaceURI);
			}
			if (nodeType == XmlNodeType.Attribute)
			{
				return this.MoveToAttributeFromElement((XmlElement)this.elemNode, name, namespaceURI);
			}
			if (nodeType == XmlNodeType.XmlDeclaration && namespaceURI.Length == 0)
			{
				if ((this.nAttrInd = this.GetDecAttrInd(name)) != -1)
				{
					this.bOnAttrVal = false;
					return true;
				}
			}
			else if (nodeType == XmlNodeType.DocumentType && namespaceURI.Length == 0 && (this.nAttrInd = this.GetDocTypeAttrInd(name)) != -1)
			{
				this.bOnAttrVal = false;
				return true;
			}
			return false;
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x0002263C File Offset: 0x0002163C
		public void MoveToAttribute(int attributeIndex)
		{
			if (this.bCreatedOnAttribute)
			{
				return;
			}
			XmlNodeType nodeType = this.curNode.NodeType;
			switch (nodeType)
			{
			case XmlNodeType.Element:
			{
				this.CheckIndexCondition(attributeIndex);
				XmlAttribute xmlAttribute = ((XmlElement)this.curNode).Attributes[attributeIndex];
				if (xmlAttribute != null)
				{
					this.elemNode = this.curNode;
					this.curNode = xmlAttribute;
					this._attrIndex = attributeIndex;
					return;
				}
				break;
			}
			case XmlNodeType.Attribute:
			{
				this.CheckIndexCondition(attributeIndex);
				XmlAttribute xmlAttribute = ((XmlElement)this.elemNode).Attributes[attributeIndex];
				if (xmlAttribute != null)
				{
					this.curNode = xmlAttribute;
					this._attrIndex = attributeIndex;
					return;
				}
				break;
			}
			default:
				if (nodeType != XmlNodeType.DocumentType && nodeType != XmlNodeType.XmlDeclaration)
				{
					return;
				}
				this.CheckIndexCondition(attributeIndex);
				this.nAttrInd = attributeIndex;
				break;
			}
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x000226F8 File Offset: 0x000216F8
		public bool MoveToNextAttribute(ref int level)
		{
			if (this.bCreatedOnAttribute)
			{
				return false;
			}
			XmlNodeType nodeType = this.curNode.NodeType;
			if (nodeType != XmlNodeType.Attribute)
			{
				if (nodeType == XmlNodeType.Element)
				{
					if (this.curNode.Attributes.Count > 0)
					{
						level++;
						this.elemNode = this.curNode;
						this.curNode = this.curNode.Attributes[0];
						this._attrIndex = 0;
						return true;
					}
				}
				else if (nodeType == XmlNodeType.XmlDeclaration)
				{
					if (this.nDeclarationAttrCount == -1)
					{
						this.InitDecAttr();
					}
					this.nAttrInd++;
					if (this.nAttrInd < this.nDeclarationAttrCount)
					{
						if (this.nAttrInd == 0)
						{
							level++;
						}
						this.bOnAttrVal = false;
						return true;
					}
					this.nAttrInd--;
				}
				else if (nodeType == XmlNodeType.DocumentType)
				{
					if (this.nDocTypeAttrCount == -1)
					{
						this.InitDocTypeAttr();
					}
					this.nAttrInd++;
					if (this.nAttrInd < this.nDocTypeAttrCount)
					{
						if (this.nAttrInd == 0)
						{
							level++;
						}
						this.bOnAttrVal = false;
						return true;
					}
					this.nAttrInd--;
				}
				return false;
			}
			if (this._attrIndex >= this.elemNode.Attributes.Count - 1)
			{
				return false;
			}
			this.curNode = this.elemNode.Attributes[++this._attrIndex];
			return true;
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x00022860 File Offset: 0x00021860
		public bool MoveToParent()
		{
			XmlNode parentNode = this.curNode.ParentNode;
			if (parentNode != null)
			{
				this.curNode = parentNode;
				if (!this.bOnAttrVal)
				{
					this._attrIndex = 0;
				}
				return true;
			}
			return false;
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x00022898 File Offset: 0x00021898
		public bool MoveToFirstChild()
		{
			XmlNode firstChild = this.curNode.FirstChild;
			if (firstChild != null)
			{
				this.curNode = firstChild;
				if (!this.bOnAttrVal)
				{
					this._attrIndex = -1;
				}
				return true;
			}
			return false;
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x000228D0 File Offset: 0x000218D0
		private bool MoveToNextSibling(XmlNode node)
		{
			XmlNode nextSibling = node.NextSibling;
			if (nextSibling != null)
			{
				this.curNode = nextSibling;
				if (!this.bOnAttrVal)
				{
					this._attrIndex = -1;
				}
				return true;
			}
			return false;
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x00022900 File Offset: 0x00021900
		public bool MoveToNext()
		{
			if (this.curNode.NodeType != XmlNodeType.Attribute)
			{
				return this.MoveToNextSibling(this.curNode);
			}
			return this.MoveToNextSibling(this.elemNode);
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x0002292C File Offset: 0x0002192C
		public bool MoveToElement()
		{
			if (this.bCreatedOnAttribute)
			{
				return false;
			}
			XmlNodeType nodeType = this.curNode.NodeType;
			if (nodeType != XmlNodeType.Attribute)
			{
				if (nodeType == XmlNodeType.DocumentType || nodeType == XmlNodeType.XmlDeclaration)
				{
					if (this.nAttrInd != -1)
					{
						this.nAttrInd = -1;
						return true;
					}
				}
			}
			else if (this.elemNode != null)
			{
				this.curNode = this.elemNode;
				this._attrIndex = -1;
				return true;
			}
			return false;
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x00022990 File Offset: 0x00021990
		public string LookupNamespace(string prefix)
		{
			if (this.bCreatedOnAttribute)
			{
				return null;
			}
			if (prefix == "xmlns")
			{
				return this.nameTable.Add("http://www.w3.org/2000/xmlns/");
			}
			if (prefix == "xml")
			{
				return this.nameTable.Add("http://www.w3.org/XML/1998/namespace");
			}
			if (prefix == null)
			{
				prefix = string.Empty;
			}
			string text;
			if (prefix.Length == 0)
			{
				text = "xmlns";
			}
			else
			{
				text = "xmlns:" + prefix;
			}
			for (XmlNode xmlNode = this.curNode; xmlNode != null; xmlNode = xmlNode.ParentNode)
			{
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					XmlElement xmlElement = (XmlElement)xmlNode;
					if (xmlElement.HasAttributes)
					{
						XmlAttribute attributeNode = xmlElement.GetAttributeNode(text);
						if (attributeNode != null)
						{
							return this.nameTable.Add(attributeNode.Value);
						}
					}
				}
				else if (xmlNode.NodeType == XmlNodeType.Attribute)
				{
					xmlNode = ((XmlAttribute)xmlNode).OwnerElement;
					continue;
				}
			}
			if (prefix.Length == 0)
			{
				return string.Empty;
			}
			return null;
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x00022A78 File Offset: 0x00021A78
		internal string DefaultLookupNamespace(string prefix)
		{
			if (!this.bCreatedOnAttribute)
			{
				if (prefix == "xmlns")
				{
					return this.nameTable.Add("http://www.w3.org/2000/xmlns/");
				}
				if (prefix == "xml")
				{
					return this.nameTable.Add("http://www.w3.org/XML/1998/namespace");
				}
				if (prefix.Length == 0)
				{
					return this.nameTable.Add(string.Empty);
				}
			}
			return null;
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x00022AE4 File Offset: 0x00021AE4
		internal string LookupPrefix(string namespaceName)
		{
			if (this.bCreatedOnAttribute || namespaceName == null)
			{
				return null;
			}
			if (namespaceName == "http://www.w3.org/2000/xmlns/")
			{
				return this.nameTable.Add("xmlns");
			}
			if (namespaceName == "http://www.w3.org/XML/1998/namespace")
			{
				return this.nameTable.Add("xml");
			}
			if (namespaceName.Length == 0)
			{
				return string.Empty;
			}
			for (XmlNode xmlNode = this.curNode; xmlNode != null; xmlNode = xmlNode.ParentNode)
			{
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					XmlElement xmlElement = (XmlElement)xmlNode;
					if (xmlElement.HasAttributes)
					{
						XmlAttributeCollection attributes = xmlElement.Attributes;
						for (int i = 0; i < attributes.Count; i++)
						{
							XmlAttribute xmlAttribute = attributes[i];
							if (xmlAttribute.Value == namespaceName)
							{
								if (xmlAttribute.Prefix.Length == 0 && xmlAttribute.LocalName == "xmlns")
								{
									if (this.LookupNamespace(string.Empty) == namespaceName)
									{
										return string.Empty;
									}
								}
								else if (xmlAttribute.Prefix == "xmlns")
								{
									string localName = xmlAttribute.LocalName;
									if (this.LookupNamespace(localName) == namespaceName)
									{
										return this.nameTable.Add(localName);
									}
								}
							}
						}
					}
				}
				else if (xmlNode.NodeType == XmlNodeType.Attribute)
				{
					xmlNode = ((XmlAttribute)xmlNode).OwnerElement;
					continue;
				}
			}
			return null;
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x00022C44 File Offset: 0x00021C44
		internal IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			if (this.bCreatedOnAttribute)
			{
				return dictionary;
			}
			for (XmlNode xmlNode = this.curNode; xmlNode != null; xmlNode = xmlNode.ParentNode)
			{
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					XmlElement xmlElement = (XmlElement)xmlNode;
					if (xmlElement.HasAttributes)
					{
						XmlAttributeCollection attributes = xmlElement.Attributes;
						for (int i = 0; i < attributes.Count; i++)
						{
							XmlAttribute xmlAttribute = attributes[i];
							if (xmlAttribute.LocalName == "xmlns" && xmlAttribute.Prefix.Length == 0)
							{
								if (!dictionary.ContainsKey(string.Empty))
								{
									dictionary.Add(this.nameTable.Add(string.Empty), this.nameTable.Add(xmlAttribute.Value));
								}
							}
							else if (xmlAttribute.Prefix == "xmlns")
							{
								string localName = xmlAttribute.LocalName;
								if (!dictionary.ContainsKey(localName))
								{
									dictionary.Add(this.nameTable.Add(localName), this.nameTable.Add(xmlAttribute.Value));
								}
							}
						}
					}
					if (scope == XmlNamespaceScope.Local)
					{
						break;
					}
				}
				else if (xmlNode.NodeType == XmlNodeType.Attribute)
				{
					xmlNode = ((XmlAttribute)xmlNode).OwnerElement;
					continue;
				}
			}
			if (scope != XmlNamespaceScope.Local)
			{
				if (dictionary.ContainsKey(string.Empty) && dictionary[string.Empty].Length == 0)
				{
					dictionary.Remove(string.Empty);
				}
				if (scope == XmlNamespaceScope.All)
				{
					dictionary.Add(this.nameTable.Add("xml"), this.nameTable.Add("http://www.w3.org/XML/1998/namespace"));
				}
			}
			return dictionary;
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x00022DE0 File Offset: 0x00021DE0
		public bool ReadAttributeValue(ref int level, ref bool bResolveEntity, ref XmlNodeType nt)
		{
			if (this.nAttrInd == -1)
			{
				if (this.curNode.NodeType == XmlNodeType.Attribute)
				{
					XmlNode firstChild = this.curNode.FirstChild;
					if (firstChild != null)
					{
						this.curNode = firstChild;
						nt = this.curNode.NodeType;
						level++;
						this.bOnAttrVal = true;
						return true;
					}
				}
				else if (this.bOnAttrVal)
				{
					if (this.curNode.NodeType == XmlNodeType.EntityReference && bResolveEntity)
					{
						this.curNode = this.curNode.FirstChild;
						nt = this.curNode.NodeType;
						level++;
						bResolveEntity = false;
						return true;
					}
					XmlNode nextSibling = this.curNode.NextSibling;
					if (nextSibling == null)
					{
						XmlNode parentNode = this.curNode.ParentNode;
						if (parentNode != null && parentNode.NodeType == XmlNodeType.EntityReference)
						{
							this.curNode = parentNode;
							nt = XmlNodeType.EndEntity;
							level--;
							return true;
						}
					}
					if (nextSibling != null)
					{
						this.curNode = nextSibling;
						nt = this.curNode.NodeType;
						return true;
					}
					return false;
				}
				return false;
			}
			if (!this.bOnAttrVal)
			{
				this.bOnAttrVal = true;
				level++;
				nt = XmlNodeType.Text;
				return true;
			}
			return false;
		}

		// Token: 0x04000609 RID: 1545
		private const string strPublicID = "PUBLIC";

		// Token: 0x0400060A RID: 1546
		private const string strSystemID = "SYSTEM";

		// Token: 0x0400060B RID: 1547
		private const string strVersion = "version";

		// Token: 0x0400060C RID: 1548
		private const string strStandalone = "standalone";

		// Token: 0x0400060D RID: 1549
		private const string strEncoding = "encoding";

		// Token: 0x0400060E RID: 1550
		private const string NsXml = "http://www.w3.org/XML/1998/namespace";

		// Token: 0x0400060F RID: 1551
		private const string NsXmlNs = "http://www.w3.org/2000/xmlns/";

		// Token: 0x04000610 RID: 1552
		private XmlNode curNode;

		// Token: 0x04000611 RID: 1553
		private XmlNode elemNode;

		// Token: 0x04000612 RID: 1554
		private XmlNode logNode;

		// Token: 0x04000613 RID: 1555
		private int _attrIndex;

		// Token: 0x04000614 RID: 1556
		private int logAttrIndex;

		// Token: 0x04000615 RID: 1557
		private XmlNameTable nameTable;

		// Token: 0x04000616 RID: 1558
		private XmlDocument doc;

		// Token: 0x04000617 RID: 1559
		private int nAttrInd;

		// Token: 0x04000618 RID: 1560
		private int nDeclarationAttrCount;

		// Token: 0x04000619 RID: 1561
		private int nDocTypeAttrCount;

		// Token: 0x0400061A RID: 1562
		private int nLogLevel;

		// Token: 0x0400061B RID: 1563
		private int nLogAttrInd;

		// Token: 0x0400061C RID: 1564
		private bool bLogOnAttrVal;

		// Token: 0x0400061D RID: 1565
		private bool bCreatedOnAttribute;

		// Token: 0x0400061E RID: 1566
		internal XopNodeReaderNavigator.VirtualAttribute[] decNodeAttributes = new XopNodeReaderNavigator.VirtualAttribute[]
		{
			new XopNodeReaderNavigator.VirtualAttribute(null, null),
			new XopNodeReaderNavigator.VirtualAttribute(null, null),
			new XopNodeReaderNavigator.VirtualAttribute(null, null)
		};

		// Token: 0x0400061F RID: 1567
		internal XopNodeReaderNavigator.VirtualAttribute[] docTypeNodeAttributes = new XopNodeReaderNavigator.VirtualAttribute[]
		{
			new XopNodeReaderNavigator.VirtualAttribute(null, null),
			new XopNodeReaderNavigator.VirtualAttribute(null, null)
		};

		// Token: 0x04000620 RID: 1568
		public bool bOnAttrVal;

		// Token: 0x020000FB RID: 251
		internal struct VirtualAttribute
		{
			// Token: 0x060007FC RID: 2044 RVA: 0x00022EF3 File Offset: 0x00021EF3
			internal VirtualAttribute(string name, string value)
			{
				this.name = name;
				this.value = value;
			}

			// Token: 0x04000621 RID: 1569
			internal string name;

			// Token: 0x04000622 RID: 1570
			internal string value;
		}
	}
}
