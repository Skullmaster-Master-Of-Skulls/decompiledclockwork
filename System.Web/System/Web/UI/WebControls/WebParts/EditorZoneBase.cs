using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Serves as the base class for all zone controls that act as containers for <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls.</summary>
	// Token: 0x0200053B RID: 1339
	public abstract class EditorZoneBase : ToolZone
	{
		/// <summary>Initializes the class for use by an inherited class instance. This constructor can only be called by an inherited class.</summary>
		// Token: 0x06004453 RID: 17491 RVA: 0x000E22FF File Offset: 0x000E04FF
		protected EditorZoneBase()
			: base(WebPartManager.EditDisplayMode)
		{
		}

		/// <summary>Gets a reference to a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> object that enables end users to apply editing changes to a control in edit mode. </summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> that enables end users to apply changes to a control.</returns>
		// Token: 0x17001412 RID: 5138
		// (get) Token: 0x06004454 RID: 17492 RVA: 0x000E230C File Offset: 0x000E050C
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Verbs")]
		[WebSysDescription("EditorZoneBase_ApplyVerb")]
		public virtual WebPartVerb ApplyVerb
		{
			get
			{
				if (this._applyVerb == null)
				{
					this._applyVerb = new WebPartEditorApplyVerb();
					this._applyVerb.EventArgument = "apply";
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._applyVerb).TrackViewState();
					}
				}
				return this._applyVerb;
			}
		}

		/// <summary>Gets a reference to a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> object that enables end users to cancel editing changes to a control in edit mode. </summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> that enables end users to cancel editing changes to a control.</returns>
		// Token: 0x17001413 RID: 5139
		// (get) Token: 0x06004455 RID: 17493 RVA: 0x000E234A File Offset: 0x000E054A
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Verbs")]
		[WebSysDescription("EditorZoneBase_CancelVerb")]
		public virtual WebPartVerb CancelVerb
		{
			get
			{
				if (this._cancelVerb == null)
				{
					this._cancelVerb = new WebPartEditorCancelVerb();
					this._cancelVerb.EventArgument = "cancel";
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._cancelVerb).TrackViewState();
					}
				}
				return this._cancelVerb;
			}
		}

		/// <summary>Gets a value that indicates whether a <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> control is currently displayed.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> is currently displayed; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17001414 RID: 5140
		// (get) Token: 0x06004456 RID: 17494 RVA: 0x000E2388 File Offset: 0x000E0588
		protected override bool Display
		{
			get
			{
				return base.Display && this.WebPartToEdit != null;
			}
		}

		/// <summary>Gets a reference to the instance of the <see cref="T:System.Web.UI.WebControls.WebParts.EditorPartChrome" /> class associated with the <see cref="T:System.Web.UI.WebControls.WebParts.EditorZoneBase" /> zone.</summary>
		/// <returns>An <see cref="T:System.Web.UI.WebControls.WebParts.EditorPartChrome" /> that contains style characteristics for the chrome elements of <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls in a zone.</returns>
		// Token: 0x17001415 RID: 5141
		// (get) Token: 0x06004457 RID: 17495 RVA: 0x000E239D File Offset: 0x000E059D
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public EditorPartChrome EditorPartChrome
		{
			get
			{
				if (this._editorPartChrome == null)
				{
					this._editorPartChrome = this.CreateEditorPartChrome();
				}
				return this._editorPartChrome;
			}
		}

		/// <summary>Gets a collection of all the <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls contained in an <see cref="T:System.Web.UI.WebControls.WebParts.EditorZoneBase" /> zone. </summary>
		/// <returns>An <see cref="T:System.Web.UI.WebControls.WebParts.EditorPartCollection" /> that contains all the individual <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls in a zone. </returns>
		/// <exception cref="T:System.InvalidOperationException">An <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> being added to the collection does not have a value assigned to its ID property.</exception>
		// Token: 0x17001416 RID: 5142
		// (get) Token: 0x06004458 RID: 17496 RVA: 0x000E23BC File Offset: 0x000E05BC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public EditorPartCollection EditorParts
		{
			get
			{
				if (this._editorParts == null)
				{
					WebPart webPartToEdit = this.WebPartToEdit;
					EditorPartCollection editorPartCollection = null;
					if (webPartToEdit != null && webPartToEdit != null)
					{
						editorPartCollection = ((IWebEditable)webPartToEdit).CreateEditorParts();
					}
					EditorPartCollection editorPartCollection2 = new EditorPartCollection(editorPartCollection, this.CreateEditorParts());
					if (!base.DesignMode)
					{
						foreach (object obj in editorPartCollection2)
						{
							EditorPart editorPart = (EditorPart)obj;
							if (string.IsNullOrEmpty(editorPart.ID))
							{
								throw new InvalidOperationException(SR.GetString("EditorZoneBase_NoEditorPartID"));
							}
						}
					}
					this._editorParts = editorPartCollection2;
					this.EnsureChildControls();
				}
				return this._editorParts;
			}
		}

		/// <summary>Gets or sets a message that appears when a zone contains no controls.</summary>
		/// <returns>A string containing the message that appears in an empty zone. A default culture-specific string is supplied by the .NET Framework.</returns>
		// Token: 0x17001417 RID: 5143
		// (get) Token: 0x06004459 RID: 17497 RVA: 0x000E2474 File Offset: 0x000E0674
		// (set) Token: 0x0600445A RID: 17498 RVA: 0x000DCF9E File Offset: 0x000DB19E
		[WebSysDefaultValue("EditorZoneBase_DefaultEmptyZoneText")]
		public override string EmptyZoneText
		{
			get
			{
				string text = (string)this.ViewState["EmptyZoneText"];
				if (text != null)
				{
					return text;
				}
				return SR.GetString("EditorZoneBase_DefaultEmptyZoneText");
			}
			set
			{
				this.ViewState["EmptyZoneText"] = value;
			}
		}

		/// <summary>Gets or sets the text of a zone-level error message to display at the top of the editing user interface (UI).</summary>
		/// <returns>A localized string that contains the error message. </returns>
		// Token: 0x17001418 RID: 5144
		// (get) Token: 0x0600445B RID: 17499 RVA: 0x000E24A8 File Offset: 0x000E06A8
		// (set) Token: 0x0600445C RID: 17500 RVA: 0x000E24DA File Offset: 0x000E06DA
		[Localizable(true)]
		[WebCategory("Behavior")]
		[WebSysDefaultValue("EditorZoneBase_DefaultErrorText")]
		[WebSysDescription("EditorZoneBase_ErrorText")]
		public virtual string ErrorText
		{
			get
			{
				string text = (string)this.ViewState["ErrorText"];
				if (text != null)
				{
					return text;
				}
				return SR.GetString("EditorZoneBase_DefaultErrorText");
			}
			set
			{
				this.ViewState["ErrorText"] = value;
			}
		}

		/// <summary>Gets or sets the text for the header area of a zone.</summary>
		/// <returns>A string that contains the header text for the zone. The default is an empty string ("").</returns>
		// Token: 0x17001419 RID: 5145
		// (get) Token: 0x0600445D RID: 17501 RVA: 0x000E24F0 File Offset: 0x000E06F0
		// (set) Token: 0x0600445E RID: 17502 RVA: 0x0009A82D File Offset: 0x00098A2D
		[WebSysDefaultValue("EditorZoneBase_DefaultHeaderText")]
		public override string HeaderText
		{
			get
			{
				string text = (string)this.ViewState["HeaderText"];
				if (text != null)
				{
					return text;
				}
				return SR.GetString("EditorZoneBase_DefaultHeaderText");
			}
			set
			{
				this.ViewState["HeaderText"] = value;
			}
		}

		/// <summary>Gets or sets the text in a <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> control that provides directions for end users.</summary>
		/// <returns>A string that contains the directions for end users. A default value appropriate to specific tool zones is provided by derived <see cref="T:System.Web.UI.WebControls.WebParts.ToolZone" /> classes.</returns>
		// Token: 0x1700141A RID: 5146
		// (get) Token: 0x0600445F RID: 17503 RVA: 0x000E2524 File Offset: 0x000E0724
		// (set) Token: 0x06004460 RID: 17504 RVA: 0x0008B4E1 File Offset: 0x000896E1
		[WebSysDefaultValue("EditorZoneBase_DefaultInstructionText")]
		public override string InstructionText
		{
			get
			{
				string text = (string)this.ViewState["InstructionText"];
				if (text != null)
				{
					return text;
				}
				return SR.GetString("EditorZoneBase_DefaultInstructionText");
			}
			set
			{
				this.ViewState["InstructionText"] = value;
			}
		}

		/// <summary>Gets a reference to a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> object that applies editing changes to a control in edit mode, and hides the editing user interface (UI). </summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> that applies editing changes to a control and hides the editing UI.</returns>
		// Token: 0x1700141B RID: 5147
		// (get) Token: 0x06004461 RID: 17505 RVA: 0x000E2556 File Offset: 0x000E0756
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Verbs")]
		[WebSysDescription("EditorZoneBase_OKVerb")]
		public virtual WebPartVerb OKVerb
		{
			get
			{
				if (this._okVerb == null)
				{
					this._okVerb = new WebPartEditorOKVerb();
					this._okVerb.EventArgument = "ok";
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._okVerb).TrackViewState();
					}
				}
				return this._okVerb;
			}
		}

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control that is currently being edited. </summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> that is currently in edit mode.</returns>
		// Token: 0x1700141C RID: 5148
		// (get) Token: 0x06004462 RID: 17506 RVA: 0x000E2594 File Offset: 0x000E0794
		protected WebPart WebPartToEdit
		{
			get
			{
				if (base.WebPartManager != null && base.WebPartManager.DisplayMode == WebPartManager.EditDisplayMode)
				{
					return base.WebPartManager.SelectedWebPart;
				}
				return null;
			}
		}

		// Token: 0x06004463 RID: 17507 RVA: 0x000E25C0 File Offset: 0x000E07C0
		private void ApplyAndSyncChanges()
		{
			WebPart webPartToEdit = this.WebPartToEdit;
			if (webPartToEdit != null)
			{
				EditorPartCollection editorParts = this.EditorParts;
				foreach (object obj in editorParts)
				{
					EditorPart editorPart = (EditorPart)obj;
					if (editorPart.Display && editorPart.Visible && editorPart.ChromeState == PartChromeState.Normal && !editorPart.ApplyChanges())
					{
						this._applyError = true;
					}
				}
				if (!this._applyError)
				{
					foreach (object obj2 in editorParts)
					{
						EditorPart editorPart2 = (EditorPart)obj2;
						editorPart2.SyncChanges();
					}
				}
			}
		}

		/// <summary>Called when a user clicks a close verb in the header of a zone, this method ends the process of editing <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls, and returns a Web Parts page's display mode to browse mode.</summary>
		// Token: 0x06004464 RID: 17508 RVA: 0x000E26A0 File Offset: 0x000E08A0
		protected override void Close()
		{
			if (base.WebPartManager != null)
			{
				base.WebPartManager.EndWebPartEditing();
			}
		}

		/// <summary>Creates the set of child controls associated with an <see cref="T:System.Web.UI.WebControls.WebParts.EditorZoneBase" /> zone.</summary>
		// Token: 0x06004465 RID: 17509 RVA: 0x000E26B8 File Offset: 0x000E08B8
		protected internal override void CreateChildControls()
		{
			ControlCollection controls = this.Controls;
			controls.Clear();
			WebPart webPartToEdit = this.WebPartToEdit;
			foreach (object obj in this.EditorParts)
			{
				EditorPart editorPart = (EditorPart)obj;
				if (webPartToEdit != null)
				{
					editorPart.SetWebPartToEdit(webPartToEdit);
					editorPart.SetWebPartManager(base.WebPartManager);
				}
				editorPart.SetZone(this);
				controls.Add(editorPart);
			}
		}

		/// <summary>Gets a reference to a new <see cref="T:System.Web.UI.WebControls.WebParts.EditorPartChrome" /> object used to render the peripheral user interface (UI) elements around an <see cref="T:System.Web.UI.WebControls.WebParts.EditorZoneBase" /> zone.</summary>
		/// <returns>An <see cref="T:System.Web.UI.WebControls.WebParts.EditorPartChrome" /> that renders the peripheral UI elements for the zone.</returns>
		// Token: 0x06004466 RID: 17510 RVA: 0x000E2748 File Offset: 0x000E0948
		protected virtual EditorPartChrome CreateEditorPartChrome()
		{
			return new EditorPartChrome(this);
		}

		/// <summary>Provides a base method declaration that derived zones can override to handle the details of creating the <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls contained in a zone.</summary>
		/// <returns>An <see cref="T:System.Web.UI.WebControls.WebParts.EditorPartCollection" /> that contains the collection of <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls associated with the zone. </returns>
		// Token: 0x06004467 RID: 17511
		protected abstract EditorPartCollection CreateEditorParts();

		/// <summary>Sets the collection of <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls associated with an <see cref="T:System.Web.UI.WebControls.WebParts.EditorZoneBase" /> zone to <see langword="null" />, which results in the <see cref="M:System.Web.UI.WebControls.WebParts.EditorZoneBase.CreateEditorParts" /> method being called to recreate the collection.</summary>
		// Token: 0x06004468 RID: 17512 RVA: 0x000E2750 File Offset: 0x000E0950
		protected void InvalidateEditorParts()
		{
			this._editorParts = null;
			base.ChildControlsCreated = false;
		}

		/// <summary>Loads previously saved state information for a zone.</summary>
		/// <param name="savedState">The previously saved state. </param>
		/// <exception cref="T:System.ArgumentException">The size of the <paramref name="savedState" /> object does not equal the size of the current view-state object. </exception>
		// Token: 0x06004469 RID: 17513 RVA: 0x000E2760 File Offset: 0x000E0960
		protected override void LoadViewState(object savedState)
		{
			if (savedState == null)
			{
				base.LoadViewState(null);
				return;
			}
			object[] array = (object[])savedState;
			if (array.Length != 4)
			{
				throw new ArgumentException(SR.GetString("ViewState_InvalidViewState"));
			}
			base.LoadViewState(array[0]);
			if (array[1] != null)
			{
				((IStateManager)this.ApplyVerb).LoadViewState(array[1]);
			}
			if (array[2] != null)
			{
				((IStateManager)this.CancelVerb).LoadViewState(array[2]);
			}
			if (array[3] != null)
			{
				((IStateManager)this.OKVerb).LoadViewState(array[3]);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.WebParts.WebPartManager.DisplayModeChanged" /> event and destroys all <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> and child controls in the zone in preparation for a Web page to enter or exit the edit display mode. </summary>
		/// <param name="sender">An <see cref="T:System.Object" /> that raises the <see cref="E:System.Web.UI.WebControls.WebParts.WebPartManager.DisplayModeChanged" /> event. </param>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayModeEventArgs" /> that contains the event data. </param>
		// Token: 0x0600446A RID: 17514 RVA: 0x000E27D7 File Offset: 0x000E09D7
		protected override void OnDisplayModeChanged(object sender, WebPartDisplayModeEventArgs e)
		{
			this.InvalidateEditorParts();
			base.OnDisplayModeChanged(sender, e);
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event, and calls the <see cref="M:System.Web.UI.WebControls.WebParts.EditorPartChrome.PerformPreRender" /> method for the chrome elements of the <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls.</summary>
		/// <param name="e">A <see cref="T:System.EventArgs" /> that contains the event data.   </param>
		// Token: 0x0600446B RID: 17515 RVA: 0x000E27E7 File Offset: 0x000E09E7
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this.EditorPartChrome.PerformPreRender();
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.WebParts.WebPartManager.SelectedWebPartChanged" /> event and sets the <see cref="P:System.Web.UI.WebControls.WebParts.EditorZoneBase.EditorParts" /> collection to <see langword="null" /> in the zone in preparation for a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control to enter or exit edit mode. </summary>
		/// <param name="sender">An <see cref="T:System.Object" /> that raises the <see cref="E:System.Web.UI.WebControls.WebParts.WebPartManager.SelectedWebPartChanged" /> event. </param>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayModeEventArgs" /> that contains the event data. </param>
		// Token: 0x0600446C RID: 17516 RVA: 0x000E27FC File Offset: 0x000E09FC
		protected override void OnSelectedWebPartChanged(object sender, WebPartEventArgs e)
		{
			if (base.WebPartManager != null && base.WebPartManager.DisplayMode == WebPartManager.EditDisplayMode)
			{
				this.InvalidateEditorParts();
				if (e.WebPart != null)
				{
					foreach (object obj in this.EditorParts)
					{
						EditorPart editorPart = (EditorPart)obj;
						editorPart.SyncChanges();
					}
				}
			}
			base.OnSelectedWebPartChanged(sender, e);
		}

		/// <summary>Carries out the actions associated with one of the zone verbs, or raises an event that posts back to the server.</summary>
		/// <param name="eventArgument">A <see cref="T:System.String" /> that contains the argument for the event. </param>
		// Token: 0x0600446D RID: 17517 RVA: 0x000E2884 File Offset: 0x000E0A84
		protected override void RaisePostBackEvent(string eventArgument)
		{
			if (string.Equals(eventArgument, "apply", StringComparison.OrdinalIgnoreCase))
			{
				if (this.ApplyVerb.Visible && this.ApplyVerb.Enabled && this.WebPartToEdit != null)
				{
					this.ApplyAndSyncChanges();
					return;
				}
			}
			else if (string.Equals(eventArgument, "cancel", StringComparison.OrdinalIgnoreCase))
			{
				if (this.CancelVerb.Visible && this.CancelVerb.Enabled && this.WebPartToEdit != null)
				{
					this.Close();
					return;
				}
			}
			else if (string.Equals(eventArgument, "ok", StringComparison.OrdinalIgnoreCase))
			{
				if (this.OKVerb.Visible && this.OKVerb.Enabled && this.WebPartToEdit != null)
				{
					this.ApplyAndSyncChanges();
					if (!this._applyError)
					{
						this.Close();
						return;
					}
				}
			}
			else
			{
				base.RaisePostBackEvent(eventArgument);
			}
		}

		/// <summary>Renders the zone to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the zone's content. </param>
		// Token: 0x0600446E RID: 17518 RVA: 0x000DD613 File Offset: 0x000DB813
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			base.Render(writer);
		}

		/// <summary>Overrides the base method to render the body area of a zone derived from the <see cref="T:System.Web.UI.WebControls.WebParts.EditorZoneBase" /> class.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the zone's body content. </param>
		// Token: 0x0600446F RID: 17519 RVA: 0x000E2954 File Offset: 0x000E0B54
		protected override void RenderBody(HtmlTextWriter writer)
		{
			base.RenderBodyTableBeginTag(writer);
			if (base.DesignMode)
			{
				base.RenderDesignerRegionBeginTag(writer, Orientation.Vertical);
			}
			if (this.HasControls())
			{
				bool flag = true;
				this.RenderInstructionText(writer, ref flag);
				if (this._applyError)
				{
					this.RenderErrorText(writer, ref flag);
				}
				EditorPartChrome editorPartChrome = this.EditorPartChrome;
				foreach (object obj in this.EditorParts)
				{
					EditorPart editorPart = (EditorPart)obj;
					if (editorPart.Display && editorPart.Visible)
					{
						writer.RenderBeginTag(HtmlTextWriterTag.Tr);
						if (!flag)
						{
							writer.AddStyleAttribute(HtmlTextWriterStyle.PaddingTop, "0");
						}
						else
						{
							flag = false;
						}
						writer.RenderBeginTag(HtmlTextWriterTag.Td);
						editorPartChrome.RenderEditorPart(writer, editorPart);
						writer.RenderEndTag();
						writer.RenderEndTag();
					}
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				writer.AddStyleAttribute(HtmlTextWriterStyle.Padding, "0");
				writer.AddStyleAttribute(HtmlTextWriterStyle.Height, "100%");
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
			else
			{
				this.RenderEmptyZoneText(writer);
			}
			if (base.DesignMode)
			{
				WebZone.RenderDesignerRegionEndTag(writer);
			}
			WebZone.RenderBodyTableEndTag(writer);
		}

		// Token: 0x06004470 RID: 17520 RVA: 0x000E2A8C File Offset: 0x000E0C8C
		private void RenderEmptyZoneText(HtmlTextWriter writer)
		{
			string emptyZoneText = this.EmptyZoneText;
			if (!string.IsNullOrEmpty(emptyZoneText))
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				writer.AddAttribute(HtmlTextWriterAttribute.Valign, "top");
				Style emptyZoneTextStyle = base.EmptyZoneTextStyle;
				if (!emptyZoneTextStyle.IsEmpty)
				{
					emptyZoneTextStyle.AddAttributesToRender(writer, this);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				writer.Write(emptyZoneText);
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
		}

		// Token: 0x06004471 RID: 17521 RVA: 0x000E2AF0 File Offset: 0x000E0CF0
		private void RenderErrorText(HtmlTextWriter writer, ref bool firstCell)
		{
			string errorText = this.ErrorText;
			if (!string.IsNullOrEmpty(errorText))
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				firstCell = false;
				Label label = new Label();
				label.Text = errorText;
				label.Page = this.Page;
				label.ApplyStyle(base.ErrorStyle);
				label.RenderControl(writer);
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
		}

		// Token: 0x06004472 RID: 17522 RVA: 0x000E2B58 File Offset: 0x000E0D58
		private void RenderInstructionText(HtmlTextWriter writer, ref bool firstCell)
		{
			string instructionText = this.InstructionText;
			if (!string.IsNullOrEmpty(instructionText))
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				firstCell = false;
				Label label = new Label();
				label.Text = instructionText;
				label.Page = this.Page;
				label.ApplyStyle(base.InstructionTextStyle);
				label.RenderControl(writer);
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
		}

		/// <summary>Renders the verbs that apply at the zone level.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the zone's body content. </param>
		// Token: 0x06004473 RID: 17523 RVA: 0x000E2BBF File Offset: 0x000E0DBF
		protected override void RenderVerbs(HtmlTextWriter writer)
		{
			base.RenderVerbsInternal(writer, new WebPartVerb[] { this.OKVerb, this.CancelVerb, this.ApplyVerb });
		}

		/// <summary>Saves any view-state changes that have occurred after a page was posted back to the server.</summary>
		/// <returns>Returns the zone control's current view state. If no view state is associated with the zone, this method returns <see langword="null" />.</returns>
		// Token: 0x06004474 RID: 17524 RVA: 0x000E2BEC File Offset: 0x000E0DEC
		protected override object SaveViewState()
		{
			object[] array = new object[]
			{
				base.SaveViewState(),
				(this._applyVerb != null) ? ((IStateManager)this._applyVerb).SaveViewState() : null,
				(this._cancelVerb != null) ? ((IStateManager)this._cancelVerb).SaveViewState() : null,
				(this._okVerb != null) ? ((IStateManager)this._okVerb).SaveViewState() : null
			};
			for (int i = 0; i < 4; i++)
			{
				if (array[i] != null)
				{
					return array;
				}
			}
			return null;
		}

		/// <summary>Tracks changes to a zone control's view state.</summary>
		// Token: 0x06004475 RID: 17525 RVA: 0x000E2C68 File Offset: 0x000E0E68
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this._applyVerb != null)
			{
				((IStateManager)this._applyVerb).TrackViewState();
			}
			if (this._cancelVerb != null)
			{
				((IStateManager)this._cancelVerb).TrackViewState();
			}
			if (this._okVerb != null)
			{
				((IStateManager)this._okVerb).TrackViewState();
			}
		}

		// Token: 0x04002624 RID: 9764
		private EditorPartCollection _editorParts;

		// Token: 0x04002625 RID: 9765
		private const int baseIndex = 0;

		// Token: 0x04002626 RID: 9766
		private const int applyVerbIndex = 1;

		// Token: 0x04002627 RID: 9767
		private const int cancelVerbIndex = 2;

		// Token: 0x04002628 RID: 9768
		private const int okVerbIndex = 3;

		// Token: 0x04002629 RID: 9769
		private const int viewStateArrayLength = 4;

		// Token: 0x0400262A RID: 9770
		private WebPartVerb _applyVerb;

		// Token: 0x0400262B RID: 9771
		private WebPartVerb _cancelVerb;

		// Token: 0x0400262C RID: 9772
		private WebPartVerb _okVerb;

		// Token: 0x0400262D RID: 9773
		private bool _applyError;

		// Token: 0x0400262E RID: 9774
		private EditorPartChrome _editorPartChrome;

		// Token: 0x0400262F RID: 9775
		private const string applyEventArgument = "apply";

		// Token: 0x04002630 RID: 9776
		private const string cancelEventArgument = "cancel";

		// Token: 0x04002631 RID: 9777
		private const string okEventArgument = "ok";
	}
}
