using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Serves as the base class for all zone controls that act as catalogs. Catalogs contain lists of <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls that users can add to a Web page. </summary>
	// Token: 0x0200052E RID: 1326
	public abstract class CatalogZoneBase : ToolZone, IPostBackDataHandler
	{
		/// <summary>Initializes the class for use by an inherited class instance. This constructor can only be called by an inherited class.</summary>
		// Token: 0x0600432A RID: 17194 RVA: 0x000DCE1F File Offset: 0x000DB01F
		protected CatalogZoneBase()
			: base(WebPartManager.CatalogDisplayMode)
		{
		}

		/// <summary>Gets a reference to a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> object that enables end users to add controls from a catalog to a Web Parts page.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> that enables end users to add controls from the catalog to a Web page.</returns>
		// Token: 0x170013AD RID: 5037
		// (get) Token: 0x0600432B RID: 17195 RVA: 0x000DCE2C File Offset: 0x000DB02C
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Verbs")]
		[WebSysDescription("CatalogZoneBase_AddVerb")]
		public virtual WebPartVerb AddVerb
		{
			get
			{
				if (this._addVerb == null)
				{
					this._addVerb = new WebPartCatalogAddVerb();
					this._addVerb.EventArgument = "add";
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._addVerb).TrackViewState();
					}
				}
				return this._addVerb;
			}
		}

		// Token: 0x170013AE RID: 5038
		// (get) Token: 0x0600432C RID: 17196 RVA: 0x000DCE6A File Offset: 0x000DB06A
		internal string CheckBoxName
		{
			get
			{
				return this.UniqueID + "$_checkbox";
			}
		}

		/// <summary>Gets a reference to the instance of the <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPartChrome" /> class associated with the <see cref="T:System.Web.UI.WebControls.WebParts.CatalogZoneBase" /> zone. </summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPartChrome" /> that is associated with the zone. </returns>
		// Token: 0x170013AF RID: 5039
		// (get) Token: 0x0600432D RID: 17197 RVA: 0x000DCE7C File Offset: 0x000DB07C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public CatalogPartChrome CatalogPartChrome
		{
			get
			{
				if (this._catalogPartChrome == null)
				{
					this._catalogPartChrome = this.CreateCatalogPartChrome();
				}
				return this._catalogPartChrome;
			}
		}

		/// <summary>Gets a collection of all the <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> controls contained in a <see cref="T:System.Web.UI.WebControls.WebParts.CatalogZoneBase" /> zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPartCollection" /> that contains all the individual <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> controls in a zone.</returns>
		/// <exception cref="T:System.InvalidOperationException">A <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> being added to the collection did not have a value assigned to its ID property.</exception>
		// Token: 0x170013B0 RID: 5040
		// (get) Token: 0x0600432E RID: 17198 RVA: 0x000DCE98 File Offset: 0x000DB098
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public CatalogPartCollection CatalogParts
		{
			get
			{
				if (this._catalogParts == null)
				{
					CatalogPartCollection catalogPartCollection = this.CreateCatalogParts();
					if (!base.DesignMode)
					{
						foreach (object obj in catalogPartCollection)
						{
							CatalogPart catalogPart = (CatalogPart)obj;
							if (string.IsNullOrEmpty(catalogPart.ID))
							{
								throw new InvalidOperationException(SR.GetString("CatalogZoneBase_NoCatalogPartID"));
							}
						}
					}
					this._catalogParts = catalogPartCollection;
					this.EnsureChildControls();
				}
				return this._catalogParts;
			}
		}

		/// <summary>Gets a reference to a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> object that enables end users to close the catalog user interface (UI) and return the page to normal browse mode.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> that enables end users to close the catalog UI on the Web page.</returns>
		// Token: 0x170013B1 RID: 5041
		// (get) Token: 0x0600432F RID: 17199 RVA: 0x000DCF2C File Offset: 0x000DB12C
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Verbs")]
		[WebSysDescription("CatalogZoneBase_CloseVerb")]
		public virtual WebPartVerb CloseVerb
		{
			get
			{
				if (this._closeVerb == null)
				{
					this._closeVerb = new WebPartCatalogCloseVerb();
					this._closeVerb.EventArgument = "close";
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._closeVerb).TrackViewState();
					}
				}
				return this._closeVerb;
			}
		}

		/// <summary>Gets or sets a message that appears when a zone contains no controls.</summary>
		/// <returns>A string containing the message that appears in an empty zone. A default culture-specific string is supplied by the .NET Framework.</returns>
		// Token: 0x170013B2 RID: 5042
		// (get) Token: 0x06004330 RID: 17200 RVA: 0x000DCF6C File Offset: 0x000DB16C
		// (set) Token: 0x06004331 RID: 17201 RVA: 0x000DCF9E File Offset: 0x000DB19E
		[WebSysDefaultValue("CatalogZoneBase_DefaultEmptyZoneText")]
		public override string EmptyZoneText
		{
			get
			{
				string text = (string)this.ViewState["EmptyZoneText"];
				if (text != null)
				{
					return text;
				}
				return SR.GetString("CatalogZoneBase_DefaultEmptyZoneText");
			}
			set
			{
				this.ViewState["EmptyZoneText"] = value;
			}
		}

		/// <summary>Gets or sets the text for the header area of a zone.</summary>
		/// <returns>A string that contains the header text for the zone. A default culture-specific string is supplied by the .NET Framework.</returns>
		// Token: 0x170013B3 RID: 5043
		// (get) Token: 0x06004332 RID: 17202 RVA: 0x000DCFB4 File Offset: 0x000DB1B4
		// (set) Token: 0x06004333 RID: 17203 RVA: 0x000D64D5 File Offset: 0x000D46D5
		[WebSysDefaultValue("CatalogZoneBase_HeaderText")]
		public override string HeaderText
		{
			get
			{
				string text = (string)this.ViewState["HeaderText"];
				if (text != null)
				{
					return text;
				}
				return SR.GetString("CatalogZoneBase_HeaderText");
			}
			set
			{
				this.ViewState["HeaderText"] = value;
			}
		}

		/// <summary>Gets or sets the text in a zone that provides directions for end users.</summary>
		/// <returns>A string that contains the directions for end users. A default, culture-specific string is provided by the Web Parts control set.</returns>
		// Token: 0x170013B4 RID: 5044
		// (get) Token: 0x06004334 RID: 17204 RVA: 0x000DCFE8 File Offset: 0x000DB1E8
		// (set) Token: 0x06004335 RID: 17205 RVA: 0x000DD01A File Offset: 0x000DB21A
		[WebSysDefaultValue("CatalogZoneBase_InstructionText")]
		public override string InstructionText
		{
			get
			{
				string text = (string)this.ViewState["InstructionText"];
				if (text != null)
				{
					return text;
				}
				return SR.GetString("CatalogZoneBase_InstructionText");
			}
			set
			{
				this.ViewState["InstructionText"] = value;
			}
		}

		/// <summary>Gets an object that contains style attributes for the <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> controls that are not currently selected in the zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that contains style attributes for the controls that are not currently selected.</returns>
		// Token: 0x170013B5 RID: 5045
		// (get) Token: 0x06004336 RID: 17206 RVA: 0x000DD02D File Offset: 0x000DB22D
		[DefaultValue(null)]
		[NotifyParentProperty(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[WebSysDescription("CatalogZoneBase_PartLinkStyle")]
		public Style PartLinkStyle
		{
			get
			{
				if (this._partLinkStyle == null)
				{
					this._partLinkStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._partLinkStyle).TrackViewState();
					}
				}
				return this._partLinkStyle;
			}
		}

		/// <summary>Gets or sets a string as an identifier for the currently selected <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> control in a zone.</summary>
		/// <returns>A string that serves as the identifier for the currently selected control. The default is the value of the control's <see cref="P:System.Web.UI.Control.ID" /> property.</returns>
		// Token: 0x170013B6 RID: 5046
		// (get) Token: 0x06004337 RID: 17207 RVA: 0x000DD05C File Offset: 0x000DB25C
		// (set) Token: 0x06004338 RID: 17208 RVA: 0x000DD0B0 File Offset: 0x000DB2B0
		[DefaultValue("")]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("CatalogZoneBase_SelectedCatalogPartID")]
		public string SelectedCatalogPartID
		{
			get
			{
				if (!string.IsNullOrEmpty(this._selectedCatalogPartID))
				{
					return this._selectedCatalogPartID;
				}
				if (base.DesignMode)
				{
					return string.Empty;
				}
				CatalogPartCollection catalogParts = this.CatalogParts;
				if (catalogParts != null && catalogParts.Count > 0)
				{
					return catalogParts[0].ID;
				}
				return string.Empty;
			}
			set
			{
				this._selectedCatalogPartID = value;
			}
		}

		// Token: 0x170013B7 RID: 5047
		// (get) Token: 0x06004339 RID: 17209 RVA: 0x000DD0BC File Offset: 0x000DB2BC
		private CatalogPart SelectedCatalogPart
		{
			get
			{
				CatalogPartCollection catalogParts = this.CatalogParts;
				if (catalogParts == null || catalogParts.Count <= 0)
				{
					return null;
				}
				if (string.IsNullOrEmpty(this._selectedCatalogPartID))
				{
					return catalogParts[0];
				}
				return catalogParts[this._selectedCatalogPartID];
			}
		}

		/// <summary>Gets or sets the text alongside the control in the catalog user interface (UI) that allows users to choose which zone to add their selected controls to.</summary>
		/// <returns>A string that contains the text to display alongside the zone selection control. A default culture-specific string is supplied by the .NET Framework. </returns>
		// Token: 0x170013B8 RID: 5048
		// (get) Token: 0x0600433A RID: 17210 RVA: 0x000DD100 File Offset: 0x000DB300
		// (set) Token: 0x0600433B RID: 17211 RVA: 0x000DD132 File Offset: 0x000DB332
		[Localizable(true)]
		[WebSysDefaultValue("CatalogZoneBase_DefaultSelectTargetZoneText")]
		[WebCategory("Behavior")]
		[WebSysDescription("CatalogZoneBase_SelectTargetZoneText")]
		public virtual string SelectTargetZoneText
		{
			get
			{
				string text = (string)this.ViewState["SelectTargetZoneText"];
				if (text != null)
				{
					return text;
				}
				return SR.GetString("CatalogZoneBase_DefaultSelectTargetZoneText");
			}
			set
			{
				this.ViewState["SelectTargetZoneText"] = value;
			}
		}

		/// <summary>Gets an object that contains style attributes for the <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> control that is currently selected in the zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that contains style attributes for the control that is currently selected.</returns>
		// Token: 0x170013B9 RID: 5049
		// (get) Token: 0x0600433C RID: 17212 RVA: 0x000DD145 File Offset: 0x000DB345
		[DefaultValue(null)]
		[NotifyParentProperty(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[WebSysDescription("CatalogZoneBase_SelectedPartLinkStyle")]
		public Style SelectedPartLinkStyle
		{
			get
			{
				if (this._selectedPartLinkStyle == null)
				{
					this._selectedPartLinkStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._selectedPartLinkStyle).TrackViewState();
					}
				}
				return this._selectedPartLinkStyle;
			}
		}

		/// <summary>Gets or sets a value that indicates whether server controls in the catalog display their associated icons in the catalog.</summary>
		/// <returns>
		///     <see langword="true" /> if the icons associated with server controls in the catalog should be displayed; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x170013BA RID: 5050
		// (get) Token: 0x0600433D RID: 17213 RVA: 0x000DD174 File Offset: 0x000DB374
		// (set) Token: 0x0600433E RID: 17214 RVA: 0x000DD19D File Offset: 0x000DB39D
		[DefaultValue(true)]
		[WebCategory("Behavior")]
		[WebSysDescription("CatalogZoneBase_ShowCatalogIcons")]
		public virtual bool ShowCatalogIcons
		{
			get
			{
				object obj = this.ViewState["ShowCatalogIcons"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["ShowCatalogIcons"] = value;
			}
		}

		// Token: 0x170013BB RID: 5051
		// (get) Token: 0x0600433F RID: 17215 RVA: 0x000DD1B5 File Offset: 0x000DB3B5
		private string ZonesID
		{
			get
			{
				return this.UniqueID + "$_zones";
			}
		}

		// Token: 0x06004340 RID: 17216 RVA: 0x000DD1C8 File Offset: 0x000DB3C8
		private void AddSelectedWebParts()
		{
			WebPartZoneBase webPartZoneBase = null;
			if (base.WebPartManager != null)
			{
				webPartZoneBase = base.WebPartManager.Zones[this._selectedZoneID];
			}
			CatalogPart selectedCatalogPart = this.SelectedCatalogPart;
			WebPartDescriptionCollection webPartDescriptionCollection = null;
			if (selectedCatalogPart != null)
			{
				webPartDescriptionCollection = selectedCatalogPart.GetAvailableWebPartDescriptions();
			}
			if (webPartZoneBase != null && webPartZoneBase.AllowLayoutChange && this._selectedCheckBoxValues != null && webPartDescriptionCollection != null)
			{
				ArrayList arrayList = new ArrayList();
				for (int i = 0; i < this._selectedCheckBoxValues.Length; i++)
				{
					string text = this._selectedCheckBoxValues[i];
					WebPartDescription webPartDescription = webPartDescriptionCollection[text];
					if (webPartDescription != null)
					{
						WebPart webPart = selectedCatalogPart.GetWebPart(webPartDescription);
						if (webPart != null)
						{
							arrayList.Add(webPart);
						}
					}
				}
				this.AddWebParts(arrayList, webPartZoneBase);
			}
		}

		// Token: 0x06004341 RID: 17217 RVA: 0x000DD274 File Offset: 0x000DB474
		private void AddWebParts(ArrayList webParts, WebPartZoneBase zone)
		{
			webParts.Reverse();
			foreach (object obj in webParts)
			{
				WebPart webPart = (WebPart)obj;
				WebPartZoneBase webPartZoneBase = zone;
				if (!webPart.AllowZoneChange && webPart.Zone != null)
				{
					webPartZoneBase = webPart.Zone;
				}
				base.WebPartManager.AddWebPart(webPart, webPartZoneBase, 0);
			}
		}

		/// <summary>Switches the Web page from catalog display mode to normal browse mode.</summary>
		// Token: 0x06004342 RID: 17218 RVA: 0x000DD2F0 File Offset: 0x000DB4F0
		protected override void Close()
		{
			if (base.WebPartManager != null)
			{
				base.WebPartManager.DisplayMode = WebPartManager.BrowseDisplayMode;
			}
		}

		/// <summary>Creates an instance of a <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPartChrome" /> object used to render the peripheral user interface (UI) elements for <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> controls in a zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPartChrome" /> that renders the peripheral UI elements for the zone.</returns>
		// Token: 0x06004343 RID: 17219 RVA: 0x000DD30A File Offset: 0x000DB50A
		protected virtual CatalogPartChrome CreateCatalogPartChrome()
		{
			return new CatalogPartChrome(this);
		}

		/// <summary>Provides a base method declaration that derived zones can override to handle the details of creating the <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> controls contained in a zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPartCollection" /> that contains the collection of <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> controls associated with the zone.</returns>
		// Token: 0x06004344 RID: 17220
		protected abstract CatalogPartCollection CreateCatalogParts();

		/// <summary>Creates the set of child controls associated with a <see cref="T:System.Web.UI.WebControls.WebParts.CatalogZoneBase" /> zone.</summary>
		// Token: 0x06004345 RID: 17221 RVA: 0x000DD314 File Offset: 0x000DB514
		protected internal override void CreateChildControls()
		{
			this.Controls.Clear();
			foreach (object obj in this.CatalogParts)
			{
				CatalogPart catalogPart = (CatalogPart)obj;
				catalogPart.SetWebPartManager(base.WebPartManager);
				catalogPart.SetZone(this);
				this.Controls.Add(catalogPart);
			}
		}

		// Token: 0x06004346 RID: 17222 RVA: 0x000DD390 File Offset: 0x000DB590
		internal string GetCheckBoxID(string value)
		{
			return string.Concat(new string[]
			{
				this.ClientID,
				base.ClientIDSeparator.ToString(),
				"_checkbox",
				base.ClientIDSeparator.ToString(),
				value
			});
		}

		/// <summary>Destroys the collection of <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> controls associated with a <see cref="T:System.Web.UI.WebControls.WebParts.CatalogZoneBase" /> zone.</summary>
		// Token: 0x06004347 RID: 17223 RVA: 0x000DD3DF File Offset: 0x000DB5DF
		protected void InvalidateCatalogParts()
		{
			this._catalogParts = null;
			base.ChildControlsCreated = false;
		}

		/// <summary>Loads the state from a previous page request for control properties that should persist across postbacks even when view state is disabled on the control.</summary>
		/// <param name="savedState">The previously saved state data. </param>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="savedState" /> is not a valid control state.</exception>
		// Token: 0x06004348 RID: 17224 RVA: 0x000DD3F0 File Offset: 0x000DB5F0
		protected internal override void LoadControlState(object savedState)
		{
			if (savedState == null)
			{
				base.LoadControlState(null);
				return;
			}
			object[] array = (object[])savedState;
			if (array.Length != 2)
			{
				throw new ArgumentException(SR.GetString("Invalid_ControlState"));
			}
			base.LoadControlState(array[0]);
			if (array[1] != null)
			{
				this._selectedCatalogPartID = (string)array[1];
			}
		}

		/// <summary>Processes the state of the check boxes that correspond to the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls in the catalog, when the page is posted back to the server.</summary>
		/// <param name="postDataKey">The key identifier for the control. </param>
		/// <param name="postCollection">The collection of name/value pairs posted to the server. </param>
		/// <returns>This method, in contrast to the overridden base method, always returns <see langword="false" />, because the class does not expose any change event.</returns>
		// Token: 0x06004349 RID: 17225 RVA: 0x000DD444 File Offset: 0x000DB644
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string text = postCollection[this.CheckBoxName];
			if (!string.IsNullOrEmpty(text))
			{
				base.ValidateEvent(this.CheckBoxName);
				this._selectedCheckBoxValues = text.Split(new char[] { ',' });
			}
			this._selectedZoneID = postCollection[this.ZonesID];
			return false;
		}

		/// <summary>Loads previously saved state information for a zone.</summary>
		/// <param name="savedState">The previously saved state data. </param>
		/// <exception cref="T:System.ArgumentException">The size of the <paramref name="savedState" /> object does not equal the size of the current view-state object. </exception>
		// Token: 0x0600434A RID: 17226 RVA: 0x000DD49C File Offset: 0x000DB69C
		protected override void LoadViewState(object savedState)
		{
			if (savedState == null)
			{
				base.LoadViewState(null);
				return;
			}
			object[] array = (object[])savedState;
			if (array.Length != 5)
			{
				throw new ArgumentException(SR.GetString("ViewState_InvalidViewState"));
			}
			base.LoadViewState(array[0]);
			if (array[1] != null)
			{
				((IStateManager)this.AddVerb).LoadViewState(array[1]);
			}
			if (array[2] != null)
			{
				((IStateManager)this.CloseVerb).LoadViewState(array[2]);
			}
			if (array[3] != null)
			{
				((IStateManager)this.PartLinkStyle).LoadViewState(array[3]);
			}
			if (array[4] != null)
			{
				((IStateManager)this.SelectedPartLinkStyle).LoadViewState(array[4]);
			}
		}

		/// <summary>Registers the page object so that the page requires control state.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x0600434B RID: 17227 RVA: 0x000DD528 File Offset: 0x000DB728
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			Page page = this.Page;
			if (page != null)
			{
				page.RegisterRequiresControlState(this);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event and registers the page object so that it requires postbacks.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.  </param>
		// Token: 0x0600434C RID: 17228 RVA: 0x000DD54D File Offset: 0x000DB74D
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this.CatalogPartChrome.PerformPreRender();
			this.Page.RegisterRequiresPostBack(this);
		}

		/// <summary>Carries out the actions associated with one of the zone verbs, or raises an event that posts back to the server.</summary>
		/// <param name="eventArgument">A <see cref="T:System.String" /> that contains the argument for the event. </param>
		// Token: 0x0600434D RID: 17229 RVA: 0x000DD570 File Offset: 0x000DB770
		protected override void RaisePostBackEvent(string eventArgument)
		{
			string[] array = eventArgument.Split(new char[] { '$' });
			if (array.Length == 2 && array[0] == "select")
			{
				this.SelectedCatalogPartID = array[1];
				return;
			}
			if (string.Equals(eventArgument, "add", StringComparison.OrdinalIgnoreCase))
			{
				if (this.AddVerb.Visible && this.AddVerb.Enabled)
				{
					this.AddSelectedWebParts();
					return;
				}
			}
			else if (string.Equals(eventArgument, "close", StringComparison.OrdinalIgnoreCase))
			{
				if (this.CloseVerb.Visible && this.CloseVerb.Enabled)
				{
					this.Close();
					return;
				}
			}
			else
			{
				base.RaisePostBackEvent(eventArgument);
			}
		}

		/// <summary>Renders the zone to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the zone's content. </param>
		// Token: 0x0600434E RID: 17230 RVA: 0x000DD613 File Offset: 0x000DB813
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			base.Render(writer);
		}

		/// <summary>Overrides the base method to render the body area of a zone derived from the <see cref="T:System.Web.UI.WebControls.WebParts.CatalogZoneBase" /> class.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the zone's body content. </param>
		// Token: 0x0600434F RID: 17231 RVA: 0x000DD630 File Offset: 0x000DB830
		protected override void RenderBody(HtmlTextWriter writer)
		{
			base.RenderBodyTableBeginTag(writer);
			if (base.DesignMode)
			{
				base.RenderDesignerRegionBeginTag(writer, Orientation.Vertical);
			}
			CatalogPartCollection catalogParts = this.CatalogParts;
			if (catalogParts != null && catalogParts.Count > 0)
			{
				bool flag = true;
				if (catalogParts.Count > 1)
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Tr);
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					flag = false;
					this.RenderCatalogPartLinks(writer);
					writer.RenderEndTag();
					writer.RenderEndTag();
				}
				CatalogPartChrome catalogPartChrome = this.CatalogPartChrome;
				if (base.DesignMode)
				{
					using (IEnumerator enumerator = catalogParts.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							CatalogPart catalogPart = (CatalogPart)obj;
							this.RenderCatalogPart(writer, catalogPart, catalogPartChrome, ref flag);
						}
						goto IL_00C7;
					}
				}
				CatalogPart selectedCatalogPart = this.SelectedCatalogPart;
				if (selectedCatalogPart != null)
				{
					this.RenderCatalogPart(writer, selectedCatalogPart, catalogPartChrome, ref flag);
				}
				IL_00C7:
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

		// Token: 0x06004350 RID: 17232 RVA: 0x000DD768 File Offset: 0x000DB968
		private void RenderCatalogPart(HtmlTextWriter writer, CatalogPart catalogPart, CatalogPartChrome chrome, ref bool firstCell)
		{
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			if (!firstCell)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.PaddingTop, "0");
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			firstCell = false;
			chrome.RenderCatalogPart(writer, catalogPart);
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		/// <summary>Renders the links to the individual <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> controls in a <see cref="T:System.Web.UI.WebControls.WebParts.CatalogZoneBase" /> zone.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the contents of the links to the zone's controls. </param>
		// Token: 0x06004351 RID: 17233 RVA: 0x000DD7A4 File Offset: 0x000DB9A4
		protected virtual void RenderCatalogPartLinks(HtmlTextWriter writer)
		{
			this.RenderInstructionText(writer);
			CatalogPart selectedCatalogPart = this.SelectedCatalogPart;
			foreach (object obj in this.CatalogParts)
			{
				CatalogPart catalogPart = (CatalogPart)obj;
				WebPartDescriptionCollection availableWebPartDescriptions = catalogPart.GetAvailableWebPartDescriptions();
				int num = ((availableWebPartDescriptions != null) ? availableWebPartDescriptions.Count : 0);
				string displayTitle = catalogPart.DisplayTitle;
				string text = displayTitle + " (" + num.ToString(CultureInfo.CurrentCulture) + ")";
				if (catalogPart == selectedCatalogPart)
				{
					Label label = new Label();
					label.Text = text;
					label.Page = this.Page;
					label.ApplyStyle(this.SelectedPartLinkStyle);
					label.RenderControl(writer);
				}
				else
				{
					string text2 = "select$" + catalogPart.ID;
					ZoneLinkButton zoneLinkButton = new ZoneLinkButton(this, text2);
					zoneLinkButton.Text = text;
					zoneLinkButton.ToolTip = SR.GetString("CatalogZoneBase_SelectCatalogPart", new object[] { displayTitle });
					zoneLinkButton.Page = this.Page;
					zoneLinkButton.ApplyStyle(this.PartLinkStyle);
					zoneLinkButton.RenderControl(writer);
				}
				writer.WriteBreak();
			}
			writer.WriteBreak();
		}

		// Token: 0x06004352 RID: 17234 RVA: 0x000DD8F0 File Offset: 0x000DBAF0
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

		/// <summary>Renders the footer area for a <see cref="T:System.Web.UI.WebControls.WebParts.CatalogZoneBase" /> zone.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that renders the footer area for the zone. </param>
		// Token: 0x06004353 RID: 17235 RVA: 0x000DD954 File Offset: 0x000DBB54
		protected override void RenderFooter(HtmlTextWriter writer)
		{
			writer.AddStyleAttribute(HtmlTextWriterStyle.Margin, "4px");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			DropDownList dropDownList = new DropDownList();
			dropDownList.ClientIDMode = ClientIDMode.AutoID;
			dropDownList.ID = this.ZonesID;
			if (base.DesignMode)
			{
				dropDownList.Items.Add(SR.GetString("Zone_SampleHeaderText"));
			}
			else if (base.WebPartManager != null && base.WebPartManager.Zones != null)
			{
				foreach (object obj in base.WebPartManager.Zones)
				{
					WebPartZoneBase webPartZoneBase = (WebPartZoneBase)obj;
					if (webPartZoneBase.AllowLayoutChange)
					{
						ListItem listItem = new ListItem(webPartZoneBase.DisplayTitle, webPartZoneBase.ID);
						if (string.Equals(webPartZoneBase.ID, this._selectedZoneID, StringComparison.OrdinalIgnoreCase))
						{
							listItem.Selected = true;
						}
						dropDownList.Items.Add(listItem);
					}
				}
			}
			base.LabelStyle.AddAttributesToRender(writer, this);
			if (dropDownList.Items.Count > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.For, dropDownList.ClientID);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Label);
			writer.Write(this.SelectTargetZoneText);
			writer.RenderEndTag();
			writer.Write("&nbsp;");
			dropDownList.ApplyStyle(base.EditUIStyle);
			if (dropDownList.Items.Count > 0)
			{
				dropDownList.RenderControl(writer);
			}
			writer.Write("&nbsp;");
			this.RenderVerbs(writer);
			writer.RenderEndTag();
		}

		// Token: 0x06004354 RID: 17236 RVA: 0x000DDAE0 File Offset: 0x000DBCE0
		private void RenderInstructionText(HtmlTextWriter writer)
		{
			string instructionText = this.InstructionText;
			if (!string.IsNullOrEmpty(instructionText))
			{
				Label label = new Label();
				label.Text = instructionText;
				label.Page = this.Page;
				label.ApplyStyle(base.InstructionTextStyle);
				label.RenderControl(writer);
				writer.WriteBreak();
				writer.WriteBreak();
			}
		}

		/// <summary>Renders the verbs in the footer area of a <see cref="T:System.Web.UI.WebControls.WebParts.CatalogZoneBase" /> zone.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that renders the verbs for the zone. </param>
		// Token: 0x06004355 RID: 17237 RVA: 0x000DDB34 File Offset: 0x000DBD34
		protected override void RenderVerbs(HtmlTextWriter writer)
		{
			int num = 0;
			bool flag = false;
			CatalogPart selectedCatalogPart = this.SelectedCatalogPart;
			if (selectedCatalogPart != null)
			{
				WebPartDescriptionCollection availableWebPartDescriptions = selectedCatalogPart.GetAvailableWebPartDescriptions();
				num = ((availableWebPartDescriptions != null) ? availableWebPartDescriptions.Count : 0);
			}
			if (num == 0)
			{
				flag = this.AddVerb.Enabled;
				this.AddVerb.Enabled = false;
			}
			try
			{
				base.RenderVerbsInternal(writer, new WebPartVerb[] { this.AddVerb, this.CloseVerb });
			}
			finally
			{
				if (num == 0)
				{
					this.AddVerb.Enabled = flag;
				}
			}
		}

		/// <summary>Saves any changes in a <see cref="T:System.Web.UI.WebControls.WebParts.CatalogZoneBase" /> control's state that occur after the Web page is posted back to the server.</summary>
		/// <returns>An <see cref="T:System.Object" /> that contains the state data for the control. If there have been no changes to the state, the method returns <see langword="null" />.</returns>
		// Token: 0x06004356 RID: 17238 RVA: 0x000DDBC0 File Offset: 0x000DBDC0
		protected internal override object SaveControlState()
		{
			object[] array = new object[2];
			array[0] = base.SaveControlState();
			if (!string.IsNullOrEmpty(this._selectedCatalogPartID))
			{
				array[1] = this._selectedCatalogPartID;
			}
			for (int i = 0; i < 2; i++)
			{
				if (array[i] != null)
				{
					return array;
				}
			}
			return null;
		}

		/// <summary>Saves any view-state changes that have occurred after a page was posted back to the server.</summary>
		/// <returns>Returns the zone control's current view state. If no view state is associated with the zone, this method returns <see langword="null" />.</returns>
		// Token: 0x06004357 RID: 17239 RVA: 0x000DDC08 File Offset: 0x000DBE08
		protected override object SaveViewState()
		{
			object[] array = new object[]
			{
				base.SaveViewState(),
				(this._addVerb != null) ? ((IStateManager)this._addVerb).SaveViewState() : null,
				(this._closeVerb != null) ? ((IStateManager)this._closeVerb).SaveViewState() : null,
				(this._partLinkStyle != null) ? ((IStateManager)this._partLinkStyle).SaveViewState() : null,
				(this._selectedPartLinkStyle != null) ? ((IStateManager)this._selectedPartLinkStyle).SaveViewState() : null
			};
			for (int i = 0; i < 5; i++)
			{
				if (array[i] != null)
				{
					return array;
				}
			}
			return null;
		}

		/// <summary>Tracks changes to a zone control's view state.</summary>
		// Token: 0x06004358 RID: 17240 RVA: 0x000DDCA0 File Offset: 0x000DBEA0
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this._addVerb != null)
			{
				((IStateManager)this._addVerb).TrackViewState();
			}
			if (this._closeVerb != null)
			{
				((IStateManager)this._closeVerb).TrackViewState();
			}
			if (this._partLinkStyle != null)
			{
				((IStateManager)this._partLinkStyle).TrackViewState();
			}
			if (this._selectedPartLinkStyle != null)
			{
				((IStateManager)this._selectedPartLinkStyle).TrackViewState();
			}
		}

		/// <summary>Implements the <see cref="M:System.Web.UI.IPostBackDataHandler.LoadPostData(System.String,System.Collections.Specialized.NameValueCollection)" /> method by calling the <see cref="M:System.Web.UI.WebControls.WebParts.CatalogZoneBase.LoadPostData(System.String,System.Collections.Specialized.NameValueCollection)" /> method of the <see cref="T:System.Web.UI.WebControls.WebParts.CatalogZoneBase" /> class.</summary>
		/// <param name="postDataKey">The key identifier for the control. </param>
		/// <param name="postCollection">The collection of name/value pairs posted to the server. </param>
		/// <returns>
		///     <see langword="true" /> if an event should be raised to indicate that data has changed; otherwise <see langword="false" />. </returns>
		// Token: 0x06004359 RID: 17241 RVA: 0x000DDCFF File Offset: 0x000DBEFF
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IPostBackDataHandler.RaisePostDataChangedEvent" />.</summary>
		// Token: 0x0600435A RID: 17242 RVA: 0x00006164 File Offset: 0x00004364
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
		}

		// Token: 0x040025C2 RID: 9666
		private CatalogPartCollection _catalogParts;

		// Token: 0x040025C3 RID: 9667
		private string[] _selectedCheckBoxValues;

		// Token: 0x040025C4 RID: 9668
		private string _selectedZoneID;

		// Token: 0x040025C5 RID: 9669
		private string _selectedCatalogPartID;

		// Token: 0x040025C6 RID: 9670
		private const int baseIndex = 0;

		// Token: 0x040025C7 RID: 9671
		private const int addVerbIndex = 1;

		// Token: 0x040025C8 RID: 9672
		private const int closeVerbIndex = 2;

		// Token: 0x040025C9 RID: 9673
		private const int partLinkStyleIndex = 3;

		// Token: 0x040025CA RID: 9674
		private const int selectedPartLinkStyleIndex = 4;

		// Token: 0x040025CB RID: 9675
		private const int viewStateArrayLength = 5;

		// Token: 0x040025CC RID: 9676
		private const int selectedCatalogPartIDIndex = 1;

		// Token: 0x040025CD RID: 9677
		private const int controlStateArrayLength = 2;

		// Token: 0x040025CE RID: 9678
		private WebPartVerb _addVerb;

		// Token: 0x040025CF RID: 9679
		private WebPartVerb _closeVerb;

		// Token: 0x040025D0 RID: 9680
		private Style _partLinkStyle;

		// Token: 0x040025D1 RID: 9681
		private Style _selectedPartLinkStyle;

		// Token: 0x040025D2 RID: 9682
		private CatalogPartChrome _catalogPartChrome;

		// Token: 0x040025D3 RID: 9683
		private const string addEventArgument = "add";

		// Token: 0x040025D4 RID: 9684
		private const string closeEventArgument = "close";

		// Token: 0x040025D5 RID: 9685
		private const string selectEventArgument = "select";
	}
}
