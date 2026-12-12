using System;
using System.Collections;
using System.Reflection;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	/// <summary>Represents a design-time license context that can support a license provider at design time.</summary>
	// Token: 0x020005D8 RID: 1496
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class DesigntimeLicenseContext : LicenseContext
	{
		/// <summary>Gets the license usage mode.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.LicenseUsageMode" /> indicating the licensing mode for the context.</returns>
		// Token: 0x17000D5D RID: 3421
		// (get) Token: 0x0600379A RID: 14234 RVA: 0x000EFF72 File Offset: 0x000EE172
		public override LicenseUsageMode UsageMode
		{
			get
			{
				return LicenseUsageMode.Designtime;
			}
		}

		/// <summary>Gets a saved license key.</summary>
		/// <param name="type">The type of the license key.</param>
		/// <param name="resourceAssembly">The assembly to get the key from.</param>
		/// <returns>The saved license key that matches the specified type.</returns>
		// Token: 0x0600379B RID: 14235 RVA: 0x000EFF75 File Offset: 0x000EE175
		public override string GetSavedLicenseKey(Type type, Assembly resourceAssembly)
		{
			return null;
		}

		/// <summary>Sets a saved license key.</summary>
		/// <param name="type">The type of the license key.</param>
		/// <param name="key">The license key.</param>
		// Token: 0x0600379C RID: 14236 RVA: 0x000EFF78 File Offset: 0x000EE178
		public override void SetSavedLicenseKey(Type type, string key)
		{
			this.savedLicenseKeys[type.AssemblyQualifiedName] = key;
		}

		// Token: 0x04002AE0 RID: 10976
		internal Hashtable savedLicenseKeys = new Hashtable();
	}
}
