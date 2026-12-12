using System;

namespace System.Web.ModelBinding
{
	/// <summary>Maps a browser request to a data object. This class provides a concrete implementation of a model binder.</summary>
	// Token: 0x02000687 RID: 1671
	public class DefaultModelBinder : IModelBinder
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.DefaultModelBinder" /> class.</summary>
		// Token: 0x060050F8 RID: 20728 RVA: 0x00116F76 File Offset: 0x00115176
		public DefaultModelBinder()
		{
			this.Providers = ModelBinderProviders.Providers;
		}

		/// <summary>Returns the collection of model binder providers.</summary>
		/// <returns>A collection of model binder providers.</returns>
		// Token: 0x17001740 RID: 5952
		// (get) Token: 0x060050F9 RID: 20729 RVA: 0x00116F89 File Offset: 0x00115189
		// (set) Token: 0x060050FA RID: 20730 RVA: 0x00116F91 File Offset: 0x00115191
		public ModelBinderProviderCollection Providers { get; private set; }

		/// <summary>Binds the model using the specified execution context and binding context.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <param name="bindingContext">The binding context.</param>
		/// <returns>
		///     <see langword="true" /> if model binding is successful; otherwise, <see langword="false" />.</returns>
		// Token: 0x060050FB RID: 20731 RVA: 0x00116F9C File Offset: 0x0011519C
		public bool BindModel(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBindingContext modelBindingContext = bindingContext;
			IModelBinder modelBinder = this.Providers.GetBinder(modelBindingExecutionContext, bindingContext);
			if (modelBinder == null && !string.IsNullOrEmpty(bindingContext.ModelName) && bindingContext.ModelMetadata.IsComplexType)
			{
				modelBindingContext = new ModelBindingContext(bindingContext)
				{
					ModelName = string.Empty,
					ModelMetadata = bindingContext.ModelMetadata
				};
				modelBinder = this.Providers.GetBinder(modelBindingExecutionContext, modelBindingContext);
			}
			if (modelBinder != null)
			{
				bool flag = modelBinder.BindModel(modelBindingExecutionContext, modelBindingContext);
				if (flag)
				{
					modelBindingContext.ValidationNode.Validate(modelBindingExecutionContext, null);
					return true;
				}
			}
			return false;
		}
	}
}
