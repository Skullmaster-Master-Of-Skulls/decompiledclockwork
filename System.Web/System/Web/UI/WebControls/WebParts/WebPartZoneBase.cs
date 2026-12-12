using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Serves as the base class for all zone controls that act as containers for <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> (or other server or user) controls.</summary>
	// Token: 0x020005B8 RID: 1464
	[Designer("System.Web.UI.Design.WebControls.WebParts.WebPartZoneBaseDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public abstract class WebPartZoneBase : WebZone, IPostBackEventHandler, IWebPartMenuUser
	{
		/// <summary>Gets or sets a value that indicates whether the layout of <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls can be changed within a zone.</summary>
		/// <returns>
		///     <see langword="true" /> if the layout can be changed; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x170015B2 RID: 5554
		// (get) Token: 0x060049F1 RID: 18929 RVA: 0x000F5370 File Offset: 0x000F3570
		// (set) Token: 0x060049F2 RID: 18930 RVA: 0x000F5399 File Offset: 0x000F3599
		[DefaultValue(true)]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("WebPartZoneBase_AllowLayoutChange")]
		public virtual bool AllowLayoutChange
		{
			get
			{
				object obj = this.ViewState["AllowLayoutChange"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["AllowLayoutChange"] = value;
			}
		}

		/// <summary>Gets or sets the color for the border of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> control.</summary>
		/// <returns>A <see cref="T:System.Drawing.Color" /> that contains the border color. The default color is <see cref="P:System.Drawing.Color.Gray" />.</returns>
		// Token: 0x170015B3 RID: 5555
		// (get) Token: 0x060049F3 RID: 18931 RVA: 0x000F53B1 File Offset: 0x000F35B1
		// (set) Token: 0x060049F4 RID: 18932 RVA: 0x0009E4A4 File Offset: 0x0009C6A4
		[DefaultValue(typeof(Color), "Gray")]
		public override Color BorderColor
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return Color.Gray;
				}
				return base.BorderColor;
			}
			set
			{
				base.BorderColor = value;
			}
		}

		/// <summary>Gets or sets the kind of border that surrounds a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.BorderStyle" /> object that contains the kind of border. The default is <see cref="F:System.Web.UI.WebControls.BorderStyle.Solid" />.</returns>
		// Token: 0x170015B4 RID: 5556
		// (get) Token: 0x060049F5 RID: 18933 RVA: 0x000F53C7 File Offset: 0x000F35C7
		// (set) Token: 0x060049F6 RID: 18934 RVA: 0x0009E4B5 File Offset: 0x0009C6B5
		[DefaultValue(BorderStyle.Solid)]
		public override BorderStyle BorderStyle
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return BorderStyle.Solid;
				}
				return base.BorderStyle;
			}
			set
			{
				base.BorderStyle = value;
			}
		}

		/// <summary>Gets or sets the width of the border that surrounds a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> control.</summary>
		/// <returns>The width in the specified <see cref="T:System.Web.UI.WebControls.Unit" /> of the border that surrounds a zone. The default is 1.</returns>
		// Token: 0x170015B5 RID: 5557
		// (get) Token: 0x060049F7 RID: 18935 RVA: 0x000F53D9 File Offset: 0x000F35D9
		// (set) Token: 0x060049F8 RID: 18936 RVA: 0x0009E4C6 File Offset: 0x0009C6C6
		[DefaultValue(typeof(Unit), "1")]
		public override Unit BorderWidth
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return 1;
				}
				return base.BorderWidth;
			}
			set
			{
				base.BorderWidth = value;
			}
		}

		/// <summary>Gets a reference to a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> object that enables end users to close the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls in a zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> that enables end users to close <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls.</returns>
		// Token: 0x170015B6 RID: 5558
		// (get) Token: 0x060049F9 RID: 18937 RVA: 0x000F53F0 File Offset: 0x000F35F0
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Verbs")]
		[WebSysDescription("WebPartZoneBase_CloseVerb")]
		public virtual WebPartVerb CloseVerb
		{
			get
			{
				if (this._closeVerb == null)
				{
					this._closeVerb = new WebPartCloseVerb();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._closeVerb).TrackViewState();
					}
				}
				return this._closeVerb;
			}
		}

		/// <summary>Gets a reference to a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> object that enables end users to create connections between <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> that creates a connection between two <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls.</returns>
		// Token: 0x170015B7 RID: 5559
		// (get) Token: 0x060049FA RID: 18938 RVA: 0x000F541E File Offset: 0x000F361E
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Verbs")]
		[WebSysDescription("WebPartZoneBase_ConnectVerb")]
		public virtual WebPartVerb ConnectVerb
		{
			get
			{
				if (this._connectVerb == null)
				{
					this._connectVerb = new WebPartConnectVerb();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._connectVerb).TrackViewState();
					}
				}
				return this._connectVerb;
			}
		}

		/// <summary>Gets a reference to a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> object that enables end users to delete the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls in a zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> that enables end users to delete <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls.</returns>
		// Token: 0x170015B8 RID: 5560
		// (get) Token: 0x060049FB RID: 18939 RVA: 0x000F544C File Offset: 0x000F364C
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Verbs")]
		[WebSysDescription("WebPartZoneBase_DeleteVerb")]
		public virtual WebPartVerb DeleteVerb
		{
			get
			{
				if (this._deleteVerb == null)
				{
					this._deleteVerb = new WebPartDeleteVerb();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._deleteVerb).TrackViewState();
					}
				}
				return this._deleteVerb;
			}
		}

		/// <summary>Gets the current value of the text being used as the title for a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> zone when the zone itself is visible.</summary>
		/// <returns>A string that contains the title text for a zone. The default is the value of the base <see cref="P:System.Web.UI.WebControls.WebParts.WebZone.HeaderText" /> property.</returns>
		// Token: 0x170015B9 RID: 5561
		// (get) Token: 0x060049FC RID: 18940 RVA: 0x000F547C File Offset: 0x000F367C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string DisplayTitle
		{
			get
			{
				string headerText = this.HeaderText;
				if (!string.IsNullOrEmpty(headerText))
				{
					return headerText;
				}
				string id = this.ID;
				if (!string.IsNullOrEmpty(id))
				{
					return id;
				}
				int num = 1;
				if (base.WebPartManager != null)
				{
					num = base.WebPartManager.Zones.IndexOf(this) + 1;
				}
				return SR.GetString("WebPartZoneBase_DisplayTitleFallback", new object[] { num.ToString(CultureInfo.CurrentCulture) });
			}
		}

		/// <summary>Gets a value that indicates whether <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls can be dragged into or out of a zone.</summary>
		/// <returns>A Boolean value that indicates whether controls can be dragged. </returns>
		// Token: 0x170015BA RID: 5562
		// (get) Token: 0x060049FD RID: 18941 RVA: 0x000F54E8 File Offset: 0x000F36E8
		protected internal bool DragDropEnabled
		{
			get
			{
				return !base.DesignMode && base.RenderClientScript && this.AllowLayoutChange && base.WebPartManager != null && base.WebPartManager.DisplayMode.AllowPageDesign;
			}
		}

		/// <summary>Gets or sets the color around the border of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> zone and its drop-cue regions when a user is dragging a control.</summary>
		/// <returns>A <see cref="T:System.Drawing.Color" /> that contains the highlight color. The default color is <see cref="P:System.Drawing.Color.Blue" />.</returns>
		// Token: 0x170015BB RID: 5563
		// (get) Token: 0x060049FE RID: 18942 RVA: 0x000F551C File Offset: 0x000F371C
		// (set) Token: 0x060049FF RID: 18943 RVA: 0x000F5554 File Offset: 0x000F3754
		[DefaultValue(typeof(Color), "Blue")]
		[TypeConverter(typeof(WebColorConverter))]
		[WebCategory("Appearance")]
		[WebSysDescription("WebPartZoneBase_DragHighlightColor")]
		public virtual Color DragHighlightColor
		{
			get
			{
				object obj = this.ViewState["DragHighlightColor"];
				if (obj != null)
				{
					Color color = (Color)obj;
					if (!color.IsEmpty)
					{
						return color;
					}
				}
				return Color.Blue;
			}
			set
			{
				this.ViewState["DragHighlightColor"] = value;
			}
		}

		/// <summary>Gets a reference to a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> object that enables end users to edit <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls in a zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> that enables end users to edit <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls.</returns>
		// Token: 0x170015BC RID: 5564
		// (get) Token: 0x06004A00 RID: 18944 RVA: 0x000F556C File Offset: 0x000F376C
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Verbs")]
		[WebSysDescription("WebPartZoneBase_EditVerb")]
		public virtual WebPartVerb EditVerb
		{
			get
			{
				if (this._editVerb == null)
				{
					this._editVerb = new WebPartEditVerb();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._editVerb).TrackViewState();
					}
				}
				return this._editVerb;
			}
		}

		/// <summary>Gets or sets a message that appears when a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> control contains no <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls.</summary>
		/// <returns>A string containing the message that appears in an empty zone. A default culture-specific string is supplied by the .NET Framework.</returns>
		// Token: 0x170015BD RID: 5565
		// (get) Token: 0x06004A01 RID: 18945 RVA: 0x000F559C File Offset: 0x000F379C
		// (set) Token: 0x06004A02 RID: 18946 RVA: 0x000DCF9E File Offset: 0x000DB19E
		[WebSysDefaultValue("WebPartZoneBase_DefaultEmptyZoneText")]
		public override string EmptyZoneText
		{
			get
			{
				string text = (string)this.ViewState["EmptyZoneText"];
				if (text != null)
				{
					return text;
				}
				return SR.GetString("WebPartZoneBase_DefaultEmptyZoneText");
			}
			set
			{
				this.ViewState["EmptyZoneText"] = value;
			}
		}

		/// <summary>Gets a reference to a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> object that enables end users to export an XML definition file for each <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control in a zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> that enables end users to export a definition file for <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls.</returns>
		// Token: 0x170015BE RID: 5566
		// (get) Token: 0x06004A03 RID: 18947 RVA: 0x000F55CE File Offset: 0x000F37CE
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Verbs")]
		[WebSysDescription("WebPartZoneBase_ExportVerb")]
		public virtual WebPartVerb ExportVerb
		{
			get
			{
				if (this._exportVerb == null)
				{
					this._exportVerb = new WebPartExportVerb();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._exportVerb).TrackViewState();
					}
				}
				return this._exportVerb;
			}
		}

		/// <summary>Gets a value indicating whether a zone has a footer area.</summary>
		/// <returns>
		///     <see langword="true" /> if the zone has a footer area; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x170015BF RID: 5567
		// (get) Token: 0x06004A04 RID: 18948 RVA: 0x00007722 File Offset: 0x00005922
		protected override bool HasFooter
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether a zone has a header area.</summary>
		/// <returns>
		///     <see langword="true" /> if the zone has a header area; otherwise, <see langword="false" />. The default value is <see langword="false" /> when the page is in normal <see cref="F:System.Web.UI.WebControls.WebParts.WebPartManager.BrowseDisplayMode" />.</returns>
		// Token: 0x170015C0 RID: 5568
		// (get) Token: 0x06004A05 RID: 18949 RVA: 0x000F55FC File Offset: 0x000F37FC
		protected override bool HasHeader
		{
			get
			{
				bool flag = false;
				if (base.DesignMode)
				{
					flag = true;
				}
				else if (base.WebPartManager != null)
				{
					flag = base.WebPartManager.DisplayMode.AllowPageDesign;
				}
				return flag;
			}
		}

		/// <summary>Gets a reference to a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> object used to access Help content for <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls in a zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> that enables users to access Help content on the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls in a zone.</returns>
		// Token: 0x170015C1 RID: 5569
		// (get) Token: 0x06004A06 RID: 18950 RVA: 0x000F5631 File Offset: 0x000F3831
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Verbs")]
		[WebSysDescription("WebPartZoneBase_HelpVerb")]
		public virtual WebPartVerb HelpVerb
		{
			get
			{
				if (this._helpVerb == null)
				{
					this._helpVerb = new WebPartHelpVerb();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._helpVerb).TrackViewState();
					}
				}
				return this._helpVerb;
			}
		}

		// Token: 0x170015C2 RID: 5570
		// (get) Token: 0x06004A07 RID: 18951 RVA: 0x000F565F File Offset: 0x000F385F
		internal WebPartMenu Menu
		{
			get
			{
				if (this._menu == null)
				{
					this._menu = new WebPartMenu(this);
				}
				return this._menu;
			}
		}

		/// <summary>Gets style attributes that are applied to the check mark image that appears on a verbs menu next to the selected verb text.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that contains the style attributes for check mark images in a verbs menu. </returns>
		// Token: 0x170015C3 RID: 5571
		// (get) Token: 0x06004A08 RID: 18952 RVA: 0x000F567B File Offset: 0x000F387B
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[WebSysDescription("WebPartZoneBase_MenuCheckImageStyle")]
		public Style MenuCheckImageStyle
		{
			get
			{
				if (this._menuCheckImageStyle == null)
				{
					this._menuCheckImageStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._menuCheckImageStyle).TrackViewState();
					}
				}
				return this._menuCheckImageStyle;
			}
		}

		/// <summary>Gets or sets the URL to an image used as a check mark in the verbs menu of each <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control in a zone.</summary>
		/// <returns>A string that represents the URL to an image used as a check mark. The default value is an empty string ("").</returns>
		// Token: 0x170015C4 RID: 5572
		// (get) Token: 0x06004A09 RID: 18953 RVA: 0x000F56AC File Offset: 0x000F38AC
		// (set) Token: 0x06004A0A RID: 18954 RVA: 0x000F56D9 File Offset: 0x000F38D9
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebCategory("Appearance")]
		[WebSysDescription("WebPartZoneBase_MenuCheckImageUrl")]
		public virtual string MenuCheckImageUrl
		{
			get
			{
				string text = (string)this.ViewState["MenuCheckImageUrl"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["MenuCheckImageUrl"] = value;
			}
		}

		/// <summary>Gets style attributes that are applied to the label of a verbs menu in the title bar of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control when a user positions the mouse pointer over the label.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that contains the style attributes for the label in a verbs menu. </returns>
		// Token: 0x170015C5 RID: 5573
		// (get) Token: 0x06004A0B RID: 18955 RVA: 0x000F56EC File Offset: 0x000F38EC
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[WebSysDescription("WebPartZoneBase_MenuLabelHoverStyle")]
		public Style MenuLabelHoverStyle
		{
			get
			{
				if (this._menuLabelHoverStyle == null)
				{
					this._menuLabelHoverStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._menuLabelHoverStyle).TrackViewState();
					}
				}
				return this._menuLabelHoverStyle;
			}
		}

		/// <summary>Gets style information for the label of the verbs drop-down menu that appears in the title bar of each <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control in a zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that contains style information for the label of the verbs menu. </returns>
		// Token: 0x170015C6 RID: 5574
		// (get) Token: 0x06004A0C RID: 18956 RVA: 0x000F571A File Offset: 0x000F391A
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[WebSysDescription("WebPartZoneBase_MenuLabelStyle")]
		public Style MenuLabelStyle
		{
			get
			{
				if (this._menuLabelStyle == null)
				{
					this._menuLabelStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._menuLabelStyle).TrackViewState();
					}
				}
				return this._menuLabelStyle;
			}
		}

		/// <summary>Gets or sets the value that serves as a label for the verbs drop-down menu in the title bar of each <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control in a zone.</summary>
		/// <returns>A string containing the text that appears in the label for the verbs menu. The default is an empty string ("").</returns>
		// Token: 0x170015C7 RID: 5575
		// (get) Token: 0x06004A0D RID: 18957 RVA: 0x000F5748 File Offset: 0x000F3948
		// (set) Token: 0x06004A0E RID: 18958 RVA: 0x000F5775 File Offset: 0x000F3975
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDescription("WebPartZoneBase_MenuLabelText")]
		public virtual string MenuLabelText
		{
			get
			{
				string text = (string)this.ViewState["MenuLabelText"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["MenuLabelText"] = value;
			}
		}

		/// <summary>Gets or sets the URL to an image that opens the verbs drop-down menu in the title bar of each <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control in a zone.</summary>
		/// <returns>A string that represents the URL to an image used to open the verbs drop-down menu. The default value is an empty string ("").</returns>
		// Token: 0x170015C8 RID: 5576
		// (get) Token: 0x06004A0F RID: 18959 RVA: 0x000F5788 File Offset: 0x000F3988
		// (set) Token: 0x06004A10 RID: 18960 RVA: 0x000F57B5 File Offset: 0x000F39B5
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebCategory("Appearance")]
		[WebSysDescription("WebPartZoneBase_MenuPopupImageUrl")]
		public virtual string MenuPopupImageUrl
		{
			get
			{
				string text = (string)this.ViewState["MenuPopupImageUrl"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["MenuPopupImageUrl"] = value;
			}
		}

		/// <summary>Gets style attributes for the drop-down verbs menu that appears on <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls in a zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartMenuStyle" /> that contains style attributes for the verbs menu.</returns>
		// Token: 0x170015C9 RID: 5577
		// (get) Token: 0x06004A11 RID: 18961 RVA: 0x000F57C8 File Offset: 0x000F39C8
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[WebSysDescription("WebPartZoneBase_MenuPopupStyle")]
		public WebPartMenuStyle MenuPopupStyle
		{
			get
			{
				if (this._menuPopupStyle == null)
				{
					this._menuPopupStyle = new WebPartMenuStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._menuPopupStyle).TrackViewState();
					}
				}
				return this._menuPopupStyle;
			}
		}

		/// <summary>Gets style information for the appearance of a verb in a verbs drop-down menu when an end user positions the mouse pointer over the verb.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that contains style information for a verb when a user positions the mouse pointer over the verb.</returns>
		// Token: 0x170015CA RID: 5578
		// (get) Token: 0x06004A12 RID: 18962 RVA: 0x000F57F6 File Offset: 0x000F39F6
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[WebSysDescription("WebPartZoneBase_MenuVerbHoverStyle")]
		public Style MenuVerbHoverStyle
		{
			get
			{
				if (this._menuVerbHoverStyle == null)
				{
					this._menuVerbHoverStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._menuVerbHoverStyle).TrackViewState();
					}
				}
				return this._menuVerbHoverStyle;
			}
		}

		/// <summary>Gets style information for the appearance of a verb in a verbs drop-down menu when the menu is displayed.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that contains style information for a verb displayed in a verbs menu.</returns>
		// Token: 0x170015CB RID: 5579
		// (get) Token: 0x06004A13 RID: 18963 RVA: 0x000F5824 File Offset: 0x000F3A24
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[WebSysDescription("WebPartZoneBase_MenuVerbStyle")]
		public Style MenuVerbStyle
		{
			get
			{
				if (this._menuVerbStyle == null)
				{
					this._menuVerbStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._menuVerbStyle).TrackViewState();
					}
				}
				return this._menuVerbStyle;
			}
		}

		/// <summary>Gets a reference to a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> object that enables end users to minimize <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls in a zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> that enables end users to minimize <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls.</returns>
		// Token: 0x170015CC RID: 5580
		// (get) Token: 0x06004A14 RID: 18964 RVA: 0x000F5852 File Offset: 0x000F3A52
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Verbs")]
		[WebSysDescription("WebPartZoneBase_MinimizeVerb")]
		public virtual WebPartVerb MinimizeVerb
		{
			get
			{
				if (this._minimizeVerb == null)
				{
					this._minimizeVerb = new WebPartMinimizeVerb();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._minimizeVerb).TrackViewState();
					}
				}
				return this._minimizeVerb;
			}
		}

		/// <summary>Gets or sets a value that indicates whether controls in a zone are arranged vertically or horizontally.</summary>
		/// <returns>An <see cref="T:System.Web.UI.WebControls.Orientation" /> value that determines how controls in a zone are arranged. The default orientation is <see cref="F:System.Web.UI.WebControls.Orientation.Vertical" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value is not one of the enumerated <see cref="T:System.Web.UI.WebControls.Orientation" /> values.</exception>
		// Token: 0x170015CD RID: 5581
		// (get) Token: 0x06004A15 RID: 18965 RVA: 0x000F5880 File Offset: 0x000F3A80
		// (set) Token: 0x06004A16 RID: 18966 RVA: 0x000F58A9 File Offset: 0x000F3AA9
		[DefaultValue(Orientation.Vertical)]
		[WebCategory("Layout")]
		[WebSysDescription("WebPartZoneBase_LayoutOrientation")]
		public virtual Orientation LayoutOrientation
		{
			get
			{
				object obj = this.ViewState["LayoutOrientation"];
				if (obj == null)
				{
					return Orientation.Vertical;
				}
				return (Orientation)((int)obj);
			}
			set
			{
				if (value < Orientation.Horizontal || value > Orientation.Vertical)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["LayoutOrientation"] = (int)value;
			}
		}

		/// <summary>Gets a reference to a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> object that enables end users to restore <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls in a zone to normal size.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> that enables end users to restore <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls.</returns>
		// Token: 0x170015CE RID: 5582
		// (get) Token: 0x06004A17 RID: 18967 RVA: 0x000F58D4 File Offset: 0x000F3AD4
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Verbs")]
		[WebSysDescription("WebPartZoneBase_RestoreVerb")]
		public virtual WebPartVerb RestoreVerb
		{
			get
			{
				if (this._restoreVerb == null)
				{
					this._restoreVerb = new WebPartRestoreVerb();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._restoreVerb).TrackViewState();
					}
				}
				return this._restoreVerb;
			}
		}

		/// <summary>Gets style information for the appearance of a selected <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control in a zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that contains style information for the selected <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</returns>
		// Token: 0x170015CF RID: 5583
		// (get) Token: 0x06004A18 RID: 18968 RVA: 0x000F5902 File Offset: 0x000F3B02
		[DefaultValue(null)]
		[NotifyParentProperty(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("WebPart")]
		[WebSysDescription("WebPartZoneBase_SelectedPartChromeStyle")]
		public Style SelectedPartChromeStyle
		{
			get
			{
				if (this._selectedPartChromeStyle == null)
				{
					this._selectedPartChromeStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._selectedPartChromeStyle).TrackViewState();
					}
				}
				return this._selectedPartChromeStyle;
			}
		}

		/// <summary>Gets or sets a value that indicates whether title icons are displayed in the title bar of each <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control in a zone.</summary>
		/// <returns>
		///     <see langword="true" /> if title icons are displayed; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x170015D0 RID: 5584
		// (get) Token: 0x06004A19 RID: 18969 RVA: 0x000F5930 File Offset: 0x000F3B30
		// (set) Token: 0x06004A1A RID: 18970 RVA: 0x000F5959 File Offset: 0x000F3B59
		[DefaultValue(true)]
		[WebCategory("WebPart")]
		[WebSysDescription("WebPartZoneBase_ShowTitleIcons")]
		public virtual bool ShowTitleIcons
		{
			get
			{
				object obj = this.ViewState["ShowTitleIcons"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["ShowTitleIcons"] = value;
			}
		}

		/// <summary>Gets or sets the type of button used for the verbs in the title bar of <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ButtonType" /> that indicates what type of button is used for the verbs in the title bar of a control.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value for the property is not one of the <see cref="T:System.Web.UI.WebControls.ButtonType" /> values.</exception>
		// Token: 0x170015D1 RID: 5585
		// (get) Token: 0x06004A1B RID: 18971 RVA: 0x000F5974 File Offset: 0x000F3B74
		// (set) Token: 0x06004A1C RID: 18972 RVA: 0x000F599D File Offset: 0x000F3B9D
		[DefaultValue(ButtonType.Image)]
		[WebCategory("Appearance")]
		[WebSysDescription("WebPartZoneBase_TitleBarVerbButtonType")]
		public virtual ButtonType TitleBarVerbButtonType
		{
			get
			{
				object obj = this.ViewState["TitleBarVerbButtonType"];
				if (obj != null)
				{
					return (ButtonType)obj;
				}
				return ButtonType.Image;
			}
			set
			{
				if (value < ButtonType.Button || value > ButtonType.Link)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["TitleBarVerbButtonType"] = value;
			}
		}

		/// <summary>Gets style attributes for verbs in the title bar of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that contains style attributes for verbs.</returns>
		// Token: 0x170015D2 RID: 5586
		// (get) Token: 0x06004A1D RID: 18973 RVA: 0x000F59C8 File Offset: 0x000F3BC8
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[WebSysDescription("WebPartZoneBase_TitleBarVerbStyle")]
		public Style TitleBarVerbStyle
		{
			get
			{
				if (this._titleBarVerbStyle == null)
				{
					this._titleBarVerbStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._titleBarVerbStyle).TrackViewState();
					}
				}
				return this._titleBarVerbStyle;
			}
		}

		/// <summary>Gets or sets the kind of button associated with the verbs that exist in a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> zone when accessed with an older browser. </summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ButtonType" /> that determines what kind of button is associated with the verbs in a zone. </returns>
		// Token: 0x170015D3 RID: 5587
		// (get) Token: 0x06004A1E RID: 18974 RVA: 0x000F59F6 File Offset: 0x000F3BF6
		// (set) Token: 0x06004A1F RID: 18975 RVA: 0x000F59FE File Offset: 0x000F3BFE
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override ButtonType VerbButtonType
		{
			get
			{
				return base.VerbButtonType;
			}
			set
			{
				base.VerbButtonType = value;
			}
		}

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartChrome" /> object that determines the peripheral rendering for <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls in the zone. </summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartChrome" /> that determines rendering for controls in the zone.</returns>
		// Token: 0x170015D4 RID: 5588
		// (get) Token: 0x06004A20 RID: 18976 RVA: 0x000F5A07 File Offset: 0x000F3C07
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public WebPartChrome WebPartChrome
		{
			get
			{
				if (this._webPartChrome == null)
				{
					this._webPartChrome = this.CreateWebPartChrome();
				}
				return this._webPartChrome;
			}
		}

		/// <summary>Gets the collection of Web Parts controls contained within a zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartCollection" /> that contains references to all the Web Parts controls in a zone.</returns>
		// Token: 0x170015D5 RID: 5589
		// (get) Token: 0x06004A21 RID: 18977 RVA: 0x000F5A24 File Offset: 0x000F3C24
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public WebPartCollection WebParts
		{
			get
			{
				if (base.DesignMode)
				{
					WebPart[] array = new WebPart[this.Controls.Count];
					this.Controls.CopyTo(array, 0);
					return new WebPartCollection(array);
				}
				WebPartCollection webPartCollection;
				if (base.WebPartManager != null)
				{
					webPartCollection = base.WebPartManager.GetWebPartsForZone(this);
				}
				else
				{
					webPartCollection = new WebPartCollection();
				}
				return webPartCollection;
			}
		}

		/// <summary>Gets or sets a value indicating how the verbs should be rendered on <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls in the zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerbRenderMode" /> enumeration value indicating how verbs should be rendered on <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls. The default value is <see cref="F:System.Web.UI.WebControls.WebParts.WebPartVerbRenderMode.Menu" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value for the property is not one of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerbRenderMode" /> values.</exception>
		// Token: 0x170015D6 RID: 5590
		// (get) Token: 0x06004A22 RID: 18978 RVA: 0x000F5A7C File Offset: 0x000F3C7C
		// (set) Token: 0x06004A23 RID: 18979 RVA: 0x000F5AA5 File Offset: 0x000F3CA5
		[DefaultValue(WebPartVerbRenderMode.Menu)]
		[WebCategory("WebPart")]
		[WebSysDescription("WebPartZoneBase_WebPartVerbRenderMode")]
		public virtual WebPartVerbRenderMode WebPartVerbRenderMode
		{
			get
			{
				object obj = this.ViewState["WebPartVerbRenderMode"];
				if (obj == null)
				{
					return WebPartVerbRenderMode.Menu;
				}
				return (WebPartVerbRenderMode)((int)obj);
			}
			set
			{
				if (value < WebPartVerbRenderMode.Menu || value > WebPartVerbRenderMode.TitleBar)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["WebPartVerbRenderMode"] = (int)value;
			}
		}

		/// <summary>Occurs when the verbs are created for a zone that derives from the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> class.</summary>
		// Token: 0x14000125 RID: 293
		// (add) Token: 0x06004A24 RID: 18980 RVA: 0x000F5AD0 File Offset: 0x000F3CD0
		// (remove) Token: 0x06004A25 RID: 18981 RVA: 0x000F5AE3 File Offset: 0x000F3CE3
		[WebCategory("Action")]
		[WebSysDescription("WebPartZoneBase_CreateVerbs")]
		public event WebPartVerbsEventHandler CreateVerbs
		{
			add
			{
				base.Events.AddHandler(WebPartZoneBase.CreateVerbsEvent, value);
			}
			remove
			{
				base.Events.RemoveHandler(WebPartZoneBase.CreateVerbsEvent, value);
			}
		}

		/// <summary>Closes a selected <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control in a zone.</summary>
		/// <param name="webPart">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" />  control to be closed.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="webPart" /> is <see langword="null" />.</exception>
		// Token: 0x06004A26 RID: 18982 RVA: 0x000F5AF6 File Offset: 0x000F3CF6
		protected virtual void CloseWebPart(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (base.WebPartManager != null && webPart.AllowClose && this.AllowLayoutChange)
			{
				base.WebPartManager.CloseWebPart(webPart);
			}
		}

		/// <summary>Initiates the process of creating a connection between two <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls.</summary>
		/// <param name="webPart">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" />  control that initiates the connection with another selected <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" />  control. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="webPart" /> is <see langword="null" />.</exception>
		// Token: 0x06004A27 RID: 18983 RVA: 0x000F5B2C File Offset: 0x000F3D2C
		protected virtual void ConnectWebPart(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (base.WebPartManager != null && base.WebPartManager.DisplayMode == WebPartManager.ConnectDisplayMode && webPart != base.WebPartManager.SelectedWebPart && webPart.AllowConnect)
			{
				base.WebPartManager.BeginWebPartConnecting(webPart);
			}
		}

		/// <summary>Creates the set of child controls contained in a zone.</summary>
		// Token: 0x06004A28 RID: 18984 RVA: 0x000F5B84 File Offset: 0x000F3D84
		protected internal override void CreateChildControls()
		{
			if (base.DesignMode)
			{
				this.Controls.Clear();
				WebPartCollection initialWebParts = this.GetInitialWebParts();
				foreach (object obj in initialWebParts)
				{
					WebPart webPart = (WebPart)obj;
					this.Controls.Add(webPart);
				}
			}
		}

		/// <summary>Creates a <see cref="T:System.Web.UI.ControlCollection" /> object that contains all the controls in a zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ControlCollection" /> that contains references to the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls in a zone.</returns>
		// Token: 0x06004A29 RID: 18985 RVA: 0x000F5BF8 File Offset: 0x000F3DF8
		protected override ControlCollection CreateControlCollection()
		{
			if (base.DesignMode)
			{
				return new ControlCollection(this);
			}
			return new EmptyControlCollection(this);
		}

		/// <summary>Creates a set of style characteristics that apply to a zone control when it is visible.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that contains style attributes for a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" />.</returns>
		// Token: 0x06004A2A RID: 18986 RVA: 0x000F5C10 File Offset: 0x000F3E10
		protected override Style CreateControlStyle()
		{
			return new Style
			{
				BorderColor = Color.Gray,
				BorderStyle = BorderStyle.Solid,
				BorderWidth = 1
			};
		}

		/// <summary>Enables derived zones to substitute a custom <see cref="T:System.Web.UI.WebControls.WebParts.WebPartChrome" /> object to change the appearance of <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls in a zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartChrome" /> that determines how <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls in a zone are rendered.</returns>
		// Token: 0x06004A2B RID: 18987 RVA: 0x000F5C42 File Offset: 0x000F3E42
		protected virtual WebPartChrome CreateWebPartChrome()
		{
			return new WebPartChrome(this, base.WebPartManager);
		}

		/// <summary>Deletes a selected <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control in a zone.</summary>
		/// <param name="webPart">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control to be deleted. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="webPart" /> is <see langword="null" />.</exception>
		// Token: 0x06004A2C RID: 18988 RVA: 0x000F5C50 File Offset: 0x000F3E50
		protected virtual void DeleteWebPart(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (base.WebPartManager != null && this.AllowLayoutChange)
			{
				base.WebPartManager.DeleteWebPart(webPart);
			}
		}

		/// <summary>Initiates the process of editing a selected <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control in a zone.</summary>
		/// <param name="webPart">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control to be edited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="webPart" /> is <see langword="null" />.</exception>
		// Token: 0x06004A2D RID: 18989 RVA: 0x000F5C7C File Offset: 0x000F3E7C
		protected virtual void EditWebPart(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (base.WebPartManager != null && base.WebPartManager.DisplayMode == WebPartManager.EditDisplayMode && webPart != base.WebPartManager.SelectedWebPart)
			{
				base.WebPartManager.BeginWebPartEditing(webPart);
			}
		}

		/// <summary>Returns the actual or effective current <see cref="T:System.Web.UI.WebControls.WebParts.PartChromeType" /> value of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control, given the <see cref="P:System.Web.UI.WebControls.WebParts.WebZone.PartChromeType" /> property of the zone and the current display mode of the Web Parts page.</summary>
		/// <param name="part">A <see cref="T:System.Web.UI.WebControls.WebParts.Part" /> control for which the zone needs to retrieve the current <see cref="P:System.Web.UI.WebControls.WebParts.Part.ChromeType" /> setting.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.PartChromeType" /> value that contains the kind of border that currently frames Web Parts controls contained by a zone.</returns>
		// Token: 0x06004A2E RID: 18990 RVA: 0x000F5CCC File Offset: 0x000F3ECC
		public override PartChromeType GetEffectiveChromeType(Part part)
		{
			PartChromeType partChromeType = base.GetEffectiveChromeType(part);
			if (base.WebPartManager != null && base.WebPartManager.DisplayMode.AllowPageDesign)
			{
				if (partChromeType == PartChromeType.None)
				{
					partChromeType = PartChromeType.TitleOnly;
				}
				else if (partChromeType == PartChromeType.BorderOnly)
				{
					partChromeType = PartChromeType.TitleAndBorder;
				}
			}
			return partChromeType;
		}

		/// <summary>Gets an initial collection of <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls contained in a zone, based on a template or some storage medium.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartCollection" /> that contains the initial set of <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls that belong in a zone.</returns>
		// Token: 0x06004A2F RID: 18991
		protected internal abstract WebPartCollection GetInitialWebParts();

		/// <summary>Loads previously saved state information for a zone.</summary>
		/// <param name="savedState">The previously saved state. </param>
		/// <exception cref="T:System.ArgumentException">The size of the <paramref name="savedState" /> object does not equal the size of the current view-state object. </exception>
		// Token: 0x06004A30 RID: 18992 RVA: 0x000F5D0C File Offset: 0x000F3F0C
		protected override void LoadViewState(object savedState)
		{
			if (savedState == null)
			{
				base.LoadViewState(null);
				return;
			}
			object[] array = (object[])savedState;
			if (array.Length != 18)
			{
				throw new ArgumentException(SR.GetString("ViewState_InvalidViewState"));
			}
			base.LoadViewState(array[0]);
			if (array[1] != null)
			{
				((IStateManager)this.SelectedPartChromeStyle).LoadViewState(array[1]);
			}
			if (array[2] != null)
			{
				((IStateManager)this.CloseVerb).LoadViewState(array[2]);
			}
			if (array[3] != null)
			{
				((IStateManager)this.ConnectVerb).LoadViewState(array[3]);
			}
			if (array[4] != null)
			{
				((IStateManager)this.DeleteVerb).LoadViewState(array[4]);
			}
			if (array[5] != null)
			{
				((IStateManager)this.EditVerb).LoadViewState(array[5]);
			}
			if (array[6] != null)
			{
				((IStateManager)this.HelpVerb).LoadViewState(array[6]);
			}
			if (array[7] != null)
			{
				((IStateManager)this.MinimizeVerb).LoadViewState(array[7]);
			}
			if (array[8] != null)
			{
				((IStateManager)this.RestoreVerb).LoadViewState(array[8]);
			}
			if (array[9] != null)
			{
				((IStateManager)this.ExportVerb).LoadViewState(array[9]);
			}
			if (array[10] != null)
			{
				((IStateManager)this.MenuPopupStyle).LoadViewState(array[10]);
			}
			if (array[11] != null)
			{
				((IStateManager)this.MenuLabelStyle).LoadViewState(array[11]);
			}
			if (array[12] != null)
			{
				((IStateManager)this.MenuLabelHoverStyle).LoadViewState(array[12]);
			}
			if (array[13] != null)
			{
				((IStateManager)this.MenuCheckImageStyle).LoadViewState(array[13]);
			}
			if (array[14] != null)
			{
				((IStateManager)this.MenuVerbStyle).LoadViewState(array[14]);
			}
			if (array[15] != null)
			{
				((IStateManager)this.MenuVerbHoverStyle).LoadViewState(array[15]);
			}
			if (array[16] != null)
			{
				((IStateManager)base.ControlStyle).LoadViewState(array[16]);
			}
			if (array[17] != null)
			{
				((IStateManager)this.TitleBarVerbStyle).LoadViewState(array[17]);
			}
		}

		// Token: 0x06004A31 RID: 18993 RVA: 0x000F5EA0 File Offset: 0x000F40A0
		private void CreateZoneVerbs()
		{
			WebPartVerbsEventArgs e = new WebPartVerbsEventArgs();
			this.OnCreateVerbs(e);
			this._verbs = e.Verbs;
		}

		// Token: 0x06004A32 RID: 18994 RVA: 0x000F5EC6 File Offset: 0x000F40C6
		private bool IsDefaultVerbEvent(string[] eventArguments)
		{
			return eventArguments.Length == 2;
		}

		// Token: 0x06004A33 RID: 18995 RVA: 0x000F5ECE File Offset: 0x000F40CE
		private bool IsDragEvent(string[] eventArguments)
		{
			return eventArguments.Length == 3 && string.Equals(eventArguments[0], "Drag", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06004A34 RID: 18996 RVA: 0x000F5EE6 File Offset: 0x000F40E6
		private bool IsPartVerbEvent(string[] eventArguments)
		{
			return eventArguments.Length == 3 && string.Equals(eventArguments[0], "partverb", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06004A35 RID: 18997 RVA: 0x000F5EFE File Offset: 0x000F40FE
		private bool IsZoneVerbEvent(string[] eventArguments)
		{
			return eventArguments.Length == 3 && string.Equals(eventArguments[0], "zoneverb", StringComparison.OrdinalIgnoreCase);
		}

		/// <summary>Minimizes a selected <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control in a zone.</summary>
		/// <param name="webPart">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control to be minimized. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="webPart" /> is <see langword="null" />.</exception>
		// Token: 0x06004A36 RID: 18998 RVA: 0x000F5F16 File Offset: 0x000F4116
		protected virtual void MinimizeWebPart(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (webPart.ChromeState == PartChromeState.Normal && webPart.AllowMinimize && this.AllowLayoutChange)
			{
				webPart.ChromeState = PartChromeState.Minimized;
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.WebParts.WebPartZoneBase.CreateVerbs" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06004A37 RID: 18999 RVA: 0x000F5F48 File Offset: 0x000F4148
		protected virtual void OnCreateVerbs(WebPartVerbsEventArgs e)
		{
			WebPartVerbsEventHandler webPartVerbsEventHandler = (WebPartVerbsEventHandler)base.Events[WebPartZoneBase.CreateVerbsEvent];
			if (webPartVerbsEventHandler != null)
			{
				webPartVerbsEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06004A38 RID: 19000 RVA: 0x000F5F76 File Offset: 0x000F4176
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this.CreateZoneVerbs();
			this.WebPartChrome.PerformPreRender();
		}

		/// <summary>Updates the status of the current collection of <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls in a zone, based on the changes that have occurred since the most recent postback event.</summary>
		/// <param name="eventArgument">The postback argument. </param>
		// Token: 0x06004A39 RID: 19001 RVA: 0x000F5F90 File Offset: 0x000F4190
		protected virtual void RaisePostBackEvent(string eventArgument)
		{
			if (string.IsNullOrEmpty(eventArgument))
			{
				return;
			}
			string[] array = eventArgument.Split(new char[] { ':' });
			if (!this.IsDragEvent(array))
			{
				base.ValidateEvent(this.UniqueID, eventArgument);
			}
			if (base.WebPartManager == null)
			{
				return;
			}
			WebPartCollection webParts = base.WebPartManager.WebParts;
			if (this.IsDefaultVerbEvent(array))
			{
				string text = array[0];
				string text2 = array[1];
				WebPart webPart = webParts[text2];
				if (webPart != null && !webPart.IsClosed)
				{
					if (string.Equals(text, "close", StringComparison.OrdinalIgnoreCase))
					{
						if (this.CloseVerb.Visible && this.CloseVerb.Enabled)
						{
							this.CloseWebPart(webPart);
							return;
						}
					}
					else if (string.Equals(text, "connect", StringComparison.OrdinalIgnoreCase))
					{
						if (this.ConnectVerb.Visible && this.ConnectVerb.Enabled)
						{
							this.ConnectWebPart(webPart);
							return;
						}
					}
					else if (string.Equals(text, "delete", StringComparison.OrdinalIgnoreCase))
					{
						if (this.DeleteVerb.Visible && this.DeleteVerb.Enabled)
						{
							this.DeleteWebPart(webPart);
							return;
						}
					}
					else if (string.Equals(text, "edit", StringComparison.OrdinalIgnoreCase))
					{
						if (this.EditVerb.Visible && this.EditVerb.Enabled)
						{
							this.EditWebPart(webPart);
							return;
						}
					}
					else if (string.Equals(text, "minimize", StringComparison.OrdinalIgnoreCase))
					{
						if (this.MinimizeVerb.Visible && this.MinimizeVerb.Enabled)
						{
							this.MinimizeWebPart(webPart);
							return;
						}
					}
					else if (string.Equals(text, "restore", StringComparison.OrdinalIgnoreCase) && this.RestoreVerb.Visible && this.RestoreVerb.Enabled)
					{
						this.RestoreWebPart(webPart);
						return;
					}
				}
			}
			else if (this.IsDragEvent(array))
			{
				string text3 = array[1];
				string text4 = null;
				if (text3.StartsWith("WebPart_", StringComparison.Ordinal))
				{
					text4 = text3.Substring("WebPart_".Length);
				}
				int num = int.Parse(array[2], CultureInfo.InvariantCulture);
				WebPart webPart2 = webParts[text4];
				if (webPart2 != null && !webPart2.IsClosed)
				{
					if (this.WebParts.Contains(webPart2) && webPart2.ZoneIndex < num)
					{
						num--;
					}
					WebPartZoneBase zone = webPart2.Zone;
					if (this.AllowLayoutChange && base.WebPartManager.DisplayMode.AllowPageDesign && zone != null && zone.AllowLayoutChange && (webPart2.AllowZoneChange || zone == this))
					{
						base.WebPartManager.MoveWebPart(webPart2, this, num);
						return;
					}
				}
			}
			else if (this.IsPartVerbEvent(array))
			{
				string text5 = array[1];
				string text6 = array[2];
				WebPart webPart3 = webParts[text6];
				if (webPart3 != null && !webPart3.IsClosed)
				{
					WebPartVerb webPartVerb = webPart3.Verbs[text5];
					if (webPartVerb != null && webPartVerb.Visible && webPartVerb.Enabled)
					{
						webPartVerb.ServerClickHandler(webPartVerb, new WebPartEventArgs(webPart3));
						return;
					}
				}
			}
			else if (this.IsZoneVerbEvent(array))
			{
				this.CreateZoneVerbs();
				string text7 = array[1];
				string text8 = array[2];
				WebPart webPart4 = webParts[text8];
				if (webPart4 != null && !webPart4.IsClosed)
				{
					WebPartVerb webPartVerb2 = this._verbs[text7];
					if (webPartVerb2 != null && webPartVerb2.Visible && webPartVerb2.Enabled)
					{
						webPartVerb2.ServerClickHandler(webPartVerb2, new WebPartEventArgs(webPart4));
					}
				}
			}
		}

		/// <summary>Renders the zone to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the zone's content. </param>
		// Token: 0x06004A3A RID: 19002 RVA: 0x000F6320 File Offset: 0x000F4520
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			this._borderColor = this.BorderColor;
			this._borderStyle = this.BorderStyle;
			this._borderWidth = this.BorderWidth;
			if (base.ControlStyleCreated)
			{
				this.BorderColor = Color.Empty;
				this.BorderStyle = BorderStyle.NotSet;
				this.BorderWidth = Unit.Empty;
			}
			base.Render(writer);
			if (base.ControlStyleCreated)
			{
				this.BorderColor = this._borderColor;
				this.BorderStyle = this._borderStyle;
				this.BorderWidth = this._borderWidth;
			}
		}

		/// <summary>Overrides the base method to render the body area of a zone derived from the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> class.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the zone's body content. </param>
		// Token: 0x06004A3B RID: 19003 RVA: 0x000F63C0 File Offset: 0x000F45C0
		protected override void RenderBody(HtmlTextWriter writer)
		{
			Orientation layoutOrientation = this.LayoutOrientation;
			if ((base.DesignMode || (base.WebPartManager != null && base.WebPartManager.DisplayMode.AllowPageDesign)) && (this._borderColor != Color.Empty || this._borderStyle != BorderStyle.NotSet || this._borderWidth != Unit.Empty))
			{
				new Style
				{
					BorderColor = this._borderColor,
					BorderStyle = this._borderStyle,
					BorderWidth = this._borderWidth
				}.AddAttributesToRender(writer, this);
			}
			base.RenderBodyTableBeginTag(writer);
			if (base.DesignMode)
			{
				base.RenderDesignerRegionBeginTag(writer, layoutOrientation);
			}
			if (layoutOrientation == Orientation.Horizontal)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			}
			bool dragDropEnabled = this.DragDropEnabled;
			if (dragDropEnabled)
			{
				this.RenderDropCue(writer);
			}
			WebPartCollection webParts = this.WebParts;
			if (webParts == null || webParts.Count == 0)
			{
				this.RenderEmptyZoneBody(writer);
			}
			else
			{
				WebPartChrome webPartChrome = this.WebPartChrome;
				foreach (object obj in webParts)
				{
					WebPart webPart = (WebPart)obj;
					if (webPart.ChromeState == PartChromeState.Minimized)
					{
						PartChromeType effectiveChromeType = this.GetEffectiveChromeType(webPart);
						if (effectiveChromeType == PartChromeType.None || effectiveChromeType == PartChromeType.BorderOnly)
						{
							writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
						}
					}
					if (layoutOrientation == Orientation.Vertical)
					{
						writer.RenderBeginTag(HtmlTextWriterTag.Tr);
					}
					else
					{
						writer.AddStyleAttribute(HtmlTextWriterStyle.Height, "100%");
						writer.AddAttribute(HtmlTextWriterAttribute.Valign, "top");
					}
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					webPartChrome.RenderWebPart(writer, webPart);
					writer.RenderEndTag();
					if (layoutOrientation == Orientation.Vertical)
					{
						writer.RenderEndTag();
					}
					if (dragDropEnabled)
					{
						this.RenderDropCue(writer);
					}
				}
				if (layoutOrientation == Orientation.Vertical)
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Tr);
					writer.AddStyleAttribute(HtmlTextWriterStyle.Padding, "0");
					writer.AddStyleAttribute(HtmlTextWriterStyle.Height, "100%");
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					writer.RenderEndTag();
					writer.RenderEndTag();
				}
				else
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
					writer.AddStyleAttribute(HtmlTextWriterStyle.Padding, "0");
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					writer.RenderEndTag();
				}
			}
			if (layoutOrientation == Orientation.Horizontal)
			{
				writer.RenderEndTag();
			}
			if (base.DesignMode)
			{
				WebZone.RenderDesignerRegionEndTag(writer);
			}
			WebZone.RenderBodyTableEndTag(writer);
		}

		/// <summary>Renders user interface (UI) elements to indicate to an end user where a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control that is being dragged can be dropped within a zone.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the UI elements that indicate where a control can be dropped. </param>
		// Token: 0x06004A3C RID: 19004 RVA: 0x000F65FC File Offset: 0x000F47FC
		protected virtual void RenderDropCue(HtmlTextWriter writer)
		{
			if (this.LayoutOrientation == Orientation.Vertical)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				writer.AddStyleAttribute(HtmlTextWriterStyle.PaddingTop, "1");
				writer.AddStyleAttribute(HtmlTextWriterStyle.PaddingBottom, "1");
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				this.RenderDropCueIBar(writer, Orientation.Horizontal);
				writer.RenderEndTag();
				writer.RenderEndTag();
				return;
			}
			writer.AddStyleAttribute(HtmlTextWriterStyle.PaddingLeft, "1");
			writer.AddStyleAttribute(HtmlTextWriterStyle.PaddingRight, "1");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			this.RenderDropCueIBar(writer, Orientation.Vertical);
			writer.RenderEndTag();
		}

		// Token: 0x06004A3D RID: 19005 RVA: 0x000F6684 File Offset: 0x000F4884
		private void RenderDropCueIBar(HtmlTextWriter writer, Orientation orientation)
		{
			string text = ColorTranslator.ToHtml(this.DragHighlightColor);
			string text2 = "solid 3px " + text;
			writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			if (orientation == Orientation.Horizontal)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
				writer.AddStyleAttribute("border-left", text2);
				writer.AddStyleAttribute("border-right", text2);
			}
			else
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Height, "100%");
				writer.AddStyleAttribute("border-top", text2);
				writer.AddStyleAttribute("border-bottom", text2);
			}
			writer.AddStyleAttribute(HtmlTextWriterStyle.Visibility, "hidden");
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			if (orientation == Orientation.Vertical)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Align, "center");
			}
			writer.AddStyleAttribute(HtmlTextWriterStyle.FontSize, "0px");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			if (orientation == Orientation.Horizontal)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Margin, "2px 0px 2px 0px");
				writer.AddStyleAttribute(HtmlTextWriterStyle.Height, "2px");
				writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
			}
			else
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Margin, "0px 2px 0px 2px");
				writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "2px");
				writer.AddStyleAttribute(HtmlTextWriterStyle.Height, "100%");
			}
			writer.AddStyleAttribute(HtmlTextWriterStyle.BackgroundColor, text);
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x06004A3E RID: 19006 RVA: 0x000F67D8 File Offset: 0x000F49D8
		private void RenderEmptyZoneBody(HtmlTextWriter writer)
		{
			bool flag = this.LayoutOrientation == Orientation.Vertical;
			bool flag2 = !flag;
			string emptyZoneText = this.EmptyZoneText;
			bool flag3 = !base.DesignMode && this.AllowLayoutChange && base.WebPartManager != null && base.WebPartManager.DisplayMode.AllowPageDesign && !string.IsNullOrEmpty(emptyZoneText);
			if (flag)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			}
			if (flag3)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Valign, "top");
			}
			if (flag2)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
			}
			else
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Height, "100%");
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			if (flag3)
			{
				Style emptyZoneTextStyle = base.EmptyZoneTextStyle;
				if (!emptyZoneTextStyle.IsEmpty)
				{
					emptyZoneTextStyle.AddAttributesToRender(writer, this);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.Write(emptyZoneText);
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
			if (flag)
			{
				writer.RenderEndTag();
			}
			if (flag3 && this.DragDropEnabled)
			{
				this.RenderDropCue(writer);
			}
		}

		/// <summary>Overrides the base method to render the header of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> zone that contains <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the content of the header. </param>
		// Token: 0x06004A3F RID: 19007 RVA: 0x000F68C8 File Offset: 0x000F4AC8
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
			writer.AddStyleAttribute(HtmlTextWriterStyle.WhiteSpace, "nowrap");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.Write(this.DisplayTitle);
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		/// <summary>Restores a selected <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control that was minimized to normal state.</summary>
		/// <param name="webPart">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control to be restored. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="webPart" /> is <see langword="null" />.</exception>
		// Token: 0x06004A40 RID: 19008 RVA: 0x000F69FF File Offset: 0x000F4BFF
		protected virtual void RestoreWebPart(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (webPart.ChromeState == PartChromeState.Minimized && this.AllowLayoutChange)
			{
				webPart.ChromeState = PartChromeState.Normal;
			}
		}

		/// <summary>Saves any view-state changes that have occurred after a page was posted back to the server.</summary>
		/// <returns>Returns the zone control's current view state. If no view state is associated with the zone, this method returns <see langword="null" />.</returns>
		// Token: 0x06004A41 RID: 19009 RVA: 0x000F6A28 File Offset: 0x000F4C28
		protected override object SaveViewState()
		{
			object[] array = new object[]
			{
				base.SaveViewState(),
				(this._selectedPartChromeStyle != null) ? ((IStateManager)this._selectedPartChromeStyle).SaveViewState() : null,
				(this._closeVerb != null) ? ((IStateManager)this._closeVerb).SaveViewState() : null,
				(this._connectVerb != null) ? ((IStateManager)this._connectVerb).SaveViewState() : null,
				(this._deleteVerb != null) ? ((IStateManager)this._deleteVerb).SaveViewState() : null,
				(this._editVerb != null) ? ((IStateManager)this._editVerb).SaveViewState() : null,
				(this._helpVerb != null) ? ((IStateManager)this._helpVerb).SaveViewState() : null,
				(this._minimizeVerb != null) ? ((IStateManager)this._minimizeVerb).SaveViewState() : null,
				(this._restoreVerb != null) ? ((IStateManager)this._restoreVerb).SaveViewState() : null,
				(this._exportVerb != null) ? ((IStateManager)this._exportVerb).SaveViewState() : null,
				(this._menuPopupStyle != null) ? ((IStateManager)this._menuPopupStyle).SaveViewState() : null,
				(this._menuLabelStyle != null) ? ((IStateManager)this._menuLabelStyle).SaveViewState() : null,
				(this._menuLabelHoverStyle != null) ? ((IStateManager)this._menuLabelHoverStyle).SaveViewState() : null,
				(this._menuCheckImageStyle != null) ? ((IStateManager)this._menuCheckImageStyle).SaveViewState() : null,
				(this._menuVerbStyle != null) ? ((IStateManager)this._menuVerbStyle).SaveViewState() : null,
				(this._menuVerbHoverStyle != null) ? ((IStateManager)this._menuVerbHoverStyle).SaveViewState() : null,
				base.ControlStyleCreated ? ((IStateManager)base.ControlStyle).SaveViewState() : null,
				(this._titleBarVerbStyle != null) ? ((IStateManager)this._titleBarVerbStyle).SaveViewState() : null
			};
			for (int i = 0; i < 18; i++)
			{
				if (array[i] != null)
				{
					return array;
				}
			}
			return null;
		}

		/// <summary>Begins the process of tracking view-state changes to a zone so that they can be stored in a <see cref="T:System.Web.UI.StateBag" /> object, and accessed through the <see cref="P:System.Web.UI.Control.ViewState" /> property.</summary>
		// Token: 0x06004A42 RID: 19010 RVA: 0x000F6C10 File Offset: 0x000F4E10
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this._selectedPartChromeStyle != null)
			{
				((IStateManager)this._selectedPartChromeStyle).TrackViewState();
			}
			if (this._closeVerb != null)
			{
				((IStateManager)this._closeVerb).TrackViewState();
			}
			if (this._connectVerb != null)
			{
				((IStateManager)this._connectVerb).TrackViewState();
			}
			if (this._deleteVerb != null)
			{
				((IStateManager)this._deleteVerb).TrackViewState();
			}
			if (this._editVerb != null)
			{
				((IStateManager)this._editVerb).TrackViewState();
			}
			if (this._helpVerb != null)
			{
				((IStateManager)this._helpVerb).TrackViewState();
			}
			if (this._minimizeVerb != null)
			{
				((IStateManager)this._minimizeVerb).TrackViewState();
			}
			if (this._restoreVerb != null)
			{
				((IStateManager)this._restoreVerb).TrackViewState();
			}
			if (this._exportVerb != null)
			{
				((IStateManager)this._exportVerb).TrackViewState();
			}
			if (this._menuPopupStyle != null)
			{
				((IStateManager)this._menuPopupStyle).TrackViewState();
			}
			if (this._menuLabelStyle != null)
			{
				((IStateManager)this._menuLabelStyle).TrackViewState();
			}
			if (this._menuLabelHoverStyle != null)
			{
				((IStateManager)this._menuLabelHoverStyle).TrackViewState();
			}
			if (this._menuCheckImageStyle != null)
			{
				((IStateManager)this._menuCheckImageStyle).TrackViewState();
			}
			if (this._menuVerbStyle != null)
			{
				((IStateManager)this._menuVerbStyle).TrackViewState();
			}
			if (this._menuVerbHoverStyle != null)
			{
				((IStateManager)this._menuVerbHoverStyle).TrackViewState();
			}
			if (base.ControlStyleCreated)
			{
				((IStateManager)base.ControlStyle).TrackViewState();
			}
			if (this._titleBarVerbStyle != null)
			{
				((IStateManager)this._titleBarVerbStyle).TrackViewState();
			}
		}

		// Token: 0x06004A43 RID: 19011 RVA: 0x000F6D68 File Offset: 0x000F4F68
		internal WebPartVerbCollection VerbsForWebPart(WebPart webPart)
		{
			WebPartVerbCollection webPartVerbCollection = new WebPartVerbCollection();
			WebPartVerbCollection verbs = webPart.Verbs;
			if (verbs != null)
			{
				foreach (object obj in verbs)
				{
					WebPartVerb webPartVerb = (WebPartVerb)obj;
					if (webPartVerb.ServerClickHandler != null)
					{
						webPartVerb.SetEventArgumentPrefix("partverb:");
					}
					webPartVerbCollection.Add(webPartVerb);
				}
			}
			if (this._verbs != null)
			{
				foreach (object obj2 in this._verbs)
				{
					WebPartVerb webPartVerb2 = (WebPartVerb)obj2;
					if (webPartVerb2.ServerClickHandler != null)
					{
						webPartVerb2.SetEventArgumentPrefix("zoneverb:");
					}
					webPartVerbCollection.Add(webPartVerb2);
				}
			}
			WebPartVerb minimizeVerb = this.MinimizeVerb;
			minimizeVerb.SetEventArgumentPrefix("minimize:");
			webPartVerbCollection.Add(minimizeVerb);
			WebPartVerb restoreVerb = this.RestoreVerb;
			restoreVerb.SetEventArgumentPrefix("restore:");
			webPartVerbCollection.Add(restoreVerb);
			WebPartVerb closeVerb = this.CloseVerb;
			closeVerb.SetEventArgumentPrefix("close:");
			webPartVerbCollection.Add(closeVerb);
			WebPartVerb deleteVerb = this.DeleteVerb;
			deleteVerb.SetEventArgumentPrefix("delete:");
			webPartVerbCollection.Add(deleteVerb);
			WebPartVerb editVerb = this.EditVerb;
			editVerb.SetEventArgumentPrefix("edit:");
			webPartVerbCollection.Add(editVerb);
			WebPartVerb connectVerb = this.ConnectVerb;
			connectVerb.SetEventArgumentPrefix("connect:");
			webPartVerbCollection.Add(connectVerb);
			webPartVerbCollection.Add(this.ExportVerb);
			webPartVerbCollection.Add(this.HelpVerb);
			return webPartVerbCollection;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IPostBackEventHandler.RaisePostBackEvent(System.String)" />.</summary>
		/// <param name="eventArgument">The postback argument.</param>
		// Token: 0x06004A44 RID: 19012 RVA: 0x000F6F20 File Offset: 0x000F5120
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		// Token: 0x170015D7 RID: 5591
		// (get) Token: 0x06004A45 RID: 19013 RVA: 0x000F6F29 File Offset: 0x000F5129
		Style IWebPartMenuUser.CheckImageStyle
		{
			get
			{
				return this._menuCheckImageStyle;
			}
		}

		// Token: 0x170015D8 RID: 5592
		// (get) Token: 0x06004A46 RID: 19014 RVA: 0x000F6F34 File Offset: 0x000F5134
		string IWebPartMenuUser.CheckImageUrl
		{
			get
			{
				string text = this.MenuCheckImageUrl;
				if (!string.IsNullOrEmpty(text))
				{
					text = base.ResolveClientUrl(text);
				}
				return text;
			}
		}

		// Token: 0x170015D9 RID: 5593
		// (get) Token: 0x06004A47 RID: 19015 RVA: 0x000F6F59 File Offset: 0x000F5159
		string IWebPartMenuUser.ClientID
		{
			get
			{
				return this.ClientID;
			}
		}

		// Token: 0x170015DA RID: 5594
		// (get) Token: 0x06004A48 RID: 19016 RVA: 0x000F6F64 File Offset: 0x000F5164
		string IWebPartMenuUser.PopupImageUrl
		{
			get
			{
				string text = this.MenuPopupImageUrl;
				if (!string.IsNullOrEmpty(text))
				{
					text = base.ResolveClientUrl(text);
				}
				return text;
			}
		}

		// Token: 0x170015DB RID: 5595
		// (get) Token: 0x06004A49 RID: 19017 RVA: 0x000F6F89 File Offset: 0x000F5189
		Style IWebPartMenuUser.ItemHoverStyle
		{
			get
			{
				return this._menuVerbHoverStyle;
			}
		}

		// Token: 0x170015DC RID: 5596
		// (get) Token: 0x06004A4A RID: 19018 RVA: 0x000F6F91 File Offset: 0x000F5191
		Style IWebPartMenuUser.ItemStyle
		{
			get
			{
				return this._menuVerbStyle;
			}
		}

		// Token: 0x170015DD RID: 5597
		// (get) Token: 0x06004A4B RID: 19019 RVA: 0x000F6F99 File Offset: 0x000F5199
		Style IWebPartMenuUser.LabelHoverStyle
		{
			get
			{
				return this._menuLabelHoverStyle;
			}
		}

		// Token: 0x170015DE RID: 5598
		// (get) Token: 0x06004A4C RID: 19020 RVA: 0x0000298D File Offset: 0x00000B8D
		string IWebPartMenuUser.LabelImageUrl
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170015DF RID: 5599
		// (get) Token: 0x06004A4D RID: 19021 RVA: 0x000F6FA1 File Offset: 0x000F51A1
		Style IWebPartMenuUser.LabelStyle
		{
			get
			{
				return this.MenuLabelStyle;
			}
		}

		// Token: 0x170015E0 RID: 5600
		// (get) Token: 0x06004A4E RID: 19022 RVA: 0x000F6FA9 File Offset: 0x000F51A9
		string IWebPartMenuUser.LabelText
		{
			get
			{
				return this.MenuLabelText;
			}
		}

		// Token: 0x170015E1 RID: 5601
		// (get) Token: 0x06004A4F RID: 19023 RVA: 0x000F6FB1 File Offset: 0x000F51B1
		WebPartMenuStyle IWebPartMenuUser.MenuPopupStyle
		{
			get
			{
				return this._menuPopupStyle;
			}
		}

		// Token: 0x170015E2 RID: 5602
		// (get) Token: 0x06004A50 RID: 19024 RVA: 0x000F6FB9 File Offset: 0x000F51B9
		Page IWebPartMenuUser.Page
		{
			get
			{
				return this.Page;
			}
		}

		// Token: 0x170015E3 RID: 5603
		// (get) Token: 0x06004A51 RID: 19025 RVA: 0x0007F01B File Offset: 0x0007D21B
		string IWebPartMenuUser.PostBackTarget
		{
			get
			{
				return this.UniqueID;
			}
		}

		// Token: 0x170015E4 RID: 5604
		// (get) Token: 0x06004A52 RID: 19026 RVA: 0x00004335 File Offset: 0x00002535
		IUrlResolutionService IWebPartMenuUser.UrlResolver
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06004A53 RID: 19027 RVA: 0x00006164 File Offset: 0x00004364
		void IWebPartMenuUser.OnBeginRender(HtmlTextWriter writer)
		{
		}

		// Token: 0x06004A54 RID: 19028 RVA: 0x00006164 File Offset: 0x00004364
		void IWebPartMenuUser.OnEndRender(HtmlTextWriter writer)
		{
		}

		// Token: 0x06004A56 RID: 19030 RVA: 0x000F6FC9 File Offset: 0x000F51C9
		// Note: this type is marked as 'beforefieldinit'.
		static WebPartZoneBase()
		{
			WebPartZoneBase.CreateVerbsEvent = new object();
		}

		// Token: 0x040027C3 RID: 10179
		internal const string EventArgumentSeparator = ":";

		// Token: 0x040027C4 RID: 10180
		private const char eventArgumentSeparatorChar = ':';

		// Token: 0x040027C5 RID: 10181
		private const string dragEventArgument = "Drag";

		// Token: 0x040027C6 RID: 10182
		private const string partVerbEventArgument = "partverb";

		// Token: 0x040027C7 RID: 10183
		private const string zoneVerbEventArgument = "zoneverb";

		// Token: 0x040027C8 RID: 10184
		private const string closeEventArgument = "close";

		// Token: 0x040027C9 RID: 10185
		private const string connectEventArgument = "connect";

		// Token: 0x040027CA RID: 10186
		private const string deleteEventArgument = "delete";

		// Token: 0x040027CB RID: 10187
		private const string editEventArgument = "edit";

		// Token: 0x040027CC RID: 10188
		private const string minimizeEventArgument = "minimize";

		// Token: 0x040027CD RID: 10189
		private const string restoreEventArgument = "restore";

		// Token: 0x040027CE RID: 10190
		private const string partVerbEventArgumentWithSeparator = "partverb:";

		// Token: 0x040027CF RID: 10191
		private const string zoneVerbEventArgumentWithSeparator = "zoneverb:";

		// Token: 0x040027D0 RID: 10192
		private const string connectEventArgumentWithSeparator = "connect:";

		// Token: 0x040027D1 RID: 10193
		private const string editEventArgumentWithSeparator = "edit:";

		// Token: 0x040027D2 RID: 10194
		private const string minimizeEventArgumentWithSeparator = "minimize:";

		// Token: 0x040027D3 RID: 10195
		private const string restoreEventArgumentWithSeparator = "restore:";

		// Token: 0x040027D4 RID: 10196
		private const string closeEventArgumentWithSeparator = "close:";

		// Token: 0x040027D5 RID: 10197
		private const string deleteEventArgumentWithSeparator = "delete:";

		// Token: 0x040027D6 RID: 10198
		private const int baseIndex = 0;

		// Token: 0x040027D7 RID: 10199
		private const int selectedPartChromeStyleIndex = 1;

		// Token: 0x040027D8 RID: 10200
		private const int closeVerbIndex = 2;

		// Token: 0x040027D9 RID: 10201
		private const int connectVerbIndex = 3;

		// Token: 0x040027DA RID: 10202
		private const int deleteVerbIndex = 4;

		// Token: 0x040027DB RID: 10203
		private const int editVerbIndex = 5;

		// Token: 0x040027DC RID: 10204
		private const int helpVerbIndex = 6;

		// Token: 0x040027DD RID: 10205
		private const int minimizeVerbIndex = 7;

		// Token: 0x040027DE RID: 10206
		private const int restoreVerbIndex = 8;

		// Token: 0x040027DF RID: 10207
		private const int exportVerbIndex = 9;

		// Token: 0x040027E0 RID: 10208
		private const int menuPopupStyleIndex = 10;

		// Token: 0x040027E1 RID: 10209
		private const int menuLabelStyleIndex = 11;

		// Token: 0x040027E2 RID: 10210
		private const int menuLabelHoverStyleIndex = 12;

		// Token: 0x040027E3 RID: 10211
		private const int menuCheckImageStyleIndex = 13;

		// Token: 0x040027E4 RID: 10212
		private const int menuVerbStyleIndex = 14;

		// Token: 0x040027E5 RID: 10213
		private const int menuVerbHoverStyleIndex = 15;

		// Token: 0x040027E6 RID: 10214
		private const int controlStyleIndex = 16;

		// Token: 0x040027E7 RID: 10215
		private const int titleBarVerbStyleIndex = 17;

		// Token: 0x040027E8 RID: 10216
		private const int viewStateArrayLength = 18;

		// Token: 0x040027E9 RID: 10217
		private Style _selectedPartChromeStyle;

		// Token: 0x040027EA RID: 10218
		private WebPartVerb _closeVerb;

		// Token: 0x040027EB RID: 10219
		private WebPartVerb _connectVerb;

		// Token: 0x040027EC RID: 10220
		private WebPartVerb _deleteVerb;

		// Token: 0x040027ED RID: 10221
		private WebPartVerb _editVerb;

		// Token: 0x040027EE RID: 10222
		private WebPartVerb _exportVerb;

		// Token: 0x040027EF RID: 10223
		private WebPartVerb _helpVerb;

		// Token: 0x040027F0 RID: 10224
		private WebPartVerb _minimizeVerb;

		// Token: 0x040027F1 RID: 10225
		private WebPartVerb _restoreVerb;

		// Token: 0x040027F2 RID: 10226
		private WebPartVerbCollection _verbs;

		// Token: 0x040027F3 RID: 10227
		private WebPartMenuStyle _menuPopupStyle;

		// Token: 0x040027F4 RID: 10228
		private Style _menuLabelStyle;

		// Token: 0x040027F5 RID: 10229
		private Style _menuLabelHoverStyle;

		// Token: 0x040027F6 RID: 10230
		private Style _menuCheckImageStyle;

		// Token: 0x040027F7 RID: 10231
		private Style _menuVerbHoverStyle;

		// Token: 0x040027F8 RID: 10232
		private Style _menuVerbStyle;

		// Token: 0x040027F9 RID: 10233
		private Style _titleBarVerbStyle;

		// Token: 0x040027FA RID: 10234
		private Color _borderColor;

		// Token: 0x040027FB RID: 10235
		private BorderStyle _borderStyle;

		// Token: 0x040027FC RID: 10236
		private Unit _borderWidth;

		// Token: 0x040027FD RID: 10237
		private WebPartChrome _webPartChrome;

		// Token: 0x040027FE RID: 10238
		private WebPartMenu _menu;
	}
}
