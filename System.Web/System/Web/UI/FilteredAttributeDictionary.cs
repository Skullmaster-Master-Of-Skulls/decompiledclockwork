using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Web.UI
{
	// Token: 0x0200028B RID: 651
	internal sealed class FilteredAttributeDictionary : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x06001EA2 RID: 7842 RVA: 0x0006208C File Offset: 0x0006028C
		internal FilteredAttributeDictionary(ParsedAttributeCollection owner, string filter)
		{
			this._filter = filter;
			this._owner = owner;
			this._data = new ListDictionary(StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06001EA3 RID: 7843 RVA: 0x000620B2 File Offset: 0x000602B2
		internal IDictionary Data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06001EA4 RID: 7844 RVA: 0x000620BA File Offset: 0x000602BA
		public string Filter
		{
			get
			{
				return this._filter;
			}
		}

		// Token: 0x17000897 RID: 2199
		public string this[string key]
		{
			get
			{
				return (string)this._data[key];
			}
			set
			{
				this._owner.ReplaceFilteredAttribute(this._filter, key, value);
			}
		}

		// Token: 0x06001EA7 RID: 7847 RVA: 0x000620EA File Offset: 0x000602EA
		public void Add(string key, string value)
		{
			this._owner.AddFilteredAttribute(this._filter, key, value);
		}

		// Token: 0x06001EA8 RID: 7848 RVA: 0x000620FF File Offset: 0x000602FF
		public void Clear()
		{
			this._owner.ClearFilter(this._filter);
		}

		// Token: 0x06001EA9 RID: 7849 RVA: 0x00062112 File Offset: 0x00060312
		public bool Contains(string key)
		{
			return this._data.Contains(key);
		}

		// Token: 0x06001EAA RID: 7850 RVA: 0x00062120 File Offset: 0x00060320
		public void Remove(string key)
		{
			this._owner.RemoveFilteredAttribute(this._filter, key);
		}

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x06001EAB RID: 7851 RVA: 0x00007722 File Offset: 0x00005922
		bool IDictionary.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x06001EAC RID: 7852 RVA: 0x00007722 File Offset: 0x00005922
		bool IDictionary.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700089A RID: 2202
		object IDictionary.this[object key]
		{
			get
			{
				if (!(key is string))
				{
					throw new ArgumentException(SR.GetString("FilteredAttributeDictionary_ArgumentMustBeString"), "key");
				}
				return this[key.ToString()];
			}
			set
			{
				if (!(key is string))
				{
					throw new ArgumentException(SR.GetString("FilteredAttributeDictionary_ArgumentMustBeString"), "key");
				}
				if (!(value is string))
				{
					throw new ArgumentException(SR.GetString("FilteredAttributeDictionary_ArgumentMustBeString"), "value");
				}
				this[key.ToString()] = value.ToString();
			}
		}

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x06001EAF RID: 7855 RVA: 0x000621B9 File Offset: 0x000603B9
		ICollection IDictionary.Keys
		{
			get
			{
				return this._data.Keys;
			}
		}

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x06001EB0 RID: 7856 RVA: 0x000621C6 File Offset: 0x000603C6
		ICollection IDictionary.Values
		{
			get
			{
				return this._data.Values;
			}
		}

		// Token: 0x06001EB1 RID: 7857 RVA: 0x000621D4 File Offset: 0x000603D4
		void IDictionary.Add(object key, object value)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (!(key is string))
			{
				throw new ArgumentException(SR.GetString("FilteredAttributeDictionary_ArgumentMustBeString"), "key");
			}
			if (!(value is string))
			{
				throw new ArgumentException(SR.GetString("FilteredAttributeDictionary_ArgumentMustBeString"), "value");
			}
			if (value == null)
			{
				value = string.Empty;
			}
			this.Add(key.ToString(), value.ToString());
		}

		// Token: 0x06001EB2 RID: 7858 RVA: 0x00062245 File Offset: 0x00060445
		bool IDictionary.Contains(object key)
		{
			if (!(key is string))
			{
				throw new ArgumentException(SR.GetString("FilteredAttributeDictionary_ArgumentMustBeString"), "key");
			}
			return this.Contains(key.ToString());
		}

		// Token: 0x06001EB3 RID: 7859 RVA: 0x00062270 File Offset: 0x00060470
		void IDictionary.Clear()
		{
			this.Clear();
		}

		// Token: 0x06001EB4 RID: 7860 RVA: 0x00062278 File Offset: 0x00060478
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return this._data.GetEnumerator();
		}

		// Token: 0x06001EB5 RID: 7861 RVA: 0x00062285 File Offset: 0x00060485
		void IDictionary.Remove(object key)
		{
			this.Remove(key.ToString());
		}

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x06001EB6 RID: 7862 RVA: 0x00062293 File Offset: 0x00060493
		int ICollection.Count
		{
			get
			{
				return this._data.Count;
			}
		}

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x06001EB7 RID: 7863 RVA: 0x000622A0 File Offset: 0x000604A0
		bool ICollection.IsSynchronized
		{
			get
			{
				return this._data.IsSynchronized;
			}
		}

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x06001EB8 RID: 7864 RVA: 0x000622AD File Offset: 0x000604AD
		object ICollection.SyncRoot
		{
			get
			{
				return this._data.SyncRoot;
			}
		}

		// Token: 0x06001EB9 RID: 7865 RVA: 0x000622BA File Offset: 0x000604BA
		void ICollection.CopyTo(Array array, int index)
		{
			this._data.CopyTo(array, index);
		}

		// Token: 0x06001EBA RID: 7866 RVA: 0x00062278 File Offset: 0x00060478
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this._data.GetEnumerator();
		}

		// Token: 0x040019A4 RID: 6564
		private string _filter;

		// Token: 0x040019A5 RID: 6565
		private IDictionary _data;

		// Token: 0x040019A6 RID: 6566
		private ParsedAttributeCollection _owner;
	}
}
