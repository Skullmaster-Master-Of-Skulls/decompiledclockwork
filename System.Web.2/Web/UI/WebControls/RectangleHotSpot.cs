using System;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000628 RID: 1576
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class RectangleHotSpot : HotSpot
	{
		// Token: 0x170013B5 RID: 5045
		// (get) Token: 0x06004E16 RID: 19990 RVA: 0x0013C6CC File Offset: 0x0013B6CC
		// (set) Token: 0x06004E17 RID: 19991 RVA: 0x0013C6F5 File Offset: 0x0013B6F5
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

		// Token: 0x170013B6 RID: 5046
		// (get) Token: 0x06004E18 RID: 19992 RVA: 0x0013C710 File Offset: 0x0013B710
		// (set) Token: 0x06004E19 RID: 19993 RVA: 0x0013C739 File Offset: 0x0013B739
		[DefaultValue(0)]
		[WebSysDescription("RectangleHotSpot_Left")]
		[WebCategory("Appearance")]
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

		// Token: 0x170013B7 RID: 5047
		// (get) Token: 0x06004E1A RID: 19994 RVA: 0x0013C754 File Offset: 0x0013B754
		// (set) Token: 0x06004E1B RID: 19995 RVA: 0x0013C77D File Offset: 0x0013B77D
		[WebSysDescription("RectangleHotSpot_Right")]
		[DefaultValue(0)]
		[WebCategory("Appearance")]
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

		// Token: 0x170013B8 RID: 5048
		// (get) Token: 0x06004E1C RID: 19996 RVA: 0x0013C798 File Offset: 0x0013B798
		// (set) Token: 0x06004E1D RID: 19997 RVA: 0x0013C7C1 File Offset: 0x0013B7C1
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

		// Token: 0x170013B9 RID: 5049
		// (get) Token: 0x06004E1E RID: 19998 RVA: 0x0013C7D9 File Offset: 0x0013B7D9
		protected internal override string MarkupName
		{
			get
			{
				return "rect";
			}
		}

		// Token: 0x06004E1F RID: 19999 RVA: 0x0013C7E0 File Offset: 0x0013B7E0
		public override string GetCoordinates()
		{
			return string.Concat(new object[] { this.Left, ",", this.Top, ",", this.Right, ",", this.Bottom });
		}
	}
}
