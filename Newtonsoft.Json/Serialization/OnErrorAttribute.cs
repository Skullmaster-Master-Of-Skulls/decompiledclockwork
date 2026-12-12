using System;

namespace Newtonsoft.Json.Serialization
{
	/// <summary>
	/// When applied to a method, specifies that the method is called when an error occurs serializing an object.
	/// </summary>
	// Token: 0x02000093 RID: 147
	[AttributeUsage(AttributeTargets.Method, Inherited = false)]
	public sealed class OnErrorAttribute : Attribute
	{
	}
}
