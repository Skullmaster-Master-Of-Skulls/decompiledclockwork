using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Defines a polygon-shaped hot spot region in an <see cref="T:System.Web.UI.WebControls.ImageMap" /> control. This class cannot be inherited.</summary>
	// Token: 0x020004A1 RID: 1185
	public sealed class PolygonHotSpot : HotSpot
	{
		/// <summary>A string of coordinates that represents the vertexes of a <see cref="T:System.Web.UI.WebControls.PolygonHotSpot" /> object.</summary>
		/// <returns>A string that represents the coordinates of a <see cref="T:System.Web.UI.WebControls.PolygonHotSpot" /> object's vertexes.</returns>
		// Token: 0x1700115D RID: 4445
		// (get) Token: 0x06003B71 RID: 15217 RVA: 0x000C101C File Offset: 0x000BF21C
		// (set) Token: 0x06003B72 RID: 15218 RVA: 0x000C1049 File Offset: 0x000BF249
		[DefaultValue("")]
		[WebCategory("Appearance")]
		[WebSysDescription("PolygonHotSpot_Coordinates")]
		public string Coordinates
		{
			get
			{
				string text = base.ViewState["Coordinates"] as string;
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.ViewState["Coordinates"] = value;
			}
		}

		// Token: 0x1700115E RID: 4446
		// (get) Token: 0x06003B73 RID: 15219 RVA: 0x000C105C File Offset: 0x000BF25C
		protected internal override string MarkupName
		{
			get
			{
				return "poly";
			}
		}

		/// <summary>Returns a string that represents the coordinates of the vertexes of a <see cref="T:System.Web.UI.WebControls.PolygonHotSpot" /> object.</summary>
		/// <returns>A string that represents the coordinates of the vertexes of a <see cref="T:System.Web.UI.WebControls.PolygonHotSpot" /> object. The default value is an empty string ("").</returns>
		// Token: 0x06003B74 RID: 15220 RVA: 0x000C1063 File Offset: 0x000BF263
		public override string GetCoordinates()
		{
			return this.Coordinates;
		}
	}
}
