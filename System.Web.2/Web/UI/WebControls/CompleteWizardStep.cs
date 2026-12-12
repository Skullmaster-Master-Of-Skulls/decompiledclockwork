using System;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000500 RID: 1280
	[Browsable(false)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class CompleteWizardStep : TemplatedWizardStep
	{
		// Token: 0x17000ECF RID: 3791
		// (get) Token: 0x06003E93 RID: 16019 RVA: 0x00104CEF File Offset: 0x00103CEF
		// (set) Token: 0x06003E94 RID: 16020 RVA: 0x00104CF7 File Offset: 0x00103CF7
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

		// Token: 0x17000ED0 RID: 3792
		// (get) Token: 0x06003E95 RID: 16021 RVA: 0x00104D1B File Offset: 0x00103D1B
		// (set) Token: 0x06003E96 RID: 16022 RVA: 0x00104D1E File Offset: 0x00103D1E
		[Browsable(false)]
		[Themeable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Filterable(false)]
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

		// Token: 0x17000ED1 RID: 3793
		// (get) Token: 0x06003E97 RID: 16023 RVA: 0x00104D30 File Offset: 0x00103D30
		// (set) Token: 0x06003E98 RID: 16024 RVA: 0x00104D53 File Offset: 0x00103D53
		[WebSysDefaultValue("CreateUserWizard_DefaultCompleteTitleText")]
		[Localizable(true)]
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
