using System;
using System.Linq;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004A4 RID: 1188
	internal static class QueryableHelpers
	{
		// Token: 0x06003B8B RID: 15243 RVA: 0x000C158C File Offset: 0x000BF78C
		public static IQueryable<T> SortandPageHelper<T>(IQueryable<T> queryable, int? startRowIndex, int? maxRowIndex, string sortExpression) where T : class
		{
			if (queryable == null)
			{
				throw new ArgumentNullException("queryable");
			}
			if (!string.IsNullOrEmpty(sortExpression))
			{
				queryable = queryable.SortBy<T>(sortExpression);
			}
			if (startRowIndex != null && maxRowIndex != null)
			{
				queryable = queryable.Skip<T>(startRowIndex.Value).Take<T>(maxRowIndex.Value);
			}
			return queryable;
		}

		// Token: 0x06003B8C RID: 15244 RVA: 0x000C15E6 File Offset: 0x000BF7E6
		public static int CountHelper<T>(IQueryable<T> queryable) where T : class
		{
			if (queryable == null)
			{
				throw new ArgumentNullException("queryable");
			}
			return queryable.Count<T>();
		}

		// Token: 0x06003B8D RID: 15245 RVA: 0x000C15FC File Offset: 0x000BF7FC
		public static bool IsOrderingMethodFound<T>(IQueryable<T> queryable) where T : class
		{
			return OrderingMethodFinder.OrderMethodExists(queryable.Expression);
		}
	}
}
