using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// 	Provides data for the event of the <see cref="T:Telerik.Web.UI.RadWizard">RadWizard</see> control.
	/// </summary>
	// Token: 0x02000992 RID: 2450
	public class WizardStepCreatedEventArgs : EventArgs
	{
		/// <summary>
		///     Initializes a new instance of the <see cref="T:Telerik.Web.UI.WizardStepCreatedEventArgs">WizardStepCreatedEventArgs</see> class.
		/// </summary>
		/// <param name="wizardStep">
		///     A <see cref="P:Telerik.Web.UI.WizardStepCreatedEventArgs.RadWizardStep">WizardStep</see> which represents a page view in the
		///     <see cref="T:Telerik.Web.UI.RadWizard">RadWizard</see> control.
		/// </param>
		// Token: 0x06005D3A RID: 23866 RVA: 0x0011C73E File Offset: 0x0011A93E
		public WizardStepCreatedEventArgs(RadWizardStep wizardStep)
		{
			this._wizardStep = wizardStep;
		}

		/// <summary>
		///    Gets the referenced wizard step in the <see cref="T:Telerik.Web.UI.RadWizard">RadWizard</see> control when the event is raised.
		/// </summary>
		/// <value>
		///     The referenced wizard step in the <see cref="T:Telerik.Web.UI.RadWizard">RadWizard</see> control when the event is raised.
		/// </value>
		/// <remarks>
		///     Use this property to grammatically access the page view referenced in the <see cref="T:Telerik.Web.UI.RadWizard">RadWizard</see> control when the event is raised.
		/// </remarks>
		// Token: 0x17001EBF RID: 7871
		// (get) Token: 0x06005D3B RID: 23867 RVA: 0x0011C74D File Offset: 0x0011A94D
		// (set) Token: 0x06005D3C RID: 23868 RVA: 0x0011C755 File Offset: 0x0011A955
		public RadWizardStep RadWizardStep
		{
			get
			{
				return this._wizardStep;
			}
			set
			{
				this._wizardStep = value;
			}
		}

		// Token: 0x04001671 RID: 5745
		private RadWizardStep _wizardStep;
	}
}
