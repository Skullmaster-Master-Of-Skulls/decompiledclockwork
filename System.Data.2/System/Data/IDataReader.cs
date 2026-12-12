using System;

namespace System.Data
{
	/// <summary>Provides a means of reading one or more forward-only streams of result sets obtained by executing a command at a data source, and is implemented by .NET Framework data providers that access relational databases.</summary>
	// Token: 0x02000103 RID: 259
	public interface IDataReader : IDisposable, IDataRecord
	{
		/// <summary>Gets a value indicating the depth of nesting for the current row.</summary>
		/// <returns>The level of nesting.</returns>
		// Token: 0x1700026E RID: 622
		// (get) Token: 0x0600107D RID: 4221
		int Depth { get; }

		/// <summary>Gets a value indicating whether the data reader is closed.</summary>
		/// <returns>
		///   <see langword="true" /> if the data reader is closed; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700026F RID: 623
		// (get) Token: 0x0600107E RID: 4222
		bool IsClosed { get; }

		/// <summary>Gets the number of rows changed, inserted, or deleted by execution of the SQL statement.</summary>
		/// <returns>The number of rows changed, inserted, or deleted; 0 if no rows were affected or the statement failed; and -1 for SELECT statements.</returns>
		// Token: 0x17000270 RID: 624
		// (get) Token: 0x0600107F RID: 4223
		int RecordsAffected { get; }

		/// <summary>Closes the <see cref="T:System.Data.IDataReader" /> Object.</summary>
		// Token: 0x06001080 RID: 4224
		void Close();

		/// <summary>Returns a <see cref="T:System.Data.DataTable" /> that describes the column metadata of the <see cref="T:System.Data.IDataReader" />.</summary>
		/// <returns>A <see cref="T:System.Data.DataTable" /> that describes the column metadata.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Data.IDataReader" /> is closed.</exception>
		// Token: 0x06001081 RID: 4225
		DataTable GetSchemaTable();

		/// <summary>Advances the data reader to the next result, when reading the results of batch SQL statements.</summary>
		/// <returns>
		///   <see langword="true" /> if there are more rows; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001082 RID: 4226
		bool NextResult();

		/// <summary>Advances the <see cref="T:System.Data.IDataReader" /> to the next record.</summary>
		/// <returns>
		///   <see langword="true" /> if there are more rows; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001083 RID: 4227
		bool Read();
	}
}
