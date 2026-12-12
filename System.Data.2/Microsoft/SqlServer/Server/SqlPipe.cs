using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;

namespace Microsoft.SqlServer.Server
{
	/// <summary>Allows managed stored procedures running in-process on a SQL Server database to return results back to the caller. This class cannot be inherited.</summary>
	// Token: 0x02000050 RID: 80
	public sealed class SqlPipe
	{
		// Token: 0x0600037B RID: 891 RVA: 0x0003E060 File Offset: 0x0003D460
		internal SqlPipe(SmiContext smiContext)
		{
			this._smiContext = smiContext;
			this._eventSink = new SmiEventSink_Default();
		}

		/// <summary>Executes the command passed as a parameter and sends the results to the client.</summary>
		/// <param name="command">The <see cref="T:System.Data.SqlClient.SqlCommand" /> object to be executed.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="command" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">This method is not supported on commands bound to out-of-process connections.</exception>
		// Token: 0x0600037C RID: 892 RVA: 0x0003E088 File Offset: 0x0003D488
		public void ExecuteAndSend(SqlCommand command)
		{
			this.SetPipeBusy();
			try
			{
				this.EnsureNormalSendValid("ExecuteAndSend");
				if (command == null)
				{
					throw ADP.ArgumentNull("command");
				}
				SqlConnection connection = command.Connection;
				if (connection == null)
				{
					using (SqlConnection sqlConnection = new SqlConnection("Context Connection=true"))
					{
						sqlConnection.Open();
						try
						{
							command.Connection = sqlConnection;
							command.ExecuteToPipe(this._smiContext);
							return;
						}
						finally
						{
							command.Connection = null;
						}
					}
				}
				if (ConnectionState.Open != connection.State)
				{
					throw ADP.ClosedConnectionError();
				}
				if (!(connection.InnerConnection is SqlInternalConnectionSmi))
				{
					throw SQL.SqlPipeCommandHookedUpToNonContextConnection();
				}
				command.ExecuteToPipe(this._smiContext);
			}
			finally
			{
				this.ClearPipeBusy();
			}
		}

		/// <summary>Sends a string message directly to the client or current output consumer.</summary>
		/// <param name="message">The message string to be sent to the client.</param>
		/// <exception cref="T:System.ArgumentException">The <paramref name="message" /> is greater than 4,000 characters.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="message" /> is <see langword="null" />.</exception>
		// Token: 0x0600037D RID: 893 RVA: 0x0003E180 File Offset: 0x0003D580
		public void Send(string message)
		{
			ADP.CheckArgumentNull(message, "message");
			if (4000L < (long)message.Length)
			{
				throw SQL.SqlPipeMessageTooLong(message.Length);
			}
			this.SetPipeBusy();
			try
			{
				this.EnsureNormalSendValid("Send");
				this._smiContext.SendMessageToPipe(message, this._eventSink);
				this._eventSink.ProcessMessagesAndThrow();
			}
			catch
			{
				this._eventSink.CleanMessages();
				throw;
			}
			finally
			{
				this.ClearPipeBusy();
			}
		}

