using System;

namespace System.Web.Http.Routing
{
	/// <summary> Defines an abstraction for resolving inline constraints as instances of <see cref="T:System.Web.Http.Routing.IHttpRouteConstraint" />. </summary>
	// Token: 0x02000011 RID: 17
	public interface IInlineConstraintResolver
	{
		/// <summary> Resolves the inline constraint. </summary>
		/// <returns>The <see cref="T:System.Web.Http.Routing.IHttpRouteConstraint" /> the inline constraint was resolved to.</returns>
		/// <param name="inlineConstraint">The inline constraint to resolve.</param>
		// Token: 0x0600007D RID: 125
		IHttpRouteConstraint ResolveConstraint(string inlineConstraint);
	}
}
