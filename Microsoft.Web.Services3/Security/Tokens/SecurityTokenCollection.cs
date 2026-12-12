using System;
using System.Collections;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x0200023B RID: 571
	public class SecurityTokenCollection : ICollection, IEnumerable
	{
		// Token: 0x17000445 RID: 1093
		public SecurityToken this[string refid]
		{
			get
			{
				if (refid == null)
				{
					throw new ArgumentNullException("refid");
				}
				if (refid.Length == 0)
				{
					throw new ArgumentOutOfRangeException("refid");
				}
				string text = refid.Trim();
				if (text.Length > 0 && text[0] == '#')
				{
					text = text.Substring(1);
				}
				return this._tokens[text] as SecurityToken;
			}
		}

		// Token: 0x060010EF RID: 4335 RVA: 0x00049FA8 File Offset: 0x00048FA8
		public int Add(SecurityToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			if (token.Id == null || token.Id.Length == 0)
			{
				throw new ArgumentException(SR.GetString("WSE2428"));
			}
			if (this._tokens.Contains(token.Id))
			{
				throw new ArgumentException(SR.GetString("WSE2427"));
			}
			if (!token.IsCurrent)
			{
				throw new ArgumentException(SR.GetString("WSE511", new object[] { token.Id }));
			}
			this._tokens.Add(token.Id, token);
			this._orderedTokens.Add(token);
			return 1;
		}

		// Token: 0x060010F0 RID: 4336 RVA: 0x0004A054 File Offset: 0x00049054
		public void AddRange(ICollection collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			IEnumerator enumerator = collection.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (!(enumerator.Current is SecurityToken))
				{
					throw new ArgumentOutOfRangeException("collection", SR.GetString("WSE2469"));
				}
			}
			enumerator.Reset();
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				this.Add(obj as SecurityToken);
			}
		}

		// Token: 0x060010F1 RID: 4337 RVA: 0x0004A0C4 File Offset: 0x000490C4
		public void Clear()
		{
			this._tokens.Clear();
			this._orderedTokens.Clear();
		}

		// Token: 0x060010F2 RID: 4338 RVA: 0x0004A0DC File Offset: 0x000490DC
		public bool Contains(SecurityToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			if (token.Id == null || token.Id.Length == 0)
			{
				throw new ArgumentException(SR.GetString("WSE2429"));
			}
			return this._tokens.Contains(token.Id);
		}

		// Token: 0x060010F3 RID: 4339 RVA: 0x0004A12D File Offset: 0x0004912D
		void ICollection.CopyTo(Array array, int index)
		{
			this._tokens.Values.CopyTo(array, index);
		}

		// Token: 0x060010F4 RID: 4340 RVA: 0x0004A141 File Offset: 0x00049141
		public void CopyTo(SecurityToken[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x060010F5 RID: 4341 RVA: 0x0004A14B File Offset: 0x0004914B
		public int Count
		{
			get
			{
				return this._tokens.Values.Count;
			}
		}

		// Token: 0x060010F6 RID: 4342 RVA: 0x0004A15D File Offset: 0x0004915D
		public IEnumerator GetEnumerator()
		{
			return this._orderedTokens.GetEnumerator();
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x060010F7 RID: 4343 RVA: 0x0004A16A File Offset: 0x0004916A
		public bool IsSynchronized
		{
			get
			{
				return this._tokens.IsSynchronized;
			}
		}

		// Token: 0x060010F8 RID: 4344 RVA: 0x0004A178 File Offset: 0x00049178
		public void Remove(SecurityToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			if (token.Id == null || token.Id.Length == 0)
			{
				throw new ArgumentException(SR.GetString("WSE2430"));
			}
			this._tokens.Remove(token.Id);
			this._orderedTokens.Remove(token);
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x060010F9 RID: 4345 RVA: 0x0004A1D5 File Offset: 0x000491D5
		public object SyncRoot
		{
			get
			{
				return this._tokens.SyncRoot;
			}
		}

		// Token: 0x060010FA RID: 4346 RVA: 0x0004A1E4 File Offset: 0x000491E4
		internal bool TryGetUniqueToken<TSecurityToken>(out TSecurityToken token) where TSecurityToken : SecurityToken
		{
			token = default(TSecurityToken);
			foreach (object obj in this)
			{
				SecurityToken securityToken = (SecurityToken)obj;
				if (typeof(TSecurityToken).IsAssignableFrom(securityToken.GetType()))
				{
					if (token != null)
					{
						return false;
					}
					token = (TSecurityToken)((object)securityToken);
				}
			}
			return token != null;
		}

		// Token: 0x0400099F RID: 2463
		private Hashtable _tokens = new Hashtable();

		// Token: 0x040009A0 RID: 2464
		private ArrayList _orderedTokens = new ArrayList();
	}
}
