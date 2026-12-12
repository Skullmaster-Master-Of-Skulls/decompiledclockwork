using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// The class that is the event arguments object for the <see cref="E:Telerik.Web.UI.RadNotification.CallbackUpdate" /> event handler.
	/// </summary>
	// Token: 0x02000EB9 RID: 3769
	public class RadNotificationEventArgs : EventArgs
	{
		/// <summary>
		/// Contructor for the class based on the <see cref="P:Telerik.Web.UI.RadNotification.Value" /> property of the control.
		/// </summary>
		/// <param name="val"></param>
		// Token: 0x06008FED RID: 36845 RVA: 0x00206CFA File Offset: 0x00204EFA
		public RadNotificationEventArgs(string val)
		{
			this._value = val;
		}

		/// <summary>
		/// Passes the <see cref="P:Telerik.Web.UI.RadNotification.Value" /> property of the notification to/from the handler for the load-on-demand mechanism.
		/// </summary>
		// Token: 0x17002D94 RID: 11668
		// (get) Token: 0x06008FEE RID: 36846 RVA: 0x00206D09 File Offset: 0x00204F09
		// (set) Token: 0x06008FEF RID: 36847 RVA: 0x00206D11 File Offset: 0x00204F11
		public string Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x0400280D RID: 10253
		private string _value;
	}
}
