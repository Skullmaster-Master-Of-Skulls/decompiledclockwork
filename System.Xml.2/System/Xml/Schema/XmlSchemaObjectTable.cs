using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Xml.Schema
{
	/// <summary>Provides the collections for contained elements in the <see cref="T:System.Xml.Schema.XmlSchema" /> class (for example, Attributes, AttributeGroups, Elements, and so on).</summary>
	// Token: 0x020002A5 RID: 677
	public class XmlSchemaObjectTable
	{
		// Token: 0x06002768 RID: 10088 RVA: 0x000CF918 File Offset: 0x000CDB18
		internal XmlSchemaObjectTable()
		{
		}

		// Token: 0x06002769 RID: 10089 RVA: 0x000CF936 File Offset: 0x000CDB36
		internal void Add(XmlQualifiedName name, XmlSchemaObject value)
		{
			this.table.Add(name, value);
			this.entries.Add(new XmlSchemaObjectTable.XmlSchemaObjectEntry(name, value));
		}

		// Token: 0x0600276A RID: 10090 RVA: 0x000CF958 File Offset: 0x000CDB58
		internal void Insert(XmlQualifiedName name, XmlSchemaObject value)
		{
			XmlSchemaObject xmlSchemaObject = null;
			if (this.table.TryGetValue(name, out xmlSchemaObject))
			{
				this.table[name] = value;
				int num = this.FindIndexByValue(xmlSchemaObject);
				this.entries[num] = new XmlSchemaObjectTable.XmlSchemaObjectEntry(name, value);
				return;
			}
			this.Add(name, value);
		}

		// Token: 0x0600276B RID: 10091 RVA: 0x000CF9A8 File Offset: 0x000CDBA8
		internal void Replace(XmlQualifiedName name, XmlSchemaObject value)
		{
			XmlSchemaObject xmlSchemaObject;
			if (this.table.TryGetValue(name, out xmlSchemaObject))
			{
				this.table[name] = value;
				int num = this.FindIndexByValue(xmlSchemaObject);
				this.entries[num] = new XmlSchemaObjectTable.XmlSchemaObjectEntry(name, value);
			}
		}

		// Token: 0x0600276C RID: 10092 RVA: 0x000CF9ED File Offset: 0x000CDBED
		internal void Clear()
		{
			this.table.Clear();
			this.entries.Clear();
		}

		// Token: 0x0600276D RID: 10093 RVA: 0x000CFA08 File Offset: 0x000CDC08
		internal void Remove(XmlQualifiedName name)
		{
			XmlSchemaObject xmlSchemaObject;
			if (this.table.TryGetValue(name, out xmlSchemaObject))
			{
				this.table.Remove(name);
				int num = this.FindIndexByValue(xmlSchemaObject);
				this.entries.RemoveAt(num);
			}
		}

		// Token: 0x0600276E RID: 10094 RVA: 0x000CFA48 File Offset: 0x000CDC48
		private int FindIndexByValue(XmlSchemaObject xso)
		{
			for (int i = 0; i < this.entries.Count; i++)
			{
				if (this.entries[i].xso == xso)
				{
					return i;
				}
			}
			return -1;
		}

		/// <summary>Gets the number of items contained in the <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" />.</summary>
		/// <returns>The number of items contained in the <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" />.</returns>
		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x0600276F RID: 10095 RVA: 0x000CFA82 File Offset: 0x000CDC82
		public int Count
		{
			get
			{
				return this.table.Count;
			}
		}

		/// <summary>Determines if the qualified name specified exists in the collection.</summary>
		/// <param name="name">The <see cref="T:System.Xml.XmlQualifiedName" />.</param>
		/// <returns>
		///     <see langword="true" /> if the qualified name specified exists in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002770 RID: 10096 RVA: 0x000CFA8F File Offset: 0x000CDC8F
		public bool Contains(XmlQualifiedName name)
		{
			return this.table.ContainsKey(name);
		}

		/// <summary>Returns the element in the <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" /> specified by qualified name.</summary>
		/// <param name="name">The <see cref="T:System.Xml.XmlQualifiedName" /> of the element to return.</param>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaObject" /> of the element in the <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" /> specified by qualified name.</returns>
		// Token: 0x17000908 RID: 2312
		public XmlSchemaObject this[XmlQualifiedName name]
		{
			get
			{
				XmlSchemaObject xmlSchemaObject;
				if (this.table.TryGetValue(name, out xmlSchemaObject))
				{
					return xmlSchemaObject;
				}
				return null;
			}
		}

		/// <summary>Returns a collection of all the named elements in the <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" />.</summary>
		/// <returns>A collection of all the named elements in the <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" />.</returns>
		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x06002772 RID: 10098 RVA: 0x000CFAC0 File Offset: 0x000CDCC0
		public ICollection Names
		{
			get
			{
				return new XmlSchemaObjectTable.NamesCollection(this.entries, this.table.Count);
			}
		}

		/// <summary>Returns a collection of all the values for all the elements in the <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" />.</summary>
		/// <returns>A collection of all the values for all the elements in the <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" />.</returns>
		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x06002773 RID: 10099 RVA: 0x000CFAD8 File Offset: 0x000CDCD8
		public ICollection Values
		{
			get
			{
				return new XmlSchemaObjectTable.ValuesCollection(this.entries, this.table.Count);
			}
		}

		/// <summary>Returns an enumerator that can iterate through the <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionaryEnumerator" /> that can iterate through <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" />.</returns>
		// Token: 0x06002774 RID: 10100 RVA: 0x000CFAF0 File Offset: 0x000CDCF0
		public IDictionaryEnumerator GetEnumerator()
		{
			return new XmlSchemaObjectTable.XSODictionaryEnumerator(this.entries, this.table.Count, XmlSchemaObjectTable.EnumeratorType.DictionaryEntry);
		}

		// Token: 0x04001126 RID: 4390
		private Dictionary<XmlQualifiedName, XmlSchemaObject> table = new Dictionary<XmlQualifiedName, XmlSchemaObject>();

		// Token: 0x04001127 RID: 4391
		private List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries = new List<XmlSchemaObjectTable.XmlSchemaObjectEntry>();

		// Token: 0x020004A5 RID: 1189
		internal enum EnumeratorType
		{
			// Token: 0x04001F05 RID: 7941
			Keys,
			// Token: 0x04001F06 RID: 7942
			Values,
			// Token: 0x04001F07 RID: 7943
			DictionaryEntry
		}

		// Token: 0x020004A6 RID: 1190
		internal struct XmlSchemaObjectEntry
		{
			// Token: 0x0600316B RID: 12651 RVA: 0x0011FF0F File Offset: 0x0011E10F
			public XmlSchemaObjectEntry(XmlQualifiedName name, XmlSchemaObject value)
			{
				this.qname = name;
				this.xso = value;
			}

			// Token: 0x0600316C RID: 12652 RVA: 0x0011FF1F File Offset: 0x0011E11F
			public XmlSchemaObject IsMatch(string localName, string ns)
			{
				if (localName == this.qname.Name && ns == this.qname.Namespace)
				{
					return this.xso;
				}
				return null;
			}

			// Token: 0x0600316D RID: 12653 RVA: 0x0011FF4F File Offset: 0x0011E14F
			public void Reset()
			{
				this.qname = null;
				this.xso = null;
			}

			// Token: 0x04001F08 RID: 7944
			internal XmlQualifiedName qname;

			// Token: 0x04001F09 RID: 7945
			internal XmlSchemaObject xso;
		}

		// Token: 0x020004A7 RID: 1191
		internal class NamesCollection : ICollection, IEnumerable
		{
			// Token: 0x0600316E RID: 12654 RVA: 0x0011FF5F File Offset: 0x0011E15F
			internal NamesCollection(List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries, int size)
			{
				this.entries = entries;
				this.size = size;
			}

			// Token: 0x17000A6D RID: 2669
			// (get) Token: 0x0600316F RID: 12655 RVA: 0x0011FF75 File Offset: 0x0011E175
			public int Count
			{
				get
				{
					return this.size;
				}
			}

			// Token: 0x17000A6E RID: 2670
			// (get) Token: 0x06003170 RID: 12656 RVA: 0x0011FF7D File Offset: 0x0011E17D
			public object SyncRoot
			{
				get
				{
					return ((ICollection)this.entries).SyncRoot;
				}
			}

			// Token: 0x17000A6F RID: 2671
			// (get) Token: 0x06003171 RID: 12657 RVA: 0x0011FF8A File Offset: 0x0011E18A
			public bool IsSynchronized
			{
				get
				{
					return ((ICollection)this.entries).IsSynchronized;
				}
			}

			// Token: 0x06003172 RID: 12658 RVA: 0x0011FF98 File Offset: 0x0011E198
			public void CopyTo(Array array, int arrayIndex)
			{
				if (array == null)
				{
					throw new ArgumentNullException("array");
				}
				if (arrayIndex < 0)
				{
					throw new ArgumentOutOfRangeException("arrayIndex");
				}
				for (int i = 0; i < this.size; i++)
				{
					array.SetValue(this.entries[i].qname, arrayIndex++);
				}
			}

			// Token: 0x06003173 RID: 12659 RVA: 0x0011FFF0 File Offset: 0x0011E1F0
			public IEnumerator GetEnumerator()
			{
				return new XmlSchemaObjectTable.XSOEnumerator(this.entries, this.size, XmlSchemaObjectTable.EnumeratorType.Keys);
			}

			// Token: 0x04001F0A RID: 7946
			private List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries;

			// Token: 0x04001F0B RID: 7947
			private int size;
		}

		// Token: 0x020004A8 RID: 1192
		internal class ValuesCollection : ICollection, IEnumerable
		{
			// Token: 0x06003174 RID: 12660 RVA: 0x00120004 File Offset: 0x0011E204
			internal ValuesCollection(List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries, int size)
			{
				this.entries = entries;
				this.size = size;
			}

			// Token: 0x17000A70 RID: 2672
			// (get) Token: 0x06003175 RID: 12661 RVA: 0x0012001A File Offset: 0x0011E21A
			public int Count
			{
				get
				{
					return this.size;
				}
			}

			// Token: 0x17000A71 RID: 2673
			// (get) Token: 0x06003176 RID: 12662 RVA: 0x00120022 File Offset: 0x0011E222
			public object SyncRoot
			{
				get
				{
					return ((ICollection)this.entries).SyncRoot;
				}
			}

			// Token: 0x17000A72 RID: 2674
			// (get) Token: 0x06003177 RID: 12663 RVA: 0x0012002F File Offset: 0x0011E22F
			public bool IsSynchronized
			{
				get
				{
					return ((ICollection)this.entries).IsSynchronized;
				}
			}

			// Token: 0x06003178 RID: 12664 RVA: 0x0012003C File Offset: 0x0011E23C
			public void CopyTo(Array array, int arrayIndex)
			{
				if (array == null)
				{
					throw new ArgumentNullException("array");
				}
				if (arrayIndex < 0)
				{
					throw new ArgumentOutOfRangeException("arrayIndex");
				}
				for (int i = 0; i < this.size; i++)
				{
					array.SetValue(this.entries[i].xso, arrayIndex++);
				}
			}

			// Token: 0x06003179 RID: 12665 RVA: 0x00120094 File Offset: 0x0011E294
			public IEnumerator GetEnumerator()
			{
				return new XmlSchemaObjectTable.XSOEnumerator(this.entries, this.size, XmlSchemaObjectTable.EnumeratorType.Values);
			}

			// Token: 0x04001F0C RID: 7948
			private List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries;

			// Token: 0x04001F0D RID: 7949
			private int size;
		}

		// Token: 0x020004A9 RID: 1193
		internal class XSOEnumerator : IEnumerator
		{
			// Token: 0x0600317A RID: 12666 RVA: 0x001200A8 File Offset: 0x0011E2A8
			internal XSOEnumerator(List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries, int size, XmlSchemaObjectTable.EnumeratorType enumType)
			{
				this.entries = entries;
				this.size = size;
				this.enumType = enumType;
				this.currentIndex = -1;
			}

			// Token: 0x17000A73 RID: 2675
			// (get) Token: 0x0600317B RID: 12667 RVA: 0x001200CC File Offset: 0x0011E2CC
			public object Current
			{
				get
				{
					if (this.currentIndex == -1)
					{
						throw new InvalidOperationException(Res.GetString("Sch_EnumNotStarted", new object[] { string.Empty }));
					}
					if (this.currentIndex >= this.size)
					{
						throw new InvalidOperationException(Res.GetString("Sch_EnumFinished", new object[] { string.Empty }));
					}
					switch (this.enumType)
					{
					case XmlSchemaObjectTable.EnumeratorType.Keys:
						return this.currentKey;
					case XmlSchemaObjectTable.EnumeratorType.Values:
						return this.currentValue;
					case XmlSchemaObjectTable.EnumeratorType.DictionaryEntry:
						return new DictionaryEntry(this.currentKey, this.currentValue);
					default:
						return null;
					}
				}
			}

			// Token: 0x0600317C RID: 12668 RVA: 0x00120170 File Offset: 0x0011E370
			public bool MoveNext()
			{
				if (this.currentIndex >= this.size - 1)
				{
					this.currentValue = null;
					this.currentKey = null;
					return false;
				}
				this.currentIndex++;
				this.currentValue = this.entries[this.currentIndex].xso;
				this.currentKey = this.entries[this.currentIndex].qname;
				return true;
			}

			// Token: 0x0600317D RID: 12669 RVA: 0x001201E4 File Offset: 0x0011E3E4
			public void Reset()
			{
				this.currentIndex = -1;
				this.currentValue = null;
				this.currentKey = null;
			}

			// Token: 0x04001F0E RID: 7950
			private List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries;

			// Token: 0x04001F0F RID: 7951
			private XmlSchemaObjectTable.EnumeratorType enumType;

			// Token: 0x04001F10 RID: 7952
			protected int currentIndex;

			// Token: 0x04001F11 RID: 7953
			protected int size;

			// Token: 0x04001F12 RID: 7954
			protected XmlQualifiedName currentKey;

			// Token: 0x04001F13 RID: 7955
			protected XmlSchemaObject currentValue;
		}

		// Token: 0x020004AA RID: 1194
		internal class XSODictionaryEnumerator : XmlSchemaObjectTable.XSOEnumerator, IDictionaryEnumerator, IEnumerator
		{
			// Token: 0x0600317E RID: 12670 RVA: 0x001201FB File Offset: 0x0011E3FB
			internal XSODictionaryEnumerator(List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries, int size, XmlSchemaObjectTable.EnumeratorType enumType)
				: base(entries, size, enumType)
			{
			}

			// Token: 0x17000A74 RID: 2676
			// (get) Token: 0x0600317F RID: 12671 RVA: 0x00120208 File Offset: 0x0011E408
			public DictionaryEntry Entry
			{
				get
				{
					if (this.currentIndex == -1)
					{
						throw new InvalidOperationException(Res.GetString("Sch_EnumNotStarted", new object[] { string.Empty }));
					}
					if (this.currentIndex >= this.size)
					{
						throw new InvalidOperationException(Res.GetString("Sch_EnumFinished", new object[] { string.Empty }));
					}
					return new DictionaryEntry(this.currentKey, this.currentValue);
				}
			}

			// Token: 0x17000A75 RID: 2677
			// (get) Token: 0x06003180 RID: 12672 RVA: 0x0012027C File Offset: 0x0011E47C
			public object Key
			{
				get
				{
					if (this.currentIndex == -1)
					{
						throw new InvalidOperationException(Res.GetString("Sch_EnumNotStarted", new object[] { string.Empty }));
					}
					if (this.currentIndex >= this.size)
					{
						throw new InvalidOperationException(Res.GetString("Sch_EnumFinished", new object[] { string.Empty }));
					}
					return this.currentKey;
				}
			}

			// Token: 0x17000A76 RID: 2678
			// (get) Token: 0x06003181 RID: 12673 RVA: 0x001202E4 File Offset: 0x0011E4E4
			public object Value
			{
				get
				{
					if (this.currentIndex == -1)
					{
						throw new InvalidOperationException(Res.GetString("Sch_EnumNotStarted", new object[] { string.Empty }));
					}
					if (this.currentIndex >= this.size)
					{
						throw new InvalidOperationException(Res.GetString("Sch_EnumFinished", new object[] { string.Empty }));
					}
					return this.currentValue;
				}
			}
		}
	}
}
