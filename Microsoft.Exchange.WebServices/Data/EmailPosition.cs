using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the email position of an extracted entity.
	/// </summary>
	// Token: 0x020001EC RID: 492
	public enum EmailPosition
	{
		/// <summary>
		/// The position is in the latest reply.
		/// </summary>
		// Token: 0x04000D58 RID: 3416
		LatestReply,
		/// <summary>
		/// The position is not in the latest reply.
		/// </summary>
		// Token: 0x04000D59 RID: 3417
		Other,
		/// <summary>
		/// The position is in the subject.
		/// </summary>
		// Token: 0x04000D5A RID: 3418
		Subject,
		/// <summary>
		/// The position is in the signature.
		/// </summary>
		// Token: 0x04000D5B RID: 3419
		Signature
	}
}
