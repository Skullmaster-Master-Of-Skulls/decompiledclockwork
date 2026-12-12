using System;

namespace System.Web.ModelBinding
{
	/// <summary>Gets a model binder for a generic type.</summary>
	// Token: 0x02000670 RID: 1648
	public sealed class GenericModelBinderProvider : ModelBinderProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.GenericModelBinderProvider" /> by using the specified model type and model binder.</summary>
		/// <param name="modelType">The model type.</param>
		/// <param name="modelBinder">The model binder.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="modelType" /> or <paramref name="modelBinder" /> is <see langword="null" />.</exception>
		// Token: 0x06005067 RID: 20583 RVA: 0x00115610 File Offset: 0x00113810
		public GenericModelBinderProvider(Type modelType, IModelBinder modelBinder)
		{
			if (modelType == null)
			{
				throw new ArgumentNullException("modelType");
			}
			if (modelBinder == null)
			{
				throw new ArgumentNullException("modelBinder");
			}
			GenericModelBinderProvider.ValidateParameters(modelType, null);
			this._modelType = modelType;
			this._modelBinderFactory = (Type[] _) => modelBinder;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.GenericModelBinderProvider" /> class by using the specified model type and model binder type.</summary>
		/// <param name="modelType">The model type.</param>
		/// <param name="modelBinderType">The model binder type.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="modelType" /> or <paramref name="modelBinderType" /> is <see langword="null" />.</exception>
		// Token: 0x06005068 RID: 20584 RVA: 0x00115678 File Offset: 0x00113878
		public GenericModelBinderProvider(Type modelType, Type modelBinderType)
		{
			if (modelType == null)
			{
				throw new ArgumentNullException("modelType");
			}
			if (modelBinderType == null)
			{
				throw new ArgumentNullException("modelBinderType");
			}
			GenericModelBinderProvider.ValidateParameters(modelType, modelBinderType);
			bool modelBinderTypeIsOpenGeneric = modelBinderType.IsGenericTypeDefinition;
			this._modelType = modelType;
			this._modelBinderFactory = delegate(Type[] typeArguments)
			{
				Type type = (modelBinderTypeIsOpenGeneric ? modelBinderType.MakeGenericType(typeArguments) : modelBinderType);
				return (IModelBinder)Activator.CreateInstance(type);
			};
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.GenericModelBinderProvider" /> class by using the specified model type and model binder factory.</summary>
		/// <param name="modelType">The model type.</param>
		/// <param name="modelBinderFactory">The model binder factory.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="modelType" /> or <paramref name="modelBinderFactory" /> is <see langword="null" />.</exception>
		// Token: 0x06005069 RID: 20585 RVA: 0x001156FB File Offset: 0x001138FB
		public GenericModelBinderProvider(Type modelType, Func<Type[], IModelBinder> modelBinderFactory)
		{
			if (modelType == null)
			{
				throw new ArgumentNullException("modelType");
			}
			if (modelBinderFactory == null)
			{
				throw new ArgumentNullException("modelBinderFactory");
			}
			GenericModelBinderProvider.ValidateParameters(modelType, null);
			this._modelType = modelType;
			this._modelBinderFactory = modelBinderFactory;
		}

		/// <summary>Gets the type of the model.</summary>
		/// <returns>The type of the model.</returns>
		// Token: 0x1700172A RID: 5930
		// (get) Token: 0x0600506A RID: 20586 RVA: 0x0011573A File Offset: 0x0011393A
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
		// Token: 0x1700172B RID: 5931
		// (get) Token: 0x0600506B RID: 20587 RVA: 0x00115742 File Offset: 0x00113942
		// (set) Token: 0x0600506C RID: 20588 RVA: 0x0011574A File Offset: 0x0011394A
		public bool SuppressPrefixCheck { get; set; }

		/// <summary>Gets a model binder</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <param name="bindingContext">The binding context.</param>
		/// <returns>A model binder, or <see langword="null" /> if the attempt to get a model binder is unsuccessful.</returns>
		// Token: 0x0600506D RID: 20589 RVA: 0x00115754 File Offset: 0x00113954
		public override IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext);
			Type[] array = null;
			if (this.ModelType.IsInterface)
			{
				Type type = TypeHelpers.ExtractGenericInterface(bindingContext.ModelType, this.ModelType);
				if (type != null)
				{
					array = type.GetGenericArguments();
				}
			}
			else
			{
				array = TypeHelpers.GetTypeArgumentsIfMatch(bindingContext.ModelType, this.ModelType);
			}
			if (array != null && (this.SuppressPrefixCheck || bindingContext.UnvalidatedValueProvider.ContainsPrefix(bindingContext.ModelName)))
			{
				return this._modelBinderFactory(array);
			}
			return null;
		}

		// Token: 0x0600506E RID: 20590 RVA: 0x001157D8 File Offset: 0x001139D8
		private static void ValidateParameters(Type modelType, Type modelBinderType)
		{
			if (!modelType.IsGenericTypeDefinition)
			{
				throw Error.GenericModelBinderProvider_ParameterMustSpecifyOpenGenericType(modelType, "modelType");
			}
			if (modelBinderType != null)
			{
				if (!typeof(IModelBinder).IsAssignableFrom(modelBinderType))
				{
					throw Error.Common_TypeMustImplementInterface(modelBinderType, typeof(IModelBinder), "modelBinderType");
				}
				if (modelBinderType.IsGenericTypeDefinition && modelType.GetGenericArguments().Length != modelBinderType.GetGenericArguments().Length)
				{
					throw Error.GenericModelBinderProvider_TypeArgumentCountMismatch(modelType, modelBinderType);
				}
			}
		}

		// Token: 0x04002ABF RID: 10943
		private readonly Func<Type[], IModelBinder> _modelBinderFactory;

		// Token: 0x04002AC0 RID: 10944
		private readonly Type _modelType;
	}
}
