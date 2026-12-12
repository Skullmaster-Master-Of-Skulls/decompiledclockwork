using System;

namespace Spire.Pdf
{
	/// <summary>
	/// Enumeration of transition directions.
	/// </summary>
	// Token: 0x02000DDD RID: 3549
	public enum PdfTransitionDirection
	{
		/// <summary>
		/// Left to Right direction.
		/// </summary>
		// Token: 0x04005395 RID: 21397
		LeftToRight,
		/// <summary>
		/// Bottom to Top direction.
		/// </summary>
		// Token: 0x04005396 RID: 21398
		BottomToTop = 90,
		/// <summary>
		/// Right to Left direction.
		/// </summary>
		// Token: 0x04005397 RID: 21399
		RightToLeft = 180,
		/// <summary>
		/// Top to Bottom direction.
		/// </summary>
		// Token: 0x04005398 RID: 21400
		TopToBottom = 270,
		/// <summary>
		/// TopLeft to BottomRight direction.
		/// </summary>
		// Token: 0x04005399 RID: 21401
		TopLeftToBottomRight = 315
	}
}
