using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005BB RID: 1467
	[SupportsEventValidation]
	internal sealed class ZoneButton : Button
	{
		// Token: 0x06004A8A RID: 19082 RVA: 0x000F7AE7 File Offset: 0x000F5CE7
		public ZoneButton(WebZone owner, string eventArgument)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			this._owner = owner;
			this._eventArgument = eventArgument;
		}

		// Token: 0x170015FB RID: 5627
		// (get) Token: 0x06004A8B RID: 19083 RVA: 0x00007722 File Offset: 0x00005922
		// (set) Token: 0x06004A8C RID: 19084 RVA: 0x0004D8B4 File Offset: 0x0004BAB4
		[DefaultValue(false)]
		public override bool UseSubmitBehavior
		{
			get
			{
				return false;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06004A8D RID: 19085 RVA: 0x000F7B0C File Offset: 0x000F5D0C
		protected override PostBackOptions GetPostBackOptions()
		{
			if (!string.IsNullOrEmpty(this._eventArgument) && this._owner.Page != null)
			{
				return new PostBackOptions(this._owner, this._eventArgument)
				{
					ClientSubmit = true
				};
			}
			return base.GetPostBackOptions();
		}

		// Token: 0x04002812 RID: 10258
		private WebZone _owner;

		// Token: 0x04002813 RID: 10259
		private string _eventArgument;
	}
}
