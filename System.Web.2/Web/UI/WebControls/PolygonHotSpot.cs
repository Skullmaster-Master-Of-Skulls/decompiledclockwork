using System;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200061B RID: 1563
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class PolygonHotSpot : HotSpot
	{
		// Token: 0x17001398 RID: 5016
		// (get) Token: 0x06004D98 RID: 19864 RVA: 0x0013AC8C File Offset: 0x00139C8C
		// (set) Token: 0x06004D99 RID: 19865 RVA: 0x0013ACB9 File Offset: 0x00139CB9
		[DefaultValue("")]
		[WebSysDescription("PolygonHotSpot_Coordinates")]
		[WebCategory("Appearance")]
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

		// Token: 0x17001399 RID: 5017
		// (get) Token: 0x06004D9A RID: 19866 RVA: 0x0013ACCC File Offset: 0x00139CCC
		protected internal override string MarkupName
		{
			get
			{
				return "poly";
			}
		}

		// Token: 0x06004D9B RID: 19867 RVA: 0x0013ACD3 File Offset: 0x00139CD3
		public override string GetCoordinates()
		{
			return this.Coordinates;
		}
	}
}
