using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005A0 RID: 1440
	internal sealed class WebPartHeaderCloseVerb : WebPartActionVerb
	{
		// Token: 0x17001560 RID: 5472
		// (get) Token: 0x06004842 RID: 18498 RVA: 0x000ECE38 File Offset: 0x000EB038
		// (set) Token: 0x06004843 RID: 18499 RVA: 0x000EA50A File Offset: 0x000E870A
		[WebSysDefaultValue("WebPartHeaderCloseVerb_Description")]
		public override string Description
		{
			get
			{
				object obj = base.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartHeaderCloseVerb_Description");
			}
			set
			{
				base.ViewState["Description"] = value;
			}
		}

		// Token: 0x17001561 RID: 5473
		// (get) Token: 0x06004844 RID: 18500 RVA: 0x000ECE6C File Offset: 0x000EB06C
		// (set) Token: 0x06004845 RID: 18501 RVA: 0x000EA552 File Offset: 0x000E8752
		[WebSysDefaultValue("WebPartHeaderCloseVerb_Text")]
		public override string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartHeaderCloseVerb_Text");
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}
	}
}
