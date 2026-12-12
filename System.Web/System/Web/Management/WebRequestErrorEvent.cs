using System;
using System.Collections.Generic;
using System.Globalization;

namespace System.Web.Management
{
	/// <summary>Defines the event that carries information about Web-request errors.</summary>
	// Token: 0x02000192 RID: 402
	public class WebRequestErrorEvent : WebBaseErrorEvent
	{
		// Token: 0x06001588 RID: 5512 RVA: 0x00006164 File Offset: 0x00004364
		private void Init(Exception e)
		{
		}

		// Token: 0x06001589 RID: 5513 RVA: 0x00042625 File Offset: 0x00040825
		internal override void PreProcessEventInit()
		{
			base.PreProcessEventInit();
			this.InitRequestInformation();
			this.InitThreadInformation();
		}

		/// <summary>Initializes the <see cref="T:System.Web.Management.WebRequestErrorEvent" /> class with specified event parameters.</summary>
		/// <param name="message">The event description.</param>
		/// <param name="eventSource">The object that is the source of the event.</param>
		/// <param name="eventCode">The identifier associated with the event. It must be greater than the <see cref="F:System.Web.Management.WebEventCodes.WebExtendedBase" /> field constant.</param>
		/// <param name="exception">The <see cref="T:System.Exception" /> associated with the error.</param>
		// Token: 0x0600158A RID: 5514 RVA: 0x00042639 File Offset: 0x00040839
		protected internal WebRequestErrorEvent(string message, object eventSource, int eventCode, Exception exception)
			: base(message, eventSource, eventCode, exception)
		{
			this.Init(exception);
		}

		/// <summary>Initializes the <see cref="T:System.Web.Management.WebRequestErrorEvent" /> class with specified event parameters.</summary>
		/// <param name="message">The event description.</param>
		/// <param name="eventSource">The object that is the source of the event.</param>
		/// <param name="eventCode">The identifier associated with the event. It must be greater than <see cref="F:System.Web.Management.WebEventCodes.WebExtendedBase" /> field constant.</param>
		/// <param name="eventDetailCode">The event detail code identifier.</param>
		/// <param name="exception">The <see cref="T:System.Exception" /> associated with the error. </param>
		// Token: 0x0600158B RID: 5515 RVA: 0x0004264E File Offset: 0x0004084E
		protected internal WebRequestErrorEvent(string message, object eventSource, int eventCode, int eventDetailCode, Exception exception)
			: base(message, eventSource, eventCode, eventDetailCode, exception)
		{
			this.Init(exception);
		}

		// Token: 0x0600158C RID: 5516 RVA: 0x0004239B File Offset: 0x0004059B
		internal WebRequestErrorEvent()
		{
		}

		// Token: 0x0600158D RID: 5517 RVA: 0x00042665 File Offset: 0x00040865
		private void InitRequestInformation()
		{
			if (this._requestInfo == null)
			{
				this._requestInfo = new WebRequestInformation();
			}
		}

		/// <summary>Gets the application request information.</summary>
		/// <returns>The application request information.</returns>
		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x0600158E RID: 5518 RVA: 0x0004267A File Offset: 0x0004087A
		public WebRequestInformation RequestInformation
		{
			get
			{
				this.InitRequestInformation();
				return this._requestInfo;
			}
		}

		// Token: 0x0600158F RID: 5519 RVA: 0x00042688 File Offset: 0x00040888
		private void InitThreadInformation()
		{
			if (this._threadInfo == null)
			{
				this._threadInfo = new WebThreadInformation(base.ErrorException);
			}
		}

		/// <summary>Gets the application thread information.</summary>
		/// <returns>The application thread information.</returns>
		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06001590 RID: 5520 RVA: 0x000426A3 File Offset: 0x000408A3
		public WebThreadInformation ThreadInformation
		{
			get
			{
				this.InitThreadInformation();
				return this._threadInfo;
			}
		}

		// Token: 0x06001591 RID: 5521 RVA: 0x000426B4 File Offset: 0x000408B4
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

		// Token: 0x06001592 RID: 5522 RVA: 0x00042750 File Offset: 0x00040950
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

		/// <summary>Used internally to increment the relevant performance counters.</summary>
		// Token: 0x06001593 RID: 5523 RVA: 0x000428D3 File Offset: 0x00040AD3
		protected internal override void IncrementPerfCounters()
		{
			base.IncrementPerfCounters();
			PerfCounters.IncrementCounter(AppPerfCounter.EVENTS_HTTP_REQ_ERROR);
			PerfCounters.IncrementGlobalCounter(GlobalPerfCounter.GLOBAL_EVENTS_HTTP_REQ_ERROR);
		}

		// Token: 0x04001643 RID: 5699
		private WebRequestInformation _requestInfo;

		// Token: 0x04001644 RID: 5700
		private WebThreadInformation _threadInfo;
	}
}
