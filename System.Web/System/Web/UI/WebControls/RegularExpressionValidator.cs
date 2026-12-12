using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Text.RegularExpressions;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Validates whether the value of an associated input control matches the pattern specified by a regular expression.</summary>
	// Token: 0x020004AF RID: 1199
	[ToolboxData("<{0}:RegularExpressionValidator runat=\"server\" ErrorMessage=\"RegularExpressionValidator\"></{0}:RegularExpressionValidator>")]
	public class RegularExpressionValidator : BaseValidator
	{
		/// <summary>Gets or sets the regular expression that determines the pattern used to validate a field.</summary>
		/// <returns>A string that specifies the regular expression used to validate a field for format. The default is <see cref="F:System.String.Empty" />.</returns>
		/// <exception cref="T:System.Web.HttpException">The regular expression is not properly formed. </exception>
		// Token: 0x1700117F RID: 4479
		// (get) Token: 0x06003BEB RID: 15339 RVA: 0x000C26C0 File Offset: 0x000C08C0
		// (set) Token: 0x06003BEC RID: 15340 RVA: 0x000C26F0 File Offset: 0x000C08F0
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.WebControls.RegexTypeEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[WebSysDescription("RegularExpressionValidator_ValidationExpression")]
		public string ValidationExpression
		{
			get
			{
				object obj = this.ViewState["ValidationExpression"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				try
				{
					Regex.IsMatch(string.Empty, value);
				}
				catch (Exception ex)
				{
					throw new HttpException(SR.GetString("Validator_bad_regex", new object[] { value }), ex);
				}
				this.ViewState["ValidationExpression"] = value;
			}
		}

		/// <summary>Gets or set the maximum time interval to execute a single matching operation before the operation times out.</summary>
		/// <returns>The maximum time interval to execute a single matching operation before the operation times out.</returns>
		// Token: 0x17001180 RID: 4480
		// (get) Token: 0x06003BED RID: 15341 RVA: 0x000C2748 File Offset: 0x000C0948
		// (set) Token: 0x06003BEE RID: 15342 RVA: 0x000C2750 File Offset: 0x000C0950
		public int? MatchTimeout { get; set; }

		/// <summary>Adds to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object the HTML attributes and styles that need to be rendered for the control. </summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client.</param>
		// Token: 0x06003BEF RID: 15343 RVA: 0x000C275C File Offset: 0x000C095C
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			if (base.RenderUplevel)
			{
				string clientID = this.ClientID;
				HtmlTextWriter htmlTextWriter = ((base.EnableLegacyRendering || base.IsUnobtrusive) ? writer : null);
				base.AddExpandoAttribute(htmlTextWriter, clientID, "evaluationfunction", "RegularExpressionValidatorEvaluateIsValid", false);
				if (this.ValidationExpression.Length > 0)
				{
					base.AddExpandoAttribute(htmlTextWriter, clientID, "validationexpression", this.ValidationExpression);
				}
			}
		}

		/// <summary>Indicates whether the value in the input control is valid.</summary>
		/// <returns>
		///     <see langword="true" /> if the value in the input control is valid; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003BF0 RID: 15344 RVA: 0x000C27C8 File Offset: 0x000C09C8
		protected override bool EvaluateIsValid()
		{
			string controlValidationValue = base.GetControlValidationValue(base.ControlToValidate);
			if (controlValidationValue == null || controlValidationValue.Trim().Length == 0)
			{
				return true;
			}
			bool flag;
			try
			{
				Match match = RegexUtil.Match(controlValidationValue, this.ValidationExpression, RegexOptions.None, this.MatchTimeout);
				flag = match.Success && match.Index == 0 && match.Length == controlValidationValue.Length;
			}
			catch (ArgumentOutOfRangeException)
			{
				throw;
			}
			catch
			{
				flag = true;
			}
			return flag;
		}
	}
}
