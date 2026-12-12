using System;

namespace System.Web.ModelBinding
{
	/// <summary>Provides an abstract base class for model binder providers.</summary>
	// Token: 0x02000677 RID: 1655
	public abstract class ModelBinderProvider
	{
		/// <summary>When overridden in a derived class, gets a model binder. </summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <param name="bindingContext">The binding context.</param>
		/// <returns>A model binder.</returns>
		// Token: 0x06005086 RID: 20614
		public abstract IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext);
	}
}
