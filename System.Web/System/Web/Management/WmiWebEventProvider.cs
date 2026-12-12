using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Globalization;
using System.Security.Principal;
using System.Text;
using System.Web.UI;
using System.Web.Util;

namespace System.Web.Management
{
	/// <summary>Implements an event provider that maps ASP.NET health-monitoring events to Windows Management Instrumentation (WMI) events.</summary>
	// Token: 0x020001A3 RID: 419
	public class WmiWebEventProvider : WebEventProvider
	{
		/// <summary>Sets the initial values for this object.</summary>
		/// <param name="name">The name used in the configuration file to identify this provider.</param>
		/// <param name="config">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> object that specifies the attributes assigned for this provider in the configuration file.</param>
		// Token: 0x060015FF RID: 5631 RVA: 0x00043C30 File Offset: 0x00041E30
		public override void Initialize(string name, NameValueCollection config)
		{
			int num = UnsafeNativeMethods.InitializeWmiManager();
			if (num != 0)
			{
				throw new ConfigurationErrorsException(SR.GetString("Wmi_provider_cant_initialize", new object[] { "0x" + num.ToString("X8", CultureInfo.CurrentCulture) }));
			}
			base.Initialize(name, config);
			ProviderUtil.CheckUnrecognizedAttributes(config, name);
		}

		// Token: 0x06001600 RID: 5632 RVA: 0x00043C8C File Offset: 0x00041E8C
		private string WmiFormatTime(DateTime dt)
		{
			StringBuilder stringBuilder = new StringBuilder(26);
			stringBuilder.Append(dt.ToString("yyyyMMddHHmmss.ffffff", CultureInfo.InstalledUICulture));
			double totalMinutes = TimeZone.CurrentTimeZone.GetUtcOffset(dt).TotalMinutes;
			if (totalMinutes >= 0.0)
			{
				stringBuilder.Append('+');
			}
			stringBuilder.Append(totalMinutes);
			return stringBuilder.ToString();
		}

		// Token: 0x06001601 RID: 5633 RVA: 0x00043CF0 File Offset: 0x00041EF0
		private void FillBasicWmiDataFields(ref UnsafeNativeMethods.WmiData wmiData, WebBaseEvent eventRaised)
		{
			WebApplicationInformation applicationInformation = WebBaseEvent.ApplicationInformation;
			wmiData.eventType = (int)WebBaseEvent.WebEventTypeFromWebEvent(eventRaised);
			wmiData.eventCode = eventRaised.EventCode;
			wmiData.eventDetailCode = eventRaised.EventDetailCode;
			wmiData.eventTime = this.WmiFormatTime(eventRaised.EventTime);
			wmiData.eventMessage = eventRaised.Message;
			wmiData.sequenceNumber = eventRaised.EventSequence.ToString(CultureInfo.InstalledUICulture);
			wmiData.occurrence = eventRaised.EventOccurrence.ToString(CultureInfo.InstalledUICulture);
			wmiData.eventId = eventRaised.EventID.ToString("N", CultureInfo.InstalledUICulture);
			wmiData.appDomain = applicationInformation.ApplicationDomain;
			wmiData.trustLevel = applicationInformation.TrustLevel;
			wmiData.appVirtualPath = applicationInformation.ApplicationVirtualPath;
			wmiData.appPath = applicationInformation.ApplicationPath;
			wmiData.machineName = applicationInformation.MachineName;
			if (eventRaised.IsSystemEvent)
			{
				wmiData.details = string.Empty;
				return;
			}
			WebEventFormatter webEventFormatter = new WebEventFormatter();
			eventRaised.FormatCustomEventDetails(webEventFormatter);
			wmiData.details = webEventFormatter.ToString();
		}

		// Token: 0x06001602 RID: 5634 RVA: 0x00043E00 File Offset: 0x00042000
		private void FillRequestWmiDataFields(ref UnsafeNativeMethods.WmiData wmiData, WebRequestInformation reqInfo)
		{
			IPrincipal principal = reqInfo.Principal;
			string text;
			string text2;
			bool flag;
			if (principal == null)
			{
				text = string.Empty;
				text2 = string.Empty;
				flag = false;
			}
			else
			{
				IIdentity identity = principal.Identity;
				text = identity.Name;
				flag = identity.IsAuthenticated;
				text2 = identity.AuthenticationType;
			}
			wmiData.requestUrl = reqInfo.RequestUrl;
			wmiData.requestPath = reqInfo.RequestPath;
			wmiData.userHostAddress = reqInfo.UserHostAddress;
			wmiData.userName = text;
			wmiData.userAuthenticated = flag;
			wmiData.userAuthenticationType = text2;
			wmiData.requestThreadAccountName = reqInfo.ThreadAccountName;
		}

		// Token: 0x06001603 RID: 5635 RVA: 0x00043E8C File Offset: 0x0004208C
		private void FillErrorWmiDataFields(ref UnsafeNativeMethods.WmiData wmiData, WebThreadInformation threadInfo)
		{
			wmiData.threadId = threadInfo.ThreadID;
			wmiData.threadAccountName = threadInfo.ThreadAccountName;
			wmiData.stackTrace = threadInfo.StackTrace;
			wmiData.isImpersonating = threadInfo.IsImpersonating;
		}