		/// <summary>Sends a multirow result set directly to the client or current output consumer.</summary>
		/// <param name="reader">The multirow result set to be sent to the client: a <see cref="T:System.Data.SqlClient.SqlDataReader" /> object.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="reader" /> is <see langword="null" />.</exception>
		// Token: 0x0600037E RID: 894 RVA: 0x0003E230 File Offset: 0x0003D630
		public void Send(SqlDataReader reader)
		{
			ADP.CheckArgumentNull(reader, "reader");
			this.SetPipeBusy();
			try
			{
				this.EnsureNormalSendValid("Send");
				do
				{
					SmiExtendedMetaData[] internalSmiMetaData = reader.GetInternalSmiMetaData();
					if (internalSmiMetaData != null && internalSmiMetaData.Length != 0)
					{
						using (SmiRecordBuffer smiRecordBuffer = this._smiContext.CreateRecordBuffer(internalSmiMetaData, this._eventSink))
						{
							this._eventSink.ProcessMessagesAndThrow();
							this._smiContext.SendResultsStartToPipe(smiRecordBuffer, this._eventSink);
							this._eventSink.ProcessMessagesAndThrow();
							try
							{
								while (reader.Read())
								{
									if (SmiContextFactory.Instance.NegotiatedSmiVersion >= 210UL)
									{
										ValueUtilsSmi.FillCompatibleSettersFromReader(this._eventSink, smiRecordBuffer, new List<SmiExtendedMetaData>(internalSmiMetaData), reader);
									}
									else
									{
										SmiEventSink_Default eventSink = this._eventSink;
										ITypedSettersV3 typedSettersV = smiRecordBuffer;
										SmiMetaData[] array = internalSmiMetaData;
										ValueUtilsSmi.FillCompatibleITypedSettersFromReader(eventSink, typedSettersV, array, reader);
									}
									this._smiContext.SendResultsRowToPipe(smiRecordBuffer, this._eventSink);
									this._eventSink.ProcessMessagesAndThrow();
								}
							}
							finally
							{
								this._smiContext.SendResultsEndToPipe(smiRecordBuffer, this._eventSink);
								this._eventSink.ProcessMessagesAndThrow();
							}
						}
					}
				}
				while (reader.NextResult());
			}
			catch
			{
				this._eventSink.CleanMessages();
				throw;
			}
			finally
			{
				this.ClearPipeBusy();
			}
		}

		/// <summary>Sends a single-row result set directly to the client or current output consumer.</summary>
		/// <param name="record">The single-row result set sent to the client: a <see cref="T:Microsoft.SqlServer.Server.SqlDataRecord" /> object.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="record" /> is <see langword="null" />.</exception>
		// Token: 0x0600037F RID: 895 RVA: 0x0003E3BC File Offset: 0x0003D7BC
		public void Send(SqlDataRecord record)
		{
			ADP.CheckArgumentNull(record, "record");
			this.SetPipeBusy();
			try
			{
				this.EnsureNormalSendValid("Send");
				if (record.FieldCount != 0)
				{
					SmiRecordBuffer smiRecordBuffer;
					if (record.RecordContext == this._smiContext)
					{
						smiRecordBuffer = record.RecordBuffer;
					}
					else
					{
						SmiExtendedMetaData[] array = record.InternalGetSmiMetaData();
						smiRecordBuffer = this._smiContext.CreateRecordBuffer(array, this._eventSink);
						if (SmiContextFactory.Instance.NegotiatedSmiVersion >= 210UL)
						{
							SmiEventSink_Default eventSink = this._eventSink;
							SmiTypedGetterSetter smiTypedGetterSetter = smiRecordBuffer;
							SmiMetaData[] array2 = array;
							ValueUtilsSmi.FillCompatibleSettersFromRecord(eventSink, smiTypedGetterSetter, array2, record, null);
						}
						else
						{
							SmiEventSink_Default eventSink2 = this._eventSink;
							ITypedSettersV3 typedSettersV = smiRecordBuffer;
							SmiMetaData[] array2 = array;
							ValueUtilsSmi.FillCompatibleITypedSettersFromRecord(eventSink2, typedSettersV, array2, record);
						}
					}
					this._smiContext.SendResultsStartToPipe(smiRecordBuffer, this._eventSink);
					this._eventSink.ProcessMessagesAndThrow();
					try
					{
						this._smiContext.SendResultsRowToPipe(smiRecordBuffer, this._eventSink);
						this._eventSink.ProcessMessagesAndThrow();
					}
					finally
					{
						this._smiContext.SendResultsEndToPipe(smiRecordBuffer, this._eventSink);
						this._eventSink.ProcessMessagesAndThrow();
					}
				}
			}
			catch
			{
				this._eventSink.CleanMessages();
				throw;
			}
			finally
			{
				this.ClearPipeBusy();
			}
		}

