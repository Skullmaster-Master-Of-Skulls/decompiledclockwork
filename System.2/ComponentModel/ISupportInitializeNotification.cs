using System;

namespace System.ComponentModel
{
	/// <summary>Allows coordination of initialization for a component and its dependent properties.</summary>
	// Token: 0x02000576 RID: 1398
	public interface ISupportInitializeNotification : ISupportInitialize
	{
		/// <summary>Gets a value indicating whether the component is initialized.</summary>
		/// <returns>
		///   <see langword="true" /> to indicate the component has completed initialization; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000CAA RID: 3242
		// (get) Token: 0x060033CE RID: 13262
		bool IsInitialized { get; }

		/// <summary>Occurs when initialization of the component is completed.</summary>
		// Token: 0x14000050 RID: 80
		// (add) Token: 0x060033CF RID: 13263
		// (remove) Token: 0x060033D0 RID: 13264
		event EventHandler Initialized;
	}
}
