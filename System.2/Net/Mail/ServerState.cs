using System;

namespace System.Net.Mail
{
	// Token: 0x0200025D RID: 605
	internal enum ServerState
	{
		// Token: 0x04001761 RID: 5985
		Starting = 1,
		// Token: 0x04001762 RID: 5986
		Started,
		// Token: 0x04001763 RID: 5987
		Stopping,
		// Token: 0x04001764 RID: 5988
		Stopped,
		// Token: 0x04001765 RID: 5989
		Pausing,
		// Token: 0x04001766 RID: 5990
		Paused,
		// Token: 0x04001767 RID: 5991
		Continuing
	}
}
