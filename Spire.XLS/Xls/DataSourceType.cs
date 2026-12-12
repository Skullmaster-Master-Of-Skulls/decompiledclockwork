using System;

namespace Spire.Xls
{
	/// <summary>
	/// Data source type.
	/// </summary>
	// Token: 0x020000A7 RID: 167
	public enum DataSourceType
	{
		/// <summary>
		/// Represents the Worksheet data source type.
		/// </summary>
		// Token: 0x04000703 RID: 1795
		Worksheet = 1,
		/// <summary>
		/// Represents the ExternalData data source type.
		/// </summary>
		// Token: 0x04000704 RID: 1796
		ExternalData,
		/// <summary>
		/// Represents the Consolidation data source type.
		/// </summary>
		// Token: 0x04000705 RID: 1797
		Consolidation = 4,
		/// <summary>
		/// Represents the ScenarioPivotTable data source type.
		/// </summary>
		// Token: 0x04000706 RID: 1798
		ScenarioPivotTable = 8
	}
}
