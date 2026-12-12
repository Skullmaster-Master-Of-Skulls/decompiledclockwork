using System;
using System.Diagnostics;
using System.Globalization;
using System.Threading;

namespace System.Web.Management
{
	/// <summary>Provides information about the state of a thread in an ASP.NET process.</summary>
	// Token: 0x0200019D RID: 413
	public sealed class WebThreadInformation
	{
		// Token: 0x060015DA RID: 5594 RVA: 0x000434B4 File Offset: 0x000416B4
		internal WebThreadInformation(Exception exception)
		{
			this._threadId = Thread.CurrentThread.ManagedThreadId;
			this._accountName = HttpApplication.GetCurrentWindowsIdentityWithAssert().Name;
			if (exception != null)
			{
				this._stackTrace = new StackTrace(exception, true).ToString();
				this._isImpersonating = exception.Data.Contains("ASPIMPERSONATING");
				return;
			}
			this._stackTrace = string.Empty;
			this._isImpersonating = false;
		}

		/// <summary>Gets the current thread identifier.</summary>
		/// <returns>The current thread identifier.</returns>
		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x060015DB RID: 5595 RVA: 0x00043525 File Offset: 0x00041725
		public int ThreadID
		{
			get
			{
				return this._threadId;
			}
		}

		/// <summary>Gets the thread account name.</summary>
		/// <returns>The thread account name.</returns>
		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x060015DC RID: 5596 RVA: 0x0004352D File Offset: 0x0004172D
		public string ThreadAccountName
		{
			get
			{
				return this._accountName;
			}
		}

		/// <summary>Gets the current thread-managed stack trace.</summary>
		/// <returns>The thread-managed stack trace.</returns>
		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x060015DD RID: 5597 RVA: 0x00043535 File Offset: 0x00041735
		public string StackTrace
		{
			get
			{
				return this._stackTrace;
			}
		}

		/// <summary>Gets the current thread-impersonation mode.</summary>
		/// <returns>
		///     <see langword="true" /> if the thread is executing in impersonation mode; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x060015DE RID: 5598 RVA: 0x0004353D File Offset: 0x0004173D
		public bool IsImpersonating
		{
			get
			{
				return this._isImpersonating;
			}
		}

		/// <summary>Formats thread-related information.</summary>
		/// <param name="formatter">The <see cref="T:System.Web.Management.WebEventFormatter" /> that contains the tab and indentation settings used to format the Web health event information.</param>
		// Token: 0x060015DF RID: 5599 RVA: 0x00043548 File Offset: 0x00041748
		public void FormatToString(WebEventFormatter formatter)
		{
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_thread_id", this.ThreadID.ToString(CultureInfo.InstalledUICulture)));
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_thread_account_name", this.ThreadAccountName));
			if (this.IsImpersonating)
			{
				formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_is_impersonating"));
			}
			else
			{
				formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_is_not_impersonating"));
			}
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_stack_trace", this.StackTrace));
		}

		// Token: 0x04001663 RID: 5731
		private int _threadId;

		// Token: 0x04001664 RID: 5732
		private string _accountName;

		// Token: 0x04001665 RID: 5733
		private string _stackTrace;

		// Token: 0x04001666 RID: 5734
		private bool _isImpersonating;

		// Token: 0x04001667 RID: 5735
		internal const string IsImpersonatingKey = "ASPIMPERSONATING";
	}
}
