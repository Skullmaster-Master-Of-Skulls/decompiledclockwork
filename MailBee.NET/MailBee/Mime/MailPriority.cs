using System;

namespace MailBee.Mime
{
	/// <summary>
	/// Defines the available values for <see cref="P:MailBee.Mime.MailMessage.Priority">MailMessage.Priority</see> property.
	/// </summary>
	// Token: 0x0200053D RID: 1341
	public enum MailPriority
	{
		/// <summary>
		/// The priority is not set.
		/// </summary>
		// Token: 0x04001E63 RID: 7779
		None,
		/// <summary>
		/// The highest priority.
		/// </summary>
		// Token: 0x04001E64 RID: 7780
		Highest,
		/// <summary>
		/// High priority.
		/// </summary>
		// Token: 0x04001E65 RID: 7781
		High,
		/// <summary>
		/// Normal priority.
		/// </summary>
		// Token: 0x04001E66 RID: 7782
		Normal,
		/// <summary>
		/// Low priority.
		/// </summary>
		// Token: 0x04001E67 RID: 7783
		Low,
		/// <summary>
		/// The lowest priority.
		/// </summary>
		// Token: 0x04001E68 RID: 7784
		Lowest
	}
}
