using System;
using System.Reflection;

namespace System.Web.Mvc
{
	/// <summary>Represents an attribute that is used to influence the selection of an action method.</summary>
	// Token: 0x02000086 RID: 134
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	public abstract class ActionMethodSelectorAttribute : Attribute
	{
		/// <summary>Determines whether the action method selection is valid for the specified controller context.</summary>
		/// <returns>true if the action method selection is valid for the specified controller context; otherwise, false.</returns>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="methodInfo">Information about the action method.</param>
		// Token: 0x060003EF RID: 1007
		public abstract bool IsValidForRequest(ControllerContext controllerContext, MethodInfo methodInfo);
	}
}
