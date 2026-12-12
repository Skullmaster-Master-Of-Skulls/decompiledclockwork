using System;
using System.CodeDom.Compiler;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Implements the basic functionality required by a step in a <see cref="T:System.Web.UI.WebControls.Wizard" /> control.</summary>
	// Token: 0x0200051D RID: 1309
	[Bindable(false)]
	[ControlBuilder(typeof(WizardStepControlBuilder))]
	[ToolboxItem(false)]
	public abstract class WizardStepBase : View
	{
		/// <summary>Gets or sets a value indicating whether the user is allowed to return to the current step from a subsequent step in a <see cref="T:System.Web.UI.WebControls.WizardStepCollection" /> collection. </summary>
		/// <returns>
		///     <see langword="true" /> if the user is allowed to return to the current step; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x17001372 RID: 4978
		// (get) Token: 0x0600423D RID: 16957 RVA: 0x000D837C File Offset: 0x000D657C
		// (set) Token: 0x0600423E RID: 16958 RVA: 0x000D83A5 File Offset: 0x000D65A5
		[WebCategory("Behavior")]
		[Themeable(false)]
		[Filterable(false)]
		[DefaultValue(true)]
		[WebSysDescription("WizardStep_AllowReturn")]
		public virtual bool AllowReturn
		{
			get
			{
				object obj = this.ViewState["AllowReturn"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["AllowReturn"] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether themes apply to this control.</summary>
		/// <returns>
		///     <see langword="true" /> to use themes; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17001373 RID: 4979
		// (get) Token: 0x0600423F RID: 16959 RVA: 0x000D83BD File Offset: 0x000D65BD
		// (set) Token: 0x06004240 RID: 16960 RVA: 0x000D83C5 File Offset: 0x000D65C5
		[Browsable(true)]
		public override bool EnableTheming
		{
			get
			{
				return base.EnableTheming;
			}
			set
			{
				base.EnableTheming = value;
			}
		}

		/// <summary>Gets or sets the programmatic identifier assigned to the server control.</summary>
		/// <returns>The programmatic identifier assigned to the control.</returns>
		/// <exception cref="T:System.ArgumentException">The property was set to an invalid identifier string at design time.-or-The property was set to the same identifier as the containing <see cref="P:System.Web.UI.WebControls.WizardStepBase.Wizard" /> control at design time.-or- The property was set to the same identifier as another step in the containing <see cref="P:System.Web.UI.WebControls.WizardStepBase.Wizard" /> control at design time.</exception>
		// Token: 0x17001374 RID: 4980
		// (get) Token: 0x06004241 RID: 16961 RVA: 0x00069564 File Offset: 0x00067764
		// (set) Token: 0x06004242 RID: 16962 RVA: 0x000D83D0 File Offset: 0x000D65D0
		public override string ID
		{
			get
			{
				return base.ID;
			}
			set
			{
				if (this.Owner != null && this.Owner.DesignMode)
				{
					if (!CodeGenerator.IsValidLanguageIndependentIdentifier(value))
					{
						throw new ArgumentException(SR.GetString("Invalid_identifier", new object[] { value }));
					}
					if (value != null && value.Equals(this.Owner.ID, StringComparison.OrdinalIgnoreCase))
					{
						throw new ArgumentException(SR.GetString("Id_already_used", new object[] { value }));
					}
					foreach (object obj in this.Owner.WizardSteps)
					{
						WizardStepBase wizardStepBase = (WizardStepBase)obj;
						if (wizardStepBase != this && wizardStepBase.ID != null && wizardStepBase.ID.Equals(value, StringComparison.OrdinalIgnoreCase))
						{
							throw new ArgumentException(SR.GetString("Id_already_used", new object[] { value }));
						}
					}
				}
				base.ID = value;
			}
		}

		/// <summary>Gets the name associated with a step in a control that acts as a wizard.</summary>
		/// <returns>The name associated with a step in a control that acts as a wizard.</returns>
		// Token: 0x17001375 RID: 4981
		// (get) Token: 0x06004243 RID: 16963 RVA: 0x000D84D4 File Offset: 0x000D66D4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebCategory("Appearance")]
		[WebSysDescription("WizardStep_Name")]
		public virtual string Name
		{
			get
			{
				if (!string.IsNullOrEmpty(this.Title))
				{
					return this.Title;
				}
				if (!string.IsNullOrEmpty(this.ID))
				{
					return this.ID;
				}
				return null;
			}
		}

		// Token: 0x17001376 RID: 4982
		// (get) Token: 0x06004244 RID: 16964 RVA: 0x000D84FF File Offset: 0x000D66FF
		// (set) Token: 0x06004245 RID: 16965 RVA: 0x000D8507 File Offset: 0x000D6707
		internal virtual Wizard Owner
		{
			get
			{
				return this._owner;
			}
			set
			{
				this._owner = value;
			}
		}

		/// <summary>Gets or sets the type of navigation user interface (UI) to display for a step in a <see cref="T:System.Web.UI.WebControls.Wizard" /> control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.WizardStepType" /> enumeration values. The default value is <see langword="WizardStepType.Auto" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is not one of the <see cref="T:System.Web.UI.WebControls.WizardStepType" /> enumeration values.</exception>
		// Token: 0x17001377 RID: 4983
		// (get) Token: 0x06004246 RID: 16966 RVA: 0x000D8510 File Offset: 0x000D6710
		// (set) Token: 0x06004247 RID: 16967 RVA: 0x000D853C File Offset: 0x000D673C
		[WebCategory("Behavior")]
		[DefaultValue(WizardStepType.Auto)]
		[WebSysDescription("WizardStep_StepType")]
		public virtual WizardStepType StepType
		{
			get
			{
				object obj = this.ViewState["StepType"];
				if (obj != null)
				{
					return (WizardStepType)obj;
				}
				return WizardStepType.Auto;
			}
			set
			{
				if (value < WizardStepType.Auto || value > WizardStepType.Step)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (this.StepType != value)
				{
					this.ViewState["StepType"] = value;
					if (this.Owner != null)
					{
						this.Owner.OnWizardStepsChanged();
					}
				}
			}
		}

		/// <summary>Gets or sets the title to use for a step in a <see cref="T:System.Web.UI.WebControls.Wizard" /> control when the sidebar feature is enabled.</summary>
		/// <returns>The title to use for a step in a <see cref="T:System.Web.UI.WebControls.Wizard" /> control when the sidebar feature is enabled. The default value is an empty string ("").</returns>
		// Token: 0x17001378 RID: 4984
		// (get) Token: 0x06004248 RID: 16968 RVA: 0x000D8590 File Offset: 0x000D6790
		// (set) Token: 0x06004249 RID: 16969 RVA: 0x000D85BD File Offset: 0x000D67BD
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDescription("WizardStep_Title")]
		public virtual string Title
		{
			get
			{
				string text = (string)this.ViewState["Title"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				if (this.Title != value)
				{
					this.ViewState["Title"] = value;
					if (this.Owner != null)
					{
						this.Owner.OnWizardStepsChanged();
					}
				}
			}
		}

		// Token: 0x17001379 RID: 4985
		// (get) Token: 0x0600424A RID: 16970 RVA: 0x000D85F1 File Offset: 0x000D67F1
		internal string TitleInternal
		{
			get
			{
				return (string)this.ViewState["Title"];
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.WebControls.Wizard" /> control that is the parent of the object derived from <see cref="T:System.Web.UI.WebControls.WizardStepBase" />.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.Wizard" /> control that is the parent of the object derived from <see cref="T:System.Web.UI.WebControls.WizardStepBase" />.</returns>
		// Token: 0x1700137A RID: 4986
		// (get) Token: 0x0600424B RID: 16971 RVA: 0x000D8608 File Offset: 0x000D6808
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[WebCategory("Appearance")]
		public Wizard Wizard
		{
			get
			{
				return this.Owner;
			}
		}

		/// <summary>Restores view-state information from a previous page request that was saved by the <see cref="M:System.Web.UI.WebControls.WebControl.SaveViewState" /> method.</summary>
		/// <param name="savedState">An <see cref="T:System.Object" /> that represents the that represents the control state to be restored.</param>
		// Token: 0x0600424C RID: 16972 RVA: 0x000D8610 File Offset: 0x000D6810
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				base.LoadViewState(savedState);
				if (this.Owner != null && (this.ViewState["Title"] != null || this.ViewState["StepType"] != null))
				{
					this.Owner.OnWizardStepsChanged();
				}
			}
		}

		/// <summary>Raises the <see cref="M:System.Web.UI.Control.OnLoad(System.EventArgs)" /> event.</summary>
		/// <param name="e">The <see cref="T:System.EventArgs" /> object that contains the event data.</param>
		// Token: 0x0600424D RID: 16973 RVA: 0x000D865E File Offset: 0x000D685E
		protected internal override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.Owner == null && !base.DesignMode)
			{
				throw new InvalidOperationException(SR.GetString("WizardStep_WrongContainment"));
			}
		}

		/// <summary>Outputs the content of the <see cref="T:System.Web.UI.WebControls.WizardStepBase" /> control's child controls to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object, which writes the content to be rendered on the client.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client.</param>
		// Token: 0x0600424E RID: 16974 RVA: 0x000D8687 File Offset: 0x000D6887
		protected internal override void RenderChildren(HtmlTextWriter writer)
		{
			if (!this.Owner.ShouldRenderChildControl)
			{
				return;
			}
			base.RenderChildren(writer);
		}

		// Token: 0x0400255B RID: 9563
		private Wizard _owner;
	}
}
