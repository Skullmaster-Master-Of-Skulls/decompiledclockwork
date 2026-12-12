using System;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Color of each vertex to be used for Depth First Search
	/// </summary>
	// Token: 0x020000E8 RID: 232
	internal enum VertexColor
	{
		/// <summary>White color means un-visited</summary>
		// Token: 0x040004A7 RID: 1191
		White,
		/// <summary>Gray color means added to queue for DFS</summary>
		// Token: 0x040004A8 RID: 1192
		Gray,
		/// <summary>Black color means already visited hence reachable from root</summary>
		// Token: 0x040004A9 RID: 1193
		Black
	}
}
