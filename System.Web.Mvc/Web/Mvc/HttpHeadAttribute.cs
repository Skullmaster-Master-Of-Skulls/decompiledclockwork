using System;
using System.Reflection;

namespace System.Web.Mvc
{
	/// <summary>Specifies that the HTTP request must be the HTTP HEAD method.</summary>
	// Token: 0x02000087 RID: 135
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	public sealed class HttpHeadAttribute : ActionMethodSelectorAttribute
	{
		/// <summary>Determines whether the action method request is valid for the specified controller context.</summary>
		/// <returns>true if the action method request is valid for the specified controller context; otherwise, false.</returns>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="methodInfo">Information about the action method.</param>
		// Token: 0x060003F1 RID: 1009 RVA: 0x0000BBFB File Offset: 0x00009DFB
		public override bool IsValidForRequest(ControllerContext controllerContext, MethodInfo methodInfo)
		{
			return HttpHeadAttribute._innerAttribute.IsValidForRequest(controllerContext, methodInfo);
		}

		// Token: 0x04000111 RID: 273
		private static readonly AcceptVerbsAttribute _innerAttribute = new AcceptVerbsAttribute(HttpVerbs.Head);
	}
}
