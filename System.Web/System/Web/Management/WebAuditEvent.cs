using System;
using System.Collections.Generic;

namespace System.Web.Management
{
	/// <summary>Serves as the base class for all ASP.NET health-monitoring audit events. </summary>
	// Token: 0x02000193 RID: 403
	public class WebAuditEvent : WebManagementEvent
	{
		// Token: 0x06001594 RID: 5524 RVA: 0x000428E9 File Offset: 0x00040AE9
		internal override void PreProcessEventInit()
		{
			base.PreProcessEventInit();
			this.InitRequestInformation();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Management.WebAuditEvent" /> class using the supplied parameters.</summary>
		/// <param name="message">The event description. </param>
		/// <param name="eventSource">The object that is the source of the event.</param>
		/// <param name="eventCode">The code associated with the event. When you implement a custom event, the event code must be greater than <see cref="F:System.Web.Management.WebEventCodes.WebExtendedBase" />.</param>
		// Token: 0x06001595 RID: 5525 RVA: 0x00041F7B File Offset: 0x0004017B
		protected internal WebAuditEvent(string message, object eventSource, int eventCode)
			: base(message, eventSource, eventCode)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Management.WebAuditEvent" /> class with specified event parameters.</summary>
		/// <param name="message">The event description. </param>
		/// <param name="eventSource">The object that is the source of the event. </param>
		/// <param name="eventCode">The code associated with the event. When you implement a custom event, the event code must be greater than <see cref="F:System.Web.Management.WebEventCodes.WebExtendedBase" />.</param>
		/// <param name="eventDetailCode">The <see cref="T:System.Web.Management.WebEventCodes" /> value that specifies the detailed identifier for the event.</param>
		// Token: 0x06001596 RID: 5526 RVA: 0x00041F86 File Offset: 0x00040186
		protected internal WebAuditEvent(string message, object eventSource, int eventCode, int eventDetailCode)
			: base(message, eventSource, eventCode, eventDetailCode)
		{
		}

		// Token: 0x06001597 RID: 5527 RVA: 0x00041F07 File Offset: 0x00040107
		internal WebAuditEvent()
		{
		}

		// Token: 0x06001598 RID: 5528 RVA: 0x000428F7 File Offset: 0x00040AF7
		private void InitRequestInformation()
		{
			if (this._requestInfo == null)
			{
				this._requestInfo = new WebRequestInformation();
			}
		}

		/// <summary>Get the information associated with the Web request.</summary>
		/// <returns>A <see cref="T:System.Web.Management.WebRequestInformation" /> that contains the information associated with the Web request.</returns>
		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x06001599 RID: 5529 RVA: 0x0004290C File Offset: 0x00040B0C
		public WebRequestInformation RequestInformation
		{
			get
			{
				this.InitRequestInformation();
				return this._requestInfo;
			}
		}

		// Token: 0x0600159A RID: 5530 RVA: 0x0004291C File Offset: 0x00040B1C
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

		// Token: 0x0600159B RID: 5531 RVA: 0x00042A1C File Offset: 0x00040C1C
		internal override void FormatToString(WebEventFormatter formatter, bool includeAppInfo)
		{
			base.FormatToString(formatter, includeAppInfo);
			formatter.AppendLine(string.Empty);
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_request_information"));
			formatter.IndentationLevel++;
			this.RequestInformation.FormatToString(formatter);
			formatter.IndentationLevel--;
		}

		// Token: 0x04001645 RID: 5701
		private WebRequestInformation _requestInfo;
	}
}
