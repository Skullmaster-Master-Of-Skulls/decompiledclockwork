using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;

namespace System.Web.Management
{
	// Token: 0x020002E7 RID: 743
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[PermissionSet(SecurityAction.InheritanceDemand, Unrestricted = true)]
	public class WebManagementEvent : WebBaseEvent
	{
		// Token: 0x06002570 RID: 9584 RVA: 0x000A1051 File Offset: 0x000A0051
		protected internal WebManagementEvent(string message, object eventSource, int eventCode)
			: base(message, eventSource, eventCode)
		{
		}

		// Token: 0x06002571 RID: 9585 RVA: 0x000A105C File Offset: 0x000A005C
		protected internal WebManagementEvent(string message, object eventSource, int eventCode, int eventDetailCode)
			: base(message, eventSource, eventCode, eventDetailCode)
		{
		}

		// Token: 0x06002572 RID: 9586 RVA: 0x000A1069 File Offset: 0x000A0069
		internal WebManagementEvent()
		{
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06002573 RID: 9587 RVA: 0x000A1071 File Offset: 0x000A0071
		public WebProcessInformation ProcessInformation
		{
			get
			{
				return WebManagementEvent.s_processInfo;
			}
		}

		// Token: 0x06002574 RID: 9588 RVA: 0x000A1078 File Offset: 0x000A0078
		internal override void GenerateFieldsForMarshal(List<WebEventFieldData> fields)
		{
			base.GenerateFieldsForMarshal(fields);
			fields.Add(new WebEventFieldData("AccountName", this.ProcessInformation.AccountName, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("ProcessName", this.ProcessInformation.ProcessName, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("ProcessID", this.ProcessInformation.ProcessID.ToString(CultureInfo.InstalledUICulture), WebEventFieldType.Int));
		}

		// Token: 0x06002575 RID: 9589 RVA: 0x000A10F0 File Offset: 0x000A00F0
		internal override void FormatToString(WebEventFormatter formatter, bool includeAppInfo)
		{
			base.FormatToString(formatter, includeAppInfo);
			formatter.AppendLine(string.Empty);
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_process_information"));
			formatter.IndentationLevel++;
			this.ProcessInformation.FormatToString(formatter);
			formatter.IndentationLevel--;
		}

		// Token: 0x04001D63 RID: 7523
		private static WebProcessInformation s_processInfo = new WebProcessInformation();
	}
}
