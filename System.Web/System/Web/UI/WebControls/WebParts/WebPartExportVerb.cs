using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200059F RID: 1439
	internal sealed class WebPartExportVerb : WebPartActionVerb
	{
		// Token: 0x1700155C RID: 5468
		// (get) Token: 0x0600483B RID: 18491 RVA: 0x000ECD95 File Offset: 0x000EAF95
		private string DefaultDescription
		{
			get
			{
				if (this._defaultDescription == null)
				{
					this._defaultDescription = SR.GetString("WebPartExportVerb_Description");
				}
				return this._defaultDescription;
			}
		}

		// Token: 0x1700155D RID: 5469
		// (get) Token: 0x0600483C RID: 18492 RVA: 0x000ECDB5 File Offset: 0x000EAFB5
		private string DefaultText
		{
			get
			{
				if (this._defaultText == null)
				{
					this._defaultText = SR.GetString("WebPartExportVerb_Text");
				}
				return this._defaultText;
			}
		}

		// Token: 0x1700155E RID: 5470
		// (get) Token: 0x0600483D RID: 18493 RVA: 0x000ECDD8 File Offset: 0x000EAFD8
		// (set) Token: 0x0600483E RID: 18494 RVA: 0x000EA50A File Offset: 0x000E870A
		[WebSysDefaultValue("WebPartExportVerb_Description")]
		public override string Description
		{
			get
			{
				object obj = base.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return this.DefaultDescription;
			}
			set
			{
				base.ViewState["Description"] = value;
			}
		}

		// Token: 0x1700155F RID: 5471
		// (get) Token: 0x0600483F RID: 18495 RVA: 0x000ECE08 File Offset: 0x000EB008
		// (set) Token: 0x06004840 RID: 18496 RVA: 0x000EA552 File Offset: 0x000E8752
		[WebSysDefaultValue("WebPartExportVerb_Text")]
		public override string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return this.DefaultText;
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}

		// Token: 0x04002725 RID: 10021
		private string _defaultDescription;

		// Token: 0x04002726 RID: 10022
		private string _defaultText;
	}
}
