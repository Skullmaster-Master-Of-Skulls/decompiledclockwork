using System;
using System.Web.Caching;
using System.Web.Util;

namespace System.Web.UI
{
	/// <summary>Provides programmatic access to an ASP.NET user control's output cache settings.</summary>
	// Token: 0x02000261 RID: 609
	public sealed class ControlCachePolicy
	{
		// Token: 0x06001D0B RID: 7435 RVA: 0x000030B5 File Offset: 0x000012B5
		internal ControlCachePolicy()
		{
		}

		// Token: 0x06001D0C RID: 7436 RVA: 0x0005E8A4 File Offset: 0x0005CAA4
		internal ControlCachePolicy(BasePartialCachingControl pcc)
		{
			this._pcc = pcc;
		}

		// Token: 0x06001D0D RID: 7437 RVA: 0x0005E8B3 File Offset: 0x0005CAB3
		internal static ControlCachePolicy GetCachePolicyStub()
		{
			return ControlCachePolicy._cachePolicyStub;
		}

		// Token: 0x06001D0E RID: 7438 RVA: 0x0005E8BA File Offset: 0x0005CABA
		private void CheckValidCallingContext()
		{
			if (this._pcc == null)
			{
				throw new HttpException(SR.GetString("UC_not_cached"));
			}
			if (this._pcc.ControlState >= ControlState.PreRendered)
			{
				throw new HttpException(SR.GetString("UCCachePolicy_unavailable"));
			}
		}

		/// <summary>Gets a value indicating whether the user control supports caching.</summary>
		/// <returns>
		///     <see langword="true" /> if the user control supports caching; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06001D0F RID: 7439 RVA: 0x0005E8F2 File Offset: 0x0005CAF2
		public bool SupportsCaching
		{
			get
			{
				return this._pcc != null;
			}
		}

		/// <summary>Gets or sets a value indicating whether fragment caching is enabled for the user control.</summary>
		/// <returns>
		///     <see langword="true" /> if the user control's output is cached; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.Web.HttpException">The user control is not associated with a <see cref="T:System.Web.UI.BasePartialCachingControl" /> and is not cacheable.- or -The <see cref="P:System.Web.UI.ControlCachePolicy.Cached" /> property is set outside of the initialization and rendering stages of the control.</exception>
		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06001D10 RID: 7440 RVA: 0x0005E8FD File Offset: 0x0005CAFD
		// (set) Token: 0x06001D11 RID: 7441 RVA: 0x0005E913 File Offset: 0x0005CB13
		public bool Cached
		{
			get
			{
				this.CheckValidCallingContext();
				return !this._pcc._cachingDisabled;
			}
			set
			{
				this.CheckValidCallingContext();
				this._pcc._cachingDisabled = !value;
			}
		}

		/// <summary>Gets or sets the amount of time that cached items are to remain in the output cache.</summary>
		/// <returns>A <see cref="T:System.TimeSpan" /> that represents the amount of time a user control is to remain in the output cache. The default is <see cref="F:System.TimeSpan.Zero" />.</returns>
		/// <exception cref="T:System.Web.HttpException">The user control is not associated with a <see cref="T:System.Web.UI.BasePartialCachingControl" /> and is not cacheable.- or -The <see cref="P:System.Web.UI.ControlCachePolicy.Duration" /> property is set outside of the initialization and rendering stages of the control.</exception>
		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x06001D12 RID: 7442 RVA: 0x0005E92A File Offset: 0x0005CB2A
		// (set) Token: 0x06001D13 RID: 7443 RVA: 0x0005E93D File Offset: 0x0005CB3D
		public TimeSpan Duration
		{
			get
			{
				this.CheckValidCallingContext();
				return this._pcc.Duration;
			}
			set
			{
				this.CheckValidCallingContext();
				this._pcc.Duration = value;
			}
		}

		/// <summary>Gets or sets a list of <see langword="GET" /> or <see langword="POST" /> parameter names to vary the cached output by. </summary>
		/// <returns>A semicolon-separated list of strings used to vary the output cache. </returns>
		/// <exception cref="T:System.Web.HttpException">The user control is not associated with a <see cref="T:System.Web.UI.BasePartialCachingControl" /> and is not cacheable.</exception>
		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x06001D14 RID: 7444 RVA: 0x0005E951 File Offset: 0x0005CB51
		public HttpCacheVaryByParams VaryByParams
		{
			get
			{
				this.CheckValidCallingContext();
				return this._pcc.VaryByParams;
			}
		}

		/// <summary>Gets or sets a list of control identifiers to vary the cached output by.</summary>
		/// <returns>A semicolon-separated list of strings used to vary a user control's output cache. These strings represent the <see cref="P:System.Web.UI.Control.ID" /> property values of ASP.NET server controls declared in the user control.</returns>
		/// <exception cref="T:System.Web.HttpException">The user control is not associated with a <see cref="T:System.Web.UI.BasePartialCachingControl" /> and is not cacheable.- or -The <see cref="P:System.Web.UI.ControlCachePolicy.VaryByControl" /> property is set outside of the initialization and rendering stages of the control.</exception>
		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x06001D15 RID: 7445 RVA: 0x0005E964 File Offset: 0x0005CB64
		// (set) Token: 0x06001D16 RID: 7446 RVA: 0x0005E977 File Offset: 0x0005CB77
		public string VaryByControl
		{
			get
			{
				this.CheckValidCallingContext();
				return this._pcc.VaryByControl;
			}
			set
			{
				this.CheckValidCallingContext();
				this._pcc.VaryByControl = value;
			}
		}

