using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Performs user-defined validation on an input control.</summary>
	// Token: 0x020003AB RID: 939
	[DefaultEvent("ServerValidate")]
	[ToolboxData("<{0}:CustomValidator runat=\"server\" ErrorMessage=\"CustomValidator\"></{0}:CustomValidator>")]
	public class CustomValidator : BaseValidator
	{
		/// <summary>Gets or sets the name of the custom client-side script function used for validation.</summary>
		/// <returns>The name of the custom client script function used for validation. The default value is <see cref="F:System.String.Empty" />, which indicates that this property is not set.The function name should not include any parentheses or parameters.</returns>
		// Token: 0x17000CEF RID: 3311
		// (get) Token: 0x06002D54 RID: 11604 RVA: 0x00094328 File Offset: 0x00092528
		// (set) Token: 0x06002D55 RID: 11605 RVA: 0x00094355 File Offset: 0x00092555
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue("")]
		[WebSysDescription("CustomValidator_ClientValidationFunction")]
		public string ClientValidationFunction
		{
			get
			{
				object obj = this.ViewState["ClientValidationFunction"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ClientValidationFunction"] = value;
			}
		}

		/// <summary>Gets or sets a Boolean value indicating whether empty text should be validated.</summary>
		/// <returns>
		///     <see langword="true" /> if empty text should be validated; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000CF0 RID: 3312
		// (get) Token: 0x06002D56 RID: 11606 RVA: 0x00094368 File Offset: 0x00092568
		// (set) Token: 0x06002D57 RID: 11607 RVA: 0x00094391 File Offset: 0x00092591
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue(false)]
		[WebSysDescription("CustomValidator_ValidateEmptyText")]
		public bool ValidateEmptyText
		{
			get
			{
				object obj = this.ViewState["ValidateEmptyText"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["ValidateEmptyText"] = value;
			}
		}

		/// <summary>Occurs when validation is performed on the server.</summary>
		// Token: 0x14000067 RID: 103
		// (add) Token: 0x06002D58 RID: 11608 RVA: 0x000943A9 File Offset: 0x000925A9
		// (remove) Token: 0x06002D59 RID: 11609 RVA: 0x000943BC File Offset: 0x000925BC
		[WebSysDescription("CustomValidator_ServerValidate")]
		public event ServerValidateEventHandler ServerValidate
		{
			add
			{
				base.Events.AddHandler(CustomValidator.EventServerValidate, value);
			}
			remove
			{
				base.Events.RemoveHandler(CustomValidator.EventServerValidate, value);
			}
		}

		/// <summary>Adds the properties of the <see cref="T:System.Web.UI.WebControls.CustomValidator" /> control to the output stream for rendering on the client.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> that contains the output stream for rendering on the client. </param>
		// Token: 0x06002D5A RID: 11610 RVA: 0x000943D0 File Offset: 0x000925D0
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			if (base.RenderUplevel)
			{
				string clientID = this.ClientID;
				HtmlTextWriter htmlTextWriter = ((base.EnableLegacyRendering || base.IsUnobtrusive) ? writer : null);
				base.AddExpandoAttribute(htmlTextWriter, clientID, "evaluationfunction", "CustomValidatorEvaluateIsValid", false);
				if (this.ClientValidationFunction.Length > 0)
				{
					base.AddExpandoAttribute(htmlTextWriter, clientID, "clientvalidationfunction", this.ClientValidationFunction);
					if (this.ValidateEmptyText)
					{
						base.AddExpandoAttribute(htmlTextWriter, clientID, "validateemptytext", "true", false);
					}
				}
			}
		}

		/// <summary>Checks the properties of the control for valid values.</summary>
		/// <returns>
		///     <see langword="true" /> if the control properties are valid; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002D5B RID: 11611 RVA: 0x00094458 File Offset: 0x00092658
		protected override bool ControlPropertiesValid()
		{
			string controlToValidate = base.ControlToValidate;
			if (controlToValidate.Length > 0)
			{
				base.CheckControlValidationProperty(controlToValidate, "ControlToValidate");
			}
			return true;
		}

		/// <summary>Overrides the <see cref="M:System.Web.UI.MobileControls.BaseValidator.EvaluateIsValid" /> method.</summary>
		/// <returns>
		///     <see langword="true" /> if the value in the input control is valid; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002D5C RID: 11612 RVA: 0x00094484 File Offset: 0x00092684
		protected override bool EvaluateIsValid()
		{
			string text = string.Empty;
			string controlToValidate = base.ControlToValidate;
			if (controlToValidate.Length > 0)
			{
				text = base.GetControlValidationValue(controlToValidate);
				if ((text == null || text.Trim().Length == 0) && !this.ValidateEmptyText)
				{
					return true;
				}
			}
			return this.OnServerValidate(text);
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.CustomValidator.ServerValidate" /> event for the <see cref="T:System.Web.UI.WebControls.CustomValidator" /> control.</summary>
		/// <param name="value">The value to validate. </param>
		/// <returns>
		///     <see langword="true" /> if the value specified by the <paramref name="value" /> parameter passes validation; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002D5D RID: 11613 RVA: 0x000944D0 File Offset: 0x000926D0
		protected virtual bool OnServerValidate(string value)
		{
			ServerValidateEventHandler serverValidateEventHandler = (ServerValidateEventHandler)base.Events[CustomValidator.EventServerValidate];
			ServerValidateEventArgs e = new ServerValidateEventArgs(value, true);
			if (serverValidateEventHandler != null)
			{
				serverValidateEventHandler(this, e);
				return e.IsValid;
			}
			return true;
		}

		// Token: 0x04001F7D RID: 8061
		private static readonly object EventServerValidate = new object();
	}
}
