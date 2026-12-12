using System;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Migrations.Model
{
	/// <summary>
	/// Represents adding a primary key to a table.
	///
	/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
	/// (such as the end user of an application). If input is accepted from such sources it should be validated 
	/// before being passed to these APIs to protect against SQL injection attacks etc.
	/// </summary>
	// Token: 0x02000704 RID: 1796
	public class AddPrimaryKeyOperation : PrimaryKeyOperation
	{
		/// <summary>
		/// Initializes a new instance of the AddPrimaryKeyOperation class.
		/// The Table and Columns properties should also be populated.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="anonymousArguments"> Additional arguments that may be processed by providers. Use anonymous type syntax to specify arguments e.g. 'new { SampleArgument = "MyValue" }'. </param>
		// Token: 0x060048E4 RID: 18660 RVA: 0x0015E666 File Offset: 0x0015C866
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		public AddPrimaryKeyOperation(object anonymousArguments = null)
			: base(anonymousArguments)
		{
			this.IsClustered = true;
		}

		/// <summary>
		/// Gets an operation to drop the primary key.
		/// </summary>
		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x060048E5 RID: 18661 RVA: 0x0015E694 File Offset: 0x0015C894
		public override MigrationOperation Inverse
		{
			get
			{
				DropPrimaryKeyOperation dropPrimaryKeyOperation = new DropPrimaryKeyOperation(null)
				{
					Name = base.Name,
					Table = base.Table
				};
				base.Columns.Each<string>(delegate(string c)
				{
					dropPrimaryKeyOperation.Columns.Add(c);
				});
				return dropPrimaryKeyOperation;
			}
		}

		/// <summary>
		/// Gets or sets whether this is a clustered primary key.
		/// </summary>
		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x060048E6 RID: 18662 RVA: 0x0015E6EA File Offset: 0x0015C8EA
		// (set) Token: 0x060048E7 RID: 18663 RVA: 0x0015E6F2 File Offset: 0x0015C8F2
		public bool IsClustered { get; set; }
	}
}
