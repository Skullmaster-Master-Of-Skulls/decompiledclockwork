using System;
using System.Collections;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Serves as the base class for a set of helper zones that appear only in certain associated page display modes. </summary>
	// Token: 0x0200056E RID: 1390
	public abstract class ToolZone : WebZone, IPostBackEventHandler
	{
		/// <summary>Associates a collection of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayMode" /> objects with a particular <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> zone, so that the zone can be displayed in the appropriate page display modes.</summary>
		/// <param name="associatedDisplayModes">An <see cref="T:System.Collections.ICollection" /> of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayMode" /> objects that determine when a zone can be displayed.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="associatedDisplayModes" /> parameter is equal to <see langword="null" /> or 0.</exception>
		// Token: 0x0600467A RID: 18042 RVA: 0x000E8EB8 File Offset: 0x000E70B8
		protected ToolZone(ICollection associatedDisplayModes)
		{
			if (associatedDisplayModes == null || associatedDisplayModes.Count == 0)
			{
				throw new ArgumentNullException("associatedDisplayModes");
			}
			this._associatedDisplayModes = new WebPartDisplayModeCollection();
			foreach (object obj in associatedDisplayModes)
			{
				WebPartDisplayMode webPartDisplayMode = (WebPartDisplayMode)obj;
				this._associatedDisplayModes.Add(webPartDisplayMode);
			}
			this._associatedDisplayModes.SetReadOnly("ToolZone_DisplayModesReadOnly");
		}

		/// <summary>Associates a single <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayMode" /> object with a particular <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> zone, so that the zone can be displayed in the appropriate page display mode.</summary>
		/// <param name="associatedDisplayMode">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayMode" /> that determines when a zone can be displayed.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="associatedDisplayMode" /> parameter is equal to <see langword="null" />.</exception>
		// Token: 0x0600467B RID: 18043 RVA: 0x000E8F4C File Offset: 0x000E714C
		protected ToolZone(WebPartDisplayMode associatedDisplayMode)
		{
			if (associatedDisplayMode == null)
			{
				throw new ArgumentNullException("associatedDisplayMode");
			}
			this._associatedDisplayModes = new WebPartDisplayModeCollection();
			this._associatedDisplayModes.Add(associatedDisplayMode);
			this._associatedDisplayModes.SetReadOnly("ToolZone_DisplayModesReadOnly");
		}

		/// <summary>Gets the collection of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayMode" /> objects that are associated with a particular <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayModeCollection" /> that contains <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayMode" /> objects associated with a <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> control. </returns>
		// Token: 0x170014BD RID: 5309
		// (get) Token: 0x0600467C RID: 18044 RVA: 0x000E8F8A File Offset: 0x000E718A
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public WebPartDisplayModeCollection AssociatedDisplayModes
		{
			get
			{
				return this._associatedDisplayModes;
			}
		}

		/// <summary>Gets a value that indicates whether a <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> control is currently displayed.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> is currently displayed; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x170014BE RID: 5310
		// (get) Token: 0x0600467D RID: 18045 RVA: 0x000E8F94 File Offset: 0x000E7194
		protected virtual bool Display
		{
			get
			{
				if (base.WebPartManager != null)
				{
					WebPartDisplayModeCollection associatedDisplayModes = this.AssociatedDisplayModes;
					if (associatedDisplayModes != null)
					{
						return associatedDisplayModes.Contains(base.WebPartManager.DisplayMode);
					}
				}
				return false;
			}
		}

		/// <summary>Gets the style attributes for the editable controls contained in a <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that contains style attributes for editable controls within a <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> control.</returns>
		// Token: 0x170014BF RID: 5311
		// (get) Token: 0x0600467E RID: 18046 RVA: 0x000E8FC6 File Offset: 0x000E71C6
		[DefaultValue(null)]
		[NotifyParentProperty(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[WebSysDescription("ToolZone_EditUIStyle")]
		public Style EditUIStyle
		{
			get
			{
				if (this._editUIStyle == null)
				{
					this._editUIStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._editUIStyle).TrackViewState();
					}
				}
				return this._editUIStyle;
			}
		}

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> object in the header of a <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> control that is used to close the control.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> used to close a <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> control.</returns>
		// Token: 0x170014C0 RID: 5312
		// (get) Token: 0x0600467F RID: 18047 RVA: 0x000E8FF4 File Offset: 0x000E71F4
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Verbs")]
		[WebSysDescription("ToolZone_HeaderCloseVerb")]
		public virtual WebPartVerb HeaderCloseVerb
		{
			get
			{
				if (this._headerCloseVerb == null)
				{
					this._headerCloseVerb = new WebPartHeaderCloseVerb();
					this._headerCloseVerb.EventArgument = "headerClose";
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._headerCloseVerb).TrackViewState();
					}
				}
				return this._headerCloseVerb;
			}
		}

		/// <summary>Gets the style attributes for all header verbs displayed in a <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that contains style attributes for header verbs within a <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" />.</returns>
		// Token: 0x170014C1 RID: 5313
		// (get) Token: 0x06004680 RID: 18048 RVA: 0x000E9032 File Offset: 0x000E7232
		[DefaultValue(null)]
		[NotifyParentProperty(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[WebSysDescription("ToolZone_HeaderVerbStyle")]
		public Style HeaderVerbStyle
		{
			get
			{
				if (this._headerVerbStyle == null)
				{
					this._headerVerbStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._headerVerbStyle).TrackViewState();
					}
				}
				return this._headerVerbStyle;
			}
		}

		/// <summary>Gets or sets the text in a <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> control that provides directions for end users.</summary>
		/// <returns>A string that contains the directions for end users. A default value appropriate to specific tool zones is provided by derived <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> classes.</returns>
		// Token: 0x170014C2 RID: 5314
		// (get) Token: 0x06004681 RID: 18049 RVA: 0x000E9060 File Offset: 0x000E7260
		// (set) Token: 0x06004682 RID: 18050 RVA: 0x0008B4E1 File Offset: 0x000896E1
		[Localizable(true)]
		[WebSysDefaultValue("")]
		[WebCategory("Behavior")]
		[WebSysDescription("ToolZone_InstructionText")]
		public virtual string InstructionText
		{
			get
			{
				string text = (string)this.ViewState["InstructionText"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["InstructionText"] = value;
			}
		}

		/// <summary>Gets the style attributes for the instruction text that appears at the top of a <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that contains style attributes for the instruction text within a <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" />.</returns>
		// Token: 0x170014C3 RID: 5315
		// (get) Token: 0x06004683 RID: 18051 RVA: 0x000E908D File Offset: 0x000E728D
		[DefaultValue(null)]
		[NotifyParentProperty(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[WebSysDescription("ToolZone_InstructionTextStyle")]
		public Style InstructionTextStyle
		{
			get
			{
				if (this._instructionTextStyle == null)
				{
					this._instructionTextStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._instructionTextStyle).TrackViewState();
					}
				}
				return this._instructionTextStyle;
			}
		}

		/// <summary>Gets the style attributes for the contents of the labels that appear alongside the editing controls within a <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> control. The derived <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> controls, such as <see cref="T:System.Web.UI.WebControls.WebParts.CatalogZone" /> and <see cref="T:System.Web.UI.WebControls.WebParts.EditorZone" />, apply the styles to the labels.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that contains style attributes for the labels within a <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" />.</returns>
		// Token: 0x170014C4 RID: 5316
		// (get) Token: 0x06004684 RID: 18052 RVA: 0x000E90BB File Offset: 0x000E72BB
		[DefaultValue(null)]
		[NotifyParentProperty(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[WebSysDescription("ToolZone_LabelStyle")]
		public Style LabelStyle
		{
			get
			{
				if (this._labelStyle == null)
				{
					this._labelStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._labelStyle).TrackViewState();
					}
				}
				return this._labelStyle;
			}
		}

		/// <summary>Gets or sets a value that indicates whether a server control is rendered as a user interface (UI) element on the page. </summary>
		/// <returns>
		///     <see langword="true" /> if the control is visible on the page; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The caller attempts to set the property at run time.</exception>
		// Token: 0x170014C5 RID: 5317
		// (get) Token: 0x06004685 RID: 18053 RVA: 0x000E90E9 File Offset: 0x000E72E9
		// (set) Token: 0x06004686 RID: 18054 RVA: 0x000E90FB File Offset: 0x000E72FB
		[Bindable(false)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Visible
		{
			get
			{
				return this.Display && base.Visible;
			}
			set
			{
				if (!base.DesignMode)
				{
					throw new InvalidOperationException(SR.GetString("ToolZone_CantSetVisible"));
				}
			}
		}

		/// <summary>Provides a base method declaration that derived <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> controls can override to handle the details of closing a specialized zone.</summary>
		// Token: 0x06004687 RID: 18055
		protected abstract void Close();

		/// <summary>Loads view state.</summary>
		/// <param name="savedState">The state to load.</param>
		/// <exception cref="T:System.ArgumentException">The length of <paramref name="savedState" />, when converted to an object array, does not equal 7.</exception>
		// Token: 0x06004688 RID: 18056 RVA: 0x000E9118 File Offset: 0x000E7318
		protected override void LoadViewState(object savedState)
		{
			if (savedState == null)
			{
				base.LoadViewState(null);
				return;
			}
			object[] array = (object[])savedState;
			if (array.Length != 7)
			{
				throw new ArgumentException(SR.GetString("ViewState_InvalidViewState"));
			}
			base.LoadViewState(array[0]);
			if (array[1] != null)
			{
				((IStateManager)this.EditUIStyle).LoadViewState(array[1]);
			}
			if (array[3] != null)
			{
				((IStateManager)this.HeaderCloseVerb).LoadViewState(array[3]);
			}
			if (array[4] != null)
			{
				((IStateManager)this.HeaderVerbStyle).LoadViewState(array[4]);
			}
			if (array[5] != null)
			{
				((IStateManager)this.InstructionTextStyle).LoadViewState(array[5]);
			}
			if (array[6] != null)
			{
				((IStateManager)this.LabelStyle).LoadViewState(array[6]);
			}
		}

		/// <summary>Provides a base method declaration that derived <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> controls can override to handle the details of changing page display modes for a specialized zone.</summary>
		/// <param name="sender">An <see cref="T:System.Object" /> that raises the <see cref="M:System.Web.UI.WebControls.WebParts.ToolZone.OnDisplayModeChanged(System.Object,System.Web.UI.WebControls.WebParts.WebPartDisplayModeEventArgs)" /> method.</param>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayModeEventArgs" /> that contains the event data.</param>
		// Token: 0x06004689 RID: 18057 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void OnDisplayModeChanged(object sender, WebPartDisplayModeEventArgs e)
		{
		}

		/// <summary>Creates specialized event handlers used by the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control on a Web page.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x0600468A RID: 18058 RVA: 0x000E91B8 File Offset: 0x000E73B8
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			WebPartManager webPartManager = base.WebPartManager;
			if (webPartManager != null)
			{
				webPartManager.DisplayModeChanged += this.OnDisplayModeChanged;
				webPartManager.SelectedWebPartChanged += this.OnSelectedWebPartChanged;
			}
		}

		/// <summary>Provides a base method declaration that derived <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> controls can override to handle the event of changing which Web Parts control is selected within a specialized zone.</summary>
		/// <param name="sender">An <see cref="T:System.Object" /> that raises the <see cref="M:System.Web.UI.WebControls.WebParts.ToolZone.OnSelectedWebPartChanged(System.Object,System.Web.UI.WebControls.WebParts.WebPartEventArgs)" /> method.</param>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartEventArgs" /> that contains the event data. </param>
		// Token: 0x0600468B RID: 18059 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void OnSelectedWebPartChanged(object sender, WebPartEventArgs e)
		{
		}

		/// <summary>Calls the <see cref="M:System.Web.UI.WebControls.WebParts.ToolZone.Close" /> method for a <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> control when the control posts back to the server.</summary>
		/// <param name="eventArgument">A <see cref="T:System.String" /> that contains the argument for the event.</param>
		// Token: 0x0600468C RID: 18060 RVA: 0x000E91FC File Offset: 0x000E73FC
		protected virtual void RaisePostBackEvent(string eventArgument)
		{
			base.ValidateEvent(this.UniqueID, eventArgument);
			if (string.Equals(eventArgument, "headerClose", StringComparison.OrdinalIgnoreCase) && this.HeaderCloseVerb.Visible && this.HeaderCloseVerb.Enabled)
			{
				this.Close();
			}
		}

		/// <summary>Overrides the base method to render verbs in the footer of a <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> control.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that renders verbs in a zone's footer area. </param>
		// Token: 0x0600468D RID: 18061 RVA: 0x000E9239 File Offset: 0x000E7439
		protected override void RenderFooter(HtmlTextWriter writer)
		{
			writer.AddStyleAttribute(HtmlTextWriterStyle.Margin, "4px");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			this.RenderVerbs(writer);
			writer.RenderEndTag();
		}

		/// <summary>Overrides the base method to provide specialized rendering for the header area required by <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> controls.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that renders the header section.</param>
		// Token: 0x0600468E RID: 18062 RVA: 0x000E9260 File Offset: 0x000E7460
		protected override void RenderHeader(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "2");
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
			TitleStyle headerStyle = base.HeaderStyle;
			if (!headerStyle.IsEmpty)
			{
				Style style = new Style();
				if (!headerStyle.ForeColor.IsEmpty)
				{
					style.ForeColor = headerStyle.ForeColor;
				}
				style.Font.CopyFrom(headerStyle.Font);
				if (!headerStyle.Font.Size.IsEmpty)
				{
					style.Font.Size = new FontUnit(new Unit(100.0, UnitType.Percentage));
				}
				if (!style.IsEmpty)
				{
					style.AddAttributesToRender(writer, this);
				}
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			HorizontalAlign horizontalAlign = headerStyle.HorizontalAlign;
			if (horizontalAlign != HorizontalAlign.NotSet)
			{
				TypeConverter converter = TypeDescriptor.GetConverter(typeof(HorizontalAlign));
				writer.AddAttribute(HtmlTextWriterAttribute.Align, converter.ConvertToString(horizontalAlign));
			}
			writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
			writer.AddStyleAttribute(HtmlTextWriterStyle.WhiteSpace, "nowrap");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.Write(this.HeaderText);
			writer.RenderEndTag();
			WebPartVerb headerCloseVerb = this.HeaderCloseVerb;
			if (headerCloseVerb.Visible)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.WhiteSpace, "nowrap");
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				ZoneLinkButton zoneLinkButton = new ZoneLinkButton(this, headerCloseVerb.EventArgument);
				zoneLinkButton.Text = headerCloseVerb.Text;
				zoneLinkButton.ImageUrl = headerCloseVerb.ImageUrl;
				zoneLinkButton.ToolTip = headerCloseVerb.Description;
				zoneLinkButton.Enabled = headerCloseVerb.Enabled;
				zoneLinkButton.Page = this.Page;
				zoneLinkButton.ApplyStyle(this.HeaderVerbStyle);
				zoneLinkButton.RenderControl(writer);
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		/// <summary>Provides a base method declaration that derived <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> controls can override to customize the rendering of the verbs within a specialized zone.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that renders the verbs in a zone.</param>
		// Token: 0x0600468F RID: 18063 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void RenderVerbs(HtmlTextWriter writer)
		{
		}

		// Token: 0x06004690 RID: 18064 RVA: 0x000E9434 File Offset: 0x000E7634
		internal void RenderVerbsInternal(HtmlTextWriter writer, ICollection verbs)
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in verbs)
			{
				WebPartVerb webPartVerb = (WebPartVerb)obj;
				if (webPartVerb.Visible)
				{
					arrayList.Add(webPartVerb);
				}
			}
			if (arrayList.Count > 0)
			{
				bool flag = true;
				foreach (object obj2 in arrayList)
				{
					WebPartVerb webPartVerb2 = (WebPartVerb)obj2;
					if (!flag)
					{
						writer.Write("&nbsp;");
					}
					this.RenderVerb(writer, webPartVerb2);
					flag = false;
				}
			}
		}

		/// <summary>Renders an individual verb with a <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> control.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that renders a single verb.</param>
		/// <param name="verb">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> to be rendered within a zone.</param>
		// Token: 0x06004691 RID: 18065 RVA: 0x000E9500 File Offset: 0x000E7700
		protected virtual void RenderVerb(HtmlTextWriter writer, WebPartVerb verb)
		{
			string eventArgument = verb.EventArgument;
			WebControl webControl;
			if (this.VerbButtonType == ButtonType.Button)
			{
				webControl = new ZoneButton(this, eventArgument)
				{
					Text = verb.Text
				};
			}
			else
			{
				ZoneLinkButton zoneLinkButton = new ZoneLinkButton(this, eventArgument);
				zoneLinkButton.Text = verb.Text;
				if (this.VerbButtonType == ButtonType.Image)
				{
					zoneLinkButton.ImageUrl = verb.ImageUrl;
				}
				webControl = zoneLinkButton;
			}
			webControl.ApplyStyle(base.VerbStyle);
			webControl.ToolTip = verb.Description;
			webControl.Enabled = verb.Enabled;
			webControl.Page = this.Page;
			webControl.RenderControl(writer);
		}

		/// <summary>Saves any view-state changes that have occurred after a page was posted back to the server.</summary>
		/// <returns>Returns the zone control's current view state. If no view state is associated with the zone, this method returns null.</returns>
		// Token: 0x06004692 RID: 18066 RVA: 0x000E9598 File Offset: 0x000E7798
		protected override object SaveViewState()
		{
			object[] array = new object[]
			{
				base.SaveViewState(),
				(this._editUIStyle != null) ? ((IStateManager)this._editUIStyle).SaveViewState() : null,
				null,
				(this._headerCloseVerb != null) ? ((IStateManager)this._headerCloseVerb).SaveViewState() : null,
				(this._headerVerbStyle != null) ? ((IStateManager)this._headerVerbStyle).SaveViewState() : null,
				(this._instructionTextStyle != null) ? ((IStateManager)this._instructionTextStyle).SaveViewState() : null,
				(this._labelStyle != null) ? ((IStateManager)this._labelStyle).SaveViewState() : null
			};
			for (int i = 0; i < 7; i++)
			{
				if (array[i] != null)
				{
					return array;
				}
			}
			return null;
		}

		/// <summary>Tracks changes to a zone control's view state.</summary>
		// Token: 0x06004693 RID: 18067 RVA: 0x000E9648 File Offset: 0x000E7848
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this._editUIStyle != null)
			{
				((IStateManager)this._editUIStyle).TrackViewState();
			}
			if (this._headerCloseVerb != null)
			{
				((IStateManager)this._headerCloseVerb).TrackViewState();
			}
			if (this._headerVerbStyle != null)
			{
				((IStateManager)this._headerVerbStyle).TrackViewState();
			}
			if (this._instructionTextStyle != null)
			{
				((IStateManager)this._instructionTextStyle).TrackViewState();
			}
			if (this._labelStyle != null)
			{
				((IStateManager)this._labelStyle).TrackViewState();
			}
		}

		/// <summary>Implements the <see cref="M:System.Web.UI.IPostBackEventHandler.RaisePostBackEvent(System.String)" /> method. </summary>
		/// <param name="eventArgument">A <see cref="T:System.String" /> that contains the postback event data.</param>
		// Token: 0x06004694 RID: 18068 RVA: 0x000E96BA File Offset: 0x000E78BA
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		// Token: 0x040026A0 RID: 9888
		private const string headerCloseEventArgument = "headerClose";

		// Token: 0x040026A1 RID: 9889
		private const int baseIndex = 0;

		// Token: 0x040026A2 RID: 9890
		private const int editUIStyleIndex = 1;

		// Token: 0x040026A3 RID: 9891
		private const int headerCloseVerbIndex = 3;

		// Token: 0x040026A4 RID: 9892
		private const int headerVerbStyleIndex = 4;

		// Token: 0x040026A5 RID: 9893
		private const int instructionTextStyleIndex = 5;

		// Token: 0x040026A6 RID: 9894
		private const int labelStyleIndex = 6;

		// Token: 0x040026A7 RID: 9895
		private const int viewStateArrayLength = 7;

		// Token: 0x040026A8 RID: 9896
		private Style _editUIStyle;

		// Token: 0x040026A9 RID: 9897
		private WebPartVerb _headerCloseVerb;

		// Token: 0x040026AA RID: 9898
		private Style _headerVerbStyle;

		// Token: 0x040026AB RID: 9899
		private Style _instructionTextStyle;

		// Token: 0x040026AC RID: 9900
		private Style _labelStyle;

		// Token: 0x040026AD RID: 9901
		private WebPartDisplayModeCollection _associatedDisplayModes;
	}
}
