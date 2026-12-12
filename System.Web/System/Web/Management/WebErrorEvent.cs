using System;
using System.Collections.Generic;
using System.Globalization;

namespace System.Web.Management
{
	/// <summary>Provides information about systemic errors.</summary>
	// Token: 0x02000191 RID: 401
	public class WebErrorEvent : WebBaseErrorEvent
	{
		// Token: 0x0600157C RID: 5500 RVA: 0x00006164 File Offset: 0x00004364
		private void Init(Exception e)
		{
		}

		// Token: 0x0600157D RID: 5501 RVA: 0x0004235B File Offset: 0x0004055B
		internal override void PreProcessEventInit()
		{
			base.PreProcessEventInit();
			this.InitRequestInformation();
			this.InitThreadInformation();
		}

		/// <summary>Initializes the <see cref="T:System.Web.Management.WebErrorEvent" /> class using the supplied parameters.</summary>
		/// <param name="message">The event description.</param>
		/// <param name="eventSource">The object that is the source of the event.</param>
		/// <param name="eventCode">The code associated with the event. When you implement a custom event, the event code must be greater than <see cref="F:System.Web.Management.WebEventCodes.WebExtendedBase" />.</param>
		/// <param name="exception">The <see cref="T:System.Exception" /> associated with the error. </param>
		// Token: 0x0600157E RID: 5502 RVA: 0x0004236F File Offset: 0x0004056F
		protected internal WebErrorEvent(string message, object eventSource, int eventCode, Exception exception)
			: base(message, eventSource, eventCode, exception)
		{
			this.Init(exception);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Management.WebErrorEvent" /> class using the supplied parameters. </summary>
		/// <param name="message">The event description.</param>
		/// <param name="eventSource">The object that is the source of the event.</param>
		/// <param name="eventCode">The code associated with the event. When you implement a custom event, the event code must be greater than <see cref="F:System.Web.Management.WebEventCodes.WebExtendedBase" />.</param>
		/// <param name="eventDetailCode">The <see cref="T:System.Web.Management.WebEventCodes" /> value that specifies the detailed identifier for the event.</param>
		/// <param name="exception">The <see cref="T:System.Exception" /> associated with the error. </param>
		// Token: 0x0600157F RID: 5503 RVA: 0x00042384 File Offset: 0x00040584
		protected internal WebErrorEvent(string message, object eventSource, int eventCode, int eventDetailCode, Exception exception)
			: base(message, eventSource, eventCode, eventDetailCode, exception)
		{
			this.Init(exception);
		}

		// Token: 0x06001580 RID: 5504 RVA: 0x0004239B File Offset: 0x0004059B
		internal WebErrorEvent()
		{
		}

		// Token: 0x06001581 RID: 5505 RVA: 0x000423A3 File Offset: 0x000405A3
		private void InitRequestInformation()
		{
			if (this._requestInfo == null)
			{
				this._requestInfo = new WebRequestInformation();
			}
		}

		/// <summary>Gets the application request information.</summary>
		/// <returns>A <see cref="T:System.Web.Management.WebRequestInformation" /> object that contains information about the current request.</returns>
		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06001582 RID: 5506 RVA: 0x000423B8 File Offset: 0x000405B8
		public WebRequestInformation RequestInformation
		{
			get
			{
				this.InitRequestInformation();
				return this._requestInfo;
			}
		}

		// Token: 0x06001583 RID: 5507 RVA: 0x000423C6 File Offset: 0x000405C6
		private void InitThreadInformation()
		{
			if (this._threadInfo == null)
			{
				this._threadInfo = new WebThreadInformation(base.ErrorException);
			}
		}

		/// <summary>Gets the application-thread information.</summary>
		/// <returns>A <see cref="T:System.Web.Management.WebThreadInformation" /> object that contains information about the current thread.</returns>
		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06001584 RID: 5508 RVA: 0x000423E1 File Offset: 0x000405E1
		public WebThreadInformation ThreadInformation
		{
			get
			{
				this.InitThreadInformation();
				return this._threadInfo;
			}
		}

		// Token: 0x06001585 RID: 5509 RVA: 0x000423F0 File Offset: 0x000405F0
		internal override void FormatToString(WebEventFormatter formatter, bool includeAppInfo)
		{
			base.FormatToString(formatter, includeAppInfo);
			formatter.AppendLine(string.Empty);
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_request_information"));
			formatter.IndentationLevel++;
			this.RequestInformation.FormatToString(formatter);
			formatter.IndentationLevel--;
			formatter.AppendLine(string.Empty);
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_thread_information"));
			formatter.IndentationLevel++;
			this.ThreadInformation.FormatToString(formatter);
			formatter.IndentationLevel--;
		}

		// Token: 0x06001586 RID: 5510 RVA: 0x0004248C File Offset: 0x0004068C
		internal override void GenerateFieldsForMarshal(List<WebEventFieldData> fields)
		{
			base.GenerateFieldsForMarshal(fields);
			fields.Add(new WebEventFieldData("RequestUrl", this.RequestInformation.RequestUrl, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("RequestPath", this.RequestInformation.RequestPath, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("UserHostAddress", this.RequestInformation.UserHostAddress, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("UserName", this.RequestInformation.Principal.Identity.Name, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("UserAuthenticated", this.RequestInformation.Principal.Identity.IsAuthenticated.ToString(), WebEventFieldType.Bool));
			fields.Add(new WebEventFieldData("UserAuthenticationType", this.RequestInformation.Principal.Identity.AuthenticationType, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("RequestThreadAccountName", this.RequestInformation.ThreadAccountName, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("ThreadID", this.ThreadInformation.ThreadID.ToString(CultureInfo.InstalledUICulture), WebEventFieldType.Int));
			fields.Add(new WebEventFieldData("ThreadAccountName", this.ThreadInformation.ThreadAccountName, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("StackTrace", this.ThreadInformation.StackTrace, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("IsImpersonating", this.ThreadInformation.IsImpersonating.ToString(), WebEventFieldType.Bool));
		}

		/// <summary>Used internally to increment performance counters.</summary>
		// Token: 0x06001587 RID: 5511 RVA: 0x0004260F File Offset: 0x0004080F
		protected internal override void IncrementPerfCounters()
		{
			base.IncrementPerfCounters();
			PerfCounters.IncrementCounter(AppPerfCounter.EVENTS_HTTP_INFRA_ERROR);
			PerfCounters.IncrementGlobalCounter(GlobalPerfCounter.GLOBAL_EVENTS_HTTP_INFRA_ERROR);
		}

		// Token: 0x04001641 RID: 5697
		private WebRequestInformation _requestInfo;

		// Token: 0x04001642 RID: 5698
		private WebThreadInformation _threadInfo;
	}
}
