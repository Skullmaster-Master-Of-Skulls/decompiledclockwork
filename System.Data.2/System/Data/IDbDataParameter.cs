using System;

namespace System.Data
{
	/// <summary>Used by the Visual Basic .NET Data Designers to represent a parameter to a Command object, and optionally, its mapping to <see cref="T:System.Data.DataSet" /> columns.</summary>
	// Token: 0x02000108 RID: 264
	public interface IDbDataParameter : IDataParameter
	{
		/// <summary>Indicates the precision of numeric parameters.</summary>
		/// <returns>The maximum number of digits used to represent the Value property of a data provider Parameter object. The default value is 0, which indicates that a data provider sets the precision for Value.</returns>
		// Token: 0x17000283 RID: 643
		// (get) Token: 0x060010C4 RID: 4292
		// (set) Token: 0x060010C5 RID: 4293
		byte Precision { get; set; }

		/// <summary>Indicates the scale of numeric parameters.</summary>
		/// <returns>The number of decimal places to which <see cref="P:System.Data.OleDb.OleDbParameter.Value" /> is resolved. The default is 0.</returns>
		// Token: 0x17000284 RID: 644
		// (get) Token: 0x060010C6 RID: 4294
		// (set) Token: 0x060010C7 RID: 4295
		byte Scale { get; set; }

		/// <summary>The size of the parameter.</summary>
		/// <returns>The maximum size, in bytes, of the data within the column. The default value is inferred from the parameter value.</returns>
		// Token: 0x17000285 RID: 645
		// (get) Token: 0x060010C8 RID: 4296
		// (set) Token: 0x060010C9 RID: 4297
		int Size { get; set; }
	}
}
