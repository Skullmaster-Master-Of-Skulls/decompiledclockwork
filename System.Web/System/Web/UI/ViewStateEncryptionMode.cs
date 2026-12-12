using System;

namespace System.Web.UI
{
	/// <summary>Specifies whether view-state information is encrypted.</summary>
	// Token: 0x02000329 RID: 809
	public enum ViewStateEncryptionMode
	{
		/// <summary>The view-state information is encrypted if a control requests encryption by calling the <see cref="M:System.Web.UI.Page.RegisterRequiresViewStateEncryption" /> method. This is the default.</summary>
		// Token: 0x04001D8E RID: 7566
		Auto,
		/// <summary>The view-state information is always encrypted.</summary>
		// Token: 0x04001D8F RID: 7567
		Always,
		/// <summary>The view-state information is never encrypted, even if a control requests it.</summary>
		// Token: 0x04001D90 RID: 7568
		Never
	}
}
