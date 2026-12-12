using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Evaluation;
using Microsoft.Data.OData.Query.SemanticAst;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Component for handling key expressions in URIs.
	/// </summary>
	// Token: 0x0200005C RID: 92
	internal static class SegmentKeyHandler
	{
		/// <summary>Tries to create a key segment for the given filter if it is non empty.</summary>
		/// <param name="previous">Segment on which to compose.</param>
		/// <param name="parenthesisExpression">Parenthesis expression of segment.</param>
		/// <param name="keySegment">The key segment that was created if the key was non-empty.</param>
		/// <returns>Whether the key was non-empty.</returns>
		// Token: 0x0600025D RID: 605 RVA: 0x00009880 File Offset: 0x00007A80
		internal static bool TryCreateKeySegmentFromParentheses(ODataPathSegment previous, string parenthesisExpression, out ODataPathSegment keySegment)
		{
			ExceptionUtil.ThrowSyntaxErrorIfNotValid(!previous.SingleResult);
			SegmentArgumentParser segmentArgumentParser;
			ExceptionUtil.ThrowSyntaxErrorIfNotValid(SegmentArgumentParser.TryParseKeysFromUri(parenthesisExpression, out segmentArgumentParser));
			if (segmentArgumentParser.IsEmpty)
			{
				keySegment = null;
				return false;
			}
			keySegment = SegmentKeyHandler.CreateKeySegment(previous, segmentArgumentParser);
			return true;
		}

		/// <summary>
		/// Tries to handle the current segment as a key property value.
		/// </summary>
		/// <param name="segmentText">The segment text.</param>
		/// <param name="previous">The previous segment.</param>
		/// <param name="urlConvention">The current url convention for the server.</param>
		/// <param name="keySegment">The key segment that was created if the segment could be interpreted as a key.</param>
		/// <returns>Whether or not the segment was interpreted as a key.</returns>
		// Token: 0x0600025E RID: 606 RVA: 0x000098C0 File Offset: 0x00007AC0
		internal static bool TryHandleSegmentAsKey(string segmentText, ODataPathSegment previous, UrlConvention urlConvention, out KeySegment keySegment)
		{
			keySegment = null;
			if (!urlConvention.GenerateKeyAsSegment)
			{
				return false;
			}
			if (previous.SingleResult)
			{
				return false;
			}
			if (SegmentKeyHandler.IsSystemSegment(segmentText))
			{
				return false;
			}
			IEdmEntityType edmEntityType;
			if (previous.TargetEdmType == null || !previous.TargetEdmType.IsEntityOrEntityCollectionType(out edmEntityType))
			{
				return false;
			}
			List<IEdmStructuralProperty> list = edmEntityType.Key().ToList<IEdmStructuralProperty>();
			if (list.Count > 1)
			{
				return false;
			}
			keySegment = SegmentKeyHandler.CreateKeySegment(previous, SegmentArgumentParser.FromSegment(segmentText));
			return true;
		}

		/// <summary>
		/// Determines whether the segment text is a system-reserved identifier like $'count'.
		/// </summary>
		/// <param name="segmentText">The segment text.</param>
		/// <returns>
		///   <c>true</c> if the segment text is a system-reserved identifier like $'count'; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x0600025F RID: 607 RVA: 0x0000992D File Offset: 0x00007B2D
		private static bool IsSystemSegment(string segmentText)
		{
			return segmentText[0] == '$' && (segmentText.Length < 2 || segmentText[1] != '$');
		}

		/// <summary>
		/// Parses the key properties based on the segment's target type, then creates a new segment for the key.
		/// </summary>
		/// <param name="segment">The segment to apply the key to.</param>
		/// <param name="key">The key to apply.</param>
		/// <returns>The newly created key segment.</returns>
		// Token: 0x06000260 RID: 608 RVA: 0x00009958 File Offset: 0x00007B58
		private static KeySegment CreateKeySegment(ODataPathSegment segment, SegmentArgumentParser key)
		{
			IEdmEntityType edmEntityType = null;
			ExceptionUtil.ThrowSyntaxErrorIfNotValid(segment.TargetEdmType != null && segment.TargetEdmType.IsEntityOrEntityCollectionType(out edmEntityType));
			List<IEdmStructuralProperty> list = edmEntityType.Key().ToList<IEdmStructuralProperty>();
			if (list.Count != key.ValueCount)
			{
				throw ExceptionUtil.CreateBadRequestError(Strings.BadRequest_KeyCountMismatch(edmEntityType.FullName()));
			}
			if (!key.AreValuesNamed && key.ValueCount > 1)
			{
				throw ExceptionUtil.CreateBadRequestError(Strings.RequestUriProcessor_KeysMustBeNamed);
			}
			IEnumerable<KeyValuePair<string, object>> enumerable;
			ExceptionUtil.ThrowSyntaxErrorIfNotValid(key.TryConvertValues(list, out enumerable));
			IEdmEntityType edmEntityType2;
			segment.TargetEdmType.IsEntityOrEntityCollectionType(out edmEntityType2);
			KeySegment keySegment = new KeySegment(enumerable, edmEntityType2, segment.TargetEdmEntitySet);
			keySegment.CopyValuesFrom(segment);
			keySegment.SingleResult = true;
			return keySegment;
		}
	}
}
