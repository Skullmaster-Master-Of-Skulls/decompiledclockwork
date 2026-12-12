using System;
using System.Reflection;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Specifies when you can use a licensed object and provides a way of obtaining additional services needed to support licenses running within its domain.</summary>
	// Token: 0x0200057B RID: 1403
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class LicenseContext : IServiceProvider
	{
		/// <summary>When overridden in a derived class, gets a value that specifies when you can use a license.</summary>
		/// <returns>One of the <see cref="T:System.ComponentModel.LicenseUsageMode" /> values that specifies when you can use a license. The default is <see cref="F:System.ComponentModel.LicenseUsageMode.Runtime" />.</returns>
		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x060033DF RID: 13279 RVA: 0x000E3929 File Offset: 0x000E1B29
		public virtual LicenseUsageMode UsageMode
		{
			get
			{
				return LicenseUsageMode.Runtime;
			}
		}

		/// <summary>When overridden in a derived class, returns a saved license key for the specified type, from the specified resource assembly.</summary>
		/// <param name="type">A <see cref="T:System.Type" /> that represents the type of component.</param>
		/// <param name="resourceAssembly">An <see cref="T:System.Reflection.Assembly" /> with the license key.</param>
		/// <returns>The <see cref="P:System.ComponentModel.License.LicenseKey" /> for the specified type. This method returns <see langword="null" /> unless you override it.</returns>
		// Token: 0x060033E0 RID: 13280 RVA: 0x000E392C File Offset: 0x000E1B2C
		public virtual string GetSavedLicenseKey(Type type, Assembly resourceAssembly)
		{
			return null;
		}

		/// <summary>Gets the requested service, if it is available.</summary>
		/// <param name="type">The type of service to retrieve.</param>
		/// <returns>An instance of the service, or <see langword="null" /> if the service cannot be found.</returns>
		// Token: 0x060033E1 RID: 13281 RVA: 0x000E392F File Offset: 0x000E1B2F
		public virtual object GetService(Type type)
		{
			return null;
		}

		/// <summary>When overridden in a derived class, sets a license key for the specified type.</summary>
		/// <param name="type">A <see cref="T:System.Type" /> that represents the component associated with the license key.</param>
		/// <param name="key">The <see cref="P:System.ComponentModel.License.LicenseKey" /> to save for the type of component.</param>
		// Token: 0x060033E2 RID: 13282 RVA: 0x000E3932 File Offset: 0x000E1B32
		public virtual void SetSavedLicenseKey(Type type, string key)
		{
		}
	}
}
