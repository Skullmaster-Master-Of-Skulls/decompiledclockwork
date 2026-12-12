using System;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Migrations.Model
{
	/// <summary>
	/// Drops a stored procedure from the database.
	///
	/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
	/// (such as the end user of an application). If input is accepted from such sources it should be validated 
	/// before being passed to these APIs to protect against SQL injection attacks etc.
	/// </summary>
	// Token: 0x020001B2 RID: 434
	public class DropProcedureOperation : MigrationOperation
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.Migrations.Model.DropProcedureOperation" /> class.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="name">The name of the stored procedure to drop.</param>
		/// <param name="anonymousArguments"> Use anonymous type syntax to specify arguments e.g. 'new { SampleArgument = "MyValue" }'. </param>
		// Token: 0x06000E94 RID: 3732 RVA: 0x0003F738 File Offset: 0x0003D938
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		public DropProcedureOperation(string name, object anonymousArguments = null)
			: base(anonymousArguments)
		{
			Check.NotEmpty(name, "name");
			this._name = name;
		}

		/// <summary>
		/// Gets the name of the stored procedure to drop.
		/// </summary>
		/// <value>
		/// The name of the stored procedure to drop.
		/// </value>
		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000E95 RID: 3733 RVA: 0x0003F754 File Offset: 0x0003D954
		public virtual string Name
		{
			get
			{
				return this._name;
			}
		}

		/// <summary>
		/// Gets an operation that will revert this operation. 
		/// Always returns a <see cref="T:System.Data.Entity.Migrations.Model.NotSupportedOperation" />.
		/// </summary>
		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000E96 RID: 3734 RVA: 0x0003F75C File Offset: 0x0003D95C
		public override MigrationOperation Inverse
		{
			get
			{
				return NotSupportedOperation.Instance;
			}
		}

		/// <summary>
		/// Gets a value indicating if this operation may result in data loss. Always returns false.
		/// </summary>
		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000E97 RID: 3735 RVA: 0x0003F763 File Offset: 0x0003D963
		public override bool IsDestructiveChange
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040003F5 RID: 1013
		private readonly string _name;
	}
}
