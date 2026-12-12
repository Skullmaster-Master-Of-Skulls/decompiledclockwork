using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Web.Util;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Provides an interactive user interface (UI) element that enables users to perform actions on a Web Parts page.</summary>
	// Token: 0x020005B2 RID: 1458
	[TypeConverter(typeof(EmptyStringExpandableObjectConverter))]
	public class WebPartVerb : IStateManager
	{
		// Token: 0x060049B7 RID: 18871 RVA: 0x000F4C1F File Offset: 0x000F2E1F
		internal WebPartVerb()
		{
		}

		// Token: 0x060049B8 RID: 18872 RVA: 0x000F4C2E File Offset: 0x000F2E2E
		private WebPartVerb(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("id");
			}
			this._id = id;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> class and associates a server-side click event handler with the instance.</summary>
		/// <param name="id">A <see cref="T:System.String" /> that is the unique identifier for a verb.</param>
		/// <param name="serverClickHandler">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartEventHandler" /> that handles click events on the server.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="serverClickHandler" /> parameter is <see langword="null" />.</exception>
		// Token: 0x060049B9 RID: 18873 RVA: 0x000F4C57 File Offset: 0x000F2E57
		public WebPartVerb(string id, WebPartEventHandler serverClickHandler)
			: this(id)
		{
			if (serverClickHandler == null)
			{
				throw new ArgumentNullException("serverClickHandler");
			}
			this._serverClickHandler = serverClickHandler;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> class and associates a client-side click event handler with the instance.</summary>
		/// <param name="id">A <see cref="T:System.String" /> that is the unique identifier for a verb.</param>
		/// <param name="clientClickHandler">A <see cref="T:System.String" /> that refers to the client-side handler for click events.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="clientClickHandler" /> parameter is <see langword="null" />.</exception>
		// Token: 0x060049BA RID: 18874 RVA: 0x000F4C75 File Offset: 0x000F2E75
		public WebPartVerb(string id, string clientClickHandler)
			: this(id)
		{
			if (string.IsNullOrEmpty(clientClickHandler))
			{
				throw new ArgumentNullException("clientClickHandler");
			}
			this._clientClickHandler = clientClickHandler;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> class and associates both client and server-side click event handlers with the instance.</summary>
		/// <param name="id">A <see cref="T:System.String" /> that is the unique identifier for a verb.</param>
		/// <param name="serverClickHandler">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartEventHandler" /> that handles click events on the server.</param>
		/// <param name="clientClickHandler">A <see cref="T:System.String" /> that refers to the client-side handler for click events.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="clientClickHandler" /> parameter is <see langword="null" />.- or -The <paramref name="serverClickHandler" /> parameter is <see langword="null" />.</exception>
		// Token: 0x060049BB RID: 18875 RVA: 0x000F4C98 File Offset: 0x000F2E98
		public WebPartVerb(string id, WebPartEventHandler serverClickHandler, string clientClickHandler)
			: this(id)
		{
			if (serverClickHandler == null)
			{
				throw new ArgumentNullException("serverClickHandler");
			}
			if (string.IsNullOrEmpty(clientClickHandler))
			{
				throw new ArgumentNullException("clientClickHandler");
			}
			this._serverClickHandler = serverClickHandler;
			this._clientClickHandler = clientClickHandler;
		}

		/// <summary>Gets or sets a value indicating that some state associated with a custom verb is currently active or selected.</summary>
		/// <returns>
		///     <see langword="true" /> if a state associated with a custom verb is currently active; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170015A1 RID: 5537
		// (get) Token: 0x060049BC RID: 18876 RVA: 0x000F4CD0 File Offset: 0x000F2ED0
		// (set) Token: 0x060049BD RID: 18877 RVA: 0x000F4CF9 File Offset: 0x000F2EF9
		[DefaultValue(false)]
		[NotifyParentProperty(true)]
		[Themeable(false)]
		[WebSysDescription("WebPartVerb_Checked")]
		public virtual bool Checked
		{
			get
			{
				object obj = this.ViewState["Checked"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["Checked"] = value;
			}
		}

		/// <summary>Gets the string containing the method name of the client-side event handler defined in the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> constructor.</summary>
		/// <returns>A string that contains the name of the method that handles client-side click events. The default is an empty string ("").</returns>
		// Token: 0x170015A2 RID: 5538
		// (get) Token: 0x060049BE RID: 18878 RVA: 0x000F4D11 File Offset: 0x000F2F11
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string ClientClickHandler
		{
			get
			{
				if (this._clientClickHandler != null)
				{
					return this._clientClickHandler;
				}
				return string.Empty;
			}
		}

		/// <summary>Gets or sets a short description of the verb.</summary>
		/// <returns>A string containing a description of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" />. </returns>
		// Token: 0x170015A3 RID: 5539
		// (get) Token: 0x060049BF RID: 18879 RVA: 0x000F4D28 File Offset: 0x000F2F28
		// (set) Token: 0x060049C0 RID: 18880 RVA: 0x000EA50A File Offset: 0x000E870A
		[Localizable(true)]
		[NotifyParentProperty(true)]
		[WebSysDefaultValue("")]
		[WebSysDescription("WebPartVerb_Description")]
		public virtual string Description
		{
			get
			{
				object obj = this.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["Description"] = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether a verb is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if the verb is enabled; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x170015A4 RID: 5540
		// (get) Token: 0x060049C1 RID: 18881 RVA: 0x000F4D58 File Offset: 0x000F2F58
		// (set) Token: 0x060049C2 RID: 18882 RVA: 0x000F4D81 File Offset: 0x000F2F81
		[DefaultValue(true)]
		[NotifyParentProperty(true)]
		[Themeable(false)]
		[WebSysDescription("WebPartVerb_Enabled")]
		public virtual bool Enabled
		{
			get
			{
				object obj = this.ViewState["Enabled"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["Enabled"] = value;
			}
		}

		// Token: 0x170015A5 RID: 5541
		// (get) Token: 0x060049C3 RID: 18883 RVA: 0x000F4D99 File Offset: 0x000F2F99
		// (set) Token: 0x060049C4 RID: 18884 RVA: 0x000F4DAF File Offset: 0x000F2FAF
		internal string EventArgument
		{
			get
			{
				if (this._eventArgument == null)
				{
					return string.Empty;
				}
				return this._eventArgument;
			}
			set
			{
				this._eventArgument = value;
			}
		}

		/// <summary>Gets a string containing a unique ID for a verb.</summary>
		/// <returns>A string containing the ID for a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" />.</returns>
		// Token: 0x170015A6 RID: 5542
		// (get) Token: 0x060049C5 RID: 18885 RVA: 0x000F4DB8 File Offset: 0x000F2FB8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string ID
		{
			get
			{
				if (this._id == null)
				{
					return string.Empty;
				}
				return this._id;
			}
		}

		/// <summary>Gets or sets a string containing a URL to an image that represents a verb in the user interface (UI).</summary>
		/// <returns>A string that contains the URL to an image. The default is an empty string ("").</returns>
		// Token: 0x170015A7 RID: 5543
		// (get) Token: 0x060049C6 RID: 18886 RVA: 0x000F4DD0 File Offset: 0x000F2FD0
		// (set) Token: 0x060049C7 RID: 18887 RVA: 0x000F4DFD File Offset: 0x000F2FFD
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[NotifyParentProperty(true)]
		[UrlProperty]
		[WebSysDescription("WebPartVerb_ImageUrl")]
		public virtual string ImageUrl
		{
			get
			{
				object obj = this.ViewState["ImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ImageUrl"] = value;
			}
		}

		/// <summary>Gets a value that indicates whether view state is currently being tracked for a verb.</summary>
		/// <returns>
		///     <see langword="true" /> if view state is being tracked; otherwise, <see langword="false" />.</returns>
		// Token: 0x170015A8 RID: 5544
		// (get) Token: 0x060049C8 RID: 18888 RVA: 0x000F4E10 File Offset: 0x000F3010
		protected virtual bool IsTrackingViewState
		{
			get
			{
				return this._isTrackingViewState;
			}
		}

		/// <summary>Gets a reference to the method that handles server-side click events for the verb.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartEventHandler" /> that handles server-side click events.</returns>
		// Token: 0x170015A9 RID: 5545
		// (get) Token: 0x060049C9 RID: 18889 RVA: 0x000F4E18 File Offset: 0x000F3018
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public WebPartEventHandler ServerClickHandler
		{
			get
			{
				return this._serverClickHandler;
			}
		}

		/// <summary>Gets or sets the text label for a verb that is displayed in the user interface (UI).</summary>
		/// <returns>A string containing the text label for a verb. The default is an empty string ("").</returns>
		// Token: 0x170015AA RID: 5546
		// (get) Token: 0x060049CA RID: 18890 RVA: 0x000F4E20 File Offset: 0x000F3020
		// (set) Token: 0x060049CB RID: 18891 RVA: 0x000EA552 File Offset: 0x000E8752
		[Localizable(true)]
		[NotifyParentProperty(true)]
		[WebSysDefaultValue("")]
		[WebSysDescription("WebPartVerb_Text")]
		public virtual string Text
		{
			get
			{
				object obj = this.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["Text"] = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether a verb is visible to users.</summary>
		/// <returns>
		///     <see langword="true" /> if the verb is visible; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x170015AB RID: 5547
		// (get) Token: 0x060049CC RID: 18892 RVA: 0x000F4E4D File Offset: 0x000F304D
		// (set) Token: 0x060049CD RID: 18893 RVA: 0x000F4E55 File Offset: 0x000F3055
		[DefaultValue(true)]
		[NotifyParentProperty(true)]
		[Themeable(false)]
		[WebSysDescription("WebPartVerb_Visible")]
		public virtual bool Visible
		{
			get
			{
				return this._visible;
			}
			set
			{
				this._visible = value;
				this.ViewState["Visible"] = value;
			}
		}

		/// <summary>Gets a dictionary of state information that allows you to save and restore the view state of a server control across multiple requests for the same page.</summary>
		/// <returns>An instance of <see cref="T:System.Web.UI.StateBag" /> that contains the server control's view-state information.</returns>
		// Token: 0x170015AC RID: 5548
		// (get) Token: 0x060049CE RID: 18894 RVA: 0x000F4E74 File Offset: 0x000F3074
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

		// Token: 0x060049CF RID: 18895 RVA: 0x000F4EA4 File Offset: 0x000F30A4
		internal string GetEventArgument(string webPartID)
		{
			if (string.IsNullOrEmpty(this._eventArgumentPrefix))
			{
				return string.Empty;
			}
			if (this._id == null)
			{
				return this._eventArgumentPrefix + webPartID;
			}
			return this._eventArgumentPrefix + this._id + ":" + webPartID;
		}

		/// <summary>Restores view-state information from a previous page request that was saved by the <see cref="M:System.Web.UI.WebControls.WebParts.WebPartVerb.SaveViewState" /> method.</summary>
		/// <param name="savedState">An <see cref="T:System.Object" /> that contains the view state to be restored.</param>
		// Token: 0x060049D0 RID: 18896 RVA: 0x000F4EF0 File Offset: 0x000F30F0
		protected virtual void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				((IStateManager)this.ViewState).LoadViewState(savedState);
				object obj = this.ViewState["Visible"];
				if (obj != null)
				{
					this._visible = (bool)obj;
				}
			}
		}

		/// <summary>Saves a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> object's view-state changes that occurred since the page was last posted back to the server.</summary>
		/// <returns>An <see cref="T:System.Object" /> that contains the state data to be saved.</returns>
		// Token: 0x060049D1 RID: 18897 RVA: 0x000F4F2C File Offset: 0x000F312C
		protected virtual object SaveViewState()
		{
			if (this._viewState != null)
			{
				return ((IStateManager)this._viewState).SaveViewState();
			}
			return null;
		}

		// Token: 0x060049D2 RID: 18898 RVA: 0x000F4F43 File Offset: 0x000F3143
		internal void SetEventArgumentPrefix(string eventArgumentPrefix)
		{
			this._eventArgumentPrefix = eventArgumentPrefix;
		}

		/// <summary>Tracks view-state changes to a verb so the changes can be stored in the verb's <see cref="T:System.Web.UI.StateBag" /> object.</summary>
		// Token: 0x060049D3 RID: 18899 RVA: 0x000F4F4C File Offset: 0x000F314C
		protected virtual void TrackViewState()
		{
			this._isTrackingViewState = true;
			if (this._viewState != null)
			{
				((IStateManager)this._viewState).TrackViewState();
			}
		}

		/// <summary>Implements the <see cref="P:System.Web.UI.IStateManager.IsTrackingViewState" /> property by calling the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> class's own <see cref="P:System.Web.UI.WebControls.WebParts.WebPartVerb.IsTrackingViewState" /> property.</summary>
		/// <returns>
		///     <see langword="true" /> if view state is being tracked for a verb; otherwise, <see langword="false" />.</returns>
		// Token: 0x170015AD RID: 5549
		// (get) Token: 0x060049D4 RID: 18900 RVA: 0x000F4F68 File Offset: 0x000F3168
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.IsTrackingViewState;
			}
		}

		/// <summary>Implements the <see cref="M:System.Web.UI.IStateManager.LoadViewState(System.Object)" /> method of the <see cref="T:System.Web.UI.IStateManager" /> interface by calling the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> class's own <see cref="M:System.Web.UI.WebControls.WebParts.WebPartVerb.LoadViewState(System.Object)" /> method.</summary>
		/// <param name="savedState">An <see cref="T:System.Object" /> that contains the view state to be restored. </param>
		// Token: 0x060049D5 RID: 18901 RVA: 0x000F4F70 File Offset: 0x000F3170
		void IStateManager.LoadViewState(object savedState)
		{
			this.LoadViewState(savedState);
		}

		/// <summary>Implements the <see cref="M:System.Web.UI.IStateManager.SaveViewState" /> method by calling the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> class's own <see cref="M:System.Web.UI.WebControls.WebParts.WebPartVerb.SaveViewState" /> method.</summary>
		/// <returns>Returns an <see cref="T:System.Object" /> containing the control's current view state. If no view state is associated with the control, this method returns <see langword="null" />.</returns>
		// Token: 0x060049D6 RID: 18902 RVA: 0x000F4F79 File Offset: 0x000F3179
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		/// <summary>Implements the <see cref="M:System.Web.UI.IStateManager.TrackViewState" /> method by calling the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> class's own <see cref="M:System.Web.UI.WebControls.WebParts.WebPartVerb.TrackViewState" /> method.</summary>
		// Token: 0x060049D7 RID: 18903 RVA: 0x000F4F81 File Offset: 0x000F3181
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		// Token: 0x040027B2 RID: 10162
		private bool _isTrackingViewState;

		// Token: 0x040027B3 RID: 10163
		private StateBag _viewState;

		// Token: 0x040027B4 RID: 10164
		private bool _visible = true;

		// Token: 0x040027B5 RID: 10165
		private string _id;

		// Token: 0x040027B6 RID: 10166
		private string _clientClickHandler;

		// Token: 0x040027B7 RID: 10167
		private WebPartEventHandler _serverClickHandler;

		// Token: 0x040027B8 RID: 10168
		private string _eventArgument;

		// Token: 0x040027B9 RID: 10169
		private string _eventArgumentPrefix;
	}
}
