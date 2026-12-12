using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class with utility methods for writing OData content.
	/// </summary>
	// Token: 0x02000259 RID: 601
	internal static class WriterUtils
	{
		/// <summary>
		/// Determines if a property should be written or skipped.
		/// </summary>
		/// <param name="projectedProperties">The projected properties annotation to use (can be null).</param>
		/// <param name="propertyName">The name of the property to check.</param>
		/// <returns>true if the property should be skipped, false to write the property.</returns>
		// Token: 0x060013D0 RID: 5072 RVA: 0x0004A9C6 File Offset: 0x00048BC6
		internal static bool ShouldSkipProperty(this ProjectedPropertiesAnnotation projectedProperties, string propertyName)
		{
			return projectedProperties != null && (object.ReferenceEquals(ProjectedPropertiesAnnotation.EmptyProjectedPropertiesInstance, projectedProperties) || (!object.ReferenceEquals(ProjectedPropertiesAnnotation.AllProjectedPropertiesInstance, projectedProperties) && !projectedProperties.IsPropertyProjected(propertyName)));
		}
	}
}
