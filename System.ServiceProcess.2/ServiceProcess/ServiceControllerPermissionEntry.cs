using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;

namespace System.ServiceProcess
{
	/// <summary>Defines the smallest unit of a code access security permission that is set for a <see cref="T:System.ServiceProcess.ServiceController" />.</summary>
	// Token: 0x02000014 RID: 20
	[Serializable]
	public class ServiceControllerPermissionEntry
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ServiceProcess.ServiceControllerPermissionEntry" /> class.</summary>
		// Token: 0x0600009A RID: 154 RVA: 0x00004D2A File Offset: 0x00002F2A
		public ServiceControllerPermissionEntry()
		{
			this.machineName = ".";
			this.serviceName = "*";
			this.permissionAccess = ServiceControllerPermissionAccess.Browse;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ServiceProcess.ServiceControllerPermissionEntry" /> class with the specified permission access levels, the name of the computer, and a short name that identifies the service.</summary>
		/// <param name="permissionAccess">One of the <see cref="T:System.ServiceProcess.ServiceControllerPermissionAccess" /> values.</param>
		/// <param name="machineName">The name of the computer on which the service resides.</param>
		/// <param name="serviceName">The short name that identifies the service to the system.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="serviceName" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="machineName" /> is not valid.  
		/// -or-  
		/// <paramref name="serviceName" /> is not valid.</exception>
		// Token: 0x0600009B RID: 155 RVA: 0x00004D50 File Offset: 0x00002F50
		public ServiceControllerPermissionEntry(ServiceControllerPermissionAccess permissionAccess, string machineName, string serviceName)
		{
			if (serviceName == null)
			{
				throw new ArgumentNullException("serviceName");
			}
			if (!ServiceController.ValidServiceName(serviceName))
			{
				throw new ArgumentException(Res.GetString("ServiceName", new object[]
				{
					serviceName,
					80.ToString(CultureInfo.CurrentCulture)
				}));
			}
			if (!SyntaxCheck.CheckMachineName(machineName))
			{
				throw new ArgumentException(Res.GetString("BadMachineName", new object[] { machineName }));
			}
			this.permissionAccess = permissionAccess;
			this.machineName = machineName;
			this.serviceName = serviceName;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00004DDC File Offset: 0x00002FDC
		internal ServiceControllerPermissionEntry(ResourcePermissionBaseEntry baseEntry)
		{
			this.permissionAccess = (ServiceControllerPermissionAccess)baseEntry.PermissionAccess;
			this.machineName = baseEntry.PermissionAccessPath[0];
			this.serviceName = baseEntry.PermissionAccessPath[1];
		}

		/// <summary>Gets the name of the computer on which the service resides.</summary>
		/// <returns>The name of the computer that is running the service associated with the <see cref="T:System.ServiceProcess.ServiceController" />.</returns>
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00004E0C File Offset: 0x0000300C
		public string MachineName
		{
			get
			{
				return this.machineName;
			}
		}

		/// <summary>Gets the access levels used in the permissions request.</summary>
		/// <returns>A bitwise combination of the <see cref="T:System.ServiceProcess.ServiceControllerPermissionAccess" /> values.</returns>
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00004E14 File Offset: 0x00003014
		public ServiceControllerPermissionAccess PermissionAccess
		{
			get
			{
				return this.permissionAccess;
			}
		}

		/// <summary>Gets the short name that identifies the service to the system.</summary>
		/// <returns>The name of the service.</returns>
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00004E1C File Offset: 0x0000301C
		public string ServiceName
		{
			get
			{
				return this.serviceName;
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004E24 File Offset: 0x00003024
		internal ResourcePermissionBaseEntry GetBaseEntry()
		{
			return new ResourcePermissionBaseEntry((int)this.PermissionAccess, new string[] { this.MachineName, this.ServiceName });
		}

		// Token: 0x04000189 RID: 393
		private string machineName;

		// Token: 0x0400018A RID: 394
		private string serviceName;

		// Token: 0x0400018B RID: 395
		private ServiceControllerPermissionAccess permissionAccess;
	}
}
