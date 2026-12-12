using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Web.Services.Diagnostics;
using System.Web.Services.Interop;

namespace System.Web.Services.Protocols
{
	// Token: 0x020000EE RID: 238
	internal class RemoteDebugger : INotifySource2
	{
		// Token: 0x1700021A RID: 538
		// (get) Token: 0x060007EC RID: 2028 RVA: 0x0003ADC8 File Offset: 0x00038FC8
		private static object InternalSyncObject
		{
			get
			{
				if (RemoteDebugger.s_InternalSyncObject == null)
				{
					object obj = new object();
					Interlocked.CompareExchange(ref RemoteDebugger.s_InternalSyncObject, obj, null);
				}
				return RemoteDebugger.s_InternalSyncObject;
			}
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x000020FD File Offset: 0x000002FD
		[DebuggerStepThrough]
		[DebuggerHidden]
		internal RemoteDebugger()
		{
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x0003ADF4 File Offset: 0x00038FF4
		~RemoteDebugger()
		{
			this.Close();
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x0003AE20 File Offset: 0x00039020
		internal static bool IsClientCallOutEnabled()
		{
			bool flag = false;
			try
			{
				flag = !CompModSwitches.DisableRemoteDebugging.Enabled && Debugger.IsAttached && RemoteDebugger.Connection != null;
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
				{
					throw;
				}
				if (Tracing.On)
				{
					Tracing.ExceptionCatch(TraceEventType.Warning, typeof(RemoteDebugger), "IsClientCallOutEnabled", ex);
				}
			}
			return flag;
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x0003AE9C File Offset: 0x0003909C
		internal static bool IsServerCallInEnabled(ServerProtocol protocol, out string stringBuffer)
		{
			stringBuffer = null;
			bool flag = false;
			try
			{
				if (CompModSwitches.DisableRemoteDebugging.Enabled)
				{
					return false;
				}
				flag = protocol.Context.IsDebuggingEnabled && RemoteDebugger.Connection != null;
				if (flag)
				{
					stringBuffer = protocol.Request.Headers[RemoteDebugger.debuggerHeader];
					flag = stringBuffer != null && stringBuffer.Length > 0;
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
					Tracing.ExceptionCatch(TraceEventType.Warning, typeof(RemoteDebugger), "IsServerCallInEnabled", ex);
				}
				flag = false;
			}
			return flag;
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x060007F1 RID: 2033 RVA: 0x0003AF58 File Offset: 0x00039158
		private static INotifyConnection2 Connection
		{
			get
			{
				if (RemoteDebugger.connection == null && RemoteDebugger.getConnection)
				{
					object internalSyncObject = RemoteDebugger.InternalSyncObject;
					lock (internalSyncObject)
					{
						if (RemoteDebugger.connection == null)
						{
							AppDomain.CurrentDomain.DomainUnload += RemoteDebugger.OnAppDomainUnload;
							AppDomain.CurrentDomain.ProcessExit += RemoteDebugger.OnProcessExit;
							TraceMethod traceMethod = (Tracing.On ? new TraceMethod(typeof(RemoteDebugger), "get_Connection", new object[0]) : null);
							if (Tracing.On)
							{
								Tracing.Enter("RemoteDebugger", traceMethod);
							}
							object obj;
							int num = UnsafeNativeMethods.CoCreateInstance(ref RemoteDebugger.IID_NotifyConnectionClassGuid, null, 1, ref RemoteDebugger.IID_NotifyConnection2Guid, out obj);
							if (Tracing.On)
							{
								Tracing.Exit("RemoteDebugger", traceMethod);
							}
							if (num >= 0)
							{
								RemoteDebugger.connection = (INotifyConnection2)obj;
							}
							else
							{
								RemoteDebugger.connection = null;
							}
						}
						RemoteDebugger.getConnection = false;
					}
				}
				return RemoteDebugger.connection;
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x060007F2 RID: 2034 RVA: 0x0003B05C File Offset: 0x0003925C
		private INotifySink2 NotifySink
		{
			get
			{
				if (this.notifySink == null && RemoteDebugger.Connection != null)
				{
					TraceMethod traceMethod = (Tracing.On ? new TraceMethod(this, "get_NotifySink", new object[0]) : null);
					if (Tracing.On)
					{
						Tracing.Enter("RemoteDebugger", traceMethod);
					}
					this.notifySink = UnsafeNativeMethods.RegisterNotifySource(RemoteDebugger.Connection, this);
					if (Tracing.On)
					{
						Tracing.Exit("RemoteDebugger", traceMethod);
					}
				}
				return this.notifySink;
			}
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x0003B0D0 File Offset: 0x000392D0
		private static void CloseSharedResources()
		{
			if (RemoteDebugger.connection != null)
			{
				object internalSyncObject = RemoteDebugger.InternalSyncObject;
				lock (internalSyncObject)
				{
					if (RemoteDebugger.connection != null)
					{
						TraceMethod traceMethod = (Tracing.On ? new TraceMethod(typeof(RemoteDebugger), "CloseSharedResources", new object[0]) : null);
						if (Tracing.On)
						{
							Tracing.Enter("RemoteDebugger", traceMethod);
						}
						try
						{
							Marshal.ReleaseComObject(RemoteDebugger.connection);
						}
						catch (Exception ex)
						{
							if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
							{
								throw;
							}
							if (Tracing.On)
							{
								Tracing.ExceptionCatch(TraceEventType.Warning, typeof(RemoteDebugger), "CloseSharedResources", ex);
							}
						}
						if (Tracing.On)
						{
							Tracing.Exit("RemoteDebugger", traceMethod);
						}
						RemoteDebugger.connection = null;
					}
				}
			}
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x0003B1C4 File Offset: 0x000393C4
		private void Close()
		{
			if (this.notifySink != null && RemoteDebugger.connection != null)
			{
				object internalSyncObject = RemoteDebugger.InternalSyncObject;
				lock (internalSyncObject)
				{
					if (this.notifySink != null && RemoteDebugger.connection != null)
					{
						TraceMethod traceMethod = (Tracing.On ? new TraceMethod(this, "Close", new object[0]) : null);
						if (Tracing.On)
						{
							Tracing.Enter("RemoteDebugger", traceMethod);
						}
						try
						{
							UnsafeNativeMethods.UnregisterNotifySource(RemoteDebugger.connection, this);
						}
						catch (Exception ex)
						{
							if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
							{
								throw;
							}
							if (Tracing.On)
							{
								Tracing.ExceptionCatch(TraceEventType.Warning, traceMethod, ex);
							}
						}
						if (Tracing.On)
						{
							Tracing.Exit("RemoteDebugger", traceMethod);
						}
						this.notifySink = null;
					}
				}
			}
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x0003B2B8 File Offset: 0x000394B8
		[DebuggerStepThrough]
		[DebuggerHidden]
		internal void NotifyClientCallOut(WebRequest request)
		{
			try
			{
				if (this.NotifySink != null)
				{
					int num = 0;
					CallId callId = new CallId(null, 0, (IntPtr)0, 0L, null, request.RequestUri.Host);
					TraceMethod traceMethod = (Tracing.On ? new TraceMethod(this, "NotifyClientCallOut", new object[0]) : null);
					if (Tracing.On)
					{
						Tracing.Enter("RemoteDebugger", traceMethod);
					}
					IntPtr intPtr;
					UnsafeNativeMethods.OnSyncCallOut(this.NotifySink, callId, out intPtr, ref num);
					if (Tracing.On)
					{
						Tracing.Exit("RemoteDebugger", traceMethod);
					}
					if (!(intPtr == IntPtr.Zero))
					{
						byte[] array = null;
						try
						{
							array = new byte[num];
							Marshal.Copy(intPtr, array, 0, num);
						}
						finally
						{
							Marshal.FreeCoTaskMem(intPtr);
						}
						string text = Convert.ToBase64String(array);
						request.Headers.Add(RemoteDebugger.debuggerHeader, text);
					}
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
					Tracing.ExceptionCatch(TraceEventType.Warning, typeof(RemoteDebugger), "NotifyClientCallOut", ex);
				}
			}
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x0003B3E8 File Offset: 0x000395E8
		[DebuggerStepThrough]
		[DebuggerHidden]
		internal void NotifyClientCallReturn(WebResponse response)
		{
			try
			{
				if (this.NotifySink == null)
				{
					return;
				}
				byte[] array = new byte[0];
				if (response != null)
				{
					string text = response.Headers[RemoteDebugger.debuggerHeader];
					if (text != null && text.Length != 0)
					{
						array = Convert.FromBase64String(text);
					}
				}
				CallId callId = new CallId(null, 0, (IntPtr)0, 0L, null, null);
				TraceMethod traceMethod = (Tracing.On ? new TraceMethod(this, "NotifyClientCallReturn", new object[0]) : null);
				if (Tracing.On)
				{
					Tracing.Enter("RemoteDebugger", traceMethod);
				}
				UnsafeNativeMethods.OnSyncCallReturn(this.NotifySink, callId, array, array.Length);
				if (Tracing.On)
				{
					Tracing.Exit("RemoteDebugger", traceMethod);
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
					Tracing.ExceptionCatch(TraceEventType.Warning, typeof(RemoteDebugger), "NotifyClientCallReturn", ex);
				}
			}
			this.Close();
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x0003B4EC File Offset: 0x000396EC
		[DebuggerStepThrough]
		[DebuggerHidden]
		internal void NotifyServerCallEnter(ServerProtocol protocol, string stringBuffer)
		{
			try
			{
				if (this.NotifySink != null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append(protocol.Type.FullName);
					stringBuilder.Append('.');
					stringBuilder.Append(protocol.MethodInfo.Name);
					stringBuilder.Append('(');
					ParameterInfo[] parameters = protocol.MethodInfo.Parameters;
					for (int i = 0; i < parameters.Length; i++)
					{
						if (i != 0)
						{
							stringBuilder.Append(',');
						}
						stringBuilder.Append(parameters[i].ParameterType.FullName);
					}
					stringBuilder.Append(')');
					byte[] array = Convert.FromBase64String(stringBuffer);
					CallId callId = new CallId(null, 0, (IntPtr)0, 0L, stringBuilder.ToString(), null);
					TraceMethod traceMethod = (Tracing.On ? new TraceMethod(this, "NotifyServerCallEnter", new object[0]) : null);
					if (Tracing.On)
					{
						Tracing.Enter("RemoteDebugger", traceMethod);
					}
					UnsafeNativeMethods.OnSyncCallEnter(this.NotifySink, callId, array, array.Length);
					if (Tracing.On)
					{
						Tracing.Exit("RemoteDebugger", traceMethod);
					}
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
					Tracing.ExceptionCatch(TraceEventType.Warning, typeof(RemoteDebugger), "NotifyServerCallEnter", ex);
				}
			}
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x0003B65C File Offset: 0x0003985C
		[DebuggerStepThrough]
		[DebuggerHidden]
		internal void NotifyServerCallExit(HttpResponse response)
		{
			try
			{
				if (this.NotifySink == null)
				{
					return;
				}
				int num = 0;
				CallId callId = new CallId(null, 0, (IntPtr)0, 0L, null, null);
				TraceMethod traceMethod = (Tracing.On ? new TraceMethod(this, "NotifyServerCallExit", new object[0]) : null);
				if (Tracing.On)
				{
					Tracing.Enter("RemoteDebugger", traceMethod);
				}
				IntPtr intPtr;
				UnsafeNativeMethods.OnSyncCallExit(this.NotifySink, callId, out intPtr, ref num);
				if (Tracing.On)
				{
					Tracing.Exit("RemoteDebugger", traceMethod);
				}
				if (intPtr == IntPtr.Zero)
				{
					return;
				}
				byte[] array = null;
				try
				{
					array = new byte[num];
					Marshal.Copy(intPtr, array, 0, num);
				}
				finally
				{
					Marshal.FreeCoTaskMem(intPtr);
				}
				string text = Convert.ToBase64String(array);
				response.AddHeader(RemoteDebugger.debuggerHeader, text);
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
				{
					throw;
				}
				if (Tracing.On)
				{
					Tracing.ExceptionCatch(TraceEventType.Warning, typeof(RemoteDebugger), "NotifyServerCallExit", ex);
				}
			}
			this.Close();
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x0003B784 File Offset: 0x00039984
		private static void OnAppDomainUnload(object sender, EventArgs args)
		{
			RemoteDebugger.CloseSharedResources();
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x0003B784 File Offset: 0x00039984
		private static void OnProcessExit(object sender, EventArgs args)
		{
			RemoteDebugger.CloseSharedResources();
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x0003B78B File Offset: 0x0003998B
		void INotifySource2.SetNotifyFilter(NotifyFilter in_NotifyFilter, UserThread in_pUserThreadFilter)
		{
			this.notifyFilter = in_NotifyFilter;
			this.userThread = in_pUserThreadFilter;
		}

		// Token: 0x04000521 RID: 1313
		private static INotifyConnection2 connection;

		// Token: 0x04000522 RID: 1314
		private static bool getConnection = true;

		// Token: 0x04000523 RID: 1315
		private INotifySink2 notifySink;

		// Token: 0x04000524 RID: 1316
		private NotifyFilter notifyFilter;

		// Token: 0x04000525 RID: 1317
		private UserThread userThread;

		// Token: 0x04000526 RID: 1318
		private const int INPROC_SERVER = 1;

		// Token: 0x04000527 RID: 1319
		private static Guid IID_NotifyConnectionClassGuid = new Guid("12A5B9F0-7A1C-4fcb-8163-160A30F519B5");

		// Token: 0x04000528 RID: 1320
		private static Guid IID_NotifyConnection2Guid = new Guid("1AF04045-6659-4aaa-9F4B-2741AC56224B");

		// Token: 0x04000529 RID: 1321
		private static string debuggerHeader = "VsDebuggerCausalityData";

		// Token: 0x0400052A RID: 1322
		private static object s_InternalSyncObject;
	}
}
