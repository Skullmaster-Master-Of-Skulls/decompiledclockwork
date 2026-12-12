using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000587 RID: 1415
	internal sealed class WebPartConnectionsCancelVerb : WebPartActionVerb
	{
		// Token: 0x17001529 RID: 5417
		// (get) Token: 0x060047B8 RID: 18360 RVA: 0x000EC2FC File Offset: 0x000EA4FC
		// (set) Token: 0x060047B9 RID: 18361 RVA: 0x000EA50A File Offset: 0x000E870A
		[WebSysDefaultValue("WebPartConnectionsCancelVerb_Description")]
		public override string Description
		{
			get
			{
				object obj = base.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartConnectionsCancelVerb_Description");
			}
			set
			{
				base.ViewState["Description"] = value;
			}
		}

		// Token: 0x1700152A RID: 5418
		// (get) Token: 0x060047BA RID: 18362 RVA: 0x000EC330 File Offset: 0x000EA530
		// (set) Token: 0x060047BB RID: 18363 RVA: 0x000EA552 File Offset: 0x000E8752
		[WebSysDefaultValue("WebPartConnectionsCancelVerb_Text")]
		public override string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartConnectionsCancelVerb_Text");
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}
	}
}
