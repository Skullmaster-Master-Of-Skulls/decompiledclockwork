using System;

namespace System.Data.Services.Client
{
	/// <summary>
	/// A parser token
	/// </summary>
	// Token: 0x020000AE RID: 174
	internal abstract class PrimitiveParserToken
	{
		/// <summary>
		/// Materialize this token using a PrimitiveTypeConverter
		/// </summary>
		/// <param name="clrType">The primitive type</param>
		/// <returns>A materialized instance</returns>
		// Token: 0x060005AE RID: 1454
		internal abstract object Materialize(Type clrType);
	}
}
