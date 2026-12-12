using System;
using System.Text.RegularExpressions;

namespace System.Configuration
{
	/// <summary>Provides validation of a string based on the rules provided by a regular expression.</summary>
	// Token: 0x02000082 RID: 130
	public class RegexStringValidator : ConfigurationValidatorBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.RegexStringValidator" /> class.</summary>
		/// <param name="regex">A string that specifies a regular expression.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="regex" /> is null or an empty string ("").</exception>
		// Token: 0x060004E9 RID: 1257 RVA: 0x00019DF3 File Offset: 0x00017FF3
		public RegexStringValidator(string regex)
		{
			if (string.IsNullOrEmpty(regex))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("regex");
			}
			this._expression = regex;
			this._regex = new Regex(regex, RegexOptions.Compiled);
		}

		/// <summary>Determines whether the type of the object can be validated.</summary>
		/// <param name="type">The type of object.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="type" /> parameter matches a string; otherwise, <see langword="false" />.</returns>
		// Token: 0x060004EA RID: 1258 RVA: 0x00019E22 File Offset: 0x00018022
		public override bool CanValidate(Type type)
		{
			return type == typeof(string);
		}

		/// <summary>Determines whether the value of an object is valid.</summary>
		/// <param name="value">The value of an object.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> does not conform to the parameters of the <see cref="T:System.Text.RegularExpressions.Regex" /> class.</exception>
		// Token: 0x060004EB RID: 1259 RVA: 0x00019E34 File Offset: 0x00018034
		public override void Validate(object value)
		{
			ValidatorUtils.HelperParamValidation(value, typeof(string));
			if (value == null)
			{
				return;
			}
			Match match = this._regex.Match((string)value);
			if (!match.Success)
			{
				throw new ArgumentException(SR.GetString("Regex_validator_error", new object[] { this._expression }));
			}
		}

		// Token: 0x040002D9 RID: 729
		private string _expression;

		// Token: 0x040002DA RID: 730
		private Regex _regex;
	}
}
