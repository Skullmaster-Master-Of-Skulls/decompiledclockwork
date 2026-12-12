using System;
using System.Collections.Generic;
using System.Linq;

namespace System.Web.Http.ModelBinding.Binders
{
	/// <summary>Represents the class for composite model binder providers.</summary>
	// Token: 0x020000FC RID: 252
	public sealed class CompositeModelBinderProvider : ModelBinderProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ModelBinding.Binders.CompositeModelBinderProvider" /> class.</summary>
		// Token: 0x06000620 RID: 1568 RVA: 0x0001441C File Offset: 0x0001261C
		public CompositeModelBinderProvider()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ModelBinding.Binders.CompositeModelBinderProvider" /> class.</summary>
		/// <param name="providers">A collection of <see cref="T:System.Web.Http.ModelBinding.ModelBinderProvider" /></param>
		// Token: 0x06000621 RID: 1569 RVA: 0x00014424 File Offset: 0x00012624
		public CompositeModelBinderProvider(IEnumerable<ModelBinderProvider> providers)
		{
			if (providers == null)
			{
				throw Error.ArgumentNull("providers");
			}
			this._providers = providers.ToArray<ModelBinderProvider>();
		}

		/// <summary>Gets the providers for the composite model binder.</summary>
		/// <returns>The collection of providers.</returns>
		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x00014446 File Offset: 0x00012646
		public IEnumerable<ModelBinderProvider> Providers
		{
			get
			{
				return this._providers;
			}
		}

		/// <summary>Gets the binder for the model.</summary>
		/// <returns>The binder for the model.</returns>
		/// <param name="configuration">The binder configuration.</param>
		/// <param name="modelType">The type of the model.</param>
		// Token: 0x06000623 RID: 1571 RVA: 0x000145A0 File Offset: 0x000127A0
		public override IModelBinder GetBinder(HttpConfiguration configuration, Type modelType)
		{
			ModelBinderProvider[] providers = this._providers;
			IEnumerable<ModelBinderProvider> enumerable = ((providers != null) ? ((IEnumerable<ModelBinderProvider>)providers) : configuration.Services.GetModelBinderProviders());
			IEnumerable<IModelBinder> enumerable2 = from provider in enumerable
				let binder = provider.GetBinder(configuration, modelType)
				where binder != null
				select binder;
			return new CompositeModelBinder(enumerable2);
		}

		// Token: 0x040001B8 RID: 440
		private ModelBinderProvider[] _providers;
	}
}
