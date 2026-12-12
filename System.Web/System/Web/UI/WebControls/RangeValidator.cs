using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Checks whether the value of an input control is within a specified range of values.</summary>
	// Token: 0x020004A9 RID: 1193
	[ToolboxData("<{0}:RangeValidator runat=\"server\" ErrorMessage=\"RangeValidator\"></{0}:RangeValidator>")]
	public class RangeValidator : BaseCompareValidator
	{
		/// <summary>Gets or sets the maximum value of the validation range.</summary>
		/// <returns>The maximum value of the validation range. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17001178 RID: 4472
		// (get) Token: 0x06003BC9 RID: 15305 RVA: 0x000C2164 File Offset: 0x000C0364
		// (set) Token: 0x06003BCA RID: 15306 RVA: 0x000C2191 File Offset: 0x000C0391
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue("")]
		[WebSysDescription("RangeValidator_MaximumValue")]
		public string MaximumValue
		{
			get
			{
				object obj = this.ViewState["MaximumValue"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["MaximumValue"] = value;
			}
		}

		/// <summary>Gets or sets the minimum value of the validation range.</summary>
		/// <returns>The minimum value of the validation range. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17001179 RID: 4473
		// (get) Token: 0x06003BCB RID: 15307 RVA: 0x000C21A4 File Offset: 0x000C03A4
		// (set) Token: 0x06003BCC RID: 15308 RVA: 0x000C21D1 File Offset: 0x000C03D1
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue("")]
		[WebSysDescription("RangeValidator_MinmumValue")]
		public string MinimumValue
		{
			get
			{
				object obj = this.ViewState["MinimumValue"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["MinimumValue"] = value;
			}
		}

		/// <summary>Adds the HTML attributes and styles for the control that need to be rendered to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object. </summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client.</param>
		// Token: 0x06003BCD RID: 15309 RVA: 0x000C21E4 File Offset: 0x000C03E4
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			if (base.RenderUplevel)
			{
				string clientID = this.ClientID;
				HtmlTextWriter htmlTextWriter = ((base.EnableLegacyRendering || base.IsUnobtrusive) ? writer : null);
				base.AddExpandoAttribute(htmlTextWriter, clientID, "evaluationfunction", "RangeValidatorEvaluateIsValid", false);
				string text = this.MaximumValue;
				string text2 = this.MinimumValue;
				if (base.CultureInvariantValues)
				{
					text = base.ConvertCultureInvariantToCurrentCultureFormat(text, base.Type);
					text2 = base.ConvertCultureInvariantToCurrentCultureFormat(text2, base.Type);
				}
				base.AddExpandoAttribute(htmlTextWriter, clientID, "maximumvalue", text);
				base.AddExpandoAttribute(htmlTextWriter, clientID, "minimumvalue", text2);
			}
		}

		/// <summary>This is a check of properties to determine any errors made by the developer. </summary>
		/// <returns>
		///     <see langword="true" /> if the control properties are valid; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003BCE RID: 15310 RVA: 0x000C227D File Offset: 0x000C047D
		protected override bool ControlPropertiesValid()
		{
			this.ValidateValues();
			return base.ControlPropertiesValid();
		}

		/// <summary>Determines whether the content in the input control is valid.</summary>
		/// <returns>
		///     <see langword="true" /> if the control is valid; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003BCF RID: 15311 RVA: 0x000C228C File Offset: 0x000C048C
		protected override bool EvaluateIsValid()
		{
			string text = base.GetControlValidationValue(base.ControlToValidate);
			if (text.Trim().Length == 0)
			{
				return true;
			}
			if (base.Type == ValidationDataType.Date && !this.DetermineRenderUplevel() && !base.IsInStandardDateFormat(text))
			{
				text = base.ConvertToShortDateString(text);
			}
			return BaseCompareValidator.Compare(text, false, this.MinimumValue, base.CultureInvariantValues, ValidationCompareOperator.GreaterThanEqual, base.Type) && BaseCompareValidator.Compare(text, false, this.MaximumValue, base.CultureInvariantValues, ValidationCompareOperator.LessThanEqual, base.Type);
		}

		// Token: 0x06003BD0 RID: 15312 RVA: 0x000C2310 File Offset: 0x000C0510
		private void ValidateValues()
		{
			string maximumValue = this.MaximumValue;
			if (!BaseCompareValidator.CanConvert(maximumValue, base.Type, base.CultureInvariantValues))
			{
				string text = "Validator_value_bad_type";
				object[] array = new string[]
				{
					maximumValue,
					"MaximumValue",
					this.ID,
					PropertyConverter.EnumToString(typeof(ValidationDataType), base.Type)
				};
				throw new HttpException(SR.GetString(text, array));
			}
			string minimumValue = this.MinimumValue;
			if (!BaseCompareValidator.CanConvert(minimumValue, base.Type, base.CultureInvariantValues))
			{
				string text2 = "Validator_value_bad_type";
				object[] array = new string[]
				{
					minimumValue,
					"MinimumValue",
					this.ID,
					PropertyConverter.EnumToString(typeof(ValidationDataType), base.Type)
				};
				throw new HttpException(SR.GetString(text2, array));
			}
			if (BaseCompareValidator.Compare(minimumValue, base.CultureInvariantValues, maximumValue, base.CultureInvariantValues, ValidationCompareOperator.GreaterThan, base.Type))
			{
				string text3 = "Validator_range_overalap";
				object[] array = new string[] { maximumValue, minimumValue, this.ID };
				throw new HttpException(SR.GetString(text3, array));
			}
		}
	}
}
