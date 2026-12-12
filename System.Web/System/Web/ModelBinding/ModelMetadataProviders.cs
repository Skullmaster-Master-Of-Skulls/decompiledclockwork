using System;

namespace System.Web.ModelBinding
{
	/// <summary>Provides a container for the current <see cref="T:System.Web.ModelBinding.ModelMetadataProvider" /> instance.</summary>
	// Token: 0x0200065B RID: 1627
	public static class ModelMetadataProviders
	{
		/// <summary>Gets or sets the current <see cref="T:System.Web.ModelBinding.ModelMetadataProvider" /> instance.</summary>
		/// <returns>The current <see cref="T:System.Web.ModelBinding.ModelMetadataProvider" /> instance. The default value is a new instance of the <see cref="T:System.Web.ModelBinding.EmptyModelMetadataProvider" /> class.</returns>
		// Token: 0x17001716 RID: 5910
		// (get) Token: 0x06004FFA RID: 20474 RVA: 0x00114AAB File Offset: 0x00112CAB
		// (set) Token: 0x06004FFB RID: 20475 RVA: 0x00114AB2 File Offset: 0x00112CB2
		public static ModelMetadataProvider Current
		{
			get
			{
				return ModelMetadataProviders._current;
			}
			set
			{
				ModelMetadataProviders._current = value ?? new EmptyModelMetadataProvider();
			}
		}

		// Token: 0x04002AAB RID: 10923
		private static ModelMetadataProvider _current = new DataAnnotationsModelMetadataProvider();
	}
}
