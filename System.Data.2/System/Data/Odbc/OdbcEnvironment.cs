using System;
using System.Data.Common;
using System.Threading;

namespace System.Data.Odbc
{
	// Token: 0x02000299 RID: 665
	internal sealed class OdbcEnvironment
	{
		// Token: 0x060028C9 RID: 10441 RVA: 0x001107D8 File Offset: 0x0010FBD8
		private OdbcEnvironment()
		{
		}

		// Token: 0x060028CA RID: 10442 RVA: 0x001107EC File Offset: 0x0010FBEC
		internal static OdbcEnvironmentHandle GetGlobalEnvironmentHandle()
		{
			OdbcEnvironmentHandle odbcEnvironmentHandle = OdbcEnvironment._globalEnvironmentHandle as OdbcEnvironmentHandle;
			if (odbcEnvironmentHandle == null)
			{
				ADP.CheckVersionMDAC(true);
				object globalEnvironmentHandleLock = OdbcEnvironment._globalEnvironmentHandleLock;
				lock (globalEnvironmentHandleLock)
				{
					odbcEnvironmentHandle = OdbcEnvironment._globalEnvironmentHandle as OdbcEnvironmentHandle;
					if (odbcEnvironmentHandle == null)
					{
						odbcEnvironmentHandle = new OdbcEnvironmentHandle();
						OdbcEnvironment._globalEnvironmentHandle = odbcEnvironmentHandle;
					}
				}
			}
			return odbcEnvironmentHandle;
		}

		// Token: 0x060028CB RID: 10443 RVA: 0x00110860 File Offset: 0x0010FC60
		internal static void ReleaseObjectPool()
		{
			object obj = Interlocked.Exchange(ref OdbcEnvironment._globalEnvironmentHandle, null);
			if (obj != null)
			{
				(obj as OdbcEnvironmentHandle).Dispose();
			}
		}

		// Token: 0x04001A9F RID: 6815
		private static object _globalEnvironmentHandle;

		// Token: 0x04001AA0 RID: 6816
		private static object _globalEnvironmentHandleLock = new object();
	}
}
