using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;
using System.Web.Http.ValueProviders;
using System.Web.Http.ValueProviders.Providers;

namespace System.Web.Http.ModelBinding
{
	/// <summary> Describes a parameter that gets bound via ModelBinding.   </summary>
	// Token: 0x020000D7 RID: 215
	public class ModelBinderParameterBinding : HttpParameterBinding, IValueProviderParameterBinding
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ModelBinding.ModelBinderParameterBinding" /> class.</summary>
		/// <param name="descriptor">The parameter descriptor.</param>
		/// <param name="modelBinder">The model binder.</param>
		/// <param name="valueProviderFactories">The collection of value provider factory.</param>
		// Token: 0x0600053B RID: 1339 RVA: 0x000110C4 File Offset: 0x0000F2C4
		public ModelBinderParameterBinding(HttpParameterDescriptor descriptor, IModelBinder modelBinder, IEnumerable<ValueProviderFactory> valueProviderFactories)
			: base(descriptor)
		{
			if (modelBinder == null)
			{
				throw Error.ArgumentNull("modelBinder");
			}
			if (valueProviderFactories == null)
			{
				throw Error.ArgumentNull("valueProviderFactories");
			}
			this._binder = modelBinder;
			this._valueProviderFactories = valueProviderFactories.ToArray<ValueProviderFactory>();
		}

		/// <summary>Gets the collection of value provider factory.</summary>
		/// <returns>The collection of value provider factory.</returns>
		// Token: 0x170001ED RID: 493
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x000110FC File Offset: 0x0000F2FC
		public IEnumerable<ValueProviderFactory> ValueProviderFactories
		{
			get
			{
				return this._valueProviderFactories;
			}
		}

		/// <summary>Gets the model binder.</summary>
		/// <returns>The model binder.</returns>
		// Token: 0x170001EE RID: 494
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x00011104 File Offset: 0x0000F304
		public IModelBinder Binder
		{
			get
			{
				return this._binder;
			}
		}

		/// <summary>Asynchronously executes the parameter binding via the model binder.</summary>
		/// <returns>The task that is signaled when the binding is complete.</returns>
		/// <param name="metadataProvider">The metadata provider to use for validation.</param>
		/// <param name="actionContext">The action context for the binding.</param>
		/// <param name="cancellationToken">The cancellation token assigned for this task for cancelling the binding operation.</param>
		// Token: 0x0600053E RID: 1342 RVA: 0x0001110C File Offset: 0x0000F30C
		public override Task ExecuteBindingAsync(ModelMetadataProvider metadataProvider, HttpActionContext actionContext, CancellationToken cancellationToken)
		{
			ModelBindingContext modelBindingContext = this.GetModelBindingContext(metadataProvider, actionContext);
			object obj = (this._binder.BindModel(actionContext, modelBindingContext) ? modelBindingContext.Model : base.Descriptor.DefaultValue);
			base.SetValue(actionContext, obj);
			return TaskHelpers.Completed();
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00011154 File Offset: 0x0000F354
		private ModelBindingContext GetModelBindingContext(ModelMetadataProvider metadataProvider, HttpActionContext actionContext)
		{
			string parameterName = base.Descriptor.ParameterName;
			Type parameterType = base.Descriptor.ParameterType;
			string prefix = base.Descriptor.Prefix;
			IValueProvider valueProvider = CompositeValueProviderFactory.GetValueProvider(actionContext, this._valueProviderFactories);
			return new ModelBindingContext
			{
				ModelName = (prefix ?? parameterName),
				FallbackToEmptyPrefix = (prefix == null),
				ModelMetadata = metadataProvider.GetMetadataForType(null, parameterType),
				ModelState = actionContext.ModelState,
				ValueProvider = valueProvider
			};
		}

		// Token: 0x04000184 RID: 388
		private readonly ValueProviderFactory[] _valueProviderFactories;

		// Token: 0x04000185 RID: 389
		private readonly IModelBinder _binder;
	}
}
