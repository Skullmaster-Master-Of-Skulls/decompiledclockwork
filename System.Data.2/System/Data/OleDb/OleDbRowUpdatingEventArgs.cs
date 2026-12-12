using System;
using System.Data.Common;

namespace System.Data.OleDb
{
	/// <summary>Provides data for the <see cref="E:System.Data.OleDb.OleDbDataAdapter.RowUpdating" /> event.</summary>
	// Token: 0x02000262 RID: 610
	public sealed class OleDbRowUpdatingEventArgs : RowUpdatingEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.OleDb.OleDbRowUpdatingEventArgs" /> class.</summary>
		/// <param name="dataRow">The <see cref="T:System.Data.DataRow" /> to <see cref="M:System.Data.Common.DbDataAdapter.Update(System.Data.DataSet)" />.</param>
		/// <param name="command">The <see cref="T:System.Data.IDbCommand" /> to execute during <see cref="M:System.Data.Common.DbDataAdapter.Update(System.Data.DataSet)" />.</param>
		/// <param name="statementType">One of the <see cref="T:System.Data.StatementType" /> values that specifies the type of query executed.</param>
		/// <param name="tableMapping">The <see cref="T:System.Data.Common.DataTableMapping" /> sent through an <see cref="M:System.Data.Common.DbDataAdapter.Update(System.Data.DataSet)" />.</param>
		// Token: 0x0600265C RID: 9820 RVA: 0x00103DA4 File Offset: 0x001031A4
		public OleDbRowUpdatingEventArgs(DataRow dataRow, IDbCommand command, StatementType statementType, DataTableMapping tableMapping)
			: base(dataRow, command, statementType, tableMapping)
		{
		}

		/// <summary>Gets or sets the <see cref="T:System.Data.OleDb.OleDbCommand" /> to execute when performing the <see cref="M:System.Data.Common.DbDataAdapter.Update(System.Data.DataSet)" />.</summary>
		/// <returns>The <see cref="T:System.Data.OleDb.OleDbCommand" /> to execute when performing the <see cref="M:System.Data.Common.DbDataAdapter.Update(System.Data.DataSet)" />.</returns>
		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x0600265D RID: 9821 RVA: 0x00103DBC File Offset: 0x001031BC
		// (set) Token: 0x0600265E RID: 9822 RVA: 0x00103DD4 File Offset: 0x001031D4
		public new OleDbCommand Command
		{
			get
			{
				return base.Command as OleDbCommand;
			}
			set
			{
				base.Command = value;
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x0600265F RID: 9823 RVA: 0x00103DE8 File Offset: 0x001031E8
		// (set) Token: 0x06002660 RID: 9824 RVA: 0x00103DFC File Offset: 0x001031FC
		protected override IDbCommand BaseCommand
		{
			get
			{
				return base.BaseCommand;
			}
			set
			{
				base.BaseCommand = value as OleDbCommand;
			}
		}
	}
}
