using System;

namespace Google.Apis.Json
{
	/// <summary>
	/// All values of a type with this attribute are represented as a literal <c>null</c> in JSON.
	/// </summary>
	// Token: 0x02000020 RID: 32
	[AttributeUsage(AttributeTargets.Class)]
	public class JsonExplicitNullAttribute : Attribute
	{
	}
}
