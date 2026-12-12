using System;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Lexical token representing a segment in a path.
	/// </summary>
	// Token: 0x02000095 RID: 149
	internal abstract class PathToken : QueryToken
	{
		/// <summary>
		/// The NextToken in the path(can either be the parent or the child depending on whether the tree has
		/// been normalized for expand or not.
		/// TODO: need to revisit this and the rest of the syntactic parser to make it ready for public consumption.
		/// </summary>
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000384 RID: 900
		// (set) Token: 0x06000385 RID: 901
		public abstract QueryToken NextToken { get; set; }

		/// <summary>
		/// The name of the property to access.
		/// </summary>
		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000386 RID: 902
		public abstract string Identifier { get; }
	}
}
