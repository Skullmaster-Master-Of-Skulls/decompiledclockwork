using System;
using System.Security;
using System.Security.Permissions;

namespace System.Configuration
{
	/// <summary>Creates a <see cref="T:System.Configuration.ConfigurationPermission" /> object that either grants or denies the marked target permission to access sections of configuration files.</summary>
	// Token: 0x02000030 RID: 48
	[AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public sealed class ConfigurationPermissionAttribute : CodeAccessSecurityAttribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationPermissionAttribute" /> class.</summary>
		/// <param name="action">The security action represented by an enumeration member of <see cref="T:System.Security.Permissions.SecurityAction" />. Determines the permission state of the attribute.</param>
		// Token: 0x06000244 RID: 580 RVA: 0x00010822 File Offset: 0x0000EA22
		public ConfigurationPermissionAttribute(SecurityAction action)
			: base(action)
		{
		}

		/// <summary>Creates and returns an object that implements the <see cref="T:System.Security.IPermission" /> interface.</summary>
		/// <returns>An object that implements <see cref="T:System.Security.IPermission" />.</returns>
		// Token: 0x06000245 RID: 581 RVA: 0x0001082C File Offset: 0x0000EA2C
		public override IPermission CreatePermission()
		{
			PermissionState permissionState = (base.Unrestricted ? PermissionState.Unrestricted : PermissionState.None);
			return new ConfigurationPermission(permissionState);
		}
	}
}
