using System;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Defines an editable region of content within the design-time markup of a wizard step for a <see cref="T:System.Web.UI.Design.WebControls.WizardDesigner" /> object.</summary>
	// Token: 0x02000135 RID: 309
	public class WizardStepEditableRegion : EditableDesignerRegion, IWizardStepEditableRegion
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.WebControls.WizardStepEditableRegion" /> class using the given designer and step.</summary>
		/// <param name="designer">A <see cref="T:System.Web.UI.Design.WebControls.WizardDesigner" /> that is the parent designer for the wizard.</param>
		/// <param name="wizardStep">A <see cref="T:System.Web.UI.WebControls.WizardStepBase" /> that defines the step.</param>
		// Token: 0x06000B45 RID: 2885 RVA: 0x00048EAA File Offset: 0x000470AA
		public WizardStepEditableRegion(WizardDesigner designer, WizardStepBase wizardStep)
			: base(designer, designer.GetRegionName(wizardStep), false)
		{
			this._wizardStep = wizardStep;
			base.EnsureSize = true;
		}

		/// <summary>Gets the associated design-time wizard step.</summary>
		/// <returns>The associated design-time wizard step.</returns>
		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000B46 RID: 2886 RVA: 0x00048EC9 File Offset: 0x000470C9
		public WizardStepBase Step
		{
			get
			{
				return this._wizardStep;
			}
		}

		// Token: 0x040006C0 RID: 1728
		private WizardStepBase _wizardStep;
	}
}
