using System;
using System.Reflection;

namespace System.Web.Mvc
{
	/// <summary>Represents an attribute that is used to indicate that a controller method is not an action method.</summary>
	// Token: 0x020001E6 RID: 486
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	public sealed class NonActionAttribute : ActionMethodSelectorAttribute
	{
		/// <summary>Determines whether the attribute marks a method that is not an action method by using the specified controller context.</summary>
		/// <returns>true if the attribute marks a valid non-action method; otherwise, false.</returns>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="methodInfo">The method information.</param>
		// Token: 0x06000EA2 RID: 3746 RVA: 0x00026B29 File Offset: 0x00024D29
		public override bool IsValidForRequest(ControllerContext controllerContext, MethodInfo methodInfo)
		{
			return false;
		}
	}
}