		/// <summary>Gets or sets an instance of the <see cref="T:System.Web.Caching.CacheDependency" /> class associated with the cached user control output.</summary>
		/// <returns>The <see cref="T:System.Web.Caching.CacheDependency" /> associated with the control. The default is <see langword="null" />.</returns>
		/// <exception cref="T:System.Web.HttpException">The user control is not associated with a <see cref="T:System.Web.UI.BasePartialCachingControl" /> and is not cacheable.- or -The <see cref="P:System.Web.UI.ControlCachePolicy.Dependency" /> property is set outside of the initialization and rendering stages of the control.</exception>
		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x06001D17 RID: 7447 RVA: 0x0005E98B File Offset: 0x0005CB8B
		// (set) Token: 0x06001D18 RID: 7448 RVA: 0x0005E99E File Offset: 0x0005CB9E
		public CacheDependency Dependency
		{
			get
			{
				this.CheckValidCallingContext();
				return this._pcc.Dependency;
			}
			set
			{
				this.CheckValidCallingContext();
				this._pcc.Dependency = value;
			}
		}

		/// <summary>Sets a list of custom strings that the output cache will use to vary the user control.</summary>
		/// <param name="varyByCustom">The list of custom strings.</param>
		/// <exception cref="T:System.Web.HttpException">The user control is not associated with a <see cref="T:System.Web.UI.BasePartialCachingControl" /> and is not cacheable.</exception>
		// Token: 0x06001D19 RID: 7449 RVA: 0x0005E9B2 File Offset: 0x0005CBB2
		public void SetVaryByCustom(string varyByCustom)
		{
			this.CheckValidCallingContext();
			this._pcc._varyByCustom = varyByCustom;
		}

		/// <summary>Instructs the <see cref="T:System.Web.UI.BasePartialCachingControl" /> control that wraps the user control to set the user control's cache entry to use sliding or absolute expiration. </summary>
		/// <param name="useSlidingExpiration">
		///       <see langword="true" /> to use sliding cache expiration instead of absolute expiration; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.Web.HttpException">The user control is not associated with a <see cref="T:System.Web.UI.BasePartialCachingControl" /> and is not cacheable.</exception>
		// Token: 0x06001D1A RID: 7450 RVA: 0x0005E9C6 File Offset: 0x0005CBC6
		public void SetSlidingExpiration(bool useSlidingExpiration)
		{
			this.CheckValidCallingContext();
			this._pcc._useSlidingExpiration = useSlidingExpiration;
		}

		/// <summary>Instructs the <see cref="T:System.Web.UI.BasePartialCachingControl" /> control that wraps the user control to expire the cache entry at the specified date and time.</summary>
		/// <param name="expirationTime">A <see cref="T:System.DateTime" /> after which the cached entry expires.</param>
		/// <exception cref="T:System.Web.HttpException">The user control is not associated with a <see cref="T:System.Web.UI.BasePartialCachingControl" /> and is not cacheable.</exception>
		// Token: 0x06001D1B RID: 7451 RVA: 0x0005E9DA File Offset: 0x0005CBDA
		public void SetExpires(DateTime expirationTime)
		{
			this.CheckValidCallingContext();
			this._pcc._utcExpirationTime = DateTimeUtil.ConvertToUniversalTime(expirationTime);
		}

		/// <summary>Gets or sets the name of the output-cache provider that is associated with a control instance.</summary>
		/// <returns>The name of the provider.</returns>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">The provider name was not found.</exception>
		/// <exception cref="T:System.Web.HttpException">An attempt was made to set the <see cref="P:System.Web.UI.ControlCachePolicy.ProviderName" /> property during or after the <see cref="E:System.Web.UI.Control.PreRender" /> event.</exception>
		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x06001D1C RID: 7452 RVA: 0x0005E9F3 File Offset: 0x0005CBF3
		// (set) Token: 0x06001D1D RID: 7453 RVA: 0x0005EA19 File Offset: 0x0005CC19
		public string ProviderName
		{
			get
			{
				this.CheckValidCallingContext();
				if (this._pcc._provider == null)
				{
					return "AspNetInternalProvider";
				}
				return this._pcc._provider;
			}
			set
			{
				this.CheckValidCallingContext();
				if (value == "AspNetInternalProvider")
				{
					value = null;
				}
				OutputCache.ThrowIfProviderNotFound(value);
				this._pcc._provider = value;
			}
		}

		// Token: 0x04001939 RID: 6457
		private static ControlCachePolicy _cachePolicyStub = new ControlCachePolicy();

		// Token: 0x0400193A RID: 6458
		private BasePartialCachingControl _pcc;
	}
}
