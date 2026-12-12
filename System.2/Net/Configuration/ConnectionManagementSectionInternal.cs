using System;
using System.Collections;
using System.Configuration;
using System.Threading;

namespace System.Net.Configuration
{
	// Token: 0x0200032E RID: 814
	internal sealed class ConnectionManagementSectionInternal
	{
		// Token: 0x06001D1C RID: 7452 RVA: 0x0008AAF0 File Offset: 0x00088CF0
		internal ConnectionManagementSectionInternal(ConnectionManagementSection section)
		{
			if (section.ConnectionManagement.Count > 0)
			{
				this.connectionManagement = new Hashtable(section.ConnectionManagement.Count);
				foreach (object obj in section.ConnectionManagement)
				{
					ConnectionManagementElement connectionManagementElement = (ConnectionManagementElement)obj;
					this.connectionManagement[connectionManagementElement.Address] = connectionManagementElement.MaxConnection;
				}
			}
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06001D1D RID: 7453 RVA: 0x0008AB88 File Offset: 0x00088D88
		internal Hashtable ConnectionManagement
		{
			get
			{
				Hashtable hashtable = this.connectionManagement;
				if (hashtable == null)
				{
					hashtable = new Hashtable();
				}
				return hashtable;
			}
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x06001D1E RID: 7454 RVA: 0x0008ABA8 File Offset: 0x00088DA8
		internal static object ClassSyncObject
		{
			get
			{
				if (ConnectionManagementSectionInternal.classSyncObject == null)
				{
					object obj = new object();
					Interlocked.CompareExchange(ref ConnectionManagementSectionInternal.classSyncObject, obj, null);
				}
				return ConnectionManagementSectionInternal.classSyncObject;
			}
		}

		// Token: 0x06001D1F RID: 7455 RVA: 0x0008ABD4 File Offset: 0x00088DD4
		internal static ConnectionManagementSectionInternal GetSection()
		{
			object obj = ConnectionManagementSectionInternal.ClassSyncObject;
			ConnectionManagementSectionInternal connectionManagementSectionInternal;
			lock (obj)
			{
				ConnectionManagementSection connectionManagementSection = PrivilegedConfigurationManager.GetSection(ConfigurationStrings.ConnectionManagementSectionPath) as ConnectionManagementSection;
				if (connectionManagementSection == null)
				{
					connectionManagementSectionInternal = null;
				}
				else
				{
					connectionManagementSectionInternal = new ConnectionManagementSectionInternal(connectionManagementSection);
				}
			}
			return connectionManagementSectionInternal;
		}

		// Token: 0x04001C0F RID: 7183
		private Hashtable connectionManagement;

		// Token: 0x04001C10 RID: 7184
		private static object classSyncObject;
	}
}
