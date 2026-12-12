using System;

namespace Google.Apis.Util
{
	/// <summary>Describe the type of this parameter (Path, Query or UserDefinedQueries).</summary>
	// Token: 0x0200000B RID: 11
	public enum RequestParameterType
	{
		/// <summary>A path parameter which is inserted into the path portion of the request URI.</summary>
		// Token: 0x0400000E RID: 14
		Path,
		/// <summary>A query parameter which is inserted into the query portion of the request URI.</summary>
		// Token: 0x0400000F RID: 15
		Query,
		/// <summary>
		/// A group of user-defined parameters that will be added in to the query portion of the request URI. If this
		/// type is being used, the name of the RequestParameterAttirbute is meaningless.
		/// </summary>
		// Token: 0x04000010 RID: 16
		UserDefinedQueries
	}
}
