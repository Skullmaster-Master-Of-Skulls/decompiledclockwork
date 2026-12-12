using System;
using System.Web.UI.WebControls;

namespace Telerik.Web.UI
{
	// Token: 0x02000E76 RID: 3702
	internal class SchedulerTable : Table
	{
		/// <remark>
		/// <para>In order to have HTML5 validation, we need to remove from the rendering the following attributes:</para>
		/// <para>CellPadding, CellSpacing and Border.</para>
		/// <para>To remove CellPadding and CellSpacing from rendering, those need to be -1, except for IE7 or lower.</para>
		/// <para>To remove Border from rendering we need to set GridLines to None and a special attribute, except for .NET 3.5...</para>
		/// </remark>
		// Token: 0x06008C65 RID: 35941 RVA: 0x001FDA08 File Offset: 0x001FBC08
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this.GridLines = GridLines.None;
			this.RenderingCompatibility = new Version(4, 0);
			if (this.Page.Request != null && this.Page.Request.Browser.Browser == "IE" && this.Page.Request.Browser.MajorVersion <= 7)
			{
				this.CellPadding = 0;
				this.CellSpacing = 0;
				return;
			}
			this.CellPadding = -1;
			this.CellSpacing = -1;
		}
	}
}
