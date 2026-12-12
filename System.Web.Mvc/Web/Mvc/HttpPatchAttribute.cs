using System;
using System.Reflection;

namespace System.Web.Mvc
{
	/// <summary>Represents an attribute that is used to restrict an action method so that the method handles only HTTP PATCH requests.</summary>
	// Token: 0x02000089 RID: 137
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	public sealed class HttpPatchAttribute : ActionMethodSelectorAttribute
	{
		/// <summary>Determines whether the action method request is valid for the specified controller context.</summary>
		/// <returns>true if the action method request is valid for the specified controller context; otherwise, false.</returns>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="methodInfo">Information about the action method.</param>
		// Token: 0x060003F7 RID: 1015 RVA: 0x0000BC43 File Offset: 0x00009E43
		public override bool IsValidForRequest(ControllerContext controllerContext, MethodInfo methodInfo)
		{
			return HttpPatchAttribute._innerAttribute.IsValidForRequest(controllerContext, methodInfo);
		}

		// Token: 0x04000113 RID: 275
		private static readonly AcceptVerbsAttribute _innerAttribute = new AcceptVerbsAttribute(HttpVerbs.Patch);
	}
}
