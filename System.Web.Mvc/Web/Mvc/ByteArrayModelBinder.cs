using System;

namespace System.Web.Mvc
{
	/// <summary>Maps a browser request to a byte array.</summary>
	// Token: 0x02000128 RID: 296
	public class ByteArrayModelBinder : IModelBinder
	{
		/// <summary>Binds the model by using the specified controller context and binding context.</summary>
		/// <returns>The bound data object.Implements<see cref="M:System.Web.Mvc.IModelBinder.BindModel(System.Web.Mvc.ControllerContext,System.Web.Mvc.ModelBindingContext)" /></returns>
		/// <param name="controllerContext">The context within which the controller operates. The context information includes the controller, HTTP content, request context, and route data.</param>
		/// <param name="bindingContext">The context within which the model is bound. The context includes information such as the model object, model name, model type, property filter, and value provider.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="bindingContext" /> parameter is null.</exception>
		// Token: 0x060007C5 RID: 1989 RVA: 0x00014F14 File Offset: 0x00013114
		public virtual object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
		{
			if (bindingContext == null)
			{
				throw new ArgumentNullException("bindingContext");
			}
			ValueProviderResult value = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
			if (value == null)
			{
				return null;
			}
			string attemptedValue = value.AttemptedValue;
			if (string.IsNullOrEmpty(attemptedValue))
			{
				return null;
			}
			string text = attemptedValue.Replace("\"", string.Empty);
			return Convert.FromBase64String(text);
		}
	}
}
