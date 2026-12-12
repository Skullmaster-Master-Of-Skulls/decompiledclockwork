using System;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Migrations.Model
{
	/// <summary>
	/// Represents renaming an existing column.
	///
	/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
	/// (such as the end user of an application). If input is accepted from such sources it should be validated 
	/// before being passed to these APIs to protect against SQL injection attacks etc.
	/// </summary>
	// Token: 0x02000711 RID: 1809
	public class RenameColumnOperation : MigrationOperation
	{
		/// <summary>
		/// Initializes a new instance of the RenameColumnOperation class.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="table"> Name of the table the column belongs to. </param>
		/// <param name="name"> Name of the column to be renamed. </param>
		/// <param name="newName"> New name for the column. </param>
		/// <param name="anonymousArguments"> Additional arguments that may be processed by providers. Use anonymous type syntax to specify arguments e.g. 'new { SampleArgument = "MyValue" }'. </param>
		// Token: 0x06004951 RID: 18769 RVA: 0x0015F390 File Offset: 0x0015D590
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		public RenameColumnOperation(string table, string name, string newName, object anonymousArguments = null)
			: base(anonymousArguments)
		{
			Check.NotEmpty(table, "table");
			Check.NotEmpty(name, "name");
			Check.NotEmpty(newName, "newName");
			this._table = table;
			this._name = name;
			this._newName = newName;
		}

		/// <summary>
		/// Gets the name of the table the column belongs to.
		/// </summary>
		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x06004952 RID: 18770 RVA: 0x0015F3DE File Offset: 0x0015D5DE
		public virtual string Table
		{
			get
			{
				return this._table;
			}
		}

		/// <summary>
		/// Gets the name of the column to be renamed.
		/// </summary>
		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x06004953 RID: 18771 RVA: 0x0015F3E6 File Offset: 0x0015D5E6
		public virtual string Name
		{
			get
			{
				return this._name;
			}
		}

		/// <summary>
		/// Gets the new name for the column.
		/// </summary>
		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x06004954 RID: 18772 RVA: 0x0015F3EE File Offset: 0x0015D5EE
		// (set) Token: 0x06004955 RID: 18773 RVA: 0x0015F3F6 File Offset: 0x0015D5F6
		public virtual string NewName
		{
			get
			{
				return this._newName;
			}
			internal set
			{
				this._newName = value;
			}
		}

		/// <summary>
		/// Gets an operation that reverts the rename.
		/// </summary>
		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x06004956 RID: 18774 RVA: 0x0015F3FF File Offset: 0x0015D5FF
		public override MigrationOperation Inverse
		{
			get
			{
				return new RenameColumnOperation(this.Table, this.NewName, this.Name, null);
			}
		}

		/// <inheritdoc />
		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x06004957 RID: 18775 RVA: 0x0015F419 File Offset: 0x0015D619
		public override bool IsDestructiveChange
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001B40 RID: 6976
		private readonly string _table;

		// Token: 0x04001B41 RID: 6977
		private readonly string _name;

		// Token: 0x04001B42 RID: 6978
		private string _newName;
	}
}
