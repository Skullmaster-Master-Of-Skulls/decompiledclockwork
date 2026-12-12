using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Contains basic functionality for creating a user in a step that can be templated. This class cannot be inherited.</summary>
	// Token: 0x020003AA RID: 938
	[Browsable(false)]
	public sealed class CreateUserWizardStep : TemplatedWizardStep
	{
		/// <summary>Gets or sets a value indicating whether the user is allowed to return to the current step from a subsequent step in a <see cref="T:System.Web.UI.WebControls.CreateUserWizard" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> if the user is allowed to return to the <see cref="T:System.Web.UI.WebControls.CreateUserWizardStep" /> step; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to set the property.</exception>
		// Token: 0x17000CEA RID: 3306
		// (get) Token: 0x06002D49 RID: 11593 RVA: 0x0009427B File Offset: 0x0009247B
		// (set) Token: 0x06002D4A RID: 11594 RVA: 0x00094283 File Offset: 0x00092483
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override bool AllowReturn
		{
			get
			{
				return this.AllowReturnInternal;
			}
			set
			{
				throw new InvalidOperationException(SR.GetString("CreateUserWizardStep_AllowReturnCannotBeSet"));
			}
		}

		// Token: 0x17000CEB RID: 3307
		// (get) Token: 0x06002D4B RID: 11595 RVA: 0x00094294 File Offset: 0x00092494
		// (set) Token: 0x06002D4C RID: 11596 RVA: 0x000942BD File Offset: 0x000924BD
		internal bool AllowReturnInternal
		{
			get
			{
				object obj = this.ViewState["AllowReturnInternal"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["AllowReturnInternal"] = value;
			}
		}

		// Token: 0x17000CEC RID: 3308
		// (get) Token: 0x06002D4D RID: 11597 RVA: 0x00090347 File Offset: 0x0008E547
		// (set) Token: 0x06002D4E RID: 11598 RVA: 0x000942D5 File Offset: 0x000924D5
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
				throw new HttpException(SR.GetString("CreateUserWizardStep_OnlyAllowedInCreateUserWizard"));
			}
		}

		/// <summary>Gets or sets the title to use for the user-account-creation step of the <see cref="T:System.Web.UI.WebControls.CreateUserWizard" /> control. </summary>
		/// <returns>The title to use for the user-account-creation step of the <see cref="T:System.Web.UI.WebControls.CreateUserWizard" /> control. The default value is "Sign up for your new account." The default text for the control is localized based on the server's current locale.</returns>
		// Token: 0x17000CED RID: 3309
		// (get) Token: 0x06002D4F RID: 11599 RVA: 0x000942FC File Offset: 0x000924FC
		// (set) Token: 0x06002D50 RID: 11600 RVA: 0x000903A7 File Offset: 0x0008E5A7
		[Localizable(true)]
		[WebSysDefaultValue("CreateUserWizard_DefaultCreateUserTitleText")]
		public override string Title
		{
			get
			{
				string titleInternal = base.TitleInternal;
				if (titleInternal == null)
				{
					return SR.GetString("CreateUserWizard_DefaultCreateUserTitleText");
				}
				return titleInternal;
			}
			set
			{
				base.Title = value;
			}
		}

		/// <summary>Gets or sets the type of user interface (UI) to display for the <see cref="T:System.Web.UI.WebControls.CreateUserWizardStep" /> step of a <see cref="T:System.Web.UI.WebControls.CreateUserWizard" /> control.</summary>
		/// <returns>The <see cref="F:System.Web.UI.WebControls.WizardStepType.Auto" /> enumeration value of the <see cref="T:System.Web.UI.WebControls.WizardStepType" /> enumeration.</returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to set the <see cref="P:System.Web.UI.WebControls.CreateUserWizardStep.StepType" /> property to a value other than the <see langword="WizardStepType.Auto" /> enumeration value.</exception>
		// Token: 0x17000CEE RID: 3310
		// (get) Token: 0x06002D51 RID: 11601 RVA: 0x0009431F File Offset: 0x0009251F
		// (set) Token: 0x06002D52 RID: 11602 RVA: 0x00090373 File Offset: 0x0008E573
		[Browsable(false)]
		[Themeable(false)]
		[Filterable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override WizardStepType StepType
		{
			get
			{
				return base.StepType;
			}
			set
			{
				throw new InvalidOperationException(SR.GetString("CreateUserWizardStep_StepTypeCannotBeSet"));
			}
		}
	}
}
