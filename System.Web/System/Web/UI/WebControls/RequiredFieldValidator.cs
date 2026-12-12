using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Makes the associated input control a required field.</summary>
	// Token: 0x020004BA RID: 1210
	[ToolboxData("<{0}:RequiredFieldValidator runat=\"server\" ErrorMessage=\"RequiredFieldValidator\"></{0}:RequiredFieldValidator>")]
	public class RequiredFieldValidator : BaseValidator
	{
		/// <summary>Gets or sets the initial value of the associated input control.</summary>
		/// <returns>A string that specifies the initial value of the associated input control. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x170011AB RID: 4523
		// (get) Token: 0x06003C6E RID: 15470 RVA: 0x000C3F08 File Offset: 0x000C2108
		// (set) Token: 0x06003C6F RID: 15471 RVA: 0x000C3F35 File Offset: 0x000C2135
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue("")]
		[WebSysDescription("RequiredFieldValidator_InitialValue")]
		public string InitialValue
		{
			get
			{
				object obj = this.ViewState["InitialValue"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["InitialValue"] = value;
			}
		}

		/// <summary>Adds the HTML attributes and styles that need to be rendered for the control to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client.</param>
		// Token: 0x06003C70 RID: 15472 RVA: 0x000C3F48 File Offset: 0x000C2148
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			if (base.RenderUplevel)
			{
				string clientID = this.ClientID;
				HtmlTextWriter htmlTextWriter = ((base.EnableLegacyRendering || base.IsUnobtrusive) ? writer : null);
				base.AddExpandoAttribute(htmlTextWriter, clientID, "evaluationfunction", "RequiredFieldValidatorEvaluateIsValid", false);
				base.AddExpandoAttribute(htmlTextWriter, clientID, "initialvalue", this.InitialValue);
			}
		}

		/// <summary>Called during the validation stage when ASP.NET processes a Web Form.</summary>
		/// <returns>
		///     <see langword="true" /> if the value in the input control is valid; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003C71 RID: 15473 RVA: 0x000C3FA8 File Offset: 0x000C21A8
		protected override bool EvaluateIsValid()
		{
			string controlValidationValue = base.GetControlValidationValue(base.ControlToValidate);
			return controlValidationValue == null || !controlValidationValue.Trim().Equals(this.InitialValue.Trim());
		}
	}
}
