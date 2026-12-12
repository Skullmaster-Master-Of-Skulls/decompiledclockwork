using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Serves as the base class for custom ASP.NET Web Parts controls, adding to the base <see cref="T:System.Web.UI.WebControls.WebParts.Part" /> class features some additional user interface (UI) properties, the ability to create connections, and personalization behavior. </summary>
	// Token: 0x02000576 RID: 1398
	[Designer("System.Web.UI.Design.WebControls.WebParts.WebPartDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public abstract class WebPart : Part, IWebPart, IWebActionable, IWebEditable
	{
		/// <summary>Initializes the class for use by an inherited class instance. This constructor can only be called by an inherited class.</summary>
		// Token: 0x060046D4 RID: 18132 RVA: 0x000E9D90 File Offset: 0x000E7F90
		protected WebPart()
		{
			this._allowClose = true;
			this._allowConnect = true;
			this._allowEdit = true;
			this._allowHide = true;
			this._allowMinimize = true;
			this._allowZoneChange = true;
			this._chromeState = PartChromeState.Normal;
			this._exportMode = WebPartExportMode.None;
			this._helpMode = WebPartHelpMode.Navigate;
			this._isStatic = true;
			this._isStandalone = true;
		}

		/// <summary>Gets or sets a value indicating whether an end user can close a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control on a Web page.</summary>
		/// <returns>
		///     <see langword="true" /> if the control can be closed on a Web page; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x170014D2 RID: 5330
		// (get) Token: 0x060046D5 RID: 18133 RVA: 0x000E9DF0 File Offset: 0x000E7FF0
		// (set) Token: 0x060046D6 RID: 18134 RVA: 0x000E9DF8 File Offset: 0x000E7FF8
		[DefaultValue(true)]
		[Personalizable(PersonalizationScope.Shared)]
		[Themeable(false)]
		[WebCategory("WebPartBehavior")]
		[WebSysDescription("WebPart_AllowClose")]
		public virtual bool AllowClose
		{
			get
			{
				return this._allowClose;
			}
			set
			{
				this._allowClose = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control allows other controls to form connections with it.</summary>
		/// <returns>A Boolean value that indicates whether connections can be formed with the control. The default is <see langword="true" />.</returns>
		// Token: 0x170014D3 RID: 5331
		// (get) Token: 0x060046D7 RID: 18135 RVA: 0x000E9E01 File Offset: 0x000E8001
		// (set) Token: 0x060046D8 RID: 18136 RVA: 0x000E9E09 File Offset: 0x000E8009
		[DefaultValue(true)]
		[Personalizable(PersonalizationScope.Shared)]
		[Themeable(false)]
		[WebCategory("WebPartBehavior")]
		[WebSysDescription("WebPart_AllowConnect")]
		public virtual bool AllowConnect
		{
			get
			{
				return this._allowConnect;
			}
			set
			{
				this._allowConnect = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether an end user can modify a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control through the user interface (UI) provided by one or more <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control can be modified; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x170014D4 RID: 5332
		// (get) Token: 0x060046D9 RID: 18137 RVA: 0x000E9E12 File Offset: 0x000E8012
		// (set) Token: 0x060046DA RID: 18138 RVA: 0x000E9E1A File Offset: 0x000E801A
		[DefaultValue(true)]
		[Personalizable(PersonalizationScope.Shared)]
		[Themeable(false)]
		[WebCategory("WebPartBehavior")]
		[WebSysDescription("WebPart_AllowEdit")]
		public virtual bool AllowEdit
		{
			get
			{
				return this._allowEdit;
			}
			set
			{
				this._allowEdit = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether end users are allowed to hide a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control can be hidden; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x170014D5 RID: 5333
		// (get) Token: 0x060046DB RID: 18139 RVA: 0x000E9E23 File Offset: 0x000E8023
		// (set) Token: 0x060046DC RID: 18140 RVA: 0x000E9E2B File Offset: 0x000E802B
		[DefaultValue(true)]
		[Personalizable(PersonalizationScope.Shared)]
		[Themeable(false)]
		[WebCategory("WebPartBehavior")]
		[WebSysDescription("WebPart_AllowHide")]
		public virtual bool AllowHide
		{
			get
			{
				return this._allowHide;
			}
			set
			{
				this._allowHide = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether end users can minimize a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control can be minimized; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x170014D6 RID: 5334
		// (get) Token: 0x060046DD RID: 18141 RVA: 0x000E9E34 File Offset: 0x000E8034
		// (set) Token: 0x060046DE RID: 18142 RVA: 0x000E9E3C File Offset: 0x000E803C
		[DefaultValue(true)]
		[Personalizable(PersonalizationScope.Shared)]
		[Themeable(false)]
		[WebCategory("WebPartBehavior")]
		[WebSysDescription("WebPart_AllowMinimize")]
		public virtual bool AllowMinimize
		{
			get
			{
				return this._allowMinimize;
			}
			set
			{
				this._allowMinimize = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether a user can move a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control between <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> zones.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control can move between zones; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x170014D7 RID: 5335
		// (get) Token: 0x060046DF RID: 18143 RVA: 0x000E9E45 File Offset: 0x000E8045
		// (set) Token: 0x060046E0 RID: 18144 RVA: 0x000E9E4D File Offset: 0x000E804D
		[DefaultValue(true)]
		[Personalizable(PersonalizationScope.Shared)]
		[Themeable(false)]
		[WebCategory("WebPartBehavior")]
		[WebSysDescription("WebPart_AllowZoneChange")]
		public virtual bool AllowZoneChange
		{
			get
			{
				return this._allowZoneChange;
			}
			set
			{
				this._allowZoneChange = value;
			}
		}

		/// <summary>Gets or sets an arbitrary string to determine whether a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control is authorized to be added to a page. </summary>
		/// <returns>A string that authorizes a control to be added to a Web page. The default value is an empty string ("").</returns>
		// Token: 0x170014D8 RID: 5336
		// (get) Token: 0x060046E1 RID: 18145 RVA: 0x000E9E56 File Offset: 0x000E8056
		// (set) Token: 0x060046E2 RID: 18146 RVA: 0x000E9E6C File Offset: 0x000E806C
		[DefaultValue("")]
		[Personalizable(PersonalizationScope.Shared)]
		[Themeable(false)]
		[WebCategory("WebPartBehavior")]
		[WebSysDescription("WebPart_AuthorizationFilter")]
		public virtual string AuthorizationFilter
		{
			get
			{
				if (this._authorizationFilter == null)
				{
					return string.Empty;
				}
				return this._authorizationFilter;
			}
			set
			{
				this._authorizationFilter = value;
			}
		}

		/// <summary>Gets or sets the URL to an image that represents a Web Parts control in a catalog of controls. </summary>
		/// <returns>A string that represents the URL to an image used to represent the control in a catalog. The default value is an empty string ("").</returns>
		/// <exception cref="T:System.ArgumentException">The internal validation system has determined that the URL might contain script attacks.</exception>
		// Token: 0x170014D9 RID: 5337
		// (get) Token: 0x060046E3 RID: 18147 RVA: 0x000E9E75 File Offset: 0x000E8075
		// (set) Token: 0x060046E4 RID: 18148 RVA: 0x000E9E8B File Offset: 0x000E808B
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebCategory("WebPartAppearance")]
		[Personalizable(PersonalizationScope.Shared)]
		[WebSysDescription("WebPart_CatalogIconImageUrl")]
		public virtual string CatalogIconImageUrl
		{
			get
			{
				if (this._catalogIconImageUrl == null)
				{
					return string.Empty;
				}
				return this._catalogIconImageUrl;
			}
			set
			{
				if (CrossSiteScriptingValidation.IsDangerousUrl(value))
				{
					throw new ArgumentException(SR.GetString("WebPart_BadUrl", new object[] { value }), "value");
				}
				this._catalogIconImageUrl = value;
			}
		}

		/// <summary>Gets or sets whether a part control is in a minimized or normal state.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.WebParts.PartChromeState" /> values. The default is <see cref="F:System.Web.UI.WebControls.WebParts.PartChromeState.Normal" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value specified is not one of the <see cref="T:System.Web.UI.WebControls.WebParts.PartChromeState" /> values. </exception>
		// Token: 0x170014DA RID: 5338
		// (get) Token: 0x060046E5 RID: 18149 RVA: 0x000E9EBB File Offset: 0x000E80BB
		// (set) Token: 0x060046E6 RID: 18150 RVA: 0x000E9EC3 File Offset: 0x000E80C3
		[Personalizable]
		public override PartChromeState ChromeState
		{
			get
			{
				return this._chromeState;
			}
			set
			{
				if (value < PartChromeState.Normal || value > PartChromeState.Minimized)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._chromeState = value;
			}
		}

		/// <summary>Gets or sets the type of border that frames a Web Parts control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.WebParts.PartChromeType" /> values. The default is <see cref="F:System.Web.UI.WebControls.WebParts.PartChromeType.Default" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value is not one of the <see cref="T:System.Web.UI.WebControls.WebParts.PartChromeType" /> values. </exception>
		// Token: 0x170014DB RID: 5339
		// (get) Token: 0x060046E7 RID: 18151 RVA: 0x000E9EDF File Offset: 0x000E80DF
		// (set) Token: 0x060046E8 RID: 18152 RVA: 0x000E9EE7 File Offset: 0x000E80E7
		[Personalizable]
		public override PartChromeType ChromeType
		{
			get
			{
				return base.ChromeType;
			}
			set
			{
				base.ChromeType = value;
			}
		}

		/// <summary>Gets an error message to display to users if errors occur during the connection process.</summary>
		/// <returns>A string that contains the error message.</returns>
		// Token: 0x170014DC RID: 5340
		// (get) Token: 0x060046E9 RID: 18153 RVA: 0x000E9EF0 File Offset: 0x000E80F0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string ConnectErrorMessage
		{
			get
			{
				if (this._connectErrorMessage == null)
				{
					return string.Empty;
				}
				return this._connectErrorMessage;
			}
		}

		/// <summary>Gets or sets a brief phrase that summarizes what the part control does, for use in ToolTips and catalogs of part controls.</summary>
		/// <returns>A string that briefly summarizes the part control's functionality. The default value is an empty string ("").</returns>
		// Token: 0x170014DD RID: 5341
		// (get) Token: 0x060046EA RID: 18154 RVA: 0x000E9F06 File Offset: 0x000E8106
		// (set) Token: 0x060046EB RID: 18155 RVA: 0x000E9F0E File Offset: 0x000E810E
		[Personalizable(PersonalizationScope.Shared)]
		public override string Description
		{
			get
			{
				return base.Description;
			}
			set
			{
				base.Description = value;
			}
		}

		/// <summary>Gets or sets the horizontal direction that content flows within the control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ContentDirection" /> that indicates the horizontal direction content will flow.</returns>
		// Token: 0x170014DE RID: 5342
		// (get) Token: 0x060046EC RID: 18156 RVA: 0x000E1A58 File Offset: 0x000DFC58
		// (set) Token: 0x060046ED RID: 18157 RVA: 0x000E1A60 File Offset: 0x000DFC60
		[Personalizable]
		public override ContentDirection Direction
		{
			get
			{
				return base.Direction;
			}
			set
			{
				base.Direction = value;
			}
		}

		/// <summary>Gets a string that contains the full title text actually displayed in the title bar of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control instance.</summary>
		/// <returns>A string that represents the complete, displayed title of the control. The default value is an empty string ("").</returns>
		// Token: 0x170014DF RID: 5343
		// (get) Token: 0x060046EE RID: 18158 RVA: 0x000E9F18 File Offset: 0x000E8118
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string DisplayTitle
		{
			get
			{
				if (this._webPartManager != null)
				{
					return this._webPartManager.GetDisplayTitle(this);
				}
				string text = this.Title;
				if (string.IsNullOrEmpty(text))
				{
					text = SR.GetString("Part_Untitled");
				}
				return text;
			}
		}

		/// <summary>Gets or sets whether all, some, or none of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control's properties can be exported. </summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartExportMode" /> values. The default is <see cref="F:System.Web.UI.WebControls.WebParts.WebPartExportMode.None" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value specified is not one of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartExportMode" /> values.</exception>
		/// <exception cref="T:System.InvalidOperationException">The control is already loaded and the personalization scope of the control is set to the <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.User" /> scope.</exception>
		// Token: 0x170014E0 RID: 5344
		// (get) Token: 0x060046EF RID: 18159 RVA: 0x000E9F55 File Offset: 0x000E8155
		// (set) Token: 0x060046F0 RID: 18160 RVA: 0x000E9F60 File Offset: 0x000E8160
		[DefaultValue(WebPartExportMode.None)]
		[Personalizable(PersonalizationScope.Shared)]
		[Themeable(false)]
		[WebCategory("WebPartBehavior")]
		[WebSysDescription("WebPart_ExportMode")]
		public virtual WebPartExportMode ExportMode
		{
			get
			{
				return this._exportMode;
			}
			set
			{
				if (base.ControlState >= ControlState.Loaded && (this.WebPartManager == null || (this.WebPartManager.Personalization.Scope == PersonalizationScope.User && this.IsShared)))
				{
					throw new InvalidOperationException(SR.GetString("WebPart_CantSetExportMode"));
				}
				if (value < WebPartExportMode.None || value > WebPartExportMode.NonSensitiveData)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._exportMode = value;
			}
		}

		/// <summary>Gets a value that indicates whether a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control has any user personalization data associated with it.</summary>
		/// <returns>A Boolean value that indicates whether the control has any user personalization data.</returns>
		// Token: 0x170014E1 RID: 5345
		// (get) Token: 0x060046F1 RID: 18161 RVA: 0x000E9FC2 File Offset: 0x000E81C2
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool HasUserData
		{
			get
			{
				return this._hasUserData;
			}
		}

		/// <summary>Gets a value that indicates whether a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control has any shared personalization data associated with it.</summary>
		/// <returns>A Boolean value that indicates whether the control has shared personalization data.</returns>
		// Token: 0x170014E2 RID: 5346
		// (get) Token: 0x060046F2 RID: 18162 RVA: 0x000E9FCA File Offset: 0x000E81CA
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool HasSharedData
		{
			get
			{
				return this._hasSharedData;
			}
		}

		/// <summary>Gets or sets the height of a zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Unit" /> object that indicates the height of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZone" />. The default type of a <see cref="T:System.Web.UI.WebControls.Unit" /> is pixels, as indicated by the <see cref="P:System.Web.UI.WebControls.Unit.Type" /> property.</returns>
		// Token: 0x170014E3 RID: 5347
		// (get) Token: 0x060046F3 RID: 18163 RVA: 0x000E1A83 File Offset: 0x000DFC83
		// (set) Token: 0x060046F4 RID: 18164 RVA: 0x000E1A8B File Offset: 0x000DFC8B
		[Personalizable]
		public override Unit Height
		{
			get
			{
				return base.Height;
			}
			set
			{
				base.Height = value;
			}
		}

		/// <summary>Gets or sets the type of user interface (UI) used to display Help content for a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartHelpMode" /> values. The default is <see cref="F:System.Web.UI.WebControls.WebParts.WebPartHelpMode.Modal" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value specified is not one of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartHelpMode" /> values.</exception>
		// Token: 0x170014E4 RID: 5348
		// (get) Token: 0x060046F5 RID: 18165 RVA: 0x000E9FD2 File Offset: 0x000E81D2
		// (set) Token: 0x060046F6 RID: 18166 RVA: 0x000E9FDA File Offset: 0x000E81DA
		[DefaultValue(WebPartHelpMode.Navigate)]
		[Personalizable(PersonalizationScope.Shared)]
		[Themeable(false)]
		[WebCategory("WebPartBehavior")]
		[WebSysDescription("WebPart_HelpMode")]
		public virtual WebPartHelpMode HelpMode
		{
			get
			{
				return this._helpMode;
			}
			set
			{
				if (value < WebPartHelpMode.Modal || value > WebPartHelpMode.Navigate)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._helpMode = value;
			}
		}

		/// <summary>Gets or sets the URL to a Help file for a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <returns>A string that represents the URL to a Help file. The default value is an empty string ("").</returns>
		/// <exception cref="T:System.ArgumentException">The internal validation system has determined that the URL might contain script attacks.</exception>
		// Token: 0x170014E5 RID: 5349
		// (get) Token: 0x060046F7 RID: 18167 RVA: 0x000E9FF6 File Offset: 0x000E81F6
		// (set) Token: 0x060046F8 RID: 18168 RVA: 0x000EA00C File Offset: 0x000E820C
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[Personalizable(PersonalizationScope.Shared)]
		[Themeable(false)]
		[WebCategory("WebPartBehavior")]
		[WebSysDescription("WebPart_HelpUrl")]
		public virtual string HelpUrl
		{
			get
			{
				if (this._helpUrl == null)
				{
					return string.Empty;
				}
				return this._helpUrl;
			}
			set
			{
				if (CrossSiteScriptingValidation.IsDangerousUrl(value))
				{
					throw new ArgumentException(SR.GetString("WebPart_BadUrl", new object[] { value }), "value");
				}
				this._helpUrl = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control is displayed on a Web page.</summary>
		/// <returns>
		///     <see langword="false" /> if the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control is displayed on a Web page; otherwise, <see langword="true" />. The default value is <see langword="false" />.</returns>
		// Token: 0x170014E6 RID: 5350
		// (get) Token: 0x060046F9 RID: 18169 RVA: 0x000EA03C File Offset: 0x000E823C
		// (set) Token: 0x060046FA RID: 18170 RVA: 0x000EA044 File Offset: 0x000E8244
		[DefaultValue(false)]
		[Personalizable]
		[Themeable(false)]
		[WebCategory("WebPartAppearance")]
		[WebSysDescription("WebPart_Hidden")]
		public virtual bool Hidden
		{
			get
			{
				return this._hidden;
			}
			set
			{
				this._hidden = value;
			}
		}

		/// <summary>Gets a value that indicates whether a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control is currently closed on a Web Parts page.</summary>
		/// <returns>A Boolean value that indicates whether the control is closed.</returns>
		// Token: 0x170014E7 RID: 5351
		// (get) Token: 0x060046FB RID: 18171 RVA: 0x000EA04D File Offset: 0x000E824D
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsClosed
		{
			get
			{
				return this._isClosed;
			}
		}

		// Token: 0x170014E8 RID: 5352
		// (get) Token: 0x060046FC RID: 18172 RVA: 0x000EA055 File Offset: 0x000E8255
		internal bool IsOrphaned
		{
			get
			{
				return this.Zone == null && !this.IsClosed;
			}
		}

		/// <summary>Gets or sets an error message that is used if errors occur when a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control is imported.</summary>
		/// <returns>A string that contains the error message. The default value is a standard error message supplied by the Web Parts control set. </returns>
		// Token: 0x170014E9 RID: 5353
		// (get) Token: 0x060046FD RID: 18173 RVA: 0x000EA06A File Offset: 0x000E826A
		// (set) Token: 0x060046FE RID: 18174 RVA: 0x000EA085 File Offset: 0x000E8285
		[Localizable(true)]
		[WebCategory("WebPartAppearance")]
		[WebSysDefaultValue("WebPart_DefaultImportErrorMessage")]
		[Personalizable(PersonalizationScope.Shared)]
		[WebSysDescription("WebPart_ImportErrorMessage")]
		public virtual string ImportErrorMessage
		{
			get
			{
				if (this._importErrorMessage == null)
				{
					return SR.GetString("WebPart_DefaultImportErrorMessage");
				}
				return this._importErrorMessage;
			}
			set
			{
				this._importErrorMessage = value;
			}
		}

		/// <summary>Gets a value that indicates whether a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control is shared, meaning that it is visible to all users of a Web Parts page.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control has shared user visibility on a Web page; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x170014EA RID: 5354
		// (get) Token: 0x060046FF RID: 18175 RVA: 0x000EA08E File Offset: 0x000E828E
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsShared
		{
			get
			{
				return this._isShared;
			}
		}

		/// <summary>Gets a value that indicates whether a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control is standalone, meaning that it is not contained within a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> zone.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control is not contained in a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> zone; otherwise, <see langword="false" />. </returns>
		// Token: 0x170014EB RID: 5355
		// (get) Token: 0x06004700 RID: 18176 RVA: 0x000EA096 File Offset: 0x000E8296
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsStandalone
		{
			get
			{
				return this._isStandalone;
			}
		}

		/// <summary>Gets a value that indicates whether a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control is a static control, which means the control is declared in the markup of a Web Parts page and not added to the page programmatically.</summary>
		/// <returns>A Boolean value that indicates whether the control is static.</returns>
		// Token: 0x170014EC RID: 5356
		// (get) Token: 0x06004701 RID: 18177 RVA: 0x000EA09E File Offset: 0x000E829E
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsStatic
		{
			get
			{
				return this._isStatic;
			}
		}

		/// <summary>Gets a string that is concatenated with the <see cref="P:System.Web.UI.WebControls.WebParts.WebPart.Title" /> property value to form a complete title for a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control. </summary>
		/// <returns>A string that serves as a subtitle for the control. The default value is an empty string ("").</returns>
		// Token: 0x170014ED RID: 5357
		// (get) Token: 0x06004702 RID: 18178 RVA: 0x0002871A File Offset: 0x0002691A
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Localizable(true)]
		public virtual string Subtitle
		{
			get
			{
				return string.Empty;
			}
		}

		/// <summary>Gets or sets the title of a part control.</summary>
		/// <returns>A string that represents the title of the part control. The default value is an empty string ("").</returns>
		// Token: 0x170014EE RID: 5358
		// (get) Token: 0x06004703 RID: 18179 RVA: 0x000EA0A6 File Offset: 0x000E82A6
		// (set) Token: 0x06004704 RID: 18180 RVA: 0x000EA0AE File Offset: 0x000E82AE
		[Personalizable]
		public override string Title
		{
			get
			{
				return base.Title;
			}
			set
			{
				base.Title = value;
			}
		}

		// Token: 0x170014EF RID: 5359
		// (get) Token: 0x06004705 RID: 18181 RVA: 0x000EA0B7 File Offset: 0x000E82B7
		internal string TitleBarID
		{
			get
			{
				return "WebPartTitle_" + this.ID;
			}
		}

		/// <summary>Gets or sets the URL to an image used to represent a Web Parts control in the control's title bar.</summary>
		/// <returns>A string that represents the URL to an image used to represent the control in its title bar. The default value is an empty string ("").</returns>
		/// <exception cref="T:System.ArgumentException">The internal validation system has determined that the URL might contain script attacks.</exception>
		// Token: 0x170014F0 RID: 5360
		// (get) Token: 0x06004706 RID: 18182 RVA: 0x000EA0C9 File Offset: 0x000E82C9
		// (set) Token: 0x06004707 RID: 18183 RVA: 0x000EA0DF File Offset: 0x000E82DF
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebCategory("WebPartAppearance")]
		[Personalizable(PersonalizationScope.Shared)]
		[WebSysDescription("WebPart_TitleIconImageUrl")]
		public virtual string TitleIconImageUrl
		{
			get
			{
				if (this._titleIconImageUrl == null)
				{
					return string.Empty;
				}
				return this._titleIconImageUrl;
			}
			set
			{
				if (CrossSiteScriptingValidation.IsDangerousUrl(value))
				{
					throw new ArgumentException(SR.GetString("WebPart_BadUrl", new object[] { value }), "value");
				}
				this._titleIconImageUrl = value;
			}
		}

		/// <summary>Gets or sets a URL to supplemental information about a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control. </summary>
		/// <returns>A string that represents a URL to more information about the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control. The default value is an empty string ("").</returns>
		/// <exception cref="T:System.ArgumentException">The internal validation system has determined that the URL might contain script attacks.</exception>
		// Token: 0x170014F1 RID: 5361
		// (get) Token: 0x06004708 RID: 18184 RVA: 0x000EA10F File Offset: 0x000E830F
		// (set) Token: 0x06004709 RID: 18185 RVA: 0x000EA125 File Offset: 0x000E8325
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[Personalizable(PersonalizationScope.Shared)]
		[Themeable(false)]
		[WebCategory("WebPartBehavior")]
		[WebSysDescription("WebPart_TitleUrl")]
		public virtual string TitleUrl
		{
			get
			{
				if (this._titleUrl == null)
				{
					return string.Empty;
				}
				return this._titleUrl;
			}
			set
			{
				if (CrossSiteScriptingValidation.IsDangerousUrl(value))
				{
					throw new ArgumentException(SR.GetString("WebPart_BadUrl", new object[] { value }), "value");
				}
				this._titleUrl = value;
			}
		}

		// Token: 0x170014F2 RID: 5362
		// (get) Token: 0x0600470A RID: 18186 RVA: 0x000EA155 File Offset: 0x000E8355
		internal Dictionary<ProviderConnectionPoint, int> TrackerCounter
		{
			get
			{
				if (this._trackerCounter == null)
				{
					this._trackerCounter = new Dictionary<ProviderConnectionPoint, int>();
				}
				return this._trackerCounter;
			}
		}

		/// <summary>Gets a collection of custom verbs associated with a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerbCollection" /> that contains custom <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> objects associated with a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control. The default value is <see cref="F:System.Web.UI.WebControls.WebParts.WebPartVerbCollection.Empty" />. </returns>
		// Token: 0x170014F3 RID: 5363
		// (get) Token: 0x0600470B RID: 18187 RVA: 0x000EA170 File Offset: 0x000E8370
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual WebPartVerbCollection Verbs
		{
			get
			{
				return WebPartVerbCollection.Empty;
			}
		}

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control to enable it to be edited by custom <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls.</summary>
		/// <returns>A <see cref="T:System.Object" /> that consists of the child control of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</returns>
		// Token: 0x170014F4 RID: 5364
		// (get) Token: 0x0600470C RID: 18188 RVA: 0x00004335 File Offset: 0x00002535
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual object WebBrowsableObject
		{
			get
			{
				return this;
			}
		}

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control associated with a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control instance. </summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> that is associated with a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</returns>
		// Token: 0x170014F5 RID: 5365
		// (get) Token: 0x0600470D RID: 18189 RVA: 0x000EA177 File Offset: 0x000E8377
		protected WebPartManager WebPartManager
		{
			get
			{
				return this._webPartManager;
			}
		}

		// Token: 0x170014F6 RID: 5366
		// (get) Token: 0x0600470E RID: 18190 RVA: 0x000EA17F File Offset: 0x000E837F
		internal string WholePartID
		{
			get
			{
				return "WebPart_" + this.ID;
			}
		}

		/// <summary>Gets or sets the width of the Web server control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Unit" /> that represents the width of the control. The default is <see cref="F:System.Web.UI.WebControls.Unit.Empty" />.</returns>
		// Token: 0x170014F7 RID: 5367
		// (get) Token: 0x0600470F RID: 18191 RVA: 0x000E1AD8 File Offset: 0x000DFCD8
		// (set) Token: 0x06004710 RID: 18192 RVA: 0x000E1AE0 File Offset: 0x000DFCE0
		[Personalizable]
		public override Unit Width
		{
			get
			{
				return base.Width;
			}
			set
			{
				base.Width = value;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> zone that currently contains a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> that currently contains a Web Parts control on a Web page. If a Web Parts control is currently closed on a page, the return value is <see langword="null" />.</returns>
		// Token: 0x170014F8 RID: 5368
		// (get) Token: 0x06004711 RID: 18193 RVA: 0x000EA194 File Offset: 0x000E8394
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public WebPartZoneBase Zone
		{
			get
			{
				if (this._zone == null)
				{
					string zoneID = this.ZoneID;
					if (!string.IsNullOrEmpty(zoneID) && this.WebPartManager != null)
					{
						WebPartZoneCollection zones = this.WebPartManager.Zones;
						if (zones != null)
						{
							this._zone = zones[zoneID];
						}
					}
				}
				return this._zone;
			}
		}

		// Token: 0x170014F9 RID: 5369
		// (get) Token: 0x06004712 RID: 18194 RVA: 0x000EA1E2 File Offset: 0x000E83E2
		// (set) Token: 0x06004713 RID: 18195 RVA: 0x000EA1EA File Offset: 0x000E83EA
		internal string ZoneID
		{
			get
			{
				return this._zoneID;
			}
			set
			{
				if (this.ZoneID != value)
				{
					this._zoneID = value;
					this._zone = null;
				}
			}
		}

		/// <summary>Gets the index position of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control within its zone.</summary>
		/// <returns>The numerical order of a control within its zone. The first control in a zone has an index value of zero.</returns>
		// Token: 0x170014FA RID: 5370
		// (get) Token: 0x06004714 RID: 18196 RVA: 0x000EA208 File Offset: 0x000E8408
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int ZoneIndex
		{
			get
			{
				return this._zoneIndex;
			}
		}

		/// <summary>Returns a collection of custom <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls that can be used to edit a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control when it is in edit mode.</summary>
		/// <returns>An <see cref="T:System.Web.UI.WebControls.WebParts.EditorPartCollection" /> that contains custom <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls associated with a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</returns>
		// Token: 0x06004715 RID: 18197 RVA: 0x000EA210 File Offset: 0x000E8410
		public virtual EditorPartCollection CreateEditorParts()
		{
			return EditorPartCollection.Empty;
		}

		/// <summary>Enables derived classes to provide custom handling when a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control is closed on a Web Parts page.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06004716 RID: 18198 RVA: 0x00006164 File Offset: 0x00004364
		protected internal virtual void OnClosing(EventArgs e)
		{
		}

		/// <summary>Enables derived classes to provide custom handling when a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control is beginning or ending the process of connecting to other controls.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06004717 RID: 18199 RVA: 0x00006164 File Offset: 0x00004364
		protected internal virtual void OnConnectModeChanged(EventArgs e)
		{
		}

		/// <summary>Enables derived classes to provide custom handling when a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control is permanently removed from a Web Parts page.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06004718 RID: 18200 RVA: 0x00006164 File Offset: 0x00004364
		protected internal virtual void OnDeleting(EventArgs e)
		{
		}

		/// <summary>Enables derived classes to provide custom handling when a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control is entering or leaving edit mode.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06004719 RID: 18201 RVA: 0x00006164 File Offset: 0x00004364
		protected internal virtual void OnEditModeChanged(EventArgs e)
		{
		}

		// Token: 0x0600471A RID: 18202 RVA: 0x000EA218 File Offset: 0x000E8418
		internal override void PreRenderRecursiveInternal()
		{
			if (this.IsStandalone)
			{
				if (this.Hidden)
				{
					throw new InvalidOperationException(SR.GetString("WebPart_NotStandalone", new object[] { "Hidden", this.ID }));
				}
			}
			else if (!this.Visible)
			{
				throw new InvalidOperationException(SR.GetString("WebPart_OnlyStandalone", new object[] { "Visible", this.ID }));
			}
			base.PreRenderRecursiveInternal();
		}

		// Token: 0x0600471B RID: 18203 RVA: 0x000EA291 File Offset: 0x000E8491
		internal void SetConnectErrorMessage(string connectErrorMessage)
		{
			if (string.IsNullOrEmpty(this._connectErrorMessage))
			{
				this._connectErrorMessage = connectErrorMessage;
			}
		}

		// Token: 0x0600471C RID: 18204 RVA: 0x000EA2A7 File Offset: 0x000E84A7
		internal void SetHasUserData(bool hasUserData)
		{
			this._hasUserData = hasUserData;
		}

		// Token: 0x0600471D RID: 18205 RVA: 0x000EA2B0 File Offset: 0x000E84B0
		internal void SetHasSharedData(bool hasSharedData)
		{
			this._hasSharedData = hasSharedData;
		}

		// Token: 0x0600471E RID: 18206 RVA: 0x000EA2B9 File Offset: 0x000E84B9
		internal void SetIsClosed(bool isClosed)
		{
			this._isClosed = isClosed;
		}

		// Token: 0x0600471F RID: 18207 RVA: 0x000EA2C2 File Offset: 0x000E84C2
		internal void SetIsShared(bool isShared)
		{
			this._isShared = isShared;
		}

		// Token: 0x06004720 RID: 18208 RVA: 0x000EA2CB File Offset: 0x000E84CB
		internal void SetIsStandalone(bool isStandalone)
		{
			this._isStandalone = isStandalone;
		}

		// Token: 0x06004721 RID: 18209 RVA: 0x000EA2D4 File Offset: 0x000E84D4
		internal void SetIsStatic(bool isStatic)
		{
			this._isStatic = isStatic;
		}

		/// <summary>Sets a flag indicating that personalization data has changed for the current <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control instance. </summary>
		/// <exception cref="T:System.InvalidOperationException">
		///         <see cref="P:System.Web.UI.WebControls.WebParts.WebPart.WebPartManager" /> is <see langword="null" />.</exception>
		// Token: 0x06004722 RID: 18210 RVA: 0x000EA2DD File Offset: 0x000E84DD
		protected void SetPersonalizationDirty()
		{
			if (this.WebPartManager == null)
			{
				throw new InvalidOperationException(SR.GetString("WebPartManagerRequired"));
			}
			this.WebPartManager.Personalization.SetDirty(this);
		}

		/// <summary>Sets a flag indicating that personalization data has changed for the specified server control that resides in a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> zone.</summary>
		/// <param name="control">The <see cref="T:System.Web.UI.Control" /> for which the personalization data has changed.</param>
		/// <exception cref="T:System.ArgumentNullException">The object in the <paramref name="control" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The control is not associated with a page.</exception>
		/// <exception cref="T:System.InvalidOperationException">The page associated with the control does not have a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" />.</exception>
		/// <exception cref="T:System.ArgumentException">The control derives from <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" />. Controls that derive from <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> should use the protected <see cref="M:System.Web.UI.WebControls.WebParts.WebPart.SetPersonalizationDirty" /> method instead. </exception>
		// Token: 0x06004723 RID: 18211 RVA: 0x000EA308 File Offset: 0x000E8508
		public static void SetPersonalizationDirty(Control control)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			if (control.Page == null)
			{
				throw new ArgumentException(SR.GetString("PropertyCannotBeNull", new object[] { "Page" }), "control");
			}
			WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(control.Page);
			if (currentWebPartManager == null)
			{
				throw new InvalidOperationException(SR.GetString("WebPartManagerRequired"));
			}
			WebPart genericWebPart = currentWebPartManager.GetGenericWebPart(control);
			if (genericWebPart == null)
			{
				throw new ArgumentException(SR.GetString("WebPart_NonWebPart"), "control");
			}
			genericWebPart.SetPersonalizationDirty();
		}

		// Token: 0x06004724 RID: 18212 RVA: 0x000EA393 File Offset: 0x000E8593
		internal void SetWebPartManager(WebPartManager webPartManager)
		{
			this._webPartManager = webPartManager;
		}

		// Token: 0x06004725 RID: 18213 RVA: 0x000EA39C File Offset: 0x000E859C
		internal void SetZoneIndex(int zoneIndex)
		{
			if (zoneIndex < 0)
			{
				throw new ArgumentOutOfRangeException("zoneIndex");
			}
			this._zoneIndex = zoneIndex;
		}

		// Token: 0x06004726 RID: 18214 RVA: 0x000EA3B4 File Offset: 0x000E85B4
		internal Control ToControl()
		{
			GenericWebPart genericWebPart = this as GenericWebPart;
			if (genericWebPart == null)
			{
				return this;
			}
			Control childControl = genericWebPart.ChildControl;
			if (childControl != null)
			{
				return childControl;
			}
			throw new InvalidOperationException(SR.GetString("GenericWebPart_ChildControlIsNull"));
		}

		/// <summary>Causes the control to track changes to its view state so they can be stored in the object's <see cref="P:System.Web.UI.Control.ViewState" /> property.</summary>
		// Token: 0x06004727 RID: 18215 RVA: 0x000EA3E8 File Offset: 0x000E85E8
		protected override void TrackViewState()
		{
			if (this.WebPartManager != null)
			{
				this.WebPartManager.Personalization.ApplyPersonalizationState(this);
			}
			base.TrackViewState();
		}

		// Token: 0x040026C1 RID: 9921
		private WebPartManager _webPartManager;

		// Token: 0x040026C2 RID: 9922
		private string _zoneID;

		// Token: 0x040026C3 RID: 9923
		private int _zoneIndex;

		// Token: 0x040026C4 RID: 9924
		private WebPartZoneBase _zone;

		// Token: 0x040026C5 RID: 9925
		private bool _allowClose;

		// Token: 0x040026C6 RID: 9926
		private bool _allowConnect;

		// Token: 0x040026C7 RID: 9927
		private bool _allowEdit;

		// Token: 0x040026C8 RID: 9928
		private bool _allowHide;

		// Token: 0x040026C9 RID: 9929
		private bool _allowMinimize;

		// Token: 0x040026CA RID: 9930
		private bool _allowZoneChange;

		// Token: 0x040026CB RID: 9931
		private string _authorizationFilter;

		// Token: 0x040026CC RID: 9932
		private string _catalogIconImageUrl;

		// Token: 0x040026CD RID: 9933
		private PartChromeState _chromeState;

		// Token: 0x040026CE RID: 9934
		private string _connectErrorMessage;

		// Token: 0x040026CF RID: 9935
		private WebPartExportMode _exportMode;

		// Token: 0x040026D0 RID: 9936
		private WebPartHelpMode _helpMode;

		// Token: 0x040026D1 RID: 9937
		private string _helpUrl;

		// Token: 0x040026D2 RID: 9938
		private bool _hidden;

		// Token: 0x040026D3 RID: 9939
		private string _importErrorMessage;

		// Token: 0x040026D4 RID: 9940
		private string _titleIconImageUrl;

		// Token: 0x040026D5 RID: 9941
		private string _titleUrl;

		// Token: 0x040026D6 RID: 9942
		private bool _hasUserData;

		// Token: 0x040026D7 RID: 9943
		private bool _hasSharedData;

		// Token: 0x040026D8 RID: 9944
		private bool _isClosed;

		// Token: 0x040026D9 RID: 9945
		private bool _isShared;

		// Token: 0x040026DA RID: 9946
		private bool _isStandalone;

		// Token: 0x040026DB RID: 9947
		private bool _isStatic;

		// Token: 0x040026DC RID: 9948
		private Dictionary<ProviderConnectionPoint, int> _trackerCounter;

		// Token: 0x040026DD RID: 9949
		internal const string WholePartIDPrefix = "WebPart_";

		// Token: 0x040026DE RID: 9950
		private const string titleBarIDPrefix = "WebPartTitle_";

		// Token: 0x020009F2 RID: 2546
		internal sealed class ZoneIndexComparer : IComparer
		{
			// Token: 0x06006D23 RID: 27939 RVA: 0x0018695C File Offset: 0x00184B5C
			public int Compare(object x, object y)
			{
				WebPart webPart = (WebPart)x;
				WebPart webPart2 = (WebPart)y;
				int num = webPart.ZoneIndex - webPart2.ZoneIndex;
				if (num == 0)
				{
					num = string.Compare(webPart.ID, webPart2.ID, StringComparison.CurrentCulture);
				}
				return num;
			}
		}
	}
}
