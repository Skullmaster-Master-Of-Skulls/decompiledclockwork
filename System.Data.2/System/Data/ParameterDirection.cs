using System;

namespace System.Data
{
	/// <summary>Specifies the type of a parameter within a query relative to the <see cref="T:System.Data.DataSet" />.</summary>
	// Token: 0x02000116 RID: 278
	public enum ParameterDirection
	{
		/// <summary>The parameter is an input parameter.</summary>
		// Token: 0x0400059D RID: 1437
		Input = 1,
		/// <summary>The parameter is an output parameter.</summary>
		// Token: 0x0400059E RID: 1438
		Output,
		/// <summary>The parameter is capable of both input and output.</summary>
		// Token: 0x0400059F RID: 1439
		InputOutput,
		/// <summary>The parameter represents a return value from an operation such as a stored procedure, built-in function, or user-defined function.</summary>
		// Token: 0x040005A0 RID: 1440
		ReturnValue = 6
	}
}
