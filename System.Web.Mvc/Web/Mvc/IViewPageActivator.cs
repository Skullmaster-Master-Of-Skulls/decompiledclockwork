using System;

namespace System.Web.Mvc
{
	/// <summary>Provides fine-grained control over how view pages are created using dependency injection.</summary>
	// Token: 0x02000069 RID: 105
	public interface IViewPageActivator
	{
		/// <summary>Provides fine-grained control over how view pages are created using dependency injection.</summary>
		/// <returns>The created view page.</returns>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="type">The type of the controller.</param>
		// Token: 0x060002DC RID: 732
		object Create(ControllerContext controllerContext, Type type);
	}
}
