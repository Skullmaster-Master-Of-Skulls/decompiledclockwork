using System;
using System.Data;
using System.Diagnostics;

namespace System.Xml
{
	// Token: 0x02000385 RID: 901
	internal sealed class DataPointer : IXmlDataVirtualNode
	{
		// Token: 0x06002F9C RID: 12188 RVA: 0x002D4F28 File Offset: 0x002D4328
		internal DataPointer(XmlDataDocument doc, XmlNode node)
		{
			this.doc = doc;
			this.node = node;
			this.column = null;
			this.fOnValue = false;
			this.bNeedFoliate = false;
			this._isInUse = true;
		}

		// Token: 0x06002F9D RID: 12189 RVA: 0x002D4F68 File Offset: 0x002D4368
		internal DataPointer(DataPointer pointer)
		{
			this.doc = pointer.doc;
			this.node = pointer.node;
			this.column = pointer.column;
			this.fOnValue = pointer.fOnValue;
			this.bNeedFoliate = false;
			this._isInUse = true;
		}

		// Token: 0x06002F9E RID: 12190 RVA: 0x002D4FC8 File Offset: 0x002D43C8
		internal void AddPointer()
		{
			this.doc.AddPointer(this);
		}

		// Token: 0x06002F9F RID: 12191 RVA: 0x002D4FE8 File Offset: 0x002D43E8
		private XmlBoundElement GetRowElement()
		{
			XmlBoundElement xmlBoundElement;
			if (this.column != null)
			{
				xmlBoundElement = this.node as XmlBoundElement;
				return xmlBoundElement;
			}
			this.doc.Mapper.GetRegion(this.node, out xmlBoundElement);
			return xmlBoundElement;
		}

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x06002FA0 RID: 12192 RVA: 0x002D5028 File Offset: 0x002D4428
		private DataRow Row
		{
			get
			{
				XmlBoundElement rowElement = this.GetRowElement();
				if (rowElement == null)
				{
					return null;
				}
				return rowElement.Row;
			}
		}

		// Token: 0x06002FA1 RID: 12193 RVA: 0x002D5048 File Offset: 0x002D4448
		private static bool IsFoliated(XmlNode node)
		{
			return node == null || !(node is XmlBoundElement) || ((XmlBoundElement)node).IsFoliated;
		}

		// Token: 0x06002FA2 RID: 12194 RVA: 0x002D5078 File Offset: 0x002D4478
		internal void MoveTo(DataPointer pointer)
		{
			this.doc = pointer.doc;
			this.node = pointer.node;
			this.column = pointer.column;
			this.fOnValue = pointer.fOnValue;
		}

		// Token: 0x06002FA3 RID: 12195 RVA: 0x002D50B8 File Offset: 0x002D44B8
		private void MoveTo(XmlNode node)
		{
			this.node = node;
			this.column = null;
			this.fOnValue = false;
		}

		// Token: 0x06002FA4 RID: 12196 RVA: 0x002D50E8 File Offset: 0x002D44E8
		private void MoveTo(XmlNode node, DataColumn column, bool fOnValue)
		{
			this.node = node;
			this.column = column;
			this.fOnValue = fOnValue;
		}

		// Token: 0x06002FA5 RID: 12197 RVA: 0x002D5118 File Offset: 0x002D4518
		private DataColumn NextColumn(DataRow row, DataColumn col, bool fAttribute, bool fNulls)
		{
			if (row.RowState == DataRowState.Deleted)
			{
				return null;
			}
			DataTable table = row.Table;
			DataColumnCollection columns = table.Columns;
			int i = ((col != null) ? (col.Ordinal + 1) : 0);
			int count = columns.Count;
			DataRowVersion dataRowVersion = ((row.RowState == DataRowState.Detached) ? DataRowVersion.Proposed : DataRowVersion.Current);
			while (i < count)
			{
				DataColumn dataColumn = columns[i];
				if (!this.doc.IsNotMapped(dataColumn) && dataColumn.ColumnMapping == MappingType.Attribute == fAttribute && (fNulls || !Convert.IsDBNull(row[dataColumn, dataRowVersion])))
				{
					return dataColumn;
				}
				i++;
			}
			return null;
		}

