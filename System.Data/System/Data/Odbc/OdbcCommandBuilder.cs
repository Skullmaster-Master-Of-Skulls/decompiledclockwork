using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;
using System.Globalization;

namespace System.Data.Odbc
{
	// Token: 0x020001D5 RID: 469
	public sealed class OdbcCommandBuilder : DbCommandBuilder
	{
		// Token: 0x060019B1 RID: 6577 RVA: 0x0025B178 File Offset: 0x0025A578
		public OdbcCommandBuilder()
		{
			GC.SuppressFinalize(this);
		}

		// Token: 0x060019B2 RID: 6578 RVA: 0x0025B198 File Offset: 0x0025A598
		public OdbcCommandBuilder(OdbcDataAdapter adapter)
			: this()
		{
			this.DataAdapter = adapter;
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x060019B3 RID: 6579 RVA: 0x0025B1B8 File Offset: 0x0025A5B8
		// (set) Token: 0x060019B4 RID: 6580 RVA: 0x0025B1D8 File Offset: 0x0025A5D8
		[DefaultValue(null)]
		[ResCategory("DataCategory_Update")]
		[ResDescription("OdbcCommandBuilder_DataAdapter")]
		public new OdbcDataAdapter DataAdapter
		{
			get
			{
				return base.DataAdapter as OdbcDataAdapter;
			}
			set
			{
				base.DataAdapter = value;
			}
		}

		// Token: 0x060019B5 RID: 6581 RVA: 0x0025B1F8 File Offset: 0x0025A5F8
		private void OdbcRowUpdatingHandler(object sender, OdbcRowUpdatingEventArgs ruevent)
		{
			base.RowUpdatingHandler(ruevent);
		}

		// Token: 0x060019B6 RID: 6582 RVA: 0x0025B218 File Offset: 0x0025A618
		public new OdbcCommand GetInsertCommand()
		{
			return (OdbcCommand)base.GetInsertCommand();
		}

		// Token: 0x060019B7 RID: 6583 RVA: 0x0025B238 File Offset: 0x0025A638
		public new OdbcCommand GetInsertCommand(bool useColumnsForParameterNames)
		{
			return (OdbcCommand)base.GetInsertCommand(useColumnsForParameterNames);
		}

		// Token: 0x060019B8 RID: 6584 RVA: 0x0025B258 File Offset: 0x0025A658
		public new OdbcCommand GetUpdateCommand()
		{
			return (OdbcCommand)base.GetUpdateCommand();
		}

		// Token: 0x060019B9 RID: 6585 RVA: 0x0025B278 File Offset: 0x0025A678
		public new OdbcCommand GetUpdateCommand(bool useColumnsForParameterNames)
		{
			return (OdbcCommand)base.GetUpdateCommand(useColumnsForParameterNames);
		}

		// Token: 0x060019BA RID: 6586 RVA: 0x0025B298 File Offset: 0x0025A698
		public new OdbcCommand GetDeleteCommand()
		{
			return (OdbcCommand)base.GetDeleteCommand();
		}

		// Token: 0x060019BB RID: 6587 RVA: 0x0025B2B8 File Offset: 0x0025A6B8
		public new OdbcCommand GetDeleteCommand(bool useColumnsForParameterNames)
		{
			return (OdbcCommand)base.GetDeleteCommand(useColumnsForParameterNames);
		}

		// Token: 0x060019BC RID: 6588 RVA: 0x0025B2D8 File Offset: 0x0025A6D8
		protected override string GetParameterName(int parameterOrdinal)
		{
			return "p" + parameterOrdinal.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x060019BD RID: 6589 RVA: 0x0025B308 File Offset: 0x0025A708
		protected override string GetParameterName(string parameterName)
		{
			return parameterName;
		}

		// Token: 0x060019BE RID: 6590 RVA: 0x0025B318 File Offset: 0x0025A718
		protected override string GetParameterPlaceholder(int parameterOrdinal)
		{
			return "?";
		}

		// Token: 0x060019BF RID: 6591 RVA: 0x0025B338 File Offset: 0x0025A738
		protected override void ApplyParameterInfo(DbParameter parameter, DataRow datarow, StatementType statementType, bool whereClause)
		{
			OdbcParameter odbcParameter = (OdbcParameter)parameter;
			object obj = datarow[SchemaTableColumn.ProviderType];
			odbcParameter.OdbcType = (OdbcType)obj;
			object obj2 = datarow[SchemaTableColumn.NumericPrecision];
			if (DBNull.Value != obj2)
			{
				byte b = (byte)((short)obj2);
				odbcParameter.PrecisionInternal = ((byte.MaxValue != b) ? b : 0);
			}
			obj2 = datarow[SchemaTableColumn.NumericScale];
			if (DBNull.Value != obj2)
			{
				byte b2 = (byte)((short)obj2);
				odbcParameter.ScaleInternal = ((byte.MaxValue != b2) ? b2 : 0);
			}
		}

		// Token: 0x060019C0 RID: 6592 RVA: 0x0025B3C8 File Offset: 0x0025A7C8
		public static void DeriveParameters(OdbcCommand command)
		{
			OdbcConnection.ExecutePermission.Demand();
			if (command == null)
			{
				throw ADP.ArgumentNull("command");
			}
			CommandType commandType = command.CommandType;
			if (commandType == CommandType.Text)
			{
				throw ADP.DeriveParametersNotSupported(command);
			}
			if (commandType != CommandType.StoredProcedure)
			{
				if (commandType != CommandType.TableDirect)
				{
					throw ADP.InvalidCommandType(command.CommandType);
				}
				throw ADP.DeriveParametersNotSupported(command);
			}
			else
			{
				if (ADP.IsEmpty(command.CommandText))
				{
					throw ADP.CommandTextRequired("DeriveParameters");
				}
				OdbcConnection connection = command.Connection;
				if (connection == null)
				{
					throw ADP.ConnectionRequired("DeriveParameters");
				}
				ConnectionState state = connection.State;
				if (ConnectionState.Open != state)
				{
					throw ADP.OpenConnectionRequired("DeriveParameters", state);
				}
				OdbcParameter[] array = OdbcCommandBuilder.DeriveParametersFromStoredProcedure(connection, command);
				OdbcParameterCollection parameters = command.Parameters;
				parameters.Clear();
				int num = array.Length;
				if (0 < num)
				{
					for (int i = 0; i < array.Length; i++)
					{
						parameters.Add(array[i]);
					}
				}
				return;
			}
		}

		// Token: 0x060019C1 RID: 6593 RVA: 0x0025B4A8 File Offset: 0x0025A8A8
		private static OdbcParameter[] DeriveParametersFromStoredProcedure(OdbcConnection connection, OdbcCommand command)
		{
			List<OdbcParameter> list = new List<OdbcParameter>();
			CMDWrapper statementHandle = command.GetStatementHandle();
			OdbcStatementHandle statementHandle2 = statementHandle.StatementHandle;
			string text = connection.QuoteChar("DeriveParameters");
			string[] array = MultipartIdentifier.ParseMultipartIdentifier(command.CommandText, text, text, '.', 4, true, "ODBC_ODBCCommandText", false);
			if (array[3] == null)
			{
				array[3] = command.CommandText;
			}
			ODBC32.RetCode retCode = statementHandle2.ProcedureColumns(array[1], array[2], array[3], null);
			if (retCode != ODBC32.RetCode.SUCCESS)
			{
				connection.HandleError(statementHandle2, retCode);
			}
			using (OdbcDataReader odbcDataReader = new OdbcDataReader(command, statementHandle, CommandBehavior.Default))
			{
				odbcDataReader.FirstResult();
				int fieldCount = odbcDataReader.FieldCount;
				while (odbcDataReader.Read())
				{
					OdbcParameter odbcParameter = new OdbcParameter();
					odbcParameter.ParameterName = odbcDataReader.GetString(3);
					switch (odbcDataReader.GetInt16(4))
					{
					case 1:
						odbcParameter.Direction = ParameterDirection.Input;
						break;
					case 2:
						odbcParameter.Direction = ParameterDirection.InputOutput;
						break;
					case 4:
						odbcParameter.Direction = ParameterDirection.Output;
						break;
					case 5:
						odbcParameter.Direction = ParameterDirection.ReturnValue;
						break;
					}
					odbcParameter.OdbcType = TypeMap.FromSqlType((ODBC32.SQL_TYPE)odbcDataReader.GetInt16(5))._odbcType;
					odbcParameter.Size = odbcDataReader.GetInt32(7);
					switch (odbcParameter.OdbcType)
					{
					case OdbcType.Decimal:
					case OdbcType.Numeric:
						odbcParameter.ScaleInternal = (byte)odbcDataReader.GetInt16(9);
						odbcParameter.PrecisionInternal = (byte)odbcDataReader.GetInt16(10);
						break;
					}
					list.Add(odbcParameter);
				}
			}
			retCode = statementHandle2.CloseCursor();
			return list.ToArray();
		}

		// Token: 0x060019C2 RID: 6594 RVA: 0x0025B648 File Offset: 0x0025AA48
		public override string QuoteIdentifier(string unquotedIdentifier)
		{
			return this.QuoteIdentifier(unquotedIdentifier, null);
		}

		// Token: 0x060019C3 RID: 6595 RVA: 0x0025B668 File Offset: 0x0025AA68
		public string QuoteIdentifier(string unquotedIdentifier, OdbcConnection connection)
		{
			ADP.CheckArgumentNull(unquotedIdentifier, "unquotedIdentifier");
			string text = this.QuotePrefix;
			string text2 = this.QuoteSuffix;
			if (ADP.IsEmpty(text))
			{
				if (connection == null)
				{
					throw ADP.QuotePrefixNotSet("QuoteIdentifier");
				}
				text = connection.QuoteChar("QuoteIdentifier");
				text2 = text;
			}
			if (!ADP.IsEmpty(text) && text != " ")
			{
				return ADP.BuildQuotedString(text, text2, unquotedIdentifier);
			}
			return unquotedIdentifier;
		}

		// Token: 0x060019C4 RID: 6596 RVA: 0x0025B6D8 File Offset: 0x0025AAD8
		protected override void SetRowUpdatingHandler(DbDataAdapter adapter)
		{
			if (adapter == base.DataAdapter)
			{
				((OdbcDataAdapter)adapter).RowUpdating -= this.OdbcRowUpdatingHandler;
				return;
			}
			((OdbcDataAdapter)adapter).RowUpdating += this.OdbcRowUpdatingHandler;
		}

		// Token: 0x060019C5 RID: 6597 RVA: 0x0025B728 File Offset: 0x0025AB28
		public override string UnquoteIdentifier(string quotedIdentifier)
		{
			return this.UnquoteIdentifier(quotedIdentifier, null);
		}

		// Token: 0x060019C6 RID: 6598 RVA: 0x0025B748 File Offset: 0x0025AB48
		public string UnquoteIdentifier(string quotedIdentifier, OdbcConnection connection)
		{
			ADP.CheckArgumentNull(quotedIdentifier, "quotedIdentifier");
			string text = this.QuotePrefix;
			string text2 = this.QuoteSuffix;
			if (ADP.IsEmpty(text))
			{
				if (connection == null)
				{
					throw ADP.QuotePrefixNotSet("UnquoteIdentifier");
				}
				text = connection.QuoteChar("UnquoteIdentifier");
				text2 = text;
			}
			string text3;
			if (!ADP.IsEmpty(text) || text != " ")
			{
				ADP.RemoveStringQuotes(text, text2, quotedIdentifier, out text3);
			}
			else
			{
				text3 = quotedIdentifier;
			}
			return text3;
		}
	}
}
