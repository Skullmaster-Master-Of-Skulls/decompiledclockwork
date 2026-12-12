using System;

namespace System.Web.ModelBinding
{
	/// <summary>Provides a container for the current validation provider.</summary>
	// Token: 0x02000662 RID: 1634
	public static class ModelValidatorProviders
	{
		/// <summary>Gets the model-validator provider collection.</summary>
		/// <returns>The model-validator provider collection.</returns>
		// Token: 0x17001724 RID: 5924
		// (get) Token: 0x0600502F RID: 20527 RVA: 0x00114ECB File Offset: 0x001130CB
		public static ModelValidatorProviderCollection Providers
		{
			get
			{
				return ModelValidatorProviders._providers;
			}
		}

		// Token: 0x04002AB3 RID: 10931
		private static readonly ModelValidatorProviderCollection _providers = new ModelValidatorProviderCollection
		{
			new DataAnnotationsModelValidatorProvider()
		};
	}
}
