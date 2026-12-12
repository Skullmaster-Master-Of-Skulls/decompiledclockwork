using System;

namespace Microsoft.Owin.Security.DataProtection
{
	/// <summary>
	/// Used to provide the data protection services that are derived from the Data Protection API. It is the best choice of
	/// data protection when you application is not hosted by ASP.NET and all processes are running as the same domain identity. 
	/// </summary>
	// Token: 0x0200002F RID: 47
	public class DpapiDataProtectionProvider : IDataProtectionProvider
	{
		/// <summary>
		/// Initializes a new DpapiDataProtectionProvider with a random application
		/// name. This is only useful to protect data for the duration of the
		/// current application execution.
		/// </summary>
		// Token: 0x060000BE RID: 190 RVA: 0x00004430 File Offset: 0x00002630
		public DpapiDataProtectionProvider()
			: this(Guid.NewGuid().ToString())
		{
		}

		/// <summary>
		/// Initializes a new DpapiDataProtectionProvider which uses the given
		/// appName as part of the protection algorithm
		/// </summary>
		/// <param name="appName">A user provided value needed to round-trip secured
		/// data. The default value comes from the IAppBuilder.Properties["owin.AppName"] 
		/// when self-hosted.</param>
		// Token: 0x060000BF RID: 191 RVA: 0x00004456 File Offset: 0x00002656
		public DpapiDataProtectionProvider(string appName)
		{
			if (appName == null)
			{
				throw new ArgumentNullException("appName");
			}
			this._appName = appName;
		}

		/// <summary>
		/// Returns a new instance of IDataProtection for the provider.
		/// </summary>
		/// <param name="purposes">Additional entropy used to ensure protected data may only be unprotected for the correct purposes.</param>
		/// <returns>An instance of a data protection service</returns>
		// Token: 0x060000C0 RID: 192 RVA: 0x00004473 File Offset: 0x00002673
		public IDataProtector Create(params string[] purposes)
		{
			if (purposes == null)
			{
				throw new ArgumentNullException("purposes");
			}
			return new DpapiDataProtector(this._appName, purposes);
		}

		// Token: 0x0400004A RID: 74
		private readonly string _appName;
	}
}
