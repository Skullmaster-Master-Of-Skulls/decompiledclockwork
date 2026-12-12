using System;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Diagnostics
{
	/// <summary>Defines the smallest unit of a code access security permission that is set for an <see cref="T:System.Diagnostics.EventLog" />.</summary>
	// Token: 0x020004D1 RID: 1233
	[Serializable]
	public class EventLogPermissionEntry
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.EventLogPermissionEntry" /> class.</summary>
		/// <param name="permissionAccess">A bitwise combination of the <see cref="T:System.Diagnostics.EventLogPermissionAccess" /> values. The <see cref="P:System.Diagnostics.EventLogPermissionEntry.PermissionAccess" /> property is set to this value.</param>
		/// <param name="machineName">The name of the computer on which to read or write events. The <see cref="P:System.Diagnostics.EventLogPermissionEntry.MachineName" /> property is set to this value.</param>
		/// <exception cref="T:System.ArgumentException">The computer name is invalid.</exception>
		// Token: 0x06002E69 RID: 11881 RVA: 0x000D1670 File Offset: 0x000CF870
		public EventLogPermissionEntry(EventLogPermissionAccess permissionAccess, string machineName)
		{
			if (!SyntaxCheck.CheckMachineName(machineName))
			{
				throw new ArgumentException(SR.GetString("InvalidParameter", new object[] { "MachineName", machineName }));
			}
			this.permissionAccess = permissionAccess;
			this.machineName = machineName;
		}

		// Token: 0x06002E6A RID: 11882 RVA: 0x000D16B0 File Offset: 0x000CF8B0
		internal EventLogPermissionEntry(ResourcePermissionBaseEntry baseEntry)
		{
			this.permissionAccess = (EventLogPermissionAccess)baseEntry.PermissionAccess;
			this.machineName = baseEntry.PermissionAccessPath[0];
		}

		/// <summary>Gets the name of the computer on which to read or write events.</summary>
		/// <returns>The name of the computer on which to read or write events.</returns>
		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x06002E6B RID: 11883 RVA: 0x000D16D2 File Offset: 0x000CF8D2
		public string MachineName
		{
			get
			{
				return this.machineName;
			}
		}

		/// <summary>Gets the permission access levels used in the permissions request.</summary>
		/// <returns>A bitwise combination of the <see cref="T:System.Diagnostics.EventLogPermissionAccess" /> values.</returns>
		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x06002E6C RID: 11884 RVA: 0x000D16DA File Offset: 0x000CF8DA
		public EventLogPermissionAccess PermissionAccess
		{
			get
			{
				return this.permissionAccess;
			}
		}

		// Token: 0x06002E6D RID: 11885 RVA: 0x000D16E4 File Offset: 0x000CF8E4
		internal ResourcePermissionBaseEntry GetBaseEntry()
		{
			return new ResourcePermissionBaseEntry((int)this.PermissionAccess, new string[] { this.MachineName });
		}

		// Token: 0x04002761 RID: 10081
		private string machineName;

		// Token: 0x04002762 RID: 10082
		private EventLogPermissionAccess permissionAccess;
	}
}
