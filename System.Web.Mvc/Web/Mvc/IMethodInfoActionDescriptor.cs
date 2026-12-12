using System;
using System.Reflection;

namespace System.Web.Mvc
{
	/// <summary>An optional interface for <see cref="T:System.Web.Mvc.ActionDescriptor" /> types which provide a <see cref="P:System.Web.Mvc.IMethodInfoActionDescriptor.MethodInfo" />.</summary>
	// Token: 0x02000033 RID: 51
	public interface IMethodInfoActionDescriptor
	{
		/// <summary>Gets the MethodInfo</summary>
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600010A RID: 266
		MethodInfo MethodInfo { get; }
	}
}
