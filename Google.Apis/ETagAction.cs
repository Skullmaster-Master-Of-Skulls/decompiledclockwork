using System;

namespace Google.Apis
{
	/// <summary>
	/// Defines the behaviour/header used for sending an etag along with a request.
	/// </summary>
	// Token: 0x02000002 RID: 2
	public enum ETagAction
	{
		/// <summary>
		/// The default etag behaviour will be determined by the type of the request.
		/// </summary>
		// Token: 0x04000002 RID: 2
		Default,
		/// <summary>
		/// The ETag won't be added to the header of the request.
		/// </summary>
		// Token: 0x04000003 RID: 3
		Ignore,
		/// <summary>
		/// The ETag will be added as an "If-Match" header.
		/// A request sent with an "If-Match" header will only succeed if both ETags are identical.
		/// </summary>
		// Token: 0x04000004 RID: 4
		IfMatch,
		/// <summary>
		/// The ETag will be added as an "If-None-Match" header.
		/// A request sent with an "If-Match" header will only succeed if both ETags are not identical.
		/// </summary>
		// Token: 0x04000005 RID: 5
		IfNoneMatch
	}
}
