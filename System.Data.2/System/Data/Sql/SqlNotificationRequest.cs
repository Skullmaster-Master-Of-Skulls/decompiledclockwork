using System;
using System.Data.Common;

namespace System.Data.Sql
{
	/// <summary>Represents a request for notification for a given command.</summary>
	// Token: 0x0200014D RID: 333
	public sealed class SqlNotificationRequest
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Data.Sql.SqlNotificationRequest" /> class with default values.</summary>
		// Token: 0x06001366 RID: 4966 RVA: 0x0009A570 File Offset: 0x00099970
		public SqlNotificationRequest()
			: this(null, null, 0)
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:System.Data.Sql.SqlNotificationRequest" /> class with a user-defined string that identifies a particular notification request, the name of a predefined SQL Server 2005 Service Broker service name, and the time-out period, measured in seconds.</summary>
		/// <param name="userData">A string that contains an application-specific identifier for this notification. It is not used by the notifications infrastructure, but it allows you to associate notifications with the application state. The value indicated in this parameter is included in the Service Broker queue message.</param>
		/// <param name="options">A string that contains the Service Broker service name where notification messages are posted, and it must include a database name or a Service Broker instance GUID that restricts the scope of the service name lookup to a particular database.  
		///  For more information about the format of the <paramref name="options" /> parameter, see <see cref="P:System.Data.Sql.SqlNotificationRequest.Options" />.</param>
		/// <param name="timeout">The time, in seconds, to wait for a notification message.</param>
		/// <exception cref="T:System.ArgumentNullException">The value of the <paramref name="options" /> parameter is NULL.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="options" /> or <paramref name="userData" /> parameter is longer than <see langword="uint16.MaxValue" /> or the value in the <paramref name="timeout" /> parameter is less than zero.</exception>
		// Token: 0x06001367 RID: 4967 RVA: 0x0009A588 File Offset: 0x00099988
		public SqlNotificationRequest(string userData, string options, int timeout)
		{
			this.UserData = userData;
			this.Timeout = timeout;
			this.Options = options;
		}

		/// <summary>Gets or sets the SQL Server Service Broker service name where notification messages are posted.</summary>
		/// <returns>
		///   <see langword="string" /> that contains the SQL Server 2005 Service Broker service name where notification messages are posted and the database or service broker instance GUID to scope the server name lookup.</returns>
		/// <exception cref="T:System.ArgumentNullException">The value is NULL.</exception>
		/// <exception cref="T:System.ArgumentException">The value is longer than <see langword="uint16.MaxValue" />.</exception>
		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06001368 RID: 4968 RVA: 0x0009A5B0 File Offset: 0x000999B0
		// (set) Token: 0x06001369 RID: 4969 RVA: 0x0009A5C4 File Offset: 0x000999C4
		public string Options
		{
			get
			{
				return this._options;
			}
			set
			{
				if (value != null && 65535 < value.Length)
				{
					throw ADP.ArgumentOutOfRange(string.Empty, "Service");
				}
				this._options = value;
			}
		}

		/// <summary>Gets or sets a value that specifies how long SQL Server waits for a change to occur before the operation times out.</summary>
		/// <returns>A signed integer value that specifies, in seconds, how long SQL Server waits for a change to occur before the operation times out.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value is less than zero.</exception>
		// Token: 0x170002DF RID: 735
		// (get) Token: 0x0600136A RID: 4970 RVA: 0x0009A5F8 File Offset: 0x000999F8
		// (set) Token: 0x0600136B RID: 4971 RVA: 0x0009A60C File Offset: 0x00099A0C
		public int Timeout
		{
			get
			{
				return this._timeout;
			}
			set
			{
				if (0 > value)
				{
					throw ADP.ArgumentOutOfRange(string.Empty, "Timeout");
				}
				this._timeout = value;
			}
		}

		/// <summary>Gets or sets an application-specific identifier for this notification.</summary>
		/// <returns>A <see langword="string" /> value of the application-specific identifier for this notification.</returns>
		/// <exception cref="T:System.ArgumentException">The value is longer than <see langword="uint16.MaxValue" />.</exception>
		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x0600136C RID: 4972 RVA: 0x0009A634 File Offset: 0x00099A34
		// (set) Token: 0x0600136D RID: 4973 RVA: 0x0009A648 File Offset: 0x00099A48
		public string UserData
		{
			get
			{
				return this._userData;
			}
			set
			{
				if (value != null && 65535 < value.Length)
				{
					throw ADP.ArgumentOutOfRange(string.Empty, "UserData");
				}
				this._userData = value;
			}
		}

		// Token: 0x04000D3B RID: 3387
		private string _userData;

		// Token: 0x04000D3C RID: 3388
		private string _options;

		// Token: 0x04000D3D RID: 3389
		private int _timeout;
	}
}
