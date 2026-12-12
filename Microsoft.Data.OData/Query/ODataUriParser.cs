using System;
using System.Collections.Generic;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;
using Microsoft.Data.OData.Query.SemanticAst;
using Microsoft.Data.OData.Query.SyntacticAst;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Main Public API to parse an ODataURI.
	/// </summary>
	// Token: 0x0200004E RID: 78
	public sealed class ODataUriParser
	{
		/// <summary>
		/// Build an ODataUriParser
		/// </summary>
		/// <param name="model">Model to use for metadata binding.</param>
		/// <param name="serviceRoot">Absolute URI of the service root.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if input model is null.</exception>
		/// <exception cref="T:System.ArgumentException">Throws if the input serviceRoot is not an AbsoluteUri</exception>
		// Token: 0x060001FE RID: 510 RVA: 0x00007D5C File Offset: 0x00005F5C
		public ODataUriParser(IEdmModel model, Uri serviceRoot)
		{
			this.configuration = new ODataUriParserConfiguration(model, serviceRoot);
		}

		/// <summary>
		/// The settings for this instance of <see cref="T:Microsoft.Data.OData.Query.ODataUriParser" />. Refer to the documentation for the individual properties of <see cref="T:Microsoft.Data.OData.Query.ODataUriParserSettings" /> for more information.
		/// </summary>
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001FF RID: 511 RVA: 0x00007D71 File Offset: 0x00005F71
		public ODataUriParserSettings Settings
		{
			get
			{
				return this.configuration.Settings;
			}
		}

		/// <summary>
		/// Gets the model for this ODataUriParser
		/// </summary>
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000200 RID: 512 RVA: 0x00007D7E File Offset: 0x00005F7E
		public IEdmModel Model
		{
			get
			{
				return this.configuration.Model;
			}
		}

		/// <summary>
		/// Gets the absolute URI of the service root.
		/// </summary>
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000201 RID: 513 RVA: 0x00007D8B File Offset: 0x00005F8B
		public Uri ServiceRoot
		{
			get
			{
				return this.configuration.ServiceRoot;
			}
		}

		/// <summary>
		/// Gets or Sets the <see cref="T:Microsoft.Data.OData.Query.ODataUrlConventions" /> to use while parsing, specifically
		/// whether to recognize keys as segments or not.
		/// </summary>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input value is null.</exception>
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000202 RID: 514 RVA: 0x00007D98 File Offset: 0x00005F98
		// (set) Token: 0x06000203 RID: 515 RVA: 0x00007DA5 File Offset: 0x00005FA5
		public ODataUrlConventions UrlConventions
		{
			get
			{
				return this.configuration.UrlConventions;
			}
			set
			{
				this.configuration.UrlConventions = value;
			}
		}

		/// <summary>
		/// Gets or Sets a callback that returns a BatchReferenceSegment (to be used for $0 in batch)
		/// </summary>
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000204 RID: 516 RVA: 0x00007DB3 File Offset: 0x00005FB3
		// (set) Token: 0x06000205 RID: 517 RVA: 0x00007DC0 File Offset: 0x00005FC0
		public Func<string, BatchReferenceSegment> BatchReferenceCallback
		{
			get
			{
				return this.configuration.BatchReferenceCallback;
			}
			set
			{
				this.configuration.BatchReferenceCallback = value;
			}
		}

		/// <summary>
		/// Gets or sets a callback that returns the raw string value for an aliased function parameter.
		/// </summary>
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000206 RID: 518 RVA: 0x00007DCE File Offset: 0x00005FCE
		// (set) Token: 0x06000207 RID: 519 RVA: 0x00007DDB File Offset: 0x00005FDB
		public Func<string, string> FunctionParameterAliasCallback
		{
			get
			{
				return this.configuration.FunctionParameterAliasCallback;
			}
			set
			{
				this.configuration.FunctionParameterAliasCallback = value;
			}
		}

		/// <summary>
		/// Parses a <paramref name="filter" /> clause on the given <paramref name="elementType" />, binding
		/// the text into semantic nodes using the provided <paramref name="model" />.
		/// </summary>
		/// <param name="filter">String representation of the filter expression.</param>
		/// <param name="model">Model to use for metadata binding.</param>
		/// <param name="elementType">Type that the filter clause refers to.</param>
		/// <returns>A <see cref="T:Microsoft.Data.OData.Query.SemanticAst.FilterClause" /> representing the metadata bound filter expression.</returns>
		// Token: 0x06000208 RID: 520 RVA: 0x00007DEC File Offset: 0x00005FEC
		public static FilterClause ParseFilter(string filter, IEdmModel model, IEdmType elementType)
		{
			ODataUriParser odataUriParser = new ODataUriParser(model, null);
			return odataUriParser.ParseFilter(filter, elementType, null);
		}

		/// <summary>
		/// Parses a <paramref name="filter" /> clause on the given <paramref name="elementType" />, binding
		/// the text into semantic nodes using the provided <paramref name="model" />.
		/// </summary>
		/// <param name="filter">String representation of the filter expression.</param>
		/// <param name="model">Model to use for metadata binding.</param>
		/// <param name="elementType">Type that the filter clause refers to.</param>
		/// <param name="entitySet">EntitySet that the elements beign filtered are from.</param>
		/// <returns>A <see cref="T:Microsoft.Data.OData.Query.SemanticAst.FilterClause" /> representing the metadata bound filter expression.</returns>
		// Token: 0x06000209 RID: 521 RVA: 0x00007E0C File Offset: 0x0000600C
		public static FilterClause ParseFilter(string filter, IEdmModel model, IEdmType elementType, IEdmEntitySet entitySet)
		{
			ODataUriParser odataUriParser = new ODataUriParser(model, null);
			return odataUriParser.ParseFilter(filter, elementType, entitySet);
		}

		/// <summary>
		/// Parses a <paramref name="orderBy" /> clause on the given <paramref name="elementType" />, binding
		/// the text into semantic nodes using the provided <paramref name="model" />.
		/// </summary>
		/// <param name="orderBy">String representation of the orderby expression.</param>
		/// <param name="model">Model to use for metadata binding.</param>
		/// <param name="elementType">Type that the orderby clause refers to.</param>
		/// <returns>A <see cref="T:Microsoft.Data.OData.Query.SemanticAst.OrderByClause" /> representing the metadata bound orderby expression.</returns>
		// Token: 0x0600020A RID: 522 RVA: 0x00007E2C File Offset: 0x0000602C
		public static OrderByClause ParseOrderBy(string orderBy, IEdmModel model, IEdmType elementType)
		{
			ODataUriParser odataUriParser = new ODataUriParser(model, null);
			return odataUriParser.ParseOrderBy(orderBy, elementType, null);
		}

		/// <summary>
		/// Parses a <paramref name="orderBy " /> clause on the given <paramref name="elementType" />, binding
		/// the text into semantic nodes using the provided <paramref name="model" />.
		/// </summary>
		/// <param name="orderBy">String representation of the orderby expression.</param>
		/// <param name="model">Model to use for metadata binding.</param>
		/// <param name="elementType">Type that the orderby clause refers to.</param>
		/// <param name="entitySet">EntitySet that the elements beign filtered are from.</param>
		/// <returns>A <see cref="T:Microsoft.Data.OData.Query.SemanticAst.OrderByClause" /> representing the metadata bound orderby expression.</returns>
		// Token: 0x0600020B RID: 523 RVA: 0x00007E4C File Offset: 0x0000604C
		public static OrderByClause ParseOrderBy(string orderBy, IEdmModel model, IEdmType elementType, IEdmEntitySet entitySet)
		{
			ODataUriParser odataUriParser = new ODataUriParser(model, null);
			return odataUriParser.ParseOrderBy(orderBy, elementType, entitySet);
		}

		/// <summary>
		/// Parse a filter clause from an instantiated class.
		/// </summary>
		/// <param name="filter">the filter clause to parse</param>
		/// <param name="elementType">Type that the select and expand clauses are projecting.</param>
		/// <param name="entitySet">EntitySet that the elements being filtered are from.</param>
		/// <returns>A FilterClause representing the metadata bound filter expression.</returns>
		// Token: 0x0600020C RID: 524 RVA: 0x00007E6A File Offset: 0x0000606A
		public FilterClause ParseFilter(string filter, IEdmType elementType, IEdmEntitySet entitySet)
		{
			return this.ParseFilterImplementation(filter, elementType, entitySet);
		}

		/// <summary>
		/// Parse an orderby clause from an instance of this class
		/// </summary>
		/// <param name="orderBy">the orderby clause to parse</param>
		/// <param name="elementType">Type that the select and expand clauses are projecting.</param>
		/// <param name="entitySet">EntitySet that the elements being filtered are from.</param>
		/// <returns>An OrderByClause representing the metadata bound orderby expression.</returns>
		// Token: 0x0600020D RID: 525 RVA: 0x00007E75 File Offset: 0x00006075
		public OrderByClause ParseOrderBy(string orderBy, IEdmType elementType, IEdmEntitySet entitySet)
		{
			return this.ParseOrderByImplementation(orderBy, elementType, entitySet);
		}

		/// <summary>
		/// Parses a <paramref name="pathUri" /> into a semantic <see cref="T:Microsoft.Data.OData.Query.SemanticAst.ODataPath" /> object. 
		/// </summary>
		/// <remarks>
		/// This is designed to parse the Path of a URL. If it is used to parse paths that are contained
		/// within other places, such as $filter expressions, then it may not enforce correct rules.
		/// </remarks>
		/// <param name="pathUri">The absolute URI which holds the path to parse.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.Query.SemanticAst.ODataPath" /> representing the metadata-bound path expression.</returns>
		/// <exception cref="T:Microsoft.Data.OData.ODataException">Throws if the serviceRoot member is null, or if the input path is not an absolute uri.</exception>
		// Token: 0x0600020E RID: 526 RVA: 0x00007E80 File Offset: 0x00006080
		public ODataPath ParsePath(Uri pathUri)
		{
			ExceptionUtils.CheckArgumentNotNull<Uri>(pathUri, "pathUri");
			if (this.configuration.ServiceRoot == null)
			{
				throw new ODataException(Strings.UriParser_NeedServiceRootForThisOverload);
			}
			if (!pathUri.IsAbsoluteUri)
			{
				throw new ODataException(Strings.UriParser_UriMustBeAbsolute(pathUri));
			}
			UriPathParser uriPathParser = new UriPathParser(this.Settings.PathLimit);
			ICollection<string> collection = uriPathParser.ParsePathIntoSegments(pathUri, this.configuration.ServiceRoot);
			return ODataPathFactory.BindPath(collection, this.configuration);
		}

		/// <summary>
		/// ParseSelectAndExpand from an instantiated class
		/// </summary>
		/// <param name="select">the select to parse</param>
		/// <param name="expand">the expand to parse</param>
		/// <param name="elementType">Type that the select and expand clauses are projecting.</param>
		/// <param name="entitySet">EntitySet that the elements being filtered are from. This can be null, if so that null will propagate through the resulting SelectExpandClause.</param>
		/// <returns>A SelectExpandClause with the semantic representation of select and expand terms</returns>
		// Token: 0x0600020F RID: 527 RVA: 0x00007EFA File Offset: 0x000060FA
		public SelectExpandClause ParseSelectAndExpand(string select, string expand, IEdmEntityType elementType, IEdmEntitySet entitySet)
		{
			return this.ParseSelectAndExpandImplementation(select, expand, elementType, entitySet);
		}

		/// <summary>
		/// Parse a full Uri into its contingent parts with semantic meaning attached to each part. 
		/// See <see cref="T:Microsoft.Data.OData.Query.ODataUri" />.
		/// </summary>
		/// <param name="fullUri">The full uri to parse.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.Query.ODataUri" /> representing the full uri.</returns>
		// Token: 0x06000210 RID: 528 RVA: 0x00007F07 File Offset: 0x00006107
		internal ODataUri ParseUri(Uri fullUri)
		{
			return this.ParseUriImplementation(fullUri);
		}

		/// <summary>
		/// Parses an inline count option
		/// </summary>
		/// <param name="inlineCount">The inline count string from the query</param>
		/// <returns>An InlineCountKind representing that inline count option.</returns>
		// Token: 0x06000211 RID: 529 RVA: 0x00007F10 File Offset: 0x00006110
		internal InlineCountKind ParseInlineCount(string inlineCount)
		{
			return this.ParseInlineCountImplementation(inlineCount);
		}

		/// <summary>
		/// Parses the full Uri.
		/// </summary>
		/// <param name="fullUri">The full uri to parse</param>
		/// <returns>An ODataUri representing the full uri</returns>
		// Token: 0x06000212 RID: 530 RVA: 0x00007F1C File Offset: 0x0000611C
		private ODataUri ParseUriImplementation(Uri fullUri)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(this.configuration.Model, "model");
			ExceptionUtils.CheckArgumentNotNull<Uri>(this.configuration.ServiceRoot, "serviceRoot");
			ExceptionUtils.CheckArgumentNotNull<Uri>(fullUri, "fullUri");
			SyntacticTree syntacticTree = SyntacticTree.ParseUri(fullUri, this.configuration.ServiceRoot, this.Settings.FilterLimit);
			ExceptionUtils.CheckArgumentNotNull<SyntacticTree>(syntacticTree, "syntax");
			BindingState bindingState = new BindingState(this.configuration);
			MetadataBinder metadataBinder = new MetadataBinder(bindingState);
			ODataUriSemanticBinder odataUriSemanticBinder = new ODataUriSemanticBinder(bindingState, new MetadataBinder.QueryTokenVisitor(metadataBinder.Bind));
			return odataUriSemanticBinder.BindTree(syntacticTree);
		}

		/// <summary>
		/// Parses a <paramref name="filter" /> clause on the given <paramref name="elementType" />, binding
		/// the text into semantic nodes using the provided.
		/// </summary>
		/// <param name="filter">String representation of the filter expression.</param>
		/// <param name="elementType">Type that the filter clause refers to.</param>
		/// <param name="entitySet">EntitySet that the elements beign filtered are from.</param>
		/// <returns>A <see cref="T:Microsoft.Data.OData.Query.SemanticAst.FilterClause" /> representing the metadata bound filter expression.</returns>
		// Token: 0x06000213 RID: 531 RVA: 0x00007FB4 File Offset: 0x000061B4
		private FilterClause ParseFilterImplementation(string filter, IEdmType elementType, IEdmEntitySet entitySet)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataUriParserConfiguration>(this.configuration, "this.configuration");
			ExceptionUtils.CheckArgumentNotNull<IEdmType>(elementType, "elementType");
			ExceptionUtils.CheckArgumentNotNull<string>(filter, "filter");
			UriQueryExpressionParser uriQueryExpressionParser = new UriQueryExpressionParser(this.Settings.FilterLimit);
			QueryToken queryToken = uriQueryExpressionParser.ParseFilter(filter);
			BindingState bindingState = new BindingState(this.configuration);
			bindingState.ImplicitRangeVariable = NodeFactory.CreateImplicitRangeVariable(elementType.ToTypeReference(), entitySet);
			bindingState.RangeVariables.Push(bindingState.ImplicitRangeVariable);
			MetadataBinder metadataBinder = new MetadataBinder(bindingState);
			FilterBinder filterBinder = new FilterBinder(new MetadataBinder.QueryTokenVisitor(metadataBinder.Bind), bindingState);
			return filterBinder.BindFilter(queryToken);
		}

		/// <summary>
		/// Parses a <paramref name="orderBy " /> clause on the given <paramref name="elementType" />, binding
		/// the text into semantic nodes using the provided model.
		/// </summary>
		/// <param name="orderBy">String representation of the orderby expression.</param>
		/// <param name="elementType">Type that the orderby clause refers to.</param>
		/// <param name="entitySet">EntitySet that the elements beign filtered are from.</param>
		/// <returns>A <see cref="T:Microsoft.Data.OData.Query.SemanticAst.OrderByClause" /> representing the metadata bound orderby expression.</returns>
		// Token: 0x06000214 RID: 532 RVA: 0x00008058 File Offset: 0x00006258
		private OrderByClause ParseOrderByImplementation(string orderBy, IEdmType elementType, IEdmEntitySet entitySet)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(this.configuration.Model, "model");
			ExceptionUtils.CheckArgumentNotNull<IEdmType>(elementType, "elementType");
			ExceptionUtils.CheckArgumentNotNull<string>(orderBy, "orderBy");
			UriQueryExpressionParser uriQueryExpressionParser = new UriQueryExpressionParser(this.Settings.OrderByLimit);
			IEnumerable<OrderByToken> enumerable = uriQueryExpressionParser.ParseOrderBy(orderBy);
			BindingState bindingState = new BindingState(this.configuration);
			bindingState.ImplicitRangeVariable = NodeFactory.CreateImplicitRangeVariable(elementType.ToTypeReference(), entitySet);
			bindingState.RangeVariables.Push(bindingState.ImplicitRangeVariable);
			MetadataBinder metadataBinder = new MetadataBinder(bindingState);
			OrderByBinder orderByBinder = new OrderByBinder(new MetadataBinder.QueryTokenVisitor(metadataBinder.Bind));
			return orderByBinder.BindOrderBy(bindingState, enumerable);
		}

		/// <summary>
		/// Parses the <paramref name="select" /> and <paramref name="expand" /> clauses on the given <paramref name="elementType" />, binding
		/// the text into a metadata-bound list of properties to be selected using the provided model.
		/// </summary>
		/// <param name="select">String representation of the select expression from the URI.</param>
		/// <param name="expand">String representation of the expand expression from the URI.</param>
		/// <param name="elementType">Type that the select and expand clauses are projecting.</param>
		/// <param name="entitySet">EntitySet that the elements being filtered are from.</param>
		/// <returns>A <see cref="T:Microsoft.Data.OData.Query.SemanticAst.SelectExpandClause" /> representing the metadata bound orderby expression.</returns>
		// Token: 0x06000215 RID: 533 RVA: 0x00008100 File Offset: 0x00006300
		private SelectExpandClause ParseSelectAndExpandImplementation(string select, string expand, IEdmEntityType elementType, IEdmEntitySet entitySet)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(this.configuration.Model, "model");
			ExceptionUtils.CheckArgumentNotNull<IEdmEntityType>(elementType, "elementType");
			ISelectExpandTermParser selectExpandTermParser = SelectExpandTermParserFactory.Create(select, this.Settings);
			SelectToken selectToken = selectExpandTermParser.ParseSelect();
			ISelectExpandTermParser selectExpandTermParser2 = SelectExpandTermParserFactory.Create(expand, this.Settings);
			ExpandToken expandToken = selectExpandTermParser2.ParseExpand();
			return SelectExpandSemanticBinder.Parse(elementType, entitySet, expandToken, selectToken, this.configuration);
		}

		/// <summary>
		/// Parses an inline count option
		/// </summary>
		/// <param name="inlineCount">The inline count string from the query</param>
		/// <returns>An InlineCountKind representing that inline count option.</returns>
		/// <exception cref="T:Microsoft.Data.OData.ODataException">Throws if the input inlineCount is not a valid $inlinecount value.</exception>
		// Token: 0x06000216 RID: 534 RVA: 0x00008168 File Offset: 0x00006368
		private InlineCountKind ParseInlineCountImplementation(string inlineCount)
		{
			inlineCount = inlineCount.Trim();
			string text;
			if ((text = inlineCount) != null)
			{
				if (text == "allpages")
				{
					return InlineCountKind.AllPages;
				}
				if (text == "none")
				{
					return InlineCountKind.None;
				}
			}
			throw new ODataException(Strings.ODataUriParser_InvalidInlineCount(inlineCount));
		}

		/// <summary>
		/// The parser's configuration.
		/// </summary>
		// Token: 0x04000083 RID: 131
		private readonly ODataUriParserConfiguration configuration;
	}
}
