using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000588 RID: 1416
	internal sealed class WebPartConnectionsCloseVerb : WebPartActionVerb
	{
		// Token: 0x1700152B RID: 5419
		// (get) Token: 0x060047BD RID: 18365 RVA: 0x000EC364 File Offset: 0x000EA564
		// (set) Token: 0x060047BE RID: 18366 RVA: 0x000EA50A File Offset: 0x000E870A
		[WebSysDefaultValue("WebPartConnectionsCloseVerb_Description")]
		public override string Description
		{
			get
			{
				object obj = base.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartConnectionsCloseVerb_Description");
			}
			set
			{
				base.ViewState["Description"] = value;
			}
		}

		// Token: 0x1700152C RID: 5420
		// (get) Token: 0x060047BF RID: 18367 RVA: 0x000EC398 File Offset: 0x000EA598
		// (set) Token: 0x060047C0 RID: 18368 RVA: 0x000EA552 File Offset: 0x000E8752
		[WebSysDefaultValue("WebPartConnectionsCloseVerb_Text")]
		public override string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartConnectionsCloseVerb_Text");
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}
	}
}
