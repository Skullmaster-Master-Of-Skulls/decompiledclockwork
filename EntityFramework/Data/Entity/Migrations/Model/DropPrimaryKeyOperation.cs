using System;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Migrations.Model
{
	/// <summary>
	/// Represents dropping a primary key from a table.
	///
	/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
	/// (such as the end user of an application). If input is accepted from such sources it should be validated 
	/// before being passed to these APIs to protect against SQL injection attacks etc.
	/// </summary>
	// Token: 0x0200070D RID: 1805
	public class DropPrimaryKeyOperation : PrimaryKeyOperation
	{
		/// <summary>
		/// Initializes a new instance of the DropPrimaryKeyOperation class.
		/// The Table and Columns properties should also be populated.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="anonymousArguments"> Additional arguments that may be processed by providers. Use anonymous type syntax to specify arguments e.g. 'new { SampleArgument = "MyValue" }'. </param>
		// Token: 0x06004935 RID: 18741 RVA: 0x0015F130 File Offset: 0x0015D330
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		public DropPrimaryKeyOperation(object anonymousArguments = null)
			: base(anonymousArguments)
		{
		}

		/// <summary>
		/// Gets an operation to add the primary key.
		/// </summary>
		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x06004936 RID: 18742 RVA: 0x0015F154 File Offset: 0x0015D354
		public override MigrationOperation Inverse
		{
			get
			{
				AddPrimaryKeyOperation addPrimaryKeyOperation = new AddPrimaryKeyOperation(null)
				{
					Name = base.Name,
					Table = base.Table
				};
				base.Columns.Each<string>(delegate(string c)
				{
					addPrimaryKeyOperation.Columns.Add(c);
				});
				return addPrimaryKeyOperation;
			}
		}

		/// <summary>
		/// Used when altering the migrations history table so that the table can be rebuilt rather than just dropping and adding the primary key.
		/// </summary>
		/// <value>
		/// The create table operation for the migrations history table.
		/// </value>
		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x06004937 RID: 18743 RVA: 0x0015F1AA File Offset: 0x0015D3AA
		// (set) Token: 0x06004938 RID: 18744 RVA: 0x0015F1B2 File Offset: 0x0015D3B2
		public CreateTableOperation CreateTableOperation { get; internal set; }
	}
}
