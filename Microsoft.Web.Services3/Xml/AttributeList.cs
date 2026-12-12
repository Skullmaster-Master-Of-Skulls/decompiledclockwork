using System;
using System.Collections;
using System.Xml;

namespace Microsoft.Web.Services3.Xml
{
	// Token: 0x02000288 RID: 648
	public class AttributeList : ICollection, IEnumerable
	{
		// Token: 0x170004AF RID: 1199
		public XmlAttribute this[int index]
		{
			get
			{
				return this._innerList[index] as XmlAttribute;
			}
			set
			{
				this._innerList[index] = value;
			}
		}

		// Token: 0x060012CA RID: 4810 RVA: 0x00053076 File Offset: 0x00052076
		public int Add(XmlAttribute element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (this._document == null)
			{
				this._document = new XmlDocument();
			}
			return this._innerList.Add(this._document.ImportNode(element, true) as XmlAttribute);
		}

		// Token: 0x060012CB RID: 4811 RVA: 0x000530B6 File Offset: 0x000520B6
		public void Clear()
		{
			this._innerList.Clear();
		}

		// Token: 0x060012CC RID: 4812 RVA: 0x000530C3 File Offset: 0x000520C3
		void ICollection.CopyTo(Array array, int index)
		{
			this._innerList.CopyTo(array, index);
		}

		// Token: 0x060012CD RID: 4813 RVA: 0x000530D2 File Offset: 0x000520D2
		public void CopyTo(XmlAttribute[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x060012CE RID: 4814 RVA: 0x000530EC File Offset: 0x000520EC
		public bool Contains(XmlAttribute element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			for (int i = 0; i < this._innerList.Count; i++)
			{
				XmlAttribute xmlAttribute = this._innerList[i] as XmlAttribute;
				if (Utility.CompareXmlAttribute(xmlAttribute, element) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x060012CF RID: 4815 RVA: 0x0005313F File Offset: 0x0005213F
		public int Count
		{
			get
			{
				return this._innerList.Count;
			}
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x0005314C File Offset: 0x0005214C
		public override bool Equals(object obj)
		{
			if (obj == null || !(obj is AttributeList))
			{
				return false;
			}
			AttributeList attributeList = obj as AttributeList;
			if (this.Count != attributeList.Count)
			{
				return false;
			}
			for (int i = 0; i < this.Count; i++)
			{
				if (this[i].LocalName != attributeList[i].LocalName || this[i].NamespaceURI != attributeList[i].NamespaceURI || this[i].InnerText != attributeList[i].InnerText)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x000531F0 File Offset: 0x000521F0
		public override int GetHashCode()
		{
			int num = 0;
			for (int i = 0; i < this.Count; i++)
			{
				num += this[i].LocalName.GetHashCode();
				num += this[i].NamespaceURI.GetHashCode();
				num += this[i].InnerText.GetHashCode();
			}
			return num;
		}

		// Token: 0x060012D2 RID: 4818 RVA: 0x0005324D File Offset: 0x0005224D
		public IEnumerator GetEnumerator()
		{
			return this._innerList.GetEnumerator();
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x0005325A File Offset: 0x0005225A
		public int IndexOf(XmlAttribute element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return this._innerList.IndexOf(element);
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x060012D4 RID: 4820 RVA: 0x00053276 File Offset: 0x00052276
		public bool IsFixedSize
		{
			get
			{
				return this._innerList.IsFixedSize;
			}
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x060012D5 RID: 4821 RVA: 0x00053283 File Offset: 0x00052283
		public bool IsReadOnly
		{
			get
			{
				return this._innerList.IsReadOnly;
			}
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x060012D6 RID: 4822 RVA: 0x00053290 File Offset: 0x00052290
		public bool IsSynchronized
		{
			get
			{
				return this._innerList.IsSynchronized;
			}
		}

		// Token: 0x060012D7 RID: 4823 RVA: 0x0005329D File Offset: 0x0005229D
		public void Remove(XmlAttribute element)
		{
			this._innerList.Remove(element);
		}

		// Token: 0x060012D8 RID: 4824 RVA: 0x000532AB File Offset: 0x000522AB
		public void RemoveAt(int index)
		{
			this._innerList.RemoveAt(index);
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x060012D9 RID: 4825 RVA: 0x000532B9 File Offset: 0x000522B9
		public object SyncRoot
		{
			get
			{
				return this._innerList.SyncRoot;
			}
		}

		// Token: 0x04000B35 RID: 2869
		private ArrayList _innerList = new ArrayList();

		// Token: 0x04000B36 RID: 2870
		private XmlDocument _document;
	}
}
