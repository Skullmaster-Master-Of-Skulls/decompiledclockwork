using System;

namespace System.ComponentModel.Design
{
	/// <summary>Provides an interface for adding and removing extender providers at design time.</summary>
	// Token: 0x020005ED RID: 1517
	public interface IExtenderProviderService
	{
		/// <summary>Adds the specified extender provider.</summary>
		/// <param name="provider">The extender provider to add.</param>
		// Token: 0x06003811 RID: 14353
		void AddExtenderProvider(IExtenderProvider provider);

		/// <summary>Removes the specified extender provider.</summary>
		/// <param name="provider">The extender provider to remove.</param>
		// Token: 0x06003812 RID: 14354
		void RemoveExtenderProvider(IExtenderProvider provider);
	}
}
