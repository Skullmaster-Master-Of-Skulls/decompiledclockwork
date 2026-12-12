using System;
using System.ComponentModel;
using System.Globalization;
using System.Security;
using System.Security.Permissions;

namespace System.ServiceProcess
{
	/// <summary>Allows declarative service controller permission checks.</summary>
	// Token: 0x02000013 RID: 19
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Event, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public class ServiceControllerPermissionAttribute : CodeAccessSecurityAttribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ServiceProcess.ServiceControllerPermissionAttribute" /> class.</summary>
		/// <param name="action">One of the <see cref="T:System.Security.Permissions.SecurityAction" /> values.</param>
		// Token: 0x06000092 RID: 146 RVA: 0x00004C3A File Offset: 0x00002E3A
		public ServiceControllerPermissionAttribute(SecurityAction action)
			: base(action)
		{
			this.machineName = ".";
			this.serviceName = "*";
			this.permissionAccess = ServiceControllerPermissionAccess.Browse;
		}

		/// <summary>Gets or sets the name of the computer on which the service resides.</summary>
		/// <returns>The name of the computer that is running the service associated with the <see cref="T:System.ServiceProcess.ServiceController" />.</returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="P:System.ServiceProcess.ServiceControllerPermissionAttribute.MachineName" /> syntax is invalid.</exception>
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00004C60 File Offset: 0x00002E60
		// (set) Token: 0x06000094 RID: 148 RVA: 0x00004C68 File Offset: 0x00002E68
		public string MachineName
		{
			get
			{
				return this.machineName;
			}
			set
			{
				if (!SyntaxCheck.CheckMachineName(value))
				{
					throw new ArgumentException(Res.GetString("BadMachineName", new object[] { value }));
				}
				this.machineName = value;
			}
		}

		/// <summary>Gets or sets the access levels used in the permissions request.</summary>
		/// <returns>A bitwise combination of the <see cref="T:System.ServiceProcess.ServiceControllerPermissionAccess" /> values.</returns>
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00004C93 File Offset: 0x00002E93
		// (set) Token: 0x06000096 RID: 150 RVA: 0x00004C9B File Offset: 0x00002E9B
		public ServiceControllerPermissionAccess PermissionAccess
		{
			get
			{
				return this.permissionAccess;
			}
			set
			{
				this.permissionAccess = value;
			}
		}

		/// <summary>Gets or sets the short name that identifies the service to the system.</summary>
		/// <returns>The name of the service.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="P:System.ServiceProcess.ServiceControllerPermissionAttribute.ServiceName" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The syntax of the <see cref="P:System.ServiceProcess.ServiceControllerPermissionAttribute.ServiceName" /> property is invalid.</exception>
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00004CA4 File Offset: 0x00002EA4
		// (set) Token: 0x06000098 RID: 152 RVA: 0x00004CAC File Offset: 0x00002EAC
		public string ServiceName
		{
			get
			{
				return this.serviceName;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (!ServiceController.ValidServiceName(value))
				{
					throw new ArgumentException(Res.GetString("ServiceName", new object[]
					{
						value,
						80.ToString(CultureInfo.CurrentCulture)
					}));
				}
				this.serviceName = value;
			}
		}

		/// <summary>Creates the permission based on the requested access levels that are set through the <see cref="P:System.ServiceProcess.ServiceControllerPermissionAttribute.PermissionAccess" /> property on the attribute.</summary>
		/// <returns>An <see cref="T:System.Security.IPermission" /> that represents the created permission.</returns>
		// Token: 0x06000099 RID: 153 RVA: 0x00004D02 File Offset: 0x00002F02
		public override IPermission CreatePermission()
		{
			if (base.Unrestricted)
			{
				return new ServiceControllerPermission(PermissionState.Unrestricted);
			}
			return new ServiceControllerPermission(this.PermissionAccess, this.MachineName, this.ServiceName);
		}

		// Token: 0x04000186 RID: 390
		private string machineName;

		// Token: 0x04000187 RID: 391
		private string serviceName;

		// Token: 0x04000188 RID: 392
		private ServiceControllerPermissionAccess permissionAccess;
	}
}
