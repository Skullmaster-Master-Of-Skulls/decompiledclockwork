using System;
using System.Data.Common;

namespace System.Data.SqlClient
{
	// Token: 0x0200030B RID: 779
	public sealed class SqlRowUpdatingEventArgs : RowUpdatingEventArgs
	{
		// Token: 0x060028B7 RID: 10423 RVA: 0x002B1C78 File Offset: 0x002B1078
		public SqlRowUpdatingEventArgs(DataRow row, IDbCommand command, StatementType statementType, DataTableMapping tableMapping)
			: base(row, command, statementType, tableMapping)
		{
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x060028B8 RID: 10424 RVA: 0x002B1C98 File Offset: 0x002B1098
		// (set) Token: 0x060028B9 RID: 10425 RVA: 0x002B1CB8 File Offset: 0x002B10B8
		public new SqlCommand Command
		{
			get
			{
				return base.Command as SqlCommand;
			}
			set
			{
				base.Command = value;
			}
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x060028BA RID: 10426 RVA: 0x002B1CD8 File Offset: 0x002B10D8
		// (set) Token: 0x060028BB RID: 10427 RVA: 0x002B1CF8 File Offset: 0x002B10F8
		protected override IDbCommand BaseCommand
		{
			get
			{
				return base.BaseCommand;
			}
			set
			{
				base.BaseCommand = value as SqlCommand;
			}
		}
	}
}
