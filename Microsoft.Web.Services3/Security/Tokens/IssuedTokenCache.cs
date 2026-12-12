using System;
using System.Collections;
using Microsoft.Web.Services3.Diagnostics;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x02000231 RID: 561
	public class IssuedTokenCache
	{
		// Token: 0x14000008 RID: 8
		// (add) Token: 0x0600105B RID: 4187 RVA: 0x000470B8 File Offset: 0x000460B8
		// (remove) Token: 0x0600105C RID: 4188 RVA: 0x000470D1 File Offset: 0x000460D1
		public event EventHandler Changed;

		// Token: 0x0600105D RID: 4189 RVA: 0x000470EA File Offset: 0x000460EA
		public IssuedTokenCache(int capacity)
		{
			this._capacity = capacity;
			this._tokens = new MRUHashtable(capacity);
		}

		// Token: 0x17000414 RID: 1044
		public virtual SecurityToken this[SecurityTokenReference str]
		{
			get
			{
				if (str == null)
				{
					throw new ArgumentNullException("str");
				}
				SecurityToken securityToken3;
				lock (this.SyncRoot)
				{
					SecurityToken securityToken = null;
					foreach (object obj in this._tokens.Values)
					{
						SecurityToken securityToken2 = (SecurityToken)obj;
						SecurityTokenReference securityTokenReference = securityToken2.AttachedReference;
						if (str.Equals(securityTokenReference))
						{
							securityToken = securityToken2;
							break;
						}
						SecurityTokenReference securityTokenReference2 = securityToken2.UnattachedReference;
						if (str.Equals(securityTokenReference2))
						{
							securityToken = securityToken2;
							break;
						}
					}
					if (securityToken != null && securityToken.IsExpired)
					{
						this.Remove(securityToken);
						securityToken = null;
					}
					securityToken3 = securityToken;
				}
				return securityToken3;
			}
		}

		// Token: 0x0600105F RID: 4191 RVA: 0x000471EC File Offset: 0x000461EC
		public virtual void Add(SecurityToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			if (token.IsExpired)
			{
				throw new InvalidOperationException(SR.GetString("WSE529", new object[] { token.Id }));
			}
			SecurityTokenReference securityTokenReference = token.AttachedReference;
			SecurityTokenReference securityTokenReference2 = token.UnattachedReference;
			if (securityTokenReference == null && securityTokenReference2 == null)
			{
				throw new ArgumentException("The token can not be cached because it doesn't have either internal reference or external reference", "token");
			}
			lock (this.SyncRoot)
			{
				if (!this.Contains(token))
				{
					if (this.Count >= this.Capacity)
					{
						this.Purge();
					}
					if (this.Count >= this.Capacity)
					{
						EventLog.WriteWarning(SR.GetString("WSE2408"));
					}
					this._tokens.Add(new IssuedTokenCacheReference(securityTokenReference, securityTokenReference2), token);
				}
				else
				{
					this._tokens[new IssuedTokenCacheReference(securityTokenReference, securityTokenReference2)] = token;
				}
				this.OnChanged();
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06001060 RID: 4192 RVA: 0x000472F0 File Offset: 0x000462F0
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

		// Token: 0x06001061 RID: 4193 RVA: 0x0004732C File Offset: 0x0004632C
		public virtual void Clear()
		{
			lock (this.SyncRoot)
			{
				this._tokens.Clear();
			}
			this.OnChanged();
		}

		// Token: 0x06001062 RID: 4194 RVA: 0x00047370 File Offset: 0x00046370
		public virtual bool Contains(SecurityToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			if (token.AttachedReference == null && token.UnattachedReference == null)
			{
				return false;
			}
			bool flag;
			lock (this.SyncRoot)
			{
				flag = this._tokens.Contains(new IssuedTokenCacheReference(token.AttachedReference, token.UnattachedReference));
			}
			return flag;
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06001063 RID: 4195 RVA: 0x000473EC File Offset: 0x000463EC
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

		// Token: 0x06001064 RID: 4196 RVA: 0x0004742C File Offset: 0x0004642C
		public virtual IEnumerator GetEnumerator()
		{
			IEnumerator enumerator;
			lock (this.SyncRoot)
			{
				enumerator = this._tokens.Values.GetEnumerator();
			}
			return enumerator;
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06001065 RID: 4197 RVA: 0x00047474 File Offset: 0x00046474
		public bool IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001066 RID: 4198 RVA: 0x00047477 File Offset: 0x00046477
		protected void OnChanged()
		{
			if (this.Changed != null)
			{
				this.Changed(this, EventArgs.Empty);
			}
		}

		// Token: 0x06001067 RID: 4199 RVA: 0x00047494 File Offset: 0x00046494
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
						IssuedTokenCacheReference issuedTokenCacheReference = (IssuedTokenCacheReference)obj2;
						this._tokens.Remove(issuedTokenCacheReference);
					}
					this.OnChanged();
				}
			}
		}

		// Token: 0x06001068 RID: 4200 RVA: 0x00047598 File Offset: 0x00046598
		public virtual void Remove(SecurityToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			lock (this.SyncRoot)
			{
				this._tokens.Remove(new IssuedTokenCacheReference(token.AttachedReference, token.UnattachedReference));
			}
			this.OnChanged();
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06001069 RID: 4201 RVA: 0x00047608 File Offset: 0x00046608
		public virtual object SyncRoot
		{
			get
			{
				return this._tokens.SyncRoot;
			}
		}

		// Token: 0x04000971 RID: 2417
		private MRUHashtable _tokens;

		// Token: 0x04000972 RID: 2418
		private int _capacity = -1;
	}
}
