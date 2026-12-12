using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Net
{
	// Token: 0x020001DF RID: 479
	internal abstract class ProxyChain : IEnumerable<Uri>, IEnumerable, IDisposable
	{
		// Token: 0x060012AE RID: 4782 RVA: 0x000633D4 File Offset: 0x000615D4
		protected ProxyChain(Uri destination)
		{
			this.m_Destination = destination;
		}

		// Token: 0x060012AF RID: 4783 RVA: 0x000633F0 File Offset: 0x000615F0
		public IEnumerator<Uri> GetEnumerator()
		{
			ProxyChain.ProxyEnumerator proxyEnumerator = new ProxyChain.ProxyEnumerator(this);
			if (this.m_MainEnumerator == null)
			{
				this.m_MainEnumerator = proxyEnumerator;
			}
			return proxyEnumerator;
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x00063414 File Offset: 0x00061614
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060012B1 RID: 4785 RVA: 0x0006341C File Offset: 0x0006161C
		public virtual void Dispose()
		{
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x060012B2 RID: 4786 RVA: 0x00063420 File Offset: 0x00061620
		internal IEnumerator<Uri> Enumerator
		{
			get
			{
				if (this.m_MainEnumerator != null)
				{
					return this.m_MainEnumerator;
				}
				return this.GetEnumerator();
			}
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x060012B3 RID: 4787 RVA: 0x00063444 File Offset: 0x00061644
		internal Uri Destination
		{
			get
			{
				return this.m_Destination;
			}
		}

		// Token: 0x060012B4 RID: 4788 RVA: 0x0006344C File Offset: 0x0006164C
		internal virtual void Abort()
		{
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x0006344E File Offset: 0x0006164E
		internal bool HttpAbort(HttpWebRequest request, WebException webException)
		{
			this.Abort();
			return true;
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x060012B6 RID: 4790 RVA: 0x00063457 File Offset: 0x00061657
		internal HttpAbortDelegate HttpAbortDelegate
		{
			get
			{
				if (this.m_HttpAbortDelegate == null)
				{
					this.m_HttpAbortDelegate = new HttpAbortDelegate(this.HttpAbort);
				}
				return this.m_HttpAbortDelegate;
			}
		}

		// Token: 0x060012B7 RID: 4791
		protected abstract bool GetNextProxy(out Uri proxy);

		// Token: 0x04001500 RID: 5376
		private List<Uri> m_Cache = new List<Uri>();

		// Token: 0x04001501 RID: 5377
		private bool m_CacheComplete;

		// Token: 0x04001502 RID: 5378
		private ProxyChain.ProxyEnumerator m_MainEnumerator;

		// Token: 0x04001503 RID: 5379
		private Uri m_Destination;

		// Token: 0x04001504 RID: 5380
		private HttpAbortDelegate m_HttpAbortDelegate;

		// Token: 0x02000753 RID: 1875
		private class ProxyEnumerator : IEnumerator<Uri>, IDisposable, IEnumerator
		{
			// Token: 0x060041D5 RID: 16853 RVA: 0x00111591 File Offset: 0x0010F791
			internal ProxyEnumerator(ProxyChain chain)
			{
				this.m_Chain = chain;
			}

			// Token: 0x17000F0D RID: 3853
			// (get) Token: 0x060041D6 RID: 16854 RVA: 0x001115A7 File Offset: 0x0010F7A7
			public Uri Current
			{
				get
				{
					if (this.m_Finished || this.m_CurrentIndex < 0)
					{
						throw new InvalidOperationException(SR.GetString("InvalidOperation_EnumOpCantHappen"));
					}
					return this.m_Chain.m_Cache[this.m_CurrentIndex];
				}
			}

			// Token: 0x17000F0E RID: 3854
			// (get) Token: 0x060041D7 RID: 16855 RVA: 0x001115E0 File Offset: 0x0010F7E0
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x060041D8 RID: 16856 RVA: 0x001115E8 File Offset: 0x0010F7E8
			public bool MoveNext()
			{
				if (this.m_Finished)
				{
					return false;
				}
				checked
				{
					this.m_CurrentIndex++;
					if (this.m_Chain.m_Cache.Count > this.m_CurrentIndex)
					{
						return true;
					}
					if (this.m_Chain.m_CacheComplete)
					{
						this.m_Finished = true;
						return false;
					}
					List<Uri> cache = this.m_Chain.m_Cache;
					bool flag2;
					lock (cache)
					{
						if (this.m_Chain.m_Cache.Count > this.m_CurrentIndex)
						{
							flag2 = true;
						}
						else if (this.m_Chain.m_CacheComplete)
						{
							this.m_Finished = true;
							flag2 = false;
						}
						else
						{
							Uri uri;
							while (this.m_Chain.GetNextProxy(out uri))
							{
								if (uri == null)
								{
									if (this.m_TriedDirect)
									{
										continue;
									}
									this.m_TriedDirect = true;
								}
								this.m_Chain.m_Cache.Add(uri);
								return true;
							}
							this.m_Finished = true;
							this.m_Chain.m_CacheComplete = true;
							flag2 = false;
						}
					}
					return flag2;
				}
			}

			// Token: 0x060041D9 RID: 16857 RVA: 0x001116F8 File Offset: 0x0010F8F8
			public void Reset()
			{
				this.m_Finished = false;
				this.m_CurrentIndex = -1;
			}

			// Token: 0x060041DA RID: 16858 RVA: 0x00111708 File Offset: 0x0010F908
			public void Dispose()
			{
			}

			// Token: 0x040031F0 RID: 12784
			private ProxyChain m_Chain;

			// Token: 0x040031F1 RID: 12785
			private bool m_Finished;

			// Token: 0x040031F2 RID: 12786
			private int m_CurrentIndex = -1;

			// Token: 0x040031F3 RID: 12787
			private bool m_TriedDirect;
		}
	}
}
