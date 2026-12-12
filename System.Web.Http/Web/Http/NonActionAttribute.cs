using System;

namespace System.Web.Http
{
	/// <summary>Represents an attribute that is used to indicate that a controller method is not an action method.</summary>
	// Token: 0x02000112 RID: 274
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	public sealed class NonActionAttribute : Attribute
	{
	}
}
