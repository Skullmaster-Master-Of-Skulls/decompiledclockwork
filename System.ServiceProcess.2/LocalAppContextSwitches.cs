using System;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x02000009 RID: 9
	internal static class LocalAppContextSwitches
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002259 File Offset: 0x00000459
		public static bool DontThrowExceptionsOnStart
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.System.ServiceProcess.DontThrowExceptionsOnStart", ref LocalAppContextSwitches._dontThrowExceptionsOnStart);
			}
		}

		// Token: 0x040000A1 RID: 161
		internal const string DontThrowExceptionsOnStartName = "Switch.System.ServiceProcess.DontThrowExceptionsOnStart";

		// Token: 0x040000A2 RID: 162
		private static int _dontThrowExceptionsOnStart;
	}
}
