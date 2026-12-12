using System;
using System.Collections.Generic;
using Microsoft.Data.OData.Query.SemanticAst;

namespace Microsoft.Data.OData.Query
{
	/// <summary>Translates from an IPathSegment into an ODataPath</summary>
	// Token: 0x0200004D RID: 77
	internal static class ODataPathFactory
	{
		/// <summary>
		/// Binds a collection of <paramref name="segments" /> to metadata, creating a semantic ODataPath object.
		/// </summary>
		/// <param name="segments">Collection of path segments.</param>
		/// <param name="configuration">The configuration to use when binding the path.</param>
		/// <returns>A semantic <see cref="T:Microsoft.Data.OData.Query.SemanticAst.ODataPath" /> object to describe the path.</returns>
		// Token: 0x060001FD RID: 509 RVA: 0x00007D38 File Offset: 0x00005F38
		internal static ODataPath BindPath(ICollection<string> segments, ODataUriParserConfiguration configuration)
		{
			ODataPathParser odataPathParser = new ODataPathParser(configuration);
			IList<ODataPathSegment> list = odataPathParser.ParsePath(segments);
			return new ODataPath(list);
		}
	}
}
