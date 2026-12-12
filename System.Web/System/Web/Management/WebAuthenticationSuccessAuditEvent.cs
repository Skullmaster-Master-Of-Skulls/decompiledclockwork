using System;
using System.Collections.Generic;

namespace System.Web.Management
{
	/// <summary>Provides information about successful authentication events. </summary>
	// Token: 0x02000198 RID: 408
	public class WebAuthenticationSuccessAuditEvent : WebSuccessAuditEvent
	{
		// Token: 0x060015B1 RID: 5553 RVA: 0x00042CBD File Offset: 0x00040EBD
		private void Init(string name)
		{
			this._nameToAuthenticate = name;
		}

		/// <summary>Initializes the <see cref="T:System.Web.Management.WebAuthenticationSuccessAuditEvent" /> class using the supplied parameters.</summary>
		/// <param name="message">The event description. </param>
		/// <param name="eventSource">The object that is the source of the event.</param>
		/// <param name="eventCode">The code associated with the event. When you implement a custom event, the event code must be greater than <see cref="F:System.Web.Management.WebEventCodes.WebExtendedBase" />. </param>
		/// <param name="nameToAuthenticate">The name of the authenticated user.</param>
		// Token: 0x060015B2 RID: 5554 RVA: 0x00042CC6 File Offset: 0x00040EC6
		protected internal WebAuthenticationSuccessAuditEvent(string message, object eventSource, int eventCode, string nameToAuthenticate)
			: base(message, eventSource, eventCode)
		{
			this.Init(nameToAuthenticate);
		}

		/// <summary>Initializes the <see cref="T:System.Web.Management.WebSuccessAuditEvent" /> class using the supplied parameters.</summary>
		/// <param name="message">The event description. </param>
		/// <param name="eventSource">The object that is the source of the event. </param>
		/// <param name="eventCode">The code associated with the event. When you implement a custom event, the event code must be greater than <see cref="F:System.Web.Management.WebEventCodes.WebExtendedBase" />. </param>
		/// <param name="eventDetailCode">The <see cref="T:System.Web.Management.WebEventCodes" /> value that specifies the detailed identifier for the event. </param>
		/// <param name="nameToAuthenticate">The name of the authenticated user. </param>
		// Token: 0x060015B3 RID: 5555 RVA: 0x00042CD9 File Offset: 0x00040ED9
		protected internal WebAuthenticationSuccessAuditEvent(string message, object eventSource, int eventCode, int eventDetailCode, string nameToAuthenticate)
			: base(message, eventSource, eventCode, eventDetailCode)
		{
			this.Init(nameToAuthenticate);
		}

		// Token: 0x060015B4 RID: 5556 RVA: 0x00042CEE File Offset: 0x00040EEE
		internal WebAuthenticationSuccessAuditEvent()
		{
		}

		/// <summary>Gets the name of the authenticated user.</summary>
		/// <returns>The name of the authenticated user.</returns>
		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x060015B5 RID: 5557 RVA: 0x00042CF6 File Offset: 0x00040EF6
		public string NameToAuthenticate
		{
			get
			{
				return this._nameToAuthenticate;
			}
		}

		// Token: 0x060015B6 RID: 5558 RVA: 0x00042CFE File Offset: 0x00040EFE
		internal override void GenerateFieldsForMarshal(List<WebEventFieldData> fields)
		{
			base.GenerateFieldsForMarshal(fields);
			fields.Add(new WebEventFieldData("NameToAuthenticate", this.NameToAuthenticate, WebEventFieldType.String));
		}

		// Token: 0x060015B7 RID: 5559 RVA: 0x00042D1E File Offset: 0x00040F1E
		internal override void FormatToString(WebEventFormatter formatter, bool includeAppInfo)
		{
			base.FormatToString(formatter, includeAppInfo);
			formatter.AppendLine(string.Empty);
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_name_to_authenticate", this._nameToAuthenticate));
		}

		// Token: 0x04001648 RID: 5704
		private string _nameToAuthenticate;
	}
}
