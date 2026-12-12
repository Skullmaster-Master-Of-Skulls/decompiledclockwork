using System;
using System.ComponentModel;
using System.Web.Caching;

namespace System.Web.UI
{
	// Token: 0x02000275 RID: 629
	internal class DataSourceCache : IStateManager
	{
		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x06001DD9 RID: 7641 RVA: 0x0006094C File Offset: 0x0005EB4C
		// (set) Token: 0x06001DDA RID: 7642 RVA: 0x00060975 File Offset: 0x0005EB75
		public virtual int Duration
		{
			get
			{
				object obj = this.ViewState["Duration"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 0;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value", SR.GetString("DataSourceCache_InvalidDuration"));
				}
				this.ViewState["Duration"] = value;
			}
		}

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x06001DDB RID: 7643 RVA: 0x000609A8 File Offset: 0x0005EBA8
		// (set) Token: 0x06001DDC RID: 7644 RVA: 0x000609D1 File Offset: 0x0005EBD1
		public virtual bool Enabled
		{
			get
			{
				object obj = this.ViewState["Enabled"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["Enabled"] = value;
			}
		}

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x06001DDD RID: 7645 RVA: 0x000609EC File Offset: 0x0005EBEC
		// (set) Token: 0x06001DDE RID: 7646 RVA: 0x00060A15 File Offset: 0x0005EC15
		public virtual DataSourceCacheExpiry ExpirationPolicy
		{
			get
			{
				object obj = this.ViewState["ExpirationPolicy"];
				if (obj != null)
				{
					return (DataSourceCacheExpiry)obj;
				}
				return DataSourceCacheExpiry.Absolute;
			}
			set
			{
				if (value < DataSourceCacheExpiry.Absolute || value > DataSourceCacheExpiry.Sliding)
				{
					throw new ArgumentOutOfRangeException(SR.GetString("DataSourceCache_InvalidExpiryPolicy"));
				}
				this.ViewState["ExpirationPolicy"] = value;
			}
		}

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x06001DDF RID: 7647 RVA: 0x00060A48 File Offset: 0x0005EC48
		// (set) Token: 0x06001DE0 RID: 7648 RVA: 0x00060A75 File Offset: 0x0005EC75
		[DefaultValue("")]
		[NotifyParentProperty(true)]
		[WebSysDescription("DataSourceCache_KeyDependency")]
		public virtual string KeyDependency
		{
			get
			{
				object obj = this.ViewState["KeyDependency"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["KeyDependency"] = value;
			}
		}

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x06001DE1 RID: 7649 RVA: 0x00060A88 File Offset: 0x0005EC88
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		protected StateBag ViewState
		{
			get
			{
				if (this._viewState == null)
				{
					this._viewState = new StateBag();
					if (this._tracking)
					{
						this._viewState.TrackViewState();
					}
				}
				return this._viewState;
			}
		}

		// Token: 0x06001DE2 RID: 7650 RVA: 0x00060AB6 File Offset: 0x0005ECB6
		public void Invalidate(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			if (!this.Enabled)
			{
				throw new InvalidOperationException(SR.GetString("DataSourceCache_CacheMustBeEnabled"));
			}
			HttpRuntime.Cache.InternalCache.Remove(key);
		}

		// Token: 0x06001DE3 RID: 7651 RVA: 0x00060AF4 File Offset: 0x0005ECF4
		public object LoadDataFromCache(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			if (!this.Enabled)
			{
				throw new InvalidOperationException(SR.GetString("DataSourceCache_CacheMustBeEnabled"));
			}
			return HttpRuntime.Cache.InternalCache.Get(key);
		}

		// Token: 0x06001DE4 RID: 7652 RVA: 0x00060B31 File Offset: 0x0005ED31
		protected virtual void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				((IStateManager)this.ViewState).LoadViewState(savedState);
			}
		}

		// Token: 0x06001DE5 RID: 7653 RVA: 0x00060B42 File Offset: 0x0005ED42
		public void SaveDataToCache(string key, object data)
		{
			this.SaveDataToCache(key, data, null);
		}

		// Token: 0x06001DE6 RID: 7654 RVA: 0x00060B4D File Offset: 0x0005ED4D
		public void SaveDataToCache(string key, object data, CacheDependency dependency)
		{
			this.SaveDataToCacheInternal(key, data, dependency);
		}

		// Token: 0x06001DE7 RID: 7655 RVA: 0x00060B58 File Offset: 0x0005ED58
		protected virtual void SaveDataToCacheInternal(string key, object data, CacheDependency dependency)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			if (!this.Enabled)
			{
				throw new InvalidOperationException(SR.GetString("DataSourceCache_CacheMustBeEnabled"));
			}
			DateTime dateTime = Cache.NoAbsoluteExpiration;
			TimeSpan timeSpan = Cache.NoSlidingExpiration;
			DataSourceCacheExpiry expirationPolicy = this.ExpirationPolicy;
			if (expirationPolicy != DataSourceCacheExpiry.Absolute)
			{
				if (expirationPolicy == DataSourceCacheExpiry.Sliding)
				{
					timeSpan = TimeSpan.FromSeconds((double)this.Duration);
				}
			}
			else
			{
				dateTime = DateTime.UtcNow.AddSeconds((double)((this.Duration == 0) ? int.MaxValue : this.Duration));
			}
			AggregateCacheDependency aggregateCacheDependency = new AggregateCacheDependency();
			if (this.KeyDependency.Length > 0)
			{
				string[] array = new string[] { this.KeyDependency };
				aggregateCacheDependency.Add(new CacheDependency[]
				{
					new CacheDependency(null, array)
				});
			}
			if (dependency != null)
			{
				aggregateCacheDependency.Add(new CacheDependency[] { dependency });
			}
			HttpRuntime.Cache.InternalCache.Insert(key, data, new CacheInsertOptions
			{
				Dependencies = aggregateCacheDependency,
				AbsoluteExpiration = dateTime,
				SlidingExpiration = timeSpan
			});
		}

		// Token: 0x06001DE8 RID: 7656 RVA: 0x00060C5D File Offset: 0x0005EE5D
		protected virtual object SaveViewState()
		{
			if (this._viewState == null)
			{
				return null;
			}
			return ((IStateManager)this._viewState).SaveViewState();
		}

		// Token: 0x06001DE9 RID: 7657 RVA: 0x00060C74 File Offset: 0x0005EE74
		protected void TrackViewState()
		{
			this._tracking = true;
			if (this._viewState != null)
			{
				this._viewState.TrackViewState();
			}
		}

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x06001DEA RID: 7658 RVA: 0x00060C90 File Offset: 0x0005EE90
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this._tracking;
			}
		}

		// Token: 0x06001DEB RID: 7659 RVA: 0x00060C98 File Offset: 0x0005EE98
		void IStateManager.LoadViewState(object savedState)
		{
			this.LoadViewState(savedState);
		}

		// Token: 0x06001DEC RID: 7660 RVA: 0x00060CA1 File Offset: 0x0005EEA1
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		// Token: 0x06001DED RID: 7661 RVA: 0x00060CA9 File Offset: 0x0005EEA9
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		// Token: 0x0400196B RID: 6507
		public const int Infinite = 0;

		// Token: 0x0400196C RID: 6508
		private bool _tracking;

		// Token: 0x0400196D RID: 6509
		private StateBag _viewState;
	}
}
