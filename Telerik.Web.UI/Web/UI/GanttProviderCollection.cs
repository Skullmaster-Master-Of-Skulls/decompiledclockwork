using System;
using System.Configuration.Provider;

namespace Telerik.Web.UI
{
	/// <summary>
	/// This class defines the Gantt provider collection that implements ProviderCollection.
	/// </summary>
	// Token: 0x020002F1 RID: 753
	public class GanttProviderCollection : ProviderCollection
	{
		// Token: 0x170008B1 RID: 2225
		public GanttProviderBase this[string name]
		{
			get
			{
				return (GanttProviderBase)base[name];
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
		// Token: 0x060019EC RID: 6636 RVA: 0x00054DDC File Offset: 0x00052FDC
		public override void Add(ProviderBase provider)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			if (!(provider is GanttProviderBase))
			{
				throw new ArgumentException("Invalid provider type", "provider");
			}
			base.Add(provider);
		}
	}
}
