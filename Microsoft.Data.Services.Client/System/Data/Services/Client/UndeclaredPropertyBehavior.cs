using System;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Indicates DataServiceContext's behavior on undeclared property in entity/complex value.
	/// </summary>
	// Token: 0x0200012C RID: 300
	public enum UndeclaredPropertyBehavior
	{
		/// <summary>
		/// The default value, implies respecting DataServiceContext.IgnoreMissingProperties boolean.
		/// Note: IgnoreMissingProperties==false is to throw exception on undeclared property in entity.
		/// IgnoreMissingProperties==true is to read undeclared property in entity.
		/// </summary>
		// Token: 0x040005BE RID: 1470
		None,
		/// <summary>
		/// Sliently ignores undeclared property.
		/// </summary>
		// Token: 0x040005BF RID: 1471
		Ignore,
		/// <summary>
		/// Supports undeclared property.
		/// </summary>
		// Token: 0x040005C0 RID: 1472
		Support
	}
}
