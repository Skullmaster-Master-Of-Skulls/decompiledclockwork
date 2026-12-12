using System;

namespace Newtonsoft.Json.Serialization
{
	/// <summary>
	/// Represents a method that constructs an object.
	/// </summary>
	/// <typeparam name="T">The object type to create.</typeparam>
	// Token: 0x02000092 RID: 146
	// (Invoke) Token: 0x060007EC RID: 2028
	public delegate object ObjectConstructor<T>(params object[] args);
}