		// Token: 0x06002FA6 RID: 12198 RVA: 0x002D51B8 File Offset: 0x002D45B8
		private DataColumn NthColumn(DataRow row, bool fAttribute, int iColumn, bool fNulls)
		{
			DataColumn dataColumn = null;
			checked
			{
				while ((dataColumn = this.NextColumn(row, dataColumn, fAttribute, fNulls)) != null)
				{
					if (iColumn == 0)
					{
						return dataColumn;
					}
					iColumn--;
				}
				return null;
			}
		}

		// Token: 0x06002FA7 RID: 12199 RVA: 0x002D51E8 File Offset: 0x002D45E8
		private int ColumnCount(DataRow row, bool fAttribute, bool fNulls)
		{
			DataColumn dataColumn = null;
			int num = 0;
			while ((dataColumn = this.NextColumn(row, dataColumn, fAttribute, fNulls)) != null)
			{
				num++;
			}
			return num;
		}

		// Token: 0x06002FA8 RID: 12200 RVA: 0x002D5218 File Offset: 0x002D4618
		internal bool MoveToFirstChild()
		{
			this.RealFoliate();
			if (this.node == null)
			{
				return false;
			}
			if (this.column != null)
			{
				if (this.fOnValue)
				{
					return false;
				}
				this.fOnValue = true;
				return true;
			}
			else
			{
				if (!DataPointer.IsFoliated(this.node))
				{
					DataColumn dataColumn = this.NextColumn(this.Row, null, false, false);
					if (dataColumn != null)
					{
						this.MoveTo(this.node, dataColumn, this.doc.IsTextOnly(dataColumn));
						return true;
					}
				}
				XmlNode xmlNode = this.doc.SafeFirstChild(this.node);
				if (xmlNode != null)
				{
					this.MoveTo(xmlNode);
					return true;
				}
				return false;
			}
		}

