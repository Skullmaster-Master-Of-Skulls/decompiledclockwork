using System;

namespace System.Web.ModelBinding
{
	/// <summary>Provides a model binder for a complex model.</summary>
	// Token: 0x02000636 RID: 1590
	public sealed class ComplexModelBinderProvider : ModelBinderProvider
	{
		/// <summary>Returns a model binder for a complex model.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <param name="bindingContext">The binding context.</param>
		/// <returns>The model binder, or <see langword="null" /> if the attempt to get a model binder is unsuccessful.</returns>
		// Token: 0x06004EF4 RID: 20212 RVA: 0x00112994 File Offset: 0x00110B94
		public override IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			return ComplexModelBinderProvider._underlyingProvider.GetBinder(modelBindingExecutionContext, bindingContext);
		}

		// Token: 0x06004EF5 RID: 20213 RVA: 0x001129A2 File Offset: 0x00110BA2
		private static SimpleModelBinderProvider GetUnderlyingProvider()
		{
			return new SimpleModelBinderProvider(typeof(ComplexModel), new ComplexModelBinder())
			{
				SuppressPrefixCheck = true
			};
		}

		// Token: 0x04002A58 RID: 10840
		private static readonly SimpleModelBinderProvider _underlyingProvider = ComplexModelBinderProvider.GetUnderlyingProvider();
	}
}
