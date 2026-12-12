using System;

namespace System.Reflection
{
	/// <summary>Represents an object that provides a custom type.</summary>
	// Token: 0x020003F7 RID: 1015
	public interface ICustomTypeProvider
	{
		/// <summary>Gets the custom type provided by this object.</summary>
		/// <returns>The custom type.</returns>
		// Token: 0x0600263E RID: 9790
		Type GetCustomType();
	}
}
