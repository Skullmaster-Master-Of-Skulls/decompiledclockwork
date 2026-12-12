using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides navigation and a user interface (UI) to collect related data across multiple steps.</summary>
	// Token: 0x02000514 RID: 1300
	[Bindable(false)]
	[DefaultEvent("FinishButtonClick")]
	[Designer("System.Web.UI.Design.WebControls.WizardDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ToolboxData("<{0}:Wizard runat=\"server\"> <WizardSteps> <asp:WizardStep title=\"Step 1\" runat=\"server\"></asp:WizardStep> <asp:WizardStep title=\"Step 2\" runat=\"server\"></asp:WizardStep> </WizardSteps> </{0}:Wizard>")]
	public class Wizard : CompositeControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.Wizard" /> class.</summary>
		// Token: 0x0600416A RID: 16746 RVA: 0x000D5F59 File Offset: 0x000D4159
		public Wizard()
			: this(true)
		{
		}

		// Token: 0x0600416B RID: 16747 RVA: 0x000D5F62 File Offset: 0x000D4162
		internal Wizard(bool displaySideBarDefault)
		{
			this._displaySideBarDefault = displaySideBarDefault;
			this._displaySideBar = displaySideBarDefault;
		}

		/// <summary>Gets the step in the <see cref="P:System.Web.UI.WebControls.Wizard.WizardSteps" /> collection that is currently displayed to the user.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.WizardStepBase" /> that is currently displayed to the user.</returns>
		/// <exception cref="T:System.InvalidOperationException">The corresponding <see cref="P:System.Web.UI.WebControls.Wizard.ActiveStepIndex" /> is less than -1 or greater than the number of <see cref="T:System.Web.UI.WebControls.WizardStepBase" /> objects in the <see cref="T:System.Web.UI.WebControls.Wizard" />.</exception>
		// Token: 0x17001328 RID: 4904
		// (get) Token: 0x0600416C RID: 16748 RVA: 0x000D5F78 File Offset: 0x000D4178
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("Wizard_ActiveStep")]
		public WizardStepBase ActiveStep
		{
			get
			{
				if (this.ActiveStepIndex < -1 || this.ActiveStepIndex >= this.WizardSteps.Count)
				{
					throw new InvalidOperationException(SR.GetString("Wizard_ActiveStepIndex_out_of_range"));
				}
				return this.MultiView.GetActiveView() as WizardStepBase;
			}
		}

		/// <summary>Gets or sets the index of the current <see cref="T:System.Web.UI.WebControls.WizardStepBase" /> object.</summary>
		/// <returns>The index of the <see cref="T:System.Web.UI.WebControls.WizardStepBase" /> that is currently displayed in the <see cref="T:System.Web.UI.WebControls.Wizard" /> control.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is higher than the number of wizard steps defined in the <see cref="P:System.Web.UI.WebControls.Wizard.WizardSteps" /> collection.</exception>
		// Token: 0x17001329 RID: 4905
		// (get) Token: 0x0600416D RID: 16749 RVA: 0x000D5FB6 File Offset: 0x000D41B6
		// (set) Token: 0x0600416E RID: 16750 RVA: 0x000D5FC4 File Offset: 0x000D41C4
		[DefaultValue(-1)]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("Wizard_ActiveStepIndex")]
		public virtual int ActiveStepIndex
		{
			get
			{
				return this.MultiView.ActiveViewIndex;
			}
			set
			{
				if (value < -1 || (value >= this.WizardSteps.Count && base.ControlState >= ControlState.FrameworkInitialized))
				{
					throw new ArgumentOutOfRangeException("value", SR.GetString("Wizard_ActiveStepIndex_out_of_range"));
				}
				if (this.MultiView.ActiveViewIndex != value)
				{
					this.MultiView.ActiveViewIndex = value;
					this._activeStepIndexSet = true;
					if (this._sideBarList != null && this.SideBarTemplate != null)
					{
						this._sideBarList.SelectedIndex = this.ActiveStepIndex;
						this._sideBarList.DataBind();
					}
				}
			}
		}

		/// <summary>Gets or sets the URL of the image displayed for the Cancel button.</summary>
		/// <returns>The URL of the image displayed for the Cancel button on the <see cref="T:System.Web.UI.WebControls.Wizard" /> control. The default value is an empty string ("").</returns>
		// Token: 0x1700132A RID: 4906
		// (get) Token: 0x0600416F RID: 16751 RVA: 0x000D6050 File Offset: 0x000D4250
		// (set) Token: 0x06004170 RID: 16752 RVA: 0x0008AC11 File Offset: 0x00088E11
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[WebCategory("Appearance")]
		[WebSysDescription("Wizard_CancelButtonImageUrl")]
		[UrlProperty]
		public virtual string CancelButtonImageUrl
		{
			get
			{
				object obj = this.ViewState["CancelButtonImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["CancelButtonImageUrl"] = value;
			}
		}

		/// <summary>Gets a reference to a collection of style properties that define the appearance of the Cancel button.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.Style" /> that defines the style settings for Cancel on the <see cref="T:System.Web.UI.WebControls.Wizard" />.</returns>
		// Token: 0x1700132B RID: 4907
		// (get) Token: 0x06004171 RID: 16753 RVA: 0x000D607D File Offset: 0x000D427D
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("Wizard_CancelButtonStyle")]
		public Style CancelButtonStyle
		{
			get
			{
				if (this._cancelButtonStyle == null)
				{
					this._cancelButtonStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._cancelButtonStyle).TrackViewState();
					}
				}
				return this._cancelButtonStyle;
			}
		}

		/// <summary>Gets or sets the text caption that is displayed for the Cancel button.</summary>
		/// <returns>The text caption displayed for Cancel on the <see cref="T:System.Web.UI.WebControls.Wizard" />. The default is "Cancel". The default text for the control is localized based on the current locale for the server.</returns>
		// Token: 0x1700132C RID: 4908
		// (get) Token: 0x06004172 RID: 16754 RVA: 0x000D60AC File Offset: 0x000D42AC
		// (set) Token: 0x06004173 RID: 16755 RVA: 0x000D60DE File Offset: 0x000D42DE
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("Wizard_Default_CancelButtonText")]
		[WebSysDescription("Wizard_CancelButtonText")]
		public virtual string CancelButtonText
		{
			get
			{
				string text = this.ViewState["CancelButtonText"] as string;
				if (text != null)
				{
					return text;
				}
				return SR.GetString("Wizard_Default_CancelButtonText");
			}
			set
			{
				if (value != this.CancelButtonText)
				{
					this.ViewState["CancelButtonText"] = value;
				}
			}
		}

		/// <summary>Gets or sets the type of button that is rendered as the Cancel button.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.ButtonType" /> values. The default is <see cref="F:System.Web.UI.WebControls.ButtonType.Button" />.</returns>
		// Token: 0x1700132D RID: 4909
		// (get) Token: 0x06004174 RID: 16756 RVA: 0x000D6100 File Offset: 0x000D4300
		// (set) Token: 0x06004175 RID: 16757 RVA: 0x000D6129 File Offset: 0x000D4329
		[DefaultValue(ButtonType.Button)]
		[WebCategory("Appearance")]
		[WebSysDescription("Wizard_CancelButtonType")]
		public virtual ButtonType CancelButtonType
		{
			get
			{
				object obj = this.ViewState["CancelButtonType"];
				if (obj != null)
				{
					return (ButtonType)obj;
				}
				return ButtonType.Button;
			}
			set
			{
				Wizard.ValidateButtonType(value);
				this.ViewState["CancelButtonType"] = value;
			}
		}

		/// <summary>Gets or sets the URL that the user is directed to when they click the Cancel button.</summary>
		/// <returns>The URL that the user is redirected to when they click Cancel on the <see cref="T:System.Web.UI.WebControls.Wizard" />. The default is an empty string ("").</returns>
		// Token: 0x1700132E RID: 4910
		// (get) Token: 0x06004176 RID: 16758 RVA: 0x000D6148 File Offset: 0x000D4348
		// (set) Token: 0x06004177 RID: 16759 RVA: 0x000D6175 File Offset: 0x000D4375
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("Wizard_CancelDestinationPageUrl")]
		[UrlProperty]
		public virtual string CancelDestinationPageUrl
		{
			get
			{
				string text = this.ViewState["CancelDestinationPageUrl"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["CancelDestinationPageUrl"] = value;
			}
		}

		/// <summary>Gets or sets the amount of space between the contents of the cell and the cell border.</summary>
		/// <returns>The amount of space, in pixels, between the contents of a cell and the cell border. The default is 0.</returns>
		// Token: 0x1700132F RID: 4911
		// (get) Token: 0x06004178 RID: 16760 RVA: 0x000D6188 File Offset: 0x000D4388
		// (set) Token: 0x06004179 RID: 16761 RVA: 0x0008534C File Offset: 0x0008354C
		[WebCategory("Layout")]
		[DefaultValue(0)]
		[WebSysDescription("Wizard_CellPadding")]
		public virtual int CellPadding
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return 0;
				}
				return ((TableStyle)base.ControlStyle).CellPadding;
			}
			set
			{
				((TableStyle)base.ControlStyle).CellPadding = value;
			}
		}

		/// <summary>Gets or sets the amount of space between cells.</summary>
		/// <returns>The amount of space, in pixels, between cells. The default is 0.</returns>
		// Token: 0x17001330 RID: 4912
		// (get) Token: 0x0600417A RID: 16762 RVA: 0x0008535F File Offset: 0x0008355F
		// (set) Token: 0x0600417B RID: 16763 RVA: 0x0008537B File Offset: 0x0008357B
		[WebCategory("Layout")]
		[DefaultValue(0)]
		[WebSysDescription("Wizard_CellSpacing")]
		public virtual int CellSpacing
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return 0;
				}
				return ((TableStyle)base.ControlStyle).CellSpacing;
			}
			set
			{
				((TableStyle)base.ControlStyle).CellSpacing = value;
			}
		}

		/// <summary>Gets or sets a Boolean value indicating whether to display a Cancel button.</summary>
		/// <returns>
		///     <see langword="true" /> to display Cancel on the <see cref="T:System.Web.UI.WebControls.Wizard" />; otherwise, <see langword="false" />. The default is <see langword="false" />.This property cannot be set by themes or style sheet themes. For more information, see <see cref="T:System.Web.UI.ThemeableAttribute" /> and ASP.NET Themes and Skins.</returns>
		// Token: 0x17001331 RID: 4913
		// (get) Token: 0x0600417C RID: 16764 RVA: 0x000D61A4 File Offset: 0x000D43A4
		// (set) Token: 0x0600417D RID: 16765 RVA: 0x000D61CD File Offset: 0x000D43CD
		[DefaultValue(false)]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("Wizard_DisplayCancelButton")]
		public virtual bool DisplayCancelButton
		{
			get
			{
				object obj = this.ViewState["DisplayCancelButton"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["DisplayCancelButton"] = value;
			}
		}

		/// <summary>Gets or sets a Boolean value indicating whether to display the sidebar area on the <see cref="T:System.Web.UI.WebControls.Wizard" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> to display the sidebar area on the <see cref="T:System.Web.UI.WebControls.Wizard" />; otherwise, <see langword="false" />. The default is <see langword="true" />.This property cannot be set by themes or style sheet themes. For more information, see <see cref="T:System.Web.UI.ThemeableAttribute" /> and ASP.NET Themes and Skins.</returns>
		// Token: 0x17001332 RID: 4914
		// (get) Token: 0x0600417E RID: 16766 RVA: 0x000D61E5 File Offset: 0x000D43E5
		// (set) Token: 0x0600417F RID: 16767 RVA: 0x000D61ED File Offset: 0x000D43ED
		[DefaultValue(true)]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("Wizard_DisplaySideBar")]
		public virtual bool DisplaySideBar
		{
			get
			{
				return this._displaySideBar;
			}
			set
			{
				if (value != this._displaySideBar)
				{
					this._displaySideBar = value;
					this._sideBarTableCell = null;
					this.RequiresControlsRecreation();
				}
			}
		}

		/// <summary>Gets or sets the URL of the image that is displayed for the Finish button.</summary>
		/// <returns>The URL of the image displayed for Finish on the <see cref="T:System.Web.UI.WebControls.Wizard" />. The default is an empty string ("").</returns>
		// Token: 0x17001333 RID: 4915
		// (get) Token: 0x06004180 RID: 16768 RVA: 0x000D620C File Offset: 0x000D440C
		// (set) Token: 0x06004181 RID: 16769 RVA: 0x000D6239 File Offset: 0x000D4439
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[WebCategory("Appearance")]
		[WebSysDescription("Wizard_FinishCompleteButtonImageUrl")]
		[UrlProperty]
		public virtual string FinishCompleteButtonImageUrl
		{
			get
			{
				object obj = this.ViewState["FinishCompleteButtonImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["FinishCompleteButtonImageUrl"] = value;
			}
		}

		/// <summary>Gets a reference to a <see cref="T:System.Web.UI.WebControls.Style" /> object that defines the settings for the Finish button.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.Style" /> that defines the style settings for Finish on the <see cref="T:System.Web.UI.WebControls.Wizard" />.</returns>
		// Token: 0x17001334 RID: 4916
		// (get) Token: 0x06004182 RID: 16770 RVA: 0x000D624C File Offset: 0x000D444C
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("Wizard_FinishCompleteButtonStyle")]
		public Style FinishCompleteButtonStyle
		{
			get
			{
				if (this._finishCompleteButtonStyle == null)
				{
					this._finishCompleteButtonStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._finishCompleteButtonStyle).TrackViewState();
					}
				}
				return this._finishCompleteButtonStyle;
			}
		}

		/// <summary>Gets or sets the text caption that is displayed for the Finish button.</summary>
		/// <returns>The text caption displayed for Finish on the <see cref="T:System.Web.UI.WebControls.Wizard" />. The default is "Finish". The default text for the control is localized based on the current locale for the server.</returns>
		// Token: 0x17001335 RID: 4917
		// (get) Token: 0x06004183 RID: 16771 RVA: 0x000D627C File Offset: 0x000D447C
		// (set) Token: 0x06004184 RID: 16772 RVA: 0x000D62AE File Offset: 0x000D44AE
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("Wizard_Default_FinishButtonText")]
		[WebSysDescription("Wizard_FinishCompleteButtonText")]
		public virtual string FinishCompleteButtonText
		{
			get
			{
				string text = this.ViewState["FinishCompleteButtonText"] as string;
				if (text != null)
				{
					return text;
				}
				return SR.GetString("Wizard_Default_FinishButtonText");
			}
			set
			{
				this.ViewState["FinishCompleteButtonText"] = value;
			}
		}

		/// <summary>Gets or sets the type of button that is rendered as the Finish button.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.ButtonType" /> values. The default is <see cref="F:System.Web.UI.WebControls.ButtonType.Button" />.</returns>
		// Token: 0x17001336 RID: 4918
		// (get) Token: 0x06004185 RID: 16773 RVA: 0x000D62C4 File Offset: 0x000D44C4
		// (set) Token: 0x06004186 RID: 16774 RVA: 0x000D62ED File Offset: 0x000D44ED
		[WebCategory("Appearance")]
		[DefaultValue(ButtonType.Button)]
		[WebSysDescription("Wizard_FinishCompleteButtonType")]
		public virtual ButtonType FinishCompleteButtonType
		{
			get
			{
				object obj = this.ViewState["FinishCompleteButtonType"];
				if (obj != null)
				{
					return (ButtonType)obj;
				}
				return ButtonType.Button;
			}
			set
			{
				Wizard.ValidateButtonType(value);
				this.ViewState["FinishCompleteButtonType"] = value;
			}
		}

		/// <summary>Gets or sets the URL that the user is redirected to when they click the Finish button.</summary>
		/// <returns>The URL that the user is redirected to when they click Finish on the <see cref="T:System.Web.UI.WebControls.Wizard" />. The default is an empty string ("").</returns>
		// Token: 0x17001337 RID: 4919
		// (get) Token: 0x06004187 RID: 16775 RVA: 0x000D630C File Offset: 0x000D450C
		// (set) Token: 0x06004188 RID: 16776 RVA: 0x000D6339 File Offset: 0x000D4539
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("Wizard_FinishDestinationPageUrl")]
		[UrlProperty]
		public virtual string FinishDestinationPageUrl
		{
			get
			{
				object obj = this.ViewState["FinishDestinationPageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["FinishDestinationPageUrl"] = value;
			}
		}

		/// <summary>Gets or sets the URL of the image that is displayed for the Previous button on the <see cref="F:System.Web.UI.WebControls.WizardStepType.Finish" /> step.</summary>
		/// <returns>The URL of the image displayed for Previous on the <see cref="F:System.Web.UI.WebControls.WizardStepType.Finish" /> of the <see cref="T:System.Web.UI.WebControls.Wizard" />. The default is an empty string ("").</returns>
		// Token: 0x17001338 RID: 4920
		// (get) Token: 0x06004189 RID: 16777 RVA: 0x000D634C File Offset: 0x000D454C
		// (set) Token: 0x0600418A RID: 16778 RVA: 0x000D6379 File Offset: 0x000D4579
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[WebCategory("Appearance")]
		[WebSysDescription("Wizard_FinishPreviousButtonImageUrl")]
		[UrlProperty]
		public virtual string FinishPreviousButtonImageUrl
		{
			get
			{
				object obj = this.ViewState["FinishPreviousButtonImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["FinishPreviousButtonImageUrl"] = value;
			}
		}

		/// <summary>Gets a reference to a <see cref="T:System.Web.UI.WebControls.Style" /> object that defines the settings for the Previous button on the <see cref="F:System.Web.UI.WebControls.WizardStepType.Finish" /> step.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.Style" /> that defines the style settings for Previous on the <see cref="F:System.Web.UI.WebControls.WizardStepType.Finish" /> of the <see cref="T:System.Web.UI.WebControls.Wizard" />.</returns>
		// Token: 0x17001339 RID: 4921
		// (get) Token: 0x0600418B RID: 16779 RVA: 0x000D638C File Offset: 0x000D458C
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("Wizard_FinishPreviousButtonStyle")]
		public Style FinishPreviousButtonStyle
		{
			get
			{
				if (this._finishPreviousButtonStyle == null)
				{
					this._finishPreviousButtonStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._finishPreviousButtonStyle).TrackViewState();
					}
				}
				return this._finishPreviousButtonStyle;
			}
		}

		/// <summary>Gets or sets the text caption that is displayed for the Previous button on the <see cref="F:System.Web.UI.WebControls.WizardStepType.Finish" /> step.</summary>
		/// <returns>The text caption displayed for Previous on the <see cref="F:System.Web.UI.WebControls.WizardStepType.Finish" /> of the <see cref="T:System.Web.UI.WebControls.Wizard" />. The default is "Previous". The default text for the control is localized based on the current locale for the server.</returns>
		// Token: 0x1700133A RID: 4922
		// (get) Token: 0x0600418C RID: 16780 RVA: 0x000D63BC File Offset: 0x000D45BC
		// (set) Token: 0x0600418D RID: 16781 RVA: 0x000D63EE File Offset: 0x000D45EE
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("Wizard_Default_StepPreviousButtonText")]
		[WebSysDescription("Wizard_FinishPreviousButtonText")]
		public virtual string FinishPreviousButtonText
		{
			get
			{
				string text = this.ViewState["FinishPreviousButtonText"] as string;
				if (text != null)
				{
					return text;
				}
				return SR.GetString("Wizard_Default_StepPreviousButtonText");
			}
			set
			{
				this.ViewState["FinishPreviousButtonText"] = value;
			}
		}

		/// <summary>Gets or sets the type of button that is rendered as the Previous button on the <see cref="F:System.Web.UI.WebControls.WizardStepType.Finish" /> step.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.ButtonType" /> values. The default is <see cref="F:System.Web.UI.WebControls.ButtonType.Button" />.</returns>
		// Token: 0x1700133B RID: 4923
		// (get) Token: 0x0600418E RID: 16782 RVA: 0x000D6404 File Offset: 0x000D4604
		// (set) Token: 0x0600418F RID: 16783 RVA: 0x000D642D File Offset: 0x000D462D
		[WebCategory("Appearance")]
		[DefaultValue(ButtonType.Button)]
		[WebSysDescription("Wizard_FinishPreviousButtonType")]
		public virtual ButtonType FinishPreviousButtonType
		{
			get
			{
				object obj = this.ViewState["FinishPreviousButtonType"];
				if (obj != null)
				{
					return (ButtonType)obj;
				}
				return ButtonType.Button;
			}
			set
			{
				Wizard.ValidateButtonType(value);
				this.ViewState["FinishPreviousButtonType"] = value;
			}
		}

		/// <summary>Gets or sets the template that is used to display the navigation area on the <see cref="F:System.Web.UI.WebControls.WizardStepType.Finish" /> step.</summary>
		/// <returns>The <see cref="T:System.Web.UI.ITemplate" /> that defines the content for the navigation area for the <see cref="F:System.Web.UI.WebControls.WizardStepType.Finish" /> on the <see cref="T:System.Web.UI.WebControls.Wizard" />. The default is <see langword="null" />.</returns>
		// Token: 0x1700133C RID: 4924
		// (get) Token: 0x06004190 RID: 16784 RVA: 0x000D644B File Offset: 0x000D464B
		// (set) Token: 0x06004191 RID: 16785 RVA: 0x000D6453 File Offset: 0x000D4653
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(Wizard))]
		[WebSysDescription("Wizard_FinishNavigationTemplate")]
		public virtual ITemplate FinishNavigationTemplate
		{
			get
			{
				return this._finishNavigationTemplate;
			}
			set
			{
				this._finishNavigationTemplate = value;
				this.RequiresControlsRecreation();
			}
		}

		/// <summary>Gets a reference to a <see cref="T:System.Web.UI.WebControls.Style" /> object that defines the settings for the header area on the control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.Style" /> that defines the style settings for the header area on the <see cref="T:System.Web.UI.WebControls.Wizard" />.</returns>
		// Token: 0x1700133D RID: 4925
		// (get) Token: 0x06004192 RID: 16786 RVA: 0x000D6462 File Offset: 0x000D4662
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("WebControl_HeaderStyle")]
		public TableItemStyle HeaderStyle
		{
			get
			{
				if (this._headerStyle == null)
				{
					this._headerStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._headerStyle).TrackViewState();
					}
				}
				return this._headerStyle;
			}
		}

		/// <summary>Gets or sets the template that is used to display the header area on the control.</summary>
		/// <returns>An <see cref="T:System.Web.UI.ITemplate" /> that contains the template for displaying the header area on the <see cref="T:System.Web.UI.WebControls.Wizard" />. The default is <see langword="null" />.</returns>
		// Token: 0x1700133E RID: 4926
		// (get) Token: 0x06004193 RID: 16787 RVA: 0x000D6490 File Offset: 0x000D4690
		// (set) Token: 0x06004194 RID: 16788 RVA: 0x000D6498 File Offset: 0x000D4698
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(Wizard))]
		[WebSysDescription("WebControl_HeaderTemplate")]
		public virtual ITemplate HeaderTemplate
		{
			get
			{
				return this._headerTemplate;
			}
			set
			{
				this._headerTemplate = value;
				this.RequiresControlsRecreation();
			}
		}

		/// <summary>Gets or sets the text caption that is displayed for the header area on the control.</summary>
		/// <returns>The text caption displayed for the header area on the <see cref="T:System.Web.UI.WebControls.Wizard" />. The default is an empty string ("").</returns>
		// Token: 0x1700133F RID: 4927
		// (get) Token: 0x06004195 RID: 16789 RVA: 0x000D64A8 File Offset: 0x000D46A8
		// (set) Token: 0x06004196 RID: 16790 RVA: 0x000D64D5 File Offset: 0x000D46D5
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDescription("Wizard_HeaderText")]
		public virtual string HeaderText
		{
			get
			{
				string text = this.ViewState["HeaderText"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["HeaderText"] = value;
			}
		}

		/// <summary>Gets or sets the custom content of the root container in a <see cref="T:System.Web.UI.WebControls.Wizard" /> control.</summary>
		/// <returns>An object that contains the custom content for the root container in a <see cref="T:System.Web.UI.WebControls.Wizard" /> control. The default is <see langword="null" />, which indicates that this property is not set.</returns>
		// Token: 0x17001340 RID: 4928
		// (get) Token: 0x06004197 RID: 16791 RVA: 0x000D64E8 File Offset: 0x000D46E8
		// (set) Token: 0x06004198 RID: 16792 RVA: 0x000D64F0 File Offset: 0x000D46F0
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(Wizard))]
		[WebSysDescription("Wizard_LayoutTemplate")]
		public virtual ITemplate LayoutTemplate
		{
			get
			{
				return this._layoutTemplate;
			}
			set
			{
				this._layoutTemplate = value;
				this.RequiresControlsRecreation();
			}
		}

		/// <summary>Gets a reference to a <see cref="T:System.Web.UI.WebControls.Style" /> object that defines the settings for the buttons in the navigation area on the control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.Style" /> that defines the style settings for the buttons in the navigation area on the <see cref="T:System.Web.UI.WebControls.Wizard" />.</returns>
		// Token: 0x17001341 RID: 4929
		// (get) Token: 0x06004199 RID: 16793 RVA: 0x000D64FF File Offset: 0x000D46FF
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("Wizard_NavigationButtonStyle")]
		public Style NavigationButtonStyle
		{
			get
			{
				if (this._navigationButtonStyle == null)
				{
					this._navigationButtonStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._navigationButtonStyle).TrackViewState();
					}
				}
				return this._navigationButtonStyle;
			}
		}

		/// <summary>Gets a reference to a <see cref="T:System.Web.UI.WebControls.Style" /> object that defines the settings for the navigation area on the control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.Style" /> that defines the style settings for the navigation area on the <see cref="T:System.Web.UI.WebControls.Wizard" />.</returns>
		// Token: 0x17001342 RID: 4930
		// (get) Token: 0x0600419A RID: 16794 RVA: 0x000D652D File Offset: 0x000D472D
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("Wizard_NavigationStyle")]
		public TableItemStyle NavigationStyle
		{
			get
			{
				if (this._navigationStyle == null)
				{
					this._navigationStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._navigationStyle).TrackViewState();
					}
				}
				return this._navigationStyle;
			}
		}

		/// <summary>Gets or sets the URL of the image that is displayed for the Next button on the <see cref="F:System.Web.UI.WebControls.WizardStepType.Start" /> step.</summary>
		/// <returns>The URL of the image displayed for Next on the <see cref="F:System.Web.UI.WebControls.WizardStepType.Start" /> of the <see cref="T:System.Web.UI.WebControls.Wizard" />. The default is an empty string ("").</returns>
		// Token: 0x17001343 RID: 4931
		// (get) Token: 0x0600419B RID: 16795 RVA: 0x000D655C File Offset: 0x000D475C
		// (set) Token: 0x0600419C RID: 16796 RVA: 0x000D6589 File Offset: 0x000D4789
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[WebCategory("Appearance")]
		[WebSysDescription("Wizard_StartNextButtonImageUrl")]
		[UrlProperty]
		public virtual string StartNextButtonImageUrl
		{
			get
			{
				object obj = this.ViewState["StartNextButtonImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["StartNextButtonImageUrl"] = value;
			}
		}

		/// <summary>Gets a reference to a <see cref="T:System.Web.UI.WebControls.Style" /> object that defines the settings for the Next button on the <see cref="F:System.Web.UI.WebControls.WizardStepType.Start" /> step.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.Style" /> that defines the style settings for Next on the <see cref="F:System.Web.UI.WebControls.WizardStepType.Start" /> of the <see cref="T:System.Web.UI.WebControls.Wizard" />.</returns>
		// Token: 0x17001344 RID: 4932
		// (get) Token: 0x0600419D RID: 16797 RVA: 0x000D659C File Offset: 0x000D479C
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("Wizard_StartNextButtonStyle")]
		public Style StartNextButtonStyle
		{
			get
			{
				if (this._startNextButtonStyle == null)
				{
					this._startNextButtonStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._startNextButtonStyle).TrackViewState();
					}
				}
				return this._startNextButtonStyle;
			}
		}

		/// <summary>Gets or sets the text caption that is displayed for the Next button on the <see cref="F:System.Web.UI.WebControls.WizardStepType.Start" /> step.</summary>
		/// <returns>The text caption displayed for Next on the <see cref="F:System.Web.UI.WebControls.WizardStepType.Start" /> of the <see cref="T:System.Web.UI.WebControls.Wizard" />. The default is "Next". The default text for the control is localized based on the current locale for the server.</returns>
		// Token: 0x17001345 RID: 4933
		// (get) Token: 0x0600419E RID: 16798 RVA: 0x000D65CC File Offset: 0x000D47CC
		// (set) Token: 0x0600419F RID: 16799 RVA: 0x000D65FE File Offset: 0x000D47FE
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("Wizard_Default_StepNextButtonText")]
		[WebSysDescription("Wizard_StartNextButtonText")]
		public virtual string StartNextButtonText
		{
			get
			{
				string text = this.ViewState["StartNextButtonText"] as string;
				if (text != null)
				{
					return text;
				}
				return SR.GetString("Wizard_Default_StepNextButtonText");
			}
			set
			{
				this.ViewState["StartNextButtonText"] = value;
			}
		}

		/// <summary>Gets or sets the type of button that is rendered as the Next button on the <see cref="F:System.Web.UI.WebControls.WizardStepType.Start" /> step.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.ButtonType" /> values. The default is <see cref="F:System.Web.UI.WebControls.ButtonType.Button" />.</returns>
		// Token: 0x17001346 RID: 4934
		// (get) Token: 0x060041A0 RID: 16800 RVA: 0x000D6614 File Offset: 0x000D4814
		// (set) Token: 0x060041A1 RID: 16801 RVA: 0x000D663D File Offset: 0x000D483D
		[WebCategory("Appearance")]
		[DefaultValue(ButtonType.Button)]
		[WebSysDescription("Wizard_StartNextButtonType")]
		public virtual ButtonType StartNextButtonType
		{
			get
			{
				object obj = this.ViewState["StartNextButtonType"];
				if (obj != null)
				{
					return (ButtonType)obj;
				}
				return ButtonType.Button;
			}
			set
			{
				Wizard.ValidateButtonType(value);
				this.ViewState["StartNextButtonType"] = value;
			}
		}

		/// <summary>Gets or sets the URL of the image that is displayed for the Next button.</summary>
		/// <returns>The URL of the image displayed for Next on the <see cref="T:System.Web.UI.WebControls.Wizard" />.</returns>
		// Token: 0x17001347 RID: 4935
		// (get) Token: 0x060041A2 RID: 16802 RVA: 0x000D665C File Offset: 0x000D485C
		// (set) Token: 0x060041A3 RID: 16803 RVA: 0x000D6689 File Offset: 0x000D4889
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[WebCategory("Appearance")]
		[WebSysDescription("Wizard_StepNextButtonImageUrl")]
		[UrlProperty]
		public virtual string StepNextButtonImageUrl
		{
			get
			{
				object obj = this.ViewState["StepNextButtonImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["StepNextButtonImageUrl"] = value;
			}
		}

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.Style" /> object that defines the settings for the Next button.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.Style" /> that defines the style settings for Next on the <see cref="T:System.Web.UI.WebControls.Wizard" />.</returns>
		// Token: 0x17001348 RID: 4936
		// (get) Token: 0x060041A4 RID: 16804 RVA: 0x000D669C File Offset: 0x000D489C
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("Wizard_StepNextButtonStyle")]
		public Style StepNextButtonStyle
		{
			get
			{
				if (this._stepNextButtonStyle == null)
				{
					this._stepNextButtonStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._stepNextButtonStyle).TrackViewState();
					}
				}
				return this._stepNextButtonStyle;
			}
		}

		/// <summary>Gets or sets the text caption that is displayed for the Next button.</summary>
		/// <returns>The text caption displayed for Next on the <see cref="T:System.Web.UI.WebControls.Wizard" />. The default is "Next". The default text for the control is localized based on the current locale for the server.</returns>
		// Token: 0x17001349 RID: 4937
		// (get) Token: 0x060041A5 RID: 16805 RVA: 0x000D66CC File Offset: 0x000D48CC
		// (set) Token: 0x060041A6 RID: 16806 RVA: 0x000D66FE File Offset: 0x000D48FE
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("Wizard_Default_StepNextButtonText")]
		[WebSysDescription("Wizard_StepNextButtonText")]
		public virtual string StepNextButtonText
		{
			get
			{
				string text = this.ViewState["StepNextButtonText"] as string;
				if (text != null)
				{
					return text;
				}
				return SR.GetString("Wizard_Default_StepNextButtonText");
			}
			set
			{
				this.ViewState["StepNextButtonText"] = value;
			}
		}

		/// <summary>Gets or sets the type of button that is rendered as the Next button.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.ButtonType" /> values. The default is <see cref="F:System.Web.UI.WebControls.ButtonType.Button" />.</returns>
		// Token: 0x1700134A RID: 4938
		// (get) Token: 0x060041A7 RID: 16807 RVA: 0x000D6714 File Offset: 0x000D4914
		// (set) Token: 0x060041A8 RID: 16808 RVA: 0x000D673D File Offset: 0x000D493D
		[WebCategory("Appearance")]
		[DefaultValue(ButtonType.Button)]
		[WebSysDescription("Wizard_StepNextButtonType")]
		public virtual ButtonType StepNextButtonType
		{
			get
			{
				object obj = this.ViewState["StepNextButtonType"];
				if (obj != null)
				{
					return (ButtonType)obj;
				}
				return ButtonType.Button;
			}
			set
			{
				Wizard.ValidateButtonType(value);
				this.ViewState["StepNextButtonType"] = value;
			}
		}

		/// <summary>Gets or sets the URL of the image that is displayed for the Previous button.</summary>
		/// <returns>The URL of the image displayed for Previous on the <see cref="T:System.Web.UI.WebControls.Wizard" />.</returns>
		// Token: 0x1700134B RID: 4939
		// (get) Token: 0x060041A9 RID: 16809 RVA: 0x000D675C File Offset: 0x000D495C
		// (set) Token: 0x060041AA RID: 16810 RVA: 0x000D6789 File Offset: 0x000D4989
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[WebCategory("Appearance")]
		[WebSysDescription("Wizard_StepPreviousButtonImageUrl")]
		[UrlProperty]
		public virtual string StepPreviousButtonImageUrl
		{
			get
			{
				object obj = this.ViewState["StepPreviousButtonImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["StepPreviousButtonImageUrl"] = value;
			}
		}

		/// <summary>Gets a reference to a <see cref="T:System.Web.UI.WebControls.Style" /> object that defines the settings for the Previous button.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.Style" /> that defines the style settings for Previous on a <see cref="F:System.Web.UI.WebControls.WizardStepType.Step" /> for the <see cref="T:System.Web.UI.WebControls.Wizard" />.</returns>
		// Token: 0x1700134C RID: 4940
		// (get) Token: 0x060041AB RID: 16811 RVA: 0x000D679C File Offset: 0x000D499C
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("Wizard_StepPreviousButtonStyle")]
		public Style StepPreviousButtonStyle
		{
			get
			{
				if (this._stepPreviousButtonStyle == null)
				{
					this._stepPreviousButtonStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._stepPreviousButtonStyle).TrackViewState();
					}
				}
				return this._stepPreviousButtonStyle;
			}
		}

		/// <summary>Gets or sets the text caption that is displayed for the Previous button.</summary>
		/// <returns>The text caption displayed for Previous on the <see cref="T:System.Web.UI.WebControls.Wizard" />. The default is "Previous". The default text for the control is localized based on the current locale for the server.</returns>
		// Token: 0x1700134D RID: 4941
		// (get) Token: 0x060041AC RID: 16812 RVA: 0x000D67CC File Offset: 0x000D49CC
		// (set) Token: 0x060041AD RID: 16813 RVA: 0x000D67FE File Offset: 0x000D49FE
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("Wizard_Default_StepPreviousButtonText")]
		[WebSysDescription("Wizard_StepPreviousButtonText")]
		public virtual string StepPreviousButtonText
		{
			get
			{
				string text = this.ViewState["StepPreviousButtonText"] as string;
				if (text != null)
				{
					return text;
				}
				return SR.GetString("Wizard_Default_StepPreviousButtonText");
			}
			set
			{
				this.ViewState["StepPreviousButtonText"] = value;
			}
		}

		/// <summary>Gets or sets the type of button that is rendered as the Previous button.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.ButtonType" /> values. The default is <see cref="F:System.Web.UI.WebControls.ButtonType.Button" />.</returns>
		// Token: 0x1700134E RID: 4942
		// (get) Token: 0x060041AE RID: 16814 RVA: 0x000D6814 File Offset: 0x000D4A14
		// (set) Token: 0x060041AF RID: 16815 RVA: 0x000D683D File Offset: 0x000D4A3D
		[WebCategory("Appearance")]
		[DefaultValue(ButtonType.Button)]
		[WebSysDescription("Wizard_StepPreviousButtonType")]
		public virtual ButtonType StepPreviousButtonType
		{
			get
			{
				object obj = this.ViewState["StepPreviousButtonType"];
				if (obj != null)
				{
					return (ButtonType)obj;
				}
				return ButtonType.Button;
			}
			set
			{
				Wizard.ValidateButtonType(value);
				this.ViewState["StepPreviousButtonType"] = value;
			}
		}

		/// <summary>Gets a reference to a <see cref="T:System.Web.UI.WebControls.Style" /> object that defines the settings for the buttons on the sidebar.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.Style" /> that defines the style settings for the buttons on the sidebar of the <see cref="T:System.Web.UI.WebControls.Wizard" />.</returns>
		// Token: 0x1700134F RID: 4943
		// (get) Token: 0x060041B0 RID: 16816 RVA: 0x000D685B File Offset: 0x000D4A5B
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("Wizard_SideBarButtonStyle")]
		public Style SideBarButtonStyle
		{
			get
			{
				if (this._sideBarButtonStyle == null)
				{
					this._sideBarButtonStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._sideBarButtonStyle).TrackViewState();
					}
				}
				return this._sideBarButtonStyle;
			}
		}

		/// <summary>Gets a reference to a <see cref="T:System.Web.UI.WebControls.Style" /> object that defines the settings for the sidebar area on the control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.Style" /> that defines the style settings for the sidebar area on the <see cref="T:System.Web.UI.WebControls.Wizard" />.</returns>
		// Token: 0x17001350 RID: 4944
		// (get) Token: 0x060041B1 RID: 16817 RVA: 0x000D6889 File Offset: 0x000D4A89
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("Wizard_SideBarStyle")]
		public TableItemStyle SideBarStyle
		{
			get
			{
				if (this._sideBarStyle == null)
				{
					this._sideBarStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._sideBarStyle).TrackViewState();
					}
				}
				return this._sideBarStyle;
			}
		}

		/// <summary>Gets or sets the template that is used to display the sidebar area on the control.</summary>
		/// <returns>An <see cref="T:System.Web.UI.ITemplate" /> that contains the template for displaying the sidebar area on the <see cref="T:System.Web.UI.WebControls.Wizard" />. The default is <see langword="null" />.</returns>
		// Token: 0x17001351 RID: 4945
		// (get) Token: 0x060041B2 RID: 16818 RVA: 0x000D68B7 File Offset: 0x000D4AB7
		// (set) Token: 0x060041B3 RID: 16819 RVA: 0x000D68BF File Offset: 0x000D4ABF
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(Wizard))]
		[WebSysDescription("Wizard_SideBarTemplate")]
		public virtual ITemplate SideBarTemplate
		{
			get
			{
				return this._sideBarTemplate;
			}
			set
			{
				this._sideBarTemplate = value;
				this._sideBarTableCell = null;
				this.RequiresControlsRecreation();
			}
		}

		/// <summary>Gets or sets a value that is used to render alternate text that notifies screen readers to skip the content in the sidebar area.</summary>
		/// <returns>A string that the <see cref="T:System.Web.UI.WebControls.Wizard" /> renders as alternate text with an invisible image, as a hint to screen readers. The default is "Skip Navigation Links". The default text for the control is localized based on the current locale for the server.</returns>
		// Token: 0x17001352 RID: 4946
		// (get) Token: 0x060041B4 RID: 16820 RVA: 0x000D68D8 File Offset: 0x000D4AD8
		// (set) Token: 0x060041B5 RID: 16821 RVA: 0x000B218E File Offset: 0x000B038E
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("Wizard_Default_SkipToContentText")]
		[WebSysDescription("WebControl_SkipLinkText")]
		public virtual string SkipLinkText
		{
			get
			{
				string skipLinkTextInternal = this.SkipLinkTextInternal;
				if (skipLinkTextInternal != null)
				{
					return skipLinkTextInternal;
				}
				return SR.GetString("Wizard_Default_SkipToContentText");
			}
			set
			{
				this.ViewState["SkipLinkText"] = value;
			}
		}

		/// <summary>Gets or sets the template that is used to display the navigation area on the <see cref="F:System.Web.UI.WebControls.WizardStepType.Start" /> step of the <see cref="T:System.Web.UI.WebControls.Wizard" /> control.</summary>
		/// <returns>An <see cref="T:System.Web.UI.ITemplate" /> that contains the template for displaying the navigation area on the <see cref="F:System.Web.UI.WebControls.WizardStepType.Start" /> for the <see cref="T:System.Web.UI.WebControls.Wizard" />. The default is <see langword="null" />.</returns>
		// Token: 0x17001353 RID: 4947
		// (get) Token: 0x060041B6 RID: 16822 RVA: 0x000D68FB File Offset: 0x000D4AFB
		// (set) Token: 0x060041B7 RID: 16823 RVA: 0x000D6903 File Offset: 0x000D4B03
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(Wizard))]
		[WebSysDescription("Wizard_StartNavigationTemplate")]
		public virtual ITemplate StartNavigationTemplate
		{
			get
			{
				return this._startNavigationTemplate;
			}
			set
			{
				this._startNavigationTemplate = value;
				this.RequiresControlsRecreation();
			}
		}

		/// <summary>Gets or sets the template that is used to display the navigation area on any <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived objects other than the <see cref="F:System.Web.UI.WebControls.WizardStepType.Start" />, the <see cref="F:System.Web.UI.WebControls.WizardStepType.Finish" />, or <see cref="F:System.Web.UI.WebControls.WizardStepType.Complete" /> step.</summary>
		/// <returns>An <see cref="T:System.Web.UI.ITemplate" /> that contains the template for displaying the navigation area on any <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived objects of the <see cref="T:System.Web.UI.WebControls.Wizard" /> control other than the <see cref="F:System.Web.UI.WebControls.WizardStepType.Start" />, <see cref="F:System.Web.UI.WebControls.WizardStepType.Finish" />, or <see cref="F:System.Web.UI.WebControls.WizardStepType.Complete" />. The default is <see langword="null" />.</returns>
		// Token: 0x17001354 RID: 4948
		// (get) Token: 0x060041B8 RID: 16824 RVA: 0x000D6912 File Offset: 0x000D4B12
		// (set) Token: 0x060041B9 RID: 16825 RVA: 0x000D691A File Offset: 0x000D4B1A
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(Wizard))]
		[WebSysDescription("Wizard_StepNavigationTemplate")]
		public virtual ITemplate StepNavigationTemplate
		{
			get
			{
				return this._stepNavigationTemplate;
			}
			set
			{
				this._stepNavigationTemplate = value;
				this.RequiresControlsRecreation();
			}
		}

		/// <summary>Gets a reference to a <see cref="T:System.Web.UI.WebControls.Style" /> object that defines the settings for the <see cref="T:System.Web.UI.WebControls.WizardStep" /> objects.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.Style" /> that defines the style settings for the <see cref="T:System.Web.UI.WebControls.WizardStep" /> objects on the <see cref="T:System.Web.UI.WebControls.Wizard" />.</returns>
		// Token: 0x17001355 RID: 4949
		// (get) Token: 0x060041BA RID: 16826 RVA: 0x000D6929 File Offset: 0x000D4B29
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[WebSysDescription("Wizard_StepStyle")]
		public TableItemStyle StepStyle
		{
			get
			{
				if (this._stepStyle == null)
				{
					this._stepStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._stepStyle).TrackViewState();
					}
				}
				return this._stepStyle;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.HtmlTextWriterTag" /> value that corresponds to the <see cref="T:System.Web.UI.WebControls.Wizard" /> control.</summary>
		/// <returns>The <see cref="T:System.Web.UI.HtmlTextWriterTag" /> value that corresponds to the <see cref="T:System.Web.UI.WebControls.Wizard" /> control.</returns>
		// Token: 0x17001356 RID: 4950
		// (get) Token: 0x060041BB RID: 16827 RVA: 0x0008BA71 File Offset: 0x00089C71
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				return HtmlTextWriterTag.Table;
			}
		}

		/// <summary>Gets a collection containing all the <see cref="T:System.Web.UI.WebControls.WizardStepBase" /> objects that are defined for the control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WizardStepCollection" /> representing all the <see cref="T:System.Web.UI.WebControls.WizardStepBase" /> objects defined for the <see cref="T:System.Web.UI.WebControls.Wizard" />.</returns>
		// Token: 0x17001357 RID: 4951
		// (get) Token: 0x060041BC RID: 16828 RVA: 0x000D6957 File Offset: 0x000D4B57
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor("System.Web.UI.Design.WebControls.WizardStepCollectionEditor,System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Themeable(false)]
		[WebSysDescription("Wizard_WizardSteps")]
		public virtual WizardStepCollection WizardSteps
		{
			get
			{
				if (this._wizardStepCollection == null)
				{
					this._wizardStepCollection = new WizardStepCollection(this);
				}
				return this._wizardStepCollection;
			}
		}

		/// <summary>Occurs when the user switches to a new step in the control.</summary>
		// Token: 0x14000106 RID: 262
		// (add) Token: 0x060041BD RID: 16829 RVA: 0x000D6973 File Offset: 0x000D4B73
		// (remove) Token: 0x060041BE RID: 16830 RVA: 0x000D6986 File Offset: 0x000D4B86
		[WebCategory("Action")]
		[WebSysDescription("Wizard_ActiveStepChanged")]
		public event EventHandler ActiveStepChanged
		{
			add
			{
				base.Events.AddHandler(Wizard._eventActiveStepChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Wizard._eventActiveStepChanged, value);
			}
		}

		/// <summary>Occurs when the Cancel button is clicked.</summary>
		// Token: 0x14000107 RID: 263
		// (add) Token: 0x060041BF RID: 16831 RVA: 0x000D6999 File Offset: 0x000D4B99
		// (remove) Token: 0x060041C0 RID: 16832 RVA: 0x000D69AC File Offset: 0x000D4BAC
		[WebCategory("Action")]
		[WebSysDescription("Wizard_CancelButtonClick")]
		public event EventHandler CancelButtonClick
		{
			add
			{
				base.Events.AddHandler(Wizard._eventCancelButtonClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(Wizard._eventCancelButtonClick, value);
			}
		}

		/// <summary>Occurs when the Finish button is clicked.</summary>
		// Token: 0x14000108 RID: 264
		// (add) Token: 0x060041C1 RID: 16833 RVA: 0x000D69BF File Offset: 0x000D4BBF
		// (remove) Token: 0x060041C2 RID: 16834 RVA: 0x000D69D2 File Offset: 0x000D4BD2
		[WebCategory("Action")]
		[WebSysDescription("Wizard_FinishButtonClick")]
		public event WizardNavigationEventHandler FinishButtonClick
		{
			add
			{
				base.Events.AddHandler(Wizard._eventFinishButtonClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(Wizard._eventFinishButtonClick, value);
			}
		}

		/// <summary>Occurs when the Next button is clicked.</summary>
		// Token: 0x14000109 RID: 265
		// (add) Token: 0x060041C3 RID: 16835 RVA: 0x000D69E5 File Offset: 0x000D4BE5
		// (remove) Token: 0x060041C4 RID: 16836 RVA: 0x000D69F8 File Offset: 0x000D4BF8
		[WebCategory("Action")]
		[WebSysDescription("Wizard_NextButtonClick")]
		public event WizardNavigationEventHandler NextButtonClick
		{
			add
			{
				base.Events.AddHandler(Wizard._eventNextButtonClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(Wizard._eventNextButtonClick, value);
			}
		}

		/// <summary>Occurs when the Previous button is clicked.</summary>
		// Token: 0x1400010A RID: 266
		// (add) Token: 0x060041C5 RID: 16837 RVA: 0x000D6A0B File Offset: 0x000D4C0B
		// (remove) Token: 0x060041C6 RID: 16838 RVA: 0x000D6A1E File Offset: 0x000D4C1E
		[WebCategory("Action")]
		[WebSysDescription("Wizard_PreviousButtonClick")]
		public event WizardNavigationEventHandler PreviousButtonClick
		{
			add
			{
				base.Events.AddHandler(Wizard._eventPreviousButtonClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(Wizard._eventPreviousButtonClick, value);
			}
		}

		/// <summary>Occurs when a button in the sidebar area is clicked.</summary>
		// Token: 0x1400010B RID: 267
		// (add) Token: 0x060041C7 RID: 16839 RVA: 0x000D6A31 File Offset: 0x000D4C31
		// (remove) Token: 0x060041C8 RID: 16840 RVA: 0x000D6A44 File Offset: 0x000D4C44
		[WebCategory("Action")]
		[WebSysDescription("Wizard_SideBarButtonClick")]
		public virtual event WizardNavigationEventHandler SideBarButtonClick
		{
			add
			{
				base.Events.AddHandler(Wizard._eventSideBarButtonClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(Wizard._eventSideBarButtonClick, value);
			}
		}

		// Token: 0x17001358 RID: 4952
		// (get) Token: 0x060041C9 RID: 16841 RVA: 0x000D6A57 File Offset: 0x000D4C57
		internal Dictionary<WizardStepBase, Wizard.BaseNavigationTemplateContainer> CustomNavigationContainers
		{
			get
			{
				if (this._customNavigationContainers == null)
				{
					this._customNavigationContainers = new Dictionary<WizardStepBase, Wizard.BaseNavigationTemplateContainer>();
				}
				return this._customNavigationContainers;
			}
		}

		// Token: 0x17001359 RID: 4953
		// (get) Token: 0x060041CA RID: 16842 RVA: 0x000D6A74 File Offset: 0x000D4C74
		private ITemplate CustomNavigationTemplate
		{
			get
			{
				TemplatedWizardStep templatedWizardStep = this.ActiveStep as TemplatedWizardStep;
				if (templatedWizardStep != null)
				{
					return templatedWizardStep.CustomNavigationTemplate;
				}
				return null;
			}
		}

		// Token: 0x1700135A RID: 4954
		// (get) Token: 0x060041CB RID: 16843 RVA: 0x000D6A98 File Offset: 0x000D4C98
		private Stack<int> History
		{
			get
			{
				if (this._historyStack == null)
				{
					this._historyStack = new Stack<int>();
				}
				return this._historyStack;
			}
		}

		// Token: 0x1700135B RID: 4955
		// (get) Token: 0x060041CC RID: 16844 RVA: 0x000D6AB4 File Offset: 0x000D4CB4
		private bool IsMacIE5
		{
			get
			{
				if (this._isMacIE == null && !base.DesignMode)
				{
					HttpBrowserCapabilities httpBrowserCapabilities = null;
					if (this.Page != null)
					{
						httpBrowserCapabilities = this.Page.Request.Browser;
					}
					else
					{
						HttpContext httpContext = HttpContext.Current;
						if (httpContext != null)
						{
							httpBrowserCapabilities = httpContext.Request.Browser;
						}
					}
					this._isMacIE = new bool?(httpBrowserCapabilities != null && httpBrowserCapabilities.Type == "IE5" && httpBrowserCapabilities.Platform == "MacPPC");
				}
				return this._isMacIE.Value;
			}
		}

		// Token: 0x1700135C RID: 4956
		// (get) Token: 0x060041CD RID: 16845 RVA: 0x000D6B48 File Offset: 0x000D4D48
		internal MultiView MultiView
		{
			get
			{
				if (this._multiView == null)
				{
					this._multiView = new MultiView();
					this._multiView.EnableTheming = true;
					this._multiView.ID = "WizardMultiView";
					this._multiView.ActiveViewChanged += this.MultiViewActiveViewChanged;
					this._multiView.IgnoreBubbleEvents();
				}
				return this._multiView;
			}
		}

		// Token: 0x1700135D RID: 4957
		// (get) Token: 0x060041CE RID: 16846 RVA: 0x000D6BAC File Offset: 0x000D4DAC
		internal virtual bool ShowCustomNavigationTemplate
		{
			get
			{
				return this.CustomNavigationTemplate != null;
			}
		}

		// Token: 0x1700135E RID: 4958
		// (get) Token: 0x060041CF RID: 16847 RVA: 0x000D6BB8 File Offset: 0x000D4DB8
		internal bool ShouldRenderChildControl
		{
			get
			{
				if (!base.DesignMode)
				{
					return true;
				}
				if (this._designModeState == null)
				{
					return true;
				}
				object obj = this._designModeState["ShouldRenderWizardSteps"];
				return obj == null || (bool)obj;
			}
		}

		// Token: 0x1700135F RID: 4959
		// (get) Token: 0x060041D0 RID: 16848 RVA: 0x000D6BF5 File Offset: 0x000D4DF5
		private IWizardSideBarListControl SideBarList
		{
			get
			{
				return this._sideBarList;
			}
		}

		// Token: 0x17001360 RID: 4960
		// (get) Token: 0x060041D1 RID: 16849 RVA: 0x000D6BFD File Offset: 0x000D4DFD
		private bool SideBarEnabled
		{
			get
			{
				return this._sideBarList != null && this.DisplaySideBar;
			}
		}

		// Token: 0x17001361 RID: 4961
		// (get) Token: 0x060041D2 RID: 16850 RVA: 0x000D6C0F File Offset: 0x000D4E0F
		internal string SkipLinkTextInternal
		{
			get
			{
				return this.ViewState["SkipLinkText"] as string;
			}
		}

		// Token: 0x17001362 RID: 4962
		// (get) Token: 0x060041D3 RID: 16851 RVA: 0x000D6C26 File Offset: 0x000D4E26
		internal List<TemplatedWizardStep> TemplatedSteps
		{
			get
			{
				if (this._templatedSteps == null)
				{
					this._templatedSteps = new List<TemplatedWizardStep>();
				}
				return this._templatedSteps;
			}
		}

		// Token: 0x060041D4 RID: 16852 RVA: 0x000D6C41 File Offset: 0x000D4E41
		private void MultiViewActiveViewChanged(object source, EventArgs e)
		{
			this.OnActiveStepChanged(this, EventArgs.Empty);
		}

		// Token: 0x060041D5 RID: 16853 RVA: 0x000D6C4F File Offset: 0x000D4E4F
		private void ApplyControlProperties()
		{
			this._rendering.ApplyControlProperties();
		}

		// Token: 0x060041D6 RID: 16854 RVA: 0x000D6C5C File Offset: 0x000D4E5C
		internal Wizard.BaseNavigationTemplateContainer CreateBaseNavigationTemplateContainer(string id)
		{
			return new Wizard.BaseNavigationTemplateContainer(this)
			{
				ID = id
			};
		}

		/// <summary>Creates child controls.</summary>
		// Token: 0x060041D7 RID: 16855 RVA: 0x000D6C6C File Offset: 0x000D4E6C
		protected internal override void CreateChildControls()
		{
			using (new Wizard.WizardControlCollectionModifier(this))
			{
				this.Controls.Clear();
				this._customNavigationContainers = null;
			}
			if (this.LayoutTemplate == null)
			{
				this._rendering = this.CreateTableRendering();
			}
			else
			{
				this._rendering = this.CreateLayoutTemplateRendering();
			}
			this.CreateControlHierarchy();
			base.ClearChildViewState();
		}

		// Token: 0x060041D8 RID: 16856 RVA: 0x000D6CDC File Offset: 0x000D4EDC
		internal virtual Wizard.TableWizardRendering CreateTableRendering()
		{
			return new Wizard.TableWizardRendering(this);
		}

		// Token: 0x060041D9 RID: 16857 RVA: 0x000D6CE4 File Offset: 0x000D4EE4
		internal virtual Wizard.LayoutTemplateWizardRendering CreateLayoutTemplateRendering()
		{
			return new Wizard.LayoutTemplateWizardRendering(this);
		}

		/// <summary>Creates control collection.</summary>
		// Token: 0x060041DA RID: 16858 RVA: 0x000D6CEC File Offset: 0x000D4EEC
		protected override ControlCollection CreateControlCollection()
		{
			return new Wizard.WizardControlCollection(this);
		}

		/// <summary>Creates the hierarchy of child controls that make up the control.</summary>
		/// <exception cref="T:System.InvalidOperationException">The sidebar template does not contain a <see cref="T:System.Web.UI.WebControls.DataList" /> control.</exception>
		// Token: 0x060041DB RID: 16859 RVA: 0x000D6CF4 File Offset: 0x000D4EF4
		protected virtual void CreateControlHierarchy()
		{
			this._rendering.CreateControlHierarchy();
		}

		// Token: 0x060041DC RID: 16860 RVA: 0x000D6D01 File Offset: 0x000D4F01
		private void SetStepsAndDataBindSideBarList(IWizardSideBarListControl sideBarList)
		{
			if (sideBarList != null)
			{
				sideBarList.DataSource = this.WizardSteps;
				sideBarList.SelectedIndex = this.ActiveStepIndex;
				sideBarList.DataBind();
			}
		}

		// Token: 0x060041DD RID: 16861 RVA: 0x000D6D24 File Offset: 0x000D4F24
		internal virtual ITemplate CreateDefaultSideBarTemplate()
		{
			return new Wizard.DefaultSideBarTemplate(this);
		}

		// Token: 0x060041DE RID: 16862 RVA: 0x000D6D2C File Offset: 0x000D4F2C
		internal virtual ITemplate CreateDefaultDataListItemTemplate()
		{
			return new Wizard.DataListItemTemplate(this);
		}

		/// <summary>Creates control style.</summary>
		// Token: 0x060041DF RID: 16863 RVA: 0x000D6D34 File Offset: 0x000D4F34
		protected override Style CreateControlStyle()
		{
			return new TableStyle
			{
				CellSpacing = 0,
				CellPadding = 0
			};
		}

		// Token: 0x060041E0 RID: 16864 RVA: 0x000D6D58 File Offset: 0x000D4F58
		internal virtual void CreateCustomNavigationTemplates()
		{
			for (int i = 0; i < this.WizardSteps.Count; i++)
			{
				TemplatedWizardStep templatedWizardStep = this.WizardSteps[i] as TemplatedWizardStep;
				if (templatedWizardStep != null)
				{
					this.RegisterCustomNavigationContainers(templatedWizardStep);
				}
			}
		}

		// Token: 0x060041E1 RID: 16865 RVA: 0x000D6D98 File Offset: 0x000D4F98
		internal void RegisterCustomNavigationContainers(TemplatedWizardStep step)
		{
			this.InstantiateStepContentTemplate(step);
			if (!this.CustomNavigationContainers.ContainsKey(step))
			{
				string customContainerID = Wizard.GetCustomContainerID(this.WizardSteps.IndexOf(step));
				Wizard.BaseNavigationTemplateContainer baseNavigationTemplateContainer;
				if (step.CustomNavigationTemplate != null)
				{
					baseNavigationTemplateContainer = this.CreateBaseNavigationTemplateContainer(customContainerID);
					step.CustomNavigationTemplate.InstantiateIn(baseNavigationTemplateContainer);
					step.CustomNavigationTemplateContainer = baseNavigationTemplateContainer;
					baseNavigationTemplateContainer.RegisterButtonCommandEvents();
				}
				else
				{
					baseNavigationTemplateContainer = this.CreateBaseNavigationTemplateContainer(customContainerID);
					baseNavigationTemplateContainer.RegisterButtonCommandEvents();
				}
				this.CustomNavigationContainers[step] = baseNavigationTemplateContainer;
			}
		}

		// Token: 0x060041E2 RID: 16866 RVA: 0x000D6E14 File Offset: 0x000D5014
		internal virtual void DataListItemDataBound(object sender, WizardSideBarListControlItemEventArgs e)
		{
			WizardSideBarListControlItem item = e.Item;
			if (item.ItemType != ListItemType.Item && item.ItemType != ListItemType.AlternatingItem && item.ItemType != ListItemType.SelectedItem && item.ItemType != ListItemType.EditItem)
			{
				return;
			}
			IButtonControl buttonControl = item.FindControl(Wizard.SideBarButtonID) as IButtonControl;
			if (buttonControl != null)
			{
				Button button = buttonControl as Button;
				if (button != null)
				{
					button.UseSubmitBehavior = false;
				}
				WebControl webControl = buttonControl as WebControl;
				if (webControl != null)
				{
					webControl.TabIndex = this.TabIndex;
				}
				WizardStepBase wizardStepBase = item.DataItem as WizardStepBase;
				if (wizardStepBase != null)
				{
					if (this.GetStepType(wizardStepBase) == WizardStepType.Complete && webControl != null)
					{
						webControl.Enabled = false;
					}
					this.RegisterSideBarDataListForRender();
					if (wizardStepBase.Title.Length > 0)
					{
						buttonControl.Text = wizardStepBase.Title;
					}
					else
					{
						buttonControl.Text = wizardStepBase.ID;
					}
					int num = this.WizardSteps.IndexOf(wizardStepBase);
					buttonControl.CommandName = Wizard.MoveToCommandName;
					buttonControl.CommandArgument = num.ToString(NumberFormatInfo.InvariantInfo);
					this.RegisterCommandEvents(buttonControl);
				}
				return;
			}
			if (!base.DesignMode)
			{
				throw new InvalidOperationException(SR.GetString("Wizard_SideBar_Button_Not_Found", new object[]
				{
					Wizard.DataListID,
					Wizard.SideBarButtonID
				}));
			}
		}

		// Token: 0x060041E3 RID: 16867 RVA: 0x000D6F44 File Offset: 0x000D5144
		internal void RegisterSideBarDataListForRender()
		{
			this._renderSideBarDataList = true;
		}

		// Token: 0x060041E4 RID: 16868 RVA: 0x000D6F50 File Offset: 0x000D5150
		private void DataListItemCommand(object sender, CommandEventArgs e)
		{
			if (!Wizard.MoveToCommandName.Equals(e.CommandName, StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
			int activeStepIndex = this.ActiveStepIndex;
			int num = int.Parse((string)e.CommandArgument, CultureInfo.InvariantCulture);
			WizardNavigationEventArgs e2 = new WizardNavigationEventArgs(activeStepIndex, num);
			if (this._commandSender != null && !base.DesignMode && this.Page != null && !this.Page.IsValid)
			{
				e2.Cancel = true;
			}
			this._activeStepIndexSet = false;
			this.OnSideBarButtonClick(e2);
			if (!e2.Cancel)
			{
				if (!this._activeStepIndexSet && this.AllowNavigationToStep(num))
				{
					this.ActiveStepIndex = num;
					return;
				}
			}
			else
			{
				this.ActiveStepIndex = activeStepIndex;
			}
		}

		// Token: 0x060041E5 RID: 16869 RVA: 0x000D6FF8 File Offset: 0x000D51F8
		internal static string GetCustomContainerID(int index)
		{
			return "__CustomNav" + index.ToString();
		}

		/// <summary>Gets the design mode state.</summary>
		// Token: 0x060041E6 RID: 16870 RVA: 0x000D700C File Offset: 0x000D520C
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		protected override IDictionary GetDesignModeState()
		{
			IDictionary designModeState = base.GetDesignModeState();
			this._designModeState = designModeState;
			int activeStepIndex = this.ActiveStepIndex;
			try
			{
				if (activeStepIndex == -1 && this.WizardSteps.Count > 0)
				{
					this.ActiveStepIndex = 0;
				}
				this.RequiresControlsRecreation();
				this.EnsureChildControls();
				this.ApplyControlProperties();
				this._rendering.SetDesignModeState(designModeState);
				if (this.ShowCustomNavigationTemplate)
				{
					Wizard.BaseNavigationTemplateContainer baseNavigationTemplateContainer = this.CustomNavigationContainers[this.ActiveStep];
					designModeState[Wizard.CustomNextButtonID] = baseNavigationTemplateContainer.NextButton;
					designModeState[Wizard.CustomPreviousButtonID] = baseNavigationTemplateContainer.PreviousButton;
					designModeState[Wizard.CustomFinishButtonID] = baseNavigationTemplateContainer.FinishButton;
					designModeState[Wizard.CancelButtonID] = baseNavigationTemplateContainer.CancelButton;
					designModeState["CustomNavigationControls"] = baseNavigationTemplateContainer.Controls;
				}
				if (this.SideBarTemplate == null && this._sideBarList != null)
				{
					this._sideBarList.ItemTemplate = this.CreateDefaultDataListItemTemplate();
				}
				designModeState[Wizard.DataListID] = this._sideBarList;
				designModeState["TemplatedWizardSteps"] = this.TemplatedSteps;
			}
			finally
			{
				this.ActiveStepIndex = activeStepIndex;
			}
			return designModeState;
		}

		/// <summary>Returns a collection of <see cref="T:System.Web.UI.WebControls.WizardStepBase" /> objects that have been accessed.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> containing the <see cref="T:System.Web.UI.WebControls.WizardStepBase" /> objects that have been accessed.</returns>
		// Token: 0x060041E7 RID: 16871 RVA: 0x000D7134 File Offset: 0x000D5334
		public ICollection GetHistory()
		{
			ArrayList arrayList = new ArrayList();
			foreach (int num in this.History)
			{
				arrayList.Add(this.WizardSteps[num]);
			}
			return arrayList;
		}

		// Token: 0x060041E8 RID: 16872 RVA: 0x000D719C File Offset: 0x000D539C
		internal int GetPreviousStepIndex(bool popStack)
		{
			int num = -1;
			int activeStepIndex = this.ActiveStepIndex;
			if (this._historyStack == null || this._historyStack.Count == 0)
			{
				return num;
			}
			if (popStack)
			{
				num = this._historyStack.Pop();
				if (num == activeStepIndex && this._historyStack.Count > 0)
				{
					num = this._historyStack.Pop();
				}
			}
			else
			{
				num = this._historyStack.Peek();
				if (num == activeStepIndex && this._historyStack.Count > 1)
				{
					int num2 = this._historyStack.Pop();
					num = this._historyStack.Peek();
					this._historyStack.Push(num2);
				}
			}
			if (num == activeStepIndex)
			{
				return -1;
			}
			return num;
		}

		// Token: 0x060041E9 RID: 16873 RVA: 0x000D7244 File Offset: 0x000D5444
		private WizardStepType GetStepType(int index)
		{
			WizardStepBase wizardStepBase = this.WizardSteps[index];
			return this.GetStepType(wizardStepBase, index);
		}

		// Token: 0x060041EA RID: 16874 RVA: 0x000D7268 File Offset: 0x000D5468
		private WizardStepType GetStepType(WizardStepBase step)
		{
			int num = this.WizardSteps.IndexOf(step);
			return this.GetStepType(step, num);
		}

		/// <summary>Returns the <see cref="T:System.Web.UI.WebControls.WizardStepType" /> value for the specified <see cref="T:System.Web.UI.WebControls.WizardStepBase" /> object.</summary>
		/// <param name="wizardStep">The <see cref="T:System.Web.UI.WebControls.WizardStepBase" /> for which the associated <see cref="T:System.Web.UI.WebControls.WizardStepType" />  is returned.</param>
		/// <param name="index">The index of the <see cref="T:System.Web.UI.WebControls.WizardStepBase" /> for which the associated <see cref="T:System.Web.UI.WebControls.WizardStepType" />  is returned.</param>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.WizardStepType" /> values.</returns>
		// Token: 0x060041EB RID: 16875 RVA: 0x000D728C File Offset: 0x000D548C
		public WizardStepType GetStepType(WizardStepBase wizardStep, int index)
		{
			if (wizardStep.StepType != WizardStepType.Auto)
			{
				return wizardStep.StepType;
			}
			if (this.WizardSteps.Count == 1 || (index < this.WizardSteps.Count - 1 && this.WizardSteps[index + 1].StepType == WizardStepType.Complete))
			{
				return WizardStepType.Finish;
			}
			if (index == 0)
			{
				return WizardStepType.Start;
			}
			if (index == this.WizardSteps.Count - 1)
			{
				return WizardStepType.Finish;
			}
			return WizardStepType.Step;
		}

		// Token: 0x060041EC RID: 16876 RVA: 0x000D72F6 File Offset: 0x000D54F6
		internal virtual void InstantiateStepContentTemplates()
		{
			this.TemplatedSteps.ForEach(delegate(TemplatedWizardStep step)
			{
				this.InstantiateStepContentTemplate(step);
			});
		}

		// Token: 0x060041ED RID: 16877 RVA: 0x000D7310 File Offset: 0x000D5510
		internal void InstantiateStepContentTemplate(TemplatedWizardStep step)
		{
			step.Controls.Clear();
			Wizard.BaseContentTemplateContainer baseContentTemplateContainer = new Wizard.BaseContentTemplateContainer(this, true);
			ITemplate contentTemplate = step.ContentTemplate;
			if (contentTemplate != null)
			{
				baseContentTemplateContainer.SetEnableTheming();
				contentTemplate.InstantiateIn(baseContentTemplateContainer.InnerCell);
			}
			step.ContentTemplateContainer = baseContentTemplateContainer;
			step.Controls.Add(baseContentTemplateContainer);
		}

		/// <summary>Restores control state information.</summary>
		/// <param name="state">The control state to be restored.</param>
		// Token: 0x060041EE RID: 16878 RVA: 0x000D7360 File Offset: 0x000D5560
		protected internal override void LoadControlState(object state)
		{
			Triplet triplet = state as Triplet;
			if (triplet != null)
			{
				base.LoadControlState(triplet.First);
				Array array = triplet.Second as Array;
				if (array != null)
				{
					Array.Reverse(array);
					this._historyStack = new Stack<int>(array.Cast<int>());
				}
				this.ActiveStepIndex = (int)triplet.Third;
			}
		}

		/// <summary>Loads view-state information.</summary>
		/// <param name="savedState">The control state to be restored.</param>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="savedState" /> is not a valid <see cref="P:System.Web.UI.PageStatePersister.ViewState" /> value.</exception>
		// Token: 0x060041EF RID: 16879 RVA: 0x000D73BC File Offset: 0x000D55BC
		protected override void LoadViewState(object savedState)
		{
			if (savedState == null)
			{
				base.LoadViewState(null);
				return;
			}
			object[] array = (object[])savedState;
			if (array.Length != 15)
			{
				throw new ArgumentException(SR.GetString("ViewState_InvalidViewState"));
			}
			base.LoadViewState(array[0]);
			if (array[1] != null)
			{
				((IStateManager)this.NavigationButtonStyle).LoadViewState(array[1]);
			}
			if (array[2] != null)
			{
				((IStateManager)this.SideBarButtonStyle).LoadViewState(array[2]);
			}
			if (array[3] != null)
			{
				((IStateManager)this.HeaderStyle).LoadViewState(array[3]);
			}
			if (array[4] != null)
			{
				((IStateManager)this.NavigationStyle).LoadViewState(array[4]);
			}
			if (array[5] != null)
			{
				((IStateManager)this.SideBarStyle).LoadViewState(array[5]);
			}
			if (array[6] != null)
			{
				((IStateManager)this.StepStyle).LoadViewState(array[6]);
			}
			if (array[7] != null)
			{
				((IStateManager)this.StartNextButtonStyle).LoadViewState(array[7]);
			}
			if (array[8] != null)
			{
				((IStateManager)this.StepNextButtonStyle).LoadViewState(array[8]);
			}
			if (array[9] != null)
			{
				((IStateManager)this.StepPreviousButtonStyle).LoadViewState(array[9]);
			}
			if (array[10] != null)
			{
				((IStateManager)this.FinishPreviousButtonStyle).LoadViewState(array[10]);
			}
			if (array[11] != null)
			{
				((IStateManager)this.FinishCompleteButtonStyle).LoadViewState(array[11]);
			}
			if (array[12] != null)
			{
				((IStateManager)this.CancelButtonStyle).LoadViewState(array[12]);
			}
			if (array[13] != null)
			{
				((IStateManager)base.ControlStyle).LoadViewState(array[13]);
			}
			if (array[14] != null)
			{
				this.DisplaySideBar = (bool)array[14];
			}
		}

		/// <summary>Sets the specified <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object as the value for the <see cref="P:System.Web.UI.WebControls.Wizard.ActiveStep" /> property of the <see cref="T:System.Web.UI.WebControls.Wizard" /> control.</summary>
		/// <param name="wizardStep">The <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object to set as the <see cref="P:System.Web.UI.WebControls.Wizard.ActiveStep" />.</param>
		/// <exception cref="T:System.ArgumentNullException">The value of the <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object passed in is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Web.UI.WebControls.Wizard.ActiveStepIndex" /> of the associated <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object passed in is equal to -1.</exception>
		// Token: 0x060041F0 RID: 16880 RVA: 0x000D7514 File Offset: 0x000D5714
		public void MoveTo(WizardStepBase wizardStep)
		{
			if (wizardStep == null)
			{
				throw new ArgumentNullException("wizardStep");
			}
			int num = this.WizardSteps.IndexOf(wizardStep);
			if (num == -1)
			{
				throw new ArgumentException(SR.GetString("Wizard_Step_Not_In_Wizard"));
			}
			this.ActiveStepIndex = num;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.Wizard.ActiveStepChanged" /> event.</summary>
		/// <param name="source">The source of the event.</param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x060041F1 RID: 16881 RVA: 0x000D7558 File Offset: 0x000D5758
		protected virtual void OnActiveStepChanged(object source, EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[Wizard._eventActiveStepChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Determines whether the event for the server control is passed up the page’s user interface server control hierarchy.</summary>
		/// <param name="source">The source of the event.</param>
		/// <param name="e">Contains event data.</param>
		/// <returns>
		///     <see langword="true" /> if the event for the server control is passed up the page’s user interface server control hierarchy; otherwise, <see langword="false" />.</returns>
		// Token: 0x060041F2 RID: 16882 RVA: 0x000D7588 File Offset: 0x000D5788
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			bool flag = false;
			CommandEventArgs e2 = e as CommandEventArgs;
			if (e2 != null)
			{
				if (string.Equals(Wizard.CancelCommandName, e2.CommandName, StringComparison.OrdinalIgnoreCase))
				{
					this.OnCancelButtonClick(EventArgs.Empty);
					return true;
				}
				int activeStepIndex = this.ActiveStepIndex;
				int num = activeStepIndex;
				bool flag2 = true;
				WizardStepType wizardStepType = WizardStepType.Auto;
				WizardStepBase wizardStepBase = this.WizardSteps[activeStepIndex];
				if (wizardStepBase is TemplatedWizardStep)
				{
					flag2 = false;
				}
				else
				{
					wizardStepType = this.GetStepType(wizardStepBase);
				}
				WizardNavigationEventArgs e3 = new WizardNavigationEventArgs(activeStepIndex, num);
				if (this._commandSender != null && this.Page != null && !this.Page.IsValid)
				{
					e3.Cancel = true;
				}
				bool flag3 = false;
				this._activeStepIndexSet = false;
				if (string.Equals(Wizard.MoveNextCommandName, e2.CommandName, StringComparison.OrdinalIgnoreCase))
				{
					if (flag2 && wizardStepType != WizardStepType.Start && wizardStepType != WizardStepType.Step)
					{
						throw new InvalidOperationException(SR.GetString("Wizard_InvalidBubbleEvent", new object[] { Wizard.MoveNextCommandName }));
					}
					if (activeStepIndex < this.WizardSteps.Count - 1)
					{
						e3.SetNextStepIndex(activeStepIndex + 1);
					}
					this.OnNextButtonClick(e3);
					flag = true;
				}
				else if (string.Equals(Wizard.MovePreviousCommandName, e2.CommandName, StringComparison.OrdinalIgnoreCase))
				{
					if (flag2 && wizardStepType != WizardStepType.Step && wizardStepType != WizardStepType.Finish)
					{
						throw new InvalidOperationException(SR.GetString("Wizard_InvalidBubbleEvent", new object[] { Wizard.MovePreviousCommandName }));
					}
					flag3 = true;
					int previousStepIndex = this.GetPreviousStepIndex(false);
					if (previousStepIndex != -1)
					{
						e3.SetNextStepIndex(previousStepIndex);
					}
					this.OnPreviousButtonClick(e3);
					flag = true;
				}
				else if (string.Equals(Wizard.MoveCompleteCommandName, e2.CommandName, StringComparison.OrdinalIgnoreCase))
				{
					if (flag2 && wizardStepType != WizardStepType.Finish)
					{
						throw new InvalidOperationException(SR.GetString("Wizard_InvalidBubbleEvent", new object[] { Wizard.MoveCompleteCommandName }));
					}
					if (activeStepIndex < this.WizardSteps.Count - 1)
					{
						e3.SetNextStepIndex(activeStepIndex + 1);
					}
					this.OnFinishButtonClick(e3);
					flag = true;
				}
				else if (string.Equals(Wizard.MoveToCommandName, e2.CommandName, StringComparison.OrdinalIgnoreCase))
				{
					num = int.Parse((string)e2.CommandArgument, CultureInfo.InvariantCulture);
					e3.SetNextStepIndex(num);
					flag = true;
				}
				if (flag)
				{
					if (!e3.Cancel)
					{
						if (!this._activeStepIndexSet && this.AllowNavigationToStep(e3.NextStepIndex))
						{
							if (flag3)
							{
								this.GetPreviousStepIndex(true);
							}
							this.ActiveStepIndex = e3.NextStepIndex;
						}
					}
					else
					{
						this.ActiveStepIndex = activeStepIndex;
					}
				}
			}
			return flag;
		}

		// Token: 0x060041F3 RID: 16883 RVA: 0x000D77DA File Offset: 0x000D59DA
		internal void OnWizardStepsChanged()
		{
			this.SetStepsAndDataBindSideBarList(this._sideBarList);
		}

		/// <summary>Uses a Boolean value to determine whether the <see cref="P:System.Web.UI.WebControls.Wizard.ActiveStep" /> property can be set to the <see cref="T:System.Web.UI.WebControls.WizardStepBase" /> object that corresponds to the index that is passed in.</summary>
		/// <param name="index">The index of the <see cref="T:System.Web.UI.WebControls.WizardStepBase" /> object being checked.</param>
		/// <returns>
		///     <see langword="false" /> if the index passed in refers to a <see cref="T:System.Web.UI.WebControls.WizardStepBase" /> that has already been accessed and its <see cref="P:System.Web.UI.WebControls.WizardStepBase.AllowReturn" /> property is set to <see langword="false" />; otherwise, <see langword="true" />.</returns>
		// Token: 0x060041F4 RID: 16884 RVA: 0x000D77E8 File Offset: 0x000D59E8
		protected virtual bool AllowNavigationToStep(int index)
		{
			return this._historyStack == null || !this._historyStack.Contains(index) || this.WizardSteps[index].AllowReturn;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.Wizard.CancelButtonClick" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> containing the event data.</param>
		// Token: 0x060041F5 RID: 16885 RVA: 0x000D7814 File Offset: 0x000D5A14
		protected virtual void OnCancelButtonClick(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[Wizard._eventCancelButtonClick];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
			string cancelDestinationPageUrl = this.CancelDestinationPageUrl;
			if (!string.IsNullOrEmpty(cancelDestinationPageUrl))
			{
				this.Page.Response.Redirect(base.ResolveClientUrl(cancelDestinationPageUrl), false);
			}
		}

		// Token: 0x060041F6 RID: 16886 RVA: 0x000D7869 File Offset: 0x000D5A69
		private void OnCommand(object sender, CommandEventArgs e)
		{
			this._commandSender = sender as IButtonControl;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.Wizard.FinishButtonClick" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.WizardNavigationEventArgs" /> containing the event data.</param>
		// Token: 0x060041F7 RID: 16887 RVA: 0x000D7878 File Offset: 0x000D5A78
		protected virtual void OnFinishButtonClick(WizardNavigationEventArgs e)
		{
			WizardNavigationEventHandler wizardNavigationEventHandler = (WizardNavigationEventHandler)base.Events[Wizard._eventFinishButtonClick];
			if (wizardNavigationEventHandler != null)
			{
				wizardNavigationEventHandler(this, e);
			}
			string finishDestinationPageUrl = this.FinishDestinationPageUrl;
			if (!string.IsNullOrEmpty(finishDestinationPageUrl))
			{
				this.Page.Response.Redirect(base.ResolveClientUrl(finishDestinationPageUrl), false);
			}
		}

		/// <summary>Raises the Init event.</summary>
		/// <param name="e">The raised event.</param>
		// Token: 0x060041F8 RID: 16888 RVA: 0x000D78D0 File Offset: 0x000D5AD0
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.ActiveStepIndex == -1 && this.WizardSteps.Count > 0 && !base.DesignMode)
			{
				this.ActiveStepIndex = 0;
			}
			this.EnsureChildControls();
			if (this.Page != null)
			{
				this.Page.RegisterRequiresControlState(this);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.Wizard.NextButtonClick" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.WizardNavigationEventArgs" /> containing the event data.</param>
		// Token: 0x060041F9 RID: 16889 RVA: 0x000D7924 File Offset: 0x000D5B24
		protected virtual void OnNextButtonClick(WizardNavigationEventArgs e)
		{
			WizardNavigationEventHandler wizardNavigationEventHandler = (WizardNavigationEventHandler)base.Events[Wizard._eventNextButtonClick];
			if (wizardNavigationEventHandler != null)
			{
				wizardNavigationEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.Wizard.PreviousButtonClick" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.WizardNavigationEventArgs" /> containing event data.</param>
		// Token: 0x060041FA RID: 16890 RVA: 0x000D7954 File Offset: 0x000D5B54
		protected virtual void OnPreviousButtonClick(WizardNavigationEventArgs e)
		{
			WizardNavigationEventHandler wizardNavigationEventHandler = (WizardNavigationEventHandler)base.Events[Wizard._eventPreviousButtonClick];
			if (wizardNavigationEventHandler != null)
			{
				wizardNavigationEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.Wizard.SideBarButtonClick" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.WizardNavigationEventArgs" /> containing event data.</param>
		// Token: 0x060041FB RID: 16891 RVA: 0x000D7984 File Offset: 0x000D5B84
		protected virtual void OnSideBarButtonClick(WizardNavigationEventArgs e)
		{
			WizardNavigationEventHandler wizardNavigationEventHandler = (WizardNavigationEventHandler)base.Events[Wizard._eventSideBarButtonClick];
			if (wizardNavigationEventHandler != null)
			{
				wizardNavigationEventHandler(this, e);
			}
		}

		// Token: 0x060041FC RID: 16892 RVA: 0x000D79B4 File Offset: 0x000D5BB4
		internal void RequiresControlsRecreation()
		{
			if (base.ChildControlsCreated)
			{
				using (new Wizard.WizardControlCollectionModifier(this))
				{
					base.ChildControlsCreated = false;
				}
				this._rendering = null;
			}
		}

		/// <summary>Registers a new instance of the <see cref="T:System.Web.UI.WebControls.CommandEventHandler" /> class for the specified <see cref="T:System.Web.UI.WebControls.IButtonControl" /> object.</summary>
		/// <param name="button">The <see cref="T:System.Web.UI.WebControls.IButtonControl" /> for which the new instance of <see cref="T:System.Web.UI.WebControls.CommandEventHandler" /> is registered.</param>
		// Token: 0x060041FD RID: 16893 RVA: 0x000D79FC File Offset: 0x000D5BFC
		protected internal void RegisterCommandEvents(IButtonControl button)
		{
			if (button != null && button.CausesValidation)
			{
				button.Command += this.OnCommand;
			}
		}

		/// <summary>Renders the control to the specified writer.</summary>
		/// <param name="writer">The HTML writer.</param>
		// Token: 0x060041FE RID: 16894 RVA: 0x000D7A1B File Offset: 0x000D5C1B
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			this.EnsureChildControls();
			this.ApplyControlProperties();
			if (this.ActiveStepIndex == -1 || this.WizardSteps.Count == 0)
			{
				return;
			}
			this.RenderContents(writer);
		}

		/// <summary>Save the control state.</summary>
		/// <returns>The control state.</returns>
		// Token: 0x060041FF RID: 16895 RVA: 0x000D7A5C File Offset: 0x000D5C5C
		protected internal override object SaveControlState()
		{
			int activeStepIndex = this.ActiveStepIndex;
			if (this._historyStack == null || this._historyStack.Count == 0 || this._historyStack.Peek() != activeStepIndex)
			{
				this.History.Push(this.ActiveStepIndex);
			}
			object obj = base.SaveControlState();
			bool flag = this._historyStack != null && this._historyStack.Count > 0;
			if (obj != null || flag || activeStepIndex != -1)
			{
				object obj2 = (flag ? this._historyStack.ToArray() : null);
				return new Triplet(obj, obj2, activeStepIndex);
			}
			return null;
		}

		/// <summary>Saves the view state.</summary>
		/// <returns>The view state.</returns>
		// Token: 0x06004200 RID: 16896 RVA: 0x000D7AF4 File Offset: 0x000D5CF4
		protected override object SaveViewState()
		{
			object[] array = new object[15];
			array[0] = base.SaveViewState();
			array[1] = ((this._navigationButtonStyle != null) ? ((IStateManager)this._navigationButtonStyle).SaveViewState() : null);
			array[2] = ((this._sideBarButtonStyle != null) ? ((IStateManager)this._sideBarButtonStyle).SaveViewState() : null);
			array[3] = ((this._headerStyle != null) ? ((IStateManager)this._headerStyle).SaveViewState() : null);
			array[4] = ((this._navigationStyle != null) ? ((IStateManager)this._navigationStyle).SaveViewState() : null);
			array[5] = ((this._sideBarStyle != null) ? ((IStateManager)this._sideBarStyle).SaveViewState() : null);
			array[6] = ((this._stepStyle != null) ? ((IStateManager)this._stepStyle).SaveViewState() : null);
			array[7] = ((this._startNextButtonStyle != null) ? ((IStateManager)this._startNextButtonStyle).SaveViewState() : null);
			array[8] = ((this._stepNextButtonStyle != null) ? ((IStateManager)this._stepNextButtonStyle).SaveViewState() : null);
			array[9] = ((this._stepPreviousButtonStyle != null) ? ((IStateManager)this._stepPreviousButtonStyle).SaveViewState() : null);
			array[10] = ((this._finishPreviousButtonStyle != null) ? ((IStateManager)this._finishPreviousButtonStyle).SaveViewState() : null);
			array[11] = ((this._finishCompleteButtonStyle != null) ? ((IStateManager)this._finishCompleteButtonStyle).SaveViewState() : null);
			array[12] = ((this._cancelButtonStyle != null) ? ((IStateManager)this._cancelButtonStyle).SaveViewState() : null);
			array[13] = (base.ControlStyleCreated ? ((IStateManager)base.ControlStyle).SaveViewState() : null);
			if (this.DisplaySideBar != this._displaySideBarDefault)
			{
				array[14] = this.DisplaySideBar;
			}
			for (int i = 0; i < 15; i++)
			{
				if (array[i] != null)
				{
					return array;
				}
			}
			return null;
		}

		// Token: 0x06004201 RID: 16897 RVA: 0x000D7C90 File Offset: 0x000D5E90
		private void SetCancelButtonVisibility(Wizard.BaseNavigationTemplateContainer container)
		{
			Control control = container.CancelButton as Control;
			if (control != null)
			{
				Control parent = control.Parent;
				if (parent != null)
				{
					parent.Visible = this.DisplayCancelButton;
				}
				control.Visible = this.DisplayCancelButton;
			}
		}

		/// <summary>Tracks view state.</summary>
		// Token: 0x06004202 RID: 16898 RVA: 0x000D7CD0 File Offset: 0x000D5ED0
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this._navigationButtonStyle != null)
			{
				((IStateManager)this._navigationButtonStyle).TrackViewState();
			}
			if (this._sideBarButtonStyle != null)
			{
				((IStateManager)this._sideBarButtonStyle).TrackViewState();
			}
			if (this._headerStyle != null)
			{
				((IStateManager)this._headerStyle).TrackViewState();
			}
			if (this._navigationStyle != null)
			{
				((IStateManager)this._navigationStyle).TrackViewState();
			}
			if (this._sideBarStyle != null)
			{
				((IStateManager)this._sideBarStyle).TrackViewState();
			}
			if (this._stepStyle != null)
			{
				((IStateManager)this._stepStyle).TrackViewState();
			}
			if (this._startNextButtonStyle != null)
			{
				((IStateManager)this._startNextButtonStyle).TrackViewState();
			}
			if (this._stepPreviousButtonStyle != null)
			{
				((IStateManager)this._stepPreviousButtonStyle).TrackViewState();
			}
			if (this._stepNextButtonStyle != null)
			{
				((IStateManager)this._stepNextButtonStyle).TrackViewState();
			}
			if (this._finishPreviousButtonStyle != null)
			{
				((IStateManager)this._finishPreviousButtonStyle).TrackViewState();
			}
			if (this._finishCompleteButtonStyle != null)
			{
				((IStateManager)this._finishCompleteButtonStyle).TrackViewState();
			}
			if (this._cancelButtonStyle != null)
			{
				((IStateManager)this._cancelButtonStyle).TrackViewState();
			}
			if (base.ControlStyleCreated)
			{
				((IStateManager)base.ControlStyle).TrackViewState();
			}
		}

		// Token: 0x06004203 RID: 16899 RVA: 0x000D7DDA File Offset: 0x000D5FDA
		private static void ValidateButtonType(ButtonType value)
		{
			if (value < ButtonType.Button || value > ButtonType.Link)
			{
				throw new ArgumentOutOfRangeException("value");
			}
		}

		// Token: 0x04002511 RID: 9489
		private ITemplate _finishNavigationTemplate;

		// Token: 0x04002512 RID: 9490
		private ITemplate _headerTemplate;

		// Token: 0x04002513 RID: 9491
		private ITemplate _layoutTemplate;

		// Token: 0x04002514 RID: 9492
		private ITemplate _startNavigationTemplate;

		// Token: 0x04002515 RID: 9493
		private ITemplate _stepNavigationTemplate;

		// Token: 0x04002516 RID: 9494
		private ITemplate _sideBarTemplate;

		// Token: 0x04002517 RID: 9495
		private MultiView _multiView;

		// Token: 0x04002518 RID: 9496
		private static readonly object _eventActiveStepChanged = new object();

		// Token: 0x04002519 RID: 9497
		private static readonly object _eventFinishButtonClick = new object();

		// Token: 0x0400251A RID: 9498
		private static readonly object _eventNextButtonClick = new object();

		// Token: 0x0400251B RID: 9499
		private static readonly object _eventPreviousButtonClick = new object();

		// Token: 0x0400251C RID: 9500
		private static readonly object _eventSideBarButtonClick = new object();

		// Token: 0x0400251D RID: 9501
		private static readonly object _eventCancelButtonClick = new object();

		/// <summary>Gets the ID of the <see cref="P:System.Web.UI.WebControls.Wizard.HeaderTemplate" /> placeholder in a <see cref="T:System.Web.UI.WebControls.Wizard" /> control.</summary>
		// Token: 0x0400251E RID: 9502
		public static readonly string HeaderPlaceholderId = "headerPlaceholder";

		/// <summary>Gets the ID of the <see cref="P:System.Web.UI.WebControls.Wizard.StartNavigationTemplate" /> placeholder in a <see cref="T:System.Web.UI.WebControls.Wizard" /> control.</summary>
		// Token: 0x0400251F RID: 9503
		public static readonly string NavigationPlaceholderId = "navigationPlaceholder";

		/// <summary>Gets the ID of the <see cref="P:System.Web.UI.WebControls.Wizard.SideBarTemplate" /> placeholder in a <see cref="T:System.Web.UI.WebControls.Wizard" /> control.</summary>
		// Token: 0x04002520 RID: 9504
		public static readonly string SideBarPlaceholderId = "sideBarPlaceholder";

		/// <summary>Gets the ID of the <see cref="T:System.Web.UI.WebControls.WizardStep" /> placeholder in a <see cref="T:System.Web.UI.WebControls.Wizard" /> control.</summary>
		// Token: 0x04002521 RID: 9505
		public static readonly string WizardStepPlaceholderId = "wizardStepPlaceholder";

		/// <summary>Retrieves the command name for the Cancel button. This field is static and read-only.</summary>
		// Token: 0x04002522 RID: 9506
		public static readonly string CancelCommandName = "Cancel";

		/// <summary>Retrieves the command name that is associated with the Next button. This field is static and read-only.</summary>
		// Token: 0x04002523 RID: 9507
		public static readonly string MoveNextCommandName = "MoveNext";

		/// <summary>Retrieves the command name that is associated with the Previous button. This field is static and read-only. </summary>
		// Token: 0x04002524 RID: 9508
		public static readonly string MovePreviousCommandName = "MovePrevious";

		/// <summary>Retrieves the command name that is associated with each of the sidebar buttons. This field is static and read-only. </summary>
		// Token: 0x04002525 RID: 9509
		public static readonly string MoveToCommandName = "Move";

		/// <summary>Retrieves the command name that is associated with the Finish button. This field is static and read-only.</summary>
		// Token: 0x04002526 RID: 9510
		public static readonly string MoveCompleteCommandName = "MoveComplete";

		/// <summary>Specifies the identifier for the Cancel button. This field is static and read-only.</summary>
		// Token: 0x04002527 RID: 9511
		protected static readonly string CancelButtonID = "CancelButton";

		/// <summary>Retrieves the identifier that is associated with the Next button on the <see cref="F:System.Web.UI.WebControls.WizardStepType.Start" /> step. This field is static and read-only. </summary>
		// Token: 0x04002528 RID: 9512
		protected static readonly string StartNextButtonID = "StartNextButton";

		/// <summary>Retrieves the identifier that is associated with the Previous button. This field is static and read-only. </summary>
		// Token: 0x04002529 RID: 9513
		protected static readonly string StepPreviousButtonID = "StepPreviousButton";

		/// <summary>Retrieves the identifier that is associated with the Next button. This field is static and read-only. </summary>
		// Token: 0x0400252A RID: 9514
		protected static readonly string StepNextButtonID = "StepNextButton";

		/// <summary>Retrieves the identifier for the Finish button. This field is static and read-only.</summary>
		// Token: 0x0400252B RID: 9515
		protected static readonly string FinishButtonID = "FinishButton";

		/// <summary>Retrieves the identifier for the Previous button on the <see cref="F:System.Web.UI.WebControls.WizardStepType.Finish" /> step. This field is static and read-only.</summary>
		// Token: 0x0400252C RID: 9516
		protected static readonly string FinishPreviousButtonID = "FinishPreviousButton";

		/// <summary>Retrieves the identifier for a custom Previous button. This field is static and read-only.</summary>
		// Token: 0x0400252D RID: 9517
		protected static readonly string CustomPreviousButtonID = "CustomPreviousButton";

		/// <summary>Retrieves the identifier for a custom Next button. This field is static and read-only.</summary>
		// Token: 0x0400252E RID: 9518
		protected static readonly string CustomNextButtonID = "CustomNextButton";

		/// <summary>Retrieves the identifier for a custom Finish button. This field is static and read-only.</summary>
		// Token: 0x0400252F RID: 9519
		protected static readonly string CustomFinishButtonID = "CustomFinishButton";

		/// <summary>Retrieves the identifier for the sidebar <see cref="T:System.Web.UI.WebControls.DataList" /> collection. This field is static and read-only.</summary>
		// Token: 0x04002530 RID: 9520
		protected static readonly string DataListID = "SideBarList";

		/// <summary>Retrieves the identifier that is associated with each of the sidebar buttons. This field is static and read-only. </summary>
		// Token: 0x04002531 RID: 9521
		protected static readonly string SideBarButtonID = "SideBarButton";

		// Token: 0x04002532 RID: 9522
		internal const string _customNavigationControls = "CustomNavigationControls";

		// Token: 0x04002533 RID: 9523
		private const string _templatedStepsID = "TemplatedWizardSteps";

		// Token: 0x04002534 RID: 9524
		private const string _multiViewID = "WizardMultiView";

		// Token: 0x04002535 RID: 9525
		private const string _customNavigationContainerIdPrefix = "__CustomNav";

		// Token: 0x04002536 RID: 9526
		private TableCell _sideBarTableCell;

		// Token: 0x04002537 RID: 9527
		private IWizardSideBarListControl _sideBarList;

		// Token: 0x04002538 RID: 9528
		private IButtonControl _commandSender;

		// Token: 0x04002539 RID: 9529
		private Dictionary<WizardStepBase, Wizard.BaseNavigationTemplateContainer> _customNavigationContainers;

		// Token: 0x0400253A RID: 9530
		private IDictionary _designModeState;

		// Token: 0x0400253B RID: 9531
		private Stack<int> _historyStack;

		// Token: 0x0400253C RID: 9532
		private List<TemplatedWizardStep> _templatedSteps;

		// Token: 0x0400253D RID: 9533
		private WizardStepCollection _wizardStepCollection;

		// Token: 0x0400253E RID: 9534
		private Wizard.WizardRenderingBase _rendering;

		// Token: 0x0400253F RID: 9535
		private bool _activeStepIndexSet;

		// Token: 0x04002540 RID: 9536
		private bool _displaySideBarDefault;

		// Token: 0x04002541 RID: 9537
		private bool _displaySideBar;

		// Token: 0x04002542 RID: 9538
		private bool? _isMacIE;

		// Token: 0x04002543 RID: 9539
		private bool _renderSideBarDataList;

		// Token: 0x04002544 RID: 9540
		private Style _cancelButtonStyle;

		// Token: 0x04002545 RID: 9541
		private Style _finishCompleteButtonStyle;

		// Token: 0x04002546 RID: 9542
		private Style _finishPreviousButtonStyle;

		// Token: 0x04002547 RID: 9543
		private Style _navigationButtonStyle;

		// Token: 0x04002548 RID: 9544
		private Style _sideBarButtonStyle;

		// Token: 0x04002549 RID: 9545
		private Style _startNextButtonStyle;

		// Token: 0x0400254A RID: 9546
		private Style _stepNextButtonStyle;

		// Token: 0x0400254B RID: 9547
		private Style _stepPreviousButtonStyle;

		// Token: 0x0400254C RID: 9548
		private TableItemStyle _headerStyle;

		// Token: 0x0400254D RID: 9549
		private TableItemStyle _navigationStyle;

		// Token: 0x0400254E RID: 9550
		private TableItemStyle _sideBarStyle;

		// Token: 0x0400254F RID: 9551
		private TableItemStyle _stepStyle;

		// Token: 0x04002550 RID: 9552
		private const bool _displaySideBarDefaultValue = true;

		// Token: 0x04002551 RID: 9553
		private const int _viewStateArrayLength = 15;

		// Token: 0x020009CB RID: 2507
		internal abstract class WizardRenderingBase
		{
			// Token: 0x17001DE6 RID: 7654
			// (get) Token: 0x06006C69 RID: 27753 RVA: 0x00183ACA File Offset: 0x00181CCA
			// (set) Token: 0x06006C6A RID: 27754 RVA: 0x00183AD2 File Offset: 0x00181CD2
			private protected Wizard Owner { protected get; private set; }

			// Token: 0x06006C6B RID: 27755 RVA: 0x00183ADB File Offset: 0x00181CDB
			protected WizardRenderingBase(Wizard wizard)
			{
				this.Owner = wizard;
			}

			// Token: 0x06006C6C RID: 27756
			public abstract void ApplyControlProperties();

			// Token: 0x06006C6D RID: 27757
			public abstract void CreateControlHierarchy();

			// Token: 0x06006C6E RID: 27758 RVA: 0x00183AEC File Offset: 0x00181CEC
			public virtual void SetDesignModeState(IDictionary dictionary)
			{
				if (this._startNavigationTemplateContainer != null)
				{
					dictionary[Wizard.StartNextButtonID] = this._startNavigationTemplateContainer.NextButton;
					dictionary[Wizard.CancelButtonID] = this._startNavigationTemplateContainer.CancelButton;
				}
				if (this._stepNavigationTemplateContainer != null)
				{
					dictionary[Wizard.StepNextButtonID] = this._stepNavigationTemplateContainer.NextButton;
					dictionary[Wizard.StepPreviousButtonID] = this._stepNavigationTemplateContainer.PreviousButton;
					dictionary[Wizard.CancelButtonID] = this._stepNavigationTemplateContainer.CancelButton;
				}
				if (this._finishNavigationTemplateContainer != null)
				{
					dictionary[Wizard.FinishPreviousButtonID] = this._finishNavigationTemplateContainer.PreviousButton;
					dictionary[Wizard.FinishButtonID] = this._finishNavigationTemplateContainer.FinishButton;
					dictionary[Wizard.CancelButtonID] = this._finishNavigationTemplateContainer.CancelButton;
				}
			}

			// Token: 0x06006C6F RID: 27759 RVA: 0x00183BC4 File Offset: 0x00181DC4
			protected void ApplyControlProperties_Sidebar()
			{
				if (this.Owner.SideBarEnabled)
				{
					this.Owner.SetStepsAndDataBindSideBarList(this.Owner._sideBarList);
					if (this.Owner.SideBarTemplate == null)
					{
						foreach (object obj in this.Owner._sideBarList.Items)
						{
							Control control = (Control)obj;
							WebControl webControl = control.FindControl(Wizard.SideBarButtonID) as WebControl;
							if (webControl != null)
							{
								webControl.MergeStyle(this.Owner._sideBarButtonStyle);
							}
						}
					}
				}
			}

			// Token: 0x06006C70 RID: 27760 RVA: 0x00183C78 File Offset: 0x00181E78
			protected void ApplyNavigationTemplateProperties()
			{
				if (this._finishNavigationTemplateContainer == null || this._startNavigationTemplateContainer == null || this._stepNavigationTemplateContainer == null)
				{
					return;
				}
				if (this.Owner.ActiveStepIndex >= this.Owner.WizardSteps.Count || this.Owner.ActiveStepIndex < 0)
				{
					return;
				}
				WizardStepType wizardStepType = this.SetActiveTemplates();
				bool flag = wizardStepType != WizardStepType.Finish || this.Owner.ActiveStepIndex != 0 || this.Owner.ActiveStep.StepType > WizardStepType.Auto;
				this.ApplyDefaultStartNavigationTemplateProperties();
				bool flag2 = true;
				int previousStepIndex = this.Owner.GetPreviousStepIndex(false);
				if (previousStepIndex >= 0)
				{
					flag2 = this.Owner.WizardSteps[previousStepIndex].AllowReturn;
				}
				this.ApplyDefaultFinishNavigationTemplateProperties(flag2);
				this.ApplyDefaultStepNavigationTemplateProperties(flag2);
				if (!flag)
				{
					Control control = this._finishNavigationTemplateContainer.PreviousButton as Control;
					if (control != null)
					{
						if (this.Owner.FinishNavigationTemplate == null)
						{
							control.Parent.Visible = false;
							return;
						}
						control.Visible = false;
					}
				}
			}

			// Token: 0x06006C71 RID: 27761 RVA: 0x00183D78 File Offset: 0x00181F78
			private void ApplyDefaultStepNavigationTemplateProperties(bool previousImageButtonVisible)
			{
				if (this.Owner.StepNavigationTemplate != null)
				{
					return;
				}
				Wizard.BaseNavigationTemplateContainer stepNavigationTemplateContainer = this._stepNavigationTemplateContainer;
				Wizard.NavigationTemplate defaultStepNavigationTemplate = this._defaultStepNavigationTemplate;
				if (this.Owner.DesignMode)
				{
					defaultStepNavigationTemplate.ResetButtonsVisibility();
				}
				stepNavigationTemplateContainer.PreviousButton = defaultStepNavigationTemplate.FirstButton;
				((Control)stepNavigationTemplateContainer.PreviousButton).Visible = true;
				stepNavigationTemplateContainer.NextButton = defaultStepNavigationTemplate.SecondButton;
				((Control)stepNavigationTemplateContainer.NextButton).Visible = true;
				stepNavigationTemplateContainer.CancelButton = defaultStepNavigationTemplate.CancelButton;
				Wizard.WizardRenderingBase.ApplyButtonProperties(stepNavigationTemplateContainer.NextButton, this.Owner.StepNextButtonText, this.Owner.StepNextButtonImageUrl);
				Wizard.WizardRenderingBase.ApplyButtonProperties(stepNavigationTemplateContainer.PreviousButton, this.Owner.StepPreviousButtonText, this.Owner.StepPreviousButtonImageUrl, previousImageButtonVisible);
				Wizard.WizardRenderingBase.ApplyButtonProperties(stepNavigationTemplateContainer.CancelButton, this.Owner.CancelButtonText, this.Owner.CancelButtonImageUrl);
				int previousStepIndex = this.Owner.GetPreviousStepIndex(false);
				if (previousStepIndex != -1 && !this.Owner.WizardSteps[previousStepIndex].AllowReturn)
				{
					((Control)stepNavigationTemplateContainer.PreviousButton).Visible = false;
				}
				this.Owner.SetCancelButtonVisibility(stepNavigationTemplateContainer);
				stepNavigationTemplateContainer.ApplyButtonStyle(this.Owner.FinishCompleteButtonStyle, this.Owner.StepPreviousButtonStyle, this.Owner.StepNextButtonStyle, this.Owner.CancelButtonStyle);
			}

			// Token: 0x06006C72 RID: 27762 RVA: 0x00183ED8 File Offset: 0x001820D8
			private void ApplyDefaultFinishNavigationTemplateProperties(bool previousImageButtonVisible)
			{
				if (this.Owner.FinishNavigationTemplate != null)
				{
					return;
				}
				Wizard.BaseNavigationTemplateContainer finishNavigationTemplateContainer = this._finishNavigationTemplateContainer;
				Wizard.NavigationTemplate defaultFinishNavigationTemplate = this._defaultFinishNavigationTemplate;
				if (this.Owner.DesignMode)
				{
					defaultFinishNavigationTemplate.ResetButtonsVisibility();
				}
				finishNavigationTemplateContainer.PreviousButton = defaultFinishNavigationTemplate.FirstButton;
				((Control)finishNavigationTemplateContainer.PreviousButton).Visible = true;
				finishNavigationTemplateContainer.FinishButton = defaultFinishNavigationTemplate.SecondButton;
				((Control)finishNavigationTemplateContainer.FinishButton).Visible = true;
				finishNavigationTemplateContainer.CancelButton = defaultFinishNavigationTemplate.CancelButton;
				finishNavigationTemplateContainer.FinishButton.CommandName = Wizard.MoveCompleteCommandName;
				Wizard.WizardRenderingBase.ApplyButtonProperties(finishNavigationTemplateContainer.FinishButton, this.Owner.FinishCompleteButtonText, this.Owner.FinishCompleteButtonImageUrl);
				Wizard.WizardRenderingBase.ApplyButtonProperties(finishNavigationTemplateContainer.PreviousButton, this.Owner.FinishPreviousButtonText, this.Owner.FinishPreviousButtonImageUrl, previousImageButtonVisible);
				Wizard.WizardRenderingBase.ApplyButtonProperties(finishNavigationTemplateContainer.CancelButton, this.Owner.CancelButtonText, this.Owner.CancelButtonImageUrl);
				int previousStepIndex = this.Owner.GetPreviousStepIndex(false);
				if (previousStepIndex != -1 && !this.Owner.WizardSteps[previousStepIndex].AllowReturn)
				{
					((Control)finishNavigationTemplateContainer.PreviousButton).Visible = false;
				}
				this.Owner.SetCancelButtonVisibility(finishNavigationTemplateContainer);
				finishNavigationTemplateContainer.ApplyButtonStyle(this.Owner.FinishCompleteButtonStyle, this.Owner.FinishPreviousButtonStyle, this.Owner.StepNextButtonStyle, this.Owner.CancelButtonStyle);
			}

			// Token: 0x06006C73 RID: 27763 RVA: 0x00184048 File Offset: 0x00182248
			private void ApplyDefaultStartNavigationTemplateProperties()
			{
				if (this.Owner.StartNavigationTemplate != null)
				{
					return;
				}
				Wizard.BaseNavigationTemplateContainer startNavigationTemplateContainer = this._startNavigationTemplateContainer;
				Wizard.NavigationTemplate defaultStartNavigationTemplate = this._defaultStartNavigationTemplate;
				if (this.Owner.DesignMode)
				{
					defaultStartNavigationTemplate.ResetButtonsVisibility();
				}
				startNavigationTemplateContainer.NextButton = defaultStartNavigationTemplate.SecondButton;
				((Control)startNavigationTemplateContainer.NextButton).Visible = true;
				startNavigationTemplateContainer.CancelButton = defaultStartNavigationTemplate.CancelButton;
				Wizard.WizardRenderingBase.ApplyButtonProperties(startNavigationTemplateContainer.NextButton, this.Owner.StartNextButtonText, this.Owner.StartNextButtonImageUrl);
				Wizard.WizardRenderingBase.ApplyButtonProperties(startNavigationTemplateContainer.CancelButton, this.Owner.CancelButtonText, this.Owner.CancelButtonImageUrl);
				this.Owner.SetCancelButtonVisibility(startNavigationTemplateContainer);
				startNavigationTemplateContainer.ApplyButtonStyle(this.Owner.FinishCompleteButtonStyle, this.Owner.StepPreviousButtonStyle, this.Owner.StartNextButtonStyle, this.Owner.CancelButtonStyle);
			}

			// Token: 0x06006C74 RID: 27764 RVA: 0x00184130 File Offset: 0x00182330
			protected virtual WizardStepType SetActiveTemplates()
			{
				WizardStepType stepType = this.Owner.GetStepType(this.Owner.ActiveStepIndex);
				this._startNavigationTemplateContainer.Visible = stepType == WizardStepType.Start;
				this._stepNavigationTemplateContainer.Visible = stepType == WizardStepType.Step;
				this._finishNavigationTemplateContainer.Visible = stepType == WizardStepType.Finish;
				if (stepType == WizardStepType.Complete)
				{
					this.OnlyShowCompleteStep();
				}
				return stepType;
			}

			// Token: 0x06006C75 RID: 27765 RVA: 0x0018418C File Offset: 0x0018238C
			private static void ApplyButtonProperties(IButtonControl button, string text, string imageUrl)
			{
				Wizard.WizardRenderingBase.ApplyButtonProperties(button, text, imageUrl, true);
			}

			// Token: 0x06006C76 RID: 27766 RVA: 0x00184198 File Offset: 0x00182398
			private static void ApplyButtonProperties(IButtonControl button, string text, string imageUrl, bool imageButtonVisible)
			{
				if (button == null)
				{
					return;
				}
				ImageButton imageButton = button as ImageButton;
				if (imageButton != null)
				{
					imageButton.ImageUrl = imageUrl;
					imageButton.AlternateText = text;
					imageButton.Visible = imageButtonVisible;
					return;
				}
				button.Text = text;
			}

			// Token: 0x06006C77 RID: 27767
			public abstract void OnlyShowCompleteStep();

			// Token: 0x06006C78 RID: 27768 RVA: 0x001841D0 File Offset: 0x001823D0
			protected void ApplyCustomNavigationTemplateProperties()
			{
				foreach (Wizard.BaseNavigationTemplateContainer baseNavigationTemplateContainer in this.Owner.CustomNavigationContainers.Values)
				{
					baseNavigationTemplateContainer.Visible = false;
				}
				if (this.Owner.ShowCustomNavigationTemplate)
				{
					Wizard.BaseNavigationTemplateContainer baseNavigationTemplateContainer2 = this.Owner._customNavigationContainers[this.Owner.ActiveStep];
					baseNavigationTemplateContainer2.Visible = true;
					this._startNavigationTemplateContainer.Visible = false;
					this._stepNavigationTemplateContainer.Visible = false;
					this._finishNavigationTemplateContainer.Visible = false;
				}
			}

			// Token: 0x06006C79 RID: 27769 RVA: 0x00184284 File Offset: 0x00182484
			protected void CreateControlHierarchy_CleanUpOldSideBarList(IWizardSideBarListControl sideBarList)
			{
				if (sideBarList != null)
				{
					sideBarList.ItemCommand -= this.Owner.DataListItemCommand;
					sideBarList.ItemDataBound -= this.Owner.DataListItemDataBound;
				}
			}

			// Token: 0x06006C7A RID: 27770 RVA: 0x001842B8 File Offset: 0x001824B8
			protected IWizardSideBarListControl CreateControlHierarchy_SetUpSideBarList(Control sideBarContainer)
			{
				IWizardSideBarListControl wizardSideBarListControl = sideBarContainer.FindControl(Wizard.DataListID) as IWizardSideBarListControl;
				if (wizardSideBarListControl != null)
				{
					wizardSideBarListControl.ItemCommand += this.Owner.DataListItemCommand;
					wizardSideBarListControl.ItemDataBound += this.Owner.DataListItemDataBound;
					if (this.Owner.DesignMode)
					{
						((IControlDesignerAccessor)wizardSideBarListControl).GetDesignModeState()["EnableDesignTimeDataBinding"] = true;
					}
					this.Owner.SetStepsAndDataBindSideBarList(wizardSideBarListControl);
				}
				else if (!this.Owner.DesignMode)
				{
					throw new InvalidOperationException(SR.GetString("Wizard_DataList_Not_Found", new object[] { Wizard.DataListID }));
				}
				return wizardSideBarListControl;
			}

			// Token: 0x06006C7B RID: 27771 RVA: 0x0018436C File Offset: 0x0018256C
			protected void CreateNavigationControlHierarchy(Control container)
			{
				container.Controls.Clear();
				this.Owner.CustomNavigationContainers.Clear();
				this.Owner.CreateCustomNavigationTemplates();
				foreach (Wizard.BaseNavigationTemplateContainer baseNavigationTemplateContainer in this.Owner.CustomNavigationContainers.Values)
				{
					container.Controls.Add(baseNavigationTemplateContainer);
				}
				this.CreateStartNavigationTemplate(container);
				this.CreateFinishNavigationTemplate(container);
				this.CreateStepNavigationTemplate(container);
			}

			// Token: 0x06006C7C RID: 27772 RVA: 0x0018440C File Offset: 0x0018260C
			private void CreateStartNavigationTemplate(Control container)
			{
				ITemplate template = this.Owner.StartNavigationTemplate;
				this._startNavigationTemplateContainer = new Wizard.StartNavigationTemplateContainer(this.Owner);
				this._startNavigationTemplateContainer.ID = "StartNavigationTemplateContainerID";
				if (template == null)
				{
					this._startNavigationTemplateContainer.EnableViewState = false;
					this._defaultStartNavigationTemplate = Wizard.NavigationTemplate.GetDefaultStartNavigationTemplate(this.Owner);
					template = this._defaultStartNavigationTemplate;
				}
				else
				{
					this._startNavigationTemplateContainer.SetEnableTheming();
				}
				template.InstantiateIn(this._startNavigationTemplateContainer);
				container.Controls.Add(this._startNavigationTemplateContainer);
			}

			// Token: 0x06006C7D RID: 27773 RVA: 0x00184498 File Offset: 0x00182698
			private void CreateStepNavigationTemplate(Control container)
			{
				ITemplate template = this.Owner.StepNavigationTemplate;
				this._stepNavigationTemplateContainer = new Wizard.StepNavigationTemplateContainer(this.Owner);
				this._stepNavigationTemplateContainer.ID = "StepNavigationTemplateContainerID";
				if (template == null)
				{
					this._stepNavigationTemplateContainer.EnableViewState = false;
					this._defaultStepNavigationTemplate = Wizard.NavigationTemplate.GetDefaultStepNavigationTemplate(this.Owner);
					template = this._defaultStepNavigationTemplate;
				}
				else
				{
					this._stepNavigationTemplateContainer.SetEnableTheming();
				}
				template.InstantiateIn(this._stepNavigationTemplateContainer);
				container.Controls.Add(this._stepNavigationTemplateContainer);
			}

			// Token: 0x06006C7E RID: 27774 RVA: 0x00184524 File Offset: 0x00182724
			private void CreateFinishNavigationTemplate(Control container)
			{
				ITemplate template = this.Owner.FinishNavigationTemplate;
				this._finishNavigationTemplateContainer = new Wizard.FinishNavigationTemplateContainer(this.Owner);
				this._finishNavigationTemplateContainer.ID = "FinishNavigationTemplateContainerID";
				if (template == null)
				{
					this._finishNavigationTemplateContainer.EnableViewState = false;
					this._defaultFinishNavigationTemplate = Wizard.NavigationTemplate.GetDefaultFinishNavigationTemplate(this.Owner);
					template = this._defaultFinishNavigationTemplate;
				}
				else
				{
					this._finishNavigationTemplateContainer.SetEnableTheming();
				}
				template.InstantiateIn(this._finishNavigationTemplateContainer);
				container.Controls.Add(this._finishNavigationTemplateContainer);
			}

			// Token: 0x040039B6 RID: 14774
			private const string _startNavigationTemplateContainerID = "StartNavigationTemplateContainerID";

			// Token: 0x040039B7 RID: 14775
			private const string _stepNavigationTemplateContainerID = "StepNavigationTemplateContainerID";

			// Token: 0x040039B8 RID: 14776
			private const string _finishNavigationTemplateContainerID = "FinishNavigationTemplateContainerID";

			// Token: 0x040039B9 RID: 14777
			private Wizard.NavigationTemplate _defaultStartNavigationTemplate;

			// Token: 0x040039BA RID: 14778
			private Wizard.NavigationTemplate _defaultStepNavigationTemplate;

			// Token: 0x040039BB RID: 14779
			private Wizard.NavigationTemplate _defaultFinishNavigationTemplate;

			// Token: 0x040039BC RID: 14780
			protected Wizard.BaseNavigationTemplateContainer _finishNavigationTemplateContainer;

			// Token: 0x040039BD RID: 14781
			protected Wizard.BaseNavigationTemplateContainer _startNavigationTemplateContainer;

			// Token: 0x040039BE RID: 14782
			protected Wizard.BaseNavigationTemplateContainer _stepNavigationTemplateContainer;
		}

		// Token: 0x020009CC RID: 2508
		internal class LayoutTemplateWizardRendering : Wizard.WizardRenderingBase
		{
			// Token: 0x06006C7F RID: 27775 RVA: 0x001845AF File Offset: 0x001827AF
			public LayoutTemplateWizardRendering(Wizard wizard)
				: base(wizard)
			{
			}

			// Token: 0x06006C80 RID: 27776 RVA: 0x001845B8 File Offset: 0x001827B8
			public override void ApplyControlProperties()
			{
				this.ApplyControlProperties_Header();
				base.ApplyControlProperties_Sidebar();
				this.ApplyControlProperties_Navigation();
			}

			// Token: 0x06006C81 RID: 27777 RVA: 0x001845CC File Offset: 0x001827CC
			private void ApplyControlProperties_Navigation()
			{
				base.ApplyNavigationTemplateProperties();
				base.ApplyCustomNavigationTemplateProperties();
			}

			// Token: 0x06006C82 RID: 27778 RVA: 0x001845DC File Offset: 0x001827DC
			private void ApplyControlProperties_Header()
			{
				if (base.Owner.HeaderTemplate != null)
				{
					return;
				}
				if (this._headerLiteral != null)
				{
					this._headerLiteral.Text = base.Owner.HeaderText;
					return;
				}
				if (!string.IsNullOrEmpty(base.Owner.HeaderText))
				{
					throw new InvalidOperationException(SR.GetString("Wizard_Header_Placeholder_Must_Be_Specified_For_HeaderText", new object[]
					{
						base.Owner.ID,
						Wizard.HeaderPlaceholderId
					}));
				}
			}

			// Token: 0x06006C83 RID: 27779 RVA: 0x00184654 File Offset: 0x00182854
			public override void OnlyShowCompleteStep()
			{
				this._layoutContainer.ControlToRender = base.Owner.MultiView;
			}

			// Token: 0x06006C84 RID: 27780 RVA: 0x0018466C File Offset: 0x0018286C
			public override void CreateControlHierarchy()
			{
				this._layoutContainer = new Wizard.LayoutTemplateWizardRendering.WizardContainer();
				base.Owner.LayoutTemplate.InstantiateIn(this._layoutContainer);
				using (new Wizard.WizardControlCollectionModifier(base.Owner))
				{
					base.Owner.Controls.Add(this._layoutContainer);
				}
				this.CreateControlHierarchy_Header(this._layoutContainer);
				this.CreateControlHierarchy_SideBar(this._layoutContainer);
				this.CreateControlHierarchy_WizardStep(this._layoutContainer);
				this.CreateControlHierarchy_Navigation(this._layoutContainer);
			}

			// Token: 0x06006C85 RID: 27781 RVA: 0x00184708 File Offset: 0x00182908
			private void CreateControlHierarchy_Navigation(Control layoutContainer)
			{
				Control control = layoutContainer.FindControl(Wizard.NavigationPlaceholderId);
				if (control == null)
				{
					throw new InvalidOperationException(SR.GetString("Wizard_Navigation_Placeholder_Must_Be_Specified", new object[]
					{
						base.Owner.ID,
						Wizard.NavigationPlaceholderId
					}));
				}
				Control control2 = new Control();
				Wizard.LayoutTemplateWizardRendering.ReplacePlaceholderWithControl(layoutContainer, control, control2);
				base.CreateNavigationControlHierarchy(control2);
			}

			// Token: 0x06006C86 RID: 27782 RVA: 0x00184768 File Offset: 0x00182968
			private void CreateControlHierarchy_Header(Control layoutContainer)
			{
				Control control = layoutContainer.FindControl(Wizard.HeaderPlaceholderId);
				if (base.Owner.HeaderTemplate == null)
				{
					if (control != null)
					{
						this._headerLiteral = new Literal();
						Wizard.LayoutTemplateWizardRendering.ReplacePlaceholderWithControl(layoutContainer, control, this._headerLiteral);
					}
					return;
				}
				if (control == null)
				{
					throw new InvalidOperationException(SR.GetString("Wizard_Header_Placeholder_Must_Be_Specified_For_HeaderTemplate", new object[]
					{
						base.Owner.ID,
						Wizard.HeaderPlaceholderId
					}));
				}
				Wizard.LayoutTemplateWizardRendering.ReplacePlaceholderWithTemplateInstance(layoutContainer, control, base.Owner.HeaderTemplate);
			}

			// Token: 0x06006C87 RID: 27783 RVA: 0x001847EC File Offset: 0x001829EC
			private void CreateControlHierarchy_SideBar(Control layoutContainer)
			{
				if (!base.Owner.DisplaySideBar)
				{
					return;
				}
				Control control = layoutContainer.FindControl(Wizard.SideBarPlaceholderId);
				if (control == null)
				{
					throw new InvalidOperationException(SR.GetString("Wizard_Sidebar_Placeholder_Must_Be_Specified", new object[]
					{
						base.Owner.ID,
						Wizard.SideBarPlaceholderId
					}));
				}
				ITemplate template = base.Owner.SideBarTemplate ?? base.Owner.CreateDefaultSideBarTemplate();
				Wizard.LayoutTemplateWizardRendering.ReplacePlaceholderWithTemplateInstance(layoutContainer, control, template);
				base.CreateControlHierarchy_CleanUpOldSideBarList(base.Owner.SideBarList);
				base.Owner._sideBarList = base.CreateControlHierarchy_SetUpSideBarList(layoutContainer);
			}

			// Token: 0x06006C88 RID: 27784 RVA: 0x00184888 File Offset: 0x00182A88
			private void CreateControlHierarchy_WizardStep(Control layoutContainer)
			{
				Control control = layoutContainer.FindControl(Wizard.WizardStepPlaceholderId);
				if (control == null)
				{
					throw new InvalidOperationException(SR.GetString("Wizard_Step_Placeholder_Must_Be_Specified", new object[]
					{
						base.Owner.ID,
						Wizard.WizardStepPlaceholderId
					}));
				}
				Wizard.LayoutTemplateWizardRendering.ReplacePlaceholderWithControl(layoutContainer, control, base.Owner.MultiView);
			}

			// Token: 0x06006C89 RID: 27785 RVA: 0x001848E4 File Offset: 0x00182AE4
			private static void ReplacePlaceholderWithTemplateInstance(Control targetContainer, Control placeholder, ITemplate template)
			{
				Control control = new Control();
				template.InstantiateIn(control);
				Wizard.LayoutTemplateWizardRendering.ReplacePlaceholderWithControl(targetContainer, placeholder, control);
			}

			// Token: 0x06006C8A RID: 27786 RVA: 0x00184908 File Offset: 0x00182B08
			private static void ReplacePlaceholderWithControl(Control targetContainer, Control placeholder, Control replacement)
			{
				int num = targetContainer.Controls.IndexOf(placeholder);
				targetContainer.Controls.RemoveAt(num);
				targetContainer.Controls.AddAt(num, replacement);
			}

			// Token: 0x040039C0 RID: 14784
			private Literal _headerLiteral;

			// Token: 0x040039C1 RID: 14785
			private Wizard.LayoutTemplateWizardRendering.WizardContainer _layoutContainer;

			// Token: 0x02000A90 RID: 2704
			internal class WizardContainer : WebControl
			{
				// Token: 0x17001E4A RID: 7754
				// (get) Token: 0x06006F4B RID: 28491 RVA: 0x0018C352 File Offset: 0x0018A552
				// (set) Token: 0x06006F4C RID: 28492 RVA: 0x0018C35A File Offset: 0x0018A55A
				internal Control ControlToRender { get; set; }

				// Token: 0x06006F4D RID: 28493 RVA: 0x0018C363 File Offset: 0x0018A563
				protected internal override void Render(HtmlTextWriter writer)
				{
					if (this.ControlToRender == null)
					{
						this.RenderChildren(writer);
						return;
					}
					this.ControlToRender.Render(writer);
				}
			}
		}

		// Token: 0x020009CD RID: 2509
		internal class TableWizardRendering : Wizard.WizardRenderingBase
		{
			// Token: 0x06006C8B RID: 27787 RVA: 0x001845AF File Offset: 0x001827AF
			public TableWizardRendering(Wizard wizard)
				: base(wizard)
			{
			}

			// Token: 0x17001DE7 RID: 7655
			// (get) Token: 0x06006C8C RID: 27788 RVA: 0x0018493B File Offset: 0x00182B3B
			private TableCell NavigationTableCell
			{
				get
				{
					if (this._navigationTableCell == null)
					{
						this._navigationTableCell = new TableCell();
					}
					return this._navigationTableCell;
				}
			}

			// Token: 0x06006C8D RID: 27789 RVA: 0x00184958 File Offset: 0x00182B58
			public override void ApplyControlProperties()
			{
				if (!base.Owner.DesignMode && (base.Owner.ActiveStepIndex < 0 || base.Owner.ActiveStepIndex >= base.Owner.WizardSteps.Count || base.Owner.WizardSteps.Count == 0))
				{
					return;
				}
				if (base.Owner.SideBarEnabled && base.Owner._sideBarStyle != null)
				{
					base.Owner._sideBarTableCell.ApplyStyle(base.Owner._sideBarStyle);
				}
				this.ApplyControlProperties_Header();
				this.ApplyControlProperties_WizardSteps();
				this.ApplyControlProperties_Navigation();
				base.ApplyControlProperties_Sidebar();
				if (this._renderTable != null)
				{
					Util.CopyBaseAttributesToInnerControl(base.Owner, this._renderTable);
					if (base.Owner.ControlStyleCreated)
					{
						this._renderTable.ApplyStyle(base.Owner.ControlStyle);
					}
					else
					{
						this._renderTable.CellSpacing = 0;
						this._renderTable.CellPadding = 0;
					}
					if (!base.Owner.DesignMode && base.Owner.IsMacIE5 && (!base.Owner.ControlStyleCreated || base.Owner.ControlStyle.Height == Unit.Empty))
					{
						this._renderTable.ControlStyle.Height = Unit.Pixel(1);
					}
				}
				if (!base.Owner.DesignMode && this._navigationTableCell != null && base.Owner.IsMacIE5)
				{
					this._navigationTableCell.ControlStyle.Height = Unit.Pixel(1);
				}
			}

			// Token: 0x06006C8E RID: 27790 RVA: 0x00184AE8 File Offset: 0x00182CE8
			private void ApplyControlProperties_Navigation()
			{
				base.ApplyNavigationTemplateProperties();
				base.ApplyCustomNavigationTemplateProperties();
				if (this._navigationTableCell != null)
				{
					this.NavigationTableCell.HorizontalAlign = HorizontalAlign.Right;
					if (base.Owner._navigationStyle != null)
					{
						if (!base.Owner.DesignMode && base.Owner.IsMacIE5 && base.Owner._navigationStyle.Height == Unit.Empty)
						{
							base.Owner._navigationStyle.Height = Unit.Pixel(1);
						}
						this._navigationTableCell.ApplyStyle(base.Owner._navigationStyle);
					}
				}
				if (base.Owner.ShowCustomNavigationTemplate)
				{
					this._navigationRow.Visible = true;
				}
			}

			// Token: 0x06006C8F RID: 27791 RVA: 0x00184BA0 File Offset: 0x00182DA0
			private void ApplyControlProperties_WizardSteps()
			{
				if (this._stepTableCell != null && base.Owner._stepStyle != null)
				{
					if (!base.Owner.DesignMode && base.Owner.IsMacIE5 && base.Owner._stepStyle.Height == Unit.Empty)
					{
						base.Owner._stepStyle.Height = Unit.Pixel(1);
					}
					this._stepTableCell.ApplyStyle(base.Owner._stepStyle);
				}
			}

			// Token: 0x06006C90 RID: 27792 RVA: 0x00184C24 File Offset: 0x00182E24
			private void ApplyControlProperties_Header()
			{
				if (this._headerTableRow != null)
				{
					if (base.Owner.HeaderTemplate == null && string.IsNullOrEmpty(base.Owner.HeaderText))
					{
						this._headerTableRow.Visible = false;
						return;
					}
					this._headerTableCell.ApplyStyle(base.Owner._headerStyle);
					if (base.Owner.HeaderTemplate != null)
					{
						if (this._titleLiteral != null)
						{
							this._titleLiteral.Visible = false;
							return;
						}
					}
					else if (this._titleLiteral != null)
					{
						this._titleLiteral.Text = base.Owner.HeaderText;
					}
				}
			}

			// Token: 0x06006C91 RID: 27793 RVA: 0x00184CC0 File Offset: 0x00182EC0
			protected override WizardStepType SetActiveTemplates()
			{
				WizardStepType wizardStepType = base.SetActiveTemplates();
				if (wizardStepType != WizardStepType.Complete && base.Owner._sideBarTableCell != null)
				{
					base.Owner._sideBarTableCell.Visible = base.Owner.SideBarEnabled && base.Owner._renderSideBarDataList;
				}
				return wizardStepType;
			}

			// Token: 0x06006C92 RID: 27794 RVA: 0x00184D11 File Offset: 0x00182F11
			public override void OnlyShowCompleteStep()
			{
				if (this._headerTableRow != null)
				{
					this._headerTableRow.Visible = false;
				}
				if (base.Owner._sideBarTableCell != null)
				{
					base.Owner._sideBarTableCell.Visible = false;
				}
				this._navigationRow.Visible = false;
			}

			// Token: 0x06006C93 RID: 27795 RVA: 0x00184D54 File Offset: 0x00182F54
			public override void CreateControlHierarchy()
			{
				Table table;
				if (base.Owner.DisplaySideBar)
				{
					table = this.CreateControlHierarchy_CreateLayoutWithSideBar();
				}
				else
				{
					table = this.CreateControlHierarchy_CreateLayoutWithoutSideBar();
				}
				this.CreateControlHierarchy_CreateHeaderArea(table);
				this.CreateControlHierarchy_CreateStepArea(table);
				this.CreateControlHierarchy_CreateNavigationArea(table);
			}

			// Token: 0x06006C94 RID: 27796 RVA: 0x00184D95 File Offset: 0x00182F95
			private void CreateControlHierarchy_CreateNavigationArea(Table mainContentTable)
			{
				this._navigationRow = new TableRow();
				mainContentTable.Controls.Add(this._navigationRow);
				this._navigationRow.Controls.Add(this.NavigationTableCell);
				base.CreateNavigationControlHierarchy(this.NavigationTableCell);
			}

			// Token: 0x06006C95 RID: 27797 RVA: 0x00184DD8 File Offset: 0x00182FD8
			private void CreateControlHierarchy_CreateStepArea(Table mainContentTable)
			{
				TableRow tableRow = new TableRow
				{
					Height = Unit.Percentage(100.0)
				};
				mainContentTable.Controls.Add(tableRow);
				this._stepTableCell = new TableCell();
				tableRow.Controls.Add(this._stepTableCell);
				this._stepTableCell.Controls.Add(base.Owner.MultiView);
				base.Owner.InstantiateStepContentTemplates();
			}

			// Token: 0x06006C96 RID: 27798 RVA: 0x00184E50 File Offset: 0x00183050
			private void CreateControlHierarchy_CreateHeaderArea(Table mainContentTable)
			{
				this._headerTableRow = new TableRow();
				mainContentTable.Controls.Add(this._headerTableRow);
				this._headerTableCell = new Wizard.InternalTableCell(base.Owner)
				{
					ID = "HeaderContainer"
				};
				if (base.Owner.HeaderTemplate != null)
				{
					this._headerTableCell.EnableTheming = base.Owner.EnableTheming;
					base.Owner.HeaderTemplate.InstantiateIn(this._headerTableCell);
				}
				else
				{
					this._titleLiteral = new LiteralControl();
					this._headerTableCell.Controls.Add(this._titleLiteral);
				}
				this._headerTableRow.Controls.Add(this._headerTableCell);
			}

			// Token: 0x06006C97 RID: 27799 RVA: 0x00184F08 File Offset: 0x00183108
			private Table CreateControlHierarchy_CreateLayoutWithoutSideBar()
			{
				Wizard.WizardChildTable wizardChildTable = new Wizard.WizardChildTable(base.Owner)
				{
					EnableTheming = false
				};
				using (new Wizard.WizardControlCollectionModifier(base.Owner))
				{
					base.Owner.Controls.Add(wizardChildTable);
				}
				this._renderTable = wizardChildTable;
				return wizardChildTable;
			}

			// Token: 0x06006C98 RID: 27800 RVA: 0x00184F6C File Offset: 0x0018316C
			private Table CreateControlHierarchy_CreateLayoutWithSideBar()
			{
				Table table = new Wizard.WizardChildTable(base.Owner)
				{
					EnableTheming = false
				};
				TableRow tableRow = new TableRow();
				table.Controls.Add(tableRow);
				TableCell tableCell = base.Owner._sideBarTableCell ?? this.CreateControlHierarchy_CreateSideBarTableCell();
				tableRow.Controls.Add(tableCell);
				base.Owner._sideBarTableCell = tableCell;
				base.Owner._renderSideBarDataList = false;
				TableCell tableCell2 = new TableCell
				{
					Height = Unit.Percentage(100.0)
				};
				tableRow.Controls.Add(tableCell2);
				WizardDefaultInnerTable wizardDefaultInnerTable = new WizardDefaultInnerTable
				{
					CellSpacing = 0,
					Height = Unit.Percentage(100.0),
					Width = Unit.Percentage(100.0)
				};
				tableCell2.Controls.Add(wizardDefaultInnerTable);
				if (!base.Owner.DesignMode && base.Owner.IsMacIE5)
				{
					tableCell2.Height = Unit.Pixel(1);
				}
				using (new Wizard.WizardControlCollectionModifier(base.Owner))
				{
					base.Owner.Controls.Add(table);
				}
				base.CreateControlHierarchy_CleanUpOldSideBarList(base.Owner.SideBarList);
				base.Owner._sideBarList = base.CreateControlHierarchy_SetUpSideBarList(base.Owner._sideBarTableCell);
				this._renderTable = table;
				return wizardDefaultInnerTable;
			}

			// Token: 0x06006C99 RID: 27801 RVA: 0x001850DC File Offset: 0x001832DC
			private TableCell CreateControlHierarchy_CreateSideBarTableCell()
			{
				TableCell tableCell = new Wizard.AccessibleTableCell(base.Owner)
				{
					ID = "SideBarContainer",
					Height = Unit.Percentage(100.0)
				};
				ITemplate template = base.Owner.SideBarTemplate;
				if (template == null)
				{
					tableCell.EnableViewState = false;
					template = base.Owner.CreateDefaultSideBarTemplate();
				}
				else
				{
					tableCell.EnableTheming = base.Owner.EnableTheming;
				}
				template.InstantiateIn(tableCell);
				return tableCell;
			}

			// Token: 0x06006C9A RID: 27802 RVA: 0x00185151 File Offset: 0x00183351
			public override void SetDesignModeState(IDictionary dictionary)
			{
				base.SetDesignModeState(dictionary);
				dictionary["StepTableCell"] = this._stepTableCell;
			}

			// Token: 0x040039C2 RID: 14786
			private const string _headerCellID = "HeaderContainer";

			// Token: 0x040039C3 RID: 14787
			private const string _sideBarCellID = "SideBarContainer";

			// Token: 0x040039C4 RID: 14788
			private const string _stepTableCellID = "StepTableCell";

			// Token: 0x040039C5 RID: 14789
			private TableCell _headerTableCell;

			// Token: 0x040039C6 RID: 14790
			private TableRow _headerTableRow;

			// Token: 0x040039C7 RID: 14791
			private TableRow _navigationRow;

			// Token: 0x040039C8 RID: 14792
			private TableCell _navigationTableCell;

			// Token: 0x040039C9 RID: 14793
			private Table _renderTable;

			// Token: 0x040039CA RID: 14794
			private TableCell _stepTableCell;

			// Token: 0x040039CB RID: 14795
			private LiteralControl _titleLiteral;
		}

		// Token: 0x020009CE RID: 2510
		private class WizardControlCollection : ControlCollection
		{
			// Token: 0x06006C9B RID: 27803 RVA: 0x0018516B File Offset: 0x0018336B
			public WizardControlCollection(Wizard wizard)
				: base(wizard)
			{
				if (!wizard.DesignMode)
				{
					base.SetCollectionReadOnly("Wizard_Cannot_Modify_ControlCollection");
				}
			}
		}

		// Token: 0x020009CF RID: 2511
		private class WizardControlCollectionModifier : IDisposable
		{
			// Token: 0x06006C9C RID: 27804 RVA: 0x00185188 File Offset: 0x00183388
			public WizardControlCollectionModifier(Wizard wizard)
			{
				this._wizard = wizard;
				if (!this._wizard.DesignMode)
				{
					this._controls = this._wizard.Controls;
					this._originalError = this._controls.SetCollectionReadOnly(null);
				}
			}

			// Token: 0x06006C9D RID: 27805 RVA: 0x001851C7 File Offset: 0x001833C7
			void IDisposable.Dispose()
			{
				if (!this._wizard.DesignMode)
				{
					this._controls.SetCollectionReadOnly(this._originalError);
				}
			}

			// Token: 0x040039CC RID: 14796
			private Wizard _wizard;

			// Token: 0x040039CD RID: 14797
			private ControlCollection _controls;

			// Token: 0x040039CE RID: 14798
			private string _originalError;
		}

		// Token: 0x020009D0 RID: 2512
		[SupportsEventValidation]
		private class WizardChildTable : ChildTable
		{
			// Token: 0x06006C9E RID: 27806 RVA: 0x001851E8 File Offset: 0x001833E8
			internal WizardChildTable(Wizard owner)
			{
				this._owner = owner;
			}

			// Token: 0x06006C9F RID: 27807 RVA: 0x001851F7 File Offset: 0x001833F7
			protected override bool OnBubbleEvent(object source, EventArgs args)
			{
				return this._owner.OnBubbleEvent(source, args);
			}

			// Token: 0x040039CF RID: 14799
			private Wizard _owner;
		}

		// Token: 0x020009D1 RID: 2513
		private enum WizardTemplateType
		{
			// Token: 0x040039D1 RID: 14801
			StartNavigationTemplate,
			// Token: 0x040039D2 RID: 14802
			StepNavigationTemplate,
			// Token: 0x040039D3 RID: 14803
			FinishNavigationTemplate
		}

		// Token: 0x020009D2 RID: 2514
		private sealed class NavigationTemplate : ITemplate
		{
			// Token: 0x06006CA0 RID: 27808 RVA: 0x00185206 File Offset: 0x00183406
			internal static Wizard.NavigationTemplate GetDefaultStartNavigationTemplate(Wizard wizard)
			{
				return new Wizard.NavigationTemplate(wizard, Wizard.WizardTemplateType.StartNavigationTemplate, true, null, "StartNext", "Cancel");
			}

			// Token: 0x06006CA1 RID: 27809 RVA: 0x0018521B File Offset: 0x0018341B
			internal static Wizard.NavigationTemplate GetDefaultStepNavigationTemplate(Wizard wizard)
			{
				return new Wizard.NavigationTemplate(wizard, Wizard.WizardTemplateType.StepNavigationTemplate, false, "StepPrevious", "StepNext", "Cancel");
			}

			// Token: 0x06006CA2 RID: 27810 RVA: 0x00185234 File Offset: 0x00183434
			internal static Wizard.NavigationTemplate GetDefaultFinishNavigationTemplate(Wizard wizard)
			{
				return new Wizard.NavigationTemplate(wizard, Wizard.WizardTemplateType.FinishNavigationTemplate, false, "FinishPrevious", "Finish", "Cancel");
			}

			// Token: 0x06006CA3 RID: 27811 RVA: 0x00185250 File Offset: 0x00183450
			internal void ResetButtonsVisibility()
			{
				for (int i = 0; i < 3; i++)
				{
					for (int j = 0; j < 3; j++)
					{
						Control control = this._buttons[i][j] as Control;
						if (control != null)
						{
							control.Visible = false;
						}
					}
				}
			}

			// Token: 0x06006CA4 RID: 27812 RVA: 0x00185290 File Offset: 0x00183490
			private NavigationTemplate(Wizard wizard, Wizard.WizardTemplateType templateType, bool button1CausesValidation, string label1ID, string label2ID, string label3ID)
			{
				this._wizard = wizard;
				this._button1ID = label1ID;
				this._button2ID = label2ID;
				this._button3ID = label3ID;
				this._templateType = templateType;
				this._buttons = new IButtonControl[3][];
				this._buttons[0] = new IButtonControl[3];
				this._buttons[1] = new IButtonControl[3];
				this._buttons[2] = new IButtonControl[3];
				this._button1CausesValidation = button1CausesValidation;
			}

			// Token: 0x06006CA5 RID: 27813 RVA: 0x00185308 File Offset: 0x00183508
			void ITemplate.InstantiateIn(Control container)
			{
				Table table = new WizardDefaultInnerTable();
				table.CellSpacing = 5;
				table.CellPadding = 5;
				container.Controls.Add(table);
				this._row = new TableRow();
				table.Rows.Add(this._row);
				if (this._button1ID != null)
				{
					this.CreateButtonControl(this._buttons[0], this._button1ID, this._button1CausesValidation, Wizard.MovePreviousCommandName);
				}
				if (this._button2ID != null)
				{
					this.CreateButtonControl(this._buttons[1], this._button2ID, true, (this._templateType == Wizard.WizardTemplateType.FinishNavigationTemplate) ? Wizard.MoveCompleteCommandName : Wizard.MoveNextCommandName);
				}
				this.CreateButtonControl(this._buttons[2], this._button3ID, false, Wizard.CancelCommandName);
			}

			// Token: 0x06006CA6 RID: 27814 RVA: 0x0017DB2D File Offset: 0x0017BD2D
			private void OnPreRender(object source, EventArgs e)
			{
				((ImageButton)source).Visible = false;
			}

			// Token: 0x06006CA7 RID: 27815 RVA: 0x001853C8 File Offset: 0x001835C8
			private void CreateButtonControl(IButtonControl[] buttons, string id, bool causesValidation, string commandName)
			{
				LinkButton linkButton = new LinkButton();
				linkButton.CausesValidation = causesValidation;
				linkButton.ID = id + "LinkButton";
				linkButton.Visible = false;
				linkButton.CommandName = commandName;
				linkButton.TabIndex = this._wizard.TabIndex;
				this._wizard.RegisterCommandEvents(linkButton);
				buttons[0] = linkButton;
				ImageButton imageButton = new ImageButton();
				imageButton.CausesValidation = causesValidation;
				imageButton.ID = id + "ImageButton";
				imageButton.Visible = true;
				imageButton.CommandName = commandName;
				imageButton.TabIndex = this._wizard.TabIndex;
				this._wizard.RegisterCommandEvents(imageButton);
				imageButton.PreRender += this.OnPreRender;
				buttons[1] = imageButton;
				Button button = new Button();
				button.CausesValidation = causesValidation;
				button.ID = id + "Button";
				button.Visible = false;
				button.CommandName = commandName;
				button.TabIndex = this._wizard.TabIndex;
				this._wizard.RegisterCommandEvents(button);
				buttons[2] = button;
				TableCell tableCell = new TableCell();
				tableCell.HorizontalAlign = HorizontalAlign.Right;
				this._row.Cells.Add(tableCell);
				tableCell.Controls.Add(linkButton);
				tableCell.Controls.Add(imageButton);
				tableCell.Controls.Add(button);
			}

			// Token: 0x17001DE8 RID: 7656
			// (get) Token: 0x06006CA8 RID: 27816 RVA: 0x00185514 File Offset: 0x00183714
			internal IButtonControl FirstButton
			{
				get
				{
					ButtonType buttonType = ButtonType.Button;
					switch (this._templateType)
					{
					case Wizard.WizardTemplateType.StartNavigationTemplate:
						goto IL_0037;
					case Wizard.WizardTemplateType.StepNavigationTemplate:
						buttonType = this._wizard.StepPreviousButtonType;
						goto IL_0037;
					}
					buttonType = this._wizard.FinishPreviousButtonType;
					IL_0037:
					return this.GetButtonBasedOnType(0, buttonType);
				}
			}

			// Token: 0x17001DE9 RID: 7657
			// (get) Token: 0x06006CA9 RID: 27817 RVA: 0x00185560 File Offset: 0x00183760
			internal IButtonControl SecondButton
			{
				get
				{
					ButtonType buttonType;
					switch (this._templateType)
					{
					case Wizard.WizardTemplateType.StartNavigationTemplate:
						buttonType = this._wizard.StartNextButtonType;
						goto IL_0045;
					case Wizard.WizardTemplateType.StepNavigationTemplate:
						buttonType = this._wizard.StepNextButtonType;
						goto IL_0045;
					}
					buttonType = this._wizard.FinishCompleteButtonType;
					IL_0045:
					return this.GetButtonBasedOnType(1, buttonType);
				}
			}

			// Token: 0x17001DEA RID: 7658
			// (get) Token: 0x06006CAA RID: 27818 RVA: 0x001855BC File Offset: 0x001837BC
			internal IButtonControl CancelButton
			{
				get
				{
					ButtonType cancelButtonType = this._wizard.CancelButtonType;
					return this.GetButtonBasedOnType(2, cancelButtonType);
				}
			}

			// Token: 0x06006CAB RID: 27819 RVA: 0x001855DD File Offset: 0x001837DD
			private IButtonControl GetButtonBasedOnType(int pos, ButtonType type)
			{
				switch (type)
				{
				case ButtonType.Button:
					return this._buttons[pos][2];
				case ButtonType.Image:
					return this._buttons[pos][1];
				case ButtonType.Link:
					return this._buttons[pos][0];
				default:
					return null;
				}
			}

			// Token: 0x040039D4 RID: 14804
			private Wizard _wizard;

			// Token: 0x040039D5 RID: 14805
			private Wizard.WizardTemplateType _templateType;

			// Token: 0x040039D6 RID: 14806
			private string _button1ID;

			// Token: 0x040039D7 RID: 14807
			private string _button2ID;

			// Token: 0x040039D8 RID: 14808
			private string _button3ID;

			// Token: 0x040039D9 RID: 14809
			private const string _startNextButtonID = "StartNext";

			// Token: 0x040039DA RID: 14810
			private const string _stepNextButtonID = "StepNext";

			// Token: 0x040039DB RID: 14811
			private const string _stepPreviousButtonID = "StepPrevious";

			// Token: 0x040039DC RID: 14812
			private const string _finishPreviousButtonID = "FinishPrevious";

			// Token: 0x040039DD RID: 14813
			private const string _finishButtonID = "Finish";

			// Token: 0x040039DE RID: 14814
			private const string _cancelButtonID = "Cancel";

			// Token: 0x040039DF RID: 14815
			private TableRow _row;

			// Token: 0x040039E0 RID: 14816
			private IButtonControl[][] _buttons;

			// Token: 0x040039E1 RID: 14817
			private bool _button1CausesValidation;
		}

		// Token: 0x020009D3 RID: 2515
		private class DataListItemTemplate : ITemplate
		{
			// Token: 0x06006CAC RID: 27820 RVA: 0x00185615 File Offset: 0x00183815
			internal DataListItemTemplate(Wizard owner)
			{
				this._owner = owner;
			}

			// Token: 0x06006CAD RID: 27821 RVA: 0x00185624 File Offset: 0x00183824
			public void InstantiateIn(Control container)
			{
				LinkButton linkButton = new LinkButton();
				container.Controls.Add(linkButton);
				linkButton.ID = Wizard.SideBarButtonID;
				if (this._owner.DesignMode)
				{
					linkButton.MergeStyle(this._owner.SideBarButtonStyle);
				}
			}

			// Token: 0x040039E2 RID: 14818
			private Wizard _owner;
		}

		// Token: 0x020009D4 RID: 2516
		private class DefaultSideBarTemplate : ITemplate
		{
			// Token: 0x06006CAE RID: 27822 RVA: 0x0018566C File Offset: 0x0018386C
			internal DefaultSideBarTemplate(Wizard owner)
			{
				this._owner = owner;
			}

			// Token: 0x06006CAF RID: 27823 RVA: 0x0018567C File Offset: 0x0018387C
			public void InstantiateIn(Control container)
			{
				Control control;
				if (this._owner.SideBarList == null)
				{
					control = new DataList
					{
						ID = Wizard.DataListID,
						SelectedItemStyle = 
						{
							Font = 
							{
								Bold = true
							}
						},
						ItemTemplate = this._owner.CreateDefaultDataListItemTemplate()
					};
				}
				else
				{
					control = (Control)this._owner.SideBarList;
				}
				container.Controls.Add(control);
			}

			// Token: 0x040039E3 RID: 14819
			private Wizard _owner;
		}

		// Token: 0x020009D5 RID: 2517
		internal abstract class BlockControl : WebControl, INamingContainer, INonBindingContainer
		{
			// Token: 0x06006CB0 RID: 27824 RVA: 0x001856EC File Offset: 0x001838EC
			internal BlockControl(Wizard owner)
			{
				this._owner = owner;
				this._table = new WizardDefaultInnerTable();
				this._table.EnableTheming = false;
				this.Controls.Add(this._table);
				TableRow tableRow = new TableRow();
				this._table.Controls.Add(tableRow);
				this._cell = new TableCell();
				this._cell.Height = Unit.Percentage(100.0);
				this._cell.Width = Unit.Percentage(100.0);
				tableRow.Controls.Add(this._cell);
				this.HandleMacIECellHeight();
				base.PreventAutoID();
			}

			// Token: 0x17001DEB RID: 7659
			// (get) Token: 0x06006CB1 RID: 27825 RVA: 0x0018579F File Offset: 0x0018399F
			protected Table Table
			{
				get
				{
					return this._table;
				}
			}

			// Token: 0x17001DEC RID: 7660
			// (get) Token: 0x06006CB2 RID: 27826 RVA: 0x001857A7 File Offset: 0x001839A7
			internal TableCell InnerCell
			{
				get
				{
					return this._cell;
				}
			}

			// Token: 0x06006CB3 RID: 27827 RVA: 0x000C972D File Offset: 0x000C792D
			protected override Style CreateControlStyle()
			{
				return new TableItemStyle(this.ViewState);
			}

			// Token: 0x06006CB4 RID: 27828 RVA: 0x00060E49 File Offset: 0x0005F049
			public override void Focus()
			{
				throw new NotSupportedException(SR.GetString("NoFocusSupport", new object[] { base.GetType().Name }));
			}

			// Token: 0x06006CB5 RID: 27829 RVA: 0x001857AF File Offset: 0x001839AF
			internal void HandleMacIECellHeight()
			{
				if (!this._owner.DesignMode && this._owner.IsMacIE5)
				{
					this._cell.Height = Unit.Pixel(1);
				}
			}

			// Token: 0x06006CB6 RID: 27830 RVA: 0x000B08AD File Offset: 0x000AEAAD
			protected internal override void Render(HtmlTextWriter writer)
			{
				this.RenderContents(writer);
			}

			// Token: 0x06006CB7 RID: 27831 RVA: 0x001857DC File Offset: 0x001839DC
			internal void SetEnableTheming()
			{
				this._cell.EnableTheming = this._owner.EnableTheming;
			}

			// Token: 0x040039E4 RID: 14820
			private Table _table;

			// Token: 0x040039E5 RID: 14821
			internal TableCell _cell;

			// Token: 0x040039E6 RID: 14822
			internal Wizard _owner;
		}

		// Token: 0x020009D6 RID: 2518
		private class InternalTableCell : TableCell, INamingContainer, INonBindingContainer
		{
			// Token: 0x06006CB8 RID: 27832 RVA: 0x001857F4 File Offset: 0x001839F4
			internal InternalTableCell(Wizard owner)
			{
				this._owner = owner;
			}

			// Token: 0x06006CB9 RID: 27833 RVA: 0x00185803 File Offset: 0x00183A03
			protected override void AddAttributesToRender(HtmlTextWriter writer)
			{
				if (base.ControlStyleCreated && !base.ControlStyle.IsEmpty)
				{
					base.ControlStyle.AddAttributesToRender(writer, this);
				}
			}

			// Token: 0x040039E7 RID: 14823
			protected Wizard _owner;
		}

		// Token: 0x020009D7 RID: 2519
		private class AccessibleTableCell : Wizard.InternalTableCell
		{
			// Token: 0x06006CBA RID: 27834 RVA: 0x00185827 File Offset: 0x00183A27
			internal AccessibleTableCell(Wizard owner)
				: base(owner)
			{
			}

			// Token: 0x06006CBB RID: 27835 RVA: 0x00185830 File Offset: 0x00183A30
			protected internal override void RenderChildren(HtmlTextWriter writer)
			{
				ControlRenderingHelper.WriteSkipLinkStart(writer, this.RenderingCompatibility, this._owner.DesignMode, this._owner.SkipLinkText, base.SpacerImageUrl, this._owner.ClientID);
				base.RenderChildren(writer);
				ControlRenderingHelper.WriteSkipLinkEnd(writer, this._owner.DesignMode, this._owner.SkipLinkText, this._owner.ClientID);
			}
		}

		// Token: 0x020009D8 RID: 2520
		internal class BaseContentTemplateContainer : Wizard.BlockControl
		{
			// Token: 0x06006CBC RID: 27836 RVA: 0x001858A0 File Offset: 0x00183AA0
			internal BaseContentTemplateContainer(Wizard owner, bool useInnerTable)
				: base(owner)
			{
				this._useInnerTable = useInnerTable;
				if (useInnerTable)
				{
					base.Table.Width = Unit.Percentage(100.0);
					base.Table.Height = Unit.Percentage(100.0);
					return;
				}
				this.Controls.Clear();
			}

			// Token: 0x06006CBD RID: 27837 RVA: 0x001858FC File Offset: 0x00183AFC
			internal void AddChildControl(Control c)
			{
				this.Container.Controls.Add(c);
			}

			// Token: 0x17001DED RID: 7661
			// (get) Token: 0x06006CBE RID: 27838 RVA: 0x0018590F File Offset: 0x00183B0F
			internal Control Container
			{
				get
				{
					if (!this._useInnerTable)
					{
						return this;
					}
					return base.InnerCell;
				}
			}

			// Token: 0x040039E8 RID: 14824
			private bool _useInnerTable;
		}

		// Token: 0x020009D9 RID: 2521
		internal class BaseNavigationTemplateContainer : WebControl, INamingContainer, INonBindingContainer
		{
			// Token: 0x06006CBF RID: 27839 RVA: 0x00185921 File Offset: 0x00183B21
			internal BaseNavigationTemplateContainer(Wizard owner)
			{
				this._owner = owner;
			}

			// Token: 0x17001DEE RID: 7662
			// (get) Token: 0x06006CC0 RID: 27840 RVA: 0x00185930 File Offset: 0x00183B30
			internal Wizard Owner
			{
				get
				{
					return this._owner;
				}
			}

			// Token: 0x06006CC1 RID: 27841 RVA: 0x00185938 File Offset: 0x00183B38
			internal void ApplyButtonStyle(Style finishStyle, Style prevStyle, Style nextStyle, Style cancelStyle)
			{
				if (this.FinishButton != null)
				{
					this.ApplyButtonStyleInternal(this.FinishButton, finishStyle);
				}
				if (this.PreviousButton != null)
				{
					this.ApplyButtonStyleInternal(this.PreviousButton, prevStyle);
				}
				if (this.NextButton != null)
				{
					this.ApplyButtonStyleInternal(this.NextButton, nextStyle);
				}
				if (this.CancelButton != null)
				{
					this.ApplyButtonStyleInternal(this.CancelButton, cancelStyle);
				}
			}

			// Token: 0x06006CC2 RID: 27842 RVA: 0x0018599C File Offset: 0x00183B9C
			protected void ApplyButtonStyleInternal(IButtonControl control, Style buttonStyle)
			{
				WebControl webControl = control as WebControl;
				if (webControl != null)
				{
					webControl.ApplyStyle(buttonStyle);
					webControl.ControlStyle.MergeWith(this.Owner.NavigationButtonStyle);
				}
			}

			// Token: 0x06006CC3 RID: 27843 RVA: 0x00060E49 File Offset: 0x0005F049
			public override void Focus()
			{
				throw new NotSupportedException(SR.GetString("NoFocusSupport", new object[] { base.GetType().Name }));
			}

			// Token: 0x06006CC4 RID: 27844 RVA: 0x001859D0 File Offset: 0x00183BD0
			internal void RegisterButtonCommandEvents()
			{
				this.Owner.RegisterCommandEvents(this.NextButton);
				this.Owner.RegisterCommandEvents(this.FinishButton);
				this.Owner.RegisterCommandEvents(this.PreviousButton);
				this.Owner.RegisterCommandEvents(this.CancelButton);
			}

			// Token: 0x17001DEF RID: 7663
			// (get) Token: 0x06006CC5 RID: 27845 RVA: 0x00185A21 File Offset: 0x00183C21
			// (set) Token: 0x06006CC6 RID: 27846 RVA: 0x00185A4E File Offset: 0x00183C4E
			internal IButtonControl CancelButton
			{
				get
				{
					if (this._cancelButton != null)
					{
						return this._cancelButton;
					}
					this._cancelButton = this.FindControl(Wizard.CancelButtonID) as IButtonControl;
					return this._cancelButton;
				}
				set
				{
					this._cancelButton = value;
				}
			}

			// Token: 0x17001DF0 RID: 7664
			// (get) Token: 0x06006CC7 RID: 27847 RVA: 0x00185A57 File Offset: 0x00183C57
			// (set) Token: 0x06006CC8 RID: 27848 RVA: 0x00185A84 File Offset: 0x00183C84
			internal virtual IButtonControl NextButton
			{
				get
				{
					if (this._nextButton != null)
					{
						return this._nextButton;
					}
					this._nextButton = this.FindControl(Wizard.StepNextButtonID) as IButtonControl;
					return this._nextButton;
				}
				set
				{
					this._nextButton = value;
				}
			}

			// Token: 0x17001DF1 RID: 7665
			// (get) Token: 0x06006CC9 RID: 27849 RVA: 0x00185A8D File Offset: 0x00183C8D
			// (set) Token: 0x06006CCA RID: 27850 RVA: 0x00185ABA File Offset: 0x00183CBA
			internal virtual IButtonControl PreviousButton
			{
				get
				{
					if (this._previousButton != null)
					{
						return this._previousButton;
					}
					this._previousButton = this.FindControl(Wizard.StepPreviousButtonID) as IButtonControl;
					return this._previousButton;
				}
				set
				{
					this._previousButton = value;
				}
			}

			// Token: 0x17001DF2 RID: 7666
			// (get) Token: 0x06006CCB RID: 27851 RVA: 0x00185AC3 File Offset: 0x00183CC3
			// (set) Token: 0x06006CCC RID: 27852 RVA: 0x00185AF0 File Offset: 0x00183CF0
			internal IButtonControl FinishButton
			{
				get
				{
					if (this._finishButton != null)
					{
						return this._finishButton;
					}
					this._finishButton = this.FindControl(Wizard.FinishButtonID) as IButtonControl;
					return this._finishButton;
				}
				set
				{
					this._finishButton = value;
				}
			}

			// Token: 0x06006CCD RID: 27853 RVA: 0x00185AF9 File Offset: 0x00183CF9
			internal void SetEnableTheming()
			{
				this.EnableTheming = this._owner.EnableTheming;
			}

			// Token: 0x06006CCE RID: 27854 RVA: 0x000B08AD File Offset: 0x000AEAAD
			protected internal override void Render(HtmlTextWriter writer)
			{
				this.RenderContents(writer);
			}

			// Token: 0x040039E9 RID: 14825
			private IButtonControl _finishButton;

			// Token: 0x040039EA RID: 14826
			private IButtonControl _previousButton;

			// Token: 0x040039EB RID: 14827
			private IButtonControl _nextButton;

			// Token: 0x040039EC RID: 14828
			private IButtonControl _cancelButton;

			// Token: 0x040039ED RID: 14829
			private Wizard _owner;
		}

		// Token: 0x020009DA RID: 2522
		private class FinishNavigationTemplateContainer : Wizard.BaseNavigationTemplateContainer
		{
			// Token: 0x06006CCF RID: 27855 RVA: 0x00185B0C File Offset: 0x00183D0C
			internal FinishNavigationTemplateContainer(Wizard owner)
				: base(owner)
			{
			}

			// Token: 0x17001DF3 RID: 7667
			// (get) Token: 0x06006CD0 RID: 27856 RVA: 0x00185B15 File Offset: 0x00183D15
			// (set) Token: 0x06006CD1 RID: 27857 RVA: 0x00185B42 File Offset: 0x00183D42
			internal override IButtonControl PreviousButton
			{
				get
				{
					if (this._previousButton != null)
					{
						return this._previousButton;
					}
					this._previousButton = this.FindControl(Wizard.FinishPreviousButtonID) as IButtonControl;
					return this._previousButton;
				}
				set
				{
					this._previousButton = value;
				}
			}

			// Token: 0x040039EE RID: 14830
			private IButtonControl _previousButton;
		}

		// Token: 0x020009DB RID: 2523
		private class StartNavigationTemplateContainer : Wizard.BaseNavigationTemplateContainer
		{
			// Token: 0x06006CD2 RID: 27858 RVA: 0x00185B0C File Offset: 0x00183D0C
			internal StartNavigationTemplateContainer(Wizard owner)
				: base(owner)
			{
			}

			// Token: 0x17001DF4 RID: 7668
			// (get) Token: 0x06006CD3 RID: 27859 RVA: 0x00185B4B File Offset: 0x00183D4B
			// (set) Token: 0x06006CD4 RID: 27860 RVA: 0x00185B78 File Offset: 0x00183D78
			internal override IButtonControl NextButton
			{
				get
				{
					if (this._nextButton != null)
					{
						return this._nextButton;
					}
					this._nextButton = this.FindControl(Wizard.StartNextButtonID) as IButtonControl;
					return this._nextButton;
				}
				set
				{
					this._nextButton = value;
				}
			}

			// Token: 0x040039EF RID: 14831
			private IButtonControl _nextButton;
		}

		// Token: 0x020009DC RID: 2524
		private class StepNavigationTemplateContainer : Wizard.BaseNavigationTemplateContainer
		{
			// Token: 0x06006CD5 RID: 27861 RVA: 0x00185B0C File Offset: 0x00183D0C
			internal StepNavigationTemplateContainer(Wizard owner)
				: base(owner)
			{
			}
		}
	}
}
