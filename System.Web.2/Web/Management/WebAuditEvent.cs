using System;
using System.Collections.Generic;
using System.Security.Permissions;

namespace System.Web.Management
{
	// Token: 0x020002EE RID: 750
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class WebAuditEvent : WebManagementEvent
	{
		// Token: 0x060025AA RID: 9642 RVA: 0x000A1B7D File Offset: 0x000A0B7D
		internal override void PreProcessEventInit()
		{
			base.PreProcessEventInit();
			this.InitRequestInformation();
		}

		// Token: 0x060025AB RID: 9643 RVA: 0x000A1B8B File Offset: 0x000A0B8B
		protected internal WebAuditEvent(string message, object eventSource, int eventCode)
			: base(message, eventSource, eventCode)
		{
		}

		// Token: 0x060025AC RID: 9644 RVA: 0x000A1B96 File Offset: 0x000A0B96
		protected internal WebAuditEvent(string message, object eventSource, int eventCode, int eventDetailCode)
			: base(message, eventSource, eventCode, eventDetailCode)
		{
		}

		// Token: 0x060025AD RID: 9645 RVA: 0x000A1BA3 File Offset: 0x000A0BA3
		internal WebAuditEvent()
		{
		}

		// Token: 0x060025AE RID: 9646 RVA: 0x000A1BAB File Offset: 0x000A0BAB
		private void InitRequestInformation()
		{
			if (this._requestInfo == null)
			{
				this._requestInfo = new WebRequestInformation();
			}
		}

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x060025AF RID: 9647 RVA: 0x000A1BC0 File Offset: 0x000A0BC0
		public WebRequestInformation RequestInformation
		{
			get
			{
				this.InitRequestInformation();
				return this._requestInfo;
			}
		}

		// Token: 0x060025B0 RID: 9648 RVA: 0x000A1BD0 File Offset: 0x000A0BD0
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

		// Token: 0x060025B1 RID: 9649 RVA: 0x000A1CD0 File Offset: 0x000A0CD0
		internal override void FormatToString(WebEventFormatter formatter, bool includeAppInfo)
		{
			base.FormatToString(formatter, includeAppInfo);
			formatter.AppendLine(string.Empty);
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_request_information"));
			formatter.IndentationLevel++;
			this.RequestInformation.FormatToString(formatter);
			formatter.IndentationLevel--;
		}

		// Token: 0x04001D6B RID: 7531
		private WebRequestInformation _requestInfo;
	}
}
