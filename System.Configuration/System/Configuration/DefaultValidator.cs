using System;

namespace System.Configuration
{
	/// <summary>Provides validation of an object. This class cannot be inherited.</summary>
	// Token: 0x02000053 RID: 83
	public sealed class DefaultValidator : ConfigurationValidatorBase
	{
		/// <summary>Determines whether an object can be validated, based on type.</summary>
		/// <param name="type">The object type.</param>
		/// <returns>
		///   <see langword="true" /> for all types being validated.</returns>
		// Token: 0x06000353 RID: 851 RVA: 0x0000871A File Offset: 0x0000691A
		public override bool CanValidate(Type type)
		{
			return true;
		}

		/// <summary>Determines whether the value of an object is valid.</summary>
		/// <param name="value">The object value.</param>
		// Token: 0x06000354 RID: 852 RVA: 0x00005E40 File Offset: 0x00004040
		public override void Validate(object value)
		{
		}
	}
}
