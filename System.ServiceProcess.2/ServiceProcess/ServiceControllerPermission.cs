using System;
using System.Security.Permissions;

namespace System.ServiceProcess
{
	/// <summary>Allows control of code access security permissions for service controllers.</summary>
	// Token: 0x02000011 RID: 17
	[Serializable]
	public sealed class ServiceControllerPermission : ResourcePermissionBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ServiceProcess.ServiceControllerPermission" /> class.</summary>
		// Token: 0x06000089 RID: 137 RVA: 0x00004B4E File Offset: 0x00002D4E
		public ServiceControllerPermission()
		{
			this.SetNames();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ServiceProcess.ServiceControllerPermission" /> class with the specified access to resources.</summary>
		/// <param name="state">One of the <see cref="T:System.Security.Permissions.PermissionState" /> values.</param>
		/// <exception cref="T:System.ArgumentException">The <paramref name="state" /> parameter is not a valid value of <see cref="T:System.Security.Permissions.PermissionState" />.</exception>
		// Token: 0x0600008A RID: 138 RVA: 0x00004B5C File Offset: 0x00002D5C
		public ServiceControllerPermission(PermissionState state)
			: base(state)
		{
			this.SetNames();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ServiceProcess.ServiceControllerPermission" /> class with the specified permission access levels, the name of the computer on which the service resides, and the short name that identifies the service to the system.</summary>
		/// <param name="permissionAccess">One of the <see cref="T:System.ServiceProcess.ServiceControllerPermissionAccess" /> values.</param>
		/// <param name="machineName">The name of the computer on which the service resides.</param>
		/// <param name="serviceName">The short name that identifies the service to the system.</param>
		// Token: 0x0600008B RID: 139 RVA: 0x00004B6B File Offset: 0x00002D6B
		public ServiceControllerPermission(ServiceControllerPermissionAccess permissionAccess, string machineName, string serviceName)
		{
			this.SetNames();
			this.AddPermissionAccess(new ServiceControllerPermissionEntry(permissionAccess, machineName, serviceName));
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ServiceProcess.ServiceControllerPermission" /> class with the specified permission entries.</summary>
		/// <param name="permissionAccessEntries">An array of <see cref="T:System.ServiceProcess.ServiceControllerPermissionEntry" /> objects. The <see cref="P:System.ServiceProcess.ServiceControllerPermission.PermissionEntries" /> property is set to this value.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="permissionAccessEntries" /> is <see langword="null" />.</exception>
		// Token: 0x0600008C RID: 140 RVA: 0x00004B88 File Offset: 0x00002D88
		public ServiceControllerPermission(ServiceControllerPermissionEntry[] permissionAccessEntries)
		{
			if (permissionAccessEntries == null)
			{
				throw new ArgumentNullException("permissionAccessEntries");
			}
			this.SetNames();
			for (int i = 0; i < permissionAccessEntries.Length; i++)
			{
				this.AddPermissionAccess(permissionAccessEntries[i]);
			}
		}

		/// <summary>Gets the collection of permission entries for this permissions request.</summary>
		/// <returns>A <see cref="T:System.ServiceProcess.ServiceControllerPermissionEntryCollection" /> that contains the permission entries for this permissions request.</returns>
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00004BC6 File Offset: 0x00002DC6
		public ServiceControllerPermissionEntryCollection PermissionEntries
		{
			get
			{
				if (this.innerCollection == null)
				{
					this.innerCollection = new ServiceControllerPermissionEntryCollection(this, base.GetPermissionEntries());
				}
				return this.innerCollection;
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00004BE8 File Offset: 0x00002DE8
		internal void AddPermissionAccess(ServiceControllerPermissionEntry entry)
		{
			base.AddPermissionAccess(entry.GetBaseEntry());
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00004BF6 File Offset: 0x00002DF6
		internal new void Clear()
		{
			base.Clear();
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00004BFE File Offset: 0x00002DFE
		internal void RemovePermissionAccess(ServiceControllerPermissionEntry entry)
		{
			base.RemovePermissionAccess(entry.GetBaseEntry());
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00004C0C File Offset: 0x00002E0C
		private void SetNames()
		{
			base.PermissionAccessType = typeof(ServiceControllerPermissionAccess);
			base.TagNames = new string[] { "Machine", "Service" };
		}

		// Token: 0x04000181 RID: 385
		private ServiceControllerPermissionEntryCollection innerCollection;
	}
}
