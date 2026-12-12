using System;
using System.Collections;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000181 RID: 385
	internal class MRUHashtable
	{
		// Token: 0x06000C3E RID: 3134 RVA: 0x000364FC File Offset: 0x000354FC
		public MRUHashtable(int capacity)
		{
			this._capacity = capacity;
			this._timeTable = new Hashtable(capacity);
			this._mruItemTable = new Hashtable(capacity);
		}

		// Token: 0x170002AF RID: 687
		public object this[object key]
		{
			get
			{
				this.UpdateAccessTime(key);
				return this._mruItemTable[key];
			}
			set
			{
				if (this._mruItemTable[key] == null)
				{
					this._timeTable.Add(key, DateTime.UtcNow);
				}
				else
				{
					this._timeTable[key] = DateTime.UtcNow;
				}
				this._mruItemTable[key] = value;
			}
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x00036590 File Offset: 0x00035590
		public object Add(object key, object value)
		{
			object obj = null;
			if (this.Count >= this._capacity)
			{
				obj = this.KickOutMRUItem();
			}
			this._timeTable.Add(key, DateTime.UtcNow);
			this._mruItemTable.Add(key, value);
			return obj;
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x000365D8 File Offset: 0x000355D8
		public void Clear()
		{
			this._timeTable.Clear();
			this._mruItemTable.Clear();
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x000365F0 File Offset: 0x000355F0
		public bool Contains(object key)
		{
			this.UpdateAccessTime(key);
			return this._mruItemTable.Contains(key);
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000C44 RID: 3140 RVA: 0x00036605 File Offset: 0x00035605
		public int Count
		{
			get
			{
				return this._mruItemTable.Count;
			}
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x00036612 File Offset: 0x00035612
		public IEnumerator GetEnumerator()
		{
			return this._mruItemTable.GetEnumerator();
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x00036620 File Offset: 0x00035620
		private object KickOutMRUItem()
		{
			object obj = null;
			DateTime dateTime = DateTime.MinValue;
			foreach (object obj2 in this._mruItemTable.Keys)
			{
				if (obj == null || dateTime.CompareTo(this._timeTable[obj2]) > 0)
				{
					obj = obj2;
					dateTime = (DateTime)this._timeTable[obj2];
				}
			}
			this.Remove(obj);
			return obj;
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x000366B4 File Offset: 0x000356B4
		public void Remove(object key)
		{
			this._timeTable.Remove(key);
			this._mruItemTable.Remove(key);
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000C48 RID: 3144 RVA: 0x000366CE File Offset: 0x000356CE
		public object SyncRoot
		{
			get
			{
				return this._mruItemTable.SyncRoot;
			}
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x000366DB File Offset: 0x000356DB
		private void UpdateAccessTime(object key)
		{
			if (this._timeTable[key] != null)
			{
				this._timeTable[key] = DateTime.UtcNow;
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000C4A RID: 3146 RVA: 0x00036701 File Offset: 0x00035701
		public ICollection Values
		{
			get
			{
				return this._mruItemTable.Values;
			}
		}

		// Token: 0x0400077B RID: 1915
		private int _capacity;

		// Token: 0x0400077C RID: 1916
		private Hashtable _timeTable;

		// Token: 0x0400077D RID: 1917
		private Hashtable _mruItemTable;
	}
}
