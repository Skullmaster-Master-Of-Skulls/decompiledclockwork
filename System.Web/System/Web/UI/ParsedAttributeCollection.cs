using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x020002E4 RID: 740
	internal sealed class ParsedAttributeCollection : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x06002265 RID: 8805 RVA: 0x0007035B File Offset: 0x0006E55B
		internal ParsedAttributeCollection()
		{
			this._filterTable = new ListDictionary(StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x06002266 RID: 8806 RVA: 0x00070374 File Offset: 0x0006E574
		private IDictionary AllFiltersDictionary
		{
			get
			{
				if (this._allFiltersDictionary == null)
				{
					this._allFiltersDictionary = new ListDictionary(StringComparer.OrdinalIgnoreCase);
					foreach (object obj in this._filterTable.Values)
					{
						FilteredAttributeDictionary filteredAttributeDictionary = (FilteredAttributeDictionary)obj;
						foreach (object obj2 in ((IEnumerable)filteredAttributeDictionary))
						{
							DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
							this._allFiltersDictionary[Util.CreateFilteredName(filteredAttributeDictionary.Filter, dictionaryEntry.Key.ToString())] = dictionaryEntry.Value;
						}
					}
				}
				return this._allFiltersDictionary;
			}
		}

		// Token: 0x06002267 RID: 8807 RVA: 0x00070458 File Offset: 0x0006E658
		public void AddFilteredAttribute(string filter, string name, string value)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("name");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (filter == null)
			{
				filter = string.Empty;
			}
			if (this._allFiltersDictionary != null)
			{
				this._allFiltersDictionary.Add(Util.CreateFilteredName(filter, name), value);
			}
			FilteredAttributeDictionary filteredAttributeDictionary = (FilteredAttributeDictionary)this._filterTable[filter];
			if (filteredAttributeDictionary == null)
			{
				filteredAttributeDictionary = new FilteredAttributeDictionary(this, filter);
				this._filterTable[filter] = filteredAttributeDictionary;
			}
			filteredAttributeDictionary.Data.Add(name, value);
		}

		// Token: 0x06002268 RID: 8808 RVA: 0x000704E4 File Offset: 0x0006E6E4
		public void AddAttributeValuePositionInformation(string name, int line, int column)
		{
			Pair pair = new Pair(line, column);
			this.AttributeValuePositionsDictionary[name] = pair;
		}

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x06002269 RID: 8809 RVA: 0x00070510 File Offset: 0x0006E710
		public IDictionary<string, Pair> AttributeValuePositionsDictionary
		{
			get
			{
				if (this._attributeValuePositionInfo == null)
				{
					this._attributeValuePositionInfo = new Dictionary<string, Pair>(StringComparer.OrdinalIgnoreCase);
				}
				return this._attributeValuePositionInfo;
			}
		}

		// Token: 0x0600226A RID: 8810 RVA: 0x00070530 File Offset: 0x0006E730
		public void ClearFilter(string filter)
		{
			if (filter == null)
			{
				filter = string.Empty;
			}
			if (this._allFiltersDictionary != null)
			{
				ArrayList arrayList = new ArrayList();
				foreach (object obj in this._allFiltersDictionary.Keys)
				{
					string text = (string)obj;
					string text3;
					string text2 = Util.ParsePropertyDeviceFilter(text, out text3);
					if (StringUtil.EqualsIgnoreCase(text2, filter))
					{
						arrayList.Add(text);
					}
				}
				foreach (object obj2 in arrayList)
				{
					string text4 = (string)obj2;
					this._allFiltersDictionary.Remove(text4);
				}
			}
			this._filterTable.Remove(filter);
		}

		// Token: 0x0600226B RID: 8811 RVA: 0x00070620 File Offset: 0x0006E820
		public ICollection GetFilteredAttributeDictionaries()
		{
			return this._filterTable.Values;
		}

		// Token: 0x0600226C RID: 8812 RVA: 0x00070630 File Offset: 0x0006E830
		public void RemoveFilteredAttribute(string filter, string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("name");
			}
			if (filter == null)
			{
				filter = string.Empty;
			}
			if (this._allFiltersDictionary != null)
			{
				this._allFiltersDictionary.Remove(Util.CreateFilteredName(filter, name));
			}
			FilteredAttributeDictionary filteredAttributeDictionary = (FilteredAttributeDictionary)this._filterTable[filter];
			if (filteredAttributeDictionary != null)
			{
				filteredAttributeDictionary.Data.Remove(name);
			}
		}

		// Token: 0x0600226D RID: 8813 RVA: 0x00070698 File Offset: 0x0006E898
		public void ReplaceFilteredAttribute(string filter, string name, string value)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("name");
			}
			if (filter == null)
			{
				filter = string.Empty;
			}
			if (this._allFiltersDictionary != null)
			{
				this._allFiltersDictionary[Util.CreateFilteredName(filter, name)] = value;
			}
			FilteredAttributeDictionary filteredAttributeDictionary = (FilteredAttributeDictionary)this._filterTable[filter];
			if (filteredAttributeDictionary == null)
			{
				filteredAttributeDictionary = new FilteredAttributeDictionary(this, filter);
				this._filterTable[filter] = filteredAttributeDictionary;
			}
			filteredAttributeDictionary.Data[name] = value;
		}

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x0600226E RID: 8814 RVA: 0x00007722 File Offset: 0x00005922
		bool IDictionary.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x0600226F RID: 8815 RVA: 0x00007722 File Offset: 0x00005922
		bool IDictionary.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170009A8 RID: 2472
		object IDictionary.this[object key]
		{
			get
			{
				return this.AllFiltersDictionary[key];
			}
			set
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				string text2;
				string text = Util.ParsePropertyDeviceFilter(key.ToString(), out text2);
				this.ReplaceFilteredAttribute(text, text2, value.ToString());
			}
		}

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x06002272 RID: 8818 RVA: 0x0007075B File Offset: 0x0006E95B
		ICollection IDictionary.Keys
		{
			get
			{
				return this.AllFiltersDictionary.Keys;
			}
		}

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x06002273 RID: 8819 RVA: 0x00070768 File Offset: 0x0006E968
		ICollection IDictionary.Values
		{
			get
			{
				return this.AllFiltersDictionary.Values;
			}
		}

		// Token: 0x06002274 RID: 8820 RVA: 0x00070778 File Offset: 0x0006E978
		void IDictionary.Add(object key, object value)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (value == null)
			{
				value = string.Empty;
			}
			string text2;
			string text = Util.ParsePropertyDeviceFilter(key.ToString(), out text2);
			this.AddFilteredAttribute(text, text2, value.ToString());
		}

		// Token: 0x06002275 RID: 8821 RVA: 0x000707B9 File Offset: 0x0006E9B9
		bool IDictionary.Contains(object key)
		{
			return this.AllFiltersDictionary.Contains(key);
		}

		// Token: 0x06002276 RID: 8822 RVA: 0x000707C7 File Offset: 0x0006E9C7
		void IDictionary.Clear()
		{
			this.AllFiltersDictionary.Clear();
			this._filterTable.Clear();
		}

		// Token: 0x06002277 RID: 8823 RVA: 0x000707DF File Offset: 0x0006E9DF
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return this.AllFiltersDictionary.GetEnumerator();
		}

		// Token: 0x06002278 RID: 8824 RVA: 0x000707EC File Offset: 0x0006E9EC
		void IDictionary.Remove(object key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			string text2;
			string text = Util.ParsePropertyDeviceFilter(key.ToString(), out text2);
			this.RemoveFilteredAttribute(text, text2);
		}

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x06002279 RID: 8825 RVA: 0x0007081D File Offset: 0x0006EA1D
		int ICollection.Count
		{
			get
			{
				return this.AllFiltersDictionary.Count;
			}
		}

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x0600227A RID: 8826 RVA: 0x0007082A File Offset: 0x0006EA2A
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.AllFiltersDictionary.IsSynchronized;
			}
		}

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x0600227B RID: 8827 RVA: 0x00070837 File Offset: 0x0006EA37
		object ICollection.SyncRoot
		{
			get
			{
				return this.AllFiltersDictionary.SyncRoot;
			}
		}

		// Token: 0x0600227C RID: 8828 RVA: 0x00070844 File Offset: 0x0006EA44
		void ICollection.CopyTo(Array array, int index)
		{
			this.AllFiltersDictionary.CopyTo(array, index);
		}

		// Token: 0x0600227D RID: 8829 RVA: 0x000707DF File Offset: 0x0006E9DF
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.AllFiltersDictionary.GetEnumerator();
		}

		// Token: 0x04001C3E RID: 7230
		private IDictionary _filterTable;

		// Token: 0x04001C3F RID: 7231
		private IDictionary _allFiltersDictionary;

		// Token: 0x04001C40 RID: 7232
		private IDictionary<string, Pair> _attributeValuePositionInfo;
	}
}
