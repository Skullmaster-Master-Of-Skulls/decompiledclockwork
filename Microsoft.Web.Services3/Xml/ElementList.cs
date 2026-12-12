using System;
using System.Collections;
using System.Xml;

namespace Microsoft.Web.Services3.Xml
{
	// Token: 0x02000289 RID: 649
	public class ElementList : ICollection, IEnumerable
	{
		// Token: 0x170004B5 RID: 1205
		public XmlElement this[int index]
		{
			get
			{
				return this._innerList[index] as XmlElement;
			}
			set
			{
				this._innerList[index] = value;
			}
		}

		// Token: 0x060012DD RID: 4829 RVA: 0x000532FB File Offset: 0x000522FB
		public int Add(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (this._document == null)
			{
				this._document = new XmlDocument();
			}
			return this._innerList.Add(this._document.ImportNode(element, true) as XmlElement);
		}

		// Token: 0x060012DE RID: 4830 RVA: 0x0005333B File Offset: 0x0005233B
		public void Clear()
		{
			this._innerList.Clear();
		}

		// Token: 0x060012DF RID: 4831 RVA: 0x00053348 File Offset: 0x00052348
		void ICollection.CopyTo(Array array, int index)
		{
			this._innerList.CopyTo(array, index);
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x00053357 File Offset: 0x00052357
		public void CopyTo(XmlElement[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x0005336F File Offset: 0x0005236F
		public bool Contains(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return this.IndexOf(element) != -1;
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x060012E2 RID: 4834 RVA: 0x0005338C File Offset: 0x0005238C
		public int Count
		{
			get
			{
				return this._innerList.Count;
			}
		}

		// Token: 0x060012E3 RID: 4835 RVA: 0x0005339C File Offset: 0x0005239C
		public override bool Equals(object obj)
		{
			if (obj == null || !(obj is ElementList))
			{
				return false;
			}
			ElementList elementList = obj as ElementList;
			if (this.Count != elementList.Count)
			{
				return false;
			}
			for (int i = 0; i < this.Count; i++)
			{
				if (Utility.CompareXmlElement(this[i], elementList[i]) != 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x000533F6 File Offset: 0x000523F6
		public IEnumerator GetEnumerator()
		{
			return this._innerList.GetEnumerator();
		}

		// Token: 0x060012E5 RID: 4837 RVA: 0x00053404 File Offset: 0x00052404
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

		// Token: 0x060012E6 RID: 4838 RVA: 0x00053464 File Offset: 0x00052464
		public int IndexOf(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			for (int i = 0; i < this._innerList.Count; i++)
			{
				XmlElement xmlElement = this._innerList[i] as XmlElement;
				if (Utility.CompareXmlElement(xmlElement, element) == 0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x060012E7 RID: 4839 RVA: 0x000534B5 File Offset: 0x000524B5
		public bool IsFixedSize
		{
			get
			{
				return this._innerList.IsFixedSize;
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x060012E8 RID: 4840 RVA: 0x000534C2 File Offset: 0x000524C2
		public bool IsReadOnly
		{
			get
			{
				return this._innerList.IsReadOnly;
			}
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x060012E9 RID: 4841 RVA: 0x000534CF File Offset: 0x000524CF
		public bool IsSynchronized
		{
			get
			{
				return this._innerList.IsSynchronized;
			}
		}

		// Token: 0x060012EA RID: 4842 RVA: 0x000534DC File Offset: 0x000524DC
		public void Remove(XmlElement element)
		{
			if (element == null)
			{
				return;
			}
			int num = this.IndexOf(element);
			if (num != -1)
			{
				this._innerList.RemoveAt(num);
			}
		}

		// Token: 0x060012EB RID: 4843 RVA: 0x00053505 File Offset: 0x00052505
		public void RemoveAt(int index)
		{
			this._innerList.RemoveAt(index);
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x060012EC RID: 4844 RVA: 0x00053513 File Offset: 0x00052513
		public object SyncRoot
		{
			get
			{
				return this._innerList.SyncRoot;
			}
		}

		// Token: 0x04000B37 RID: 2871
		private XmlDocument _document;

		// Token: 0x04000B38 RID: 2872
		private ArrayList _innerList = new ArrayList();
	}
}
