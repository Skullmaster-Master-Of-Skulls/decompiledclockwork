using System;

namespace System.Web.UI.WebControls.Adapters
{
	/// <summary>Provides rendering capabilities for the associated Web control to modify the default markup or behavior for a specific browser.</summary>
	// Token: 0x020005BE RID: 1470
	public class HideDisabledControlAdapter : WebControlAdapter
	{
		/// <summary>Writes the associated Web control to the output stream as HTML.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> containing methods to build and render the device-specific output. </param>
		// Token: 0x06004A96 RID: 19094 RVA: 0x000F7C79 File Offset: 0x000F5E79
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (!base.Control.Enabled)
			{
				return;
			}
			base.Control.Render(writer);
		}
	}
}
