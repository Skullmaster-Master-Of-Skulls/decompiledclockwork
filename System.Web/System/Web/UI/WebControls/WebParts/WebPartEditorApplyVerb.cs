using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000598 RID: 1432
	internal sealed class WebPartEditorApplyVerb : WebPartActionVerb
	{
		// Token: 0x17001551 RID: 5457
		// (get) Token: 0x0600481F RID: 18463 RVA: 0x000ECBA8 File Offset: 0x000EADA8
		// (set) Token: 0x06004820 RID: 18464 RVA: 0x000EA50A File Offset: 0x000E870A
		[WebSysDefaultValue("WebPartEditorApplyVerb_Description")]
		public override string Description
		{
			get
			{
				object obj = base.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartEditorApplyVerb_Description");
			}
			set
			{
				base.ViewState["Description"] = value;
			}
		}

		// Token: 0x17001552 RID: 5458
		// (get) Token: 0x06004821 RID: 18465 RVA: 0x000ECBDC File Offset: 0x000EADDC
		// (set) Token: 0x06004822 RID: 18466 RVA: 0x000EA552 File Offset: 0x000E8752
		[WebSysDefaultValue("WebPartEditorApplyVerb_Text")]
		public override string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartEditorApplyVerb_Text");
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}
	}
}
