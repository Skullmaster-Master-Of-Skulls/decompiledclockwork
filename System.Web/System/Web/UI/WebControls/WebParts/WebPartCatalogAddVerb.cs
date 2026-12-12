using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200057E RID: 1406
	internal sealed class WebPartCatalogAddVerb : WebPartActionVerb
	{
		// Token: 0x17001504 RID: 5380
		// (get) Token: 0x06004746 RID: 18246 RVA: 0x000EA4D8 File Offset: 0x000E86D8
		// (set) Token: 0x06004747 RID: 18247 RVA: 0x000EA50A File Offset: 0x000E870A
		[WebSysDefaultValue("WebPartCatalogAddVerb_Description")]
		public override string Description
		{
			get
			{
				object obj = base.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartCatalogAddVerb_Description");
			}
			set
			{
				base.ViewState["Description"] = value;
			}
		}

		// Token: 0x17001505 RID: 5381
		// (get) Token: 0x06004748 RID: 18248 RVA: 0x000EA520 File Offset: 0x000E8720
		// (set) Token: 0x06004749 RID: 18249 RVA: 0x000EA552 File Offset: 0x000E8752
		[WebSysDefaultValue("WebPartCatalogAddVerb_Text")]
		public override string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartCatalogAddVerb_Text");
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}
	}
}
