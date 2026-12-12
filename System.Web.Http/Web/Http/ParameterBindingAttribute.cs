using System;
using System.Web.Http.Controllers;

namespace System.Web.Http
{
	/// <summary> Attribute on a parameter or type that produces a <see cref="T:System.Web.Http.Controllers.HttpParameterBinding" />.  If the attribute is on a type-declaration, then it's as if that attribute is present on all action parameters  of that type. </summary>
	// Token: 0x020000D9 RID: 217
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Parameter, Inherited = true, AllowMultiple = false)]
	public abstract class ParameterBindingAttribute : Attribute
	{
		/// <summary>Gets the parameter binding.</summary>
		/// <returns>The parameter binding.</returns>
		/// <param name="parameter">The parameter description.</param>
		// Token: 0x06000545 RID: 1349
		public abstract HttpParameterBinding GetBinding(HttpParameterDescriptor parameter);
	}
}
