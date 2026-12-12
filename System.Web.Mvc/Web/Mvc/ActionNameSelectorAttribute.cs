using System;
using System.Reflection;

namespace System.Web.Mvc
{
	/// <summary>Represents an attribute that affects the selection of an action method.</summary>
	// Token: 0x02000174 RID: 372
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	public abstract class ActionNameSelectorAttribute : Attribute
	{
		/// <summary>Determines whether the action name is valid in the specified controller context.</summary>
		/// <returns>true if the action name is valid in the specified controller context; otherwise, false.</returns>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="actionName">The name of the action.</param>
		/// <param name="methodInfo">Information about the action method.</param>
		// Token: 0x060009AE RID: 2478
		public abstract bool IsValidName(ControllerContext controllerContext, string actionName, MethodInfo methodInfo);
	}
}
