using System;
using System.Collections.Generic;

namespace System.Web.Management
{
	/// <summary>Defines the base class for events providing Web-request information.</summary>
	// Token: 0x0200018F RID: 399
	public class WebRequestEvent : WebManagementEvent
	{
		// Token: 0x0600156B RID: 5483 RVA: 0x00042055 File Offset: 0x00040255
		internal override void PreProcessEventInit()
		{
			base.PreProcessEventInit();
			this.InitRequestInformation();
		}

		/// <summary>Initializes the <see cref="T:System.Web.Management.WebRequestEvent" /> class with specified event parameters.</summary>
		/// <param name="message">The message associated with the event.</param>
		/// <param name="eventSource">The object that is the source of the event.</param>
		/// <param name="eventCode">The <see cref="T:System.Web.Management.WebEventCodes" /> code associated with the event. It must be greater than <see cref="F:System.Web.Management.WebEventCodes.WebExtendedBase" />.</param>
		// Token: 0x0600156C RID: 5484 RVA: 0x00041F7B File Offset: 0x0004017B
		protected internal WebRequestEvent(string message, object eventSource, int eventCode)
			: base(message, eventSource, eventCode)
		{
		}

		/// <summary>Initializes the <see cref="T:System.Web.Management.WebRequestEvent" /> class with specified event parameters.</summary>
		/// <param name="message">The message associated with the event.</param>
		/// <param name="eventSource">The object that is the source of the event.</param>
		/// <param name="eventCode">The <see cref="T:System.Web.Management.WebEventCodes" /> code associated with the event. It must be greater than <see cref="F:System.Web.Management.WebEventCodes.WebExtendedBase" />.</param>
		/// <param name="eventDetailCode">The <see cref="T:System.Web.Management.WebEventCodes" /> detail code associated with the event.</param>
		// Token: 0x0600156D RID: 5485 RVA: 0x00041F86 File Offset: 0x00040186
		protected internal WebRequestEvent(string message, object eventSource, int eventCode, int eventDetailCode)
			: base(message, eventSource, eventCode, eventDetailCode)
		{
		}

		// Token: 0x0600156E RID: 5486 RVA: 0x00041F07 File Offset: 0x00040107
		internal WebRequestEvent()
		{
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x00042063 File Offset: 0x00040263
		private void InitRequestInformation()
		{
			if (this._requestInfo == null)
			{
				this._requestInfo = new WebRequestInformation();
			}
		}

		/// <summary>Gets the information associated with the Web-application request.</summary>
		/// <returns>The information associated with the Web-application request.</returns>
		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06001570 RID: 5488 RVA: 0x00042078 File Offset: 0x00040278
		public WebRequestInformation RequestInformation
		{
			get
			{
				this.InitRequestInformation();
				return this._requestInfo;
			}
		}

		// Token: 0x06001571 RID: 5489 RVA: 0x00042088 File Offset: 0x00040288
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
		}

		// Token: 0x06001572 RID: 5490 RVA: 0x00042188 File Offset: 0x00040388
		internal override void FormatToString(WebEventFormatter formatter, bool includeAppInfo)
		{
			base.FormatToString(formatter, includeAppInfo);
			formatter.AppendLine(string.Empty);
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_request_information"));
			formatter.IndentationLevel++;
			this.RequestInformation.FormatToString(formatter);
			formatter.IndentationLevel--;
		}

		/// <summary>Used internally to increment the performance counters.</summary>
		// Token: 0x06001573 RID: 5491 RVA: 0x000421E0 File Offset: 0x000403E0
		protected internal override void IncrementPerfCounters()
		{
			base.IncrementPerfCounters();
			PerfCounters.IncrementCounter(AppPerfCounter.EVENTS_WEB_REQ);
		}

		// Token: 0x0400163F RID: 5695
		private WebRequestInformation _requestInfo;
	}
}
