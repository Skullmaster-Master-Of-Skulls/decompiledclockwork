using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000727 RID: 1831
	internal sealed class WebPartEditorOKVerb : WebPartActionVerb
	{
		// Token: 0x170016F8 RID: 5880
		// (get) Token: 0x060058A6 RID: 22694 RVA: 0x00163FD4 File Offset: 0x00162FD4
		// (set) Token: 0x060058A7 RID: 22695 RVA: 0x00164006 File Offset: 0x00163006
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

		// Token: 0x170016F9 RID: 5881
		// (get) Token: 0x060058A8 RID: 22696 RVA: 0x0016401C File Offset: 0x0016301C
		// (set) Token: 0x060058A9 RID: 22697 RVA: 0x0016404E File Offset: 0x0016304E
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
