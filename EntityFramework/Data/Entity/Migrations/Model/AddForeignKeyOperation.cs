using System;
using System.Collections.Generic;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Migrations.Model
{
	/// <summary>
	/// Represents a foreign key constraint being added to a table.
	///
	/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
	/// (such as the end user of an application). If input is accepted from such sources it should be validated 
	/// before being passed to these APIs to protect against SQL injection attacks etc.
	/// </summary>
	// Token: 0x02000702 RID: 1794
	public class AddForeignKeyOperation : ForeignKeyOperation
	{
		/// <summary>
		/// Initializes a new instance of the AddForeignKeyOperation class.
		/// The PrincipalTable, PrincipalColumns, DependentTable and DependentColumns properties should also be populated.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="anonymousArguments"> Additional arguments that may be processed by providers. Use anonymous type syntax to specify arguments e.g. 'new { SampleArgument = "MyValue" }'. </param>
		// Token: 0x060048D3 RID: 18643 RVA: 0x0015E498 File Offset: 0x0015C698
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		public AddForeignKeyOperation(object anonymousArguments = null)
			: base(anonymousArguments)
		{
		}

		/// <summary>
		/// The names of the column(s) that the foreign key constraint should target.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x060048D4 RID: 18644 RVA: 0x0015E4AC File Offset: 0x0015C6AC
		public IList<string> PrincipalColumns
		{
			get
			{
				return this._principalColumns;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating if cascade delete should be configured on the foreign key constraint.
		/// </summary>
		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x060048D5 RID: 18645 RVA: 0x0015E4B4 File Offset: 0x0015C6B4
		// (set) Token: 0x060048D6 RID: 18646 RVA: 0x0015E4BC File Offset: 0x0015C6BC
		public bool CascadeDelete { get; set; }

		/// <summary>
		/// Gets an operation to create an index on the foreign key column(s).
		/// </summary>
		/// <returns> An operation to add the index. </returns>
		// Token: 0x060048D7 RID: 18647 RVA: 0x0015E4E0 File Offset: 0x0015C6E0
		public virtual CreateIndexOperation CreateCreateIndexOperation()
		{
			CreateIndexOperation createIndexOperation = new CreateIndexOperation(null)
			{
				Table = base.DependentTable
			};
			base.DependentColumns.Each<string>(delegate(string c)
			{
				createIndexOperation.Columns.Add(c);
			});
			return createIndexOperation;
		}

		/// <summary>
		/// Gets an operation to drop the foreign key constraint.
		/// </summary>
		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x060048D8 RID: 18648 RVA: 0x0015E548 File Offset: 0x0015C748
		public override MigrationOperation Inverse
		{
			get
			{
				DropForeignKeyOperation dropForeignKeyOperation = new DropForeignKeyOperation(null)
				{
					Name = base.Name,
					PrincipalTable = base.PrincipalTable,
					DependentTable = base.DependentTable
				};
				base.DependentColumns.Each<string>(delegate(string c)
				{
					dropForeignKeyOperation.DependentColumns.Add(c);
				});
				return dropForeignKeyOperation;
			}
		}

		/// <inheritdoc />
		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x060048D9 RID: 18649 RVA: 0x0015E5AA File Offset: 0x0015C7AA
		public override bool IsDestructiveChange
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001B0E RID: 6926
		private readonly List<string> _principalColumns = new List<string>();
	}
}
