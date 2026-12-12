using System;
using System.Data.Common;

namespace System.Data.Odbc
{
	// Token: 0x020001D4 RID: 468
	internal sealed class CMDWrapper
	{
		// Token: 0x0600199E RID: 6558 RVA: 0x0025AD98 File Offset: 0x0025A198
		internal CMDWrapper(OdbcConnection connection)
		{
			this._connection = connection;
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x0600199F RID: 6559 RVA: 0x0025ADB8 File Offset: 0x0025A1B8
		// (set) Token: 0x060019A0 RID: 6560 RVA: 0x0025ADD8 File Offset: 0x0025A1D8
		internal bool Canceling
		{
			get
			{
				return this._canceling;
			}
			set
			{
				this._canceling = value;
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x060019A1 RID: 6561 RVA: 0x0025ADF8 File Offset: 0x0025A1F8
		internal OdbcConnection Connection
		{
			get
			{
				return this._connection;
			}
		}

		// Token: 0x17000345 RID: 837
		// (set) Token: 0x060019A2 RID: 6562 RVA: 0x0025AE18 File Offset: 0x0025A218
		internal bool HasBoundColumns
		{
			set
			{
				this._hasBoundColumns = value;
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x060019A3 RID: 6563 RVA: 0x0025AE38 File Offset: 0x0025A238
		internal OdbcStatementHandle StatementHandle
		{
			get
			{
				return this._stmt;
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x060019A4 RID: 6564 RVA: 0x0025AE58 File Offset: 0x0025A258
		internal OdbcStatementHandle KeyInfoStatement
		{
			get
			{
				return this._keyinfostmt;
			}
		}

		// Token: 0x060019A5 RID: 6565 RVA: 0x0025AE78 File Offset: 0x0025A278
		internal void CreateKeyInfoStatementHandle()
		{
			this.DisposeKeyInfoStatementHandle();
			this._keyinfostmt = this._connection.CreateStatementHandle();
		}

		// Token: 0x060019A6 RID: 6566 RVA: 0x0025AEA8 File Offset: 0x0025A2A8
		internal void CreateStatementHandle()
		{
			this.DisposeStatementHandle();
			this._stmt = this._connection.CreateStatementHandle();
		}

		// Token: 0x060019A7 RID: 6567 RVA: 0x0025AED8 File Offset: 0x0025A2D8
		internal void Dispose()
		{
			if (this._dataReaderBuf != null)
			{
				this._dataReaderBuf.Dispose();
				this._dataReaderBuf = null;
			}
			this.DisposeStatementHandle();
			CNativeBuffer nativeParameterBuffer = this._nativeParameterBuffer;
			this._nativeParameterBuffer = null;
			if (nativeParameterBuffer != null)
			{
				nativeParameterBuffer.Dispose();
			}
			this._ssKeyInfoModeOn = false;
			this._ssKeyInfoModeOff = false;
		}

		// Token: 0x060019A8 RID: 6568 RVA: 0x0025AF38 File Offset: 0x0025A338
		private void DisposeDescriptorHandle()
		{
			OdbcDescriptorHandle hdesc = this._hdesc;
			if (hdesc != null)
			{
				this._hdesc = null;
				hdesc.Dispose();
			}
		}

		// Token: 0x060019A9 RID: 6569 RVA: 0x0025AF68 File Offset: 0x0025A368
		internal void DisposeStatementHandle()
		{
			this.DisposeKeyInfoStatementHandle();
			this.DisposeDescriptorHandle();
			OdbcStatementHandle stmt = this._stmt;
			if (stmt != null)
			{
				this._stmt = null;
				stmt.Dispose();
			}
		}

		// Token: 0x060019AA RID: 6570 RVA: 0x0025AF98 File Offset: 0x0025A398
		internal void DisposeKeyInfoStatementHandle()
		{
			OdbcStatementHandle keyinfostmt = this._keyinfostmt;
			if (keyinfostmt != null)
			{
				this._keyinfostmt = null;
				keyinfostmt.Dispose();
			}
		}

		// Token: 0x060019AB RID: 6571 RVA: 0x0025AFC8 File Offset: 0x0025A3C8
		internal void FreeStatementHandle(ODBC32.STMT stmt)
		{
			this.DisposeDescriptorHandle();
			OdbcStatementHandle stmt2 = this._stmt;
			if (stmt2 != null)
			{
				try
				{
					ODBC32.RetCode retCode = stmt2.FreeStatement(stmt);
					this.StatementErrorHandler(retCode);
				}
				catch (Exception ex)
				{
					if (ADP.IsCatchableExceptionType(ex))
					{
						this._stmt = null;
						stmt2.Dispose();
					}
					throw;
				}
			}
		}

		// Token: 0x060019AC RID: 6572 RVA: 0x0025B038 File Offset: 0x0025A438
		internal void FreeKeyInfoStatementHandle(ODBC32.STMT stmt)
		{
			OdbcStatementHandle keyinfostmt = this._keyinfostmt;
			if (keyinfostmt != null)
			{
				try
				{
					keyinfostmt.FreeStatement(stmt);
				}
				catch (Exception ex)
				{
					if (ADP.IsCatchableExceptionType(ex))
					{
						this._keyinfostmt = null;
						keyinfostmt.Dispose();
					}
					throw;
				}
			}
		}

		// Token: 0x060019AD RID: 6573 RVA: 0x0025B098 File Offset: 0x0025A498
		internal OdbcDescriptorHandle GetDescriptorHandle(ODBC32.SQL_ATTR attribute)
		{
			OdbcDescriptorHandle odbcDescriptorHandle = this._hdesc;
			if (this._hdesc == null)
			{
				odbcDescriptorHandle = (this._hdesc = new OdbcDescriptorHandle(this._stmt, attribute));
			}
			return odbcDescriptorHandle;
		}

		// Token: 0x060019AE RID: 6574 RVA: 0x0025B0D8 File Offset: 0x0025A4D8
		internal string GetDiagSqlState()
		{
			string text;
			this._stmt.GetDiagnosticField(out text);
			return text;
		}

		// Token: 0x060019AF RID: 6575 RVA: 0x0025B0F8 File Offset: 0x0025A4F8
		internal void StatementErrorHandler(ODBC32.RetCode retcode)
		{
			switch (retcode)
			{
			case ODBC32.RetCode.SUCCESS:
			case ODBC32.RetCode.SUCCESS_WITH_INFO:
				this._connection.HandleErrorNoThrow(this._stmt, retcode);
				return;
			default:
				throw this._connection.HandleErrorNoThrow(this._stmt, retcode);
			}
		}

		// Token: 0x060019B0 RID: 6576 RVA: 0x0025B148 File Offset: 0x0025A548
		internal void UnbindStmtColumns()
		{
			if (this._hasBoundColumns)
			{
				this.FreeStatementHandle(ODBC32.STMT.UNBIND);
				this._hasBoundColumns = false;
			}
		}

		// Token: 0x04000F88 RID: 3976
		private OdbcStatementHandle _stmt;

		// Token: 0x04000F89 RID: 3977
		private OdbcStatementHandle _keyinfostmt;

		// Token: 0x04000F8A RID: 3978
		internal OdbcDescriptorHandle _hdesc;

		// Token: 0x04000F8B RID: 3979
		internal CNativeBuffer _nativeParameterBuffer;

		// Token: 0x04000F8C RID: 3980
		internal CNativeBuffer _dataReaderBuf;

		// Token: 0x04000F8D RID: 3981
		private readonly OdbcConnection _connection;

		// Token: 0x04000F8E RID: 3982
		private bool _canceling;

		// Token: 0x04000F8F RID: 3983
		internal bool _hasBoundColumns;

		// Token: 0x04000F90 RID: 3984
		internal bool _ssKeyInfoModeOn;

		// Token: 0x04000F91 RID: 3985
		internal bool _ssKeyInfoModeOff;
	}
}
