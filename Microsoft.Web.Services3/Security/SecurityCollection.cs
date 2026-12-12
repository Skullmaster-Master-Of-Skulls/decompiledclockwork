using System;
using System.Collections;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000197 RID: 407
	public class SecurityCollection : ICollection, IEnumerable
	{
		// Token: 0x06000CD8 RID: 3288 RVA: 0x0003A288 File Offset: 0x00039288
		public SecurityCollection Clone()
		{
			SecurityCollection securityCollection = new SecurityCollection();
			foreach (object obj in this._list)
			{
				Security security = (Security)obj;
				securityCollection.Add(security.Clone());
			}
			return securityCollection;
		}

		// Token: 0x170002D6 RID: 726
		public Security this[Uri actor]
		{
			get
			{
				if (actor == null)
				{
					throw new ArgumentNullException("actor");
				}
				for (int i = 0; i < this._list.Count; i++)
				{
					Security security = (Security)this._list[i];
					if (actor.Equals(new Uri(security.Actor)))
					{
						return security;
					}
				}
				return null;
			}
		}

		// Token: 0x170002D7 RID: 727
		public Security this[string actor]
		{
			get
			{
				if (actor == null)
				{
					throw new ArgumentNullException("actor");
				}
				foreach (object obj in this._list)
				{
					Security security = (Security)obj;
					if (security.Actor == actor)
					{
						return security;
					}
				}
				return null;
			}
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x0003A3C8 File Offset: 0x000393C8
		public void Add(Security security)
		{
			if (security == null)
			{
				throw new ArgumentNullException("security");
			}
			if (security.Actor == null || security.Actor.Length == 0)
			{
				throw new ArgumentException(SR.GetString("WSE538"), "security");
			}
			if (this.Contains(security.Actor))
			{
				throw new ArgumentException(SR.GetString("WSE539"), "security");
			}
			this._list.Add(security);
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x0003A43D File Offset: 0x0003943D
		public void Clear()
		{
			this._list.Clear();
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x0003A44A File Offset: 0x0003944A
		public bool Contains(Uri actor)
		{
			if (actor == null)
			{
				throw new ArgumentNullException("actor");
			}
			return this[actor] != null;
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x0003A46D File Offset: 0x0003946D
		public bool Contains(string actor)
		{
			if (actor == null)
			{
				throw new ArgumentNullException("actor");
			}
			return this[actor] != null;
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x0003A48A File Offset: 0x0003948A
		void ICollection.CopyTo(Array array, int index)
		{
			this._list.CopyTo(array, index);
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x0003A499 File Offset: 0x00039499
		public void CopyTo(Security[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000CE1 RID: 3297 RVA: 0x0003A4A3 File Offset: 0x000394A3
		public int Count
		{
			get
			{
				return this._list.Count;
			}
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x0003A4B0 File Offset: 0x000394B0
		public IEnumerator GetEnumerator()
		{
			return this._list.GetEnumerator();
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000CE3 RID: 3299 RVA: 0x0003A4BD File Offset: 0x000394BD
		public bool IsSynchronized
		{
			get
			{
				return this._list.IsSynchronized;
			}
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x0003A4CC File Offset: 0x000394CC
		public void Remove(Uri actor)
		{
			if (actor == null)
			{
				throw new ArgumentNullException("actor");
			}
			Security security = this[actor];
			if (security != null)
			{
				this._list.Remove(security);
			}
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x0003A504 File Offset: 0x00039504
		public void Remove(string actor)
		{
			if (actor == null)
			{
				throw new ArgumentNullException("actor");
			}
			Security security = this[actor];
			if (security != null)
			{
				this._list.Remove(security);
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000CE6 RID: 3302 RVA: 0x0003A536 File Offset: 0x00039536
		public object SyncRoot
		{
			get
			{
				return this._list.SyncRoot;
			}
		}

		// Token: 0x040007CD RID: 1997
		private ArrayList _list = new ArrayList();
	}
}
