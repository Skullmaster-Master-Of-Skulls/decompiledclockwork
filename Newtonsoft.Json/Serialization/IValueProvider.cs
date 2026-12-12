using System;

namespace Newtonsoft.Json.Serialization
{
	/// <summary>
	/// Provides methods to get and set values.
	/// </summary>
	// Token: 0x02000078 RID: 120
	public interface IValueProvider
	{
		/// <summary>
		/// Sets the value.
		/// </summary>
		/// <param name="target">The target to set the value on.</param>
		/// <param name="value">The value to set on the target.</param>
		// Token: 0x06000650 RID: 1616
		void SetValue(object target, object value);

		/// <summary>
		/// Gets the value.
		/// </summary>
		/// <param name="target">The target to get the value from.</param>
		/// <returns>The value.</returns>
		// Token: 0x06000651 RID: 1617
		object GetValue(object target);
	}
}
