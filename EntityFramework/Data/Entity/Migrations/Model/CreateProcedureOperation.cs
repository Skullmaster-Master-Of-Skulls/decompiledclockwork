using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Migrations.Model
{
	/// <summary>
	/// A migration operation to add a new stored procedure to the database.
	///
	/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
	/// (such as the end user of an application). If input is accepted from such sources it should be validated 
	/// before being passed to these APIs to protect against SQL injection attacks etc.
	/// </summary>
	// Token: 0x020002AB RID: 683
	public class CreateProcedureOperation : ProcedureOperation
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.Migrations.Model.CreateProcedureOperation" /> class.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="name">The name of the stored procedure.</param>
		/// <param name="bodySql">The body of the stored procedure expressed in SQL.</param>
		/// <param name="anonymousArguments"> Use anonymous type syntax to specify arguments e.g. 'new { SampleArgument = "MyValue" }'. </param>
		// Token: 0x06001815 RID: 6165 RVA: 0x00079787 File Offset: 0x00077987
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		public CreateProcedureOperation(string name, string bodySql, object anonymousArguments = null)
			: base(name, bodySql, anonymousArguments)
		{
		}

		/// <summary>
		/// Gets an operation to drop the stored procedure.
		/// </summary>
		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06001816 RID: 6166 RVA: 0x00079792 File Offset: 0x00077992
		public override MigrationOperation Inverse
		{
			get
			{
				return new DropProcedureOperation(this.Name, null);
			}
		}
	}
}
