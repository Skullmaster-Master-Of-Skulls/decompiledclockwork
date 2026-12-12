using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200057F RID: 1407
	internal sealed class WebPartCatalogCloseVerb : WebPartActionVerb
	{
		// Token: 0x17001506 RID: 5382
		// (get) Token: 0x0600474B RID: 18251 RVA: 0x000EA570 File Offset: 0x000E8770
		// (set) Token: 0x0600474C RID: 18252 RVA: 0x000EA50A File Offset: 0x000E870A
		[WebSysDefaultValue("WebPartCatalogCloseVerb_Description")]
		public override string Description
		{
			get
			{
				object obj = base.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartCatalogCloseVerb_Description");
			}
			set
			{
				base.ViewState["Description"] = value;
			}
		}

		// Token: 0x17001507 RID: 5383
		// (get) Token: 0x0600474D RID: 18253 RVA: 0x000EA5A4 File Offset: 0x000E87A4
		// (set) Token: 0x0600474E RID: 18254 RVA: 0x000EA552 File Offset: 0x000E8752
		[WebSysDefaultValue("WebPartCatalogCloseVerb_Text")]
		public override string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("WebPartCatalogCloseVerb_Text");
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}
	}
}
