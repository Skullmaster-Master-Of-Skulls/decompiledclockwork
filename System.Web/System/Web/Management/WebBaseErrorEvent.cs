using System;
using System.Collections.Generic;
using System.Globalization;

namespace System.Web.Management
{
	/// <summary>Serves as the base class for all the health-monitoring error events.</summary>
	// Token: 0x02000190 RID: 400
	public class WebBaseErrorEvent : WebManagementEvent
	{
		// Token: 0x06001574 RID: 5492 RVA: 0x000421EF File Offset: 0x000403EF
		private void Init(Exception e)
		{
			this._exception = e;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Management.WebBaseErrorEvent" /> class.</summary>
		/// <param name="message">The event description.</param>
		/// <param name="eventSource">The object that is the source of the event.</param>
		/// <param name="eventCode">The code associated with the event. When you implement a custom event, the event code must be greater than <see cref="F:System.Web.Management.WebEventCodes.WebExtendedBase" />.</param>
		/// <param name="e">The <see cref="T:System.Exception" /> associated with the error. </param>
		// Token: 0x06001575 RID: 5493 RVA: 0x000421F8 File Offset: 0x000403F8
		protected internal WebBaseErrorEvent(string message, object eventSource, int eventCode, Exception e)
			: base(message, eventSource, eventCode)
		{
			this.Init(e);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Management.WebBaseErrorEvent" /> class.</summary>
		/// <param name="message">The event description.</param>
		/// <param name="eventSource">The object that is the source of the event.</param>
		/// <param name="eventCode">The code associated with the event. When you implement a custom event, the event code must be greater than <see cref="F:System.Web.Management.WebEventCodes.WebExtendedBase" />.</param>
		/// <param name="eventDetailCode">The detailed identifier for the event.</param>
		/// <param name="e">The <see cref="T:System.Exception" /> associated with the error. </param>
		// Token: 0x06001576 RID: 5494 RVA: 0x0004220B File Offset: 0x0004040B
		protected internal WebBaseErrorEvent(string message, object eventSource, int eventCode, int eventDetailCode, Exception e)
			: base(message, eventSource, eventCode, eventDetailCode)
		{
			this.Init(e);
		}

		// Token: 0x06001577 RID: 5495 RVA: 0x00041F07 File Offset: 0x00040107
		internal WebBaseErrorEvent()
		{
		}

		/// <summary>Gets the <see cref="T:System.Exception" /> associated with the error. </summary>
		/// <returns>The <see cref="T:System.Exception" /> associated with the error.</returns>
		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06001578 RID: 5496 RVA: 0x00042220 File Offset: 0x00040420
		public Exception ErrorException
		{
			get
			{
				return this._exception;
			}
		}

		// Token: 0x06001579 RID: 5497 RVA: 0x00042228 File Offset: 0x00040428
		internal override void FormatToString(WebEventFormatter formatter, bool includeAppInfo)
		{
			base.FormatToString(formatter, includeAppInfo);
			if (this._exception == null)
			{
				return;
			}
			Exception ex = this._exception;
			int num = 0;
			while (ex != null && num <= 2)
			{
				formatter.AppendLine(string.Empty);
				if (num == 0)
				{
					formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_exception_information"));
				}
				else
				{
					formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_inner_exception_information", num.ToString(CultureInfo.InstalledUICulture)));
				}
				formatter.IndentationLevel++;
				formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_exception_type", ex.GetType().ToString()));
				formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_exception_message", ex.Message));
				formatter.IndentationLevel--;
				ex = ex.InnerException;
				num++;
			}
		}

		// Token: 0x0600157A RID: 5498 RVA: 0x000422F4 File Offset: 0x000404F4
		internal override void GenerateFieldsForMarshal(List<WebEventFieldData> fields)
		{
			base.GenerateFieldsForMarshal(fields);
			fields.Add(new WebEventFieldData("ExceptionType", this.ErrorException.GetType().ToString(), WebEventFieldType.String));
			fields.Add(new WebEventFieldData("ExceptionMessage", this.ErrorException.Message, WebEventFieldType.String));
		}

		/// <summary>Increments the event-error performance-related counters.</summary>
		// Token: 0x0600157B RID: 5499 RVA: 0x00042345 File Offset: 0x00040545
		protected internal override void IncrementPerfCounters()
		{
			base.IncrementPerfCounters();
			PerfCounters.IncrementCounter(AppPerfCounter.EVENTS_ERROR);
			PerfCounters.IncrementGlobalCounter(GlobalPerfCounter.GLOBAL_EVENTS_ERROR);
		}

		// Token: 0x04001640 RID: 5696
		private Exception _exception;
	}
}
