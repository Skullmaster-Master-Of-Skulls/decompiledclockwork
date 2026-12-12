using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Migrations.Model
{
	/// <summary>
	/// Represents altering an existing stored procedure.
	///
	/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
	/// (such as the end user of an application). If input is accepted from such sources it should be validated 
	/// before being passed to these APIs to protect against SQL injection attacks etc.
	/// </summary>
	// Token: 0x020001A7 RID: 423
	public class AlterProcedureOperation : ProcedureOperation
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.Migrations.Model.AlterProcedureOperation" /> class.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="name">The name of the stored procedure.</param>
		/// <param name="bodySql">The body of the stored procedure expressed in SQL.</param>
		/// <param name="anonymousArguments">Use anonymous type syntax to specify arguments e.g. 'new { SampleArgument = "MyValue" }'.</param>
		// Token: 0x06000E50 RID: 3664 RVA: 0x0003EF3A File Offset: 0x0003D13A
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		public AlterProcedureOperation(string name, string bodySql, object anonymousArguments = null)
			: base(name, bodySql, anonymousArguments)
		{
		}

		/// <summary>
		/// Gets an operation that will revert this operation. 
		/// Always returns a <see cref="T:System.Data.Entity.Migrations.Model.NotSupportedOperation" />.
		/// </summary>
		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000E51 RID: 3665 RVA: 0x0003EF45 File Offset: 0x0003D145
		public override MigrationOperation Inverse
		{
			get
			{
				return NotSupportedOperation.Instance;
			}
		}
	}
}
