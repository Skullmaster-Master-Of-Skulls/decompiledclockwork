using System;

namespace Spire.Doc.Documents
{
	/// <summary>
	/// Defines Number format.
	/// </summary>
	// Token: 0x020004C9 RID: 1225
	public enum NumberFormat
	{
		/// <summary>
		/// No formatting 
		/// </summary>
		// Token: 0x04003188 RID: 12680
		None,
		/// <summary>
		/// Format with while number.
		/// </summary>
		// Token: 0x04003189 RID: 12681
		WholeNumber,
		/// <summary>
		/// Format with floating point number.
		/// </summary>
		// Token: 0x0400318A RID: 12682
		FloatingPoint,
		/// <summary>
		/// Whole number in percents.
		/// </summary>
		// Token: 0x0400318B RID: 12683
		WholeNumberPercent,
		/// <summary>
		/// Floating point number in percents. 
		/// </summary>
		// Token: 0x0400318C RID: 12684
		FloatingPointPercent,
		/// <summary>
		/// Format which suits to "#?#0" Word format.
		/// </summary>
		// Token: 0x0400318D RID: 12685
		WholeNumberWithSpace,
		/// <summary>
		/// Format which suites to "#?#0,00" Word format.
		/// </summary>
		// Token: 0x0400318E RID: 12686
		FloatingPointWithSpace,
		/// <summary>
		/// Format which suites to "#?#0,00 $;(#?#0,00 $)" Word format.
		/// </summary>
		// Token: 0x0400318F RID: 12687
		CurrencyFormat
	}
}
