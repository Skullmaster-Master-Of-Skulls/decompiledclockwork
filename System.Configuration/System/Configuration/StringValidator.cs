using System;

namespace System.Configuration
{
	/// <summary>Provides validation of a string.</summary>
	// Token: 0x02000091 RID: 145
	public class StringValidator : ConfigurationValidatorBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.StringValidator" /> class, based on a supplied parameter.</summary>
		/// <param name="minLength">An integer that specifies the minimum length of the string value.</param>
		// Token: 0x060005EB RID: 1515 RVA: 0x0001C98B File Offset: 0x0001AB8B
		public StringValidator(int minLength)
			: this(minLength, int.MaxValue, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.StringValidator" /> class, based on supplied parameters.</summary>
		/// <param name="minLength">An integer that specifies the minimum length of the string value.</param>
		/// <param name="maxLength">An integer that specifies the maximum length of the string value.</param>
		// Token: 0x060005EC RID: 1516 RVA: 0x0001C99A File Offset: 0x0001AB9A
		public StringValidator(int minLength, int maxLength)
			: this(minLength, maxLength, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.StringValidator" /> class, based on supplied parameters.</summary>
		/// <param name="minLength">An integer that specifies the minimum length of the string value.</param>
		/// <param name="maxLength">An integer that specifies the maximum length of the string value.</param>
		/// <param name="invalidCharacters">A string that represents invalid characters.</param>
		// Token: 0x060005ED RID: 1517 RVA: 0x0001C9A5 File Offset: 0x0001ABA5
		public StringValidator(int minLength, int maxLength, string invalidCharacters)
		{
			this._minLength = minLength;
			this._maxLength = maxLength;
			this._invalidChars = invalidCharacters;
		}

		/// <summary>Determines whether an object can be validated based on type.</summary>
		/// <param name="type">The object type.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="type" /> parameter matches a string; otherwise, <see langword="false" />.</returns>
		// Token: 0x060005EE RID: 1518 RVA: 0x00019E22 File Offset: 0x00018022
		public override bool CanValidate(Type type)
		{
			return type == typeof(string);
		}

		/// <summary>Determines whether the value of an object is valid.</summary>
		/// <param name="value">The object value.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> is less than <paramref name="minValue" /> or greater than <paramref name="maxValue" /> as defined in the constructor.  
		/// -or-
		///  <paramref name="value" /> contains invalid characters.</exception>
		// Token: 0x060005EF RID: 1519 RVA: 0x0001C9C4 File Offset: 0x0001ABC4
		public override void Validate(object value)
		{
			ValidatorUtils.HelperParamValidation(value, typeof(string));
			string text = value as string;
			int num = ((text == null) ? 0 : text.Length);
			if (num < this._minLength)
			{
				throw new ArgumentException(SR.GetString("Validator_string_min_length", new object[] { this._minLength }));
			}
			if (num > this._maxLength)
			{
				throw new ArgumentException(SR.GetString("Validator_string_max_length", new object[] { this._maxLength }));
			}
			if (num > 0 && this._invalidChars != null && this._invalidChars.Length > 0)
			{
				char[] array = new char[this._invalidChars.Length];
				this._invalidChars.CopyTo(0, array, 0, this._invalidChars.Length);
				if (text.IndexOfAny(array) != -1)
				{
					throw new ArgumentException(SR.GetString("Validator_string_invalid_chars", new object[] { this._invalidChars }));
				}
			}
		}

		// Token: 0x0400034B RID: 843
		private int _minLength;

		// Token: 0x0400034C RID: 844
		private int _maxLength;

		// Token: 0x0400034D RID: 845
		private string _invalidChars;
	}
}
