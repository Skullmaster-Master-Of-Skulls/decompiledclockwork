using System;
using System.Collections.Specialized;

namespace System.Configuration.Provider
{
	/// <summary>Provides a base implementation for the extensible provider model.</summary>
	// Token: 0x020000C1 RID: 193
	public abstract class ProviderBase
	{
		/// <summary>Gets the friendly name used to refer to the provider during configuration.</summary>
		/// <returns>The friendly name used to refer to the provider during configuration.</returns>
		// Token: 0x1700023A RID: 570
		// (get) Token: 0x060007B0 RID: 1968 RVA: 0x0002068E File Offset: 0x0001E88E
		public virtual string Name
		{
			get
			{
				return this._name;
			}
		}

		/// <summary>Gets a brief, friendly description suitable for display in administrative tools or other user interfaces (UIs).</summary>
		/// <returns>A brief, friendly description suitable for display in administrative tools or other UIs.</returns>
		// Token: 0x1700023B RID: 571
		// (get) Token: 0x060007B1 RID: 1969 RVA: 0x00020696 File Offset: 0x0001E896
		public virtual string Description
		{
			get
			{
				if (!string.IsNullOrEmpty(this._Description))
				{
					return this._Description;
				}
				return this.Name;
			}
		}

		/// <summary>Initializes the configuration builder.</summary>
		/// <param name="name">The friendly name of the provider.</param>
		/// <param name="config">A collection of the name/value pairs representing the provider-specific attributes specified in the configuration for this provider.</param>
		/// <exception cref="T:System.ArgumentNullException">The name of the provider is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The name of the provider has a length of zero.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt is made to call <see cref="M:System.Configuration.Provider.ProviderBase.Initialize(System.String,System.Collections.Specialized.NameValueCollection)" /> on a provider after the provider has already been initialized.</exception>
		// Token: 0x060007B2 RID: 1970 RVA: 0x000206B4 File Offset: 0x0001E8B4
		public virtual void Initialize(string name, NameValueCollection config)
		{
			lock (this)
			{
				if (this._Initialized)
				{
					throw new InvalidOperationException(SR.GetString("Provider_Already_Initialized"));
				}
				this._Initialized = true;
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				throw new ArgumentException(SR.GetString("Config_provider_name_null_or_empty"), "name");
			}
			this._name = name;
			if (config != null)
			{
				this._Description = config["description"];
				config.Remove("description");
			}
		}

		// Token: 0x04000463 RID: 1123
		private string _name;

		// Token: 0x04000464 RID: 1124
		private string _Description;

		// Token: 0x04000465 RID: 1125
		private bool _Initialized;
	}
}
