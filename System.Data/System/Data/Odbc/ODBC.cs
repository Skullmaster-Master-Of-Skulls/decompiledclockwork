using System;
using System.Data.Common;
using System.Globalization;

namespace System.Data.Odbc
{
	// Token: 0x020001BC RID: 444
	internal static class ODBC
	{
		// Token: 0x0600194A RID: 6474 RVA: 0x00258EE8 File Offset: 0x002582E8
		internal static Exception UnknownSQLType(ODBC32.SQL_TYPE sqltype)
		{
			return ADP.Argument(Res.GetString("Odbc_UnknownSQLType", new object[] { sqltype.ToString() }));
		}

		// Token: 0x0600194B RID: 6475 RVA: 0x00258F28 File Offset: 0x00258328
		internal static Exception ConnectionStringTooLong()
		{
			return ADP.Argument(Res.GetString("OdbcConnection_ConnectionStringTooLong", new object[] { 1024 }));
		}

		// Token: 0x0600194C RID: 6476 RVA: 0x00258F68 File Offset: 0x00258368
		internal static ArgumentException GetSchemaRestrictionRequired()
		{
			return ADP.Argument(Res.GetString("ODBC_GetSchemaRestrictionRequired"));
		}

		// Token: 0x0600194D RID: 6477 RVA: 0x00258F88 File Offset: 0x00258388
		internal static ArgumentOutOfRangeException NotSupportedEnumerationValue(Type type, int value)
		{
			return ADP.ArgumentOutOfRange(Res.GetString("ODBC_NotSupportedEnumerationValue", new object[]
			{
				type.Name,
				value.ToString(CultureInfo.InvariantCulture)
			}), type.Name);
		}

		// Token: 0x0600194E RID: 6478 RVA: 0x00258FD8 File Offset: 0x002583D8
		internal static ArgumentOutOfRangeException NotSupportedCommandType(CommandType value)
		{
			return ODBC.NotSupportedEnumerationValue(typeof(CommandType), (int)value);
		}

		// Token: 0x0600194F RID: 6479 RVA: 0x00258FF8 File Offset: 0x002583F8
		internal static ArgumentOutOfRangeException NotSupportedIsolationLevel(IsolationLevel value)
		{
			return ODBC.NotSupportedEnumerationValue(typeof(IsolationLevel), (int)value);
		}

		// Token: 0x06001950 RID: 6480 RVA: 0x00259018 File Offset: 0x00258418
		internal static InvalidOperationException NoMappingForSqlTransactionLevel(int value)
		{
			return ADP.DataAdapter(Res.GetString("Odbc_NoMappingForSqlTransactionLevel", new object[] { value.ToString(CultureInfo.InvariantCulture) }));
		}

		// Token: 0x06001951 RID: 6481 RVA: 0x00259058 File Offset: 0x00258458
		internal static Exception NegativeArgument()
		{
			return ADP.Argument(Res.GetString("Odbc_NegativeArgument"));
		}

		// Token: 0x06001952 RID: 6482 RVA: 0x00259078 File Offset: 0x00258478
		internal static Exception CantSetPropertyOnOpenConnection()
		{
			return ADP.InvalidOperation(Res.GetString("Odbc_CantSetPropertyOnOpenConnection"));
		}

		// Token: 0x06001953 RID: 6483 RVA: 0x00259098 File Offset: 0x00258498
		internal static Exception CantEnableConnectionpooling(ODBC32.RetCode retcode)
		{
			return ADP.DataAdapter(Res.GetString("Odbc_CantEnableConnectionpooling", new object[] { ODBC32.RetcodeToString(retcode) }));
		}

		// Token: 0x06001954 RID: 6484 RVA: 0x002590C8 File Offset: 0x002584C8
		internal static Exception CantAllocateEnvironmentHandle(ODBC32.RetCode retcode)
		{
			return ADP.DataAdapter(Res.GetString("Odbc_CantAllocateEnvironmentHandle", new object[] { ODBC32.RetcodeToString(retcode) }));
		}

		// Token: 0x06001955 RID: 6485 RVA: 0x002590F8 File Offset: 0x002584F8
		internal static Exception FailedToGetDescriptorHandle(ODBC32.RetCode retcode)
		{
			return ADP.DataAdapter(Res.GetString("Odbc_FailedToGetDescriptorHandle", new object[] { ODBC32.RetcodeToString(retcode) }));
		}

		// Token: 0x06001956 RID: 6486 RVA: 0x00259128 File Offset: 0x00258528
		internal static Exception NotInTransaction()
		{
			return ADP.InvalidOperation(Res.GetString("Odbc_NotInTransaction"));
		}

		// Token: 0x06001957 RID: 6487 RVA: 0x00259148 File Offset: 0x00258548
		internal static Exception UnknownOdbcType(OdbcType odbctype)
		{
			return ADP.InvalidEnumerationValue(typeof(OdbcType), (int)odbctype);
		}

		// Token: 0x06001958 RID: 6488 RVA: 0x00259168 File Offset: 0x00258568
		internal static void TraceODBC(int level, string method, ODBC32.RetCode retcode)
		{
			Bid.TraceSqlReturn("<odbc|API|ODBC|RET> %08X{SQLRETURN}, method=%ls\n", retcode, method);
		}

		// Token: 0x06001959 RID: 6489 RVA: 0x00259188 File Offset: 0x00258588
		internal static void TraceODBC(int level, string method, string param, ODBC32.RetCode retcode)
		{
			Bid.TraceSqlReturn("<odbc|API|ODBC|RET> %08X{SQLRETURN}, method=%ls, param=%ls\n", retcode, method, param);
		}

		// Token: 0x0600195A RID: 6490 RVA: 0x002591A8 File Offset: 0x002585A8
		internal static short ShortStringLength(string inputString)
		{
			return checked((short)ADP.StringLength(inputString));
		}

		// Token: 0x04000E4A RID: 3658
		internal const string Pwd = "pwd";
	}
}
