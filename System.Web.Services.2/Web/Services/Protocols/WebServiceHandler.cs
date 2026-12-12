using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Web.Services.Diagnostics;
using System.Web.Util;

namespace System.Web.Services.Protocols
{
	// Token: 0x02000124 RID: 292
	internal class WebServiceHandler
	{
		// Token: 0x060009E2 RID: 2530 RVA: 0x00044509 File Offset: 0x00042709
		internal WebServiceHandler(ServerProtocol protocol)
		{
			this.protocol = protocol;
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x0000722D File Offset: 0x0000542D
		private static void TraceFlush()
		{
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x00044518 File Offset: 0x00042718
		private void PrepareContext()
		{
			this.exception = null;
			this.wroteException = false;
			this.asyncCallback = null;
			this.asyncBeginComplete = new ManualResetEvent(false);
			this.asyncCallbackCalls = 0;
			if (this.protocol.IsOneWay)
			{
				return;
			}
			HttpContext context = this.protocol.Context;
			if (context == null)
			{
				return;
			}
			int cacheDuration = this.protocol.MethodAttribute.CacheDuration;
			if (cacheDuration > 0)
			{
				context.Response.Cache.SetCacheability(HttpCacheability.Server);
				context.Response.Cache.SetExpires(DateTime.Now.AddSeconds((double)cacheDuration));
				context.Response.Cache.SetSlidingExpiration(false);
				context.Response.Cache.VaryByHeaders["Content-type"] = true;
				context.Response.Cache.VaryByHeaders["SOAPAction"] = true;
				context.Response.Cache.VaryByParams["*"] = true;
			}
			else
			{
				context.Response.Cache.SetNoServerCaching();
				context.Response.Cache.SetMaxAge(TimeSpan.Zero);
			}
			context.Response.BufferOutput = this.protocol.MethodAttribute.BufferResponse;
			context.Response.ContentType = null;
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x00044664 File Offset: 0x00042864
		private void WriteException(Exception e)
		{
			if (this.wroteException)
			{
				return;
			}
			bool traceVerbose = CompModSwitches.Remote.TraceVerbose;
			if (e is TargetInvocationException)
			{
				bool traceVerbose2 = CompModSwitches.Remote.TraceVerbose;
				e = e.InnerException;
			}
			this.wroteException = this.protocol.WriteException(e, this.protocol.Response.OutputStream);
			if (!this.wroteException)
			{
				throw e;
			}
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x000446CC File Offset: 0x000428CC
		private void Invoke()
		{
			this.PrepareContext();
			this.protocol.CreateServerInstance();
			RemoteDebugger remoteDebugger = null;
			string text;
			if (!this.protocol.IsOneWay && RemoteDebugger.IsServerCallInEnabled(this.protocol, out text))
			{
				remoteDebugger = new RemoteDebugger();
				remoteDebugger.NotifyServerCallEnter(this.protocol, text);
			}
			try
			{
				TraceMethod traceMethod = (Tracing.On ? new TraceMethod(this, "Invoke", new object[0]) : null);
				TraceMethod traceMethod2 = (Tracing.On ? new TraceMethod(this.protocol.Target, this.protocol.MethodInfo.Name, this.parameters) : null);
				if (Tracing.On)
				{
					Tracing.Enter(this.protocol.MethodInfo.ToString(), traceMethod, traceMethod2);
				}
				object[] array = this.protocol.MethodInfo.Invoke(this.protocol.Target, this.parameters);
				if (Tracing.On)
				{
					Tracing.Exit(this.protocol.MethodInfo.ToString(), traceMethod);
				}
				this.WriteReturns(array);
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
				{
					throw;
				}
				if (Tracing.On)
				{
					Tracing.ExceptionCatch(TraceEventType.Error, this, "Invoke", ex);
				}
				if (!this.protocol.IsOneWay)
				{
					this.WriteException(ex);
					throw;
				}
			}
			finally
			{
				this.protocol.DisposeServerInstance();
				if (remoteDebugger != null)
				{
					remoteDebugger.NotifyServerCallExit(this.protocol.Response);
				}
			}
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x00044874 File Offset: 0x00042A74
		private void InvokeTransacted()
		{
			Transactions.InvokeTransacted(new TransactedCallback(this.Invoke), this.protocol.MethodAttribute.TransactionOption);
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x00044897 File Offset: 0x00042A97
		private void ThrowInitException()
		{
			this.HandleOneWayException(new Exception(Res.GetString("WebConfigExtensionError"), this.protocol.OnewayInitException), "ThrowInitException");
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x000448BE File Offset: 0x00042ABE
		private void HandleOneWayException(Exception e, string method)
		{
			if (Tracing.On)
			{
				Tracing.ExceptionCatch(TraceEventType.Error, this, string.IsNullOrEmpty(method) ? "HandleOneWayException" : method, e);
			}
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x000448E0 File Offset: 0x00042AE0
		protected void CoreProcessRequest()
		{
			try
			{
				bool transactionEnabled = this.protocol.MethodAttribute.TransactionEnabled;
				if (this.protocol.IsOneWay)
				{
					WorkItemCallback workItemCallback;
					TraceMethod traceMethod;
					if (this.protocol.OnewayInitException != null)
					{
						workItemCallback = new WorkItemCallback(this.ThrowInitException);
						traceMethod = (Tracing.On ? new TraceMethod(this, "ThrowInitException", new object[0]) : null);
					}
					else
					{
						this.parameters = this.protocol.ReadParameters();
						workItemCallback = (transactionEnabled ? new WorkItemCallback(this.OneWayInvokeTransacted) : new WorkItemCallback(this.OneWayInvoke));
						traceMethod = (Tracing.On ? (transactionEnabled ? new TraceMethod(this, "OneWayInvokeTransacted", new object[0]) : new TraceMethod(this, "OneWayInvoke", new object[0])) : null);
					}
					if (Tracing.On)
					{
						Tracing.Information("TracePostWorkItemIn", new object[] { traceMethod });
					}
					WorkItem.Post(workItemCallback);
					if (Tracing.On)
					{
						Tracing.Information("TracePostWorkItemOut", new object[] { traceMethod });
					}
					this.protocol.WriteOneWayResponse();
				}
				else if (transactionEnabled)
				{
					this.parameters = this.protocol.ReadParameters();
					this.InvokeTransacted();
				}
				else
				{
					this.parameters = this.protocol.ReadParameters();
					this.Invoke();
				}
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
				{
					throw;
				}
				if (Tracing.On)
				{
					Tracing.ExceptionCatch(TraceEventType.Error, this, "CoreProcessRequest", ex);
				}
				if (!this.protocol.IsOneWay)
				{
					this.WriteException(ex);
				}
			}
			WebServiceHandler.TraceFlush();
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x00044A90 File Offset: 0x00042C90
		private HttpContext SwitchContext(HttpContext context)
		{
			PartialTrustHelpers.FailIfInPartialTrustOutsideAspNet();
			HttpContext httpContext = HttpContext.Current;
			HttpContext.Current = context;
			return httpContext;
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x00044AB0 File Offset: 0x00042CB0
		private void OneWayInvoke()
		{
			HttpContext httpContext = null;
			if (this.protocol.Context != null)
			{
				httpContext = this.SwitchContext(this.protocol.Context);
			}
			try
			{
				this.Invoke();
			}
			catch (Exception ex)
			{
				this.HandleOneWayException(ex, "OneWayInvoke");
			}
			finally
			{
				if (httpContext != null)
				{
					this.SwitchContext(httpContext);
				}
			}
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x00044B20 File Offset: 0x00042D20
		private void OneWayInvokeTransacted()
		{
			HttpContext httpContext = null;
			if (this.protocol.Context != null)
			{
				httpContext = this.SwitchContext(this.protocol.Context);
			}
			try
			{
				this.InvokeTransacted();
			}
			catch (Exception ex)
			{
				this.HandleOneWayException(ex, "OneWayInvokeTransacted");
			}
			finally
			{
				if (httpContext != null)
				{
					this.SwitchContext(httpContext);
				}
			}
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x00044B90 File Offset: 0x00042D90
		private void Callback(IAsyncResult result)
		{
			if (!result.CompletedSynchronously)
			{
				this.asyncBeginComplete.WaitOne();
			}
			this.DoCallback(result);
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x00044BAD File Offset: 0x00042DAD
		private void DoCallback(IAsyncResult result)
		{
			if (this.asyncCallback != null && Interlocked.Increment(ref this.asyncCallbackCalls) == 1)
			{
				this.asyncCallback(result);
			}
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x00044BD4 File Offset: 0x00042DD4
		protected IAsyncResult BeginCoreProcessRequest(AsyncCallback callback, object asyncState)
		{
			if (this.protocol.MethodAttribute.TransactionEnabled)
			{
				throw new InvalidOperationException(Res.GetString("WebAsyncTransaction"));
			}
			this.parameters = this.protocol.ReadParameters();
			IAsyncResult asyncResult;
			if (this.protocol.IsOneWay)
			{
				TraceMethod traceMethod = (Tracing.On ? new TraceMethod(this, "OneWayAsyncInvoke", new object[0]) : null);
				if (Tracing.On)
				{
					Tracing.Information("TracePostWorkItemIn", new object[] { traceMethod });
				}
				WorkItem.Post(new WorkItemCallback(this.OneWayAsyncInvoke));
				if (Tracing.On)
				{
					Tracing.Information("TracePostWorkItemOut", new object[] { traceMethod });
				}
				asyncResult = new CompletedAsyncResult(asyncState, true);
				if (callback != null)
				{
					callback(asyncResult);
				}
			}
			else
			{
				asyncResult = this.BeginInvoke(callback, asyncState);
			}
			return asyncResult;
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x00044CA4 File Offset: 0x00042EA4
		private void OneWayAsyncInvoke()
		{
			if (this.protocol.OnewayInitException != null)
			{
				this.HandleOneWayException(new Exception(Res.GetString("WebConfigExtensionError"), this.protocol.OnewayInitException), "OneWayAsyncInvoke");
				return;
			}
			HttpContext httpContext = null;
			if (this.protocol.Context != null)
			{
				httpContext = this.SwitchContext(this.protocol.Context);
			}
			try
			{
				this.BeginInvoke(new AsyncCallback(this.OneWayCallback), null);
			}
			catch (Exception ex)
			{
				this.HandleOneWayException(ex, "OneWayAsyncInvoke");
			}
			finally
			{
				if (httpContext != null)
				{
					this.SwitchContext(httpContext);
				}
			}
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x00044D54 File Offset: 0x00042F54
		private IAsyncResult BeginInvoke(AsyncCallback callback, object asyncState)
		{
			IAsyncResult asyncResult;
			try
			{
				this.PrepareContext();
				this.protocol.CreateServerInstance();
				this.asyncCallback = callback;
				TraceMethod traceMethod = (Tracing.On ? new TraceMethod(this, "BeginInvoke", new object[0]) : null);
				TraceMethod traceMethod2 = (Tracing.On ? new TraceMethod(this.protocol.Target, this.protocol.MethodInfo.Name, this.parameters) : null);
				if (Tracing.On)
				{
					Tracing.Enter(this.protocol.MethodInfo.ToString(), traceMethod, traceMethod2);
				}
				asyncResult = this.protocol.MethodInfo.BeginInvoke(this.protocol.Target, this.parameters, new AsyncCallback(this.Callback), asyncState);
				if (Tracing.On)
				{
					Tracing.Enter(this.protocol.MethodInfo.ToString(), traceMethod);
				}
				if (asyncResult == null)
				{
					throw new InvalidOperationException(Res.GetString("WebNullAsyncResultInBegin"));
				}
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
				{
					throw;
				}
				if (Tracing.On)
				{
					Tracing.ExceptionCatch(TraceEventType.Error, this, "BeginInvoke", ex);
				}
				this.exception = ex;
				asyncResult = new CompletedAsyncResult(asyncState, true);
				this.asyncCallback = callback;
				this.DoCallback(asyncResult);
			}
			this.asyncBeginComplete.Set();
			WebServiceHandler.TraceFlush();
			return asyncResult;
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x00044EB8 File Offset: 0x000430B8
		private void OneWayCallback(IAsyncResult asyncResult)
		{
			this.EndInvoke(asyncResult);
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x00044EC1 File Offset: 0x000430C1
		protected void EndCoreProcessRequest(IAsyncResult asyncResult)
		{
			if (asyncResult == null)
			{
				return;
			}
			if (this.protocol.IsOneWay)
			{
				this.protocol.WriteOneWayResponse();
				return;
			}
			this.EndInvoke(asyncResult);
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x00044EE8 File Offset: 0x000430E8
		private void EndInvoke(IAsyncResult asyncResult)
		{
			try
			{
				if (this.exception != null)
				{
					throw this.exception;
				}
				object[] array = this.protocol.MethodInfo.EndInvoke(this.protocol.Target, asyncResult);
				this.WriteReturns(array);
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
				{
					throw;
				}
				if (Tracing.On)
				{
					Tracing.ExceptionCatch(TraceEventType.Error, this, "EndInvoke", ex);
				}
				if (!this.protocol.IsOneWay)
				{
					this.WriteException(ex);
				}
			}
			finally
			{
				this.protocol.DisposeServerInstance();
			}
			WebServiceHandler.TraceFlush();
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x00044FA0 File Offset: 0x000431A0
		private void WriteReturns(object[] returnValues)
		{
			if (this.protocol.IsOneWay)
			{
				return;
			}
			bool bufferResponse = this.protocol.MethodAttribute.BufferResponse;
			Stream stream = this.protocol.Response.OutputStream;
			if (!bufferResponse)
			{
				stream = new BufferedResponseStream(stream, 16384);
				((BufferedResponseStream)stream).FlushEnabled = false;
			}
			this.protocol.WriteReturns(returnValues, stream);
			if (!bufferResponse)
			{
				((BufferedResponseStream)stream).FlushEnabled = true;
				stream.Flush();
			}
		}

		// Token: 0x040005F0 RID: 1520
		private ServerProtocol protocol;

		// Token: 0x040005F1 RID: 1521
		private Exception exception;

		// Token: 0x040005F2 RID: 1522
		private AsyncCallback asyncCallback;

		// Token: 0x040005F3 RID: 1523
		private ManualResetEvent asyncBeginComplete;

		// Token: 0x040005F4 RID: 1524
		private int asyncCallbackCalls;

		// Token: 0x040005F5 RID: 1525
		private bool wroteException;

		// Token: 0x040005F6 RID: 1526
		private object[] parameters;
	}
}
