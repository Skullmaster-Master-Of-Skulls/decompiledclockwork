using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData.Metadata
{
	/// <summary>
	/// Annotation which stores a hashset of property names of a complex type that returned KeepInContent == true 
	/// when written the first time. See the comments on ODataWriterBehavior.UseV1ProviderBehavior for more details.
	/// </summary>
	// Token: 0x02000220 RID: 544
	internal sealed class CachedPrimitiveKeepInContentAnnotation
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="keptInContentPropertyNames">Enumeration of property names that are kept in content.</param>
		// Token: 0x060010F1 RID: 4337 RVA: 0x0003FBF7 File Offset: 0x0003DDF7
		internal CachedPrimitiveKeepInContentAnnotation(IEnumerable<string> keptInContentPropertyNames)
		{
			this.keptInContentPropertyNames = ((keptInContentPropertyNames == null) ? null : new HashSet<string>(keptInContentPropertyNames, StringComparer.Ordinal));
		}

		/// <summary>
		/// Determines if a property is in a list of properties that are kept in the content.
		/// </summary>
		/// <param name="propertyName">The name of the property to lookup.</param>
		/// <returns>true if the property is kept in the content; false otherwise.</returns>
		// Token: 0x060010F2 RID: 4338 RVA: 0x0003FC16 File Offset: 0x0003DE16
		internal bool IsKeptInContent(string propertyName)
		{
			return this.keptInContentPropertyNames != null && this.keptInContentPropertyNames.Contains(propertyName);
		}

		/// <summary>
		/// A hash set with the property names of properties that are kept in the content.
		/// </summary>
		// Token: 0x04000635 RID: 1589
		private readonly HashSet<string> keptInContentPropertyNames;
	}
}
