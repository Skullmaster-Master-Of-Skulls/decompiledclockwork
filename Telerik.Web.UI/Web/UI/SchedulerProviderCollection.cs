using System;
using System.Configuration.Provider;

namespace Telerik.Web.UI
{
	/// <summary>
	/// This Class defines the SchedulerProvider Collection that implements ProviderCollection.
	/// </summary>
	// Token: 0x020012DD RID: 4829
	public class SchedulerProviderCollection : ProviderCollection
	{
		// Token: 0x1700417F RID: 16767
		public SchedulerProviderBase this[string name]
		{
			get
			{
				return (SchedulerProviderBase)base[name];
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
		// Token: 0x0600CAC1 RID: 51905 RVA: 0x002D4588 File Offset: 0x002D2788
		public override void Add(ProviderBase provider)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			if (!(provider is SchedulerProviderBase))
			{
				throw new ArgumentException("Invalid provider type", "provider");
			}
			base.Add(provider);
		}
	}
}
