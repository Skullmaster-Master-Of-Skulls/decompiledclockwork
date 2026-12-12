using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005AB RID: 1451
	internal sealed class WebPartRestoreVerb : WebPartActionVerb
	{
		// Token: 0x17001596 RID: 5526
		// (get) Token: 0x06004984 RID: 18820 RVA: 0x000F46B8 File Offset: 0x000F28B8
		private string DefaultDescription
		{
			get
			{
				if (this._defaultDescription == null)
				{
					this._defaultDescription = SR.GetString("WebPartRestoreVerb_Description");
				}
				return this._defaultDescription;
			}
		}

		// Token: 0x17001597 RID: 5527
		// (get) Token: 0x06004985 RID: 18821 RVA: 0x000F46D8 File Offset: 0x000F28D8
		private string DefaultText
		{
			get
			{
				if (this._defaultText == null)
				{
					this._defaultText = SR.GetString("WebPartRestoreVerb_Text");
				}
				return this._defaultText;
			}
		}

		// Token: 0x17001598 RID: 5528
		// (get) Token: 0x06004986 RID: 18822 RVA: 0x000F46F8 File Offset: 0x000F28F8
		// (set) Token: 0x06004987 RID: 18823 RVA: 0x000EA50A File Offset: 0x000E870A
		[WebSysDefaultValue("WebPartRestoreVerb_Description")]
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

		// Token: 0x17001599 RID: 5529
		// (get) Token: 0x06004988 RID: 18824 RVA: 0x000F4728 File Offset: 0x000F2928
		// (set) Token: 0x06004989 RID: 18825 RVA: 0x000EA552 File Offset: 0x000E8752
		[WebSysDefaultValue("WebPartRestoreVerb_Text")]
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

		// Token: 0x040027A8 RID: 10152
		private string _defaultDescription;

		// Token: 0x040027A9 RID: 10153
		private string _defaultText;
	}
}
