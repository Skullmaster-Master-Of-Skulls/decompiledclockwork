using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Defines a circular hot spot region in an <see cref="T:System.Web.UI.WebControls.ImageMap" /> control. This class cannot be inherited.</summary>
	// Token: 0x02000394 RID: 916
	public sealed class CircleHotSpot : HotSpot
	{
		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x06002BAF RID: 11183 RVA: 0x0008EABA File Offset: 0x0008CCBA
		protected internal override string MarkupName
		{
			get
			{
				return "circle";
			}
		}

		/// <summary>Gets or sets the distance from the center to the edge of the circular region defined by this <see cref="T:System.Web.UI.WebControls.CircleHotSpot" /> object.</summary>
		/// <returns>An integer that represents the distance in pixels from the center to the edge of the circular region defined by this <see cref="T:System.Web.UI.WebControls.CircleHotSpot" /> object. The default is 0.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified value is less than 0. </exception>
		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x06002BB0 RID: 11184 RVA: 0x0008EAC4 File Offset: 0x0008CCC4
		// (set) Token: 0x06002BB1 RID: 11185 RVA: 0x0008EAED File Offset: 0x0008CCED
		[DefaultValue(0)]
		[WebCategory("Appearance")]
		[WebSysDescription("CircleHotSpot_Radius")]
		public int Radius
		{
			get
			{
				object obj = base.ViewState["Radius"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 0;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["Radius"] = value;
			}
		}

		/// <summary>Gets or sets the x-coordinate of the center of the circular region defined by this <see cref="T:System.Web.UI.WebControls.CircleHotSpot" /> object.</summary>
		/// <returns>The x-coordinate of the center of the circular region defined by this <see cref="T:System.Web.UI.WebControls.CircleHotSpot" /> object. The default is 0.</returns>
		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x06002BB2 RID: 11186 RVA: 0x0008EB14 File Offset: 0x0008CD14
		// (set) Token: 0x06002BB3 RID: 11187 RVA: 0x0008EB3D File Offset: 0x0008CD3D
		[DefaultValue(0)]
		[WebCategory("Appearance")]
		[WebSysDescription("CircleHotSpot_X")]
		public int X
		{
			get
			{
				object obj = base.ViewState["X"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				base.ViewState["X"] = value;
			}
		}

		/// <summary>Gets or sets the y-coordinate of the center of the circular region defined by this <see cref="T:System.Web.UI.WebControls.CircleHotSpot" /> object.</summary>
		/// <returns>The y-coordinate of the center of the circular region defined by this <see cref="T:System.Web.UI.WebControls.CircleHotSpot" /> object. The default is 0.</returns>
		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x06002BB4 RID: 11188 RVA: 0x0008EB58 File Offset: 0x0008CD58
		// (set) Token: 0x06002BB5 RID: 11189 RVA: 0x0008EB81 File Offset: 0x0008CD81
		[DefaultValue(0)]
		[WebCategory("Appearance")]
		[WebSysDescription("CircleHotSpot_Y")]
		public int Y
		{
			get
			{
				object obj = base.ViewState["Y"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				base.ViewState["Y"] = value;
			}
		}

		/// <summary>Returns a string that represents the x- and y-coordinates of a <see cref="T:System.Web.UI.WebControls.CircleHotSpot" /> object's center and the length of its radius.</summary>
		/// <returns>A string that represents the x- and y-coordinates of a <see cref="T:System.Web.UI.WebControls.CircleHotSpot" /> object's center and the length of its radius.</returns>
		// Token: 0x06002BB6 RID: 11190 RVA: 0x0008EB9C File Offset: 0x0008CD9C
		public override string GetCoordinates()
		{
			return string.Concat(new string[]
			{
				this.X.ToString(),
				",",
				this.Y.ToString(),
				",",
				this.Radius.ToString()
			});
		}
	}
}
