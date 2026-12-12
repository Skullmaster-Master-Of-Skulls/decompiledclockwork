using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200058B RID: 1419
	internal sealed class WebPartConnectionsDisconnectVerb : WebPartActionVerb
	{
		// Token: 0x17001531 RID: 5425
		// (get) Token: 0x060047CC RID: 18380 RVA: 0x000EC49C File Offset: 0x000EA69C
		// (set) Token: 0x060047CD RID: 18381 RVA: 0x000EA50A File Offset: 0x000E870A
		[WebSysDefaultValue("WebPartConnectionsDisconnectVerb_Description")]
		public override string Description
		{
			get
			{
				object obj = base.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartConnectionsDisconnectVerb_Description");
			}
			set
			{
				base.ViewState["Description"] = value;
			}
		}

		// Token: 0x17001532 RID: 5426
		// (get) Token: 0x060047CE RID: 18382 RVA: 0x000EC4D0 File Offset: 0x000EA6D0
		// (set) Token: 0x060047CF RID: 18383 RVA: 0x000EA552 File Offset: 0x000E8752
		[WebSysDefaultValue("WebPartConnectionsDisconnectVerb_Text")]
		public override string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartConnectionsDisconnectVerb_Text");
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}
	}
}
