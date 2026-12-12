using System;

namespace System.Configuration
{
	/// <summary>Provides validation of a <see cref="T:System.TimeSpan" /> object. This class cannot be inherited.</summary>
	// Token: 0x02000075 RID: 117
	public class PositiveTimeSpanValidator : ConfigurationValidatorBase
	{
		/// <summary>Determines whether the object type can be validated.</summary>
		/// <param name="type">The object type.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="type" /> parameter matches a <see cref="T:System.TimeSpan" /> object; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000493 RID: 1171 RVA: 0x00018F63 File Offset: 0x00017163
		public override bool CanValidate(Type type)
		{
			return type == typeof(TimeSpan);
		}

		/// <summary>Determines whether the value of an object is valid.</summary>
		/// <param name="value">The value of an object.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> cannot be resolved as a positive <see cref="T:System.TimeSpan" /> value.</exception>
		// Token: 0x06000494 RID: 1172 RVA: 0x00018F75 File Offset: 0x00017175
		public override void Validate(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if ((TimeSpan)value <= TimeSpan.Zero)
			{
				throw new ArgumentException(SR.GetString("Validator_timespan_value_must_be_positive"));
			}
		}
	}
}
