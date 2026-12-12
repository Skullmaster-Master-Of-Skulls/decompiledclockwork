using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents the properties of the paging controls in a control that supports pagination. This class cannot be inherited.</summary>
	// Token: 0x02000497 RID: 1175
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public sealed class PagerSettings : IStateManager
	{
		/// <summary>Occurs when a property of a <see cref="T:System.Web.UI.WebControls.PagerSettings" /> object changes values.</summary>
		// Token: 0x140000D9 RID: 217
		// (add) Token: 0x06003A54 RID: 14932 RVA: 0x000BD280 File Offset: 0x000BB480
		// (remove) Token: 0x06003A55 RID: 14933 RVA: 0x000BD2B8 File Offset: 0x000BB4B8
		[Browsable(false)]
		public event EventHandler PropertyChanged;

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.PagerSettings" /> class.</summary>
		// Token: 0x06003A56 RID: 14934 RVA: 0x000BD2ED File Offset: 0x000BB4ED
		public PagerSettings()
		{
			this._viewState = new StateBag();
		}

		/// <summary>Gets or sets the URL to an image to display for the first-page button.</summary>
		/// <returns>The URL to an image to display for the first-page button. The default is an empty string (""), which indicates that the <see cref="P:System.Web.UI.WebControls.PagerSettings.FirstPageImageUrl" /> is not set.</returns>
		// Token: 0x17001102 RID: 4354
		// (get) Token: 0x06003A57 RID: 14935 RVA: 0x000BD300 File Offset: 0x000BB500
		// (set) Token: 0x06003A58 RID: 14936 RVA: 0x000BD330 File Offset: 0x000BB530
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[NotifyParentProperty(true)]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebSysDescription("PagerSettings_FirstPageImageUrl")]
		public string FirstPageImageUrl
		{
			get
			{
				object obj = this.ViewState["FirstPageImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				string firstPageImageUrl = this.FirstPageImageUrl;
				if (firstPageImageUrl != value)
				{
					this.ViewState["FirstPageImageUrl"] = value;
					this.OnPropertyChanged();
				}
			}
		}

		/// <summary>Gets or sets the text to display for the first-page button.</summary>
		/// <returns>The text to display for the first-page button. The default is "&amp;lt;&amp;lt;", which renders as "&lt;&lt;".</returns>
		// Token: 0x17001103 RID: 4355
		// (get) Token: 0x06003A59 RID: 14937 RVA: 0x000BD364 File Offset: 0x000BB564
		// (set) Token: 0x06003A5A RID: 14938 RVA: 0x000BD394 File Offset: 0x000BB594
		[WebCategory("Appearance")]
		[DefaultValue("&lt;&lt;")]
		[NotifyParentProperty(true)]
		[WebSysDescription("PagerSettings_FirstPageText")]
		public string FirstPageText
		{
			get
			{
				object obj = this.ViewState["FirstPageText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return "&lt;&lt;";
			}
			set
			{
				string firstPageText = this.FirstPageText;
				if (firstPageText != value)
				{
					this.ViewState["FirstPageText"] = value;
					this.OnPropertyChanged();
				}
			}
		}

		// Token: 0x17001104 RID: 4356
		// (get) Token: 0x06003A5B RID: 14939 RVA: 0x000BD3C8 File Offset: 0x000BB5C8
		internal bool IsPagerOnBottom
		{
			get
			{
				PagerPosition position = this.Position;
				return position == PagerPosition.Bottom || position == PagerPosition.TopAndBottom;
			}
		}

		// Token: 0x17001105 RID: 4357
		// (get) Token: 0x06003A5C RID: 14940 RVA: 0x000BD3E8 File Offset: 0x000BB5E8
		internal bool IsPagerOnTop
		{
			get
			{
				PagerPosition position = this.Position;
				return position == PagerPosition.Top || position == PagerPosition.TopAndBottom;
			}
		}

		/// <summary>Gets or sets the URL to an image to display for the last-page button.</summary>
		/// <returns>The URL to an image to display for the last-page button. The default is an empty string (""), which indicates that the <see cref="P:System.Web.UI.WebControls.PagerSettings.LastPageImageUrl" /> is not set.</returns>
		// Token: 0x17001106 RID: 4358
		// (get) Token: 0x06003A5D RID: 14941 RVA: 0x000BD408 File Offset: 0x000BB608
		// (set) Token: 0x06003A5E RID: 14942 RVA: 0x000BD438 File Offset: 0x000BB638
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[NotifyParentProperty(true)]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebSysDescription("PagerSettings_LastPageImageUrl")]
		public string LastPageImageUrl
		{
			get
			{
				object obj = this.ViewState["LastPageImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				string lastPageImageUrl = this.LastPageImageUrl;
				if (lastPageImageUrl != value)
				{
					this.ViewState["LastPageImageUrl"] = value;
					this.OnPropertyChanged();
				}
			}
		}

		/// <summary>Gets or sets the text to display for the last-page button.</summary>
		/// <returns>The text to display for the last-page button. The default is "&amp;gt;&amp;gt;", which renders as "&gt;&gt;".</returns>
		// Token: 0x17001107 RID: 4359
		// (get) Token: 0x06003A5F RID: 14943 RVA: 0x000BD46C File Offset: 0x000BB66C
		// (set) Token: 0x06003A60 RID: 14944 RVA: 0x000BD49C File Offset: 0x000BB69C
		[WebCategory("Appearance")]
		[DefaultValue("&gt;&gt;")]
		[NotifyParentProperty(true)]
		[WebSysDescription("PagerSettings_LastPageText")]
		public string LastPageText
		{
			get
			{
				object obj = this.ViewState["LastPageText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return "&gt;&gt;";
			}
			set
			{
				string lastPageText = this.LastPageText;
				if (lastPageText != value)
				{
					this.ViewState["LastPageText"] = value;
					this.OnPropertyChanged();
				}
			}
		}

		/// <summary>Gets or sets the mode in which to display the pager controls in a control that supports pagination.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.PagerButtons" /> values. The default is <see langword="PagerButtons.Numeric" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <see cref="P:System.Web.UI.WebControls.PagerSettings.Mode" /> is set to a value that is not one of the <see cref="T:System.Web.UI.WebControls.PagerButtons" /> values.</exception>
		// Token: 0x17001108 RID: 4360
		// (get) Token: 0x06003A61 RID: 14945 RVA: 0x000BD4D0 File Offset: 0x000BB6D0
		// (set) Token: 0x06003A62 RID: 14946 RVA: 0x000BD4FC File Offset: 0x000BB6FC
		[WebCategory("Appearance")]
		[DefaultValue(PagerButtons.Numeric)]
		[NotifyParentProperty(true)]
		[WebSysDescription("PagerSettings_Mode")]
		public PagerButtons Mode
		{
			get
			{
				object obj = this.ViewState["PagerMode"];
				if (obj != null)
				{
					return (PagerButtons)obj;
				}
				return PagerButtons.Numeric;
			}
			set
			{
				if (value < PagerButtons.NextPrevious || value > PagerButtons.NumericFirstLast)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				PagerButtons mode = this.Mode;
				if (mode != value)
				{
					this.ViewState["PagerMode"] = value;
					this.OnPropertyChanged();
				}
			}
		}

		/// <summary>Gets or sets the URL to an image to display for the next-page button.</summary>
		/// <returns>The URL to an image to display for the next-page button. The default is an empty string (""), which indicates that the <see cref="P:System.Web.UI.WebControls.PagerSettings.NextPageImageUrl" /> is not set.</returns>
		// Token: 0x17001109 RID: 4361
		// (get) Token: 0x06003A63 RID: 14947 RVA: 0x000BD544 File Offset: 0x000BB744
		// (set) Token: 0x06003A64 RID: 14948 RVA: 0x000BD574 File Offset: 0x000BB774
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[NotifyParentProperty(true)]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebSysDescription("PagerSettings_NextPageImageUrl")]
		public string NextPageImageUrl
		{
			get
			{
				object obj = this.ViewState["NextPageImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				string nextPageImageUrl = this.NextPageImageUrl;
				if (nextPageImageUrl != value)
				{
					this.ViewState["NextPageImageUrl"] = value;
					this.OnPropertyChanged();
				}
			}
		}

		/// <summary>Gets or sets the text to display for the next-page button.</summary>
		/// <returns>The text to display for the next-page button. The default is "&amp;gt;", which renders as "&gt;".</returns>
		// Token: 0x1700110A RID: 4362
		// (get) Token: 0x06003A65 RID: 14949 RVA: 0x000BD5A8 File Offset: 0x000BB7A8
		// (set) Token: 0x06003A66 RID: 14950 RVA: 0x000BD5D8 File Offset: 0x000BB7D8
		[WebCategory("Appearance")]
		[DefaultValue("&gt;")]
		[NotifyParentProperty(true)]
		[WebSysDescription("PagerSettings_NextPageText")]
		public string NextPageText
		{
			get
			{
				object obj = this.ViewState["NextPageText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return "&gt;";
			}
			set
			{
				string nextPageText = this.NextPageText;
				if (nextPageText != value)
				{
					this.ViewState["NextPageText"] = value;
					this.OnPropertyChanged();
				}
			}
		}

		/// <summary>Gets or sets the number of page buttons to display in the pager when the <see cref="P:System.Web.UI.WebControls.PagerSettings.Mode" /> property is set to the <see cref="F:System.Web.UI.WebControls.PagerButtons.Numeric" /> or <see cref="F:System.Web.UI.WebControls.PagerButtons.NumericFirstLast" /> value.</summary>
		/// <returns>The number of page buttons to display in the pager. The default is 10.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <see cref="P:System.Web.UI.WebControls.PagerSettings.PageButtonCount" /> is set to a value that is less than 1.</exception>
		// Token: 0x1700110B RID: 4363
		// (get) Token: 0x06003A67 RID: 14951 RVA: 0x000BD60C File Offset: 0x000BB80C
		// (set) Token: 0x06003A68 RID: 14952 RVA: 0x000BD638 File Offset: 0x000BB838
		[WebCategory("Behavior")]
		[DefaultValue(10)]
		[NotifyParentProperty(true)]
		[WebSysDescription("PagerSettings_PageButtonCount")]
		public int PageButtonCount
		{
			get
			{
				object obj = this.ViewState["PageButtonCount"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 10;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				int pageButtonCount = this.PageButtonCount;
				if (pageButtonCount != value)
				{
					this.ViewState["PageButtonCount"] = value;
					this.OnPropertyChanged();
				}
			}
		}

		/// <summary>Gets or sets a value that specifies the location where the pager is displayed.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.PagerPosition" /> values. The default is <see cref="F:System.Web.UI.WebControls.PagerPosition.Bottom" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <see cref="P:System.Web.UI.WebControls.PagerSettings.Position" /> is set to a value that is not one of the <see cref="T:System.Web.UI.WebControls.PagerPosition" /> values.</exception>
		// Token: 0x1700110C RID: 4364
		// (get) Token: 0x06003A69 RID: 14953 RVA: 0x000BD67C File Offset: 0x000BB87C
		// (set) Token: 0x06003A6A RID: 14954 RVA: 0x000BD6A5 File Offset: 0x000BB8A5
		[WebCategory("Layout")]
		[DefaultValue(PagerPosition.Bottom)]
		[NotifyParentProperty(true)]
		[WebSysDescription("PagerStyle_Position")]
		public PagerPosition Position
		{
			get
			{
				object obj = this.ViewState["Position"];
				if (obj != null)
				{
					return (PagerPosition)obj;
				}
				return PagerPosition.Bottom;
			}
			set
			{
				if (value < PagerPosition.Bottom || value > PagerPosition.TopAndBottom)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["Position"] = value;
			}
		}

		/// <summary>Gets or sets the URL to an image to display for the previous-page button.</summary>
		/// <returns>The URL to an image to display for the previous-page button. The default is an empty string (""), which indicates that the <see cref="P:System.Web.UI.WebControls.PagerSettings.PreviousPageImageUrl" /> is not set.</returns>
		// Token: 0x1700110D RID: 4365
		// (get) Token: 0x06003A6B RID: 14955 RVA: 0x000BD6D0 File Offset: 0x000BB8D0
		// (set) Token: 0x06003A6C RID: 14956 RVA: 0x000BD700 File Offset: 0x000BB900
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[NotifyParentProperty(true)]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebSysDescription("PagerSettings_PreviousPageImageUrl")]
		public string PreviousPageImageUrl
		{
			get
			{
				object obj = this.ViewState["PreviousPageImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				string previousPageImageUrl = this.PreviousPageImageUrl;
				if (previousPageImageUrl != value)
				{
					this.ViewState["PreviousPageImageUrl"] = value;
					this.OnPropertyChanged();
				}
			}
		}

		/// <summary>Gets or sets the text to display for the previous page button.</summary>
		/// <returns>The text to display for the previous page button. The default is "&amp;lt;", which renders as "&lt;".</returns>
		// Token: 0x1700110E RID: 4366
		// (get) Token: 0x06003A6D RID: 14957 RVA: 0x000BD734 File Offset: 0x000BB934
		// (set) Token: 0x06003A6E RID: 14958 RVA: 0x000BD764 File Offset: 0x000BB964
		[WebCategory("Appearance")]
		[DefaultValue("&lt;")]
		[NotifyParentProperty(true)]
		[WebSysDescription("PagerSettings_PreviousPageText")]
		public string PreviousPageText
		{
			get
			{
				object obj = this.ViewState["PreviousPageText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return "&lt;";
			}
			set
			{
				string previousPageText = this.PreviousPageText;
				if (previousPageText != value)
				{
					this.ViewState["PreviousPageText"] = value;
					this.OnPropertyChanged();
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether the paging controls are displayed in a control that supports pagination.</summary>
		/// <returns>
		///     <see langword="true" /> to display the pager; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x1700110F RID: 4367
		// (get) Token: 0x06003A6F RID: 14959 RVA: 0x000BD798 File Offset: 0x000BB998
		// (set) Token: 0x06003A70 RID: 14960 RVA: 0x000BD7C1 File Offset: 0x000BB9C1
		[WebCategory("Appearance")]
		[DefaultValue(true)]
		[NotifyParentProperty(true)]
		[WebSysDescription("PagerStyle_Visible")]
		public bool Visible
		{
			get
			{
				object obj = this.ViewState["PagerVisible"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["PagerVisible"] = value;
			}
		}

		// Token: 0x17001110 RID: 4368
		// (get) Token: 0x06003A71 RID: 14961 RVA: 0x000BD7D9 File Offset: 0x000BB9D9
		private StateBag ViewState
		{
			get
			{
				return this._viewState;
			}
		}

		// Token: 0x06003A72 RID: 14962 RVA: 0x000BD7E1 File Offset: 0x000BB9E1
		private void OnPropertyChanged()
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, EventArgs.Empty);
			}
		}

		/// <summary>Retrieves the string representation of a <see cref="T:System.Web.UI.WebControls.PagerSettings" /> object.</summary>
		/// <returns>An empty string ("").</returns>
		// Token: 0x06003A73 RID: 14963 RVA: 0x0002871A File Offset: 0x0002691A
		public override string ToString()
		{
			return string.Empty;
		}

		/// <summary>Gets a value that indicates whether the server control is tracking its view state changes.</summary>
		/// <returns>
		///     <see langword="true" /> if the data source view is marked to save its state; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001111 RID: 4369
		// (get) Token: 0x06003A74 RID: 14964 RVA: 0x000BD7FC File Offset: 0x000BB9FC
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this._isTracking;
			}
		}

		/// <summary>Loads the previously saved view state of the <see cref="T:System.Web.UI.WebControls.PagerSettings" /> object.</summary>
		/// <param name="state">An object that represents the state of the <see cref="T:System.Web.UI.WebControls.PagerSettings" />.</param>
		// Token: 0x06003A75 RID: 14965 RVA: 0x000BD804 File Offset: 0x000BBA04
		void IStateManager.LoadViewState(object state)
		{
			if (state != null)
			{
				((IStateManager)this.ViewState).LoadViewState(state);
			}
		}

		/// <summary>Saves the current view state of the <see cref="T:System.Web.UI.WebControls.PagerSettings" /> object.</summary>
		/// <returns>An object that contains the saved state of the <see cref="T:System.Web.UI.WebControls.PagerSettings" />.</returns>
		// Token: 0x06003A76 RID: 14966 RVA: 0x000BD818 File Offset: 0x000BBA18
		object IStateManager.SaveViewState()
		{
			return ((IStateManager)this.ViewState).SaveViewState();
		}

		/// <summary>Marks the starting point at which to begin tracking and saving view state changes to the <see cref="T:System.Web.UI.WebControls.PagerSettings" /> object.</summary>
		// Token: 0x06003A77 RID: 14967 RVA: 0x000BD832 File Offset: 0x000BBA32
		void IStateManager.TrackViewState()
		{
			this._isTracking = true;
			this.ViewState.TrackViewState();
		}

		// Token: 0x040022FA RID: 8954
		private StateBag _viewState;

		// Token: 0x040022FB RID: 8955
		private bool _isTracking;
	}
}
