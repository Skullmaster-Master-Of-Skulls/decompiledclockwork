using System;
using System.ComponentModel;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents the renderer of <see cref="T:Telerik.Web.UI.OrgChartNode">OrgChartNode</see>.
	/// </summary>
	/// <remarks>
	/// Renders OrgChartNode.
	/// All renderers are attached to the control's tree during PreRender stage.
	/// </remarks>
	// Token: 0x02000C11 RID: 3089
	[ToolboxItem(false)]
	public class OrgChartNodeRenderer : OrgChartNodeRendererBase
	{
		// Token: 0x060075BF RID: 30143 RVA: 0x001B647F File Offset: 0x001B467F
		protected override void RenderContents(HtmlTextWriter writer)
		{
			base.RenderContents(writer);
			base.RenderLines(writer);
		}
	}
}
