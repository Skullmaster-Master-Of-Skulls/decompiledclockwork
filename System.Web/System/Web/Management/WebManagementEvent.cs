using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;

namespace System.Web.Management
{
	/// <summary>Defines the base class for events that carry application and process information.</summary>
	// Token: 0x0200018C RID: 396
	[PermissionSet(SecurityAction.InheritanceDemand, Unrestricted = true)]
	public class WebManagementEvent : WebBaseEvent
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Management.WebManagementEvent" /> class using the supplied parameters.</summary>
		/// <param name="message">The event description. </param>
		/// <param name="eventSource">The object that is the source of the event.</param>
		/// <param name="eventCode">The code associated with the event. When you implement a custom event, the event code must be greater than <see cref="F:System.Web.Management.WebEventCodes.WebExtendedBase" />.</param>
		// Token: 0x0600155A RID: 5466 RVA: 0x00041DF9 File Offset: 0x0003FFF9
		protected internal WebManagementEvent(string message, object eventSource, int eventCode)
			: base(message, eventSource, eventCode)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Management.WebManagementEvent" /> class using the supplied parameters.</summary>
		/// <param name="message">The event description. </param>
		/// <param name="eventSource">The object that is the source of the event. </param>
		/// <param name="eventCode">The code associated with the event. When you implement a custom event, the event code must be greater than <see cref="F:System.Web.Management.WebEventCodes.WebExtendedBase" />.</param>
		/// <param name="eventDetailCode">The <see cref="T:System.Web.Management.WebEventCodes" /> value that specifies the detailed identifier for the event.</param>
		// Token: 0x0600155B RID: 5467 RVA: 0x00041E04 File Offset: 0x00040004
		protected internal WebManagementEvent(string message, object eventSource, int eventCode, int eventDetailCode)
			: base(message, eventSource, eventCode, eventDetailCode)
		{
		}

		// Token: 0x0600155C RID: 5468 RVA: 0x00041E11 File Offset: 0x00040011
		internal WebManagementEvent()
		{
		}

		/// <summary>Gets information about the ASP.NET application-hosting process.</summary>
		/// <returns>A <see cref="T:System.Web.Management.WebProcessInformation" /> object that contains information about the process.</returns>
		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x0600155D RID: 5469 RVA: 0x00041E19 File Offset: 0x00040019
		public WebProcessInformation ProcessInformation
		{
			get
			{
				return WebManagementEvent.s_processInfo;
			}
		}

		// Token: 0x0600155E RID: 5470 RVA: 0x00041E20 File Offset: 0x00040020
		internal override void GenerateFieldsForMarshal(List<WebEventFieldData> fields)
		{
			base.GenerateFieldsForMarshal(fields);
			fields.Add(new WebEventFieldData("AccountName", this.ProcessInformation.AccountName, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("ProcessName", this.ProcessInformation.ProcessName, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("ProcessID", this.ProcessInformation.ProcessID.ToString(CultureInfo.InstalledUICulture), WebEventFieldType.Int));
		}

		// Token: 0x0600155F RID: 5471 RVA: 0x00041E98 File Offset: 0x00040098
		internal override void FormatToString(WebEventFormatter formatter, bool includeAppInfo)
		{
			base.FormatToString(formatter, includeAppInfo);
			formatter.AppendLine(string.Empty);
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_process_information"));
			formatter.IndentationLevel++;
			this.ProcessInformation.FormatToString(formatter);
			formatter.IndentationLevel--;
		}

		// Token: 0x0400163D RID: 5693
		private static WebProcessInformation s_processInfo = new WebProcessInformation();
	}
}
