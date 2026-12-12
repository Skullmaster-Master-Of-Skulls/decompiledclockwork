using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003AF RID: 943
	[SupportsEventValidation]
	internal sealed class DataControlButton : Button
	{
		// Token: 0x06002D8B RID: 11659 RVA: 0x00094EE4 File Offset: 0x000930E4
		internal DataControlButton(IPostBackContainer container)
		{
			this._container = container;
		}

		// Token: 0x17000CF9 RID: 3321
		// (get) Token: 0x06002D8C RID: 11660 RVA: 0x00007722 File Offset: 0x00005922
		// (set) Token: 0x06002D8D RID: 11661 RVA: 0x00094EF3 File Offset: 0x000930F3
		public override bool CausesValidation
		{
			get
			{
				return false;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("CannotSetValidationOnDataControlButtons"));
			}
		}

		// Token: 0x17000CFA RID: 3322
		// (get) Token: 0x06002D8E RID: 11662 RVA: 0x00007722 File Offset: 0x00005922
		// (set) Token: 0x06002D8F RID: 11663 RVA: 0x00010D64 File Offset: 0x0000EF64
		public override bool UseSubmitBehavior
		{
			get
			{
				return false;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06002D90 RID: 11664 RVA: 0x00094F04 File Offset: 0x00093104
		protected sealed override PostBackOptions GetPostBackOptions()
		{
			PostBackOptions postBackOptions;
			if (this._container != null)
			{
				postBackOptions = this._container.GetPostBackOptions(this);
				if (this.Page != null)
				{
					postBackOptions.ClientSubmit = true;
				}
			}
			else
			{
				postBackOptions = base.GetPostBackOptions();
			}
			return postBackOptions;
		}

		// Token: 0x04001F91 RID: 8081
		private IPostBackContainer _container;
	}
}
