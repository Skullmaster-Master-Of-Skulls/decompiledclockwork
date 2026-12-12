using System;
using System.Configuration.Provider;

namespace Telerik.Web.UI
{
	/// <summary>
	/// This class defines the Spreadsheet provider collection that implements ProviderCollection.
	/// </summary>
	// Token: 0x02000898 RID: 2200
	public class SpreadsheetProviderCollection : ProviderCollection
	{
		// Token: 0x17001AD0 RID: 6864
		public SpreadsheetProviderBase this[string name]
		{
			get
			{
				return (SpreadsheetProviderBase)base[name];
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
		// Token: 0x060051D6 RID: 20950 RVA: 0x000FF32C File Offset: 0x000FD52C
		public override void Add(ProviderBase provider)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			if (!(provider is SpreadsheetProviderBase))
			{
				throw new ArgumentException("Invalid provider type", "provider");
			}
			base.Add(provider);
		}
	}
}
