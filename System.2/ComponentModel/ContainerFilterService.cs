using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Provides a base class for the container filter service.</summary>
	// Token: 0x0200052E RID: 1326
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public abstract class ContainerFilterService
	{
		/// <summary>Filters the component collection.</summary>
		/// <param name="components">The component collection to filter.</param>
		/// <returns>A <see cref="T:System.ComponentModel.ComponentCollection" /> that represents a modified collection.</returns>
		// Token: 0x0600321B RID: 12827 RVA: 0x000E0AB8 File Offset: 0x000DECB8
		public virtual ComponentCollection FilterComponents(ComponentCollection components)
		{
			return components;
		}
	}
}
