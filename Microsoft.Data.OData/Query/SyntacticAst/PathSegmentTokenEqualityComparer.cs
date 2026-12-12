using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Equality comparer for <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.PathSegmentToken" />.
	/// </summary>
	// Token: 0x02000056 RID: 86
	internal sealed class PathSegmentTokenEqualityComparer : EqualityComparer<PathSegmentToken>
	{
		/// <summary>
		/// Determines whether the two paths are equivalent.
		/// </summary>
		/// <param name="first">The first path to compare.</param>
		/// <param name="second">The second path to compare.</param>
		/// <returns>Whether the two paths are equivalent.</returns>
		// Token: 0x06000234 RID: 564 RVA: 0x000085C7 File Offset: 0x000067C7
		public override bool Equals(PathSegmentToken first, PathSegmentToken second)
		{
			return (first == null && second == null) || (first != null && second != null && this.ToHashableString(first) == this.ToHashableString(second));
		}

		/// <summary>
		/// Returns a hash code for the given path.
		/// </summary>
		/// <param name="path">The path to hash.</param>
		/// <returns>
		/// A hash code for this instance, suitable for use in hashing algorithms and data structures like a hash table. 
		/// </returns>
		// Token: 0x06000235 RID: 565 RVA: 0x000085EC File Offset: 0x000067EC
		public override int GetHashCode(PathSegmentToken path)
		{
			if (path == null)
			{
				return 0;
			}
			return this.ToHashableString(path).GetHashCode();
		}

		/// <summary>
		/// Converts the token to a string that is sufficiently unique to be hashed or compared.
		/// </summary>
		/// <param name="token">The path token to convert to a string.</param>
		/// <returns>A string representing the path.</returns>
		// Token: 0x06000236 RID: 566 RVA: 0x000085FF File Offset: 0x000067FF
		private string ToHashableString(PathSegmentToken token)
		{
			if (token.NextToken == null)
			{
				return token.Identifier;
			}
			return token.Identifier + "/" + this.ToHashableString(token.NextToken);
		}
	}
}
