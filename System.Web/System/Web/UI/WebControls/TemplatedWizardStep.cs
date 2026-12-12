using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a step in a wizard control that can be customized through the use of templates.</summary>
	// Token: 0x020004F2 RID: 1266
	[Bindable(false)]
	[ControlBuilder(typeof(WizardStepControlBuilder))]
	[ParseChildren(true)]
	[PersistChildren(false)]
	[ToolboxItem(false)]
	[Themeable(true)]
	public class TemplatedWizardStep : WizardStepBase
	{
		/// <summary>Gets or sets the template for displaying the content of a step in a <see cref="T:System.Web.UI.WebControls.Wizard" /> control.</summary>
		/// <returns>An <see cref="T:System.Web.UI.ITemplate" /> object that contains the template for displaying the content of a step in a <see cref="T:System.Web.UI.WebControls.Wizard" /> control.</returns>
		// Token: 0x17001262 RID: 4706
		// (get) Token: 0x06003F0A RID: 16138 RVA: 0x000CA867 File Offset: 0x000C8A67
		// (set) Token: 0x06003F0B RID: 16139 RVA: 0x000CA86F File Offset: 0x000C8A6F
		[Browsable(false)]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(Wizard))]
		[WebSysDescription("TemplatedWizardStep_ContentTemplate")]
		public virtual ITemplate ContentTemplate
		{
			get
			{
				return this._contentTemplate;
			}
			set
			{
				this._contentTemplate = value;
				if (this.Owner != null && base.ControlState > ControlState.Constructed)
				{
					this.Owner.RequiresControlsRecreation();
				}
			}
		}

		/// <summary>Gets the container that a <see cref="T:System.Web.UI.WebControls.Wizard" /> control uses to create a <see cref="P:System.Web.UI.WebControls.TemplatedWizardStep.ContentTemplate" /> template for a step.</summary>
		/// <returns>A <see cref="T:System.Web.UI.Control" /> that contains the <see cref="P:System.Web.UI.WebControls.TemplatedWizardStep.ContentTemplate" /> template for a step.</returns>
		// Token: 0x17001263 RID: 4707
		// (get) Token: 0x06003F0C RID: 16140 RVA: 0x000CA894 File Offset: 0x000C8A94
		// (set) Token: 0x06003F0D RID: 16141 RVA: 0x000CA89C File Offset: 0x000C8A9C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Control ContentTemplateContainer
		{
			get
			{
				return this._contentContainer;
			}
			internal set
			{
				this._contentContainer = value;
			}
		}

		/// <summary>Gets or sets the template for displaying the navigation user interface (UI) of a step in a <see cref="T:System.Web.UI.WebControls.Wizard" /> control.</summary>
		/// <returns>An <see cref="T:System.Web.UI.ITemplate" /> object that contains the template for displaying the navigation UI of a step in a <see cref="T:System.Web.UI.WebControls.Wizard" /> control.</returns>
		// Token: 0x17001264 RID: 4708
		// (get) Token: 0x06003F0E RID: 16142 RVA: 0x000CA8A5 File Offset: 0x000C8AA5
		// (set) Token: 0x06003F0F RID: 16143 RVA: 0x000CA8AD File Offset: 0x000C8AAD
		[Browsable(false)]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(Wizard))]
		[WebSysDescription("TemplatedWizardStep_CustomNavigationTemplate")]
		public virtual ITemplate CustomNavigationTemplate
		{
			get
			{
				return this._navigationTemplate;
			}
			set
			{
				this._navigationTemplate = value;
				if (this.Owner != null && base.ControlState > ControlState.Constructed)
				{
					this.Owner.RequiresControlsRecreation();
				}
			}
		}

		/// <summary>Gets the container that a <see cref="T:System.Web.UI.WebControls.Wizard" /> control uses to create a <see cref="P:System.Web.UI.WebControls.TemplatedWizardStep.CustomNavigationTemplate" /> template for a step.</summary>
		/// <returns>A <see cref="T:System.Web.UI.Control" /> that contains the <see cref="P:System.Web.UI.WebControls.TemplatedWizardStep.CustomNavigationTemplate" /> template for a step.</returns>
		/// <exception cref="T:System.NullReferenceException">If <see cref="P:System.Web.UI.WebControls.TemplatedWizardStep.CustomNavigationTemplate" /> has no content.</exception>
		// Token: 0x17001265 RID: 4709
		// (get) Token: 0x06003F10 RID: 16144 RVA: 0x000CA8D2 File Offset: 0x000C8AD2
		// (set) Token: 0x06003F11 RID: 16145 RVA: 0x000CA8DA File Offset: 0x000C8ADA
		[Browsable(false)]
		[Bindable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Control CustomNavigationTemplateContainer
		{
			get
			{
				return this._navigationContainer;
			}
			internal set
			{
				this._navigationContainer = value;
			}
		}

		/// <summary>Gets or sets the skin to apply to the control.</summary>
		/// <returns>The name of the skin to apply to the control. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17001266 RID: 4710
		// (get) Token: 0x06003F12 RID: 16146 RVA: 0x000B0E20 File Offset: 0x000AF020
		// (set) Token: 0x06003F13 RID: 16147 RVA: 0x000B0E28 File Offset: 0x000AF028
		[Browsable(true)]
		public override string SkinID
		{
			get
			{
				return base.SkinID;
			}
			set
			{
				base.SkinID = value;
			}
		}

		// Token: 0x04002428 RID: 9256
		private ITemplate _contentTemplate;

		// Token: 0x04002429 RID: 9257
		private Control _contentContainer;

		// Token: 0x0400242A RID: 9258
		private ITemplate _navigationTemplate;

		// Token: 0x0400242B RID: 9259
		private Control _navigationContainer;
	}
}
