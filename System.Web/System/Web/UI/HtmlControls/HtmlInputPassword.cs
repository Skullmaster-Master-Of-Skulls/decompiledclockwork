using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Allows programmatic access to the HTML <see langword="&lt;input type= password&gt;" /> element on the server.</summary>
	// Token: 0x02000351 RID: 849
	[DefaultEvent("ServerChange")]
	[ValidationProperty("Value")]
	[SupportsEventValidation]
	public class HtmlInputPassword : HtmlInputText, IPostBackDataHandler
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlInputPassword" /> class using default values.</summary>
		// Token: 0x06002719 RID: 10009 RVA: 0x0007F6DB File Offset: 0x0007D8DB
		public HtmlInputPassword()
			: base("password")
		{
		}

		/// <summary>Renders the attributes of the <see cref="T:System.Web.UI.HtmlControls.HtmlInputPassword" /> control to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the rendered content.</param>
		// Token: 0x0600271A RID: 10010 RVA: 0x0007F6E8 File Offset: 0x0007D8E8
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			this.ViewState.Remove("value");
			base.RenderAttributes(writer);
		}

		// Token: 0x04001DC9 RID: 7625
		private static readonly object EventServerChange = new object();
	}
}
