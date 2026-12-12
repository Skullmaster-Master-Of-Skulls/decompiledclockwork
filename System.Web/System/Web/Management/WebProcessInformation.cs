using System;
using System.Globalization;
using System.Text;

namespace System.Web.Management
{
	/// <summary>Provides information about the worker process that hosts ASP.NET.</summary>
	// Token: 0x02000199 RID: 409
	public sealed class WebProcessInformation
	{
		// Token: 0x060015B8 RID: 5560 RVA: 0x00042D4C File Offset: 0x00040F4C
		internal WebProcessInformation()
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			if (UnsafeNativeMethods.GetModuleFileName(IntPtr.Zero, stringBuilder, 256) == 0)
			{
				this._processName = string.Empty;
			}
			else
			{
				this._processName = stringBuilder.ToString();
				int num = this._processName.LastIndexOf('\\');
				if (num != -1)
				{
					this._processName = this._processName.Substring(num + 1);
				}
			}
			this._processId = SafeNativeMethods.GetCurrentProcessId();
			this._accountName = HttpRuntime.WpUserId;
		}

		/// <summary>Gets the process identifier.</summary>
		/// <returns>The process identifier.</returns>
		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x060015B9 RID: 5561 RVA: 0x00042DD1 File Offset: 0x00040FD1
		public int ProcessID
		{
			get
			{
				return this._processId;
			}
		}

		/// <summary>Gets the name of the process.</summary>
		/// <returns>The name of the process.</returns>
		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x060015BA RID: 5562 RVA: 0x00042DD9 File Offset: 0x00040FD9
		public string ProcessName
		{
			get
			{
				return this._processName;
			}
		}

		/// <summary>Gets the account name for the worker process.</summary>
		/// <returns>The worker process account name.</returns>
		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x060015BB RID: 5563 RVA: 0x00042DE1 File Offset: 0x00040FE1
		public string AccountName
		{
			get
			{
				if (this._accountName == null)
				{
					return string.Empty;
				}
				return this._accountName;
			}
		}

		/// <summary>Formats the application information.</summary>
		/// <param name="formatter">The <see cref="T:System.Web.Management.WebEventFormatter" /> that contains the tab and indentation settings used to format the Web health event information.</param>
		// Token: 0x060015BC RID: 5564 RVA: 0x00042DF8 File Offset: 0x00040FF8
		public void FormatToString(WebEventFormatter formatter)
		{
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_process_id", this.ProcessID.ToString(CultureInfo.InstalledUICulture)));
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_process_name", this.ProcessName));
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_account_name", this.AccountName));
		}

		// Token: 0x04001649 RID: 5705
		private int _processId;

		// Token: 0x0400164A RID: 5706
		private string _processName;

		// Token: 0x0400164B RID: 5707
		private string _accountName;
	}
}
