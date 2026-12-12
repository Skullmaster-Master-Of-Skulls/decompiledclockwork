using System;
using System.Data.Common;

namespace System.Data.Odbc
{
	// Token: 0x0200028E RID: 654
	internal sealed class CMDWrapper
	{
		// Token: 0x0600276C RID: 10092 RVA: 0x0010A5D4 File Offset: 0x001099D4
		internal CMDWrapper(OdbcConnection connection)
		{
			this._connection = connection;
		}

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x0600276D RID: 10093 RVA: 0x0010A5F0 File Offset: 0x001099F0
		// (set) Token: 0x0600276E RID: 10094 RVA: 0x0010A604 File Offset: 0x00109A04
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

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x0600276F RID: 10095 RVA: 0x0010A618 File Offset: 0x00109A18
		internal OdbcConnection Connection
		{
			get
			{
				return this._connection;
			}
		}

		// Token: 0x1700065F RID: 1631
		// (set) Token: 0x06002770 RID: 10096 RVA: 0x0010A62C File Offset: 0x00109A2C
		internal bool HasBoundColumns
		{
			set
			{
				this._hasBoundColumns = value;
			}
		}

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x06002771 RID: 10097 RVA: 0x0010A640 File Offset: 0x00109A40
		internal OdbcStatementHandle StatementHandle
		{
			get
			{
				return this._stmt;
			}
		}

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x06002772 RID: 10098 RVA: 0x0010A654 File Offset: 0x00109A54
		internal OdbcStatementHandle KeyInfoStatement
		{
			get
			{
				return this._keyinfostmt;
			}
		}

		// Token: 0x06002773 RID: 10099 RVA: 0x0010A668 File Offset: 0x00109A68
		internal void CreateKeyInfoStatementHandle()
		{
			this.DisposeKeyInfoStatementHandle();
			this._keyinfostmt = this._connection.CreateStatementHandle();
		}

		// Token: 0x06002774 RID: 10100 RVA: 0x0010A68C File Offset: 0x00109A8C
		internal void CreateStatementHandle()
		{
			this.DisposeStatementHandle();
			this._stmt = this._connection.CreateStatementHandle();
		}

		// Token: 0x06002775 RID: 10101 RVA: 0x0010A6B0 File Offset: 0x00109AB0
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

		// Token: 0x06002776 RID: 10102 RVA: 0x0010A704 File Offset: 0x00109B04
		private void DisposeDescriptorHandle()
		{
			OdbcDescriptorHandle hdesc = this._hdesc;
			if (hdesc != null)
			{
				this._hdesc = null;
				hdesc.Dispose();
			}
		}

		// Token: 0x06002777 RID: 10103 RVA: 0x0010A728 File Offset: 0x00109B28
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

		// Token: 0x06002778 RID: 10104 RVA: 0x0010A758 File Offset: 0x00109B58
		internal void DisposeKeyInfoStatementHandle()
		{
			OdbcStatementHandle keyinfostmt = this._keyinfostmt;
			if (keyinfostmt != null)
			{
				this._keyinfostmt = null;
				keyinfostmt.Dispose();
			}
		}

		// Token: 0x06002779 RID: 10105 RVA: 0x0010A77C File Offset: 0x00109B7C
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

		// Token: 0x0600277A RID: 10106 RVA: 0x0010A7E0 File Offset: 0x00109BE0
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

		// Token: 0x0600277B RID: 10107 RVA: 0x0010A838 File Offset: 0x00109C38
		internal OdbcDescriptorHandle GetDescriptorHandle(ODBC32.SQL_ATTR attribute)
		{
			OdbcDescriptorHandle odbcDescriptorHandle = this._hdesc;
			if (this._hdesc == null)
			{
				odbcDescriptorHandle = (this._hdesc = new OdbcDescriptorHandle(this._stmt, attribute));
			}
			return odbcDescriptorHandle;
		}

		// Token: 0x0600277C RID: 10108 RVA: 0x0010A86C File Offset: 0x00109C6C
		internal string GetDiagSqlState()
		{
			string text;
			this._stmt.GetDiagnosticField(out text);
			return text;
		}

		// Token: 0x0600277D RID: 10109 RVA: 0x0010A888 File Offset: 0x00109C88
		internal void StatementErrorHandler(ODBC32.RetCode retcode)
		{
			if (retcode <= ODBC32.RetCode.SUCCESS_WITH_INFO)
			{
				this._connection.HandleErrorNoThrow(this._stmt, retcode);
				return;
			}
			throw this._connection.HandleErrorNoThrow(this._stmt, retcode);
		}

		// Token: 0x0600277E RID: 10110 RVA: 0x0010A8C0 File Offset: 0x00109CC0
		internal void UnbindStmtColumns()
		{
			if (this._hasBoundColumns)
			{
				this.FreeStatementHandle(ODBC32.STMT.UNBIND);
				this._hasBoundColumns = false;
			}
		}

		// Token: 0x04001A51 RID: 6737
		private OdbcStatementHandle _stmt;

		// Token: 0x04001A52 RID: 6738
		private OdbcStatementHandle _keyinfostmt;

		// Token: 0x04001A53 RID: 6739
		internal OdbcDescriptorHandle _hdesc;

		// Token: 0x04001A54 RID: 6740
		internal CNativeBuffer _nativeParameterBuffer;

		// Token: 0x04001A55 RID: 6741
		internal CNativeBuffer _dataReaderBuf;

		// Token: 0x04001A56 RID: 6742
		private readonly OdbcConnection _connection;

		// Token: 0x04001A57 RID: 6743
		private bool _canceling;

		// Token: 0x04001A58 RID: 6744
		internal bool _hasBoundColumns;

		// Token: 0x04001A59 RID: 6745
		internal bool _ssKeyInfoModeOn;

		// Token: 0x04001A5A RID: 6746
		internal bool _ssKeyInfoModeOff;
	}
}
