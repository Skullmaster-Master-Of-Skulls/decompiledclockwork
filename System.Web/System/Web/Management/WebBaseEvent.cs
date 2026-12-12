using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Runtime.Remoting.Messaging;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using System.Web.Caching;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.Util;

namespace System.Web.Management
{
	/// <summary>Defines the base class for the ASP.NET health-monitoring events.</summary>
	// Token: 0x0200018A RID: 394
	public class WebBaseEvent
	{
		// Token: 0x06001524 RID: 5412 RVA: 0x00040BC8 File Offset: 0x0003EDC8
		static WebBaseEvent()
		{
			for (int i = 0; i < WebBaseEvent.s_eventCodeToSystemEventTypeMappings.GetLength(0); i++)
			{
				for (int j = 0; j < WebBaseEvent.s_eventCodeToSystemEventTypeMappings.GetLength(1); j++)
				{
					WebBaseEvent.s_eventCodeToSystemEventTypeMappings[i, j] = WebBaseEvent.SystemEventType.Unknown;
				}
			}
			for (int k = 0; k < WebBaseEvent.s_eventCodeOccurrence.GetLength(0); k++)
			{
				for (int l = 0; l < WebBaseEvent.s_eventCodeOccurrence.GetLength(1); l++)
				{
					WebBaseEvent.s_eventCodeOccurrence[k, l] = 0L;
				}
			}
		}

