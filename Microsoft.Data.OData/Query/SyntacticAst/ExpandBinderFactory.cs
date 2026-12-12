using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Build an ExpandBinder based on global settings
	/// </summary>
	// Token: 0x02000022 RID: 34
	internal static class ExpandBinderFactory
	{
		/// <summary>
		/// Build an ExpandBinder based on global settings
		/// </summary>
		/// <param name="elementType">The entity type of the top level expand item.</param>
		/// <param name="entitySet">The entity set of the top level expand item.</param>
		/// <param name="configuration">The configuration to use for binding.</param>
		/// <returns>An ExpandBinder strategy based on the global settings</returns>
		// Token: 0x060000E4 RID: 228 RVA: 0x0000448D File Offset: 0x0000268D
		public static ExpandBinder Create(IEdmEntityType elementType, IEdmEntitySet entitySet, ODataUriParserConfiguration configuration)
		{
			if (configuration.Settings.SupportExpandOptions)
			{
				return new ExpandOptionExpandBinder(configuration, elementType, entitySet);
			}
			return new NonOptionExpandBinder(configuration, elementType, entitySet);
		}
	}
}
