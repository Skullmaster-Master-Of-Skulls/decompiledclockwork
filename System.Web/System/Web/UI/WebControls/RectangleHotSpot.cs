using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Defines a rectangular hot spot region in an <see cref="T:System.Web.UI.WebControls.ImageMap" /> control. This class cannot be inherited.</summary>
	// Token: 0x020004AE RID: 1198
	public sealed class RectangleHotSpot : HotSpot
	{
		/// <summary>Gets or sets the y-coordinate of the bottom side of the rectangular region defined by this <see cref="T:System.Web.UI.WebControls.RectangleHotSpot" /> object.</summary>
		/// <returns>The y-coordinate of the bottom side of the rectangular region defined by this <see cref="T:System.Web.UI.WebControls.RectangleHotSpot" /> object. The default is 0.</returns>
		// Token: 0x1700117A RID: 4474
		// (get) Token: 0x06003BE0 RID: 15328 RVA: 0x000C2538 File Offset: 0x000C0738
		// (set) Token: 0x06003BE1 RID: 15329 RVA: 0x000C2561 File Offset: 0x000C0761
		[WebCategory("Appearance")]
		[DefaultValue(0)]
		[WebSysDescription("RectangleHotSpot_Bottom")]
		public int Bottom
		{
			get
			{
				object obj = base.ViewState["Bottom"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				base.ViewState["Bottom"] = value;
			}
		}

		/// <summary>Gets or sets the x-coordinate of the left side of the rectangular region defined by this <see cref="T:System.Web.UI.WebControls.RectangleHotSpot" /> object.</summary>
		/// <returns>The x-coordinate of the left side of the rectangular region defined by this <see cref="T:System.Web.UI.WebControls.RectangleHotSpot" /> object. The default is 0.</returns>
		// Token: 0x1700117B RID: 4475
		// (get) Token: 0x06003BE2 RID: 15330 RVA: 0x000C257C File Offset: 0x000C077C
		// (set) Token: 0x06003BE3 RID: 15331 RVA: 0x000C25A5 File Offset: 0x000C07A5
		[WebCategory("Appearance")]
		[DefaultValue(0)]
		[WebSysDescription("RectangleHotSpot_Left")]
		public int Left
		{
			get
			{
				object obj = base.ViewState["Left"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				base.ViewState["Left"] = value;
			}
		}

		/// <summary>Gets or sets the x-coordinate of the right side of the rectangular region defined by this <see cref="T:System.Web.UI.WebControls.RectangleHotSpot" /> object.</summary>
		/// <returns>The x-coordinate of the right side of the rectangular region defined by this <see cref="T:System.Web.UI.WebControls.RectangleHotSpot" /> object. The default is 0.</returns>
		// Token: 0x1700117C RID: 4476
		// (get) Token: 0x06003BE4 RID: 15332 RVA: 0x000C25C0 File Offset: 0x000C07C0
		// (set) Token: 0x06003BE5 RID: 15333 RVA: 0x000C25E9 File Offset: 0x000C07E9
		[WebCategory("Appearance")]
		[DefaultValue(0)]
		[WebSysDescription("RectangleHotSpot_Right")]
		public int Right
		{
			get
			{
				object obj = base.ViewState["Right"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				base.ViewState["Right"] = value;
			}
		}

		/// <summary>Gets or sets the y-coordinate of the top side of the rectangular region defined by this <see cref="T:System.Web.UI.WebControls.RectangleHotSpot" /> object.</summary>
		/// <returns>The y-coordinate of the top side of the rectangular region defined by this <see cref="T:System.Web.UI.WebControls.RectangleHotSpot" /> object. The default is 0.</returns>
		// Token: 0x1700117D RID: 4477
		// (get) Token: 0x06003BE6 RID: 15334 RVA: 0x000C2604 File Offset: 0x000C0804
		// (set) Token: 0x06003BE7 RID: 15335 RVA: 0x000C262D File Offset: 0x000C082D
		[WebCategory("Appearance")]
		[DefaultValue(0)]
		[WebSysDescription("RectangleHotSpot_Top")]
		public int Top
		{
			get
			{
				object obj = base.ViewState["Top"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				base.ViewState["Top"] = value;
			}
		}

		// Token: 0x1700117E RID: 4478
		// (get) Token: 0x06003BE8 RID: 15336 RVA: 0x000C2645 File Offset: 0x000C0845
		protected internal override string MarkupName
		{
			get
			{
				return "rect";
			}
		}

		/// <summary>Returns a string that represents the x -and y-coordinates of a <see cref="T:System.Web.UI.WebControls.RectangleHotSpot" /> object's top left corner and the x- and y-coordinates of its bottom right corner.</summary>
		/// <returns>A string that represents the x- and y-coordinates of a <see cref="T:System.Web.UI.WebControls.RectangleHotSpot" /> object's top left corner and the x- and y-coordinates of its bottom right corner.</returns>
		// Token: 0x06003BE9 RID: 15337 RVA: 0x000C264C File Offset: 0x000C084C
		public override string GetCoordinates()
		{
			return string.Concat(new string[]
			{
				this.Left.ToString(),
				",",
				this.Top.ToString(),
				",",
				this.Right.ToString(),
				",",
				this.Bottom.ToString()
			});
		}
	}
}
