using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200059A RID: 1434
	internal sealed class WebPartEditorOKVerb : WebPartActionVerb
	{
		// Token: 0x17001555 RID: 5461
		// (get) Token: 0x06004829 RID: 18473 RVA: 0x000ECC78 File Offset: 0x000EAE78
		// (set) Token: 0x0600482A RID: 18474 RVA: 0x000EA50A File Offset: 0x000E870A
		[WebSysDefaultValue("WebPartEditorOKVerb_Description")]
		public override string Description
		{
			get
			{
				object obj = base.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartEditorOKVerb_Description");
			}
			set
			{
				base.ViewState["Description"] = value;
			}
		}

		// Token: 0x17001556 RID: 5462
		// (get) Token: 0x0600482B RID: 18475 RVA: 0x000ECCAC File Offset: 0x000EAEAC
		// (set) Token: 0x0600482C RID: 18476 RVA: 0x000EA552 File Offset: 0x000E8752
		[WebSysDefaultValue("WebPartEditorOKVerb_Text")]
		public override string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartEditorOKVerb_Text");
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}
	}
}
