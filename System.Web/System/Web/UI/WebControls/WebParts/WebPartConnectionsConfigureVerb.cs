using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000589 RID: 1417
	internal sealed class WebPartConnectionsConfigureVerb : WebPartActionVerb
	{
		// Token: 0x1700152D RID: 5421
		// (get) Token: 0x060047C2 RID: 18370 RVA: 0x000EC3CC File Offset: 0x000EA5CC
		// (set) Token: 0x060047C3 RID: 18371 RVA: 0x000EA50A File Offset: 0x000E870A
		[WebSysDefaultValue("WebPartConnectionsConfigureVerb_Description")]
		public override string Description
		{
			get
			{
				object obj = base.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartConnectionsConfigureVerb_Description");
			}
			set
			{
				base.ViewState["Description"] = value;
			}
		}

		// Token: 0x1700152E RID: 5422
		// (get) Token: 0x060047C4 RID: 18372 RVA: 0x000EC400 File Offset: 0x000EA600
		// (set) Token: 0x060047C5 RID: 18373 RVA: 0x000EA552 File Offset: 0x000E8752
		[WebSysDefaultValue("WebPartConnectionsConfigureVerb_Text")]
		public override string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartConnectionsConfigureVerb_Text");
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}
	}
}
