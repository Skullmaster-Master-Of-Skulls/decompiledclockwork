using System;
using System.Collections.Generic;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace System.Data.Entity.Migrations.Model
{
	/// <summary>
	/// Common base class to represent operations affecting primary keys.
	///
	/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
	/// (such as the end user of an application). If input is accepted from such sources it should be validated 
	/// before being passed to these APIs to protect against SQL injection attacks etc.
	/// </summary>
	// Token: 0x02000703 RID: 1795
	public abstract class PrimaryKeyOperation : MigrationOperation
	{
		/// <summary>
		/// Returns the default name for the primary key.
		/// </summary>
		/// <param name="table">The target table name.</param>
		/// <returns>The default primary key name.</returns>
		// Token: 0x060048DA RID: 18650 RVA: 0x0015E5B0 File Offset: 0x0015C7B0
		public static string BuildDefaultName(string table)
		{
			Check.NotEmpty(table, "table");
			return string.Format(CultureInfo.InvariantCulture, "PK_{0}", new object[] { table }).RestrictTo(128);
		}

		/// <summary>
		/// Initializes a new instance of the PrimaryKeyOperation class.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="anonymousArguments"> Additional arguments that may be processed by providers. Use anonymous type syntax to specify arguments e.g. 'new { SampleArgument = "MyValue" }'. </param>
		// Token: 0x060048DB RID: 18651 RVA: 0x0015E5EE File Offset: 0x0015C7EE
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected PrimaryKeyOperation(object anonymousArguments = null)
			: base(anonymousArguments)
		{
		}

		/// <summary>
		/// Gets or sets the name of the table that contains the primary key.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x060048DC RID: 18652 RVA: 0x0015E602 File Offset: 0x0015C802
		// (set) Token: 0x060048DD RID: 18653 RVA: 0x0015E60A File Offset: 0x0015C80A
		public string Table
		{
			get
			{
				return this._table;
			}
			set
			{
				Check.NotEmpty(value, "value");
				this._table = value;
			}
		}

		/// <summary>
		/// Gets the column(s) that make up the primary key.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x060048DE RID: 18654 RVA: 0x0015E61F File Offset: 0x0015C81F
		public IList<string> Columns
		{
			get
			{
				return this._columns;
			}
		}

		/// <summary>
		/// Gets a value indicating if a specific name has been supplied for this primary key.
		/// </summary>
		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x060048DF RID: 18655 RVA: 0x0015E627 File Offset: 0x0015C827
		public bool HasDefaultName
		{
			get
			{
				return string.Equals(this.Name, this.DefaultName, StringComparison.Ordinal);
			}
		}

		/// <summary>
		/// Gets or sets the name of this primary key.
		/// If no name is supplied, a default name will be calculated.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x060048E0 RID: 18656 RVA: 0x0015E63B File Offset: 0x0015C83B
		// (set) Token: 0x060048E1 RID: 18657 RVA: 0x0015E64D File Offset: 0x0015C84D
		public string Name
		{
			get
			{
				return this._name ?? this.DefaultName;
			}
			set
			{
				this._name = value;
			}
		}

		/// <inheritdoc />
		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x060048E2 RID: 18658 RVA: 0x0015E656 File Offset: 0x0015C856
		public override bool IsDestructiveChange
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x060048E3 RID: 18659 RVA: 0x0015E659 File Offset: 0x0015C859
		internal string DefaultName
		{
			get
			{
				return PrimaryKeyOperation.BuildDefaultName(this.Table);
			}
		}

		// Token: 0x04001B10 RID: 6928
		private readonly List<string> _columns = new List<string>();

		// Token: 0x04001B11 RID: 6929
		private string _table;

		// Token: 0x04001B12 RID: 6930
		private string _name;
	}
}
