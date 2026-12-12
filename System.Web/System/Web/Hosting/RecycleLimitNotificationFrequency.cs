using System;

namespace System.Web.Hosting
{
	/// <summary>Indicates how frequently the memory monitor perceives we are asking listeners to react to the approaching memory threshold.</summary>
	// Token: 0x02000784 RID: 1924
	public enum RecycleLimitNotificationFrequency
	{
		/// <summary>High frequency of reaction to approaching memory threshold.</summary>
		// Token: 0x0400308E RID: 12430
		High,
		/// <summary>Medium frequency of reaction to approaching memory threshold.</summary>
		// Token: 0x0400308F RID: 12431
		Medium,
		/// <summary>Low frequency of reaction to approaching memory threshold.</summary>
		// Token: 0x04003090 RID: 12432
		Low
	}
}