		/// <summary>Marks the beginning of a result set to be sent back to the client, and uses the record parameter to construct the metadata that describes the result set.</summary>
		/// <param name="record">A <see cref="T:Microsoft.SqlServer.Server.SqlDataRecord" /> object from which metadata is extracted and used to describe the result set.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="record" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="record" /> has no columns or has not been initialized.</exception>
		/// <exception cref="T:System.InvalidOperationException">A method other than <see cref="M:Microsoft.SqlServer.Server.SqlPipe.SendResultsRow(Microsoft.SqlServer.Server.SqlDataRecord)" /> or <see cref="M:Microsoft.SqlServer.Server.SqlPipe.SendResultsEnd" /> was called after the <see cref="M:Microsoft.SqlServer.Server.SqlPipe.SendResultsStart(Microsoft.SqlServer.Server.SqlDataRecord)" /> method.</exception>
		// Token: 0x06000380 RID: 896 RVA: 0x0003E518 File Offset: 0x0003D918
		public void SendResultsStart(SqlDataRecord record)
		{
			ADP.CheckArgumentNull(record, "record");
			this.SetPipeBusy();
			try
			{
				this.EnsureNormalSendValid("SendResultsStart");
				SmiRecordBuffer smiRecordBuffer = record.RecordBuffer;
				if (record.RecordContext == this._smiContext)
				{
					smiRecordBuffer = record.RecordBuffer;
				}
				else
				{
					smiRecordBuffer = this._smiContext.CreateRecordBuffer(record.InternalGetSmiMetaData(), this._eventSink);
				}
				this._smiContext.SendResultsStartToPipe(smiRecordBuffer, this._eventSink);
				this._eventSink.ProcessMessagesAndThrow();
				this._recordBufferSent = smiRecordBuffer;
				this._metaDataSent = record.InternalGetMetaData();
			}
			catch
			{
				this._eventSink.CleanMessages();
				throw;
			}
			finally
			{
				this.ClearPipeBusy();
			}
		}

		/// <summary>Sends a single row of data back to the client.</summary>
		/// <param name="record">A <see cref="T:Microsoft.SqlServer.Server.SqlDataRecord" /> object with the column values for the row to be sent to the client. The schema for the record must match the schema described by the metadata of the <see cref="T:Microsoft.SqlServer.Server.SqlDataRecord" /> passed to the <see cref="M:Microsoft.SqlServer.Server.SqlPipe.SendResultsStart(Microsoft.SqlServer.Server.SqlDataRecord)" /> method.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="record" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="M:Microsoft.SqlServer.Server.SqlPipe.SendResultsStart(Microsoft.SqlServer.Server.SqlDataRecord)" /> method was not previously called.</exception>
		// Token: 0x06000381 RID: 897 RVA: 0x0003E5F8 File Offset: 0x0003D9F8
		public void SendResultsRow(SqlDataRecord record)
		{
			ADP.CheckArgumentNull(record, "record");
			this.SetPipeBusy();
			try
			{
				this.EnsureResultStarted("SendResultsRow");
				if (this._hadErrorInResultSet)
				{
					throw SQL.SqlPipeErrorRequiresSendEnd();
				}
				this._hadErrorInResultSet = true;
				SmiRecordBuffer smiRecordBuffer;
				if (record.RecordContext == this._smiContext)
				{
					smiRecordBuffer = record.RecordBuffer;
				}
				else
				{
					SmiExtendedMetaData[] array = record.InternalGetSmiMetaData();
					smiRecordBuffer = this._smiContext.CreateRecordBuffer(array, this._eventSink);
					if (SmiContextFactory.Instance.NegotiatedSmiVersion >= 210UL)
					{
						SmiEventSink_Default eventSink = this._eventSink;
						SmiTypedGetterSetter smiTypedGetterSetter = smiRecordBuffer;
						SmiMetaData[] array2 = array;
						ValueUtilsSmi.FillCompatibleSettersFromRecord(eventSink, smiTypedGetterSetter, array2, record, null);
					}
					else
					{
						SmiEventSink_Default eventSink2 = this._eventSink;
						ITypedSettersV3 typedSettersV = smiRecordBuffer;
						SmiMetaData[] array2 = array;
						ValueUtilsSmi.FillCompatibleITypedSettersFromRecord(eventSink2, typedSettersV, array2, record);
					}
				}
				this._smiContext.SendResultsRowToPipe(smiRecordBuffer, this._eventSink);
				this._eventSink.ProcessMessagesAndThrow();
				this._hadErrorInResultSet = false;
			}
			catch
			{
				this._eventSink.CleanMessages();
				throw;
			}
			finally
			{
				this.ClearPipeBusy();
			}
		}

