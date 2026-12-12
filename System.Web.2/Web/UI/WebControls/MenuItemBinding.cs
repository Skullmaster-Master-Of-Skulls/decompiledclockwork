using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Security.Permissions;

namespace System.Web.UI.WebControls
{
	// Token: 0x020005E4 RID: 1508
	[DefaultProperty("TextField")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class MenuItemBinding : IStateManager, ICloneable, IDataSourceViewSchemaAccessor
	{
		// Token: 0x170012A2 RID: 4770
		// (get) Token: 0x06004A85 RID: 19077 RVA: 0x00130E1C File Offset: 0x0012FE1C
		// (set) Token: 0x06004A86 RID: 19078 RVA: 0x00130E49 File Offset: 0x0012FE49
		[WebCategory("Data")]
		[WebSysDescription("Binding_DataMember")]
		[DefaultValue("")]
		public string DataMember
		{
			get
			{
				object obj = this.ViewState["DataMember"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["DataMember"] = value;
			}
		}

		// Token: 0x170012A3 RID: 4771
		// (get) Token: 0x06004A87 RID: 19079 RVA: 0x00130E5C File Offset: 0x0012FE5C
		// (set) Token: 0x06004A88 RID: 19080 RVA: 0x00130E85 File Offset: 0x0012FE85
		[WebCategory("Data")]
		[WebSysDescription("MenuItemBinding_Depth")]
		[TypeConverter("System.Web.UI.Design.WebControls.TreeNodeBindingDepthConverter, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[DefaultValue(-1)]
		public int Depth
		{
			get
			{
				object obj = this.ViewState["Depth"];
				if (obj == null)
				{
					return -1;
				}
				return (int)obj;
			}
			set
			{
				this.ViewState["Depth"] = value;
			}
		}

		// Token: 0x170012A4 RID: 4772
		// (get) Token: 0x06004A89 RID: 19081 RVA: 0x00130EA0 File Offset: 0x0012FEA0
		// (set) Token: 0x06004A8A RID: 19082 RVA: 0x00130EC9 File Offset: 0x0012FEC9
		[WebSysDescription("MenuItemBinding_Enabled")]
		[WebCategory("DefaultProperties")]
		[DefaultValue(true)]
		public bool Enabled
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

		// Token: 0x170012A5 RID: 4773
		// (get) Token: 0x06004A8B RID: 19083 RVA: 0x00130EE4 File Offset: 0x0012FEE4
		// (set) Token: 0x06004A8C RID: 19084 RVA: 0x00130F11 File Offset: 0x0012FF11
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[DefaultValue("")]
		[WebCategory("Databindings")]
		[WebSysDescription("MenuItemBinding_EnabledField")]
		public string EnabledField
		{
			get
			{
				object obj = this.ViewState["EnabledField"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["EnabledField"] = value;
			}
		}

		// Token: 0x170012A6 RID: 4774
		// (get) Token: 0x06004A8D RID: 19085 RVA: 0x00130F24 File Offset: 0x0012FF24
		// (set) Token: 0x06004A8E RID: 19086 RVA: 0x00130F51 File Offset: 0x0012FF51
		[WebSysDescription("MenuItemBinding_FormatString")]
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("Databindings")]
		public string FormatString
		{
			get
			{
				object obj = this.ViewState["FormatString"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["FormatString"] = value;
			}
		}

		// Token: 0x170012A7 RID: 4775
		// (get) Token: 0x06004A8F RID: 19087 RVA: 0x00130F64 File Offset: 0x0012FF64
		// (set) Token: 0x06004A90 RID: 19088 RVA: 0x00130F91 File Offset: 0x0012FF91
		[WebSysDescription("MenuItemBinding_ImageUrl")]
		[UrlProperty]
		[DefaultValue("")]
		[WebCategory("DefaultProperties")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		public string ImageUrl
		{
			get
			{
				object obj = this.ViewState["ImageUrl"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["ImageUrl"] = value;
			}
		}

		// Token: 0x170012A8 RID: 4776
		// (get) Token: 0x06004A91 RID: 19089 RVA: 0x00130FA4 File Offset: 0x0012FFA4
		// (set) Token: 0x06004A92 RID: 19090 RVA: 0x00130FD1 File Offset: 0x0012FFD1
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebSysDescription("MenuItemBinding_ImageUrlField")]
		[DefaultValue("")]
		[WebCategory("Databindings")]
		public string ImageUrlField
		{
			get
			{
				object obj = this.ViewState["ImageUrlField"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["ImageUrlField"] = value;
			}
		}

		// Token: 0x170012A9 RID: 4777
		// (get) Token: 0x06004A93 RID: 19091 RVA: 0x00130FE4 File Offset: 0x0012FFE4
		// (set) Token: 0x06004A94 RID: 19092 RVA: 0x00131011 File Offset: 0x00130011
		[DefaultValue("")]
		[UrlProperty]
		[WebSysDescription("MenuItemBinding_NavigateUrl")]
		[WebCategory("DefaultProperties")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		public string NavigateUrl
		{
			get
			{
				object obj = this.ViewState["NavigateUrl"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["NavigateUrl"] = value;
			}
		}

		// Token: 0x170012AA RID: 4778
		// (get) Token: 0x06004A95 RID: 19093 RVA: 0x00131024 File Offset: 0x00130024
		// (set) Token: 0x06004A96 RID: 19094 RVA: 0x00131051 File Offset: 0x00130051
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebSysDescription("MenuItemBinding_NavigateUrlField")]
		[DefaultValue("")]
		[WebCategory("Databindings")]
		public string NavigateUrlField
		{
			get
			{
				object obj = this.ViewState["NavigateUrlField"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["NavigateUrlField"] = value;
			}
		}

		// Token: 0x170012AB RID: 4779
		// (get) Token: 0x06004A97 RID: 19095 RVA: 0x00131064 File Offset: 0x00130064
		// (set) Token: 0x06004A98 RID: 19096 RVA: 0x00131091 File Offset: 0x00130091
		[WebCategory("DefaultProperties")]
		[WebSysDescription("MenuItemBinding_PopOutImageUrl")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[DefaultValue("")]
		public string PopOutImageUrl
		{
			get
			{
				object obj = this.ViewState["PopOutImageUrl"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["PopOutImageUrl"] = value;
			}
		}

		// Token: 0x170012AC RID: 4780
		// (get) Token: 0x06004A99 RID: 19097 RVA: 0x001310A4 File Offset: 0x001300A4
		// (set) Token: 0x06004A9A RID: 19098 RVA: 0x001310D1 File Offset: 0x001300D1
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebSysDescription("MenuItemBinding_PopOutImageUrlField")]
		[DefaultValue("")]
		[WebCategory("Databindings")]
		public string PopOutImageUrlField
		{
			get
			{
				object obj = this.ViewState["PopOutImageUrlField"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["PopOutImageUrlField"] = value;
			}
		}

		// Token: 0x170012AD RID: 4781
		// (get) Token: 0x06004A9B RID: 19099 RVA: 0x001310E4 File Offset: 0x001300E4
		// (set) Token: 0x06004A9C RID: 19100 RVA: 0x0013110D File Offset: 0x0013010D
		[DefaultValue(true)]
		[WebSysDescription("MenuItemBinding_Selectable")]
		[WebCategory("DefaultProperties")]
		public bool Selectable
		{
			get
			{
				object obj = this.ViewState["Selectable"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["Selectable"] = value;
			}
		}

		// Token: 0x170012AE RID: 4782
		// (get) Token: 0x06004A9D RID: 19101 RVA: 0x00131128 File Offset: 0x00130128
		// (set) Token: 0x06004A9E RID: 19102 RVA: 0x00131155 File Offset: 0x00130155
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Databindings")]
		[WebSysDescription("MenuItemBinding_SelectableField")]
		public string SelectableField
		{
			get
			{
				object obj = this.ViewState["SelectableField"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["SelectableField"] = value;
			}
		}

		// Token: 0x170012AF RID: 4783
		// (get) Token: 0x06004A9F RID: 19103 RVA: 0x00131168 File Offset: 0x00130168
		// (set) Token: 0x06004AA0 RID: 19104 RVA: 0x00131195 File Offset: 0x00130195
		[UrlProperty]
		[WebSysDescription("MenuItemBinding_SeparatorImageUrl")]
		[WebCategory("DefaultProperties")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		public string SeparatorImageUrl
		{
			get
			{
				object obj = this.ViewState["SeparatorImageUrl"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["SeparatorImageUrl"] = value;
			}
		}

		// Token: 0x170012B0 RID: 4784
		// (get) Token: 0x06004AA1 RID: 19105 RVA: 0x001311A8 File Offset: 0x001301A8
		// (set) Token: 0x06004AA2 RID: 19106 RVA: 0x001311D5 File Offset: 0x001301D5
		[WebCategory("Databindings")]
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebSysDescription("MenuItemBinding_SeparatorImageUrlField")]
		public string SeparatorImageUrlField
		{
			get
			{
				object obj = this.ViewState["SeparatorImageUrlField"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["SeparatorImageUrlField"] = value;
			}
		}

		// Token: 0x170012B1 RID: 4785
		// (get) Token: 0x06004AA3 RID: 19107 RVA: 0x001311E8 File Offset: 0x001301E8
		// (set) Token: 0x06004AA4 RID: 19108 RVA: 0x00131215 File Offset: 0x00130215
		[DefaultValue("")]
		[WebSysDescription("MenuItemBinding_Target")]
		[WebCategory("DefaultProperties")]
		public string Target
		{
			get
			{
				object obj = this.ViewState["Target"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["Target"] = value;
			}
		}

		// Token: 0x170012B2 RID: 4786
		// (get) Token: 0x06004AA5 RID: 19109 RVA: 0x00131228 File Offset: 0x00130228
		// (set) Token: 0x06004AA6 RID: 19110 RVA: 0x00131255 File Offset: 0x00130255
		[DefaultValue("")]
		[WebCategory("Databindings")]
		[WebSysDescription("MenuItemBinding_TargetField")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		public string TargetField
		{
			get
			{
				string text = (string)this.ViewState["TargetField"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["TargetField"] = value;
			}
		}

		// Token: 0x170012B3 RID: 4787
		// (get) Token: 0x06004AA7 RID: 19111 RVA: 0x00131268 File Offset: 0x00130268
		// (set) Token: 0x06004AA8 RID: 19112 RVA: 0x001312A9 File Offset: 0x001302A9
		[WebCategory("DefaultProperties")]
		[WebSysDescription("MenuItemBinding_Text")]
		[DefaultValue("")]
		[Localizable(true)]
		public string Text
		{
			get
			{
				object obj = this.ViewState["Text"];
				if (obj == null)
				{
					obj = this.ViewState["Value"];
					if (obj == null)
					{
						return string.Empty;
					}
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["Text"] = value;
			}
		}

		// Token: 0x170012B4 RID: 4788
		// (get) Token: 0x06004AA9 RID: 19113 RVA: 0x001312BC File Offset: 0x001302BC
		// (set) Token: 0x06004AAA RID: 19114 RVA: 0x001312E9 File Offset: 0x001302E9
		[DefaultValue("")]
		[WebSysDescription("MenuItemBinding_TextField")]
		[WebCategory("Databindings")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		public string TextField
		{
			get
			{
				object obj = this.ViewState["TextField"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["TextField"] = value;
			}
		}

		// Token: 0x170012B5 RID: 4789
		// (get) Token: 0x06004AAB RID: 19115 RVA: 0x001312FC File Offset: 0x001302FC
		// (set) Token: 0x06004AAC RID: 19116 RVA: 0x00131329 File Offset: 0x00130329
		[WebSysDescription("MenuItemBinding_ToolTip")]
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("DefaultProperties")]
		public string ToolTip
		{
			get
			{
				object obj = this.ViewState["ToolTip"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["ToolTip"] = value;
			}
		}

		// Token: 0x170012B6 RID: 4790
		// (get) Token: 0x06004AAD RID: 19117 RVA: 0x0013133C File Offset: 0x0013033C
		// (set) Token: 0x06004AAE RID: 19118 RVA: 0x00131369 File Offset: 0x00130369
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Databindings")]
		[WebSysDescription("MenuItemBinding_ToolTipField")]
		[DefaultValue("")]
		public string ToolTipField
		{
			get
			{
				object obj = this.ViewState["ToolTipField"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["ToolTipField"] = value;
			}
		}

		// Token: 0x170012B7 RID: 4791
		// (get) Token: 0x06004AAF RID: 19119 RVA: 0x0013137C File Offset: 0x0013037C
		// (set) Token: 0x06004AB0 RID: 19120 RVA: 0x001313BD File Offset: 0x001303BD
		[WebCategory("DefaultProperties")]
		[Localizable(true)]
		[DefaultValue("")]
		[WebSysDescription("MenuItemBinding_Value")]
		public string Value
		{
			get
			{
				object obj = this.ViewState["Value"];
				if (obj == null)
				{
					obj = this.ViewState["Text"];
					if (obj == null)
					{
						return string.Empty;
					}
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["Value"] = value;
			}
		}

		// Token: 0x170012B8 RID: 4792
		// (get) Token: 0x06004AB1 RID: 19121 RVA: 0x001313D0 File Offset: 0x001303D0
		// (set) Token: 0x06004AB2 RID: 19122 RVA: 0x001313FD File Offset: 0x001303FD
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Databindings")]
		[WebSysDescription("MenuItemBinding_ValueField")]
		public string ValueField
		{
			get
			{
				object obj = this.ViewState["ValueField"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["ValueField"] = value;
			}
		}

		// Token: 0x170012B9 RID: 4793
		// (get) Token: 0x06004AB3 RID: 19123 RVA: 0x00131410 File Offset: 0x00130410
		private StateBag ViewState
		{
			get
			{
				if (this._viewState == null)
				{
					this._viewState = new StateBag();
					if (this._isTrackingViewState)
					{
						((IStateManager)this._viewState).TrackViewState();
					}
				}
				return this._viewState;
			}
		}

		// Token: 0x06004AB4 RID: 19124 RVA: 0x0013143E File Offset: 0x0013043E
		internal void SetDirty()
		{
			this.ViewState.SetDirty(true);
		}

		// Token: 0x06004AB5 RID: 19125 RVA: 0x0013144C File Offset: 0x0013044C
		public override string ToString()
		{
			if (!string.IsNullOrEmpty(this.DataMember))
			{
				return this.DataMember;
			}
			return SR.GetString("TreeNodeBinding_EmptyBindingText");
		}

		// Token: 0x06004AB6 RID: 19126 RVA: 0x0013146C File Offset: 0x0013046C
		object ICloneable.Clone()
		{
			return new MenuItemBinding
			{
				DataMember = this.DataMember,
				Depth = this.Depth,
				Enabled = this.Enabled,
				EnabledField = this.EnabledField,
				FormatString = this.FormatString,
				ImageUrl = this.ImageUrl,
				ImageUrlField = this.ImageUrlField,
				NavigateUrl = this.NavigateUrl,
				NavigateUrlField = this.NavigateUrlField,
				PopOutImageUrl = this.PopOutImageUrl,
				PopOutImageUrlField = this.PopOutImageUrlField,
				Selectable = this.Selectable,
				SelectableField = this.SelectableField,
				SeparatorImageUrl = this.SeparatorImageUrl,
				SeparatorImageUrlField = this.SeparatorImageUrlField,
				Target = this.Target,
				TargetField = this.TargetField,
				Text = this.Text,
				TextField = this.TextField,
				ToolTip = this.ToolTip,
				ToolTipField = this.ToolTipField,
				Value = this.Value,
				ValueField = this.ValueField
			};
		}

		// Token: 0x170012BA RID: 4794
		// (get) Token: 0x06004AB7 RID: 19127 RVA: 0x00131594 File Offset: 0x00130594
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this._isTrackingViewState;
			}
		}

		// Token: 0x06004AB8 RID: 19128 RVA: 0x0013159C File Offset: 0x0013059C
		void IStateManager.LoadViewState(object state)
		{
			if (state != null)
			{
				((IStateManager)this.ViewState).LoadViewState(state);
			}
		}

		// Token: 0x06004AB9 RID: 19129 RVA: 0x001315AD File Offset: 0x001305AD
		object IStateManager.SaveViewState()
		{
			if (this._viewState != null)
			{
				return ((IStateManager)this._viewState).SaveViewState();
			}
			return null;
		}

		// Token: 0x06004ABA RID: 19130 RVA: 0x001315C4 File Offset: 0x001305C4
		void IStateManager.TrackViewState()
		{
			this._isTrackingViewState = true;
			if (this._viewState != null)
			{
				((IStateManager)this._viewState).TrackViewState();
			}
		}

		// Token: 0x170012BB RID: 4795
		// (get) Token: 0x06004ABB RID: 19131 RVA: 0x001315E0 File Offset: 0x001305E0
		// (set) Token: 0x06004ABC RID: 19132 RVA: 0x001315F2 File Offset: 0x001305F2
		object IDataSourceViewSchemaAccessor.DataSourceViewSchema
		{
			get
			{
				return this.ViewState["IDataSourceViewSchemaAccessor.DataSourceViewSchema"];
			}
			set
			{
				this.ViewState["IDataSourceViewSchemaAccessor.DataSourceViewSchema"] = value;
			}
		}

		// Token: 0x04002B7E RID: 11134
		private bool _isTrackingViewState;

		// Token: 0x04002B7F RID: 11135
		private StateBag _viewState;
	}
}
