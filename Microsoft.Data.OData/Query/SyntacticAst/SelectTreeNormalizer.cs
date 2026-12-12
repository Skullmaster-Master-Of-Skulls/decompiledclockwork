using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Translate a select tree into the right format to be used with an expand tree.
	/// </summary>
	// Token: 0x02000061 RID: 97
	internal static class SelectTreeNormalizer
	{
		/// <summary>
		/// Normalize a SelectToken into something that can be used to trim an expand tree.
		/// </summary>
		/// <param name="treeToNormalize">The select token to normalize</param>
		/// <returns>Normalized SelectToken</returns>
		// Token: 0x0600026D RID: 621 RVA: 0x00009F5C File Offset: 0x0000815C
		public static SelectToken NormalizeSelectTree(SelectToken treeToNormalize)
		{
			PathReverser pathReverser = new PathReverser();
			List<PathSegmentToken> list = treeToNormalize.Properties.Select<PathSegmentToken, PathSegmentToken>((PathSegmentToken property) => property.Accept<PathSegmentToken>(pathReverser)).ToList<PathSegmentToken>();
			return new SelectToken(list);
		}
	}
}
