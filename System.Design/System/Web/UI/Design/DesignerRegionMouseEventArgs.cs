using System;
using System.Drawing;

namespace System.Web.UI.Design
{
	/// <summary>Provides data for a <see cref="E:System.Web.UI.Design.IControlDesignerView.ViewEvent" /> event that is raised when you click on a selected control or a designer region in a selected control. This class cannot be inherited.</summary>
	// Token: 0x02000036 RID: 54
	public sealed class DesignerRegionMouseEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.DesignerRegionMouseEventArgs" /> class with the specified region and location.</summary>
		/// <param name="region">The designer region that was clicked; used to initialize the <see cref="P:System.Web.UI.Design.DesignerRegionMouseEventArgs.Region" />.</param>
		/// <param name="location">The location that was clicked, relative to the upper left corner of the region; used to initialize the <see cref="P:System.Web.UI.Design.DesignerRegionMouseEventArgs.Location" />.</param>
		// Token: 0x060001E7 RID: 487 RVA: 0x0000D0F7 File Offset: 0x0000B2F7
		public DesignerRegionMouseEventArgs(DesignerRegion region, Point location)
		{
			this._location = location;
			this._region = region;
		}

		/// <summary>Gets the location within the control that was clicked.</summary>
		/// <returns>The <see cref="T:System.Drawing.Point" /> identifying the location within the region that was clicked.</returns>
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x0000D10D File Offset: 0x0000B30D
		public Point Location
		{
			get
			{
				return this._location;
			}
		}

		/// <summary>Gets the designer region that was clicked, if any.</summary>
		/// <returns>The <see cref="T:System.Web.UI.Design.DesignerRegion" /> that the click event applies to, or <see langword="null" /> if no region was clicked.</returns>
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x0000D115 File Offset: 0x0000B315
		public DesignerRegion Region
		{
			get
			{
				return this._region;
			}
		}

		// Token: 0x0400012D RID: 301
		private Point _location;

		// Token: 0x0400012E RID: 302
		private DesignerRegion _region;
	}
}
