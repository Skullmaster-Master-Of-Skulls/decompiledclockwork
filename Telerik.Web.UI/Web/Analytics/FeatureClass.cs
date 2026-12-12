using System;

namespace Telerik.Web.Analytics
{
	/// <summary>
	/// This enumeration describes the class of features a feature belongs to.
	/// </summary>
	// Token: 0x02000477 RID: 1143
	public enum FeatureClass
	{
		/// <summary>
		/// The feature is different from all other features and cannot be grouped with other features in a feature class.
		/// </summary>
		// Token: 0x04000A62 RID: 2658
		Other,
		/// <summary>
		///
		/// </summary>
		// Token: 0x04000A63 RID: 2659
		Selection,
		/// <summary>
		///
		/// </summary>
		// Token: 0x04000A64 RID: 2660
		Editing,
		/// <summary>
		///
		/// </summary>
		// Token: 0x04000A65 RID: 2661
		DragDrop,
		/// <summary>
		///
		/// </summary>
		// Token: 0x04000A66 RID: 2662
		ExpandCollapse,
		/// <summary>
		///
		/// </summary>
		// Token: 0x04000A67 RID: 2663
		DataOperation,
		/// <summary>
		///
		/// </summary>
		// Token: 0x04000A68 RID: 2664
		Appearance,
		/// <summary>
		///
		/// </summary>
		// Token: 0x04000A69 RID: 2665
		Performance,
		/// <summary>
		///
		/// </summary>
		// Token: 0x04000A6A RID: 2666
		Exception
	}
}
