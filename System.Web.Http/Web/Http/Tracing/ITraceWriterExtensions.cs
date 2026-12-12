using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http.Properties;

namespace System.Web.Http.Tracing
{
	/// <summary>Represents an extension methods for <see cref="T:System.Web.Http.Tracing.ITraceWriter" />. </summary>
	// Token: 0x02000154 RID: 340
	public static class ITraceWriterExtensions
	{
		/// <summary>Provides a set of methods and properties that help debug your code with the specified writer, request, category, exception, message format and argument.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="messageFormat">The format of the message.</param>
		/// <param name="messageArguments">The message argument.</param>
		// Token: 0x06000873 RID: 2163 RVA: 0x0001B113 File Offset: 0x00019313
		public static void Debug(this ITraceWriter traceWriter, HttpRequestMessage request, string category, string messageFormat, params object[] messageArguments)
		{
			traceWriter.Trace(request, category, TraceLevel.Debug, messageFormat, messageArguments);
		}

		/// <summary>Provides a set of methods and properties that help debug your code with the specified writer, request, category and exception.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="exception">The error occurred during execution.</param>
		// Token: 0x06000874 RID: 2164 RVA: 0x0001B121 File Offset: 0x00019321
		public static void Debug(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception)
		{
			traceWriter.Trace(request, category, TraceLevel.Debug, exception);
		}

		/// <summary>Provides a set of methods and properties that help debug your code with the specified writer, request, category, exception, message format and argument.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="exception">The error occurred during execution.</param>
		/// <param name="messageFormat">The format of the message.</param>
		/// <param name="messageArguments">The message argument.</param>
		// Token: 0x06000875 RID: 2165 RVA: 0x0001B12D File Offset: 0x0001932D
		public static void Debug(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception, string messageFormat, params object[] messageArguments)
		{
			traceWriter.Trace(request, category, TraceLevel.Debug, exception, messageFormat, messageArguments);
		}

		/// <summary>Displays an error message in the list with the specified writer, request, category, message format and argument.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="messageFormat">The format of the message.</param>
		/// <param name="messageArguments">The argument in the message.</param>
		// Token: 0x06000876 RID: 2166 RVA: 0x0001B13D File Offset: 0x0001933D
		public static void Error(this ITraceWriter traceWriter, HttpRequestMessage request, string category, string messageFormat, params object[] messageArguments)
		{
			traceWriter.Trace(request, category, TraceLevel.Error, messageFormat, messageArguments);
		}

		/// <summary>Displays an error message in the list with the specified writer, request, category and exception.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="exception">The error occurred during execution.</param>
		// Token: 0x06000877 RID: 2167 RVA: 0x0001B14B File Offset: 0x0001934B
		public static void Error(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception)
		{
			traceWriter.Trace(request, category, TraceLevel.Error, exception);
		}

		/// <summary>Displays an error message in the list with the specified writer, request, category, exception, message format and argument.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="exception">The exception.</param>
		/// <param name="messageFormat">The format of the message.</param>
		/// <param name="messageArguments">The argument in the message.</param>
		// Token: 0x06000878 RID: 2168 RVA: 0x0001B157 File Offset: 0x00019357
		public static void Error(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception, string messageFormat, params object[] messageArguments)
		{
			traceWriter.Trace(request, category, TraceLevel.Error, exception, messageFormat, messageArguments);
		}

		/// <summary>Displays an error message in the <see cref="T:System.Web.Http.Tracing.ITraceWriterExtensions" /> class with the specified writer, request, category and message format and argument.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="messageFormat">The format of the message.</param>
		/// <param name="messageArguments">The message argument.</param>
		// Token: 0x06000879 RID: 2169 RVA: 0x0001B167 File Offset: 0x00019367
		public static void Fatal(this ITraceWriter traceWriter, HttpRequestMessage request, string category, string messageFormat, params object[] messageArguments)
		{
			traceWriter.Trace(request, category, TraceLevel.Fatal, messageFormat, messageArguments);
		}

		/// <summary>Displays an error message in the <see cref="T:System.Web.Http.Tracing.ITraceWriterExtensions" /> class with the specified writer, request, category and exception.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="exception">The exception that appears during execution.</param>
		// Token: 0x0600087A RID: 2170 RVA: 0x0001B175 File Offset: 0x00019375
		public static void Fatal(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception)
		{
			traceWriter.Trace(request, category, TraceLevel.Fatal, exception);
		}

