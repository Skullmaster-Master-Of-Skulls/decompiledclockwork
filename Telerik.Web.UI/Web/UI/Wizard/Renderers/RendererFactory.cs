using System;

namespace Telerik.Web.UI.Wizard.Renderers
{
	// Token: 0x0200099C RID: 2460
	internal static class RendererFactory
	{
		/// <summary>
		/// Creates the wizard renderer.
		/// </summary>
		/// <param name="wizard">The wizard.</param>
		/// <returns></returns>
		// Token: 0x06005DCF RID: 24015 RVA: 0x0011EF88 File Offset: 0x0011D188
		public static IRenderer CreateWizardRenderer(RadWizard wizard)
		{
			IRenderer renderer;
			if (wizard.ResolvedRenderMode == RenderMode.Mobile)
			{
				renderer = new WizardMobileRenderer(wizard);
			}
			else if (wizard.ResolvedRenderMode == RenderMode.Lightweight)
			{
				renderer = new WizardLiteRenderer(wizard);
			}
			else
			{
				renderer = new WizardClassicRenderer(wizard);
			}
			return renderer;
		}
	}
}
