using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Defines the template of the final step for creating a user account with the <see cref="T:System.Web.UI.WebControls.CreateUserWizard" /> control.</summary>
	// Token: 0x0200039B RID: 923
	[Browsable(false)]
	public sealed class CompleteWizardStep : TemplatedWizardStep
	{
		// Token: 0x17000C86 RID: 3206
		// (get) Token: 0x06002C2C RID: 11308 RVA: 0x00090347 File Offset: 0x0008E547
		// (set) Token: 0x06002C2D RID: 11309 RVA: 0x0009034F File Offset: 0x0008E54F
		internal override Wizard Owner
		{
			get
			{
				return base.Owner;
			}
			set
			{
				if (value is CreateUserWizard || value == null)
				{
					base.Owner = value;
					return;
				}
				throw new HttpException(SR.GetString("CompleteWizardStep_OnlyAllowedInCreateUserWizard"));
			}
		}

		/// <summary>Gets or sets the type of user interface (UI) to display for the <see cref="T:System.Web.UI.WebControls.CompleteWizardStep" /> page of a <see cref="T:System.Web.UI.WebControls.CreateUserWizard" /> control.</summary>
		/// <returns>The <see cref="F:System.Web.UI.WebControls.WizardStepType.Complete" /> enumeration value for the <see cref="T:System.Web.UI.WebControls.WizardStepType" /> enumeration.</returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to set the <see cref="P:System.Web.UI.WebControls.CompleteWizardStep.StepType" /> property.</exception>
		// Token: 0x17000C87 RID: 3207
		// (get) Token: 0x06002C2E RID: 11310 RVA: 0x000097B7 File Offset: 0x000079B7
		// (set) Token: 0x06002C2F RID: 11311 RVA: 0x00090373 File Offset: 0x0008E573
		[Browsable(false)]
		[Themeable(false)]
		[Filterable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override WizardStepType StepType
		{
			get
			{
				return WizardStepType.Complete;
			}
			set
			{
				throw new InvalidOperationException(SR.GetString("CreateUserWizardStep_StepTypeCannotBeSet"));
			}
		}

		/// <summary>Gets or sets the title to display for the final user account creation step of the <see cref="T:System.Web.UI.WebControls.CreateUserWizard" /> control.</summary>
		/// <returns>The title to use for the final user account creation step of the <see cref="T:System.Web.UI.WebControls.CreateUserWizard" /> control. The default value is "Complete".</returns>
		// Token: 0x17000C88 RID: 3208
		// (get) Token: 0x06002C30 RID: 11312 RVA: 0x00090384 File Offset: 0x0008E584
		// (set) Token: 0x06002C31 RID: 11313 RVA: 0x000903A7 File Offset: 0x0008E5A7
		[Localizable(true)]
		[WebSysDefaultValue("CreateUserWizard_DefaultCompleteTitleText")]
		public override string Title
		{
			get
			{
				string titleInternal = base.TitleInternal;
				if (titleInternal == null)
				{
					return SR.GetString("CreateUserWizard_DefaultCompleteTitleText");
				}
				return titleInternal;
			}
			set
			{
				base.Title = value;
			}
		}
	}
}
