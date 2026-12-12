using System;
using System.Reflection;

namespace System.Web.Mvc
{
	/// <summary>Represents an attribute that is used to restrict an action method so that the method handles only HTTP POST requests.</summary>
	// Token: 0x02000169 RID: 361
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	public sealed class HttpPostAttribute : ActionMethodSelectorAttribute
	{
		/// <summary>Determines whether the action method post request is valid for the specified controller context.</summary>
		/// <returns>true if the action method request is valid for the specified controller context; otherwise, false.</returns>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="methodInfo">Information about the action method.</param>
		// Token: 0x0600096D RID: 2413 RVA: 0x0001A894 File Offset: 0x00018A94
		public override bool IsValidForRequest(ControllerContext controllerContext, MethodInfo methodInfo)
		{
			return HttpPostAttribute._innerAttribute.IsValidForRequest(controllerContext, methodInfo);
		}

		// Token: 0x04000287 RID: 647
		private static readonly AcceptVerbsAttribute _innerAttribute = new AcceptVerbsAttribute(HttpVerbs.Post);
	}
}
