using System;

namespace System.ServiceProcess
{
	/// <summary>Specifies the reason for a Terminal Services session change notice.</summary>
	// Token: 0x0200001C RID: 28
	public enum SessionChangeReason
	{
		/// <summary>A console session has connected.</summary>
		// Token: 0x040001B5 RID: 437
		ConsoleConnect = 1,
		/// <summary>A console session has disconnected.</summary>
		// Token: 0x040001B6 RID: 438
		ConsoleDisconnect,
		/// <summary>A remote session has connected.</summary>
		// Token: 0x040001B7 RID: 439
		RemoteConnect,
		/// <summary>A remote session has disconnected.</summary>
		// Token: 0x040001B8 RID: 440
		RemoteDisconnect,
		/// <summary>A user has logged on to a session.</summary>
		// Token: 0x040001B9 RID: 441
		SessionLogon,
		/// <summary>A user has logged off from a session.</summary>
		// Token: 0x040001BA RID: 442
		SessionLogoff,
		/// <summary>A session has been locked.</summary>
		// Token: 0x040001BB RID: 443
		SessionLock,
		/// <summary>A session has been unlocked.</summary>
		// Token: 0x040001BC RID: 444
		SessionUnlock,
		/// <summary>The remote control status of a session has changed.</summary>
		// Token: 0x040001BD RID: 445
		SessionRemoteControl
	}
}
