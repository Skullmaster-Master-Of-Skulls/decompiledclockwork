using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Internal.ConfigFile;
using System.Data.Entity.Utilities;
using System.Linq;

namespace System.Data.Entity.Infrastructure.Design
{
	/// <summary>
	/// Provides utility methods for reading from an App.config or Web.config file.
	/// </summary>
	// Token: 0x02000147 RID: 327
	public class AppConfigReader
	{
		/// <summary>
		/// Initializes a new instance of <see cref="T:System.Data.Entity.Infrastructure.Design.AppConfigReader" />.
		/// </summary>
		/// <param name="configuration">The configuration to read from.</param>
		// Token: 0x06000ABF RID: 2751 RVA: 0x00036DE4 File Offset: 0x00034FE4
		public AppConfigReader(Configuration configuration)
		{
			Check.NotNull<Configuration>(configuration, "configuration");
			this._configuration = configuration;
		}

		/// <summary>
		/// Gets the specified provider services from the configuration.
		/// </summary>
		/// <param name="invariantName">The invariant name of the provider services.</param>
		/// <returns>The provider services type name, or null if not found.</returns>
		// Token: 0x06000AC0 RID: 2752 RVA: 0x00036E24 File Offset: 0x00035024
		public string GetProviderServices(string invariantName)
		{
			IEnumerable<ProviderElement> enumerable = ((EntityFrameworkSection)this._configuration.GetSection("entityFramework")).Providers.Cast<ProviderElement>();
			return (from p in enumerable
				where p.InvariantName == invariantName
				select p.ProviderTypeName).FirstOrDefault<string>();
		}

		// Token: 0x040002E2 RID: 738
		private readonly Configuration _configuration;
	}
}
