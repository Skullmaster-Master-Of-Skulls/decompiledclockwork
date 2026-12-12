using System;
using System.ComponentModel;
using System.Globalization;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Displays the value of the <see langword="System.Web.UI.Page.User.Identity.Name" /> property. </summary>
	// Token: 0x02000461 RID: 1121
	[Bindable(false)]
	[Designer("System.Web.UI.Design.WebControls.LoginNameDesigner,System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultProperty("FormatString")]
	public class LoginName : WebControl
	{
		/// <summary>Provides a format item string to display.</summary>
		/// <returns>A string containing format items for displaying the user's name. The default value is "{0}".</returns>
		/// <exception cref="T:System.FormatException">The format string is not valid. </exception>
		// Token: 0x17000FDA RID: 4058
		// (get) Token: 0x06003675 RID: 13941 RVA: 0x000B024C File Offset: 0x000AE44C
		// (set) Token: 0x06003676 RID: 13942 RVA: 0x000B0279 File Offset: 0x000AE479
		[WebCategory("Appearance")]
		[DefaultValue("{0}")]
		[Localizable(true)]
		[WebSysDescription("LoginName_FormatString")]
		public virtual string FormatString
		{
			get
			{
				object obj = this.ViewState["FormatString"];
				if (obj != null)
				{
					return (string)obj;
				}
				return "{0}";
			}
			set
			{
				this.ViewState["FormatString"] = value;
			}
		}

		/// <summary>Gets a value that indicates whether the control should set the <see langword="disabled" /> attribute of the rendered HTML element to "disabled" when the control's <see cref="P:System.Web.UI.WebControls.WebControl.IsEnabled" /> property is <see langword="false" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="P:System.Web.UI.Control.RenderingCompatibility" /> property indicates an ASP.NET version lower than 4.0; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000FDB RID: 4059
		// (get) Token: 0x06003677 RID: 13943 RVA: 0x00085070 File Offset: 0x00083270
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return this.RenderingCompatibility < VersionUtil.Framework40;
			}
		}

		// Token: 0x17000FDC RID: 4060
		// (get) Token: 0x06003678 RID: 13944 RVA: 0x000B028C File Offset: 0x000AE48C
		internal string UserName
		{
			get
			{
				if (base.DesignMode)
				{
					return SR.GetString("LoginName_DesignModeUserName");
				}
				return LoginUtil.GetUserName(this);
			}
		}

		/// <summary>Renders the <see cref="T:System.Web.UI.WebControls.LoginName" /> control to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> control. </summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the rendered output.</param>
		// Token: 0x06003679 RID: 13945 RVA: 0x000B02A7 File Offset: 0x000AE4A7
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (!string.IsNullOrEmpty(this.UserName))
			{
				base.Render(writer);
			}
		}

		/// <summary>Renders the HTML opening tag of the control to the specified writer.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> object that represents the output stream that renders HTML content to the client.</param>
		// Token: 0x0600367A RID: 13946 RVA: 0x000B02BD File Offset: 0x000AE4BD
		public override void RenderBeginTag(HtmlTextWriter writer)
		{
			if (!string.IsNullOrEmpty(this.UserName))
			{
				base.RenderBeginTag(writer);
			}
		}

		/// <summary>Renders the HTML closing tag of the control to the specified writer.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> object that represents the output stream that renders HTML content to the client.</param>
		// Token: 0x0600367B RID: 13947 RVA: 0x000B02D3 File Offset: 0x000AE4D3
		public override void RenderEndTag(HtmlTextWriter writer)
		{
			if (!string.IsNullOrEmpty(this.UserName))
			{
				base.RenderEndTag(writer);
			}
		}

		/// <summary>Renders the contents of the control to the specified writer. This method is used primarily by control developers.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> object that represents the output stream that renders HTML content to the client.</param>
		/// <exception cref="T:System.FormatException">The <see cref="P:System.Web.UI.WebControls.LoginName.FormatString" /> property is not set to a valid format string.</exception>
		// Token: 0x0600367C RID: 13948 RVA: 0x000B02EC File Offset: 0x000AE4EC
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
			string text = this.UserName;
			if (!string.IsNullOrEmpty(text))
			{
				text = HttpUtility.HtmlEncode(text);
				string formatString = this.FormatString;
				if (formatString.Length == 0)
				{
					writer.Write(text);
					return;
				}
				try
				{
					writer.Write(string.Format(CultureInfo.CurrentCulture, formatString, new object[] { text }));
				}
				catch (FormatException ex)
				{
					throw new FormatException(SR.GetString("LoginName_InvalidFormatString"), ex);
				}
			}
		}

		// Token: 0x04002206 RID: 8710
		private const string _defaultFormatString = "{0}";
	}
}
