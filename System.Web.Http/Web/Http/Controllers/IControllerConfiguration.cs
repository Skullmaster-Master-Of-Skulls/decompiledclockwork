using System;

namespace System.Web.Http.Controllers
{
	/// <summary> If a controller is decorated with an attribute with this interface, then it gets invoked to initialize the controller settings.  </summary>
	// Token: 0x02000034 RID: 52
	public interface IControllerConfiguration
	{
		/// <summary> Callback invoked to set per-controller overrides for this controllerDescriptor. </summary>
		/// <param name="controllerSettings">The controller settings to initialize.</param>
		/// <param name="controllerDescriptor">The controller descriptor. Note that the <see cref="T:System.Web.Http.Controllers.HttpControllerDescriptor" /> can be associated with the derived controller type given that <see cref="T:System.Web.Http.Controllers.IControllerConfiguration" /> is inherited.</param>
		// Token: 0x06000140 RID: 320
		void Initialize(HttpControllerSettings controllerSettings, HttpControllerDescriptor controllerDescriptor);
	}
}
