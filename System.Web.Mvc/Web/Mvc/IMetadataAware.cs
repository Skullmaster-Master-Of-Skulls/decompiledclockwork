using System;

namespace System.Web.Mvc
{
	/// <summary>Provides an interface for exposing attributes to the <see cref="T:System.Web.Mvc.AssociatedMetadataProvider" /> class.</summary>
	// Token: 0x02000053 RID: 83
	public interface IMetadataAware
	{
		/// <summary>When implemented in a class, provides metadata to the model metadata creation process.</summary>
		/// <param name="metadata">The model metadata.</param>
		// Token: 0x06000228 RID: 552
		void OnMetadataCreated(ModelMetadata metadata);
	}
}
