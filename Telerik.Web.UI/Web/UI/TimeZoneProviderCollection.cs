using System;
using System.Configuration.Provider;

namespace Telerik.Web.UI
{
	/// <summary>
	/// THis Class defines the TimeZoneProvider collection.
	/// </summary>
	// Token: 0x02000E70 RID: 3696
	public class TimeZoneProviderCollection : ProviderCollection
	{
		// Token: 0x17002C53 RID: 11347
		public TimeZoneProviderBase this[string name]
		{
			get
			{
				return (TimeZoneProviderBase)base[name];
			}
		}

		/// <summary>
		/// Adds a provider to the collection.
		/// </summary>
		/// <param name="provider">The provider to be added.</param>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.
		/// </exception>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="provider" /> is null.</exception>
		/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Configuration.Provider.ProviderBase.Name" />
		/// of <paramref name="provider" /> is null.- or -The length of the <see cref="P:System.Configuration.Provider.ProviderBase.Name" />
		/// of <paramref name="provider" /> is less than 1.</exception>
		/// <PermissionSet>
		/// <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x06008C32 RID: 35890 RVA: 0x001FD16F File Offset: 0x001FB36F
		public override void Add(ProviderBase provider)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			if (!(provider is TimeZoneProviderBase))
			{
				throw new ArgumentException("Invalid provider type", "provider");
			}
			base.Add(provider);
		}
	}
}
