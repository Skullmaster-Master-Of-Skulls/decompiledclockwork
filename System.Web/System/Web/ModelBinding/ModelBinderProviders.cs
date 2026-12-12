using System;

namespace System.Web.ModelBinding
{
	/// <summary>Provides a container for model binder providers for the application.</summary>
	// Token: 0x0200067A RID: 1658
	public static class ModelBinderProviders
	{
		/// <summary>Gets the model binder providers for the application.</summary>
		/// <returns>The model binder providers for the application.</returns>
		// Token: 0x17001730 RID: 5936
		// (get) Token: 0x0600509A RID: 20634 RVA: 0x00115E21 File Offset: 0x00114021
		public static ModelBinderProviderCollection Providers
		{
			get
			{
				return ModelBinderProviders._providers;
			}
		}

		// Token: 0x0600509B RID: 20635 RVA: 0x00115E28 File Offset: 0x00114028
		private static ModelBinderProviderCollection CreateDefaultCollection()
		{
			return new ModelBinderProviderCollection
			{
				new TypeMatchModelBinderProvider(),
				new BinaryDataModelBinderProvider(),
				new KeyValuePairModelBinderProvider(),
				new ComplexModelBinderProvider(),
				new ArrayModelBinderProvider(),
				new DictionaryModelBinderProvider(),
				new CollectionModelBinderProvider(),
				new TypeConverterModelBinderProvider(),
				new MutableObjectModelBinderProvider()
			};
		}

		// Token: 0x04002AC6 RID: 10950
		private static readonly ModelBinderProviderCollection _providers = ModelBinderProviders.CreateDefaultCollection();
	}
}
