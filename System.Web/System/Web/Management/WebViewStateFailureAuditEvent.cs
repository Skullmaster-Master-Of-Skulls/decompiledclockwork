using System;
using System.Collections.Generic;
using System.Web.UI;

namespace System.Web.Management
{
	/// <summary>Provides Web-application view-state-related-failure information.  </summary>
	// Token: 0x02000196 RID: 406
	public class WebViewStateFailureAuditEvent : WebFailureAuditEvent
	{
		/// <summary>Initializes the <see cref="T:System.Web.Management.WebViewStateFailureAuditEvent" /> class using the supplied parameters.</summary>
		/// <param name="message">The event description. </param>
		/// <param name="eventSource">The object that is the source of the event.</param>
		/// <param name="eventCode">The code associated with the event. When you implement a custom event, the event code must be greater than <see cref="F:System.Web.Management.WebEventCodes.WebExtendedBase" />.</param>
		/// <param name="viewStateException">The <see cref="T:System.Web.UI.ViewStateException" /> caused by the failure.</param>
		// Token: 0x060015A7 RID: 5543 RVA: 0x00042B36 File Offset: 0x00040D36
		protected internal WebViewStateFailureAuditEvent(string message, object eventSource, int eventCode, ViewStateException viewStateException)
			: base(message, eventSource, eventCode)
		{
			this._viewStateException = viewStateException;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Management.WebViewStateFailureAuditEvent" /> class using the supplied parameters.</summary>
		/// <param name="message">The event description. </param>
		/// <param name="eventSource">The object that is the source of the event. </param>
		/// <param name="eventCode">The code associated with the event. When you implement a custom event, the event code must be greater than <see cref="F:System.Web.Management.WebEventCodes.WebExtendedBase" />.</param>
		/// <param name="eventDetailCode">The <see cref="T:System.Web.Management.WebEventCodes" /> value that specifies the detailed identifier for the event.</param>
		/// <param name="viewStateException">The <see cref="T:System.Web.UI.ViewStateException" /> caused by the failure.</param>
		// Token: 0x060015A8 RID: 5544 RVA: 0x00042B49 File Offset: 0x00040D49
		protected internal WebViewStateFailureAuditEvent(string message, object eventSource, int eventCode, int eventDetailCode, ViewStateException viewStateException)
			: base(message, eventSource, eventCode, eventDetailCode)
		{
			this._viewStateException = viewStateException;
		}

		// Token: 0x060015A9 RID: 5545 RVA: 0x00042ADB File Offset: 0x00040CDB
		internal WebViewStateFailureAuditEvent()
		{
		}

		/// <summary>Gets the exception caused by the failure.</summary>
		/// <returns>The <see cref="T:System.Web.UI.ViewStateException" /> caused by the failure.</returns>
		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x060015AA RID: 5546 RVA: 0x00042B5E File Offset: 0x00040D5E
		public ViewStateException ViewStateException
		{
			get
			{
				return this._viewStateException;
			}
		}

		// Token: 0x060015AB RID: 5547 RVA: 0x00042B68 File Offset: 0x00040D68
		internal override void GenerateFieldsForMarshal(List<WebEventFieldData> fields)
		{
			base.GenerateFieldsForMarshal(fields);
			fields.Add(new WebEventFieldData("ViewStateExceptionMessage", this.ViewStateException.Message, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("RemoteAddress", this.ViewStateException.RemoteAddress, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("RemotePort", this.ViewStateException.RemotePort, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("UserAgent", this.ViewStateException.UserAgent, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("PersistedState", this.ViewStateException.PersistedState, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("Path", this.ViewStateException.Path, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("Referer", this.ViewStateException.Referer, WebEventFieldType.String));
		}

		// Token: 0x060015AC RID: 5548 RVA: 0x00042C40 File Offset: 0x00040E40
		internal override void FormatToString(WebEventFormatter formatter, bool includeAppInfo)
		{
			base.FormatToString(formatter, includeAppInfo);
			formatter.AppendLine(string.Empty);
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_ViewStateException_information"));
			formatter.IndentationLevel++;
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_exception_message", this._viewStateException.Message));
			formatter.IndentationLevel--;
		}

		// Token: 0x04001647 RID: 5703
		private ViewStateException _viewStateException;
	}
}
