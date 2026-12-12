using System;
using System.Web.Routing;

namespace System.Web.Mvc
{
	/// <summary>Defines the methods that are required for a controller.</summary>
	// Token: 0x020000FD RID: 253
	public interface IController
	{
		/// <summary>Executes the specified request context.</summary>
		/// <param name="requestContext">The request context.</param>
		// Token: 0x06000679 RID: 1657
		void Execute(RequestContext requestContext);
	}
}
