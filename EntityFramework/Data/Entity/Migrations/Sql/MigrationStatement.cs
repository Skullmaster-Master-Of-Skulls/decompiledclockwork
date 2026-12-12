using System;

namespace System.Data.Entity.Migrations.Sql
{
	/// <summary>
	/// Represents a migration operation that has been translated into a SQL statement.
	///
	/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
	/// (such as the end user of an application). If input is accepted from such sources it should be validated 
	/// before being passed to these APIs to protect against SQL injection attacks etc.
	/// </summary>
	// Token: 0x02000715 RID: 1813
	public class MigrationStatement
	{
		/// <summary>
		/// Gets or sets the SQL to be executed to perform this migration operation.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x06004969 RID: 18793 RVA: 0x0015F568 File Offset: 0x0015D768
		// (set) Token: 0x0600496A RID: 18794 RVA: 0x0015F570 File Offset: 0x0015D770
		public string Sql { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether this statement should be performed outside of
		/// the transaction scope that is used to make the migration process transactional.
		/// If set to true, this operation will not be rolled back if the migration process fails.
		/// </summary>
		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x0600496B RID: 18795 RVA: 0x0015F579 File Offset: 0x0015D779
		// (set) Token: 0x0600496C RID: 18796 RVA: 0x0015F581 File Offset: 0x0015D781
		public bool SuppressTransaction { get; set; }

		/// <summary>
		/// Gets or sets the batch terminator for the database provider.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <value>
		/// The batch terminator for the database provider.
		/// </value>
		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x0600496D RID: 18797 RVA: 0x0015F58A File Offset: 0x0015D78A
		// (set) Token: 0x0600496E RID: 18798 RVA: 0x0015F592 File Offset: 0x0015D792
		public string BatchTerminator { get; set; }
	}
}
