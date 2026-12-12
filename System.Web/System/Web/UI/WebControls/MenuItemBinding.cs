using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Web.UI.WebControls
{
	/// <summary>Defines the relationship between a data item and the menu item it is binding to in a <see cref="T:System.Web.UI.WebControls.Menu" /> control. This class cannot be inherited. </summary>
	// Token: 0x0200046F RID: 1135
	[DefaultProperty("TextField")]
	public sealed class MenuItemBinding : IStateManager, ICloneable, IDataSourceViewSchemaAccessor
	{
		/// <summary>Gets or sets the data member to bind to a menu item.</summary>
		/// <returns>The data member to bind to a menu item. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x1700105D RID: 4189
		// (get) Token: 0x060037D8 RID: 14296 RVA: 0x000B61E8 File Offset: 0x000B43E8
		// (set) Token: 0x060037D9 RID: 14297 RVA: 0x000B6215 File Offset: 0x000B4415
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("Binding_DataMember")]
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

		/// <summary>Gets or sets the menu depth to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object is applied.</summary>
		/// <returns>The menu depth to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> is applied. The default is -1, which indicates that this property is not set.</returns>
		// Token: 0x1700105E RID: 4190
		// (get) Token: 0x060037DA RID: 14298 RVA: 0x000B6228 File Offset: 0x000B4428
		// (set) Token: 0x060037DB RID: 14299 RVA: 0x000B6251 File Offset: 0x000B4451
		[DefaultValue(-1)]
		[TypeConverter("System.Web.UI.Design.WebControls.TreeNodeBindingDepthConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Data")]
		[WebSysDescription("MenuItemBinding_Depth")]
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

		/// <summary>Gets or sets a value that indicates whether the menu item to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object is applied is enabled, allowing the item to display a pop-out image and any child menu items.</summary>
		/// <returns>
		///     <see langword="true" /> if the menu item to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> is applied is enabled; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700105F RID: 4191
		// (get) Token: 0x060037DC RID: 14300 RVA: 0x000B626C File Offset: 0x000B446C
		// (set) Token: 0x060037DD RID: 14301 RVA: 0x000B6295 File Offset: 0x000B4495
		[DefaultValue(true)]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("MenuItemBinding_Enabled")]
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

		/// <summary>Gets or sets the name of the field from the data source to bind to the <see cref="P:System.Web.UI.WebControls.MenuItem.Enabled" /> property of a <see cref="T:System.Web.UI.WebControls.MenuItem" /> object to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object is applied. </summary>
		/// <returns>The name of the field to bind to the <see cref="P:System.Web.UI.WebControls.MenuItem.Enabled" /> of a <see cref="T:System.Web.UI.WebControls.MenuItem" /> to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> is applied. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17001060 RID: 4192
		// (get) Token: 0x060037DE RID: 14302 RVA: 0x000B62B0 File Offset: 0x000B44B0
		// (set) Token: 0x060037DF RID: 14303 RVA: 0x000B62DD File Offset: 0x000B44DD
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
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

		/// <summary>Gets or sets the string that specifies the display format for the text of a menu item to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object is applied.</summary>
		/// <returns>A formatting string that specifies the display format for the text of a menu item to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> is applied. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17001061 RID: 4193
		// (get) Token: 0x060037E0 RID: 14304 RVA: 0x000B62F0 File Offset: 0x000B44F0
		// (set) Token: 0x060037E1 RID: 14305 RVA: 0x000B631D File Offset: 0x000B451D
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("Databindings")]
		[WebSysDescription("MenuItemBinding_FormatString")]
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

		/// <summary>Gets or sets the URL to an image that is displayed next to the text of a menu item to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object is applied.</summary>
		/// <returns>The URL to an image that is displayed next to the text of a menu item to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> is applied. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17001062 RID: 4194
		// (get) Token: 0x060037E2 RID: 14306 RVA: 0x000B6330 File Offset: 0x000B4530
		// (set) Token: 0x060037E3 RID: 14307 RVA: 0x000B635D File Offset: 0x000B455D
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("MenuItemBinding_ImageUrl")]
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

		/// <summary>Gets or sets the name of the field from the data source to bind to the <see cref="P:System.Web.UI.WebControls.MenuItem.ImageUrl" /> property of a <see cref="T:System.Web.UI.WebControls.MenuItem" /> object to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object is applied.</summary>
		/// <returns>The name of the field to bind to the <see cref="P:System.Web.UI.WebControls.MenuItem.ImageUrl" /> of a <see cref="T:System.Web.UI.WebControls.MenuItem" /> to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> is applied. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17001063 RID: 4195
		// (get) Token: 0x060037E4 RID: 14308 RVA: 0x000B6370 File Offset: 0x000B4570
		// (set) Token: 0x060037E5 RID: 14309 RVA: 0x000B639D File Offset: 0x000B459D
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Databindings")]
		[WebSysDescription("MenuItemBinding_ImageUrlField")]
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

		/// <summary>Gets or sets the URL to link to when a menu item to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object is applied is clicked.</summary>
		/// <returns>The URL to link to when a menu item to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> is applied is clicked. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17001064 RID: 4196
		// (get) Token: 0x060037E6 RID: 14310 RVA: 0x000B63B0 File Offset: 0x000B45B0
		// (set) Token: 0x060037E7 RID: 14311 RVA: 0x000B63DD File Offset: 0x000B45DD
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("MenuItemBinding_NavigateUrl")]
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

		/// <summary>Gets or sets the name of the field from the data source to bind to the <see cref="P:System.Web.UI.WebControls.MenuItem.NavigateUrl" /> property of a <see cref="T:System.Web.UI.WebControls.MenuItem" /> object to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object is applied.</summary>
		/// <returns>The name of the field from the data source to bind to the <see cref="P:System.Web.UI.WebControls.MenuItem.NavigateUrl" /> of a <see cref="T:System.Web.UI.WebControls.MenuItem" /> to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> is applied. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17001065 RID: 4197
		// (get) Token: 0x060037E8 RID: 14312 RVA: 0x000B63F0 File Offset: 0x000B45F0
		// (set) Token: 0x060037E9 RID: 14313 RVA: 0x000B641D File Offset: 0x000B461D
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Databindings")]
		[WebSysDescription("MenuItemBinding_NavigateUrlField")]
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

		/// <summary>Gets or sets the URL to an image that indicates the presence of a dynamic submenu for a menu item to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object is applied.</summary>
		/// <returns>The URL to an image that indicates the presence of a dynamic submenu for a menu item to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> is applied.</returns>
		// Token: 0x17001066 RID: 4198
		// (get) Token: 0x060037EA RID: 14314 RVA: 0x000B6430 File Offset: 0x000B4630
		// (set) Token: 0x060037EB RID: 14315 RVA: 0x000B645D File Offset: 0x000B465D
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("MenuItemBinding_PopOutImageUrl")]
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

		/// <summary>Gets or sets the name of the field from the data source to bind to the <see cref="P:System.Web.UI.WebControls.MenuItem.PopOutImageUrl" /> property of a <see cref="T:System.Web.UI.WebControls.MenuItem" /> object to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object is applied.</summary>
		/// <returns>The name of the field from the data source to bind to the <see cref="P:System.Web.UI.WebControls.MenuItem.PopOutImageUrl" /> property of a <see cref="T:System.Web.UI.WebControls.MenuItem" /> object to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object is applied. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17001067 RID: 4199
		// (get) Token: 0x060037EC RID: 14316 RVA: 0x000B6470 File Offset: 0x000B4670
		// (set) Token: 0x060037ED RID: 14317 RVA: 0x000B649D File Offset: 0x000B469D
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Databindings")]
		[WebSysDescription("MenuItemBinding_PopOutImageUrlField")]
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

		/// <summary>Gets or sets a value that indicates whether the menu item to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object is applied can be selected, or is "clickable."</summary>
		/// <returns>
		///     <see langword="true" /> if the menu item to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> is applied is selectable; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001068 RID: 4200
		// (get) Token: 0x060037EE RID: 14318 RVA: 0x000B64B0 File Offset: 0x000B46B0
		// (set) Token: 0x060037EF RID: 14319 RVA: 0x000B64D9 File Offset: 0x000B46D9
		[DefaultValue(true)]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("MenuItemBinding_Selectable")]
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

		/// <summary>Gets or sets the name of the field from the data source to bind to the <see cref="P:System.Web.UI.WebControls.MenuItem.Selectable" /> property of a <see cref="T:System.Web.UI.WebControls.MenuItem" /> object to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object is applied.</summary>
		/// <returns>The name of the field to bind to the <see cref="P:System.Web.UI.WebControls.MenuItem.Selectable" /> of a <see cref="T:System.Web.UI.WebControls.MenuItem" /> to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> is applied. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17001069 RID: 4201
		// (get) Token: 0x060037F0 RID: 14320 RVA: 0x000B64F4 File Offset: 0x000B46F4
		// (set) Token: 0x060037F1 RID: 14321 RVA: 0x000B6521 File Offset: 0x000B4721
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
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

		/// <summary>Gets or sets the URL to an image displayed below the text of a menu item (to separate it from other menu items) for a menu item to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object is applied.</summary>
		/// <returns>The URL to an image displayed below the text of a menu item for a menu item to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> is applied.</returns>
		// Token: 0x1700106A RID: 4202
		// (get) Token: 0x060037F2 RID: 14322 RVA: 0x000B6534 File Offset: 0x000B4734
		// (set) Token: 0x060037F3 RID: 14323 RVA: 0x000B6561 File Offset: 0x000B4761
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("MenuItemBinding_SeparatorImageUrl")]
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

		/// <summary>Gets or sets the name of the field from the data source to bind to the <see cref="P:System.Web.UI.WebControls.MenuItem.SeparatorImageUrl" /> property of a <see cref="T:System.Web.UI.WebControls.MenuItem" /> object to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object is applied.</summary>
		/// <returns>The name of the field from the data source to bind to the <see cref="P:System.Web.UI.WebControls.MenuItem.SeparatorImageUrl" /> of a <see cref="T:System.Web.UI.WebControls.MenuItem" /> to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> is applied. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x1700106B RID: 4203
		// (get) Token: 0x060037F4 RID: 14324 RVA: 0x000B6574 File Offset: 0x000B4774
		// (set) Token: 0x060037F5 RID: 14325 RVA: 0x000B65A1 File Offset: 0x000B47A1
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Databindings")]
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

		/// <summary>Gets or sets the target window or frame in which to display the Web page content associated with a menu item to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object is applied.</summary>
		/// <returns>The target window or frame in which to display the linked Web page content. The default value is an empty string (""), which refreshes the window or frame with focus.</returns>
		// Token: 0x1700106C RID: 4204
		// (get) Token: 0x060037F6 RID: 14326 RVA: 0x000B65B4 File Offset: 0x000B47B4
		// (set) Token: 0x060037F7 RID: 14327 RVA: 0x000B65E1 File Offset: 0x000B47E1
		[DefaultValue("")]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("MenuItemBinding_Target")]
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

		/// <summary>Gets or sets the name of the field from the data source to bind to the <see cref="P:System.Web.UI.WebControls.MenuItem.Target" /> property of a <see cref="T:System.Web.UI.WebControls.MenuItem" /> object to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object is applied.</summary>
		/// <returns>The name of the field to bind to the <see cref="P:System.Web.UI.WebControls.MenuItem.Target" /> of a <see cref="T:System.Web.UI.WebControls.MenuItem" /> to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> is applied. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x1700106D RID: 4205
		// (get) Token: 0x060037F8 RID: 14328 RVA: 0x000B65F4 File Offset: 0x000B47F4
		// (set) Token: 0x060037F9 RID: 14329 RVA: 0x000B6621 File Offset: 0x000B4821
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Databindings")]
		[WebSysDescription("MenuItemBinding_TargetField")]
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

		/// <summary>Gets or sets the text displayed for the menu item to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object is applied.</summary>
		/// <returns>The text displayed for the menu item to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> is applied. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x1700106E RID: 4206
		// (get) Token: 0x060037FA RID: 14330 RVA: 0x000B6634 File Offset: 0x000B4834
		// (set) Token: 0x060037FB RID: 14331 RVA: 0x000B6675 File Offset: 0x000B4875
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("MenuItemBinding_Text")]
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

		/// <summary>Gets or sets the name of the field from the data source to bind to the <see cref="P:System.Web.UI.WebControls.MenuItem.Text" /> property of a <see cref="T:System.Web.UI.WebControls.MenuItem" /> object to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object is applied.</summary>
		/// <returns>The name of the field from the data source to bind to the <see cref="P:System.Web.UI.WebControls.MenuItem.Text" /> of a <see cref="T:System.Web.UI.WebControls.MenuItem" /> to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> is applied. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x1700106F RID: 4207
		// (get) Token: 0x060037FC RID: 14332 RVA: 0x000B6688 File Offset: 0x000B4888
		// (set) Token: 0x060037FD RID: 14333 RVA: 0x000B66B5 File Offset: 0x000B48B5
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Databindings")]
		[WebSysDescription("MenuItemBinding_TextField")]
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

		/// <summary>Gets or sets the ToolTip text for a menu item to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object is applied.</summary>
		/// <returns>The ToolTip text for a menu item to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> is applied. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17001070 RID: 4208
		// (get) Token: 0x060037FE RID: 14334 RVA: 0x000B66C8 File Offset: 0x000B48C8
		// (set) Token: 0x060037FF RID: 14335 RVA: 0x000B66F5 File Offset: 0x000B48F5
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("MenuItemBinding_ToolTip")]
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

		/// <summary>Gets or sets the name of the field from the data source to bind to the <see cref="P:System.Web.UI.WebControls.MenuItem.ToolTip" /> property of a <see cref="T:System.Web.UI.WebControls.MenuItem" /> object to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object is applied.</summary>
		/// <returns>The name of the field to bind to the <see cref="P:System.Web.UI.WebControls.MenuItem.ToolTip" /> of a <see cref="T:System.Web.UI.WebControls.MenuItem" /> to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> is applied. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17001071 RID: 4209
		// (get) Token: 0x06003800 RID: 14336 RVA: 0x000B6708 File Offset: 0x000B4908
		// (set) Token: 0x06003801 RID: 14337 RVA: 0x000B6735 File Offset: 0x000B4935
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Databindings")]
		[WebSysDescription("MenuItemBinding_ToolTipField")]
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

		/// <summary>Gets or sets a nondisplayed value used to store any additional data about a menu item to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object is applied, such as data used for handling postback events.</summary>
		/// <returns>Supplemental data about a menu item to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> is applied; this data is not displayed. The default value is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17001072 RID: 4210
		// (get) Token: 0x06003802 RID: 14338 RVA: 0x000B6748 File Offset: 0x000B4948
		// (set) Token: 0x06003803 RID: 14339 RVA: 0x000B6789 File Offset: 0x000B4989
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("DefaultProperties")]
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

		/// <summary>Gets or sets the name of the field from the data source to bind to the <see cref="P:System.Web.UI.WebControls.MenuItem.Value" /> property of a <see cref="T:System.Web.UI.WebControls.MenuItem" /> object to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object is applied.</summary>
		/// <returns>The name of the field to bind to the <see cref="P:System.Web.UI.WebControls.MenuItem.Value" /> of a <see cref="T:System.Web.UI.WebControls.MenuItem" /> to which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> is applied. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17001073 RID: 4211
		// (get) Token: 0x06003804 RID: 14340 RVA: 0x000B679C File Offset: 0x000B499C
		// (set) Token: 0x06003805 RID: 14341 RVA: 0x000B67C9 File Offset: 0x000B49C9
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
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

		// Token: 0x17001074 RID: 4212
		// (get) Token: 0x06003806 RID: 14342 RVA: 0x000B67DC File Offset: 0x000B49DC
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

		// Token: 0x06003807 RID: 14343 RVA: 0x000B680A File Offset: 0x000B4A0A
		internal void SetDirty()
		{
			this.ViewState.SetDirty(true);
		}

		/// <summary>Returns a string that represents the current object.</summary>
		/// <returns>A string that represents the current object.</returns>
		// Token: 0x06003808 RID: 14344 RVA: 0x000B6818 File Offset: 0x000B4A18
		public override string ToString()
		{
			if (!string.IsNullOrEmpty(this.DataMember))
			{
				return this.DataMember;
			}
			return SR.GetString("TreeNodeBinding_EmptyBindingText");
		}

		/// <summary>Creates a copy of the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object.</summary>
		/// <returns>An <see cref="T:System.Object" /> that represents a copy of the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" />.</returns>
		// Token: 0x06003809 RID: 14345 RVA: 0x000B6838 File Offset: 0x000B4A38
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

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object is saving changes to its view state.</summary>
		/// <returns>
		///     <see langword="true" /> if the control is marked to save its state; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001075 RID: 4213
		// (get) Token: 0x0600380A RID: 14346 RVA: 0x000B6960 File Offset: 0x000B4B60
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this._isTrackingViewState;
			}
		}

		/// <summary>Loads the node's previously saved view state.</summary>
		/// <param name="state">An <see cref="T:System.Object" /> that contains the saved view state values.</param>
		// Token: 0x0600380B RID: 14347 RVA: 0x000B6968 File Offset: 0x000B4B68
		void IStateManager.LoadViewState(object state)
		{
			if (state != null)
			{
				((IStateManager)this.ViewState).LoadViewState(state);
			}
		}

		/// <summary>Saves the view state changes to an <see cref="T:System.Object" />.</summary>
		/// <returns>An <see cref="T:System.Object" /> that contains the view state changes.</returns>
		// Token: 0x0600380C RID: 14348 RVA: 0x000B6979 File Offset: 0x000B4B79
		object IStateManager.SaveViewState()
		{
			if (this._viewState != null)
			{
				return ((IStateManager)this._viewState).SaveViewState();
			}
			return null;
		}

		/// <summary>Instructs the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object to track changes to its view state.</summary>
		// Token: 0x0600380D RID: 14349 RVA: 0x000B6990 File Offset: 0x000B4B90
		void IStateManager.TrackViewState()
		{
			this._isTrackingViewState = true;
			if (this._viewState != null)
			{
				((IStateManager)this._viewState).TrackViewState();
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.IDataSourceViewSchemaAccessor.DataSourceViewSchema" />.</summary>
		// Token: 0x17001076 RID: 4214
		// (get) Token: 0x0600380E RID: 14350 RVA: 0x000B69AC File Offset: 0x000B4BAC
		// (set) Token: 0x0600380F RID: 14351 RVA: 0x000B69BE File Offset: 0x000B4BBE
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

		// Token: 0x0400226C RID: 8812
		private bool _isTrackingViewState;

		// Token: 0x0400226D RID: 8813
		private StateBag _viewState;
	}
}