		/// <summary>Marks the end of a result set, and returns the <see cref="T:Microsoft.SqlServer.Server.SqlPipe" /> instance back to the initial state.</summary>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="M:Microsoft.SqlServer.Server.SqlPipe.SendResultsStart(Microsoft.SqlServer.Server.SqlDataRecord)" /> method was not previously called.</exception>
		// Token: 0x06000382 RID: 898 RVA: 0x0003E710 File Offset: 0x0003DB10
		public void SendResultsEnd()
		{
			this.SetPipeBusy();
			try
			{
				this.EnsureResultStarted("SendResultsEnd");
				this._smiContext.SendResultsEndToPipe(this._recordBufferSent, this._eventSink);
				this._metaDataSent = null;
				this._recordBufferSent = null;
				this._hadErrorInResultSet = false;
				this._eventSink.ProcessMessagesAndThrow();
			}
			catch
			{
				this._eventSink.CleanMessages();
				throw;
			}
			finally
			{
				this.ClearPipeBusy();
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:Microsoft.SqlServer.Server.SqlPipe" /> is in the mode of sending single result sets back to the client. This property is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="M:Microsoft.SqlServer.Server.SqlPipe.SendResultsStart(Microsoft.SqlServer.Server.SqlDataRecord)" /> method has been called and the <see cref="T:Microsoft.SqlServer.Server.SqlPipe" /> is in the mode of sending single result sets back to the client; otherwise <see langword="false" />.</returns>
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000383 RID: 899 RVA: 0x0003E7B4 File Offset: 0x0003DBB4
		public bool IsSendingResults
		{
			get
			{
				return this._metaDataSent != null;
			}
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0003E7CC File Offset: 0x0003DBCC
		internal void OnOutOfScope()
		{
			this._metaDataSent = null;
			this._recordBufferSent = null;
			this._hadErrorInResultSet = false;
			this._isBusy = false;
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0003E7F8 File Offset: 0x0003DBF8
		private void SetPipeBusy()
		{
			if (this._isBusy)
			{
				throw SQL.SqlPipeIsBusy();
			}
			this._isBusy = true;
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0003E81C File Offset: 0x0003DC1C
		private void ClearPipeBusy()
		{
			this._isBusy = false;
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0003E830 File Offset: 0x0003DC30
		private void EnsureNormalSendValid(string methodName)
		{
			if (this.IsSendingResults)
			{
				throw SQL.SqlPipeAlreadyHasAnOpenResultSet(methodName);
			}
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0003E84C File Offset: 0x0003DC4C
		private void EnsureResultStarted(string methodName)
		{
			if (!this.IsSendingResults)
			{
				throw SQL.SqlPipeDoesNotHaveAnOpenResultSet(methodName);
			}
		}

		// Token: 0x04000187 RID: 391
		private SmiContext _smiContext;

		// Token: 0x04000188 RID: 392
		private SmiRecordBuffer _recordBufferSent;

		// Token: 0x04000189 RID: 393
		private SqlMetaData[] _metaDataSent;

		// Token: 0x0400018A RID: 394
		private SmiEventSink_Default _eventSink;

		// Token: 0x0400018B RID: 395
		private bool _isBusy;

		// Token: 0x0400018C RID: 396
		private bool _hadErrorInResultSet;
	}
}
