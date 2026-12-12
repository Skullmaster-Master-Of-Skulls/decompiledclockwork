using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;
using Microsoft.Data.OData.Metadata;
using Microsoft.Data.OData.Query.Metadata;
using Microsoft.Data.OData.Query.SemanticAst;
using Microsoft.Data.OData.Query.SyntacticAst;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Semantic parser for the path of the request URI.
	/// </summary>
	// Token: 0x0200005B RID: 91
	internal sealed class ODataPathParser
	{
		/// <summary>
		/// Initializes a new instance of <see cref="T:Microsoft.Data.OData.Query.ODataPathParser" />.
		/// </summary>
		/// <param name="configuration">The parser's current configuration.</param>
		// Token: 0x06000243 RID: 579 RVA: 0x000088DA File Offset: 0x00006ADA
		internal ODataPathParser(ODataUriParserConfiguration configuration)
		{
			this.configuration = configuration;
		}

		/// <summary>
		/// Extracts the segment identifier and, if there are parenthesis in the segment, the expression in the parenthesis.  
		/// Will throw if identifier is not found or if the parenthesis expression is malformed.
		/// </summary>
		/// <remarks>Internal only so it can be called from tests. Should not be used outside <see cref="T:Microsoft.Data.OData.Query.ODataPathParser" />.</remarks>
		/// <param name="segmentText">The segment text.</param>
		/// <param name="identifier">The identifier that was found.</param>
		/// <param name="parenthesisExpression">The query portion that was found. Will be null after the call if no query portion was present.</param>
		// Token: 0x06000244 RID: 580 RVA: 0x00008900 File Offset: 0x00006B00
		internal static void ExtractSegmentIdentifierAndParenthesisExpression(string segmentText, out string identifier, out string parenthesisExpression)
		{
			int num = segmentText.IndexOf('(');
			if (num < 0)
			{
				identifier = segmentText;
				parenthesisExpression = null;
			}
			else
			{
				ExceptionUtil.ThrowSyntaxErrorIfNotValid(segmentText[segmentText.Length - 1] == ')');
				identifier = segmentText.Substring(0, num);
				parenthesisExpression = segmentText.Substring(num + 1, segmentText.Length - identifier.Length - 2);
			}
			if (identifier.Length == 0)
			{
				throw ExceptionUtil.ResourceNotFoundError(Strings.RequestUriProcessor_EmptySegmentInRequestUrl);
			}
		}

		/// <summary>Creates an <see cref="T:Microsoft.Data.OData.Query.SemanticAst.ODataPathSegment" /> array for the given <paramref name="segments" />.</summary>
		/// <param name="segments">Segments to process.</param>
		/// <returns>Segment information describing the given <paramref name="segments" />.</returns>
		// Token: 0x06000245 RID: 581 RVA: 0x00008974 File Offset: 0x00006B74
		internal IList<ODataPathSegment> ParsePath(ICollection<string> segments)
		{
			using (IEnumerator<string> enumerator = segments.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string text = enumerator.Current;
					this.segmentQueue.Enqueue(text);
				}
				goto IL_0052;
			}
			IL_0035:
			string text2;
			if (this.parsedSegments.Count == 0)
			{
				this.CreateFirstSegment(text2);
			}
			else
			{
				this.CreateNextSegment(text2);
			}
			IL_0052:
			if (!this.TryGetNextSegmentText(out text2))
			{
				List<ODataPathSegment> list = new List<ODataPathSegment>(this.parsedSegments.Count);
				foreach (ODataPathSegment odataPathSegment in this.parsedSegments)
				{
					list.Add(odataPathSegment);
				}
				this.parsedSegments.Clear();
				return list;
			}
			goto IL_0035;
		}

		/// <summary>
		/// Tries to find a single matching function import for the given identifier, parametes, and binding type.
		/// </summary>
		/// <param name="identifier">The identifier from the URI.</param>
		/// <param name="parenthesisExpression">The parenthesis expression contianing parameters, if any.</param>
		/// <param name="bindingType">The current binding type or null if there isn't one.</param>
		/// <param name="configuration">The configuration of the parser.</param>
		/// <param name="parsedParameters">The parsed parameters from the parenthesis expression.</param>
		/// <param name="matchingFunctionImport">The single matching function import if one could be determined.</param>
		/// <returns>Whether or not a matching function import could be found.</returns>
		// Token: 0x06000246 RID: 582 RVA: 0x00008A58 File Offset: 0x00006C58
		private static bool TryBindingParametersAndMatchingOperation(string identifier, string parenthesisExpression, IEdmType bindingType, ODataUriParserConfiguration configuration, out ICollection<OperationSegmentParameter> parsedParameters, out IEdmFunctionImport matchingFunctionImport)
		{
			matchingFunctionImport = null;
			ICollection<FunctionParameterToken> collection;
			if (!string.IsNullOrEmpty(parenthesisExpression))
			{
				if (!FunctionParameterParser.TrySplitFunctionParameters(identifier, parenthesisExpression, out collection))
				{
					IODataUriParserModelExtensions iodataUriParserModelExtensions = configuration.Model as IODataUriParserModelExtensions;
					if (iodataUriParserModelExtensions != null && configuration.Settings.UseWcfDataServicesServerBehavior)
					{
						IEdmFunctionImport edmFunctionImport = iodataUriParserModelExtensions.FindFunctionImportByBindingParameterType(bindingType, identifier, Enumerable.Empty<string>());
						if (edmFunctionImport != null)
						{
							throw ExceptionUtil.CreateBadRequestError(Strings.RequestUriProcessor_SegmentDoesNotSupportKeyPredicates(identifier));
						}
					}
					parsedParameters = null;
					return false;
				}
			}
			else
			{
				collection = new Collection<FunctionParameterToken>();
			}
			if (FunctionOverloadResolver.ResolveFunctionsFromList(identifier, collection.Select<FunctionParameterToken, string>((FunctionParameterToken k) => k.ParameterName).ToList<string>(), bindingType, configuration.Model, out matchingFunctionImport) && FunctionParameterParser.TryParseFunctionParameters(collection, configuration, matchingFunctionImport, out parsedParameters))
			{
				return true;
			}
			parsedParameters = null;
			return false;
		}

		/// <summary>Determines a matching target kind from the specified type.</summary>
		/// <param name="type">ResourceType of element to get kind for.</param>
		/// <returns>An appropriate <see cref="T:Microsoft.Data.OData.Query.RequestTargetKind" /> for the specified <paramref name="type" />.</returns>
		// Token: 0x06000247 RID: 583 RVA: 0x00008B10 File Offset: 0x00006D10
		private static RequestTargetKind TargetKindFromType(IEdmType type)
		{
			switch (type.TypeKind)
			{
			case EdmTypeKind.Entity:
				return RequestTargetKind.Resource;
			case EdmTypeKind.Complex:
				return RequestTargetKind.ComplexObject;
			case EdmTypeKind.Collection:
				if (type.IsEntityOrEntityCollectionType())
				{
					return RequestTargetKind.Resource;
				}
				return RequestTargetKind.Collection;
			}
			return RequestTargetKind.Primitive;
		}

		/// <summary>
		/// Checks for single result, otherwise throws.
		/// </summary>
		/// <param name="isSingleResult">indicates whether the current result is single result or not.</param>
		/// <param name="identifier">current segment identifier.</param>
		// Token: 0x06000248 RID: 584 RVA: 0x00008B50 File Offset: 0x00006D50
		private static void CheckSingleResult(bool isSingleResult, string identifier)
		{
			if (!isSingleResult)
			{
				throw ExceptionUtil.CreateBadRequestError(Strings.RequestUriProcessor_CannotQueryCollections(identifier));
			}
		}

		/// <summary>
		/// Tries to get the next segment's text to parse.
		/// </summary>
		/// <param name="segmentText">The segment text to parse.</param>
		/// <returns>Whether there was a next segment.</returns>
		// Token: 0x06000249 RID: 585 RVA: 0x00008B61 File Offset: 0x00006D61
		private bool TryGetNextSegmentText(out string segmentText)
		{
			return this.TryGetNextSegmentText(false, out segmentText);
		}

		/// <summary>
		/// Tries to get the next segment's text to parse. Should not be called except by the other overload which does not have the extra parameter.
		/// </summary>
		/// <param name="previousSegmentWasEscapeMarker">Whether the previous segment was an escape marker.</param>
		/// <param name="segmentText">The segment text to parse.</param>
		/// <returns>Whether there was a next segment.</returns>
		// Token: 0x0600024A RID: 586 RVA: 0x00008B6C File Offset: 0x00006D6C
		private bool TryGetNextSegmentText(bool previousSegmentWasEscapeMarker, out string segmentText)
		{
			if (this.segmentQueue.Count == 0)
			{
				segmentText = null;
				return false;
			}
			segmentText = this.segmentQueue.Dequeue();
			if (segmentText == "$")
			{
				this.nextSegmentMustReferToMetadata = true;
				return this.TryGetNextSegmentText(true, out segmentText);
			}
			if (!previousSegmentWasEscapeMarker)
			{
				this.nextSegmentMustReferToMetadata = false;
			}
			if (this.parsedSegments.Count > 0)
			{
				this.ThrowIfMustBeLeafSegment(this.parsedSegments[this.parsedSegments.Count - 1]);
			}
			return true;
		}

		/// <summary>
		/// Tries to handle the given text as a key if the URL conventions support it and it was not preceeded by an escape segment.
		/// </summary>
		/// <param name="segmentText">The text which might be a key.</param>
		/// <returns>Whether or not the text was handled as a key.</returns>
		// Token: 0x0600024B RID: 587 RVA: 0x00008BF0 File Offset: 0x00006DF0
		private bool TryHandleAsKeySegment(string segmentText)
		{
			ODataPathSegment odataPathSegment = this.parsedSegments[this.parsedSegments.Count - 1];
			KeySegment keySegment;
			if (!this.nextSegmentMustReferToMetadata && SegmentKeyHandler.TryHandleSegmentAsKey(segmentText, odataPathSegment, this.configuration.UrlConventions.UrlConvention, out keySegment))
			{
				this.parsedSegments.Add(keySegment);
				return true;
			}
			return false;
		}

		/// <summary>
		/// Throws if the given segment must be a leaf, as a later segment is being created.
		/// </summary>
		/// <param name="previous">The previous segment which may need to be a leaf.</param>
		// Token: 0x0600024C RID: 588 RVA: 0x00008C48 File Offset: 0x00006E48
		private void ThrowIfMustBeLeafSegment(ODataPathSegment previous)
		{
			OperationSegment operationSegment = previous as OperationSegment;
			if (operationSegment != null)
			{
				foreach (IEdmFunctionImport edmFunctionImport in operationSegment.Operations)
				{
					bool flag = this.configuration.Model.IsAction(edmFunctionImport);
					if (flag)
					{
						throw ExceptionUtil.CreateBadRequestError(Strings.RequestUriProcessor_MustBeLeafSegment(previous.Identifier));
					}
				}
			}
			if (previous.TargetKind == RequestTargetKind.Batch || previous.TargetKind == RequestTargetKind.Metadata || previous.TargetKind == RequestTargetKind.PrimitiveValue || previous.TargetKind == RequestTargetKind.VoidOperation || previous.TargetKind == RequestTargetKind.OpenPropertyValue || previous.TargetKind == RequestTargetKind.MediaResource || (previous.TargetKind == RequestTargetKind.Collection && operationSegment == null))
			{
				throw ExceptionUtil.ResourceNotFoundError(Strings.RequestUriProcessor_MustBeLeafSegment(previous.Identifier));
			}
		}

		/// <summary>
		/// Try to handle the segment as $count.
		/// </summary>
		/// <param name="segmentText">The segment text to handle.</param>
		/// <returns>Whether the segment was $count.</returns>
		// Token: 0x0600024D RID: 589 RVA: 0x00008D14 File Offset: 0x00006F14
		private bool TryCreateCountSegment(string segmentText)
		{
			string text;
			string text2;
			ODataPathParser.ExtractSegmentIdentifierAndParenthesisExpression(segmentText, out text, out text2);
			if (text != "$count")
			{
				return false;
			}
			ExceptionUtil.ThrowSyntaxErrorIfNotValid(text2 == null || this.configuration.Settings.UseWcfDataServicesServerBehavior);
			ODataPathSegment odataPathSegment = this.parsedSegments[this.parsedSegments.Count - 1];
			if (odataPathSegment.TargetKind != RequestTargetKind.Resource)
			{
				throw ExceptionUtil.ResourceNotFoundError(Strings.RequestUriProcessor_CountNotSupported(odataPathSegment.Identifier));
			}
			if (odataPathSegment.SingleResult)
			{
				throw ExceptionUtil.ResourceNotFoundError(Strings.RequestUriProcessor_CannotQuerySingletons(odataPathSegment.Identifier, "$count"));
			}
			this.parsedSegments.Add(CountSegment.Instance);
			return true;
		}

		/// <summary>
		/// Tries to handle the segment as $links. If it is $links, then the rest of the path will be parsed/validated in this call.
		/// </summary>
		/// <param name="text">The text of the segment.</param>
		/// <returns>Whether the text was $links.</returns>
		// Token: 0x0600024E RID: 590 RVA: 0x00008DB8 File Offset: 0x00006FB8
		private bool TryCreateLinksSegment(string text)
		{
			string text2;
			string text3;
			ODataPathParser.ExtractSegmentIdentifierAndParenthesisExpression(text, out text2, out text3);
			if (text2 != "$links")
			{
				return false;
			}
			ExceptionUtil.ThrowSyntaxErrorIfNotValid(text3 == null);
			ODataPathSegment odataPathSegment = this.parsedSegments[this.parsedSegments.Count - 1];
			if (odataPathSegment.TargetKind != RequestTargetKind.Resource)
			{
				throw ExceptionUtil.CreateBadRequestError(Strings.PathParser_LinksNotSupported(odataPathSegment.Identifier));
			}
			ODataPathParser.CheckSingleResult(odataPathSegment.SingleResult, odataPathSegment.Identifier);
			string text4;
			if (!this.TryGetNextSegmentText(out text4))
			{
				throw ExceptionUtil.CreateBadRequestError(Strings.RequestUriProcessor_MissingSegmentAfterLink("$links"));
			}
			ODataPathParser.ExtractSegmentIdentifierAndParenthesisExpression(text4, out text2, out text3);
			IEdmProperty edmProperty;
			if (!this.TryBindProperty(text2, out edmProperty))
			{
				ExceptionUtil.ThrowIfResourceDoesNotExist(odataPathSegment.TargetEdmType.IsOpenType(), text2);
				throw ExceptionUtil.CreateBadRequestError(Strings.OpenNavigationPropertiesNotSupportedOnOpenTypes(text2));
			}
			IEdmNavigationProperty edmNavigationProperty = edmProperty as IEdmNavigationProperty;
			if (edmNavigationProperty == null)
			{
				throw ExceptionUtil.CreateBadRequestError(Strings.RequestUriProcessor_LinkSegmentMustBeFollowedByEntitySegment(edmProperty.Name, "$links"));
			}
			IEdmEntitySet edmEntitySet = odataPathSegment.TargetEdmEntitySet.FindNavigationTarget(edmNavigationProperty);
			if (edmEntitySet == null)
			{
				throw ExceptionUtil.CreateResourceNotFound(edmProperty.Name);
			}
			this.parsedSegments.Add(new NavigationPropertyLinkSegment(edmNavigationProperty, edmEntitySet));
			this.TryBindKeyFromParentheses(text3);
			if (this.TryGetNextSegmentText(out text4) && !this.TryHandleAsKeySegment(text4) && !this.TryCreateCountSegment(text4))
			{
				throw ExceptionUtil.ResourceNotFoundError(Strings.RequestUriProcessor_CannotSpecifyAfterPostLinkSegment(text4, "$links"));
			}
			if (this.TryGetNextSegmentText(out text4))
			{
				throw ExceptionUtil.ResourceNotFoundError(Strings.RequestUriProcessor_CannotSpecifyAfterPostLinkSegment(text4, "$links"));
			}
			return true;
		}

		/// <summary>
		/// Tries to bind a key from the parenthetical section of a segment.
		/// </summary>
		/// <param name="parenthesesSection">The section of the segment inside parentheses, or null if there was none.</param>
		// Token: 0x0600024F RID: 591 RVA: 0x00008F20 File Offset: 0x00007120
		private void TryBindKeyFromParentheses(string parenthesesSection)
		{
			if (parenthesesSection == null)
			{
				return;
			}
			ODataPathSegment odataPathSegment = this.parsedSegments[this.parsedSegments.Count - 1];
			ODataPathSegment odataPathSegment2;
			if (!SegmentKeyHandler.TryCreateKeySegmentFromParentheses(odataPathSegment, parenthesesSection, out odataPathSegment2))
			{
				return;
			}
			this.parsedSegments.Add(odataPathSegment2);
		}

		/// <summary>
		/// Try to handle the segment as $value.
		/// </summary>
		/// <param name="text">The segment text.</param>
		/// <returns>Whether the segment was $value.</returns>
		// Token: 0x06000250 RID: 592 RVA: 0x00008F64 File Offset: 0x00007164
		private bool TryCreateValueSegment(string text)
		{
			string text2;
			string text3;
			ODataPathParser.ExtractSegmentIdentifierAndParenthesisExpression(text, out text2, out text3);
			if (text2 != "$value")
			{
				return false;
			}
			ExceptionUtil.ThrowSyntaxErrorIfNotValid(text3 == null);
			ODataPathSegment odataPathSegment = this.parsedSegments[this.parsedSegments.Count - 1];
			ODataPathSegment odataPathSegment2 = new ValueSegment(odataPathSegment.EdmType);
			if (odataPathSegment.TargetKind == RequestTargetKind.Primitive)
			{
				odataPathSegment2.CopyValuesFrom(odataPathSegment);
			}
			else
			{
				odataPathSegment2.TargetEdmType = odataPathSegment.TargetEdmType;
			}
			odataPathSegment2.Identifier = "$value";
			odataPathSegment2.SingleResult = true;
			ODataPathParser.CheckSingleResult(odataPathSegment.SingleResult, odataPathSegment.Identifier);
			if (odataPathSegment.TargetKind == RequestTargetKind.Primitive)
			{
				odataPathSegment2.TargetKind = RequestTargetKind.PrimitiveValue;
				if (odataPathSegment.TargetEdmType.IsSpatial())
				{
					throw ExceptionUtil.CreateBadRequestError(Strings.BadRequest_ValuesCannotBeReturnedForSpatialTypes);
				}
			}
			else if (odataPathSegment.TargetKind == RequestTargetKind.OpenProperty)
			{
				odataPathSegment2.TargetKind = RequestTargetKind.OpenPropertyValue;
			}
			else
			{
				odataPathSegment2.TargetKind = RequestTargetKind.MediaResource;
			}
			this.parsedSegments.Add(odataPathSegment2);
			return true;
		}

		/// <summary>
		/// Creates a new segment for an open property.
		/// </summary>
		/// <param name="previous">previous segment info.</param>
		/// <param name="identifier">name of the segment.</param>
		/// <param name="parenthesisExpression">whether this segment has a query portion or not.</param>
		// Token: 0x06000251 RID: 593 RVA: 0x0000904C File Offset: 0x0000724C
		private void CreateOpenPropertySegment(ODataPathSegment previous, string identifier, string parenthesisExpression)
		{
			ODataPathSegment odataPathSegment = new OpenPropertySegment(identifier);
			if (previous.TargetEdmType != null)
			{
				ExceptionUtil.ThrowIfResourceDoesNotExist(previous.TargetEdmType.IsOpenType(), odataPathSegment.Identifier);
			}
			if (parenthesisExpression != null)
			{
				throw ExceptionUtil.CreateBadRequestError(Strings.OpenNavigationPropertiesNotSupportedOnOpenTypes(odataPathSegment.Identifier));
			}
			this.parsedSegments.Add(odataPathSegment);
		}

		/// <summary>
		/// Creates a named stream segment
		/// </summary>
		/// <param name="previous">previous segment info.</param>
		/// <param name="streamProperty">stream property to create the segment for.</param>
		// Token: 0x06000252 RID: 594 RVA: 0x000090A0 File Offset: 0x000072A0
		private void CreateNamedStreamSegment(ODataPathSegment previous, IEdmProperty streamProperty)
		{
			ODataPathSegment odataPathSegment = new PropertySegment((IEdmStructuralProperty)streamProperty);
			odataPathSegment.TargetKind = RequestTargetKind.MediaResource;
			odataPathSegment.SingleResult = true;
			odataPathSegment.TargetEdmType = previous.TargetEdmType;
			this.parsedSegments.Add(odataPathSegment);
		}

		/// <summary>Creates the first <see cref="T:Microsoft.Data.OData.Query.SemanticAst.ODataPathSegment" /> for a request.</summary>
		/// <param name="segmentText">The text of the segment.</param>
		// Token: 0x06000253 RID: 595 RVA: 0x000090E0 File Offset: 0x000072E0
		private void CreateFirstSegment(string segmentText)
		{
			string text;
			string text2;
			ODataPathParser.ExtractSegmentIdentifierAndParenthesisExpression(segmentText, out text, out text2);
			if (text == "$metadata")
			{
				ExceptionUtil.ThrowSyntaxErrorIfNotValid(text2 == null);
				this.parsedSegments.Add(MetadataSegment.Instance);
				return;
			}
			if (text == "$batch")
			{
				ExceptionUtil.ThrowSyntaxErrorIfNotValid(text2 == null);
				this.parsedSegments.Add(BatchSegment.Instance);
				return;
			}
			if (text == "$count")
			{
				throw ExceptionUtil.CreateResourceNotFound(Strings.RequestUriProcessor_CountOnRoot);
			}
			if (this.TryCreateSegmentForServiceOperation(text, text2))
			{
				return;
			}
			if (this.configuration.BatchReferenceCallback != null && ODataPathParser.ContentIdRegex.IsMatch(text))
			{
				ExceptionUtil.ThrowSyntaxErrorIfNotValid(text2 == null);
				BatchReferenceSegment batchReferenceSegment = this.configuration.BatchReferenceCallback(text);
				if (batchReferenceSegment != null)
				{
					this.parsedSegments.Add(batchReferenceSegment);
					return;
				}
			}
			IODataUriParserModelExtensions iodataUriParserModelExtensions = this.configuration.Model as IODataUriParserModelExtensions;
			IEdmEntitySet edmEntitySet;
			if (iodataUriParserModelExtensions != null)
			{
				edmEntitySet = iodataUriParserModelExtensions.FindEntitySetFromContainerQualifiedName(text);
			}
			else
			{
				edmEntitySet = this.configuration.Model.ResolveEntitySet(text);
			}
			if (edmEntitySet != null)
			{
				ODataPathSegment odataPathSegment = new EntitySetSegment(edmEntitySet)
				{
					Identifier = text
				};
				this.parsedSegments.Add(odataPathSegment);
				this.TryBindKeyFromParentheses(text2);
				return;
			}
			ExceptionUtil.ThrowIfResourceDoesNotExist(this.TryCreateSegmentForOperation(null, text, text2), text);
		}

		/// <summary>
		/// Tries to parse the segment as a service operation
		/// </summary>
		/// <param name="identifier">The identifier for the segment.</param>
		/// <param name="queryPortion">The query portion</param>
		/// <returns>Whether or not the identifier referred to a service operation.</returns>
		// Token: 0x06000254 RID: 596 RVA: 0x00009230 File Offset: 0x00007430
		private bool TryCreateSegmentForServiceOperation(string identifier, string queryPortion)
		{
			IODataUriParserModelExtensions iodataUriParserModelExtensions = this.configuration.Model as IODataUriParserModelExtensions;
			IEdmFunctionImport edmFunctionImport;
			if (iodataUriParserModelExtensions == null)
			{
				List<IEdmFunctionImport> list = (from f in this.configuration.Model.ResolveFunctionImports(identifier)
					where this.configuration.Model.IsServiceOperation(f)
					select f).ToList<IEdmFunctionImport>();
				if (list.Count == 0)
				{
					return false;
				}
				if (list.Count != 1)
				{
					throw ExceptionUtil.CreateBadRequestError(Strings.PathParser_ServiceOperationsWithSameName(identifier));
				}
				edmFunctionImport = list.Single<IEdmFunctionImport>();
			}
			else
			{
				edmFunctionImport = iodataUriParserModelExtensions.FindServiceOperation(identifier);
				if (edmFunctionImport == null)
				{
					return false;
				}
			}
			IEdmEntitySet targetEntitySet = edmFunctionImport.GetTargetEntitySet(null, this.configuration.Model);
			if (targetEntitySet == null && edmFunctionImport.ReturnType != null && edmFunctionImport.ReturnType.Definition.IsEntityOrEntityCollectionType())
			{
				throw new ODataException(Strings.RequestUriProcessor_EntitySetNotSpecified(edmFunctionImport.Name));
			}
			ODataPathSegment odataPathSegment = new OperationSegment(edmFunctionImport, targetEntitySet)
			{
				Identifier = identifier
			};
			odataPathSegment.TargetEdmEntitySet = targetEntitySet;
			if (edmFunctionImport.ReturnType != null)
			{
				odataPathSegment.TargetEdmType = edmFunctionImport.ReturnType.Definition;
				odataPathSegment.TargetKind = ODataPathParser.TargetKindFromType(odataPathSegment.TargetEdmType);
				odataPathSegment.SingleResult = !edmFunctionImport.ReturnType.IsCollection();
				if (odataPathSegment.SingleResult && !string.IsNullOrEmpty(queryPortion))
				{
					throw ExceptionUtil.CreateBadRequestError(Strings.RequestUriProcessor_SegmentDoesNotSupportKeyPredicates(odataPathSegment.Identifier));
				}
				this.parsedSegments.Add(odataPathSegment);
				if (!string.IsNullOrEmpty(queryPortion))
				{
					this.TryBindKeyFromParentheses(queryPortion);
				}
			}
			else
			{
				if (!string.IsNullOrEmpty(queryPortion) && !this.configuration.Settings.UseWcfDataServicesServerBehavior)
				{
					throw ExceptionUtil.CreateBadRequestError(Strings.RequestUriProcessor_SegmentDoesNotSupportKeyPredicates(odataPathSegment.Identifier));
				}
				odataPathSegment.TargetEdmType = null;
				odataPathSegment.TargetKind = RequestTargetKind.VoidOperation;
				this.parsedSegments.Add(odataPathSegment);
			}
			return true;
		}

		/// <summary>
		/// Tries to parse a segment as a function or action.
		/// </summary>
		/// <param name="previousSegment">The previous segment before the operation to be invoked.</param>
		/// <param name="identifier">The name of the segment</param>
		/// <param name="parenthesisExpression">The query portion</param>
		/// <returns>Whether or not the identifier referred to an action.</returns>
		// Token: 0x06000255 RID: 597 RVA: 0x000093E4 File Offset: 0x000075E4
		private bool TryCreateSegmentForOperation(ODataPathSegment previousSegment, string identifier, string parenthesisExpression)
		{
			IEdmType edmType = ((previousSegment == null) ? null : previousSegment.EdmType);
			ICollection<OperationSegmentParameter> collection;
			IEdmFunctionImport edmFunctionImport;
			if (!ODataPathParser.TryBindingParametersAndMatchingOperation(identifier, parenthesisExpression, edmType, this.configuration, out collection, out edmFunctionImport))
			{
				return false;
			}
			if (!UriEdmHelpers.IsBindingTypeValid(edmType))
			{
				throw ExceptionUtil.CreateBadRequestError(Strings.RequestUriProcessor_OperationSegmentBoundToANonEntityType);
			}
			if (previousSegment != null && edmType == null)
			{
				throw new ODataException(Strings.FunctionCallBinder_CallingFunctionOnOpenProperty(identifier));
			}
			IEdmTypeReference returnType = edmFunctionImport.ReturnType;
			IEdmEntitySet edmEntitySet = null;
			if (returnType != null)
			{
				IEdmEntitySet edmEntitySet2 = ((previousSegment == null) ? null : previousSegment.TargetEdmEntitySet);
				edmEntitySet = edmFunctionImport.GetTargetEntitySet(edmEntitySet2, this.configuration.Model);
			}
			if (previousSegment is BatchReferenceSegment)
			{
				throw ExceptionUtil.CreateBadRequestError(Strings.RequestUriProcessor_BatchedActionOnEntityCreatedInSameChangeset(identifier));
			}
			ODataPathSegment odataPathSegment = new OperationSegment(new IEdmFunctionImport[] { edmFunctionImport }, collection, edmEntitySet)
			{
				Identifier = identifier
			};
			if (returnType != null)
			{
				odataPathSegment.TargetEdmEntitySet = edmEntitySet;
				odataPathSegment.TargetEdmType = returnType.Definition;
				odataPathSegment.TargetKind = ODataPathParser.TargetKindFromType(odataPathSegment.TargetEdmType);
				if (odataPathSegment.TargetEdmType.IsEntityOrEntityCollectionType() && odataPathSegment.TargetEdmEntitySet == null)
				{
					throw new ODataException(Strings.RequestUriProcessor_EntitySetNotSpecified(identifier));
				}
				odataPathSegment.SingleResult = !edmFunctionImport.ReturnType.IsCollection();
			}
			else
			{
				odataPathSegment.TargetEdmEntitySet = null;
				odataPathSegment.TargetEdmType = null;
				odataPathSegment.TargetKind = RequestTargetKind.VoidOperation;
			}
			this.parsedSegments.Add(odataPathSegment);
			return true;
		}

		/// <summary>
		/// Creates the next segment.
		/// </summary>
		/// <param name="text">The text for the next segment.</param>
		// Token: 0x06000256 RID: 598 RVA: 0x00009530 File Offset: 0x00007730
		private void CreateNextSegment(string text)
		{
			if (this.TryHandleAsKeySegment(text))
			{
				return;
			}
			if (this.TryCreateValueSegment(text))
			{
				return;
			}
			ODataPathSegment odataPathSegment = this.parsedSegments[this.parsedSegments.Count - 1];
			if (odataPathSegment.TargetKind == RequestTargetKind.Primitive)
			{
				throw ExceptionUtil.ResourceNotFoundError(Strings.RequestUriProcessor_ValueSegmentAfterScalarPropertySegment(odataPathSegment.Identifier, text));
			}
			if (this.TryCreateLinksSegment(text))
			{
				return;
			}
			if (this.TryCreateCountSegment(text))
			{
				return;
			}
			string text2;
			string text3;
			ODataPathParser.ExtractSegmentIdentifierAndParenthesisExpression(text, out text2, out text3);
			IEdmProperty edmProperty;
			if (odataPathSegment.SingleResult && odataPathSegment.TargetEdmType != null && this.TryBindProperty(text2, out edmProperty))
			{
				ODataPathParser.CheckSingleResult(odataPathSegment.SingleResult, odataPathSegment.Identifier);
				this.CreatePropertySegment(odataPathSegment, edmProperty, text3);
				return;
			}
			if (this.TryCreateTypeNameSegment(odataPathSegment, text2, text3))
			{
				return;
			}
			if (this.TryCreateSegmentForOperation(odataPathSegment, text2, text3))
			{
				return;
			}
			ODataPathParser.CheckSingleResult(odataPathSegment.SingleResult, odataPathSegment.Identifier);
			this.CreateOpenPropertySegment(odataPathSegment, text2, text3);
		}

		/// <summary>
		/// Tries to bind the identifier as a property.
		/// </summary>
		/// <param name="identifier">The identifier to bind.</param>
		/// <param name="projectedProperty">The property, if one was found.</param>
		/// <returns>Whether a property matching the identifier was found.</returns>
		// Token: 0x06000257 RID: 599 RVA: 0x0000960C File Offset: 0x0000780C
		private bool TryBindProperty(string identifier, out IEdmProperty projectedProperty)
		{
			ODataPathSegment odataPathSegment = this.parsedSegments[this.parsedSegments.Count - 1];
			projectedProperty = null;
			IEdmStructuredType edmStructuredType = odataPathSegment.TargetEdmType as IEdmStructuredType;
			if (edmStructuredType == null)
			{
				IEdmCollectionType edmCollectionType = odataPathSegment.TargetEdmType as IEdmCollectionType;
				if (edmCollectionType != null)
				{
					edmStructuredType = edmCollectionType.ElementType.Definition as IEdmStructuredType;
				}
			}
			if (edmStructuredType == null)
			{
				return false;
			}
			projectedProperty = edmStructuredType.FindProperty(identifier);
			return projectedProperty != null;
		}

		/// <summary>
		/// Tries to create a type name segment if the given identifier refers to a known type.
		/// </summary>
		/// <param name="previous">previous segment info.</param>
		/// <param name="identifier">The current raw segment identifier being interpreted.</param>
		/// <param name="parenthesisExpression">Parenthesis expression of this segment.</param>
		/// <returns>Whether or not a type segment was created for the identifier.</returns>
		// Token: 0x06000258 RID: 600 RVA: 0x0000967C File Offset: 0x0000787C
		private bool TryCreateTypeNameSegment(ODataPathSegment previous, string identifier, string parenthesisExpression)
		{
			IEdmType edmType;
			if (previous.TargetEdmType == null || (edmType = this.configuration.Model.FindType(identifier)) == null)
			{
				return false;
			}
			IEdmType edmType2 = previous.TargetEdmType;
			if (edmType2.TypeKind == EdmTypeKind.Collection)
			{
				edmType2 = ((IEdmCollectionType)edmType2).ElementType.Definition;
			}
			if (!edmType.IsOrInheritsFrom(edmType2) && !edmType2.IsOrInheritsFrom(edmType))
			{
				throw ExceptionUtil.CreateBadRequestError(Strings.RequestUriProcessor_InvalidTypeIdentifier_UnrelatedType(edmType.ODataFullName(), edmType2.ODataFullName()));
			}
			IEdmType edmType3 = edmType;
			if (previous.EdmType.TypeKind == EdmTypeKind.Collection)
			{
				edmType3 = new EdmCollectionType(new EdmEntityTypeReference((IEdmEntityType)edmType3, false));
			}
			ODataPathSegment odataPathSegment = new TypeSegment(edmType3, previous.TargetEdmEntitySet)
			{
				Identifier = identifier,
				TargetKind = previous.TargetKind,
				SingleResult = previous.SingleResult,
				TargetEdmType = edmType
			};
			this.parsedSegments.Add(odataPathSegment);
			this.TryBindKeyFromParentheses(parenthesisExpression);
			return true;
		}

		/// <summary>
		/// Creates a property segment
		/// </summary>
		/// <param name="previous">previous segment info.</param>
		/// <param name="property">property to create the segment for.</param>
		/// <param name="queryPortion">query portion for this segment, if specified.</param>
		// Token: 0x06000259 RID: 601 RVA: 0x00009764 File Offset: 0x00007964
		private void CreatePropertySegment(ODataPathSegment previous, IEdmProperty property, string queryPortion)
		{
			if (property.Type.IsStream())
			{
				ExceptionUtil.ThrowSyntaxErrorIfNotValid(queryPortion == null || this.configuration.Settings.UseWcfDataServicesServerBehavior);
				this.CreateNamedStreamSegment(previous, property);
				return;
			}
			ODataPathSegment odataPathSegment;
			if (property.PropertyKind == EdmPropertyKind.Navigation)
			{
				IEdmNavigationProperty edmNavigationProperty = (IEdmNavigationProperty)property;
				IEdmEntitySet edmEntitySet = previous.TargetEdmEntitySet.FindNavigationTarget(edmNavigationProperty);
				if (edmEntitySet == null)
				{
					throw new ODataException(Strings.RequestUriProcessor_TargetEntitySetNotFound(property.Name));
				}
				odataPathSegment = new NavigationPropertySegment(edmNavigationProperty, edmEntitySet);
			}
			else
			{
				odataPathSegment = new PropertySegment((IEdmStructuralProperty)property);
				switch (property.Type.TypeKind())
				{
				case EdmTypeKind.Complex:
					odataPathSegment.TargetKind = RequestTargetKind.ComplexObject;
					goto IL_00B6;
				case EdmTypeKind.Collection:
					odataPathSegment.TargetKind = RequestTargetKind.Collection;
					goto IL_00B6;
				}
				odataPathSegment.TargetKind = RequestTargetKind.Primitive;
			}
			IL_00B6:
			this.parsedSegments.Add(odataPathSegment);
			ExceptionUtil.ThrowSyntaxErrorIfNotValid(queryPortion == null || (property.Type.IsCollection() && property.Type.AsCollection().ElementType().IsEntity()));
			this.TryBindKeyFromParentheses(queryPortion);
		}

		/// <summary>
		/// regex pattern to match a contentID
		/// </summary>
		// Token: 0x04000099 RID: 153
		internal static readonly Regex ContentIdRegex = new Regex("^\\$[0-9]+$", RegexOptions.Compiled | RegexOptions.Singleline);

		/// <summary>
		/// The queue of segments remaining to be parsed. Should be populated and cleared out on each pass through the main path parsing loop.
		/// </summary>
		// Token: 0x0400009A RID: 154
		private readonly Queue<string> segmentQueue = new Queue<string>();

		/// <summary>
		/// The collection of segments that have been parsed so far.
		/// </summary>
		// Token: 0x0400009B RID: 155
		private readonly List<ODataPathSegment> parsedSegments = new List<ODataPathSegment>();

		/// <summary>
		/// The parser's current configuration.
		/// </summary>
		// Token: 0x0400009C RID: 156
		private readonly ODataUriParserConfiguration configuration;

		/// <summary>
		/// Indicates that the next segment encountered must refer to something in 'metadata-space' and cannot be a key expression.
		/// </summary>
		// Token: 0x0400009D RID: 157
		private bool nextSegmentMustReferToMetadata;
	}
}
