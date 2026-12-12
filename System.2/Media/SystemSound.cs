using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;

namespace System.Media
{
	/// <summary>Represents a system sound type.</summary>
	// Token: 0x020003A5 RID: 933
	[HostProtection(SecurityAction.LinkDemand, UI = true)]
	public class SystemSound
	{
		// Token: 0x060022CD RID: 8909 RVA: 0x000A5BC4 File Offset: 0x000A3DC4
		internal SystemSound(int soundType)
		{
			this.soundType = soundType;
		}

		/// <summary>Plays the system sound type.</summary>
		// Token: 0x060022CE RID: 8910 RVA: 0x000A5BD4 File Offset: 0x000A3DD4
		public void Play()
		{
			IntSecurity.UnmanagedCode.Assert();
			try
			{
				SystemSound.SafeNativeMethods.MessageBeep(this.soundType);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x04001F9C RID: 8092
		private int soundType;

		// Token: 0x020007E4 RID: 2020
		private class SafeNativeMethods
		{
			// Token: 0x060043B1 RID: 17329 RVA: 0x0011CCDD File Offset: 0x0011AEDD
			private SafeNativeMethods()
			{
			}

			// Token: 0x060043B2 RID: 17330
			[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			internal static extern bool MessageBeep(int type);
		}
	}
}
