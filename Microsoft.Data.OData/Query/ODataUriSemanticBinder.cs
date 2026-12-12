using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Query.Metadata;
using Microsoft.Data.OData.Query.SemanticAst;
using Microsoft.Data.OData.Query.SyntacticAst;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Bind an entire Uri to Metadata.
	/// </summary>
	// Token: 0x0200001A RID: 26
	internal sealed class ODataUriSemanticBinder
	{
		/// <summary>
		/// Create a new ODataUriSemanticBinder to bind an entire uri to Metadata.
		/// </summary>
		/// <param name="bindingState">the current state of the binding algorithm</param>
		/// <param name="bindMethod">pointer to the metadata bind method.</param>
		// Token: 0x060000A2 RID: 162 RVA: 0x00003890 File Offset: 0x00001A90
		public ODataUriSemanticBinder(BindingState bindingState, MetadataBinder.QueryTokenVisitor bindMethod)
		{
			ExceptionUtils.CheckArgumentNotNull<BindingState>(bindingState, "bindingState");
			ExceptionUtils.CheckArgumentNotNull<MetadataBinder.QueryTokenVisitor>(bindMethod, "bindMethod");
			this.bindingState = bindingState;
			this.bindMethod = bindMethod;
		}

		/// <summary>
		/// Binds a <see cref="T:Microsoft.Data.OData.Query.SyntacticTree" />.
		/// </summary>
		/// <param name="syntax">The query descriptor token to bind.</param>
		/// <returns>The bound query descriptor.</returns>
		// Token: 0x060000A3 RID: 163 RVA: 0x000038BC File Offset: 0x00001ABC
		public ODataUri BindTree(SyntacticTree syntax)
		{
			ExceptionUtils.CheckArgumentNotNull<SyntacticTree>(syntax, "syntax");
			ExceptionUtils.CheckArgumentNotNull<ICollection<string>>(syntax.Path, "syntax.Path");
			this.bindingState.QueryOptions = new List<CustomQueryOptionToken>(syntax.QueryOptions);
			long? num = null;
			long? num2 = null;
			InlineCountKind? inlineCountKind = null;
			ODataPath odataPath = ODataPathFactory.BindPath(syntax.Path, this.bindingState.Configuration);
			RangeVariable rangeVariable = NodeFactory.CreateImplicitRangeVariable(odataPath);
			if (rangeVariable != null)
			{
				this.bindingState.RangeVariables.Push(rangeVariable);
			}
			if (syntax.Filter != null || syntax.OrderByTokens.Any<OrderByToken>())
			{
				this.bindingState.ImplicitRangeVariable = this.bindingState.RangeVariables.Peek();
			}
			FilterClause filterClause = this.BindFilter(syntax, rangeVariable);
			OrderByClause orderByClause = this.BindOrderBy(syntax, rangeVariable, odataPath);
			num = ODataUriSemanticBinder.BindSkip(syntax, rangeVariable, odataPath);
			num2 = ODataUriSemanticBinder.BindTop(syntax, rangeVariable, odataPath);
			SelectExpandClause selectExpandClause = ODataUriSemanticBinder.BindSelectExpand(syntax, odataPath, this.bindingState.Configuration);
			inlineCountKind = ODataUriSemanticBinder.BindInlineCount(syntax, odataPath);
			List<QueryNode> list = MetadataBinder.ProcessQueryOptions(this.bindingState, this.bindMethod);
			this.bindingState.RangeVariables.Pop();
			this.bindingState.ImplicitRangeVariable = null;
			return new ODataUri(odataPath, list, selectExpandClause, filterClause, orderByClause, num, num2, inlineCountKind);
		}

		/// <summary>
		/// Bind an inline count option
		/// </summary>
		/// <param name="syntax">The inline count option to bind.</param>
		/// <param name="path">the top level path</param>
		/// <returns>an InlineCountKind representing this inline count option</returns>
		// Token: 0x060000A4 RID: 164 RVA: 0x00003A08 File Offset: 0x00001C08
		public static InlineCountKind? BindInlineCount(SyntacticTree syntax, ODataPath path)
		{
			if (syntax.InlineCount == null)
			{
				return null;
			}
			if (!path.EdmType().IsEntityCollection())
			{
				throw new ODataException(Strings.MetadataBinder_QueryOptionNotApplicable("$inlinecount"));
			}
			return new InlineCountKind?(syntax.InlineCount.Value);
		}

		/// <summary>
		/// Bind a select and expand option.
		/// </summary>
		/// <param name="syntax">A syntax tree containing the select and expand options to bind</param>
		/// <param name="path">the top level path</param>
		/// <param name="configuration">The configuration to use for binding.</param>
		/// <returns>a select expand clause bound to metadata</returns>
		// Token: 0x060000A5 RID: 165 RVA: 0x00003A60 File Offset: 0x00001C60
		public static SelectExpandClause BindSelectExpand(SyntacticTree syntax, ODataPath path, ODataUriParserConfiguration configuration)
		{
			if (syntax.Select == null && syntax.Expand == null)
			{
				return null;
			}
			if (!path.EdmType().IsEntityCollection() && !path.EdmType().IsEntity())
			{
				throw new ODataException(Strings.MetadataBinder_QueryOptionNotApplicable("$select or $expand"));
			}
			return SelectExpandSemanticBinder.Parse((IEdmEntityType)((IEdmCollectionTypeReference)path.EdmType()).ElementType().Definition, path.EntitySet(), syntax.Expand, syntax.Select, configuration);
		}

		/// <summary>
		/// Bind a top option
		/// </summary>
		/// <param name="syntax">a syntax tree containing the top option to bind</param>
		/// <param name="rangeVariable">the range variable that iterates over the top level collection</param>
		/// <param name="path">the top level path</param>
		/// <returns>a nullable long representing this top option</returns>
		// Token: 0x060000A6 RID: 166 RVA: 0x00003ADC File Offset: 0x00001CDC
		public static long? BindTop(SyntacticTree syntax, RangeVariable rangeVariable, ODataPath path)
		{
			if (syntax.Top == null)
			{
				return null;
			}
			if (rangeVariable == null || !path.EdmType().IsEntityCollection())
			{
				throw new ODataException(Strings.MetadataBinder_QueryOptionNotApplicable("$top"));
			}
			int? top = syntax.Top;
			return MetadataBinder.ProcessTop((top != null) ? new long?((long)top.GetValueOrDefault()) : null);
		}

		/// <summary>
		/// Bind a skip option
		/// </summary>
		/// <param name="syntax">a syntax tree containing the skip option</param>
		/// <param name="rangeVariable">the range variable that iterates over the top level collection</param>
		/// <param name="path">the top level path.</param>
		/// <returns>a nullable long representing this skip option</returns>
		// Token: 0x060000A7 RID: 167 RVA: 0x00003B50 File Offset: 0x00001D50
		public static long? BindSkip(SyntacticTree syntax, RangeVariable rangeVariable, ODataPath path)
		{
			if (syntax.Skip == null)
			{
				return null;
			}
			if (rangeVariable == null || !path.EdmType().IsEntityCollection())
			{
				throw new ODataException(Strings.MetadataBinder_QueryOptionNotApplicable("$skip"));
			}
			int? skip = syntax.Skip;
			return MetadataBinder.ProcessSkip((skip != null) ? new long?((long)skip.GetValueOrDefault()) : null);
		}

		/// <summary>
		/// Bind an orderby option
		/// </summary>
		/// <param name="syntax">a syntac tree containing the orderby option</param>
		/// <param name="rangeVariable">the range variable that iterates over the top level collection</param>
		/// <param name="path">the top level path</param>
		/// <returns>an OrderByClause representing this orderby option</returns>
		// Token: 0x060000A8 RID: 168 RVA: 0x00003BC4 File Offset: 0x00001DC4
		public OrderByClause BindOrderBy(SyntacticTree syntax, RangeVariable rangeVariable, ODataPath path)
		{
			if (syntax.OrderByTokens == null || !syntax.OrderByTokens.Any<OrderByToken>())
			{
				return null;
			}
			if (rangeVariable == null || !path.EdmType().IsEntityCollection())
			{
				throw new ODataException(Strings.MetadataBinder_QueryOptionNotApplicable("$orderby"));
			}
			OrderByBinder orderByBinder = new OrderByBinder(this.bindMethod);
			return orderByBinder.BindOrderBy(this.bindingState, syntax.OrderByTokens);
		}

		/// <summary>
		/// Bind a filter option
		/// </summary>
		/// <param name="syntax">a syntactic tree containing the filter option</param>
		/// <param name="rangeVariable">the range variable that iterates over the top level collection.</param>
		/// <returns>A filter clause representing this filter option</returns>
		// Token: 0x060000A9 RID: 169 RVA: 0x00003C28 File Offset: 0x00001E28
		public FilterClause BindFilter(SyntacticTree syntax, RangeVariable rangeVariable)
		{
			if (syntax.Filter == null)
			{
				return null;
			}
			if (rangeVariable == null)
			{
				throw new ODataException(Strings.MetadataBinder_QueryOptionNotApplicable("$filter"));
			}
			FilterBinder filterBinder = new FilterBinder(this.bindMethod, this.bindingState);
			return filterBinder.BindFilter(syntax.Filter);
		}

		/// <summary>
		/// The current state of the binding algorithm.
		/// </summary>
		// Token: 0x04000044 RID: 68
		private readonly BindingState bindingState;

		/// <summary>
		/// pointer to the metadata bind method.
		/// </summary>
		// Token: 0x04000045 RID: 69
		private readonly MetadataBinder.QueryTokenVisitor bindMethod;
	}
}
