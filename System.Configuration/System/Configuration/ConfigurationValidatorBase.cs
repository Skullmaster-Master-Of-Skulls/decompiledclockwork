using System;

namespace System.Configuration
{
	/// <summary>Acts as a base class for deriving a validation class so that a value of an object can be verified.</summary>
	// Token: 0x0200003E RID: 62
	public abstract class ConfigurationValidatorBase
	{
		/// <summary>Determines whether an object can be validated based on type.</summary>
		/// <param name="type">The object type.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="type" /> parameter value matches the expected <see langword="type" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060002D8 RID: 728 RVA: 0x0000871D File Offset: 0x0000691D
		public virtual bool CanValidate(Type type)
		{
			return false;
		}

		/// <summary>Determines whether the value of an object is valid.</summary>
		/// <param name="value">The object value.</param>
		// Token: 0x060002D9 RID: 729
		public abstract void Validate(object value);
	}
}
