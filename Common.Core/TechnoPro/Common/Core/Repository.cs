using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using TechnoPro.Common.ICore;
using TechnoPro.Common.Public.Entities;

namespace TechnoPro.Common.Core
{
	// Token: 0x0200001B RID: 27
	public class Repository<TU, TV> : Dictionary<TU, TV>, IRepository<TU, TV> where TV : BusinessBase<TU>
	{
		// Token: 0x060000AC RID: 172 RVA: 0x000045D0 File Offset: 0x000027D0
		public IList<TV> ToList()
		{
			List<TV> list = new List<TV>(base.Count);
			foreach (TV tv in base.Values)
			{
				list.Add(tv);
			}
			return list;
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000AD RID: 173 RVA: 0x0000463C File Offset: 0x0000283C
		public object SyncObj
		{
			get
			{
				bool flag = this._syncRoot == null;
				if (flag)
				{
					Interlocked.CompareExchange(ref this._syncRoot, new object(), null);
				}
				return this._syncRoot;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00004678 File Offset: 0x00002878
		int IRepository<TU, TV>.Count
		{
			get
			{
				object syncObj = this.SyncObj;
				int count;
				lock (syncObj)
				{
					count = base.Count;
				}
				return count;
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x000046C0 File Offset: 0x000028C0
		bool IRepository<TU, TV>.Contains(TU id)
		{
			object syncObj = this.SyncObj;
			bool flag2;
			lock (syncObj)
			{
				flag2 = base.ContainsKey(id);
			}
			return flag2;
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00004708 File Offset: 0x00002908
		bool IRepository<TU, TV>.Contains(TV entity)
		{
			object syncObj = this.SyncObj;
			bool flag2;
			lock (syncObj)
			{
				flag2 = base.ContainsValue(entity);
			}
			return flag2;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00004750 File Offset: 0x00002950
		void IRepository<TU, TV>.Remove(TU id)
		{
			object syncObj = this.SyncObj;
			lock (syncObj)
			{
				base.Remove(id);
			}
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00004798 File Offset: 0x00002998
		void IRepository<TU, TV>.Remove(TV entity)
		{
			object syncObj = this.SyncObj;
			lock (syncObj)
			{
				base.Remove(entity.Id);
			}
		}

		// Token: 0x17000036 RID: 54
		TV IRepository<TU, TV>.this[TU id]
		{
			get
			{
				object syncObj = this.SyncObj;
				TV tv;
				lock (syncObj)
				{
					tv = (base.ContainsKey(id) ? base[id] : default(TV));
				}
				return tv;
			}
			set
			{
				object syncObj = this.SyncObj;
				lock (syncObj)
				{
					base[id] = value;
				}
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00004890 File Offset: 0x00002A90
		TV IRepository<TU, TV>.Get(TU id)
		{
			object syncObj = this.SyncObj;
			TV tv;
			lock (syncObj)
			{
				tv = (base.ContainsKey(id) ? base[id] : default(TV));
			}
			return tv;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000048EC File Offset: 0x00002AEC
		TV IRepository<TU, TV>.Save(TV entity)
		{
			return ((IRepository<TU, TV>)this).SaveOrUpdate(entity);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00004908 File Offset: 0x00002B08
		TV IRepository<TU, TV>.SaveOrUpdate(TV entity)
		{
			object syncObj = this.SyncObj;
			lock (syncObj)
			{
				bool flag2 = base.ContainsKey(entity.Id);
				if (flag2)
				{
					base[entity.Id] = entity;
				}
				else
				{
					base.Add(entity.Id, entity);
				}
			}
			return entity;
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000498C File Offset: 0x00002B8C
		void IRepository<TU, TV>.Update(TV entity)
		{
			object syncObj = this.SyncObj;
			lock (syncObj)
			{
				bool flag2 = base.ContainsKey(entity.Id);
				if (flag2)
				{
					base[entity.Id] = entity;
				}
			}
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000049F4 File Offset: 0x00002BF4
		TV IRepository<TU, TV>.FindOne(Predicate<TV> filter)
		{
			object syncObj = this.SyncObj;
			lock (syncObj)
			{
				foreach (TV tv in base.Values)
				{
					bool flag2 = filter(tv);
					if (flag2)
					{
						return tv;
					}
				}
			}
			return default(TV);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00004A94 File Offset: 0x00002C94
		ICollection<TV> IRepository<TU, TV>.FindAll(Predicate<TV> filter)
		{
			List<TV> list = new List<TV>();
			object syncObj = this.SyncObj;
			lock (syncObj)
			{
				foreach (TV tv in base.Values)
				{
					bool flag2 = filter(tv);
					if (flag2)
					{
						list.Add(tv);
					}
				}
			}
			return list;
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00004B38 File Offset: 0x00002D38
		IEnumerable<TV> IRepository<TU, TV>.Items
		{
			get
			{
				object syncObj = this.SyncObj;
				IEnumerable<TV> values;
				lock (syncObj)
				{
					values = base.Values;
				}
				return values;
			}
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00004B80 File Offset: 0x00002D80
		int IRepository<TU, TV>.RemoveAll(Predicate<TV> filter)
		{
			object syncObj = this.SyncObj;
			int count;
			lock (syncObj)
			{
				IEnumerable<TV> enumerable = base.Values.Where<TV>((TV val) => filter(val));
				List<TV> list = enumerable.ToList<TV>();
				foreach (TV tv in list)
				{
					base.Remove(tv.Id);
				}
				count = list.Count;
			}
			return count;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00004C48 File Offset: 0x00002E48
		void IRepository<TU, TV>.Clear()
		{
			object syncObj = this.SyncObj;
			lock (syncObj)
			{
				base.Clear();
			}
		}

		// Token: 0x0400003B RID: 59
		protected object _syncRoot;
	}
}
