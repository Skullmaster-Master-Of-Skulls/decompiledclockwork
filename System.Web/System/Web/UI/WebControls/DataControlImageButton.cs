using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003B6 RID: 950
	[SupportsEventValidation]
	internal sealed class DataControlImageButton : ImageButton
	{
		// Token: 0x06002DE7 RID: 11751 RVA: 0x00095D52 File Offset: 0x00093F52
		internal DataControlImageButton(IPostBackContainer container)
		{
			this._container = container;
		}

		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x06002DE8 RID: 11752 RVA: 0x00007722 File Offset: 0x00005922
		// (set) Token: 0x06002DE9 RID: 11753 RVA: 0x00094EF3 File Offset: 0x000930F3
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

		// Token: 0x06002DEA RID: 11754 RVA: 0x00095D61 File Offset: 0x00093F61
		internal void EnableCallback(string argument)
		{
			this._enableCallback = true;
			this._callbackArgument = argument;
		}

		// Token: 0x06002DEB RID: 11755 RVA: 0x00095D71 File Offset: 0x00093F71
		protected sealed override PostBackOptions GetPostBackOptions()
		{
			if (this._container != null)
			{
				return this._container.GetPostBackOptions(this);
			}
			return base.GetPostBackOptions();
		}

		// Token: 0x06002DEC RID: 11756 RVA: 0x00095D8E File Offset: 0x00093F8E
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.SetCallbackProperties();
			base.Render(writer);
		}

		// Token: 0x06002DED RID: 11757 RVA: 0x00095DA0 File Offset: 0x00093FA0
		private void SetCallbackProperties()
		{
			if (this._enableCallback)
			{
				ICallbackContainer callbackContainer = this._container as ICallbackContainer;
				if (callbackContainer != null)
				{
					string callbackScript = callbackContainer.GetCallbackScript(this, this._callbackArgument);
					if (!string.IsNullOrEmpty(callbackScript))
					{
						this.OnClientClick = callbackScript;
					}
				}
			}
		}

		// Token: 0x04001FB0 RID: 8112
		private IPostBackContainer _container;

		// Token: 0x04001FB1 RID: 8113
		private string _callbackArgument;

		// Token: 0x04001FB2 RID: 8114
		private bool _enableCallback;
	}
}