		/// <summary>Displays an error message in the <see cref="T:System.Web.Http.Tracing.ITraceWriterExtensions" /> class with the specified writer, request, category and exception, message format and argument.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="exception">The exception.</param>
		/// <param name="messageFormat">The format of the message.</param>
		/// <param name="messageArguments">The message argument.</param>
		// Token: 0x0600087B RID: 2171 RVA: 0x0001B181 File Offset: 0x00019381
		public static void Fatal(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception, string messageFormat, params object[] messageArguments)
		{
			traceWriter.Trace(request, category, TraceLevel.Fatal, exception, messageFormat, messageArguments);
		}

		/// <summary>Displays the details in the <see cref="System.Web.Http.Tracing.ITraceWriterExtensions" />.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="messageFormat">The format of the message.</param>
		/// <param name="messageArguments">The message argument.</param>
		// Token: 0x0600087C RID: 2172 RVA: 0x0001B191 File Offset: 0x00019391
		public static void Info(this ITraceWriter traceWriter, HttpRequestMessage request, string category, string messageFormat, params object[] messageArguments)
		{
			traceWriter.Trace(request, category, TraceLevel.Info, messageFormat, messageArguments);
		}

		/// <summary>Displays the details in the <see cref="System.Web.Http.Tracing.ITraceWriterExtensions" />.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="exception">The error occurred during execution.</param>
		// Token: 0x0600087D RID: 2173 RVA: 0x0001B19F File Offset: 0x0001939F
		public static void Info(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception)
		{
			traceWriter.Trace(request, category, TraceLevel.Info, exception);
		}

		/// <summary>Displays the details in the <see cref="System.Web.Http.Tracing.ITraceWriterExtensions" />.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="exception">The error occurred during execution.</param>
		/// <param name="messageFormat">The format of the message.</param>
		/// <param name="messageArguments">The message argument.</param>
		// Token: 0x0600087E RID: 2174 RVA: 0x0001B1AB File Offset: 0x000193AB
		public static void Info(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception, string messageFormat, params object[] messageArguments)
		{
			traceWriter.Trace(request, category, TraceLevel.Info, exception, messageFormat, messageArguments);
		}

		/// <summary>Indicates the trace listeners in the Listeners collection.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="level">The trace level.</param>
		/// <param name="exception">The error occurred during execution.</param>
		// Token: 0x0600087F RID: 2175 RVA: 0x0001B1D4 File Offset: 0x000193D4
		public static void Trace(this ITraceWriter traceWriter, HttpRequestMessage request, string category, TraceLevel level, Exception exception)
		{
			if (traceWriter == null)
			{
				throw global::System.Web.Http.Error.ArgumentNull("traceWriter");
			}
			if (exception == null)
			{
				throw global::System.Web.Http.Error.ArgumentNull("exception");
			}
			traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
			{
				traceRecord.Exception = exception;
			});
		}

