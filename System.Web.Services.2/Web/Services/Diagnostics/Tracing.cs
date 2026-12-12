using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Text;
using System.Threading;
using System.Web.Services.Protocols;
using System.Xml.Serialization;

namespace System.Web.Services.Diagnostics
{
	// Token: 0x02000029 RID: 41
	internal static class Tracing
	{
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00004F0C File Offset: 0x0000310C
		private static object InternalSyncObject
		{
			get
			{
				if (Tracing.internalSyncObject == null)
				{
					object obj = new object();
					Interlocked.CompareExchange(ref Tracing.internalSyncObject, obj, null);
				}
				return Tracing.internalSyncObject;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00004F38 File Offset: 0x00003138
		internal static bool On
		{
			get
			{
				if (!Tracing.tracingInitialized)
				{
					Tracing.InitializeLogging();
				}
				return Tracing.tracingEnabled;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000120 RID: 288 RVA: 0x00004F4B File Offset: 0x0000314B
		internal static bool IsVerbose
		{
			get
			{
				return Tracing.ValidateSettings(Tracing.Asmx, TraceEventType.Verbose);
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00004F59 File Offset: 0x00003159
		internal static TraceSource Asmx
		{
			get
			{
				if (!Tracing.tracingInitialized)
				{
					Tracing.InitializeLogging();
				}
				if (!Tracing.tracingEnabled)
				{
					return null;
				}
				return Tracing.asmxTraceSource;
			}
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00004F78 File Offset: 0x00003178
		private static void InitializeLogging()
		{
			object obj = Tracing.InternalSyncObject;
			lock (obj)
			{
				if (!Tracing.tracingInitialized)
				{
					bool flag2 = false;
					Tracing.asmxTraceSource = new TraceSource("System.Web.Services.Asmx");
					if (Tracing.asmxTraceSource.Switch.ShouldTrace(TraceEventType.Critical))
					{
						flag2 = true;
						AppDomain currentDomain = AppDomain.CurrentDomain;
						currentDomain.UnhandledException += Tracing.UnhandledExceptionHandler;
						currentDomain.DomainUnload += Tracing.AppDomainUnloadEvent;
						currentDomain.ProcessExit += Tracing.ProcessExitEvent;
					}
					Tracing.tracingEnabled = flag2;
					Tracing.tracingInitialized = true;
				}
			}
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00005028 File Offset: 0x00003228
		private static void Close()
		{
			if (Tracing.asmxTraceSource != null)
			{
				Tracing.asmxTraceSource.Close();
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0000503C File Offset: 0x0000323C
		private static void UnhandledExceptionHandler(object sender, UnhandledExceptionEventArgs args)
		{
			Exception ex = (Exception)args.ExceptionObject;
			Tracing.ExceptionCatch(TraceEventType.Error, sender, "UnhandledExceptionHandler", ex);
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00005063 File Offset: 0x00003263
		private static void ProcessExitEvent(object sender, EventArgs e)
		{
			Tracing.Close();
			Tracing.appDomainShutdown = true;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00005063 File Offset: 0x00003263
		private static void AppDomainUnloadEvent(object sender, EventArgs e)
		{
			Tracing.Close();
			Tracing.appDomainShutdown = true;
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00005070 File Offset: 0x00003270
		private static bool ValidateSettings(TraceSource traceSource, TraceEventType traceLevel)
		{
			if (!Tracing.tracingEnabled)
			{
				return false;
			}
			if (!Tracing.tracingInitialized)
			{
				Tracing.InitializeLogging();
			}
			return traceSource != null && traceSource.Switch.ShouldTrace(traceLevel) && !Tracing.appDomainShutdown;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x000050A4 File Offset: 0x000032A4
		internal static void Information(string format, params object[] args)
		{
			if (!Tracing.ValidateSettings(Tracing.Asmx, TraceEventType.Information))
			{
				return;
			}
			Tracing.TraceEvent(TraceEventType.Information, Res.GetString(format, args));
		}

		// Token: 0x06000129 RID: 297 RVA: 0x000050C1 File Offset: 0x000032C1
		private static void TraceEvent(TraceEventType eventType, string format)
		{
			Tracing.Asmx.TraceEvent(eventType, 0, format);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x000050D0 File Offset: 0x000032D0
		internal static Exception ExceptionThrow(TraceMethod method, Exception e)
		{
			return Tracing.ExceptionThrow(TraceEventType.Error, method, e);
		}

		// Token: 0x0600012B RID: 299 RVA: 0x000050DC File Offset: 0x000032DC
		internal static Exception ExceptionThrow(TraceEventType eventType, TraceMethod method, Exception e)
		{
			if (!Tracing.ValidateSettings(Tracing.Asmx, eventType))
			{
				return e;
			}
			Tracing.TraceEvent(eventType, Res.GetString("TraceExceptionThrown", new object[]
			{
				method.ToString(),
				e.GetType(),
				e.Message
			}));
			Tracing.StackTrace(eventType, e);
			return e;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00005131 File Offset: 0x00003331
		internal static Exception ExceptionCatch(TraceMethod method, Exception e)
		{
			return Tracing.ExceptionCatch(TraceEventType.Error, method, e);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0000513C File Offset: 0x0000333C
		internal static Exception ExceptionCatch(TraceEventType eventType, TraceMethod method, Exception e)
		{
			if (!Tracing.ValidateSettings(Tracing.Asmx, eventType))
			{
				return e;
			}
			Tracing.TraceEvent(eventType, Res.GetString("TraceExceptionCought", new object[]
			{
				method,
				e.GetType(),
				e.Message
			}));
			Tracing.StackTrace(eventType, e);
			return e;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0000518C File Offset: 0x0000338C
		internal static Exception ExceptionCatch(TraceEventType eventType, object target, string method, Exception e)
		{
			if (!Tracing.ValidateSettings(Tracing.Asmx, eventType))
			{
				return e;
			}
			Tracing.TraceEvent(eventType, Res.GetString("TraceExceptionCought", new object[]
			{
				TraceMethod.MethodId(target, method),
				e.GetType(),
				e.Message
			}));
			Tracing.StackTrace(eventType, e);
			return e;
		}

		// Token: 0x0600012F RID: 303 RVA: 0x000051E4 File Offset: 0x000033E4
		internal static Exception ExceptionIgnore(TraceEventType eventType, TraceMethod method, Exception e)
		{
			if (!Tracing.ValidateSettings(Tracing.Asmx, eventType))
			{
				return e;
			}
			Tracing.TraceEvent(eventType, Res.GetString("TraceExceptionIgnored", new object[]
			{
				method,
				e.GetType(),
				e.Message
			}));
			Tracing.StackTrace(eventType, e);
			return e;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00005234 File Offset: 0x00003434
		private static void StackTrace(TraceEventType eventType, Exception e)
		{
			if (Tracing.IsVerbose && !string.IsNullOrEmpty(e.StackTrace))
			{
				Tracing.TraceEvent(eventType, Res.GetString("TraceExceptionDetails", new object[] { e.ToString() }));
			}
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00005269 File Offset: 0x00003469
		internal static string TraceId(string id)
		{
			return Res.GetString(id);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00005274 File Offset: 0x00003474
		private static string GetHostByAddress(string ipAddress)
		{
			string text;
			try
			{
				text = Dns.GetHostByAddress(ipAddress).HostName;
			}
			catch
			{
				text = null;
			}
			return text;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x000052A8 File Offset: 0x000034A8
		internal static List<string> Details(HttpRequest request)
		{
			if (request == null)
			{
				return null;
			}
			List<string> list = new List<string>();
			list.Add(Res.GetString("TraceUserHostAddress", new object[] { request.UserHostAddress }));
			string text = ((request.UserHostAddress == request.UserHostName) ? Tracing.GetHostByAddress(request.UserHostAddress) : request.UserHostName);
			if (!string.IsNullOrEmpty(text))
			{
				list.Add(Res.GetString("TraceUserHostName", new object[] { text }));
			}
			list.Add(Res.GetString("TraceUrl", new object[] { request.HttpMethod, request.Url }));
			if (request.UrlReferrer != null)
			{
				list.Add(Res.GetString("TraceUrlReferrer", new object[] { request.UrlReferrer }));
			}
			return list;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00005380 File Offset: 0x00003580
		internal static void Enter(string callId, TraceMethod caller)
		{
			Tracing.Enter(callId, caller, null, null);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000538B File Offset: 0x0000358B
		internal static void Enter(string callId, TraceMethod caller, List<string> details)
		{
			Tracing.Enter(callId, caller, null, details);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00005396 File Offset: 0x00003596
		internal static void Enter(string callId, TraceMethod caller, TraceMethod callDetails)
		{
			Tracing.Enter(callId, caller, callDetails, null);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x000053A4 File Offset: 0x000035A4
		internal static void Enter(string callId, TraceMethod caller, TraceMethod callDetails, List<string> details)
		{
			if (!Tracing.ValidateSettings(Tracing.Asmx, TraceEventType.Information))
			{
				return;
			}
			string text = ((callDetails == null) ? Res.GetString("TraceCallEnter", new object[] { callId, caller }) : Res.GetString("TraceCallEnterDetails", new object[] { callId, caller, callDetails }));
			if (details != null && details.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder(text);
				foreach (string text2 in details)
				{
					stringBuilder.Append(Environment.NewLine);
					stringBuilder.Append("    ");
					stringBuilder.Append(text2);
				}
				text = stringBuilder.ToString();
			}
			Tracing.TraceEvent(TraceEventType.Information, text);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00005474 File Offset: 0x00003674
		internal static XmlDeserializationEvents GetDeserializationEvents()
		{
			return new XmlDeserializationEvents
			{
				OnUnknownElement = new XmlElementEventHandler(Tracing.OnUnknownElement),
				OnUnknownAttribute = new XmlAttributeEventHandler(Tracing.OnUnknownAttribute)
			};
		}

		// Token: 0x06000139 RID: 313 RVA: 0x000054B0 File Offset: 0x000036B0
		internal static void Exit(string callId, TraceMethod caller)
		{
			if (!Tracing.ValidateSettings(Tracing.Asmx, TraceEventType.Information))
			{
				return;
			}
			Tracing.TraceEvent(TraceEventType.Information, Res.GetString("TraceCallExit", new object[] { callId, caller }));
		}

		// Token: 0x0600013A RID: 314 RVA: 0x000054E0 File Offset: 0x000036E0
		internal static void OnUnknownElement(object sender, XmlElementEventArgs e)
		{
			if (!Tracing.ValidateSettings(Tracing.Asmx, TraceEventType.Warning))
			{
				return;
			}
			if (e.Element == null)
			{
				return;
			}
			string text = RuntimeUtils.ElementString(e.Element);
			string text2 = ((e.ExpectedElements == null) ? "WebUnknownElement" : ((e.ExpectedElements.Length == 0) ? "WebUnknownElement1" : "WebUnknownElement2"));
			Tracing.TraceEvent(TraceEventType.Warning, Res.GetString(text2, new object[] { text, e.ExpectedElements }));
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00005558 File Offset: 0x00003758
		internal static void OnUnknownAttribute(object sender, XmlAttributeEventArgs e)
		{
			if (!Tracing.ValidateSettings(Tracing.Asmx, TraceEventType.Warning))
			{
				return;
			}
			if (e.Attr == null)
			{
				return;
			}
			if (RuntimeUtils.IsKnownNamespace(e.Attr.NamespaceURI))
			{
				return;
			}
			string text = ((e.ExpectedAttributes == null) ? "WebUnknownAttribute" : ((e.ExpectedAttributes.Length == 0) ? "WebUnknownAttribute2" : "WebUnknownAttribute3"));
			Tracing.TraceEvent(TraceEventType.Warning, Res.GetString(text, new object[]
			{
				e.Attr.Name,
				e.Attr.Value,
				e.ExpectedAttributes
			}));
		}

		// Token: 0x04000240 RID: 576
		private static bool tracingEnabled = true;

		// Token: 0x04000241 RID: 577
		private static bool tracingInitialized;

		// Token: 0x04000242 RID: 578
		private static bool appDomainShutdown;

		// Token: 0x04000243 RID: 579
		private const string TraceSourceAsmx = "System.Web.Services.Asmx";

		// Token: 0x04000244 RID: 580
		private static TraceSource asmxTraceSource;

		// Token: 0x04000245 RID: 581
		private static object internalSyncObject;
	}
}
