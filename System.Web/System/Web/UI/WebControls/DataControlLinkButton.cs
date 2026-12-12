using System;
using System.Drawing;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003B7 RID: 951
	[SupportsEventValidation]
	internal class DataControlLinkButton : LinkButton
	{
		// Token: 0x06002DEE RID: 11758 RVA: 0x00095DE1 File Offset: 0x00093FE1
		internal DataControlLinkButton(IPostBackContainer container)
		{
			this._container = container;
		}

		// Token: 0x17000D18 RID: 3352
		// (get) Token: 0x06002DEF RID: 11759 RVA: 0x00095DF0 File Offset: 0x00093FF0
		// (set) Token: 0x06002DF0 RID: 11760 RVA: 0x00095E02 File Offset: 0x00094002
		public override bool CausesValidation
		{
			get
			{
				return this._container == null && base.CausesValidation;
			}
			set
			{
				if (this._container != null)
				{
					throw new NotSupportedException(SR.GetString("CannotSetValidationOnDataControlButtons"));
				}
				base.CausesValidation = value;
			}
		}

		// Token: 0x06002DF1 RID: 11761 RVA: 0x00095E23 File Offset: 0x00094023
		internal void EnableCallback(string argument)
		{
			this._enableCallback = true;
			this._callbackArgument = argument;
		}

		// Token: 0x06002DF2 RID: 11762 RVA: 0x00095E33 File Offset: 0x00094033
		protected override PostBackOptions GetPostBackOptions()
		{
			if (this._container != null)
			{
				return this._container.GetPostBackOptions(this);
			}
			return base.GetPostBackOptions();
		}

		// Token: 0x06002DF3 RID: 11763 RVA: 0x00095E50 File Offset: 0x00094050
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.SetCallbackProperties();
			this.SetForeColor();
			base.Render(writer);
		}

		// Token: 0x06002DF4 RID: 11764 RVA: 0x00095E68 File Offset: 0x00094068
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

		// Token: 0x06002DF5 RID: 11765 RVA: 0x00095EAC File Offset: 0x000940AC
		protected virtual void SetForeColor()
		{
			if (!base.ControlStyle.IsSet(4))
			{
				Control control = this;
				for (int i = 0; i < 3; i++)
				{
					control = control.Parent;
					Color foreColor = ((WebControl)control).ForeColor;
					if (foreColor != Color.Empty)
					{
						this.ForeColor = foreColor;
						return;
					}
				}
			}
		}

		// Token: 0x04001FB3 RID: 8115
		private IPostBackContainer _container;

		// Token: 0x04001FB4 RID: 8116
		private string _callbackArgument;

		// Token: 0x04001FB5 RID: 8117
		private bool _enableCallback;
	}
}
