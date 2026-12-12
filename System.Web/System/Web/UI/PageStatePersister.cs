using System;

namespace System.Web.UI
{
	/// <summary>Provides the base functionality for ASP.NET view state persistence mechanisms.</summary>
	// Token: 0x020002DD RID: 733
	public abstract class PageStatePersister
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.PageStatePersister" /> class.</summary>
		/// <param name="page">The <see cref="T:System.Web.UI.Page" /> that the view state persistence mechanism is created for.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="page" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06002226 RID: 8742 RVA: 0x0006FC42 File Offset: 0x0006DE42
		protected PageStatePersister(Page page)
		{
			if (page == null)
			{
				throw new ArgumentNullException("page", SR.GetString("PageStatePersister_PageCannotBeNull"));
			}
			this._page = page;
		}

		/// <summary>Gets or sets an object that represents the data that controls contained by the current <see cref="T:System.Web.UI.Page" /> object use to persist across HTTP requests to the Web server. </summary>
		/// <returns>An object that contains view state data.</returns>
		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x06002227 RID: 8743 RVA: 0x0006FC69 File Offset: 0x0006DE69
		// (set) Token: 0x06002228 RID: 8744 RVA: 0x0006FC71 File Offset: 0x0006DE71
		public object ControlState
		{
			get
			{
				return this._controlState;
			}
			set
			{
				this._controlState = value;
			}
		}

		/// <summary>Gets an <see cref="T:System.Web.UI.IStateFormatter" /> object that is used to serialize and deserialize the state information contained in the <see cref="P:System.Web.UI.PageStatePersister.ViewState" /> and <see cref="P:System.Web.UI.PageStatePersister.ControlState" /> properties during calls to the <see cref="M:System.Web.UI.PageStatePersister.Save" /> and <see cref="M:System.Web.UI.PageStatePersister.Load" /> methods.</summary>
		/// <returns>An instance of <see cref="T:System.Web.UI.IStateFormatter" /> that is used to serialize and deserialize object state.</returns>
		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x06002229 RID: 8745 RVA: 0x0006FC7A File Offset: 0x0006DE7A
		protected IStateFormatter StateFormatter
		{
			get
			{
				return this.StateFormatter2;
			}
		}

		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x0600222A RID: 8746 RVA: 0x0006FC82 File Offset: 0x0006DE82
		internal IStateFormatter2 StateFormatter2
		{
			get
			{
				if (this._stateFormatter == null)
				{
					this._stateFormatter = this.Page.CreateStateFormatter();
				}
				return this._stateFormatter;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.UI.Page" /> object that the view state persistence mechanism is created for.</summary>
		/// <returns>The <see cref="T:System.Web.UI.Page" /> that the <see cref="T:System.Web.UI.PageStatePersister" /> is associated with.</returns>
		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x0600222B RID: 8747 RVA: 0x0006FCA3 File Offset: 0x0006DEA3
		// (set) Token: 0x0600222C RID: 8748 RVA: 0x0006FCAB File Offset: 0x0006DEAB
		protected Page Page
		{
			get
			{
				return this._page;
			}
			set
			{
				this._page = value;
			}
		}

		/// <summary>Gets or sets an object that represents the data that controls contained by the current <see cref="T:System.Web.UI.Page" /> object use to persist across HTTP requests to the Web server. </summary>
		/// <returns>An object that contains view state data.</returns>
		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x0600222D RID: 8749 RVA: 0x0006FCB4 File Offset: 0x0006DEB4
		// (set) Token: 0x0600222E RID: 8750 RVA: 0x0006FCBC File Offset: 0x0006DEBC
		public object ViewState
		{
			get
			{
				return this._viewState;
			}
			set
			{
				this._viewState = value;
			}
		}

		/// <summary>Overridden by derived classes to deserialize and load persisted state information when a <see cref="T:System.Web.UI.Page" /> object initializes its control hierarchy.</summary>
		// Token: 0x0600222F RID: 8751
		public abstract void Load();

		/// <summary>Overridden by derived classes to serialize persisted state information when a <see cref="T:System.Web.UI.Page" /> object is unloaded from memory.</summary>
		// Token: 0x06002230 RID: 8752
		public abstract void Save();

		// Token: 0x04001C28 RID: 7208
		private Page _page;

		// Token: 0x04001C29 RID: 7209
		private object _viewState;

		// Token: 0x04001C2A RID: 7210
		private object _controlState;

		// Token: 0x04001C2B RID: 7211
		private IStateFormatter2 _stateFormatter;
	}
}
