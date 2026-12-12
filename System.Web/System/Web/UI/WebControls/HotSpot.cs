using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Web.UI.WebControls
{
	/// <summary>Implements the basic functionality common to all hot spot shapes.</summary>
	// Token: 0x02000431 RID: 1073
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public abstract class HotSpot : IStateManager
	{
		/// <summary>Gets or sets the access key that allows you to quickly navigate to the <see cref="T:System.Web.UI.WebControls.HotSpot" /> region.</summary>
		/// <returns>The access key for quick navigation to the <see cref="T:System.Web.UI.WebControls.HotSpot" /> region. The default value is <see cref="F:System.String.Empty" />, which indicates that this property is not set.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified access key is neither <see langword="null" />, an empty string (""), nor a single character string. </exception>
		// Token: 0x17000F0C RID: 3852
		// (get) Token: 0x060033FC RID: 13308 RVA: 0x000A9658 File Offset: 0x000A7858
		// (set) Token: 0x060033FD RID: 13309 RVA: 0x000A9685 File Offset: 0x000A7885
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("Accessibility")]
		[WebSysDescription("HotSpot_AccessKey")]
		public virtual string AccessKey
		{
			get
			{
				string text = (string)this.ViewState["AccessKey"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				if (value != null && value.Length > 1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["AccessKey"] = value;
			}
		}

		/// <summary>Gets or sets the alternate text to display for a <see cref="T:System.Web.UI.WebControls.HotSpot" /> object in an <see cref="T:System.Web.UI.WebControls.ImageMap" /> control when the image is unavailable or renders to a browser that does not support images.</summary>
		/// <returns>The text displayed in place of the <see cref="T:System.Web.UI.WebControls.HotSpot" /> when the <see cref="T:System.Web.UI.WebControls.ImageMap" /> control's image is unavailable. The default value is an empty string ("").</returns>
		// Token: 0x17000F0D RID: 3853
		// (get) Token: 0x060033FE RID: 13310 RVA: 0x000A96B0 File Offset: 0x000A78B0
		// (set) Token: 0x060033FF RID: 13311 RVA: 0x000A96DD File Offset: 0x000A78DD
		[Localizable(true)]
		[Bindable(true)]
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("HotSpot_AlternateText")]
		[NotifyParentProperty(true)]
		public virtual string AlternateText
		{
			get
			{
				object obj = this.ViewState["AlternateText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["AlternateText"] = value;
			}
		}

		/// <summary>Gets or sets the behavior of a <see cref="T:System.Web.UI.WebControls.HotSpot" /> object in an <see cref="T:System.Web.UI.WebControls.ImageMap" /> control when the <see cref="T:System.Web.UI.WebControls.HotSpot" /> is clicked.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.HotSpotMode" /> enumeration values. The default is <see langword="Default" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified type is not one of the <see cref="T:System.Web.UI.WebControls.HotSpotMode" /> enumeration values. </exception>
		// Token: 0x17000F0E RID: 3854
		// (get) Token: 0x06003400 RID: 13312 RVA: 0x000A96F0 File Offset: 0x000A78F0
		// (set) Token: 0x06003401 RID: 13313 RVA: 0x000A9719 File Offset: 0x000A7919
		[WebCategory("Behavior")]
		[DefaultValue(HotSpotMode.NotSet)]
		[WebSysDescription("HotSpot_HotSpotMode")]
		[NotifyParentProperty(true)]
		public virtual HotSpotMode HotSpotMode
		{
			get
			{
				object obj = this.ViewState["HotSpotMode"];
				if (obj != null)
				{
					return (HotSpotMode)obj;
				}
				return HotSpotMode.NotSet;
			}
			set
			{
				if (value < HotSpotMode.NotSet || value > HotSpotMode.Inactive)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["HotSpotMode"] = value;
			}
		}

		/// <summary>Gets or sets the name of the <see cref="T:System.Web.UI.WebControls.HotSpot" /> object to pass in the event data when the <see cref="T:System.Web.UI.WebControls.HotSpot" /> is clicked.</summary>
		/// <returns>The name of the <see cref="T:System.Web.UI.WebControls.HotSpot" /> object to pass in the event data when the <see cref="T:System.Web.UI.WebControls.HotSpot" /> is clicked. The default is an empty string ("").</returns>
		// Token: 0x17000F0F RID: 3855
		// (get) Token: 0x06003402 RID: 13314 RVA: 0x000A9744 File Offset: 0x000A7944
		// (set) Token: 0x06003403 RID: 13315 RVA: 0x000A9771 File Offset: 0x000A7971
		[Bindable(true)]
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("HotSpot_PostBackValue")]
		[NotifyParentProperty(true)]
		public string PostBackValue
		{
			get
			{
				object obj = this.ViewState["PostBackValue"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["PostBackValue"] = value;
			}
		}

		/// <summary>When overridden in a derived class, gets the string representation for the <see cref="T:System.Web.UI.WebControls.HotSpot" /> object's shape.</summary>
		/// <returns>A string that represents the name of the <see cref="T:System.Web.UI.WebControls.HotSpot" /> object's shape.</returns>
		// Token: 0x17000F10 RID: 3856
		// (get) Token: 0x06003404 RID: 13316
		protected internal abstract string MarkupName { get; }

		/// <summary>Gets or sets the URL to navigate to when a <see cref="T:System.Web.UI.WebControls.HotSpot" /> object is clicked.</summary>
		/// <returns>The URL to navigate to when a <see cref="T:System.Web.UI.WebControls.HotSpot" /> object is clicked. The default is an empty string ("").</returns>
		// Token: 0x17000F11 RID: 3857
		// (get) Token: 0x06003405 RID: 13317 RVA: 0x000A9784 File Offset: 0x000A7984
		// (set) Token: 0x06003406 RID: 13318 RVA: 0x000A97B1 File Offset: 0x000A79B1
		[Bindable(true)]
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("HotSpot_NavigateUrl")]
		[NotifyParentProperty(true)]
		[UrlProperty]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		public string NavigateUrl
		{
			get
			{
				object obj = this.ViewState["NavigateUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["NavigateUrl"] = value;
			}
		}

		/// <summary>Gets or sets the tab index of the <see cref="T:System.Web.UI.WebControls.HotSpot" /> region.</summary>
		/// <returns>The tab index of the <see cref="T:System.Web.UI.WebControls.HotSpot" /> region. The default is 0, which indicates that this property is not set.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified tab index is not between -32768 and 32767. </exception>
		// Token: 0x17000F12 RID: 3858
		// (get) Token: 0x06003407 RID: 13319 RVA: 0x000A97C4 File Offset: 0x000A79C4
		// (set) Token: 0x06003408 RID: 13320 RVA: 0x000A97ED File Offset: 0x000A79ED
		[DefaultValue(0)]
		[WebCategory("Accessibility")]
		[WebSysDescription("HotSpot_TabIndex")]
		public virtual short TabIndex
		{
			get
			{
				object obj = this.ViewState["TabIndex"];
				if (obj != null)
				{
					return (short)obj;
				}
				return 0;
			}
			set
			{
				this.ViewState["TabIndex"] = value;
			}
		}

		/// <summary>Gets or sets the target window or frame in which to display the Web page content linked to when a <see cref="T:System.Web.UI.WebControls.HotSpot" /> object that navigates to a URL is clicked.</summary>
		/// <returns>The target window or frame in which to load the Web page linked to when a <see cref="T:System.Web.UI.WebControls.HotSpot" /> object that navigates to a URL is clicked. The default value is an empty string (""), which refreshes the window or frame with focus.</returns>
		// Token: 0x17000F13 RID: 3859
		// (get) Token: 0x06003409 RID: 13321 RVA: 0x000A9808 File Offset: 0x000A7A08
		// (set) Token: 0x0600340A RID: 13322 RVA: 0x000A9835 File Offset: 0x000A7A35
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[TypeConverter(typeof(TargetConverter))]
		[WebSysDescription("HotSpot_Target")]
		[NotifyParentProperty(true)]
		public virtual string Target
		{
			get
			{
				object obj = this.ViewState["Target"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["Target"] = value;
			}
		}

		/// <summary>Gets a dictionary of state information that allows you to save and restore the view state of a <see cref="T:System.Web.UI.WebControls.HotSpot" /> object across multiple requests for the same page.</summary>
		/// <returns>An instance of the <see cref="T:System.Web.UI.StateBag" /> class that contains the <see cref="T:System.Web.UI.WebControls.HotSpot" /> region's view-state information.</returns>
		// Token: 0x17000F14 RID: 3860
		// (get) Token: 0x0600340B RID: 13323 RVA: 0x000A9848 File Offset: 0x000A7A48
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		protected StateBag ViewState
		{
			get
			{
				if (this._viewState == null)
				{
					this._viewState = new StateBag(false);
					if (this._isTrackingViewState)
					{
						((IStateManager)this._viewState).TrackViewState();
					}
				}
				return this._viewState;
			}
		}

		/// <summary>When overridden in a derived class, returns a string that represents the coordinates of the <see cref="T:System.Web.UI.WebControls.HotSpot" /> region.</summary>
		/// <returns>A string that represents the coordinates of the <see cref="T:System.Web.UI.WebControls.HotSpot" /> region.</returns>
		// Token: 0x0600340C RID: 13324
		public abstract string GetCoordinates();

		// Token: 0x0600340D RID: 13325 RVA: 0x000A9877 File Offset: 0x000A7A77
		internal void SetDirty()
		{
			if (this._viewState != null)
			{
				this._viewState.SetDirty(true);
			}
		}

		/// <summary>Returns the <see cref="T:System.String" /> representation of this instance of a <see cref="T:System.Web.UI.WebControls.HotSpot" /> object.</summary>
		/// <returns>A string that represents this <see cref="T:System.Web.UI.WebControls.HotSpot" /> object.</returns>
		// Token: 0x0600340E RID: 13326 RVA: 0x000A988D File Offset: 0x000A7A8D
		public override string ToString()
		{
			return base.GetType().Name;
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.HotSpot" /> object is tracking its view-state changes.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.HotSpot" /> object is tracking its view-state changes; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000F15 RID: 3861
		// (get) Token: 0x0600340F RID: 13327 RVA: 0x000A989A File Offset: 0x000A7A9A
		protected virtual bool IsTrackingViewState
		{
			get
			{
				return this._isTrackingViewState;
			}
		}

		/// <summary>Restores the <see cref="T:System.Web.UI.WebControls.HotSpot" /> object's previously saved view state to the object.</summary>
		/// <param name="savedState">An <see cref="T:System.Object" /> that represents the <see cref="T:System.Web.UI.WebControls.HotSpot" /> object to restore. </param>
		// Token: 0x06003410 RID: 13328 RVA: 0x000A98A2 File Offset: 0x000A7AA2
		protected virtual void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				this.ViewState.LoadViewState(savedState);
			}
		}

		/// <summary>Saves the changes to the <see cref="T:System.Web.UI.WebControls.HotSpot" /> object's view state since the time the page was posted back to the server.</summary>
		/// <returns>The <see cref="T:System.Object" /> that contains the changes to the <see cref="T:System.Web.UI.WebControls.HotSpot" /> object's view state. If no view state is associated with the object, this method returns <see langword="null" />.</returns>
		// Token: 0x06003411 RID: 13329 RVA: 0x000A98B3 File Offset: 0x000A7AB3
		protected virtual object SaveViewState()
		{
			if (this._viewState != null)
			{
				return this._viewState.SaveViewState();
			}
			return null;
		}

		/// <summary>Causes the <see cref="T:System.Web.UI.WebControls.HotSpot" /> object to track changes to its view state so they can be stored in the object's <see cref="T:System.Web.UI.StateBag" /> object. This object is accessible through the <see cref="P:System.Web.UI.Control.ViewState" /> property.</summary>
		// Token: 0x06003412 RID: 13330 RVA: 0x000A98CA File Offset: 0x000A7ACA
		protected virtual void TrackViewState()
		{
			this._isTrackingViewState = true;
			if (this._viewState != null)
			{
				this._viewState.TrackViewState();
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.HotSpot" /> object is tracking its view-state changes.  </summary>
		/// <returns>
		///     <see langword="true" /> if a <see cref="T:System.Web.UI.WebControls.HotSpot" /> object is tracking its view-state changes; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000F16 RID: 3862
		// (get) Token: 0x06003413 RID: 13331 RVA: 0x000A98E6 File Offset: 0x000A7AE6
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.IsTrackingViewState;
			}
		}

		/// <summary>Restores the <see cref="T:System.Web.UI.WebControls.HotSpot" /> object's previously saved view state to the object.</summary>
		/// <param name="savedState">An <see cref="T:System.Object" /> that contains the saved view state values for the <see cref="T:System.Web.UI.WebControls.HotSpot" /> object to restore. </param>
		// Token: 0x06003414 RID: 13332 RVA: 0x000A98EE File Offset: 0x000A7AEE
		void IStateManager.LoadViewState(object savedState)
		{
			this.LoadViewState(savedState);
		}

		/// <summary>Saves the changes to the <see cref="T:System.Web.UI.WebControls.HotSpot" /> object's view state since the last time the page was posted back to the server.</summary>
		/// <returns>The <see cref="T:System.Object" /> that contains the changes to the <see cref="T:System.Web.UI.WebControls.HotSpot" /> object's view state.</returns>
		// Token: 0x06003415 RID: 13333 RVA: 0x000A98F7 File Offset: 0x000A7AF7
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		/// <summary>Instructs the <see cref="T:System.Web.UI.WebControls.HotSpot" /> region to track changes to its view state.</summary>
		// Token: 0x06003416 RID: 13334 RVA: 0x000A98FF File Offset: 0x000A7AFF
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		// Token: 0x0400218B RID: 8587
		private bool _isTrackingViewState;

		// Token: 0x0400218C RID: 8588
		private StateBag _viewState;
	}
}
