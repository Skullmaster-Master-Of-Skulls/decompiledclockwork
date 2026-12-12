using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Security.Permissions;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200060B RID: 1547
	[TypeConverter(typeof(ExpandableObjectConverter))]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class PagerSettings : IStateManager
	{
		// Token: 0x140000F1 RID: 241
		// (add) Token: 0x06004C61 RID: 19553 RVA: 0x0013628A File Offset: 0x0013528A
		// (remove) Token: 0x06004C62 RID: 19554 RVA: 0x001362A3 File Offset: 0x001352A3
		[Browsable(false)]
		public event EventHandler PropertyChanged;

		// Token: 0x06004C63 RID: 19555 RVA: 0x001362BC File Offset: 0x001352BC
		public PagerSettings()
		{
			this._viewState = new StateBag();
		}

		// Token: 0x1700132C RID: 4908
		// (get) Token: 0x06004C64 RID: 19556 RVA: 0x001362D0 File Offset: 0x001352D0
		// (set) Token: 0x06004C65 RID: 19557 RVA: 0x00136300 File Offset: 0x00135300
		[WebSysDescription("PagerSettings_FirstPageImageUrl")]
		[DefaultValue("")]
		[NotifyParentProperty(true)]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebCategory("Appearance")]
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

		// Token: 0x1700132D RID: 4909
		// (get) Token: 0x06004C66 RID: 19558 RVA: 0x00136334 File Offset: 0x00135334
		// (set) Token: 0x06004C67 RID: 19559 RVA: 0x00136364 File Offset: 0x00135364
		[WebSysDescription("PagerSettings_FirstPageText")]
		[NotifyParentProperty(true)]
		[WebCategory("Appearance")]
		[DefaultValue("&lt;&lt;")]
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

		// Token: 0x1700132E RID: 4910
		// (get) Token: 0x06004C68 RID: 19560 RVA: 0x00136398 File Offset: 0x00135398
		internal bool IsPagerOnBottom
		{
			get
			{
				PagerPosition position = this.Position;
				return position == PagerPosition.Bottom || position == PagerPosition.TopAndBottom;
			}
		}

		// Token: 0x1700132F RID: 4911
		// (get) Token: 0x06004C69 RID: 19561 RVA: 0x001363B8 File Offset: 0x001353B8
		internal bool IsPagerOnTop
		{
			get
			{
				PagerPosition position = this.Position;
				return position == PagerPosition.Top || position == PagerPosition.TopAndBottom;
			}
		}

		// Token: 0x17001330 RID: 4912
		// (get) Token: 0x06004C6A RID: 19562 RVA: 0x001363D8 File Offset: 0x001353D8
		// (set) Token: 0x06004C6B RID: 19563 RVA: 0x00136408 File Offset: 0x00135408
		[UrlProperty]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[NotifyParentProperty(true)]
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

		// Token: 0x17001331 RID: 4913
		// (get) Token: 0x06004C6C RID: 19564 RVA: 0x0013643C File Offset: 0x0013543C
		// (set) Token: 0x06004C6D RID: 19565 RVA: 0x0013646C File Offset: 0x0013546C
		[NotifyParentProperty(true)]
		[WebSysDescription("PagerSettings_LastPageText")]
		[DefaultValue("&gt;&gt;")]
		[WebCategory("Appearance")]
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

		// Token: 0x17001332 RID: 4914
		// (get) Token: 0x06004C6E RID: 19566 RVA: 0x001364A0 File Offset: 0x001354A0
		// (set) Token: 0x06004C6F RID: 19567 RVA: 0x001364CC File Offset: 0x001354CC
		[WebCategory("Appearance")]
		[WebSysDescription("PagerSettings_Mode")]
		[DefaultValue(PagerButtons.Numeric)]
		[NotifyParentProperty(true)]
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

		// Token: 0x17001333 RID: 4915
		// (get) Token: 0x06004C70 RID: 19568 RVA: 0x00136514 File Offset: 0x00135514
		// (set) Token: 0x06004C71 RID: 19569 RVA: 0x00136544 File Offset: 0x00135544
		[WebSysDescription("PagerSettings_NextPageImageUrl")]
		[UrlProperty]
		[WebCategory("Appearance")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[DefaultValue("")]
		[NotifyParentProperty(true)]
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

		// Token: 0x17001334 RID: 4916
		// (get) Token: 0x06004C72 RID: 19570 RVA: 0x00136578 File Offset: 0x00135578
		// (set) Token: 0x06004C73 RID: 19571 RVA: 0x001365A8 File Offset: 0x001355A8
		[NotifyParentProperty(true)]
		[WebSysDescription("PagerSettings_NextPageText")]
		[DefaultValue("&gt;")]
		[WebCategory("Appearance")]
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

		// Token: 0x17001335 RID: 4917
		// (get) Token: 0x06004C74 RID: 19572 RVA: 0x001365DC File Offset: 0x001355DC
		// (set) Token: 0x06004C75 RID: 19573 RVA: 0x00136608 File Offset: 0x00135608
		[NotifyParentProperty(true)]
		[WebSysDescription("PagerSettings_PageButtonCount")]
		[DefaultValue(10)]
		[WebCategory("Behavior")]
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

		// Token: 0x17001336 RID: 4918
		// (get) Token: 0x06004C76 RID: 19574 RVA: 0x0013664C File Offset: 0x0013564C
		// (set) Token: 0x06004C77 RID: 19575 RVA: 0x00136675 File Offset: 0x00135675
		[WebCategory("Layout")]
		[WebSysDescription("PagerStyle_Position")]
		[DefaultValue(PagerPosition.Bottom)]
		[NotifyParentProperty(true)]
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

		// Token: 0x17001337 RID: 4919
		// (get) Token: 0x06004C78 RID: 19576 RVA: 0x001366A0 File Offset: 0x001356A0
		// (set) Token: 0x06004C79 RID: 19577 RVA: 0x001366D0 File Offset: 0x001356D0
		[NotifyParentProperty(true)]
		[WebSysDescription("PagerSettings_PreviousPageImageUrl")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[DefaultValue("")]
		[WebCategory("Appearance")]
		[UrlProperty]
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

		// Token: 0x17001338 RID: 4920
		// (get) Token: 0x06004C7A RID: 19578 RVA: 0x00136704 File Offset: 0x00135704
		// (set) Token: 0x06004C7B RID: 19579 RVA: 0x00136734 File Offset: 0x00135734
		[WebSysDescription("PagerSettings_PreviousPageText")]
		[DefaultValue("&lt;")]
		[WebCategory("Appearance")]
		[NotifyParentProperty(true)]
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

		// Token: 0x17001339 RID: 4921
		// (get) Token: 0x06004C7C RID: 19580 RVA: 0x00136768 File Offset: 0x00135768
		// (set) Token: 0x06004C7D RID: 19581 RVA: 0x00136791 File Offset: 0x00135791
		[NotifyParentProperty(true)]
		[WebSysDescription("PagerStyle_Visible")]
		[DefaultValue(true)]
		[WebCategory("Appearance")]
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

		// Token: 0x1700133A RID: 4922
		// (get) Token: 0x06004C7E RID: 19582 RVA: 0x001367A9 File Offset: 0x001357A9
		private StateBag ViewState
		{
			get
			{
				return this._viewState;
			}
		}

		// Token: 0x06004C7F RID: 19583 RVA: 0x001367B1 File Offset: 0x001357B1
		private void OnPropertyChanged()
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, EventArgs.Empty);
			}
		}

		// Token: 0x06004C80 RID: 19584 RVA: 0x001367CC File Offset: 0x001357CC
		public override string ToString()
		{
			return string.Empty;
		}

		// Token: 0x1700133B RID: 4923
		// (get) Token: 0x06004C81 RID: 19585 RVA: 0x001367D3 File Offset: 0x001357D3
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this._isTracking;
			}
		}

		// Token: 0x06004C82 RID: 19586 RVA: 0x001367DB File Offset: 0x001357DB
		void IStateManager.LoadViewState(object state)
		{
			if (state != null)
			{
				((IStateManager)this.ViewState).LoadViewState(state);
			}
		}

		// Token: 0x06004C83 RID: 19587 RVA: 0x001367EC File Offset: 0x001357EC
		object IStateManager.SaveViewState()
		{
			return ((IStateManager)this.ViewState).SaveViewState();
		}

		// Token: 0x06004C84 RID: 19588 RVA: 0x00136806 File Offset: 0x00135806
		void IStateManager.TrackViewState()
		{
			this._isTracking = true;
			this.ViewState.TrackViewState();
		}

		// Token: 0x04002C05 RID: 11269
		private StateBag _viewState;

		// Token: 0x04002C06 RID: 11270
		private bool _isTracking;
	}
}