		/// <summary>Processes the event passed to the provider.</summary>
		/// <param name="eventRaised">The <see cref="T:System.Web.Management.WebBaseEvent" /> object to process. </param>
		/// <exception cref="T:System.Web.HttpException">The event could not be raised.</exception>
		// Token: 0x06001604 RID: 5636 RVA: 0x00043EC0 File Offset: 0x000420C0
		public override void ProcessEvent(WebBaseEvent eventRaised)
		{
			UnsafeNativeMethods.WmiData wmiData = default(UnsafeNativeMethods.WmiData);
			this.FillBasicWmiDataFields(ref wmiData, eventRaised);
			WebApplicationLifetimeEvent webApplicationLifetimeEvent = eventRaised as WebApplicationLifetimeEvent;
			if (eventRaised is WebManagementEvent)
			{
				WebProcessInformation processInformation = ((WebManagementEvent)eventRaised).ProcessInformation;
				wmiData.processId = processInformation.ProcessID;
				wmiData.processName = processInformation.ProcessName;
				wmiData.accountName = processInformation.AccountName;
			}
			if (eventRaised is WebRequestEvent)
			{
				this.FillRequestWmiDataFields(ref wmiData, ((WebRequestEvent)eventRaised).RequestInformation);
			}
			if (eventRaised is WebAuditEvent)
			{
				this.FillRequestWmiDataFields(ref wmiData, ((WebAuditEvent)eventRaised).RequestInformation);
			}
			if (eventRaised is WebAuthenticationSuccessAuditEvent)
			{
				wmiData.nameToAuthenticate = ((WebAuthenticationSuccessAuditEvent)eventRaised).NameToAuthenticate;
			}
			if (eventRaised is WebAuthenticationFailureAuditEvent)
			{
				wmiData.nameToAuthenticate = ((WebAuthenticationFailureAuditEvent)eventRaised).NameToAuthenticate;
			}
			if (eventRaised is WebViewStateFailureAuditEvent)
			{
				ViewStateException viewStateException = ((WebViewStateFailureAuditEvent)eventRaised).ViewStateException;
				wmiData.exceptionMessage = SR.GetString(viewStateException.ShortMessage);
				wmiData.remoteAddress = viewStateException.RemoteAddress;
				wmiData.remotePort = viewStateException.RemotePort;
				wmiData.userAgent = viewStateException.UserAgent;
				wmiData.persistedState = viewStateException.PersistedState;
				wmiData.referer = viewStateException.Referer;
				wmiData.path = viewStateException.Path;
			}
			if (eventRaised is WebHeartbeatEvent)
			{
				WebHeartbeatEvent webHeartbeatEvent = eventRaised as WebHeartbeatEvent;
				WebProcessStatistics processStatistics = webHeartbeatEvent.ProcessStatistics;
				wmiData.processStartTime = this.WmiFormatTime(processStatistics.ProcessStartTime);
				wmiData.threadCount = processStatistics.ThreadCount;
				wmiData.workingSet = processStatistics.WorkingSet.ToString(CultureInfo.InstalledUICulture);
				wmiData.peakWorkingSet = processStatistics.PeakWorkingSet.ToString(CultureInfo.InstalledUICulture);
				wmiData.managedHeapSize = processStatistics.ManagedHeapSize.ToString(CultureInfo.InstalledUICulture);
				wmiData.appdomainCount = processStatistics.AppDomainCount;
				wmiData.requestsExecuting = processStatistics.RequestsExecuting;
				wmiData.requestsQueued = processStatistics.RequestsQueued;
				wmiData.requestsRejected = processStatistics.RequestsRejected;
			}
			if (eventRaised is WebBaseErrorEvent)
			{
				Exception errorException = ((WebBaseErrorEvent)eventRaised).ErrorException;
				if (errorException == null)
				{
					wmiData.exceptionType = string.Empty;
					wmiData.exceptionMessage = string.Empty;
				}
				else
				{
					wmiData.exceptionType = errorException.GetType().Name;
					wmiData.exceptionMessage = errorException.Message;
				}
			}
			if (eventRaised is WebRequestErrorEvent)
			{
				WebRequestErrorEvent webRequestErrorEvent = eventRaised as WebRequestErrorEvent;
				WebRequestInformation requestInformation = webRequestErrorEvent.RequestInformation;
				WebThreadInformation threadInformation = webRequestErrorEvent.ThreadInformation;
				this.FillRequestWmiDataFields(ref wmiData, requestInformation);
				this.FillErrorWmiDataFields(ref wmiData, threadInformation);
			}
			if (eventRaised is WebErrorEvent)
			{
				WebErrorEvent webErrorEvent = eventRaised as WebErrorEvent;
				WebRequestInformation requestInformation2 = webErrorEvent.RequestInformation;
				WebThreadInformation threadInformation2 = webErrorEvent.ThreadInformation;
				this.FillRequestWmiDataFields(ref wmiData, requestInformation2);
				this.FillErrorWmiDataFields(ref wmiData, threadInformation2);
			}
			int num = UnsafeNativeMethods.RaiseWmiEvent(ref wmiData, AspCompatApplicationStep.IsInAspCompatMode);
			if (num != 0)
			{
				throw new HttpException(SR.GetString("Wmi_provider_error", new object[] { "0x" + num.ToString("X8", CultureInfo.InstalledUICulture) }));
			}
		}

		/// <summary>Removes all events from the provider's buffer.</summary>
		// Token: 0x06001605 RID: 5637 RVA: 0x00006164 File Offset: 0x00004364
		public override void Flush()
		{
		}

		/// <summary>Performs tasks associated with shutting down the provider.</summary>
		// Token: 0x06001606 RID: 5638 RVA: 0x00006164 File Offset: 0x00004364
		public override void Shutdown()
		{
		}
	}
}
