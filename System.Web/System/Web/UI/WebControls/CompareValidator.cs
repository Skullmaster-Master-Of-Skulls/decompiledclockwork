using System;
using System.ComponentModel;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Compares the value entered by the user in an input control with the value entered in another input control, or with a constant value.</summary>
	// Token: 0x0200039A RID: 922
	[ToolboxData("<{0}:CompareValidator runat=\"server\" ErrorMessage=\"CompareValidator\"></{0}:CompareValidator>")]
	public class CompareValidator : BaseCompareValidator
	{
		/// <summary>Gets or sets the input control to compare with the input control being validated.</summary>
		/// <returns>The input control to compare with the input control being validated. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000C83 RID: 3203
		// (get) Token: 0x06002C22 RID: 11298 RVA: 0x0008FFE8 File Offset: 0x0008E1E8
		// (set) Token: 0x06002C23 RID: 11299 RVA: 0x00090015 File Offset: 0x0008E215
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue("")]
		[WebSysDescription("CompareValidator_ControlToCompare")]
		[TypeConverter(typeof(ValidatedControlConverter))]
		public string ControlToCompare
		{
			get
			{
				object obj = this.ViewState["ControlToCompare"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ControlToCompare"] = value;
			}
		}

		/// <summary>Gets or sets the comparison operation to perform.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.ValidationCompareOperator" /> values. The default value is <see langword="Equal" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified comparison operator is not one of the <see cref="T:System.Web.UI.WebControls.ValidationCompareOperator" /> values. </exception>
		// Token: 0x17000C84 RID: 3204
		// (get) Token: 0x06002C24 RID: 11300 RVA: 0x00090028 File Offset: 0x0008E228
		// (set) Token: 0x06002C25 RID: 11301 RVA: 0x00090051 File Offset: 0x0008E251
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue(ValidationCompareOperator.Equal)]
		[WebSysDescription("CompareValidator_Operator")]
		public ValidationCompareOperator Operator
		{
			get
			{
				object obj = this.ViewState["Operator"];
				if (obj != null)
				{
					return (ValidationCompareOperator)obj;
				}
				return ValidationCompareOperator.Equal;
			}
			set
			{
				if (value < ValidationCompareOperator.Equal || value > ValidationCompareOperator.DataTypeCheck)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["Operator"] = value;
			}
		}

		/// <summary>Gets or sets a constant value to compare with the value entered by the user in the input control being validated.</summary>
		/// <returns>The constant value to compare with the value entered by the user in the input control being validated. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000C85 RID: 3205
		// (get) Token: 0x06002C26 RID: 11302 RVA: 0x0009007C File Offset: 0x0008E27C
		// (set) Token: 0x06002C27 RID: 11303 RVA: 0x000900A9 File Offset: 0x0008E2A9
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue("")]
		[WebSysDescription("CompareValidator_ValueToCompare")]
		public string ValueToCompare
		{
			get
			{
				object obj = this.ViewState["ValueToCompare"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ValueToCompare"] = value;
			}
		}

		/// <summary>Adds the attributes of this control to the output stream for rendering on the client.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> that contains the output stream for rendering on the client. </param>
		// Token: 0x06002C28 RID: 11304 RVA: 0x000900BC File Offset: 0x0008E2BC
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			if (base.RenderUplevel)
			{
				string clientID = this.ClientID;
				HtmlTextWriter htmlTextWriter = ((base.EnableLegacyRendering || base.IsUnobtrusive) ? writer : null);
				base.AddExpandoAttribute(htmlTextWriter, clientID, "evaluationfunction", "CompareValidatorEvaluateIsValid", false);
				if (this.ControlToCompare.Length > 0)
				{
					string controlRenderID = base.GetControlRenderID(this.ControlToCompare);
					base.AddExpandoAttribute(htmlTextWriter, clientID, "controltocompare", controlRenderID);
					base.AddExpandoAttribute(htmlTextWriter, clientID, "controlhookup", controlRenderID);
				}
				if (this.ValueToCompare.Length > 0)
				{
					string text = this.ValueToCompare;
					if (base.CultureInvariantValues)
					{
						text = base.ConvertCultureInvariantToCurrentCultureFormat(text, base.Type);
					}
					base.AddExpandoAttribute(htmlTextWriter, clientID, "valuetocompare", text);
				}
				if (this.Operator != ValidationCompareOperator.Equal)
				{
					base.AddExpandoAttribute(htmlTextWriter, clientID, "operator", PropertyConverter.EnumToString(typeof(ValidationCompareOperator), this.Operator), false);
				}
			}
		}

		/// <summary>Checks the properties of the control for valid values.</summary>
		/// <returns>
		///     <see langword="true" /> if the control properties are valid; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.Web.HttpException">
		///         <see cref="P:System.Web.UI.WebControls.BaseValidator.ControlToValidate" /> and <see cref="P:System.Web.UI.WebControls.CompareValidator.ControlToCompare" /> have the same <see cref="P:System.Web.UI.Control.ID" />.</exception>
		/// <exception cref="T:System.Web.HttpException">The value of a target property cannot be converted to the expected <see cref="T:System.Type" />.</exception>
		// Token: 0x06002C29 RID: 11305 RVA: 0x000901AC File Offset: 0x0008E3AC
		protected override bool ControlPropertiesValid()
		{
			if (this.ControlToCompare.Length > 0)
			{
				base.CheckControlValidationProperty(this.ControlToCompare, "ControlToCompare");
				if (StringUtil.EqualsIgnoreCase(base.ControlToValidate, this.ControlToCompare))
				{
					throw new HttpException(SR.GetString("Validator_bad_compare_control", new object[] { this.ID, this.ControlToCompare }));
				}
			}
			else if (this.Operator != ValidationCompareOperator.DataTypeCheck && !BaseCompareValidator.CanConvert(this.ValueToCompare, base.Type, base.CultureInvariantValues))
			{
				string text = "Validator_value_bad_type";
				object[] array = new string[]
				{
					this.ValueToCompare,
					"ValueToCompare",
					this.ID,
					PropertyConverter.EnumToString(typeof(ValidationDataType), base.Type)
				};
				throw new HttpException(SR.GetString(text, array));
			}
			return base.ControlPropertiesValid();
		}

		/// <summary>When overridden in a derived class, this method contains the code to determine whether the value in the input control is valid.</summary>
		/// <returns>
		///     <see langword="true" /> if the value in the input control is valid; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002C2A RID: 11306 RVA: 0x00090290 File Offset: 0x0008E490
		protected override bool EvaluateIsValid()
		{
			string text = base.GetControlValidationValue(base.ControlToValidate);
			if (text.Trim().Length == 0)
			{
				return true;
			}
			bool flag = base.Type == ValidationDataType.Date && !this.DetermineRenderUplevel();
			if (flag && !base.IsInStandardDateFormat(text))
			{
				text = base.ConvertToShortDateString(text);
			}
			bool flag2 = false;
			string text2 = string.Empty;
			if (this.ControlToCompare.Length > 0)
			{
				text2 = base.GetControlValidationValue(this.ControlToCompare);
				if (flag && !base.IsInStandardDateFormat(text2))
				{
					text2 = base.ConvertToShortDateString(text2);
				}
			}
			else
			{
				text2 = this.ValueToCompare;
				flag2 = base.CultureInvariantValues;
			}
			return BaseCompareValidator.Compare(text, false, text2, flag2, this.Operator, base.Type);
		}
	}
}
