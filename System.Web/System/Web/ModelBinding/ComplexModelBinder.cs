using System;

namespace System.Web.ModelBinding
{
	/// <summary>Maps a browser request to a complex data model.</summary>
	// Token: 0x02000635 RID: 1589
	public sealed class ComplexModelBinder : IModelBinder
	{
		/// <summary>Binds the model by using the specified execution context and binding context.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <param name="bindingContext">The binding context.</param>
		/// <returns>
		///     <see langword="true" /> in all cases.</returns>
		// Token: 0x06004EF2 RID: 20210 RVA: 0x001128C0 File Offset: 0x00110AC0
		public bool BindModel(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext, typeof(ComplexModel), false);
			ComplexModel complexModel = (ComplexModel)bindingContext.Model;
			foreach (ModelMetadata modelMetadata in complexModel.PropertyMetadata)
			{
				ModelBindingContext modelBindingContext = new ModelBindingContext(bindingContext)
				{
					ModelMetadata = modelMetadata,
					ModelName = ModelBinderUtil.CreatePropertyModelName(bindingContext.ModelName, modelMetadata.PropertyName)
				};
				IModelBinder binder = bindingContext.ModelBinderProviders.GetBinder(modelBindingExecutionContext, modelBindingContext);
				if (binder != null)
				{
					if (binder.BindModel(modelBindingExecutionContext, modelBindingContext))
					{
						complexModel.Results[modelMetadata] = new ComplexModelResult(modelBindingContext.Model, modelBindingContext.ValidationNode);
					}
					else
					{
						complexModel.Results[modelMetadata] = null;
					}
				}
			}
			return true;
		}
	}
}