		// Token: 0x06002FA9 RID: 12201 RVA: 0x002D52B8 File Offset: 0x002D46B8
		internal bool MoveToNextSibling()
		{
			this.RealFoliate();
			if (this.node != null)
			{
				if (this.column != null)
				{
					if (this.fOnValue && !this.doc.IsTextOnly(this.column))
					{
						return false;
					}
					DataColumn dataColumn = this.NextColumn(this.Row, this.column, false, false);
					if (dataColumn != null)
					{
						this.MoveTo(this.node, dataColumn, false);
						return true;
					}
					XmlNode xmlNode = this.doc.SafeFirstChild(this.node);
					if (xmlNode != null)
					{
						this.MoveTo(xmlNode);
						return true;
					}
				}
				else
				{
					XmlNode xmlNode2 = this.doc.SafeNextSibling(this.node);
					if (xmlNode2 != null)
					{
						this.MoveTo(xmlNode2);
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06002FAA RID: 12202 RVA: 0x002D5368 File Offset: 0x002D4768
		internal bool MoveToParent()
		{
			this.RealFoliate();
			if (this.node != null)
			{
				if (this.column != null)
				{
					if (this.fOnValue && !this.doc.IsTextOnly(this.column))
					{
						this.MoveTo(this.node, this.column, false);
						return true;
					}
					if (this.column.ColumnMapping != MappingType.Attribute)
					{
						this.MoveTo(this.node, null, false);
						return true;
					}
				}
				else
				{
					XmlNode parentNode = this.node.ParentNode;
					if (parentNode != null)
					{
						this.MoveTo(parentNode);
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06002FAB RID: 12203 RVA: 0x002D53F8 File Offset: 0x002D47F8
		internal bool MoveToOwnerElement()
		{
			this.RealFoliate();
			if (this.node != null)
			{
				if (this.column != null)
				{
					if (this.fOnValue || this.doc.IsTextOnly(this.column) || this.column.ColumnMapping != MappingType.Attribute)
					{
						return false;
					}
					this.MoveTo(this.node, null, false);
					return true;
				}
				else if (this.node.NodeType == XmlNodeType.Attribute)
				{
					XmlNode ownerElement = ((XmlAttribute)this.node).OwnerElement;
					if (ownerElement != null)
					{
						this.MoveTo(ownerElement, null, false);
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x06002FAC RID: 12204 RVA: 0x002D5488 File Offset: 0x002D4888
		internal int AttributeCount
		{
			get
			{
				this.RealFoliate();
				if (this.node == null || this.column != null || this.node.NodeType != XmlNodeType.Element)
				{
					return 0;
				}
				if (!DataPointer.IsFoliated(this.node))
				{
					return this.ColumnCount(this.Row, true, false);
				}
				return this.node.Attributes.Count;
			}
		}

		// Token: 0x06002FAD RID: 12205 RVA: 0x002D54E8 File Offset: 0x002D48E8
		internal bool MoveToAttribute(int i)
		{
			this.RealFoliate();
			if (i < 0)
			{
				return false;
			}
			if (this.node != null && (this.column == null || this.column.ColumnMapping == MappingType.Attribute) && this.node.NodeType == XmlNodeType.Element)
			{
				if (!DataPointer.IsFoliated(this.node))
				{
					DataColumn dataColumn = this.NthColumn(this.Row, true, i, false);
					if (dataColumn != null)
					{
						this.MoveTo(this.node, dataColumn, false);
						return true;
					}
				}
				else
				{
					XmlNode xmlNode = this.node.Attributes.Item(i);
					if (xmlNode != null)
					{
						this.MoveTo(xmlNode, null, false);
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x06002FAE RID: 12206 RVA: 0x002D5588 File Offset: 0x002D4988
		internal XmlNodeType NodeType
		{
			get
			{
				this.RealFoliate();
				if (this.node == null)
				{
					return XmlNodeType.None;
				}
				if (this.column == null)
				{
					return this.node.NodeType;
				}
				if (this.fOnValue)
				{
					return XmlNodeType.Text;
				}
				if (this.column.ColumnMapping == MappingType.Attribute)
				{
					return XmlNodeType.Attribute;
				}
				return XmlNodeType.Element;
			}
		}

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x06002FAF RID: 12207 RVA: 0x002D55D8 File Offset: 0x002D49D8
		internal string LocalName
		{
			get
			{
				this.RealFoliate();
				if (this.node == null)
				{
					return string.Empty;
				}
				if (this.column == null)
				{
					string localName = this.node.LocalName;
					if (this.IsLocalNameEmpty(this.node.NodeType))
					{
						return string.Empty;
					}
					return localName;
				}
				else
				{
					if (this.fOnValue)
					{
						return string.Empty;
					}
					return this.doc.NameTable.Add(this.column.EncodedColumnName);
				}
			}
		}

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x06002FB0 RID: 12208 RVA: 0x002D5658 File Offset: 0x002D4A58
		internal string NamespaceURI
		{
			get
			{
				this.RealFoliate();
				if (this.node == null)
				{
					return string.Empty;
				}
				if (this.column == null)
				{
					return this.node.NamespaceURI;
				}
				if (this.fOnValue)
				{
					return string.Empty;
				}
				return this.doc.NameTable.Add(this.column.Namespace);
			}
		}

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x06002FB1 RID: 12209 RVA: 0x002D56B8 File Offset: 0x002D4AB8
		internal string Name
		{
			get
			{
				this.RealFoliate();
				if (this.node == null)
				{
					return string.Empty;
				}
				if (this.column == null)
				{
					string name = this.node.Name;
					if (this.IsLocalNameEmpty(this.node.NodeType))
					{
						return string.Empty;
					}
					return name;
				}
				else
				{
					string prefix = this.Prefix;
					string localName = this.LocalName;
					if (prefix == null || prefix.Length <= 0)
					{
						return localName;
					}
					if (localName != null && localName.Length > 0)
					{
						return this.doc.NameTable.Add(prefix + ":" + localName);
					}
					return prefix;
				}
			}
		}

		// Token: 0x06002FB2 RID: 12210 RVA: 0x002D5758 File Offset: 0x002D4B58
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

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x06002FB3 RID: 12211 RVA: 0x002D57C8 File Offset: 0x002D4BC8
		internal string Prefix
		{
			get
			{
				this.RealFoliate();
				if (this.node == null)
				{
					return string.Empty;
				}
				if (this.column == null)
				{
					return this.node.Prefix;
				}
				return string.Empty;
			}
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06002FB4 RID: 12212 RVA: 0x002D5808 File Offset: 0x002D4C08
		internal string Value
		{
			get
			{
				this.RealFoliate();
				if (this.node == null)
				{
					return null;
				}
				if (this.column == null)
				{
					return this.node.Value;
				}
				if (this.column.ColumnMapping != MappingType.Attribute && !this.fOnValue)
				{
					return null;
				}
				DataRow row = this.Row;
				DataRowVersion dataRowVersion = ((row.RowState == DataRowState.Detached) ? DataRowVersion.Proposed : DataRowVersion.Current);
				object obj = row[this.column, dataRowVersion];
				if (!Convert.IsDBNull(obj))
				{
					return this.column.ConvertObjectToXml(obj);
				}
				return null;
			}
		}

		// Token: 0x06002FB5 RID: 12213 RVA: 0x002D5898 File Offset: 0x002D4C98
		bool IXmlDataVirtualNode.IsOnNode(XmlNode nodeToCheck)
		{
			this.RealFoliate();
			return nodeToCheck == this.node;
		}

		// Token: 0x06002FB6 RID: 12214 RVA: 0x002D58B8 File Offset: 0x002D4CB8
		bool IXmlDataVirtualNode.IsOnColumn(DataColumn col)
		{
			this.RealFoliate();
			return col == this.column;
		}

		// Token: 0x06002FB7 RID: 12215 RVA: 0x002D58D8 File Offset: 0x002D4CD8
		internal XmlNode GetNode()
		{
			return this.node;
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06002FB8 RID: 12216 RVA: 0x002D58F8 File Offset: 0x002D4CF8
		internal bool IsEmptyElement
		{
			get
			{
				this.RealFoliate();
				return this.node != null && this.column == null && this.node.NodeType == XmlNodeType.Element && ((XmlElement)this.node).IsEmpty;
			}
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06002FB9 RID: 12217 RVA: 0x002D5948 File Offset: 0x002D4D48
		internal bool IsDefault
		{
			get
			{
				this.RealFoliate();
				return this.node != null && this.column == null && this.node.NodeType == XmlNodeType.Attribute && !((XmlAttribute)this.node).Specified;
			}
		}

		// Token: 0x06002FBA RID: 12218 RVA: 0x002D5998 File Offset: 0x002D4D98
		void IXmlDataVirtualNode.OnFoliated(XmlNode foliatedNode)
		{
			if (this.node == foliatedNode)
			{
				if (this.column == null)
				{
					return;
				}
				this.bNeedFoliate = true;
			}
		}

		// Token: 0x06002FBB RID: 12219 RVA: 0x002D59C8 File Offset: 0x002D4DC8
		internal void RealFoliate()
		{
			if (!this.bNeedFoliate)
			{
				return;
			}
			XmlNode xmlNode;
			if (this.doc.IsTextOnly(this.column))
			{
				xmlNode = this.node.FirstChild;
			}
			else
			{
				if (this.column.ColumnMapping == MappingType.Attribute)
				{
					xmlNode = this.node.Attributes.GetNamedItem(this.column.EncodedColumnName, this.column.Namespace);
				}
				else
				{
					xmlNode = this.node.FirstChild;
					while (xmlNode != null && (!(xmlNode.LocalName == this.column.EncodedColumnName) || !(xmlNode.NamespaceURI == this.column.Namespace)))
					{
						xmlNode = xmlNode.NextSibling;
					}
				}
				if (xmlNode != null && this.fOnValue)
				{
					xmlNode = xmlNode.FirstChild;
				}
			}
			if (xmlNode == null)
			{
				throw new InvalidOperationException(Res.GetString("DataDom_Foliation"));
			}
			this.node = xmlNode;
			this.column = null;
			this.fOnValue = false;
			this.bNeedFoliate = false;
		}

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x06002FBC RID: 12220 RVA: 0x002D5AC8 File Offset: 0x002D4EC8
		internal string PublicId
		{
			get
			{
				XmlNodeType nodeType = this.NodeType;
				XmlNodeType xmlNodeType = nodeType;
				if (xmlNodeType != XmlNodeType.Entity)
				{
					switch (xmlNodeType)
					{
					case XmlNodeType.DocumentType:
						return ((XmlDocumentType)this.node).PublicId;
					case XmlNodeType.Notation:
						return ((XmlNotation)this.node).PublicId;
					}
					return null;
				}
				return ((XmlEntity)this.node).PublicId;
			}
		}

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x06002FBD RID: 12221 RVA: 0x002D5B38 File Offset: 0x002D4F38
		internal string SystemId
		{
			get
			{
				XmlNodeType nodeType = this.NodeType;
				XmlNodeType xmlNodeType = nodeType;
				if (xmlNodeType != XmlNodeType.Entity)
				{
					switch (xmlNodeType)
					{
					case XmlNodeType.DocumentType:
						return ((XmlDocumentType)this.node).SystemId;
					case XmlNodeType.Notation:
						return ((XmlNotation)this.node).SystemId;
					}
					return null;
				}
				return ((XmlEntity)this.node).SystemId;
			}
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x06002FBE RID: 12222 RVA: 0x002D5BA8 File Offset: 0x002D4FA8
		internal string InternalSubset
		{
			get
			{
				if (this.NodeType == XmlNodeType.DocumentType)
				{
					return ((XmlDocumentType)this.node).InternalSubset;
				}
				return null;
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x06002FBF RID: 12223 RVA: 0x002D5BD8 File Offset: 0x002D4FD8
		internal XmlDeclaration Declaration
		{
			get
			{
				XmlNode xmlNode = this.doc.SafeFirstChild(this.doc);
				if (xmlNode != null && xmlNode.NodeType == XmlNodeType.XmlDeclaration)
				{
					return (XmlDeclaration)xmlNode;
				}
				return null;
			}
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x06002FC0 RID: 12224 RVA: 0x002D5C18 File Offset: 0x002D5018
		internal string Encoding
		{
			get
			{
				if (this.NodeType == XmlNodeType.XmlDeclaration)
				{
					return ((XmlDeclaration)this.node).Encoding;
				}
				if (this.NodeType == XmlNodeType.Document)
				{
					XmlDeclaration declaration = this.Declaration;
					if (declaration != null)
					{
						return declaration.Encoding;
					}
				}
				return null;
			}
		}

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x06002FC1 RID: 12225 RVA: 0x002D5C68 File Offset: 0x002D5068
		internal string Standalone
		{
			get
			{
				if (this.NodeType == XmlNodeType.XmlDeclaration)
				{
					return ((XmlDeclaration)this.node).Standalone;
				}
				if (this.NodeType == XmlNodeType.Document)
				{
					XmlDeclaration declaration = this.Declaration;
					if (declaration != null)
					{
						return declaration.Standalone;
					}
				}
				return null;
			}
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06002FC2 RID: 12226 RVA: 0x002D5CB8 File Offset: 0x002D50B8
		internal string Version
		{
			get
			{
				if (this.NodeType == XmlNodeType.XmlDeclaration)
				{
					return ((XmlDeclaration)this.node).Version;
				}
				if (this.NodeType == XmlNodeType.Document)
				{
					XmlDeclaration declaration = this.Declaration;
					if (declaration != null)
					{
						return declaration.Version;
					}
				}
				return null;
			}
		}

		// Token: 0x06002FC3 RID: 12227 RVA: 0x002D5D08 File Offset: 0x002D5108
		[Conditional("DEBUG")]
		private void AssertValid()
		{
			if (this.column != null)
			{
				XmlBoundElement xmlBoundElement = this.node as XmlBoundElement;
				DataRow row = xmlBoundElement.Row;
				ElementState elementState = xmlBoundElement.ElementState;
				DataRowState rowState = row.RowState;
			}
		}

		// Token: 0x06002FC4 RID: 12228 RVA: 0x002D5D48 File Offset: 0x002D5148
		bool IXmlDataVirtualNode.IsInUse()
		{
			return this._isInUse;
		}

		// Token: 0x06002FC5 RID: 12229 RVA: 0x002D5D68 File Offset: 0x002D5168
		internal void SetNoLongerUse()
		{
			this.node = null;
			this.column = null;
			this.fOnValue = false;
			this.bNeedFoliate = false;
			this._isInUse = false;
		}

		// Token: 0x04001D9C RID: 7580
		private XmlDataDocument doc;

		// Token: 0x04001D9D RID: 7581
		private XmlNode node;

		// Token: 0x04001D9E RID: 7582
		private DataColumn column;

		// Token: 0x04001D9F RID: 7583
		private bool fOnValue;

		// Token: 0x04001DA0 RID: 7584
		private bool bNeedFoliate;

		// Token: 0x04001DA1 RID: 7585
		private bool _isInUse;
	}
}
