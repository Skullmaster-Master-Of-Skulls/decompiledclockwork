using System;
using System.Data.Linq;

namespace System.Web.Mvc
{
	/// <summary>Maps a browser request to a LINQ <see cref="T:System.Data.Linq.Binary" /> object.</summary>
	// Token: 0x02000158 RID: 344
	public class LinqBinaryModelBinder : ByteArrayModelBinder
	{
		/// <summary>Binds the model by using the specified controller context and binding context.</summary>
		/// <returns>The bound data object. If the model cannot be bound, this method returns null.Implements<see cref="M:System.Web.Mvc.IModelBinder.BindModel(System.Web.Mvc.ControllerContext,System.Web.Mvc.ModelBindingContext)" />.</returns>
		/// <param name="controllerContext">The context within which the controller operates. The context information includes the controller, HTTP content, request context, and route data.</param>
		/// <param name="bindingContext">The context within which the model is bound. The context includes information such as the model object, model name, model type, property filter, and value provider.</param>
		// Token: 0x060008D0 RID: 2256 RVA: 0x000183E0 File Offset: 0x000165E0
		public override object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
		{
			byte[] array = (byte[])base.BindModel(controllerContext, bindingContext);
			if (array == null)
			{
				return null;
			}
			return new Binary(array);
		}
	}
}
