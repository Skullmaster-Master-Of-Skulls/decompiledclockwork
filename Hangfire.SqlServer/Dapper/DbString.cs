using System;
using System.Data;

namespace Dapper
{
	// Token: 0x0200003D RID: 61
	internal sealed class DbString : SqlMapper.ICustomQueryParameter
	{
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x00009D94 File Offset: 0x00007F94
		// (set) Token: 0x060001F7 RID: 503 RVA: 0x00009D9C File Offset: 0x00007F9C
		public static bool IsAnsiDefault { get; set; }

		// Token: 0x060001F8 RID: 504 RVA: 0x00009DA4 File Offset: 0x00007FA4
		public DbString()
		{
			this.Length = -1;
			this.IsAnsi = DbString.IsAnsiDefault;
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x00009DC0 File Offset: 0x00007FC0
		// (set) Token: 0x060001FA RID: 506 RVA: 0x00009DC8 File Offset: 0x00007FC8
		public bool IsAnsi { get; set; }

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001FB RID: 507 RVA: 0x00009DD4 File Offset: 0x00007FD4
		// (set) Token: 0x060001FC RID: 508 RVA: 0x00009DDC File Offset: 0x00007FDC
		public bool IsFixedLength { get; set; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001FD RID: 509 RVA: 0x00009DE8 File Offset: 0x00007FE8
		// (set) Token: 0x060001FE RID: 510 RVA: 0x00009DF0 File Offset: 0x00007FF0
		public int Length { get; set; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001FF RID: 511 RVA: 0x00009DFC File Offset: 0x00007FFC
		// (set) Token: 0x06000200 RID: 512 RVA: 0x00009E04 File Offset: 0x00008004
		public string Value { get; set; }

		// Token: 0x06000201 RID: 513 RVA: 0x00009E10 File Offset: 0x00008010
		public void AddParameter(IDbCommand command, string name)
		{
			if (this.IsFixedLength && this.Length == -1)
			{
				throw new InvalidOperationException("If specifying IsFixedLength,  a Length must also be specified");
			}
			IDbDataParameter dbDataParameter = command.CreateParameter();
			dbDataParameter.ParameterName = name;
			dbDataParameter.Value = SqlMapper.SanitizeParameterValue(this.Value);
			if (this.Length == -1 && this.Value != null && this.Value.Length <= 4000)
			{
				dbDataParameter.Size = 4000;
			}
			else
			{
				dbDataParameter.Size = this.Length;
			}
			dbDataParameter.DbType = (this.IsAnsi ? (this.IsFixedLength ? DbType.AnsiStringFixedLength : DbType.AnsiString) : (this.IsFixedLength ? DbType.StringFixedLength : DbType.String));
			command.Parameters.Add(dbDataParameter);
		}

		// Token: 0x040000C7 RID: 199
		public const int DefaultLength = 4000;
	}
}
