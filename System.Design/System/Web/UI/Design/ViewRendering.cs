using System;

namespace System.Web.UI.Design
{
	/// <summary>Contains the design-time markup for content and regions.</summary>
	// Token: 0x02000085 RID: 133
	public class ViewRendering
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.ViewRendering" /> class by using the specified content and regions.</summary>
		/// <param name="content">HTML markup.</param>
		/// <param name="regions">A collection that contains the regions.</param>
		// Token: 0x060003F6 RID: 1014 RVA: 0x00013226 File Offset: 0x00011426
		public ViewRendering(string content, DesignerRegionCollection regions)
			: this(content, regions, true)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.ViewRendering" /> class by using the specified content, regions, and visibility mode.</summary>
		/// <param name="content">The HTML markup.</param>
		/// <param name="regions">A collection of regions</param>
		/// <param name="visible">A value that indicates whether the control is rendered.</param>
		// Token: 0x060003F7 RID: 1015 RVA: 0x00013231 File Offset: 0x00011431
		public ViewRendering(string content, DesignerRegionCollection regions, bool visible)
		{
			this._content = content;
			this._regions = regions;
			this._visible = visible;
		}

		/// <summary>Gets the design-time HTML markup.</summary>
		/// <returns>The HTML markup to display at design time.</returns>
		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x0001324E File Offset: 0x0001144E
		public string Content
		{
			get
			{
				if (this._content == null)
				{
					return string.Empty;
				}
				return this._content;
			}
		}

		/// <summary>Gets a collection of <see cref="T:System.Web.UI.Design.DesignerRegion" /> objects at design time.</summary>
		/// <returns>A collection of regions.</returns>
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x00013264 File Offset: 0x00011464
		public DesignerRegionCollection Regions
		{
			get
			{
				if (this._regions == null)
				{
					this._regions = new DesignerRegionCollection();
				}
				return this._regions;
			}
		}

		/// <summary>Gets a value that indicates whether the control is visible.</summary>
		/// <returns>
		///   <see langword="true" /> if the control is rendered; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x0001327F File Offset: 0x0001147F
		public bool Visible
		{
			get
			{
				return this._visible;
			}
		}

		// Token: 0x040001AE RID: 430
		private string _content;

		// Token: 0x040001AF RID: 431
		private DesignerRegionCollection _regions;

		// Token: 0x040001B0 RID: 432
		private bool _visible;
	}
}
