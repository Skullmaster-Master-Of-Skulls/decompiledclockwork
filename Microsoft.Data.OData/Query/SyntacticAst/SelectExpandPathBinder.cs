using System;
using System.Collections.Generic;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Query.Metadata;
using Microsoft.Data.OData.Query.SemanticAst;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Walk down a chain of type segments, checking that we find the correct type at each level.
	/// </summary>
	// Token: 0x02000098 RID: 152
	internal static class SelectExpandPathBinder
	{
		/// <summary>
		/// Follow any type segments on the path, stopping at the first segment that isn't a type token.
		/// </summary>
		/// <param name="firstTypeToken">the first type segment</param>
		/// <param name="model">the model these types are contained in.</param>
		/// <param name="maxDepth">the maximum recursive depth</param>
		/// <param name="currentLevelEntityType">the top level entity type, will be overwritten with the last entity type in the chain</param>
		/// <param name="firstNonTypeToken">the first non type token in the path</param>
		/// <returns>A path with type segments added to it.</returns>
		// Token: 0x060003A0 RID: 928 RVA: 0x0000BBF8 File Offset: 0x00009DF8
		public static IEnumerable<ODataPathSegment> FollowTypeSegments(PathSegmentToken firstTypeToken, IEdmModel model, int maxDepth, ref IEdmEntityType currentLevelEntityType, out PathSegmentToken firstNonTypeToken)
		{
			ExceptionUtils.CheckArgumentNotNull<PathSegmentToken>(firstTypeToken, "firstTypeToken");
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			if (!firstTypeToken.IsNamespaceOrContainerQualified())
			{
				throw new ODataException(Strings.SelectExpandPathBinder_FollowNonTypeSegment(firstTypeToken.Identifier));
			}
			int num = 0;
			List<ODataPathSegment> list = new List<ODataPathSegment>();
			PathSegmentToken pathSegmentToken = firstTypeToken;
			while (pathSegmentToken.IsNamespaceOrContainerQualified() && pathSegmentToken.NextToken != null)
			{
				IEdmEntityType edmEntityType = currentLevelEntityType;
				currentLevelEntityType = UriEdmHelpers.FindTypeFromModel(model, pathSegmentToken.Identifier) as IEdmEntityType;
				if (currentLevelEntityType == null)
				{
					throw new ODataException(Strings.ExpandItemBinder_CannotFindType(pathSegmentToken.Identifier));
				}
				UriEdmHelpers.CheckRelatedTo(edmEntityType, currentLevelEntityType);
				list.Add(new TypeSegment(currentLevelEntityType, null));
				num++;
				pathSegmentToken = pathSegmentToken.NextToken;
				if (num >= maxDepth)
				{
					throw new ODataException(Strings.ExpandItemBinder_PathTooDeep);
				}
			}
			firstNonTypeToken = pathSegmentToken;
			return list;
		}
	}
}