		// Token: 0x06001525 RID: 5413 RVA: 0x00040C9C File Offset: 0x0003EE9C
		private void Init(string message, object eventSource, int eventCode, int eventDetailCode)
		{
			if (eventCode < 0)
			{
				throw new ArgumentOutOfRangeException("eventCode", SR.GetString("Invalid_eventCode_error"));
			}
			if (eventDetailCode < 0)
			{
				throw new ArgumentOutOfRangeException("eventDetailCode", SR.GetString("Invalid_eventDetailCode_error"));
			}
			this._code = eventCode;
			this._detailCode = eventDetailCode;
			this._source = eventSource;
			this._eventTimeUtc = DateTime.UtcNow;
			this._message = message;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Management.WebBaseEvent" /> class using the supplied parameters.</summary>
		/// <param name="message">The description of the event. </param>
		/// <param name="eventSource">The object that raised the event. </param>
		/// <param name="eventCode">The code associated with the event. When you implement a custom event, the event code must be greater than <see cref="F:System.Web.Management.WebEventCodes.WebExtendedBase" />. </param>
		// Token: 0x06001526 RID: 5414 RVA: 0x00040D04 File Offset: 0x0003EF04
		protected internal WebBaseEvent(string message, object eventSource, int eventCode)
		{
			this.Init(message, eventSource, eventCode, 0);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Management.WebBaseEvent" /> class using the supplied parameters.</summary>
		/// <param name="message">The description of the raised event. </param>
		/// <param name="eventSource">The object that raised the event. </param>
		/// <param name="eventCode">The code associated with the event. When you implement a custom event, the event code must be greater than <see cref="F:System.Web.Management.WebEventCodes.WebExtendedBase" />. </param>
		/// <param name="eventDetailCode">The <see cref="T:System.Web.Management.WebEventCodes" /> value that specifies the detailed identifier for the event.</param>
		// Token: 0x06001527 RID: 5415 RVA: 0x00040D21 File Offset: 0x0003EF21
		protected internal WebBaseEvent(string message, object eventSource, int eventCode, int eventDetailCode)
		{
			this.Init(message, eventSource, eventCode, eventDetailCode);
		}

		// Token: 0x06001528 RID: 5416 RVA: 0x00040D3F File Offset: 0x0003EF3F
		internal WebBaseEvent()
		{
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x06001529 RID: 5417 RVA: 0x00040D52 File Offset: 0x0003EF52
		internal bool IsSystemEvent
		{
			get
			{
				return this._code < 100000;
			}
		}

		/// <summary>Gets the time when the event was raised.</summary>
		/// <returns>The time that the event was raised.</returns>
		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x0600152A RID: 5418 RVA: 0x00040D61 File Offset: 0x0003EF61
		public DateTime EventTime
		{
			get
			{
				return this._eventTimeUtc.ToLocalTime();
			}
		}

		/// <summary>Gets the time when the event was raised.</summary>
		/// <returns>The time of the event in Coordinated Universal Time (UTC) format.</returns>
		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x0600152B RID: 5419 RVA: 0x00040D6E File Offset: 0x0003EF6E
		public DateTime EventTimeUtc
		{
			get
			{
				return this._eventTimeUtc;
			}
		}

		/// <summary>Gets the message that describes the event.</summary>
		/// <returns>The description of the event.</returns>
		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x0600152C RID: 5420 RVA: 0x00040D76 File Offset: 0x0003EF76
		public string Message
		{
			get
			{
				return this._message;
			}
		}

		/// <summary>Gets the object that raises the event.</summary>
		/// <returns>The object that raised the event.</returns>
		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x0600152D RID: 5421 RVA: 0x00040D7E File Offset: 0x0003EF7E
		public object EventSource
		{
			get
			{
				return this._source;
			}
		}

		/// <summary>Gets the number of times the event has been raised by the application.</summary>
		/// <returns>The number of times the event has been raised.</returns>
		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x0600152E RID: 5422 RVA: 0x00040D86 File Offset: 0x0003EF86
		public long EventSequence
		{
			get
			{
				return this._sequenceNumber;
			}
		}

		/// <summary>Gets a counter that represents the number of times the event has occurred.</summary>
		/// <returns>A counter that represents the number of times the event has occurred.</returns>
		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x0600152F RID: 5423 RVA: 0x00040D8E File Offset: 0x0003EF8E
		public long EventOccurrence
		{
			get
			{
				return this._occurrenceNumber;
			}
		}

		/// <summary>Gets the code value associated with the event.</summary>
		/// <returns>One of the <see cref="T:System.Web.Management.WebEventCodes" /> values.</returns>
		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06001530 RID: 5424 RVA: 0x00040D96 File Offset: 0x0003EF96
		public int EventCode
		{
			get
			{
				return this._code;
			}
		}

		/// <summary>Gets the event detail code.</summary>
		/// <returns>The <see cref="T:System.Web.Management.WebEventCodes" /> value that specifies the detailed identifier for the event.</returns>
		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x06001531 RID: 5425 RVA: 0x00040D9E File Offset: 0x0003EF9E
		public int EventDetailCode
		{
			get
			{
				return this._detailCode;
			}
		}

		/// <summary>Gets the identifier associated with the event.</summary>
		/// <returns>The identifier associated with the event.</returns>
		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06001532 RID: 5426 RVA: 0x00040DA8 File Offset: 0x0003EFA8
		public Guid EventID
		{
			get
			{
				if (this._id == Guid.Empty)
				{
					lock (this)
					{
						if (this._id == Guid.Empty)
						{
							this._id = Guid.NewGuid();
						}
					}
				}
				return this._id;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.Management.WebApplicationInformation" /> object that contains information about the current application being monitored.</summary>
		/// <returns>A <see cref="T:System.Web.Management.WebApplicationInformation" /> object that contains information about the application being monitored.</returns>
		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06001533 RID: 5427 RVA: 0x00040E14 File Offset: 0x0003F014
		public static WebApplicationInformation ApplicationInformation
		{
			get
			{
				return WebBaseEvent.s_applicationInfo;
			}
		}

		// Token: 0x06001534 RID: 5428 RVA: 0x00040E1C File Offset: 0x0003F01C
		internal virtual void FormatToString(WebEventFormatter formatter, bool includeAppInfo)
		{
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_code", this.EventCode.ToString(CultureInfo.InstalledUICulture)));
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_message", this.Message));
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_time", this.EventTime.ToString(CultureInfo.InstalledUICulture)));
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_time_Utc", this.EventTimeUtc.ToString(CultureInfo.InstalledUICulture)));
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_id", this.EventID.ToString("N", CultureInfo.InstalledUICulture)));
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_sequence", this.EventSequence.ToString(CultureInfo.InstalledUICulture)));
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_occurrence", this.EventOccurrence.ToString(CultureInfo.InstalledUICulture)));
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_detail_code", this.EventDetailCode.ToString(CultureInfo.InstalledUICulture)));
			if (includeAppInfo)
			{
				formatter.AppendLine(string.Empty);
				formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_application_information"));
				formatter.IndentationLevel++;
				WebBaseEvent.ApplicationInformation.FormatToString(formatter);
				formatter.IndentationLevel--;
			}
		}

		/// <summary>Formats event information for display purposes.</summary>
		/// <returns>The event information.</returns>
		// Token: 0x06001535 RID: 5429 RVA: 0x00040F7E File Offset: 0x0003F17E
		public override string ToString()
		{
			return this.ToString(true, true);
		}

		/// <summary>Formats event information for display purposes.</summary>
		/// <param name="includeAppInfo">
		///       <see langword="true" /> if standard application information must be displayed as part of the event information; otherwise, <see langword="false" />. </param>
		/// <param name="includeCustomEventDetails">
		///       <see langword="true" /> if custom information must be displayed as part of the event information; otherwise, <see langword="false" />.</param>
		/// <returns>The event information.</returns>
		// Token: 0x06001536 RID: 5430 RVA: 0x00040F88 File Offset: 0x0003F188
		public virtual string ToString(bool includeAppInfo, bool includeCustomEventDetails)
		{
			WebEventFormatter webEventFormatter = new WebEventFormatter();
			this.FormatToString(webEventFormatter, includeAppInfo);
			if (!this.IsSystemEvent && includeCustomEventDetails)
			{
				webEventFormatter.AppendLine(string.Empty);
				webEventFormatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_custom_event_details"));
				webEventFormatter.IndentationLevel++;
				this.FormatCustomEventDetails(webEventFormatter);
				webEventFormatter.IndentationLevel--;
			}
			return webEventFormatter.ToString();
		}

		/// <summary>Provides standard formatting of the event information.</summary>
		/// <param name="formatter">A <see cref="T:System.Web.Management.WebEventFormatter" /> object that contains the formatted event information.</param>
		// Token: 0x06001537 RID: 5431 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void FormatCustomEventDetails(WebEventFormatter formatter)
		{
		}

		// Token: 0x06001538 RID: 5432 RVA: 0x00040FF4 File Offset: 0x0003F1F4
		internal int InferEtwTraceVerbosity()
		{
			switch (WebBaseEvent.WebEventTypeFromWebEvent(this))
			{
			case WebEventType.WEBEVENT_BASE_ERROR_EVENT:
			case WebEventType.WEBEVENT_REQUEST_ERROR_EVENT:
			case WebEventType.WEBEVENT_ERROR_EVENT:
			case WebEventType.WEBEVENT_FAILURE_AUDIT_EVENT:
			case WebEventType.WEBEVENT_AUTHENTICATION_FAILURE_AUDIT_EVENT:
			case WebEventType.WEBEVENT_VIEWSTATE_FAILURE_AUDIT_EVENT:
				return 3;
			case WebEventType.WEBEVENT_AUDIT_EVENT:
			case WebEventType.WEBEVENT_SUCCESS_AUDIT_EVENT:
			case WebEventType.WEBEVENT_AUTHENTICATION_SUCCESS_AUDIT_EVENT:
				return 4;
			}
			return 5;
		}

		// Token: 0x06001539 RID: 5433 RVA: 0x00041050 File Offset: 0x0003F250
		internal void DeconstructWebEvent(out int eventType, out int fieldCount, out string[] fieldNames, out int[] fieldTypes, out string[] fieldData)
		{
			List<WebEventFieldData> list = new List<WebEventFieldData>();
			eventType = (int)WebBaseEvent.WebEventTypeFromWebEvent(this);
			this.GenerateFieldsForMarshal(list);
			fieldCount = list.Count;
			fieldNames = new string[fieldCount];
			fieldData = new string[fieldCount];
			fieldTypes = new int[fieldCount];
			for (int i = 0; i < fieldCount; i++)
			{
				fieldNames[i] = list[i].Name;
				fieldData[i] = list[i].Data;
				fieldTypes[i] = (int)list[i].Type;
			}
		}

		// Token: 0x0600153A RID: 5434 RVA: 0x000410D8 File Offset: 0x0003F2D8
		internal virtual void GenerateFieldsForMarshal(List<WebEventFieldData> fields)
		{
			fields.Add(new WebEventFieldData("EventTime", this.EventTimeUtc.ToString(), WebEventFieldType.String));
			fields.Add(new WebEventFieldData("EventID", this.EventID.ToString(), WebEventFieldType.String));
			fields.Add(new WebEventFieldData("EventMessage", this.Message, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("ApplicationDomain", WebBaseEvent.ApplicationInformation.ApplicationDomain, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("TrustLevel", WebBaseEvent.ApplicationInformation.TrustLevel, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("ApplicationVirtualPath", WebBaseEvent.ApplicationInformation.ApplicationVirtualPath, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("ApplicationPath", WebBaseEvent.ApplicationInformation.ApplicationPath, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("MachineName", WebBaseEvent.ApplicationInformation.MachineName, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("EventCode", this.EventCode.ToString(CultureInfo.InstalledUICulture), WebEventFieldType.Int));
			fields.Add(new WebEventFieldData("EventDetailCode", this.EventDetailCode.ToString(CultureInfo.InstalledUICulture), WebEventFieldType.Int));
			fields.Add(new WebEventFieldData("SequenceNumber", this.EventSequence.ToString(CultureInfo.InstalledUICulture), WebEventFieldType.Long));
			fields.Add(new WebEventFieldData("Occurrence", this.EventOccurrence.ToString(CultureInfo.InstalledUICulture), WebEventFieldType.Long));
		}

		// Token: 0x0600153B RID: 5435 RVA: 0x00006164 File Offset: 0x00004364
		internal virtual void PreProcessEventInit()
		{
		}

		// Token: 0x0600153C RID: 5436 RVA: 0x00041258 File Offset: 0x0003F458
		private static void FindEventCode(Exception e, ref int eventCode, ref int eventDetailsCode, ref Exception eStack)
		{
			eventDetailsCode = 0;
			if (e is ConfigurationException)
			{
				eventCode = 3008;
			}
			else if (e is HttpRequestValidationException)
			{
				eventCode = 3003;
			}
			else if (e is HttpCompileException)
			{
				eventCode = 3007;
			}
			else if (e is SecurityException)
			{
				eventCode = 4010;
			}
			else if (e is UnauthorizedAccessException)
			{
				eventCode = 4011;
			}
			else if (e is HttpParseException)
			{
				eventCode = 3006;
			}
			else if (e is HttpException && e.InnerException is ViewStateException)
			{
				ViewStateException ex = (ViewStateException)e.InnerException;
				eventCode = 4009;
				if (ex._macValidationError)
				{
					eventDetailsCode = 50203;
				}
				else
				{
					eventDetailsCode = 50204;
				}
				eStack = ex;
			}
			else if (e is HttpException && ((HttpException)e).WebEventCode != 0)
			{
				eventCode = ((HttpException)e).WebEventCode;
			}
			else if (e.InnerException != null)
			{
				if (eStack == null)
				{
					eStack = e.InnerException;
				}
				WebBaseEvent.FindEventCode(e.InnerException, ref eventCode, ref eventDetailsCode, ref eStack);
			}
			else
			{
				eventCode = 3005;
			}
			if (eStack == null)
			{
				eStack = e;
			}
		}

		// Token: 0x0600153D RID: 5437 RVA: 0x0004137C File Offset: 0x0003F57C
		internal static void RaiseRuntimeError(Exception e, object source)
		{
			if (!HealthMonitoringManager.Enabled)
			{
				return;
			}
			try
			{
				int num = 0;
				int num2 = 0;
				HttpContext httpContext = HttpContext.Current;
				Exception ex = null;
				if (httpContext != null)
				{
					Page page = httpContext.Handler as Page;
					if (page != null && page.IsTransacted && e.GetType() == typeof(HttpException) && e.InnerException != null)
					{
						e = e.InnerException;
					}
				}
				WebBaseEvent.FindEventCode(e, ref num, ref num2, ref ex);
				WebBaseEvent.RaiseSystemEvent(source, num, num2, ex);
			}
			catch
			{
			}
		}

		/// <summary>Used internally to increment performance counters.</summary>
		// Token: 0x0600153E RID: 5438 RVA: 0x0004140C File Offset: 0x0003F60C
		protected internal virtual void IncrementPerfCounters()
		{
			PerfCounters.IncrementCounter(AppPerfCounter.EVENTS_TOTAL);
		}

		// Token: 0x0600153F RID: 5439 RVA: 0x00041418 File Offset: 0x0003F618
		internal void IncrementTotalCounters(int index0, int index1)
		{
			this._sequenceNumber = Interlocked.Increment(ref WebBaseEvent.s_globalSequenceNumber);
			if (index0 != -1)
			{
				this._occurrenceNumber = Interlocked.Increment(ref WebBaseEvent.s_eventCodeOccurrence[index0, index1]);
				return;
			}
			WebBaseEvent.CustomEventCodeOccurrence customEventCodeOccurrence = (WebBaseEvent.CustomEventCodeOccurrence)WebBaseEvent.s_customEventCodeOccurrence[this._code];
			if (customEventCodeOccurrence == null)
			{
				WebBaseEvent.s_lockCustomEventCodeOccurrence.AcquireWriterLock();
				try
				{
					customEventCodeOccurrence = (WebBaseEvent.CustomEventCodeOccurrence)WebBaseEvent.s_customEventCodeOccurrence[this._code];
					if (customEventCodeOccurrence == null)
					{
						customEventCodeOccurrence = new WebBaseEvent.CustomEventCodeOccurrence();
						WebBaseEvent.s_customEventCodeOccurrence[this._code] = customEventCodeOccurrence;
					}
				}
				finally
				{
					WebBaseEvent.s_lockCustomEventCodeOccurrence.ReleaseWriterLock();
				}
			}
			this._occurrenceNumber = Interlocked.Increment(ref customEventCodeOccurrence._occurrence);
		}

		/// <summary>Raises an event by notifying any configured provider that the event has occurred.</summary>
		// Token: 0x06001540 RID: 5440 RVA: 0x000414E4 File Offset: 0x0003F6E4
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Medium)]
		public virtual void Raise()
		{
			WebBaseEvent.Raise(this);
		}

		/// <summary>Raises the specified event by notifying any configured provider that the event has occurred.</summary>
		/// <param name="eventRaised">A <see cref="T:System.Web.Management.WebBaseEvent" /> object. </param>
		/// <exception cref="T:System.Web.HttpException">The <see cref="P:System.Web.Management.WebBaseEvent.EventCode" /> property of <paramref name="eventRaised" /> has a value that is reserved for ASP.NET.</exception>
		// Token: 0x06001541 RID: 5441 RVA: 0x000414EC File Offset: 0x0003F6EC
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Medium)]
		public static void Raise(WebBaseEvent eventRaised)
		{
			if (eventRaised.EventCode < 100000)
			{
				throw new HttpException(SR.GetString("System_eventCode_not_allowed", new object[]
				{
					eventRaised.EventCode.ToString(CultureInfo.CurrentCulture),
					100000.ToString(CultureInfo.CurrentCulture)
				}));
			}
			if (!HealthMonitoringManager.Enabled)
			{
				return;
			}
			WebBaseEvent.RaiseInternal(eventRaised, null, -1, -1);
		}

		// Token: 0x06001542 RID: 5442 RVA: 0x00041558 File Offset: 0x0003F758
		internal static void RaiseInternal(WebBaseEvent eventRaised, ArrayList firingRuleInfos, int index0, int index1)
		{
			bool flag = false;
			bool flag2 = false;
			ProcessImpersonationContext processImpersonationContext = null;
			HttpContext httpContext = HttpContext.Current;
			object data = CallContext.GetData("_WEvtRIP");
			if (data != null && (bool)data)
			{
				return;
			}
			eventRaised.IncrementPerfCounters();
			eventRaised.IncrementTotalCounters(index0, index1);
			if (firingRuleInfos == null)
			{
				HealthMonitoringManager healthMonitoringManager = HealthMonitoringManager.Manager();
				firingRuleInfos = healthMonitoringManager._sectionHelper.FindFiringRuleInfos(eventRaised.GetType(), eventRaised.EventCode);
			}
			if (firingRuleInfos.Count == 0)
			{
				return;
			}
			try
			{
				bool[] array = null;
				if (EtwTrace.IsTraceEnabled(5, 1) && httpContext != null)
				{
					EtwTrace.Trace(EtwTraceType.ETW_TYPE_WEB_EVENT_RAISE_START, httpContext.WorkerRequest, eventRaised.GetType().FullName, eventRaised.EventCode.ToString(CultureInfo.InstalledUICulture), eventRaised.EventDetailCode.ToString(CultureInfo.InstalledUICulture), null);
				}
				try
				{
					foreach (object obj in firingRuleInfos)
					{
						HealthMonitoringSectionHelper.FiringRuleInfo firingRuleInfo = (HealthMonitoringSectionHelper.FiringRuleInfo)obj;
						HealthMonitoringSectionHelper.RuleInfo ruleInfo = firingRuleInfo._ruleInfo;
						RuleFiringRecord ruleFiringRecord = ruleInfo._ruleFiringRecord;
						if (ruleFiringRecord.CheckAndUpdate(eventRaised) && ruleInfo._referencedProvider != null)
						{
							if (!flag)
							{
								eventRaised.PreProcessEventInit();
								flag = true;
							}
							if (firingRuleInfo._indexOfFirstRuleInfoWithSameProvider != -1)
							{
								if (array == null)
								{
									array = new bool[firingRuleInfos.Count];
								}
								if (array[firingRuleInfo._indexOfFirstRuleInfoWithSameProvider])
								{
									continue;
								}
								array[firingRuleInfo._indexOfFirstRuleInfoWithSameProvider] = true;
							}
							if (EtwTrace.IsTraceEnabled(5, 1) && httpContext != null)
							{
								EtwTrace.Trace(EtwTraceType.ETW_TYPE_WEB_EVENT_DELIVER_START, httpContext.WorkerRequest, ruleInfo._ruleSettings.Provider, ruleInfo._ruleSettings.Name, ruleInfo._ruleSettings.EventName, null);
							}
							try
							{
								if (processImpersonationContext == null)
								{
									processImpersonationContext = new ProcessImpersonationContext();
								}
								if (!flag2)
								{
									CallContext.SetData("_WEvtRIP", true);
									flag2 = true;
								}
								ruleInfo._referencedProvider.ProcessEvent(eventRaised);
							}
							catch (Exception ex)
							{
								try
								{
									ruleInfo._referencedProvider.LogException(ex);
								}
								catch
								{
								}
							}
							finally
							{
								if (EtwTrace.IsTraceEnabled(5, 1) && httpContext != null)
								{
									EtwTrace.Trace(EtwTraceType.ETW_TYPE_WEB_EVENT_DELIVER_END, httpContext.WorkerRequest);
								}
							}
						}
					}
				}
				finally
				{
					if (processImpersonationContext != null)
					{
						processImpersonationContext.Undo();
					}
					if (flag2)
					{
						CallContext.FreeNamedDataSlot("_WEvtRIP");
					}
					if (EtwTrace.IsTraceEnabled(5, 1) && httpContext != null)
					{
						EtwTrace.Trace(EtwTraceType.ETW_TYPE_WEB_EVENT_RAISE_END, httpContext.WorkerRequest);
					}
				}
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x06001543 RID: 5443 RVA: 0x00041834 File Offset: 0x0003FA34
		internal static void RaiseSystemEvent(string message, object source, int eventCode, int eventDetailCode, Exception exception)
		{
			WebBaseEvent.RaiseSystemEventInternal(message, source, eventCode, eventDetailCode, exception, null);
		}

		// Token: 0x06001544 RID: 5444 RVA: 0x00041842 File Offset: 0x0003FA42
		internal static void RaiseSystemEvent(object source, int eventCode)
		{
			WebBaseEvent.RaiseSystemEventInternal(null, source, eventCode, 0, null, null);
		}

		// Token: 0x06001545 RID: 5445 RVA: 0x0004184F File Offset: 0x0003FA4F
		internal static void RaiseSystemEvent(object source, int eventCode, int eventDetailCode)
		{
			WebBaseEvent.RaiseSystemEventInternal(null, source, eventCode, eventDetailCode, null, null);
		}

		// Token: 0x06001546 RID: 5446 RVA: 0x0004185C File Offset: 0x0003FA5C
		internal static void RaiseSystemEvent(object source, int eventCode, int eventDetailCode, Exception exception)
		{
			WebBaseEvent.RaiseSystemEventInternal(null, source, eventCode, eventDetailCode, exception, null);
		}

		// Token: 0x06001547 RID: 5447 RVA: 0x00041869 File Offset: 0x0003FA69
		internal static void RaiseSystemEvent(object source, int eventCode, string nameToAuthenticate)
		{
			WebBaseEvent.RaiseSystemEventInternal(null, source, eventCode, 0, null, nameToAuthenticate);
		}

		// Token: 0x06001548 RID: 5448 RVA: 0x00041878 File Offset: 0x0003FA78
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		private static void RaiseSystemEventInternal(string message, object source, int eventCode, int eventDetailCode, Exception exception, string nameToAuthenticate)
		{
			if (!HealthMonitoringManager.Enabled)
			{
				return;
			}
			int num;
			int num2;
			WebEventCodes.GetEventArrayIndexsFromEventCode(eventCode, out num, out num2);
			WebBaseEvent.SystemEventTypeInfo systemEventTypeInfo;
			WebBaseEvent.SystemEventType systemEventType;
			WebBaseEvent.GetSystemEventTypeInfo(eventCode, num, num2, out systemEventTypeInfo, out systemEventType);
			if (systemEventTypeInfo == null)
			{
				return;
			}
			HealthMonitoringManager healthMonitoringManager = HealthMonitoringManager.Manager();
			ArrayList arrayList = healthMonitoringManager._sectionHelper.FindFiringRuleInfos(systemEventTypeInfo._type, eventCode);
			if (arrayList.Count == 0)
			{
				systemEventTypeInfo._dummyEvent.IncrementPerfCounters();
				systemEventTypeInfo._dummyEvent.IncrementTotalCounters(num, num2);
				return;
			}
			WebBaseEvent.RaiseInternal(WebBaseEvent.NewEventFromSystemEventType(false, systemEventType, message, source, eventCode, eventDetailCode, exception, nameToAuthenticate), arrayList, num, num2);
		}

		// Token: 0x06001549 RID: 5449 RVA: 0x00041900 File Offset: 0x0003FB00
		private static void GetSystemEventTypeInfo(int eventCode, int index0, int index1, out WebBaseEvent.SystemEventTypeInfo info, out WebBaseEvent.SystemEventType systemEventType)
		{
			systemEventType = WebBaseEvent.s_eventCodeToSystemEventTypeMappings[index0, index1];
			if (systemEventType == WebBaseEvent.SystemEventType.Unknown)
			{
				systemEventType = WebBaseEvent.SystemEventTypeFromEventCode(eventCode);
				WebBaseEvent.s_eventCodeToSystemEventTypeMappings[index0, index1] = systemEventType;
			}
			info = WebBaseEvent.s_systemEventTypeInfos[(int)systemEventType];
			if (info != null)
			{
				return;
			}
			info = new WebBaseEvent.SystemEventTypeInfo(WebBaseEvent.CreateDummySystemEvent(systemEventType));
			WebBaseEvent.s_systemEventTypeInfos[(int)systemEventType] = info;
		}

		// Token: 0x0600154A RID: 5450 RVA: 0x00041964 File Offset: 0x0003FB64
		private static WebBaseEvent.SystemEventType SystemEventTypeFromEventCode(int eventCode)
		{
			if (eventCode >= 1000 && eventCode <= 1005)
			{
				if (eventCode - 1001 <= 3)
				{
					return WebBaseEvent.SystemEventType.WebApplicationLifetimeEvent;
				}
				if (eventCode == 1005)
				{
					return WebBaseEvent.SystemEventType.WebHeartbeatEvent;
				}
			}
			if (eventCode >= 2000 && eventCode <= 2002 && eventCode - 2001 <= 1)
			{
				return WebBaseEvent.SystemEventType.WebRequestEvent;
			}
			if (eventCode >= 3000 && eventCode <= 3012)
			{
				switch (eventCode)
				{
				case 3001:
				case 3002:
				case 3003:
				case 3004:
				case 3005:
				case 3012:
					return WebBaseEvent.SystemEventType.WebRequestErrorEvent;
				case 3006:
				case 3007:
				case 3008:
				case 3009:
				case 3010:
				case 3011:
					return WebBaseEvent.SystemEventType.WebErrorEvent;
				}
			}
			if (eventCode >= 4000 && eventCode <= 4011)
			{
				switch (eventCode)
				{
				case 4001:
				case 4002:
					return WebBaseEvent.SystemEventType.WebAuthenticationSuccessAuditEvent;
				case 4003:
				case 4004:
					return WebBaseEvent.SystemEventType.WebSuccessAuditEvent;
				case 4005:
				case 4006:
					return WebBaseEvent.SystemEventType.WebAuthenticationFailureAuditEvent;
				case 4007:
				case 4008:
				case 4010:
				case 4011:
					return WebBaseEvent.SystemEventType.WebFailureAuditEvent;
				case 4009:
					return WebBaseEvent.SystemEventType.WebViewStateFailureAuditEvent;
				}
			}
			if (eventCode >= 6000 && eventCode <= 6001)
			{
				return WebBaseEvent.SystemEventType.Unknown;
			}
			return WebBaseEvent.SystemEventType.Unknown;
		}

		// Token: 0x0600154B RID: 5451 RVA: 0x00041A77 File Offset: 0x0003FC77
		private static WebBaseEvent CreateDummySystemEvent(WebBaseEvent.SystemEventType systemEventType)
		{
			return WebBaseEvent.NewEventFromSystemEventType(true, systemEventType, null, null, 0, 0, null, null);
		}

		// Token: 0x0600154C RID: 5452 RVA: 0x00041A88 File Offset: 0x0003FC88
		private static WebBaseEvent NewEventFromSystemEventType(bool createDummy, WebBaseEvent.SystemEventType systemEventType, string message, object source, int eventCode, int eventDetailCode, Exception exception, string nameToAuthenticate)
		{
			if (!createDummy && message == null)
			{
				message = WebEventCodes.MessageFromEventCode(eventCode, eventDetailCode);
			}
			switch (systemEventType)
			{
			case WebBaseEvent.SystemEventType.WebApplicationLifetimeEvent:
				if (!createDummy)
				{
					return new WebApplicationLifetimeEvent(message, source, eventCode, eventDetailCode);
				}
				return new WebApplicationLifetimeEvent();
			case WebBaseEvent.SystemEventType.WebHeartbeatEvent:
				if (!createDummy)
				{
					return new WebHeartbeatEvent(message, eventCode);
				}
				return new WebHeartbeatEvent();
			case WebBaseEvent.SystemEventType.WebRequestEvent:
				if (!createDummy)
				{
					return new WebRequestEvent(message, source, eventCode, eventDetailCode);
				}
				return new WebRequestEvent();
			case WebBaseEvent.SystemEventType.WebRequestErrorEvent:
				if (!createDummy)
				{
					return new WebRequestErrorEvent(message, source, eventCode, eventDetailCode, exception);
				}
				return new WebRequestErrorEvent();
			case WebBaseEvent.SystemEventType.WebErrorEvent:
				if (!createDummy)
				{
					return new WebErrorEvent(message, source, eventCode, eventDetailCode, exception);
				}
				return new WebErrorEvent();
			case WebBaseEvent.SystemEventType.WebAuthenticationSuccessAuditEvent:
				if (!createDummy)
				{
					return new WebAuthenticationSuccessAuditEvent(message, source, eventCode, eventDetailCode, nameToAuthenticate);
				}
				return new WebAuthenticationSuccessAuditEvent();
			case WebBaseEvent.SystemEventType.WebSuccessAuditEvent:
				if (!createDummy)
				{
					return new WebSuccessAuditEvent(message, source, eventCode, eventDetailCode);
				}
				return new WebSuccessAuditEvent();
			case WebBaseEvent.SystemEventType.WebAuthenticationFailureAuditEvent:
				if (!createDummy)
				{
					return new WebAuthenticationFailureAuditEvent(message, source, eventCode, eventDetailCode, nameToAuthenticate);
				}
				return new WebAuthenticationFailureAuditEvent();
			case WebBaseEvent.SystemEventType.WebFailureAuditEvent:
				if (!createDummy)
				{
					return new WebFailureAuditEvent(message, source, eventCode, eventDetailCode);
				}
				return new WebFailureAuditEvent();
			case WebBaseEvent.SystemEventType.WebViewStateFailureAuditEvent:
				if (!createDummy)
				{
					return new WebViewStateFailureAuditEvent(message, source, eventCode, eventDetailCode, (ViewStateException)exception);
				}
				return new WebViewStateFailureAuditEvent();
			default:
				return null;
			}
		}

		// Token: 0x0600154D RID: 5453 RVA: 0x00041BB8 File Offset: 0x0003FDB8
		private static string CreateWebEventResourceCacheKey(string key)
		{
			return "x" + key;
		}

		// Token: 0x0600154E RID: 5454 RVA: 0x00041BC8 File Offset: 0x0003FDC8
		internal static string FormatResourceStringWithCache(string key)
		{
			if (HealthMonitoringManager.IsCacheDisposed)
			{
				return SR.Resources.GetString(key, CultureInfo.InstalledUICulture);
			}
			CacheStoreProvider internalCache = HttpRuntime.Cache.InternalCache;
			string text = WebBaseEvent.CreateWebEventResourceCacheKey(key);
			string text2 = (string)internalCache.Get(text);
			if (text2 != null)
			{
				return text2;
			}
			text2 = SR.Resources.GetString(key, CultureInfo.InstalledUICulture);
			if (text2 != null)
			{
				internalCache.Insert(text, text2, null);
			}
			return text2;
		}

		// Token: 0x0600154F RID: 5455 RVA: 0x00041C30 File Offset: 0x0003FE30
		internal static string FormatResourceStringWithCache(string key, string arg0)
		{
			string text = WebBaseEvent.FormatResourceStringWithCache(key);
			if (text == null)
			{
				return null;
			}
			return string.Format(text, arg0);
		}

		// Token: 0x06001550 RID: 5456 RVA: 0x00041C50 File Offset: 0x0003FE50
		internal static WebEventType WebEventTypeFromWebEvent(WebBaseEvent eventRaised)
		{
			if (eventRaised is WebAuthenticationSuccessAuditEvent)
			{
				return WebEventType.WEBEVENT_AUTHENTICATION_SUCCESS_AUDIT_EVENT;
			}
			if (eventRaised is WebAuthenticationFailureAuditEvent)
			{
				return WebEventType.WEBEVENT_AUTHENTICATION_FAILURE_AUDIT_EVENT;
			}
			if (eventRaised is WebViewStateFailureAuditEvent)
			{
				return WebEventType.WEBEVENT_VIEWSTATE_FAILURE_AUDIT_EVENT;
			}
			if (eventRaised is WebRequestErrorEvent)
			{
				return WebEventType.WEBEVENT_REQUEST_ERROR_EVENT;
			}
			if (eventRaised is WebErrorEvent)
			{
				return WebEventType.WEBEVENT_ERROR_EVENT;
			}
			if (eventRaised is WebSuccessAuditEvent)
			{
				return WebEventType.WEBEVENT_SUCCESS_AUDIT_EVENT;
			}
			if (eventRaised is WebFailureAuditEvent)
			{
				return WebEventType.WEBEVENT_FAILURE_AUDIT_EVENT;
			}
			if (eventRaised is WebHeartbeatEvent)
			{
				return WebEventType.WEBEVENT_HEARTBEAT_EVENT;
			}
			if (eventRaised is WebApplicationLifetimeEvent)
			{
				return WebEventType.WEBEVENT_APP_LIFETIME_EVENT;
			}
			if (eventRaised is WebRequestEvent)
			{
				return WebEventType.WEBEVENT_REQUEST_EVENT;
			}
			if (eventRaised is WebBaseErrorEvent)
			{
				return WebEventType.WEBEVENT_BASE_ERROR_EVENT;
			}
			if (eventRaised is WebAuditEvent)
			{
				return WebEventType.WEBEVENT_AUDIT_EVENT;
			}
			if (eventRaised is WebManagementEvent)
			{
				return WebEventType.WEBEVENT_MANAGEMENT_EVENT;
			}
			return WebEventType.WEBEVENT_BASE_EVENT;
		}

		// Token: 0x06001551 RID: 5457 RVA: 0x00041CE8 File Offset: 0x0003FEE8
		internal static void RaisePropertyDeserializationWebErrorEvent(SettingsProperty property, object source, Exception exception)
		{
			if (HttpContext.Current == null)
			{
				return;
			}
			WebBaseEvent.RaiseSystemEvent(SR.GetString("Webevent_msg_Property_Deserialization", new object[]
			{
				property.Name,
				property.SerializeAs.ToString(),
				property.PropertyType.AssemblyQualifiedName
			}), source, 3010, 0, exception);
		}

		// Token: 0x0400162A RID: 5674
		private DateTime _eventTimeUtc;

		// Token: 0x0400162B RID: 5675
		private int _code;

		// Token: 0x0400162C RID: 5676
		private int _detailCode;

		// Token: 0x0400162D RID: 5677
		private object _source;

		// Token: 0x0400162E RID: 5678
		private string _message;

		// Token: 0x0400162F RID: 5679
		private long _sequenceNumber;

		// Token: 0x04001630 RID: 5680
		private long _occurrenceNumber;

		// Token: 0x04001631 RID: 5681
		private Guid _id = Guid.Empty;

		// Token: 0x04001632 RID: 5682
		private static long s_globalSequenceNumber = 0L;

		// Token: 0x04001633 RID: 5683
		private static WebApplicationInformation s_applicationInfo = new WebApplicationInformation();

		// Token: 0x04001634 RID: 5684
		private const string WEBEVENT_RAISE_IN_PROGRESS = "_WEvtRIP";

		// Token: 0x04001635 RID: 5685
		private static readonly WebBaseEvent.SystemEventType[,] s_eventCodeToSystemEventTypeMappings = new WebBaseEvent.SystemEventType[WebEventCodes.GetEventArrayDimensionSize(0), WebEventCodes.GetEventArrayDimensionSize(1)];

		// Token: 0x04001636 RID: 5686
		private static readonly long[,] s_eventCodeOccurrence = new long[WebEventCodes.GetEventArrayDimensionSize(0), WebEventCodes.GetEventArrayDimensionSize(1)];

		// Token: 0x04001637 RID: 5687
		private static Hashtable s_customEventCodeOccurrence = new Hashtable();

		// Token: 0x04001638 RID: 5688
		private static ReadWriteSpinLock s_lockCustomEventCodeOccurrence;

		// Token: 0x04001639 RID: 5689
		private static WebBaseEvent.SystemEventTypeInfo[] s_systemEventTypeInfos = new WebBaseEvent.SystemEventTypeInfo[10];

		// Token: 0x0200090F RID: 2319
		private class CustomEventCodeOccurrence
		{
			// Token: 0x0400371D RID: 14109
			internal long _occurrence;
		}

		// Token: 0x02000910 RID: 2320
		private enum SystemEventType
		{
			// Token: 0x0400371F RID: 14111
			Unknown = -1,
			// Token: 0x04003720 RID: 14112
			WebApplicationLifetimeEvent,
			// Token: 0x04003721 RID: 14113
			WebHeartbeatEvent,
			// Token: 0x04003722 RID: 14114
			WebRequestEvent,
			// Token: 0x04003723 RID: 14115
			WebRequestErrorEvent,
			// Token: 0x04003724 RID: 14116
			WebErrorEvent,
			// Token: 0x04003725 RID: 14117
			WebAuthenticationSuccessAuditEvent,
			// Token: 0x04003726 RID: 14118
			WebSuccessAuditEvent,
			// Token: 0x04003727 RID: 14119
			WebAuthenticationFailureAuditEvent,
			// Token: 0x04003728 RID: 14120
			WebFailureAuditEvent,
			// Token: 0x04003729 RID: 14121
			WebViewStateFailureAuditEvent,
			// Token: 0x0400372A RID: 14122
			Last
		}

		// Token: 0x02000911 RID: 2321
		private class SystemEventTypeInfo
		{
			// Token: 0x060068F1 RID: 26865 RVA: 0x00175AC9 File Offset: 0x00173CC9
			internal SystemEventTypeInfo(WebBaseEvent dummyEvent)
			{
				this._dummyEvent = dummyEvent;
				this._type = dummyEvent.GetType();
			}

			// Token: 0x0400372B RID: 14123
			internal WebBaseEvent _dummyEvent;

			// Token: 0x0400372C RID: 14124
			internal Type _type;
		}
	}
}
