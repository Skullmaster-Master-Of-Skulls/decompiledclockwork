using System;
using System.Web.Routing;

namespace System.Web.Mvc.Routing
{
	/// <summary>Defines an abstraction for resolving inline constraints as instances of <see cref="T:System.Web.Routing.IRouteConstraint" />.</summary>
	// Token: 0x0200000B RID: 11
	public interface IInlineConstraintResolver
	{
		/// <summary>Resolves the inline constraint.</summary>
		/// <returns>The <see cref="T:System.Web.Routing.IRouteConstraint" /> the inline constraint was resolved to.</returns>
		/// <param name="inlineConstraint">The inline constraint to resolve.</param>
		// Token: 0x06000055 RID: 85
		IRouteConstraint ResolveConstraint(string inlineConstraint);
	}
}
