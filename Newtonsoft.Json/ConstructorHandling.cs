using System;

namespace Newtonsoft.Json
{
	/// <summary>
	/// Specifies how constructors are used when initializing objects during deserialization by the <see cref="T:Newtonsoft.Json.JsonSerializer" />.
	/// </summary>
	// Token: 0x02000002 RID: 2
	public enum ConstructorHandling
	{
		/// <summary>
		/// First attempt to use the public default constructor, then fall back to a single parameterized constructor, then to the non-public default constructor.
		/// </summary>
		// Token: 0x04000002 RID: 2
		Default,
		/// <summary>
		/// Json.NET will use a non-public default constructor before falling back to a parameterized constructor.
		/// </summary>
		// Token: 0x04000003 RID: 3
		AllowNonPublicDefaultConstructor
	}
}
