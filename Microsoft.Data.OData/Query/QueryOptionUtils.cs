using System;
using System.Collections.Generic;
using Microsoft.Data.OData.Query.SyntacticAst;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Helper methods for working with query options.
	/// </summary>
	// Token: 0x020000D7 RID: 215
	internal static class QueryOptionUtils
	{
		/// <summary>
		/// Returns a query option value by its name and removes the query option from the <paramref name="queryOptions" /> collection.
		/// </summary>
		/// <param name="queryOptions">The collection of query options.</param>
		/// <param name="queryOptionName">The name of the query option to get.</param>
		/// <returns>The value of the query option or null if no such query option exists.</returns>
		// Token: 0x0600053B RID: 1339 RVA: 0x00011DDC File Offset: 0x0000FFDC
		internal static string GetQueryOptionValueAndRemove(this List<CustomQueryOptionToken> queryOptions, string queryOptionName)
		{
			CustomQueryOptionToken customQueryOptionToken = null;
			for (int i = 0; i < queryOptions.Count; i++)
			{
				if (queryOptions[i].Name == queryOptionName)
				{
					if (customQueryOptionToken != null)
					{
						throw new ODataException(Strings.QueryOptionUtils_QueryParameterMustBeSpecifiedOnce(queryOptionName));
					}
					customQueryOptionToken = queryOptions[i];
					queryOptions.RemoveAt(i);
					i--;
				}
			}
			if (customQueryOptionToken != null)
			{
				return customQueryOptionToken.Value;
			}
			return null;
		}
	}
}
