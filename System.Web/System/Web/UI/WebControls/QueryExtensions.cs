using System;
using System.Linq;
using System.Linq.Expressions;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides an extension method for objects that implement the <see cref="T:System.Linq.IQueryable`1" /> interface.</summary>
	// Token: 0x020004A5 RID: 1189
	public static class QueryExtensions
	{
		/// <summary>Specifies a sort order.</summary>
		/// <param name="source">The object to sort.</param>
		/// <param name="sortExpression">The sort expression.</param>
		/// <typeparam name="T">The generic type of the object.</typeparam>
		/// <returns>The sorted version of the <paramref name="source" /> object.</returns>
		// Token: 0x06003B8E RID: 15246 RVA: 0x000C160C File Offset: 0x000BF80C
		public static IQueryable<T> SortBy<T>(this IQueryable<T> source, string sortExpression) where T : class
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (string.IsNullOrWhiteSpace(sortExpression))
			{
				return source;
			}
			sortExpression = sortExpression.Trim();
			bool flag = false;
			if (sortExpression.EndsWith(" DESC", StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
				int num = sortExpression.Length - " DESC".Length;
				sortExpression = sortExpression.Substring(0, num).Trim();
			}
			if (string.IsNullOrEmpty(sortExpression))
			{
				return source;
			}
			ParameterExpression parameterExpression = Expression.Parameter(source.ElementType, string.Empty);
			MemberExpression memberExpression = null;
			string[] array = sortExpression.Split(new char[] { '.' });
			foreach (string text in array)
			{
				if (memberExpression == null)
				{
					memberExpression = Expression.Property(parameterExpression, text);
				}
				else
				{
					memberExpression = Expression.Property(memberExpression, text);
				}
			}
			LambdaExpression lambdaExpression = Expression.Lambda(memberExpression, new ParameterExpression[] { parameterExpression });
			string text2 = (flag ? "OrderByDescending" : "OrderBy");
			Expression expression = Expression.Call(typeof(Queryable), text2, new Type[] { source.ElementType, memberExpression.Type }, new Expression[]
			{
				source.Expression,
				Expression.Quote(lambdaExpression)
			});
			return (IQueryable<T>)source.Provider.CreateQuery(expression);
		}

		// Token: 0x04002344 RID: 9028
		private const string SORT_DIRECTION_DESC = " DESC";
	}
}
