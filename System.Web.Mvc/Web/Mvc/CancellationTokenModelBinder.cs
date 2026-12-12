using System;
using System.Threading;

namespace System.Web.Mvc
{
	/// <summary>Provides a mechanism to propagates notification that model binder operations should be canceled.</summary>
	// Token: 0x02000074 RID: 116
	public class CancellationTokenModelBinder : IModelBinder
	{
		/// <summary>Returns the default cancellation token.</summary>
		/// <returns>The default cancellation token.Implements<see cref="M:System.Web.Mvc.IModelBinder.BindModel(System.Web.Mvc.ControllerContext,System.Web.Mvc.ModelBindingContext)" /></returns>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="bindingContext">The binding context.</param>
		// Token: 0x060003B5 RID: 949 RVA: 0x0000AFF0 File Offset: 0x000091F0
		public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
		{
			return default(CancellationToken);
		}
	}
}
