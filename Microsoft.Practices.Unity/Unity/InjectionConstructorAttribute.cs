using System;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// This attribute is used to indicate which constructor to choose when
	/// the container attempts to build a type.
	/// </summary>
	// Token: 0x02000009 RID: 9
	[AttributeUsage(AttributeTargets.Constructor)]
	public sealed class InjectionConstructorAttribute : Attribute
	{
	}
}
