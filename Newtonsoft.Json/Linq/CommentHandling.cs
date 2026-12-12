using System;

namespace Newtonsoft.Json.Linq
{
	/// <summary>
	/// Specifies how JSON comments are handled when loading JSON.
	/// </summary>
	// Token: 0x020000AA RID: 170
	public enum CommentHandling
	{
		/// <summary>
		/// Ignore comments.
		/// </summary>
		// Token: 0x04000347 RID: 839
		Ignore,
		/// <summary>
		/// Load comments as a <see cref="T:Newtonsoft.Json.Linq.JValue" /> with type <see cref="F:Newtonsoft.Json.Linq.JTokenType.Comment" />.
		/// </summary>
		// Token: 0x04000348 RID: 840
		Load
	}
}
