using System;
using System.Collections;
using System.Xml;

namespace Microsoft.Web.Services3.Security.Xml
{
	// Token: 0x0200027C RID: 636
	internal class CanonicalXmlNodeList : XmlNodeList, IList, ICollection, IEnumerable
	{
		// Token: 0x06001256 RID: 4694 RVA: 0x00050E6E File Offset: 0x0004FE6E
		public CanonicalXmlNodeList()
		{
			this.nodeArray = new ArrayList();
		}

		// Token: 0x06001257 RID: 4695 RVA: 0x00050E81 File Offset: 0x0004FE81
		public override XmlNode Item(int index)
		{
			return (XmlNode)this.nodeArray[index];
		}

		// Token: 0x06001258 RID: 4696 RVA: 0x00050E94 File Offset: 0x0004FE94
		public override IEnumerator GetEnumerator()
		{
			return this.nodeArray.GetEnumerator();
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06001259 RID: 4697 RVA: 0x00050EA1 File Offset: 0x0004FEA1
		public override int Count
		{
			get
			{
				return this.nodeArray.Count;
			}
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x00050EAE File Offset: 0x0004FEAE
		public int Add(object value)
		{
			if (!(value is XmlNode))
			{
				throw new ArgumentException(SR.GetString("WSE2456"));
			}
			return this.nodeArray.Add(value);
		}

		// Token: 0x0600125B RID: 4699 RVA: 0x00050ED4 File Offset: 0x0004FED4
		public void Clear()
		{
			this.nodeArray.Clear();
		}

		// Token: 0x0600125C RID: 4700 RVA: 0x00050EE1 File Offset: 0x0004FEE1
		public bool Contains(object value)
		{
			return this.nodeArray.Contains(value);
		}

		// Token: 0x0600125D RID: 4701 RVA: 0x00050EEF File Offset: 0x0004FEEF
		public int IndexOf(object value)
		{
			return this.nodeArray.IndexOf(value);
		}

		// Token: 0x0600125E RID: 4702 RVA: 0x00050EFD File Offset: 0x0004FEFD
		public void Insert(int index, object value)
		{
			if (!(value is XmlNode))
			{
				throw new ArgumentException(SR.GetString("WSE2457"));
			}
			this.nodeArray.Insert(index, value);
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x00050F24 File Offset: 0x0004FF24
		public void Remove(object value)
		{
			this.nodeArray.Remove(value);
		}

		// Token: 0x06001260 RID: 4704 RVA: 0x00050F32 File Offset: 0x0004FF32
		public void RemoveAt(int index)
		{
			this.nodeArray.RemoveAt(index);
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06001261 RID: 4705 RVA: 0x00050F40 File Offset: 0x0004FF40
		public bool IsFixedSize
		{
			get
			{
				return this.nodeArray.IsFixedSize;
			}
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06001262 RID: 4706 RVA: 0x00050F4D File Offset: 0x0004FF4D
		public bool IsReadOnly
		{
			get
			{
				return this.nodeArray.IsReadOnly;
			}
		}

		// Token: 0x1700049C RID: 1180
		object IList.this[int index]
		{
			get
			{
				return this.nodeArray[index];
			}
			set
			{
				if (!(value is XmlNode))
				{
					throw new ArgumentException(SR.GetString("WSE2458"));
				}
				this.nodeArray[index] = value;
			}
		}

		// Token: 0x06001265 RID: 4709 RVA: 0x00050F8F File Offset: 0x0004FF8F
		public void CopyTo(Array array, int index)
		{
			this.nodeArray.CopyTo(array, index);
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06001266 RID: 4710 RVA: 0x00050F9E File Offset: 0x0004FF9E
		public object SyncRoot
		{
			get
			{
				return this.nodeArray.SyncRoot;
			}
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06001267 RID: 4711 RVA: 0x00050FAB File Offset: 0x0004FFAB
		public bool IsSynchronized
		{
			get
			{
				return this.nodeArray.IsSynchronized;
			}
		}

		// Token: 0x04000B13 RID: 2835
		private ArrayList nodeArray;
	}
}
