using System;

namespace Telerik.Web.UI.PivotGrid.Core.Fields
{
	/// <summary>
	/// An <see cref="T:Telerik.Web.UI.PivotGrid.Core.Fields.IFieldDescriptionProvider" /> state.
	/// </summary>
	// Token: 0x02000CB6 RID: 3254
	public enum FieldDescriptionProviderState
	{
		/// <summary>
		/// The provider's initialization is pending.
		/// </summary>
		// Token: 0x04002150 RID: 8528
		Uninitialized,
		/// <summary>
		/// The provider is initializing.
		/// </summary>
		// Token: 0x04002151 RID: 8529
		Initializing,
		/// <summary>
		/// The provider has completed initialization.
		/// </summary>
		// Token: 0x04002152 RID: 8530
		Initialized
	}
}
