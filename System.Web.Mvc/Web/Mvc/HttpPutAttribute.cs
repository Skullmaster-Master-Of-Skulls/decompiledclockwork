using System;
using System.Reflection;

namespace System.Web.Mvc
{
	/// <summary>Represents an attribute that is used to restrict an action method so that the method handles only HTTP PUT requests.</summary>
	// Token: 0x0200013F RID: 319
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	public sealed class HttpPutAttribute : ActionMethodSelectorAttribute
	{
		/// <summary>Determines whether the action method put request is valid for the specified controller context.</summary>
		/// <returns>true if the action method request is valid for the specified controller context; otherwise, false.</returns>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="methodInfo">Information about the action method.</param>
		// Token: 0x06000835 RID: 2101 RVA: 0x00016921 File Offset: 0x00014B21
		public override bool IsValidForRequest(ControllerContext controllerContext, MethodInfo methodInfo)
		{
			return HttpPutAttribute._innerAttribute.IsValidForRequest(controllerContext, methodInfo);
		}

		// Token: 0x04000246 RID: 582
		private static readonly AcceptVerbsAttribute _innerAttribute = new AcceptVerbsAttribute(HttpVerbs.Put);
	}
}
