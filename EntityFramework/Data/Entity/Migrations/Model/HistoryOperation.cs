using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Common.CommandTrees;
using System.Data.Entity.Resources;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace System.Data.Entity.Migrations.Model
{
	/// <summary>
	/// Operation representing DML changes to the migrations history table.
	/// The migrations history table is used to store a log of the migrations that have been applied to the database.
	///
	/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
	/// (such as the end user of an application). If input is accepted from such sources it should be validated 
	/// before being passed to these APIs to protect against SQL injection attacks etc.
	/// </summary>
	// Token: 0x0200070F RID: 1807
	public class HistoryOperation : MigrationOperation
	{
		/// <summary>
		/// Initializes a new instance of the HistoryOperation class.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="commandTrees"> A sequence of command trees representing the operations being applied to the history table. </param>
		/// <param name="anonymousArguments"> Use anonymous type syntax to specify arguments e.g. 'new { SampleArgument = "MyValue" }'. </param>
		// Token: 0x06004943 RID: 18755 RVA: 0x0015F298 File Offset: 0x0015D498
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		public HistoryOperation(IList<DbModificationCommandTree> commandTrees, object anonymousArguments = null)
			: base(anonymousArguments)
		{
			Check.NotNull<IList<DbModificationCommandTree>>(commandTrees, "commandTrees");
			if (!commandTrees.Any<DbModificationCommandTree>())
			{
				throw new ArgumentException(Strings.CollectionEmpty("commandTrees", "HistoryOperation"));
			}
			this._commandTrees = commandTrees;
		}

		/// <summary>
		/// A sequence of commands representing the operations being applied to the history table.
		/// </summary>
		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x06004944 RID: 18756 RVA: 0x0015F2D1 File Offset: 0x0015D4D1
		public IList<DbModificationCommandTree> CommandTrees
		{
			get
			{
				return this._commandTrees;
			}
		}

		/// <inheritdoc />
		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x06004945 RID: 18757 RVA: 0x0015F2D9 File Offset: 0x0015D4D9
		public override bool IsDestructiveChange
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001B3A RID: 6970
		private readonly IList<DbModificationCommandTree> _commandTrees;
	}
}
