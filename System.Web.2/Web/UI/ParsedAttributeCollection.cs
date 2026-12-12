using System;
using System.Collections;
using System.Collections.Specialized;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x0200044F RID: 1103
	internal sealed class ParsedAttributeCollection : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x06003473 RID: 13427 RVA: 0x000E3648 File Offset: 0x000E2648
		internal ParsedAttributeCollection()
		{
			this._filterTable = new ListDictionary(StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x17000BB3 RID: 2995
		// (get) Token: 0x06003474 RID: 13428 RVA: 0x000E3660 File Offset: 0x000E2660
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

		// Token: 0x06003475 RID: 13429 RVA: 0x000E3744 File Offset: 0x000E2744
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

		// Token: 0x06003476 RID: 13430 RVA: 0x000E37D0 File Offset: 0x000E27D0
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

		// Token: 0x06003477 RID: 13431 RVA: 0x000E38C0 File Offset: 0x000E28C0
		public ICollection GetFilteredAttributeDictionaries()
		{
			return this._filterTable.Values;
		}

		// Token: 0x06003478 RID: 13432 RVA: 0x000E38D0 File Offset: 0x000E28D0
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

		// Token: 0x06003479 RID: 13433 RVA: 0x000E3938 File Offset: 0x000E2938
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

		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x0600347A RID: 13434 RVA: 0x000E39B4 File Offset: 0x000E29B4
		bool IDictionary.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x0600347B RID: 13435 RVA: 0x000E39B7 File Offset: 0x000E29B7
		bool IDictionary.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000BB6 RID: 2998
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

		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x0600347E RID: 13438 RVA: 0x000E39FF File Offset: 0x000E29FF
		ICollection IDictionary.Keys
		{
			get
			{
				return this.AllFiltersDictionary.Keys;
			}
		}

		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x0600347F RID: 13439 RVA: 0x000E3A0C File Offset: 0x000E2A0C
		ICollection IDictionary.Values
		{
			get
			{
				return this.AllFiltersDictionary.Values;
			}
		}

		// Token: 0x06003480 RID: 13440 RVA: 0x000E3A1C File Offset: 0x000E2A1C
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

		// Token: 0x06003481 RID: 13441 RVA: 0x000E3A5D File Offset: 0x000E2A5D
		bool IDictionary.Contains(object key)
		{
			return this.AllFiltersDictionary.Contains(key);
		}

		// Token: 0x06003482 RID: 13442 RVA: 0x000E3A6B File Offset: 0x000E2A6B
		void IDictionary.Clear()
		{
			this.AllFiltersDictionary.Clear();
			this._filterTable.Clear();
		}

		// Token: 0x06003483 RID: 13443 RVA: 0x000E3A83 File Offset: 0x000E2A83
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return this.AllFiltersDictionary.GetEnumerator();
		}

		// Token: 0x06003484 RID: 13444 RVA: 0x000E3A90 File Offset: 0x000E2A90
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

		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x06003485 RID: 13445 RVA: 0x000E3AC1 File Offset: 0x000E2AC1
		int ICollection.Count
		{
			get
			{
				return this.AllFiltersDictionary.Count;
			}
		}

		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x06003486 RID: 13446 RVA: 0x000E3ACE File Offset: 0x000E2ACE
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.AllFiltersDictionary.IsSynchronized;
			}
		}

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x06003487 RID: 13447 RVA: 0x000E3ADB File Offset: 0x000E2ADB
		object ICollection.SyncRoot
		{
			get
			{
				return this.AllFiltersDictionary.SyncRoot;
			}
		}

		// Token: 0x06003488 RID: 13448 RVA: 0x000E3AE8 File Offset: 0x000E2AE8
		void ICollection.CopyTo(Array array, int index)
		{
			this.AllFiltersDictionary.CopyTo(array, index);
		}

		// Token: 0x06003489 RID: 13449 RVA: 0x000E3AF7 File Offset: 0x000E2AF7
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.AllFiltersDictionary.GetEnumerator();
		}

		// Token: 0x040024C0 RID: 9408
		private IDictionary _filterTable;

		// Token: 0x040024C1 RID: 9409
		private IDictionary _allFiltersDictionary;
	}
}
