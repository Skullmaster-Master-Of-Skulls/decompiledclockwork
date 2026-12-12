using System;
using System.Data.Common;
using System.Data.Entity.Core.Common;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Core
{
	/// <summary>
	/// DataRecord interface supporting structured types and rich metadata information.
	/// </summary>
	// Token: 0x02000203 RID: 515
	public interface IExtendedDataRecord : IDataRecord
	{
		/// <summary>
		/// Gets <see cref="T:System.Data.Entity.Core.Common.DataRecordInfo" /> for this
		/// <see cref="T:System.Data.Entity.Core.IExtendedDataRecord" />
		/// .
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.Data.Entity.Core.Common.DataRecordInfo" /> object.
		/// </returns>
		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x0600128D RID: 4749
		DataRecordInfo DataRecordInfo { get; }

		/// <summary>
		/// Gets a <see cref="T:System.Data.Common.DbDataRecord" /> object with the specified index.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.Data.Common.DbDataRecord" /> object.
		/// </returns>
		/// <param name="i">The index of the row.</param>
		// Token: 0x0600128E RID: 4750
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "i")]
		DbDataRecord GetDataRecord(int i);

		/// <summary>
		/// Returns nested readers as <see cref="T:System.Data.Common.DbDataReader" /> objects.
		/// </summary>
		/// <returns>
		/// Nested readers as <see cref="T:System.Data.Common.DbDataReader" /> objects.
		/// </returns>
		/// <param name="i">The ordinal of the column.</param>
		// Token: 0x0600128F RID: 4751
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "i")]
		DbDataReader GetDataReader(int i);
	}
}
