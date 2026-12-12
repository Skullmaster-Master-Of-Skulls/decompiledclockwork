using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Translates resource bound expression trees into URIs.
	/// </summary>
	// Token: 0x020000DF RID: 223
	internal class UriWriter : DataServiceALinqExpressionVisitor
	{
		/// <summary>
		/// Private constructor for creating UriWriter
		/// </summary>
		/// <param name="context">Data context used to generate type names for types.</param>
		// Token: 0x06000735 RID: 1845 RVA: 0x0001ECCD File Offset: 0x0001CECD
		private UriWriter(DataServiceContext context)
		{
			this.context = context;
			this.uriBuilder = new StringBuilder();
			this.uriVersion = Util.DataServiceVersion1;
		}

		/// <summary>
		/// Translates resource bound expression tree to a URI.
		/// </summary>
		/// <param name="context">Data context used to generate type names for types.</param>
		/// <param name="addTrailingParens">flag to indicate whether generated URI should include () if leaf is ResourceSet</param>
		/// <param name="e">The expression to translate</param>
		/// <param name="uri">uri</param>
		/// <param name="version">version for query</param>    
		// Token: 0x06000736 RID: 1846 RVA: 0x0001ED04 File Offset: 0x0001CF04
		internal static void Translate(DataServiceContext context, bool addTrailingParens, Expression e, out Uri uri, out Version version)
		{
			UriWriter uriWriter = new UriWriter(context);
			uriWriter.leafResourceSet = (addTrailingParens ? (e as ResourceSetExpression) : null);
			uriWriter.Visit(e);
			uri = UriUtil.CreateUri(uriWriter.uriBuilder.ToString(), UriKind.Absolute);
			version = uriWriter.uriVersion;
		}

		/// <summary>
		/// MethodCallExpression visit method
		/// </summary>
		/// <param name="m">The MethodCallExpression expression to visit</param>
		/// <returns>The visited MethodCallExpression expression </returns>
		// Token: 0x06000737 RID: 1847 RVA: 0x0001ED4E File Offset: 0x0001CF4E
		internal override Expression VisitMethodCall(MethodCallExpression m)
		{
			throw Error.MethodNotSupported(m);
		}

		/// <summary>
		/// UnaryExpression visit method
		/// </summary>
		/// <param name="u">The UnaryExpression expression to visit</param>
		/// <returns>The visited UnaryExpression expression </returns>
		// Token: 0x06000738 RID: 1848 RVA: 0x0001ED56 File Offset: 0x0001CF56
		internal override Expression VisitUnary(UnaryExpression u)
		{
			throw new NotSupportedException(Strings.ALinq_UnaryNotSupported(u.NodeType.ToString()));
		}

		/// <summary>
		/// BinaryExpression visit method
		/// </summary>
		/// <param name="b">The BinaryExpression expression to visit</param>
		/// <returns>The visited BinaryExpression expression </returns>
		// Token: 0x06000739 RID: 1849 RVA: 0x0001ED72 File Offset: 0x0001CF72
		internal override Expression VisitBinary(BinaryExpression b)
		{
			throw new NotSupportedException(Strings.ALinq_BinaryNotSupported(b.NodeType.ToString()));
		}

		/// <summary>
		/// ConstantExpression visit method
		/// </summary>
		/// <param name="c">The ConstantExpression expression to visit</param>
		/// <returns>The visited ConstantExpression expression </returns>
		// Token: 0x0600073A RID: 1850 RVA: 0x0001ED8E File Offset: 0x0001CF8E
		internal override Expression VisitConstant(ConstantExpression c)
		{
			throw new NotSupportedException(Strings.ALinq_ConstantNotSupported(c.Value));
		}

		/// <summary>
		/// TypeBinaryExpression visit method
		/// </summary>
		/// <param name="b">The TypeBinaryExpression expression to visit</param>
		/// <returns>The visited TypeBinaryExpression expression </returns>
		// Token: 0x0600073B RID: 1851 RVA: 0x0001EDA0 File Offset: 0x0001CFA0
		internal override Expression VisitTypeIs(TypeBinaryExpression b)
		{
			throw new NotSupportedException(Strings.ALinq_TypeBinaryNotSupported);
		}

		/// <summary>
		/// ConditionalExpression visit method
		/// </summary>
		/// <param name="c">The ConditionalExpression expression to visit</param>
		/// <returns>The visited ConditionalExpression expression </returns>
		// Token: 0x0600073C RID: 1852 RVA: 0x0001EDAC File Offset: 0x0001CFAC
		internal override Expression VisitConditional(ConditionalExpression c)
		{
			throw new NotSupportedException(Strings.ALinq_ConditionalNotSupported);
		}

		/// <summary>
		/// ParameterExpression visit method
		/// </summary>
		/// <param name="p">The ParameterExpression expression to visit</param>
		/// <returns>The visited ParameterExpression expression </returns>
		// Token: 0x0600073D RID: 1853 RVA: 0x0001EDB8 File Offset: 0x0001CFB8
		internal override Expression VisitParameter(ParameterExpression p)
		{
			throw new NotSupportedException(Strings.ALinq_ParameterNotSupported);
		}

		/// <summary>
		/// MemberExpression visit method
		/// </summary>
		/// <param name="m">The MemberExpression expression to visit</param>
		/// <returns>The visited MemberExpression expression </returns>
		// Token: 0x0600073E RID: 1854 RVA: 0x0001EDC4 File Offset: 0x0001CFC4
		internal override Expression VisitMemberAccess(MemberExpression m)
		{
			throw new NotSupportedException(Strings.ALinq_MemberAccessNotSupported(m.Member.Name));
		}

		/// <summary>
		/// LambdaExpression visit method
		/// </summary>
		/// <param name="lambda">The LambdaExpression to visit</param>
		/// <returns>The visited LambdaExpression</returns>
		// Token: 0x0600073F RID: 1855 RVA: 0x0001EDDB File Offset: 0x0001CFDB
		internal override Expression VisitLambda(LambdaExpression lambda)
		{
			throw new NotSupportedException(Strings.ALinq_LambdaNotSupported);
		}

		/// <summary>
		/// NewExpression visit method
		/// </summary>
		/// <param name="nex">The NewExpression to visit</param>
		/// <returns>The visited NewExpression</returns>
		// Token: 0x06000740 RID: 1856 RVA: 0x0001EDE7 File Offset: 0x0001CFE7
		internal override NewExpression VisitNew(NewExpression nex)
		{
			throw new NotSupportedException(Strings.ALinq_NewNotSupported);
		}

		/// <summary>
		/// MemberInitExpression visit method
		/// </summary>
		/// <param name="init">The MemberInitExpression to visit</param>
		/// <returns>The visited MemberInitExpression</returns>
		// Token: 0x06000741 RID: 1857 RVA: 0x0001EDF3 File Offset: 0x0001CFF3
		internal override Expression VisitMemberInit(MemberInitExpression init)
		{
			throw new NotSupportedException(Strings.ALinq_MemberInitNotSupported);
		}

		/// <summary>
		/// ListInitExpression visit method
		/// </summary>
		/// <param name="init">The ListInitExpression to visit</param>
		/// <returns>The visited ListInitExpression</returns>
		// Token: 0x06000742 RID: 1858 RVA: 0x0001EDFF File Offset: 0x0001CFFF
		internal override Expression VisitListInit(ListInitExpression init)
		{
			throw new NotSupportedException(Strings.ALinq_ListInitNotSupported);
		}

		/// <summary>
		/// NewArrayExpression visit method
		/// </summary>
		/// <param name="na">The NewArrayExpression to visit</param>
		/// <returns>The visited NewArrayExpression</returns>
		// Token: 0x06000743 RID: 1859 RVA: 0x0001EE0B File Offset: 0x0001D00B
		internal override Expression VisitNewArray(NewArrayExpression na)
		{
			throw new NotSupportedException(Strings.ALinq_NewArrayNotSupported);
		}

		/// <summary>
		/// InvocationExpression visit method
		/// </summary>
		/// <param name="iv">The InvocationExpression to visit</param>
		/// <returns>The visited InvocationExpression</returns>
		// Token: 0x06000744 RID: 1860 RVA: 0x0001EE17 File Offset: 0x0001D017
		internal override Expression VisitInvocation(InvocationExpression iv)
		{
			throw new NotSupportedException(Strings.ALinq_InvocationNotSupported);
		}

		/// <summary>
		/// NavigationPropertySingletonExpression visit method.
		/// </summary>
		/// <param name="npse">NavigationPropertySingletonExpression expression to visit</param>
		/// <returns>Visited NavigationPropertySingletonExpression expression</returns>
		// Token: 0x06000745 RID: 1861 RVA: 0x0001EE23 File Offset: 0x0001D023
		internal override Expression VisitNavigationPropertySingletonExpression(NavigationPropertySingletonExpression npse)
		{
			this.Visit(npse.Source);
			this.uriBuilder.Append('/').Append(this.ExpressionToString(npse.MemberExpression, true));
			this.VisitQueryOptions(npse);
			return npse;
		}

		/// <summary>
		/// ResourceSetExpression visit method.
		/// </summary>
		/// <param name="rse">ResourceSetExpression expression to visit</param>
		/// <returns>Visited ResourceSetExpression expression</returns>
		// Token: 0x06000746 RID: 1862 RVA: 0x0001EE78 File Offset: 0x0001D078
		internal override Expression VisitResourceSetExpression(ResourceSetExpression rse)
		{
			if (rse.NodeType == (ExpressionType)10001)
			{
				this.Visit(rse.Source);
				this.uriBuilder.Append('/').Append(this.ExpressionToString(rse.MemberExpression, true));
			}
			else
			{
				string text = (string)((ConstantExpression)rse.MemberExpression).Value;
				this.uriBuilder.Append(this.context.BaseUriResolver.GetEntitySetUri(text));
			}
			WebUtil.RaiseVersion(ref this.uriVersion, rse.UriVersion);
			if (rse.ResourceTypeAs != null)
			{
				this.uriBuilder.Append('/');
				UriHelper.AppendTypeSegment(this.uriBuilder, rse.ResourceTypeAs, this.context, true, ref this.uriVersion);
			}
			if (rse.KeyPredicateConjuncts.Count > 0)
			{
				this.context.UrlConventions.AppendKeyExpression<KeyValuePair<PropertyInfo, ConstantExpression>>(rse.GetKeyProperties(), (KeyValuePair<PropertyInfo, ConstantExpression> kvp) => kvp.Key.Name, (KeyValuePair<PropertyInfo, ConstantExpression> kvp) => kvp.Value.Value, this.uriBuilder);
			}
			else if (rse == this.leafResourceSet)
			{
				this.uriBuilder.Append('(');
				this.uriBuilder.Append(')');
			}
			if (rse.CountOption == CountOption.ValueOnly)
			{
				this.uriBuilder.Append('/').Append('$').Append("count");
				WebUtil.RaiseVersion(ref this.uriVersion, Util.DataServiceVersion2);
			}
			this.VisitQueryOptions(rse);
			return rse;
		}

		/// <summary>
		/// Visit Query options for Resource
		/// </summary>
		/// <param name="re">Resource Expression with query options</param>
		// Token: 0x06000747 RID: 1863 RVA: 0x0001F00C File Offset: 0x0001D20C
		internal void VisitQueryOptions(ResourceExpression re)
		{
			if (re.HasQueryOptions)
			{
				this.uriBuilder.Append('?');
				ResourceSetExpression resourceSetExpression = re as ResourceSetExpression;
				if (resourceSetExpression != null)
				{
					foreach (object obj in resourceSetExpression.SequenceQueryOptions)
					{
						Expression expression = (Expression)obj;
						switch (expression.NodeType)
						{
						case (ExpressionType)10003:
							this.VisitQueryOptionExpression((TakeQueryOptionExpression)expression);
							break;
						case (ExpressionType)10004:
							this.VisitQueryOptionExpression((SkipQueryOptionExpression)expression);
							break;
						case (ExpressionType)10005:
							this.VisitQueryOptionExpression((OrderByQueryOptionExpression)expression);
							break;
						case (ExpressionType)10006:
							this.VisitQueryOptionExpression((FilterQueryOptionExpression)expression);
							break;
						}
					}
				}
				if (re.ExpandPaths.Count > 0)
				{
					this.VisitExpandOptions(re.ExpandPaths);
				}
				if (re.Projection != null && re.Projection.Paths.Count > 0)
				{
					this.VisitProjectionPaths(re.Projection.Paths);
				}
				if (re.CountOption == CountOption.InlineAll)
				{
					this.VisitCountOptions();
				}
				if (re.CustomQueryOptions.Count > 0)
				{
					this.VisitCustomQueryOptions(re.CustomQueryOptions);
				}
				this.AppendCachedQueryOptionsToUriBuilder();
			}
		}

		/// <summary>
		/// SkipQueryOptionExpression visit method.
		/// </summary>
		/// <param name="sqoe">SkipQueryOptionExpression expression to visit</param>
		// Token: 0x06000748 RID: 1864 RVA: 0x0001F135 File Offset: 0x0001D335
		internal void VisitQueryOptionExpression(SkipQueryOptionExpression sqoe)
		{
			this.AddAsCachedQueryOption('$' + "skip", this.ExpressionToString(sqoe.SkipAmount, false));
		}

		/// <summary>
		/// TakeQueryOptionExpression visit method.
		/// </summary>
		/// <param name="tqoe">TakeQueryOptionExpression expression to visit</param>
		// Token: 0x06000749 RID: 1865 RVA: 0x0001F15B File Offset: 0x0001D35B
		internal void VisitQueryOptionExpression(TakeQueryOptionExpression tqoe)
		{
			this.AddAsCachedQueryOption('$' + "top", this.ExpressionToString(tqoe.TakeAmount, false));
		}

		/// <summary>
		/// FilterQueryOptionExpression visit method.
		/// </summary>
		/// <param name="fqoe">FilterQueryOptionExpression expression to visit</param>
		// Token: 0x0600074A RID: 1866 RVA: 0x0001F181 File Offset: 0x0001D381
		internal void VisitQueryOptionExpression(FilterQueryOptionExpression fqoe)
		{
			this.AddAsCachedQueryOption('$' + "filter", this.ExpressionToString(fqoe.GetPredicate(), false));
		}

		/// <summary>
		/// OrderByQueryOptionExpression visit method.
		/// </summary>
		/// <param name="oboe">OrderByQueryOptionExpression expression to visit</param>
		// Token: 0x0600074B RID: 1867 RVA: 0x0001F1A8 File Offset: 0x0001D3A8
		internal void VisitQueryOptionExpression(OrderByQueryOptionExpression oboe)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			for (;;)
			{
				OrderByQueryOptionExpression.Selector selector = oboe.Selectors[num];
				stringBuilder.Append(this.ExpressionToString(selector.Expression, false));
				if (selector.Descending)
				{
					stringBuilder.Append(' ');
					stringBuilder.Append("desc");
				}
				if (++num == oboe.Selectors.Count)
				{
					break;
				}
				stringBuilder.Append(',');
			}
			this.AddAsCachedQueryOption('$' + "orderby", stringBuilder.ToString());
		}

		/// <summary>
		/// VisitExpandOptions visit method.
		/// </summary>
		/// <param name="paths">Expand Paths</param>
		// Token: 0x0600074C RID: 1868 RVA: 0x0001F238 File Offset: 0x0001D438
		internal void VisitExpandOptions(List<string> paths)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			for (;;)
			{
				stringBuilder.Append(paths[num]);
				if (++num == paths.Count)
				{
					break;
				}
				stringBuilder.Append(',');
			}
			this.AddAsCachedQueryOption('$' + "expand", stringBuilder.ToString());
		}

		/// <summary>
		/// ProjectionPaths visit method.
		/// </summary>
		/// <param name="paths">Projection Paths</param>
		// Token: 0x0600074D RID: 1869 RVA: 0x0001F290 File Offset: 0x0001D490
		internal void VisitProjectionPaths(List<string> paths)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			for (;;)
			{
				string text = paths[num];
				stringBuilder.Append(text);
				if (++num == paths.Count)
				{
					break;
				}
				stringBuilder.Append(',');
			}
			this.AddAsCachedQueryOption('$' + "select", stringBuilder.ToString());
			WebUtil.RaiseVersion(ref this.uriVersion, Util.DataServiceVersion2);
		}

		/// <summary>
		/// VisitCountOptions visit method.
		/// </summary>
		// Token: 0x0600074E RID: 1870 RVA: 0x0001F2FA File Offset: 0x0001D4FA
		internal void VisitCountOptions()
		{
			this.AddAsCachedQueryOption('$' + "inlinecount", "allpages");
			WebUtil.RaiseVersion(ref this.uriVersion, Util.DataServiceVersion2);
		}

		/// <summary>
		/// VisitCustomQueryOptions visit method.
		/// </summary>
		/// <param name="options">Custom query options</param>
		// Token: 0x0600074F RID: 1871 RVA: 0x0001F328 File Offset: 0x0001D528
		internal void VisitCustomQueryOptions(Dictionary<ConstantExpression, ConstantExpression> options)
		{
			List<ConstantExpression> list = options.Keys.ToList<ConstantExpression>();
			List<ConstantExpression> list2 = options.Values.ToList<ConstantExpression>();
			for (int i = 0; i < list.Count; i++)
			{
				string text = string.Concat(list[i].Value);
				string text2 = string.Concat(list2[i].Value);
				this.AddAsCachedQueryOption(text, text2);
			}
		}

		/// <summary>
		/// Caches query option to be grouped
		/// </summary>
		/// <param name="optionKey">The key.</param>
		/// <param name="optionValue">The value</param>
		// Token: 0x06000750 RID: 1872 RVA: 0x0001F38C File Offset: 0x0001D58C
		private void AddAsCachedQueryOption(string optionKey, string optionValue)
		{
			List<string> list = null;
			if (!this.cachedQueryOptions.TryGetValue(optionKey, out list))
			{
				list = new List<string>();
				this.cachedQueryOptions.Add(optionKey, list);
			}
			list.Add(optionValue);
		}

		/// <summary>
		/// Append all cached query options to uri.
		/// </summary>
		// Token: 0x06000751 RID: 1873 RVA: 0x0001F3C8 File Offset: 0x0001D5C8
		private void AppendCachedQueryOptionsToUriBuilder()
		{
			int num = 0;
			foreach (KeyValuePair<string, List<string>> keyValuePair in this.cachedQueryOptions)
			{
				if (num++ != 0)
				{
					this.uriBuilder.Append('&');
				}
				string key = keyValuePair.Key;
				string text = string.Join(",", keyValuePair.Value);
				this.uriBuilder.Append(key);
				this.uriBuilder.Append('=');
				this.uriBuilder.Append(text);
				if (key.Equals('$' + "inlinecount", StringComparison.Ordinal) || key.Equals('$' + "select", StringComparison.Ordinal))
				{
					WebUtil.RaiseVersion(ref this.uriVersion, Util.DataServiceVersion2);
				}
			}
		}

		/// <summary>Serializes an expression to a string.</summary>
		/// <param name="expression">Expression to serialize</param>
		/// <param name="inPath">Whether or not the expression being written is part of the path of the URI.</param>
		/// <returns>The serialized expression.</returns>
		// Token: 0x06000752 RID: 1874 RVA: 0x0001F4B8 File Offset: 0x0001D6B8
		private string ExpressionToString(Expression expression, bool inPath)
		{
			return ExpressionWriter.ExpressionToString(this.context, expression, inPath, ref this.uriVersion);
		}

		/// <summary>Data context used to generate type names for types.</summary>
		// Token: 0x04000482 RID: 1154
		private readonly DataServiceContext context;

		/// <summary>stringbuilder for constructed URI</summary>
		// Token: 0x04000483 RID: 1155
		private readonly StringBuilder uriBuilder;

		/// <summary>the request data service version for the uri</summary>
		// Token: 0x04000484 RID: 1156
		private Version uriVersion;

		/// <summary>the leaf resourceset for the URI being written</summary>
		// Token: 0x04000485 RID: 1157
		private ResourceSetExpression leafResourceSet;

		/// <summary>
		/// For caching query options to be grouped
		/// </summary>
		// Token: 0x04000486 RID: 1158
		private Dictionary<string, List<string>> cachedQueryOptions = new Dictionary<string, List<string>>(StringComparer.Ordinal);
	}
}
