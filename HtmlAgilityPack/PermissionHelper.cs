using System;
using System.Net;
using System.Security;
using System.Security.Permissions;

namespace HtmlAgilityPack
{
	/// <summary>
	/// Wraps getting AppDomain permissions
	/// </summary>
	// Token: 0x02000016 RID: 22
	public class PermissionHelper : IPermissionHelper
	{
		/// <summary>
		/// Checks to see if Registry access is available to the caller
		/// </summary>
		/// <returns></returns>
		// Token: 0x060001CB RID: 459 RVA: 0x0000F83C File Offset: 0x0000DA3C
		public bool GetIsRegistryAvailable()
		{
			PermissionSet permissionSet = new PermissionSet(PermissionState.None);
			RegistryPermission registryPermission = new RegistryPermission(PermissionState.Unrestricted);
			permissionSet.AddPermission(registryPermission);
			return permissionSet.IsSubsetOf(AppDomain.CurrentDomain.PermissionSet);
		}

		/// <summary>
		/// Checks to see if DNS information is available to the caller
		/// </summary>
		/// <returns></returns>
		// Token: 0x060001CC RID: 460 RVA: 0x0000F870 File Offset: 0x0000DA70
		public bool GetIsDnsAvailable()
		{
			PermissionSet permissionSet = new PermissionSet(PermissionState.None);
			DnsPermission dnsPermission = new DnsPermission(PermissionState.Unrestricted);
			permissionSet.AddPermission(dnsPermission);
			return permissionSet.IsSubsetOf(AppDomain.CurrentDomain.PermissionSet);
		}
	}
}
