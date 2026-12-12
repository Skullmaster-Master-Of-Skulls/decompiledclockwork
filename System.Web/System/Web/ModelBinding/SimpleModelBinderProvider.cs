using System;

namespace System.Web.ModelBinding
{
	/// <summary>Provides a model binder for a simple type.</summary>
	// Token: 0x02000686 RID: 1670
	public sealed class SimpleModelBinderProvider : ModelBinderProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.SimpleModelBinderProvider" /> class by using the specified model type and the model binder.</summary>
		/// <param name="modelType">The model type.</param>
		/// <param name="modelBinder">The model binder.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="modelType" /> or <paramref name="modelBinder" /> parameter is <see langword="null" />.</exception>
		// Token: 0x060050F2 RID: 20722 RVA: 0x00116E74 File Offset: 0x00115074
		public SimpleModelBinderProvider(Type modelType, IModelBinder modelBinder)
		{
			if (modelType == null)
			{
				throw new ArgumentNullException("modelType");
			}
			if (modelBinder == null)
			{
				throw new ArgumentNullException("modelBinder");
			}
			this._modelType = modelType;
			this._modelBinderFactory = () => modelBinder;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.SimpleModelBinderProvider" /> class by using the specified model type and the model binder factory.</summary>
		/// <param name="modelType">The model type.</param>
		/// <param name="modelBinderFactory">The model binder factory.</param>
		// Token: 0x060050F3 RID: 20723 RVA: 0x00116ED4 File Offset: 0x001150D4
		public SimpleModelBinderProvider(Type modelType, Func<IModelBinder> modelBinderFactory)
		{
			if (modelType == null)
			{
				throw new ArgumentNullException("modelType");
			}
			if (modelBinderFactory == null)
			{
				throw new ArgumentNullException("modelBinderFactory");
			}
			this._modelType = modelType;
			this._modelBinderFactory = modelBinderFactory;
		}

		/// <summary>Gets the type of the model.</summary>
		/// <returns>The type of the model.</returns>
		// Token: 0x1700173E RID: 5950
		// (get) Token: 0x060050F4 RID: 20724 RVA: 0x00116F0C File Offset: 0x0011510C
		public Type ModelType
		{
			get
			{
				return this._modelType;
			}
		}

		/// <summary>Gets or sets a value that specifies whether the prefix check should be suppressed.</summary>
		/// <returns>
		///     <see langword="true" /> if the prefix check should be suppressed; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700173F RID: 5951
		// (get) Token: 0x060050F5 RID: 20725 RVA: 0x00116F14 File Offset: 0x00115114
		// (set) Token: 0x060050F6 RID: 20726 RVA: 0x00116F1C File Offset: 0x0011511C
		public bool SuppressPrefixCheck { get; set; }

		/// <summary>Returns a model binder by using the specified execution context and binding context.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <param name="bindingContext">The binding context.</param>
		/// <returns>The model binder, or <see langword="null" /> if the attempt to get a model binder is unsuccessful.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="modelBindingExecutionContext" /> or <paramref name="bindingContext" /> is <see langword="null" />.</exception>
		// Token: 0x060050F7 RID: 20727 RVA: 0x00116F28 File Offset: 0x00115128
		public override IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext);
			if (bindingContext.ModelType == this.ModelType && (this.SuppressPrefixCheck || bindingContext.UnvalidatedValueProvider.ContainsPrefix(bindingContext.ModelName)))
			{
				return this._modelBinderFactory();
			}
			return null;
		}

		// Token: 0x04002AD6 RID: 10966
		private readonly Func<IModelBinder> _modelBinderFactory;

		// Token: 0x04002AD7 RID: 10967
		private readonly Type _modelType;
	}
}
