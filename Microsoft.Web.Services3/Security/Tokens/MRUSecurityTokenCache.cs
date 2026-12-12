using System;
using System.Collections;
using Microsoft.Web.Services3.Diagnostics;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x02000235 RID: 565
	public class MRUSecurityTokenCache : ISecurityTokenCache, IEnumerable
	{
		// Token: 0x14000009 RID: 9
		// (add) Token: 0x060010A9 RID: 4265 RVA: 0x0004853D File Offset: 0x0004753D
		// (remove) Token: 0x060010AA RID: 4266 RVA: 0x00048556 File Offset: 0x00047556
		public event EventHandler Changed;

		// Token: 0x060010AB RID: 4267 RVA: 0x0004856F File Offset: 0x0004756F
		public MRUSecurityTokenCache(int capacity)
		{
			this._capacity = capacity;
			this._tokens = new MRUHashtable(this._capacity);
		}

		// Token: 0x17000435 RID: 1077
		public virtual SecurityToken this[string identifier]
		{
			get
			{
				SecurityToken securityToken2;
				lock (this.SyncRoot)
				{
					SecurityToken securityToken = (SecurityToken)this._tokens[identifier];
					if (securityToken != null && securityToken.IsExpired)
					{
						this.Remove(identifier);
						securityToken = null;
					}
					securityToken2 = securityToken;
				}
				return securityToken2;
			}
		}

		// Token: 0x060010AD RID: 4269 RVA: 0x000485EC File Offset: 0x000475EC
		public virtual void Add(string identifier, SecurityToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			if (token.IsExpired)
			{
				throw new InvalidOperationException(SR.GetString("WSE529", new object[] { token.Id }));
			}
			lock (this.SyncRoot)
			{
				if (!this._tokens.Contains(identifier))
				{
					if (this.Count >= this.Capacity)
					{
						this.Purge();
					}
					object obj = this._tokens.Add(identifier, token);
					if (obj != null)
					{
						EventLog.WriteWarning(SR.GetString("WSE554", new object[] { obj }));
					}
				}
				else
				{
					this._tokens[identifier] = token;
				}
				this.OnChanged();
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x060010AE RID: 4270 RVA: 0x000486BC File Offset: 0x000476BC
		public virtual int Capacity
		{
			get
			{
				int capacity;
				lock (this.SyncRoot)
				{
					capacity = this._capacity;
				}
				return capacity;
			}
		}

		// Token: 0x060010AF RID: 4271 RVA: 0x000486F8 File Offset: 0x000476F8
		public virtual void Clear()
		{
			lock (this.SyncRoot)
			{
				this._tokens.Clear();
			}
			this.OnChanged();
		}

		// Token: 0x060010B0 RID: 4272 RVA: 0x0004873C File Offset: 0x0004773C
		public virtual bool Contains(string identifier)
		{
			bool flag;
			lock (this.SyncRoot)
			{
				flag = this._tokens.Contains(identifier);
			}
			return flag;
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x060010B1 RID: 4273 RVA: 0x00048780 File Offset: 0x00047780
		public virtual int Count
		{
			get
			{
				int count;
				lock (this.SyncRoot)
				{
					count = this._tokens.Count;
				}
				return count;
			}
		}

		// Token: 0x060010B2 RID: 4274 RVA: 0x000487C0 File Offset: 0x000477C0
		public virtual IEnumerator GetEnumerator()
		{
			IEnumerator enumerator;
			lock (this.SyncRoot)
			{
				this.Purge();
				enumerator = this._tokens.Values.GetEnumerator();
			}
			return enumerator;
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x060010B3 RID: 4275 RVA: 0x0004880C File Offset: 0x0004780C
		public bool IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060010B4 RID: 4276 RVA: 0x0004880F File Offset: 0x0004780F
		protected void OnChanged()
		{
			if (this.Changed != null)
			{
				this.Changed(this, EventArgs.Empty);
			}
		}

		// Token: 0x060010B5 RID: 4277 RVA: 0x0004882C File Offset: 0x0004782C
		protected virtual void Purge()
		{
			lock (this.SyncRoot)
			{
				ArrayList arrayList = null;
				foreach (object obj in this._tokens)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					SecurityToken securityToken = (SecurityToken)dictionaryEntry.Value;
					if (securityToken.IsExpired)
					{
						if (arrayList == null)
						{
							arrayList = new ArrayList();
						}
						arrayList.Add(dictionaryEntry.Key);
					}
				}
				if (arrayList != null)
				{
					foreach (object obj2 in arrayList)
					{
						string text = (string)obj2;
						this.Remove(text);
					}
					this.OnChanged();
				}
			}
		}

		// Token: 0x060010B6 RID: 4278 RVA: 0x0004892C File Offset: 0x0004792C
		public virtual void Remove(string identifier)
		{
			lock (this.SyncRoot)
			{
				this._tokens.Remove(identifier);
			}
			this.OnChanged();
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x060010B7 RID: 4279 RVA: 0x00048974 File Offset: 0x00047974
		public virtual object SyncRoot
		{
			get
			{
				return this._tokens.SyncRoot;
			}
		}

		// Token: 0x04000987 RID: 2439
		private int _capacity;

		// Token: 0x04000988 RID: 2440
		private MRUHashtable _tokens;
	}
}
