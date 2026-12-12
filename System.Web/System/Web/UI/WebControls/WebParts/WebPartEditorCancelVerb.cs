using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000599 RID: 1433
	internal sealed class WebPartEditorCancelVerb : WebPartActionVerb
	{
		// Token: 0x17001553 RID: 5459
		// (get) Token: 0x06004824 RID: 18468 RVA: 0x000ECC10 File Offset: 0x000EAE10
		// (set) Token: 0x06004825 RID: 18469 RVA: 0x000EA50A File Offset: 0x000E870A
		[WebSysDefaultValue("WebPartEditorCancelVerb_Description")]
		public override string Description
		{
			get
			{
				object obj = base.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartEditorCancelVerb_Description");
			}
			set
			{
				base.ViewState["Description"] = value;
			}
		}

		// Token: 0x17001554 RID: 5460
		// (get) Token: 0x06004826 RID: 18470 RVA: 0x000ECC44 File Offset: 0x000EAE44
		// (set) Token: 0x06004827 RID: 18471 RVA: 0x000EA552 File Offset: 0x000E8752
		[WebSysDefaultValue("WebPartEditorCancelVerb_Text")]
		public override string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartEditorCancelVerb_Text");
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}
	}
}