		/// <summary>Indicates the trace listeners in the Listeners collection.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="level">The trace level.</param>
		/// <param name="exception">The error occurred during execution.</param>
		/// <param name="messageFormat">The format of the message.</param>
		/// <param name="messageArguments">The message argument.</param>
		// Token: 0x06000880 RID: 2176 RVA: 0x0001B254 File Offset: 0x00019454
		public static void Trace(this ITraceWriter traceWriter, HttpRequestMessage request, string category, TraceLevel level, Exception exception, string messageFormat, params object[] messageArguments)
		{
			if (traceWriter == null)
			{
				throw global::System.Web.Http.Error.ArgumentNull("traceWriter");
			}
			if (exception == null)
			{
				throw global::System.Web.Http.Error.ArgumentNull("exception");
			}
			if (messageFormat == null)
			{
				throw global::System.Web.Http.Error.ArgumentNull("messageFormat");
			}
			traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
			{
				traceRecord.Exception = exception;
				traceRecord.Message = global::System.Web.Http.Error.Format(messageFormat, messageArguments);
			});
		}

		/// <summary>Indicates the trace listeners in the Listeners collection.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="level">The <see cref="T:System.Web.Http.Tracing.TraceLevel" /> of the trace.</param>
		/// <param name="messageFormat">The format of the message.</param>
		/// <param name="messageArguments">The message argument.</param>
		// Token: 0x06000881 RID: 2177 RVA: 0x0001B2EC File Offset: 0x000194EC
		public static void Trace(this ITraceWriter traceWriter, HttpRequestMessage request, string category, TraceLevel level, string messageFormat, params object[] messageArguments)
		{
			if (traceWriter == null)
			{
				throw global::System.Web.Http.Error.ArgumentNull("traceWriter");
			}
			if (messageFormat == null)
			{
				throw global::System.Web.Http.Error.ArgumentNull("messageFormat");
			}
			traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
			{
				traceRecord.Message = global::System.Web.Http.Error.Format(messageFormat, messageArguments);
			});
		}

		/// <summary>Traces both a begin and an end trace around a specified operation.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace.  It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="level">The <see cref="T:System.Web.Http.Tracing.TraceLevel" /> of the trace.</param>
		/// <param name="operatorName">The name of the object performing the operation. It may be null.</param>
		/// <param name="operationName">The name of the operation being performed.  It may be null.</param>
		/// <param name="beginTrace">The <see cref="T:System.Action" /> to invoke prior to performing the operation,  allowing the given <see cref="T:System.Web.Http.Tracing.TraceRecord" /> to be filled in. It may be null.</param>
		/// <param name="execute">An &lt;see cref="T:System.Func`1" /&gt; that returns the <see cref="T:System.Threading.Tasks.Task" /> that will perform the operation.</param>
		/// <param name="endTrace">The <see cref="T:System.Action" /> to invoke after successfully performing the operation, allowing the given <see cref="T:System.Web.Http.Tracing.TraceRecord" /> to be filled in.  It may be null.</param>
		/// <param name="errorTrace">The <see cref="T:System.Action" /> to invoke if an error was encountered performing the operation, allowing the given <see cref="T:System.Web.Http.Tracing.TraceRecord" /> to be filled in. It may be null.</param>
		// Token: 0x06000882 RID: 2178 RVA: 0x0001B3B8 File Offset: 0x000195B8
		public static void TraceBeginEnd(this ITraceWriter traceWriter, HttpRequestMessage request, string category, TraceLevel level, string operatorName, string operationName, Action<TraceRecord> beginTrace, Action execute, Action<TraceRecord> endTrace, Action<TraceRecord> errorTrace)
		{
			if (traceWriter == null)
			{
				throw global::System.Web.Http.Error.ArgumentNull("traceWriter");
			}
			if (execute == null)
			{
				throw global::System.Web.Http.Error.ArgumentNull("execute");
			}
			traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
			{
				traceRecord.Kind = TraceKind.Begin;
				traceRecord.Operator = operatorName;
				traceRecord.Operation = operationName;
				if (beginTrace != null)
				{
					beginTrace(traceRecord);
				}
			});
			try
			{
				execute();
				traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
				{
					traceRecord.Kind = TraceKind.End;
					traceRecord.Operator = operatorName;
					traceRecord.Operation = operationName;
					if (endTrace != null)
					{
						endTrace(traceRecord);
					}
				});
			}
			catch (Exception ex)
			{
				traceWriter.TraceError(ex, request, category, operatorName, operationName, errorTrace);
				throw;
			}
		}

		/// <summary> Traces both a begin and an end trace around a specified operation. </summary>
		/// <returns>The <see cref="T:System.Threading.Tasks.Task" /> returned by the operation.</returns>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="level">The <see cref="T:System.Web.Http.Tracing.TraceLevel" /> of the trace.</param>
		/// <param name="operatorName">The name of the object performing the operation. It may be null.</param>
		/// <param name="operationName">The name of the operation being performed. It may be null.</param>
		/// <param name="beginTrace">The <see cref="T:System.Action" /> to invoke prior to performing the operation, allowing the given <see cref="T:System.Web.Http.Tracing.TraceRecord" /> to be filled in. It may be null.</param>
		/// <param name="execute">An &lt;see cref="T:System.Func`1" /&gt; that returns the <see cref="T:System.Threading.Tasks.Task" /> that will perform the operation.</param>
		/// <param name="endTrace">The <see cref="T:System.Action" /> to invoke after successfully performing the operation, allowing the given <see cref="T:System.Web.Http.Tracing.TraceRecord" /> to be filled in. The result of the completed task will also be passed to this action. This action may be null.</param>
		/// <param name="errorTrace">The <see cref="T:System.Action" /> to invoke if an error was encountered performing the operation, allowing the given <see cref="T:System.Web.Http.Tracing.TraceRecord" /> to be filled in. It may be null.</param>
		/// <typeparam name="TResult">The type of result produced by the <see cref="T:System.Threading.Tasks.Task" />.</typeparam>
		// Token: 0x06000883 RID: 2179 RVA: 0x0001B4AC File Offset: 0x000196AC
		public static Task<TResult> TraceBeginEndAsync<TResult>(this ITraceWriter traceWriter, HttpRequestMessage request, string category, TraceLevel level, string operatorName, string operationName, Action<TraceRecord> beginTrace, Func<Task<TResult>> execute, Action<TraceRecord, TResult> endTrace, Action<TraceRecord> errorTrace)
		{
			if (traceWriter == null)
			{
				throw global::System.Web.Http.Error.ArgumentNull("traceWriter");
			}
			if (execute == null)
			{
				throw global::System.Web.Http.Error.ArgumentNull("execute");
			}
			traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
			{
				traceRecord.Kind = TraceKind.Begin;
				traceRecord.Operator = operatorName;
				traceRecord.Operation = operationName;
				if (beginTrace != null)
				{
					beginTrace(traceRecord);
				}
			});
			Task<TResult> task2;
			try
			{
				Task<TResult> task = execute();
				if (task == null)
				{
					task2 = task;
				}
				else
				{
					task2 = traceWriter.TraceBeginEndAsyncCore<TResult>(request, category, level, operatorName, operationName, endTrace, errorTrace, task);
				}
			}
			catch (Exception ex)
			{
				traceWriter.TraceError(ex, request, category, operatorName, operationName, errorTrace);
				throw;
			}
			return task2;
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x0001B87C File Offset: 0x00019A7C
		private static async Task<TResult> TraceBeginEndAsyncCore<TResult>(this ITraceWriter traceWriter, HttpRequestMessage request, string category, TraceLevel level, string operatorName, string operationName, Action<TraceRecord, TResult> endTrace, Action<TraceRecord> errorTrace, Task<TResult> task)
		{
			TResult result2;
			try
			{
				TResult result = await task;
				traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
				{
					traceRecord.Kind = TraceKind.End;
					traceRecord.Operator = operatorName;
					traceRecord.Operation = operationName;
					if (endTrace != null)
					{
						endTrace(traceRecord, result);
					}
				});
				result2 = result;
			}
			catch (OperationCanceledException)
			{
				traceWriter.Trace(request, category, TraceLevel.Warn, delegate(TraceRecord traceRecord)
				{
					traceRecord.Kind = TraceKind.End;
					traceRecord.Operator = operatorName;
					traceRecord.Operation = operationName;
					traceRecord.Message = SRResources.TraceCancelledMessage;
					if (errorTrace != null)
					{
						errorTrace(traceRecord);
					}
				});
				throw;
			}
			catch (Exception ex)
			{
				traceWriter.TraceError(ex, request, category, operatorName, operationName, errorTrace);
				throw;
			}
			return result2;
		}

		/// <summary> Traces both a begin and an end trace around a specified operation. </summary>
		/// <returns>The <see cref="T:System.Threading.Tasks.Task" /> returned by the operation.</returns>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace.  It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="level">The <see cref="T:System.Web.Http.Tracing.TraceLevel" /> of the trace.</param>
		/// <param name="operatorName">The name of the object performing the operation. It may be null.</param>
		/// <param name="operationName">The name of the operation being performed. It may be null.</param>
		/// <param name="beginTrace">The <see cref="T:System.Action" /> to invoke prior to performing the operation, allowing the given <see cref="T:System.Web.Http.Tracing.TraceRecord" /> to be filled in. It may be null.</param>
		/// <param name="execute">An &lt;see cref="T:System.Func`1" /&gt; that returns the <see cref="T:System.Threading.Tasks.Task" /> that will perform the operation.</param>
		/// <param name="endTrace">The <see cref="T:System.Action" /> to invoke after successfully performing the operation, allowing the given <see cref="T:System.Web.Http.Tracing.TraceRecord" /> to be filled in. It may be null.</param>
		/// <param name="errorTrace">The <see cref="T:System.Action" /> to invoke if an error was encountered performing the operation, allowing the given <see cref="T:System.Web.Http.Tracing.TraceRecord" /> to be filled in. It may be null.</param>
		// Token: 0x06000885 RID: 2181 RVA: 0x0001B944 File Offset: 0x00019B44
		public static Task TraceBeginEndAsync(this ITraceWriter traceWriter, HttpRequestMessage request, string category, TraceLevel level, string operatorName, string operationName, Action<TraceRecord> beginTrace, Func<Task> execute, Action<TraceRecord> endTrace, Action<TraceRecord> errorTrace)
		{
			if (traceWriter == null)
			{
				throw global::System.Web.Http.Error.ArgumentNull("traceWriter");
			}
			if (execute == null)
			{
				throw global::System.Web.Http.Error.ArgumentNull("execute");
			}
			traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
			{
				traceRecord.Kind = TraceKind.Begin;
				traceRecord.Operator = operatorName;
				traceRecord.Operation = operationName;
				if (beginTrace != null)
				{
					beginTrace(traceRecord);
				}
			});
			Task task2;
			try
			{
				Task task = execute();
				if (task == null)
				{
					task2 = task;
				}
				else
				{
					task2 = traceWriter.TraceBeginEndAsyncCore(request, category, level, operatorName, operationName, endTrace, errorTrace, task);
				}
			}
			catch (Exception ex)
			{
				traceWriter.TraceError(ex, request, category, operatorName, operationName, errorTrace);
				throw;
			}
			return task2;
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x0001BCAC File Offset: 0x00019EAC
		private static async Task TraceBeginEndAsyncCore(this ITraceWriter traceWriter, HttpRequestMessage request, string category, TraceLevel level, string operatorName, string operationName, Action<TraceRecord> endTrace, Action<TraceRecord> errorTrace, Task task)
		{
			try
			{
				await task;
				traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
				{
					traceRecord.Kind = TraceKind.End;
					traceRecord.Operator = operatorName;
					traceRecord.Operation = operationName;
					if (endTrace != null)
					{
						endTrace(traceRecord);
					}
				});
			}
			catch (OperationCanceledException)
			{
				traceWriter.Trace(request, category, TraceLevel.Warn, delegate(TraceRecord traceRecord)
				{
					traceRecord.Kind = TraceKind.End;
					traceRecord.Operator = operatorName;
					traceRecord.Operation = operationName;
					traceRecord.Message = SRResources.TraceCancelledMessage;
					if (errorTrace != null)
					{
						errorTrace(traceRecord);
					}
				});
				throw;
			}
			catch (Exception ex)
			{
				traceWriter.TraceError(ex, request, category, operatorName, operationName, errorTrace);
				throw;
			}
		}

		/// <summary>Indicates the warning level of execution.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="messageFormat">The format of the message.</param>
		/// <param name="messageArguments">The message argument.</param>
		// Token: 0x06000887 RID: 2183 RVA: 0x0001BD37 File Offset: 0x00019F37
		public static void Warn(this ITraceWriter traceWriter, HttpRequestMessage request, string category, string messageFormat, params object[] messageArguments)
		{
			traceWriter.Trace(request, category, TraceLevel.Warn, messageFormat, messageArguments);
		}

		/// <summary>Indicates the warning level of execution.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="exception">The error occurred during execution.</param>
		// Token: 0x06000888 RID: 2184 RVA: 0x0001BD45 File Offset: 0x00019F45
		public static void Warn(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception)
		{
			traceWriter.Trace(request, category, TraceLevel.Warn, exception);
		}

		/// <summary>Indicates the warning level of execution.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="exception">The error occurred during execution.</param>
		/// <param name="messageFormat">The format of the message.</param>
		/// <param name="messageArguments">The message argument.</param>
		// Token: 0x06000889 RID: 2185 RVA: 0x0001BD51 File Offset: 0x00019F51
		public static void Warn(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception, string messageFormat, params object[] messageArguments)
		{
			traceWriter.Trace(request, category, TraceLevel.Warn, exception, messageFormat, messageArguments);
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x0001BDC0 File Offset: 0x00019FC0
		private static void TraceError(this ITraceWriter traceWriter, Exception exception, HttpRequestMessage request, string category, string operatorName, string operationName, Action<TraceRecord> errorTrace)
		{
			TraceLevel traceLevel = TraceWriterExceptionMapper.GetMappedTraceLevel(exception) ?? TraceLevel.Error;
			traceWriter.Trace(request, category, traceLevel, delegate(TraceRecord traceRecord)
			{
				traceRecord.Kind = TraceKind.End;
				traceRecord.Operator = operatorName;
				traceRecord.Operation = operationName;
				traceRecord.Exception = exception;
				TraceWriterExceptionMapper.TranslateHttpResponseException(traceRecord);
				if (errorTrace != null)
				{
					errorTrace(traceRecord);
				}
			});
		}
	}
}
