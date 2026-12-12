using System;

namespace System.Web.Mvc
{
	/// <summary>Represents an attribute that marks controllers and actions to skip the <see cref="T:System.Web.Mvc.AuthorizeAttribute" /> during authorization.</summary>
	// Token: 0x02000055 RID: 85
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	public sealed class AllowAnonymousAttribute : Attribute
	{
	}
}
