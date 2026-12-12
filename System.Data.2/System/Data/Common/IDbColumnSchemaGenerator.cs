using System;
using System.Collections.ObjectModel;

namespace System.Data.Common
{
	/// <summary>Generates a column schema.</summary>
	// Token: 0x020002E0 RID: 736
	public interface IDbColumnSchemaGenerator
	{
		/// <summary>Gets the column schema (<see cref="T:System.Data.Common.DbColumn" /> collection).</summary>
		/// <returns>The column schema (<see cref="T:System.Data.Common.DbColumn" /> collection).</returns>
		// Token: 0x06002E3E RID: 11838
		ReadOnlyCollection<DbColumn> GetColumnSchema();
	}
}
