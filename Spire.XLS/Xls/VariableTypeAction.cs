using System;

namespace Spire.Xls
{
	/// <summary>
	/// Defines value type and numberformat in the 
	/// template marker variable.
	/// </summary>
	// Token: 0x020000F6 RID: 246
	public enum VariableTypeAction
	{
		/// <summary>
		/// Detects the DataType of the marker variable.
		/// </summary>
		// Token: 0x040009C1 RID: 2497
		DetectDataType,
		/// <summary>
		/// Detects both the NumberFormat and DataType of the marker variable.
		/// </summary>
		// Token: 0x040009C2 RID: 2498
		DetectNumberFormat,
		/// <summary>
		/// Represents the None Action.
		/// </summary>
		// Token: 0x040009C3 RID: 2499
		None
	}
}
