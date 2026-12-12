using System;
using System.Web.UI;

namespace Telerik.Web.UI.Wizard.Renderers
{
	// Token: 0x0200099A RID: 2458
	internal class WizardLiteRenderer : WizardDesktopRenderer
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.Wizard.Renderers.WizardLiteRenderer" /> class.
		/// </summary>
		/// <param name="wizard">The wizard.</param>
		// Token: 0x06005DC7 RID: 24007 RVA: 0x0011E996 File Offset: 0x0011CB96
		public WizardLiteRenderer(RadWizard wizard)
			: base(wizard)
		{
		}

		// Token: 0x06005DC8 RID: 24008 RVA: 0x0011E99F File Offset: 0x0011CB9F
		public override void RenderCallOutStepElement(HtmlTextWriter writer)
		{
		}
	}
}
