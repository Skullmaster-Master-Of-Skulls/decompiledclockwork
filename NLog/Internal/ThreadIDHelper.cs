using System;

namespace NLog.Internal
{
	/// <summary>
	/// Returns details about current process and thread in a portable manner.
	/// </summary>
	// Token: 0x020000A7 RID: 167
	internal abstract class ThreadIDHelper
	{
		/// <summary>
		/// Initializes static members of the ThreadIDHelper class.
		/// </summary>
		// Token: 0x0600053A RID: 1338 RVA: 0x0000B8A1 File Offset: 0x00009AA1
		static ThreadIDHelper()
		{
			if (PlatformDetector.IsWin32)
			{
				ThreadIDHelper.Instance = new Win32ThreadIDHelper();
				return;
			}
			ThreadIDHelper.Instance = new PortableThreadIDHelper();
		}

		/// <summary>
		/// Gets the singleton instance of PortableThreadIDHelper or
		/// Win32ThreadIDHelper depending on runtime environment.
		/// </summary>
		/// <value>The instance.</value>
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x0000B8BF File Offset: 0x00009ABF
		// (set) Token: 0x0600053C RID: 1340 RVA: 0x0000B8C6 File Offset: 0x00009AC6
		public static ThreadIDHelper Instance { get; private set; }

		/// <summary>
		/// Gets current process ID.
		/// </summary>
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600053D RID: 1341
		public abstract int CurrentProcessID { get; }

		/// <summary>
		/// Gets current process name.
		/// </summary>
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600053E RID: 1342
		public abstract string CurrentProcessName { get; }

		/// <summary>
		/// Gets current process name (excluding filename extension, if any).
		/// </summary>
		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600053F RID: 1343
		public abstract string CurrentProcessBaseName { get; }
	}
}
