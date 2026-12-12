using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200058A RID: 1418
	internal sealed class WebPartConnectionsConnectVerb : WebPartActionVerb
	{
		// Token: 0x1700152F RID: 5423
		// (get) Token: 0x060047C7 RID: 18375 RVA: 0x000EC434 File Offset: 0x000EA634
		// (set) Token: 0x060047C8 RID: 18376 RVA: 0x000EA50A File Offset: 0x000E870A
		[WebSysDefaultValue("WebPartConnectionsConnectVerb_Description")]
		public override string Description
		{
			get
			{
				object obj = base.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartConnectionsConnectVerb_Description");
			}
			set
			{
				base.ViewState["Description"] = value;
			}
		}

		// Token: 0x17001530 RID: 5424
		// (get) Token: 0x060047C9 RID: 18377 RVA: 0x000EC468 File Offset: 0x000EA668
		// (set) Token: 0x060047CA RID: 18378 RVA: 0x000EA552 File Offset: 0x000E8752
		[WebSysDefaultValue("WebPartConnectionsConnectVerb_Text")]
		public override string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartConnectionsConnectVerb_Text");
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}
	}
}
