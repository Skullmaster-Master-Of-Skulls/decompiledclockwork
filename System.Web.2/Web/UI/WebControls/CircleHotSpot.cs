using System;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004F7 RID: 1271
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class CircleHotSpot : HotSpot
	{
		// Token: 0x17000E9B RID: 3739
		// (get) Token: 0x06003E0B RID: 15883 RVA: 0x0010343F File Offset: 0x0010243F
		protected internal override string MarkupName
		{
			get
			{
				return "circle";
			}
		}

		// Token: 0x17000E9C RID: 3740
		// (get) Token: 0x06003E0C RID: 15884 RVA: 0x00103448 File Offset: 0x00102448
		// (set) Token: 0x06003E0D RID: 15885 RVA: 0x00103471 File Offset: 0x00102471
		[WebCategory("Appearance")]
		[WebSysDescription("CircleHotSpot_Radius")]
		[DefaultValue(0)]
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

		// Token: 0x17000E9D RID: 3741
		// (get) Token: 0x06003E0E RID: 15886 RVA: 0x00103498 File Offset: 0x00102498
		// (set) Token: 0x06003E0F RID: 15887 RVA: 0x001034C1 File Offset: 0x001024C1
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

		// Token: 0x17000E9E RID: 3742
		// (get) Token: 0x06003E10 RID: 15888 RVA: 0x001034DC File Offset: 0x001024DC
		// (set) Token: 0x06003E11 RID: 15889 RVA: 0x00103505 File Offset: 0x00102505
		[WebSysDescription("CircleHotSpot_Y")]
		[WebCategory("Appearance")]
		[DefaultValue(0)]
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

		// Token: 0x06003E12 RID: 15890 RVA: 0x00103520 File Offset: 0x00102520
		public override string GetCoordinates()
		{
			return string.Concat(new object[] { this.X, ",", this.Y, ",", this.Radius });
		}
	}
}
