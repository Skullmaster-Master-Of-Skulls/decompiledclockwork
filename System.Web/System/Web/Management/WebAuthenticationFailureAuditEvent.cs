using System;
using System.Collections.Generic;

namespace System.Web.Management
{
	/// <summary>Provides information about ASP.NET authentication failures. </summary>
	// Token: 0x02000195 RID: 405
	public class WebAuthenticationFailureAuditEvent : WebFailureAuditEvent
	{
		// Token: 0x060015A0 RID: 5536 RVA: 0x00042AAA File Offset: 0x00040CAA
		private void Init(string name)
		{
			this._nameToAuthenticate = name;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Management.WebAuthenticationFailureAuditEvent" /> class with the specified event parameters.</summary>
		/// <param name="message">The event description. </param>
		/// <param name="eventSource">The object that is the source of the event.</param>
		/// <param name="eventCode">The <see cref="T:System.Web.Management.WebEventCodes" /> value associated with the event.</param>
		/// <param name="nameToAuthenticate">The name of the user to authenticate.</param>
		// Token: 0x060015A1 RID: 5537 RVA: 0x00042AB3 File Offset: 0x00040CB3
		protected internal WebAuthenticationFailureAuditEvent(string message, object eventSource, int eventCode, string nameToAuthenticate)
			: base(message, eventSource, eventCode)
		{
			this.Init(nameToAuthenticate);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Management.WebAuthenticationFailureAuditEvent" /> class with the specified event parameters.</summary>
		/// <param name="message">The event description. </param>
		/// <param name="eventSource">The object that is the source of the event. </param>
		/// <param name="eventCode">The code associated with the event. When you implement a custom event, the event code must be greater than <see cref="F:System.Web.Management.WebEventCodes.WebExtendedBase" />.</param>
		/// <param name="eventDetailCode">The <see cref="T:System.Web.Management.WebEventCodes" /> value that specifies the detailed identifier for the event.</param>
		/// <param name="nameToAuthenticate">The name of the user to authenticate. </param>
		// Token: 0x060015A2 RID: 5538 RVA: 0x00042AC6 File Offset: 0x00040CC6
		protected internal WebAuthenticationFailureAuditEvent(string message, object eventSource, int eventCode, int eventDetailCode, string nameToAuthenticate)
			: base(message, eventSource, eventCode, eventDetailCode)
		{
			this.Init(nameToAuthenticate);
		}

		// Token: 0x060015A3 RID: 5539 RVA: 0x00042ADB File Offset: 0x00040CDB
		internal WebAuthenticationFailureAuditEvent()
		{
		}

		/// <summary>Gets the name of the user to authenticate.</summary>
		/// <returns>The name of the user to authenticate.</returns>
		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x060015A4 RID: 5540 RVA: 0x00042AE3 File Offset: 0x00040CE3
		public string NameToAuthenticate
		{
			get
			{
				return this._nameToAuthenticate;
			}
		}

		// Token: 0x060015A5 RID: 5541 RVA: 0x00042AEB File Offset: 0x00040CEB
		internal override void GenerateFieldsForMarshal(List<WebEventFieldData> fields)
		{
			base.GenerateFieldsForMarshal(fields);
			fields.Add(new WebEventFieldData("NameToAuthenticate", this.NameToAuthenticate, WebEventFieldType.String));
		}

		// Token: 0x060015A6 RID: 5542 RVA: 0x00042B0B File Offset: 0x00040D0B
		internal override void FormatToString(WebEventFormatter formatter, bool includeAppInfo)
		{
			base.FormatToString(formatter, includeAppInfo);
			formatter.AppendLine(string.Empty);
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_name_to_authenticate", this._nameToAuthenticate));
		}

		// Token: 0x04001646 RID: 5702
		private string _nameToAuthenticate;
	}
}
