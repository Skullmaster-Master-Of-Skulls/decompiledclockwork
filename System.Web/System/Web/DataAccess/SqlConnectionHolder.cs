using System;
using System.Data.SqlClient;

namespace System.Web.DataAccess
{
	// Token: 0x020001B0 RID: 432
	internal sealed class SqlConnectionHolder
	{
		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06001665 RID: 5733 RVA: 0x00047334 File Offset: 0x00045534
		internal SqlConnection Connection
		{
			get
			{
				return this._Connection;
			}
		}

		// Token: 0x06001666 RID: 5734 RVA: 0x0004733C File Offset: 0x0004553C
		internal SqlConnectionHolder(string connectionString)
		{
			try
			{
				this._Connection = new SqlConnection(connectionString);
			}
			catch (ArgumentException ex)
			{
				throw new ArgumentException(SR.GetString("SqlError_Connection_String"), "connectionString", ex);
			}
		}

		// Token: 0x06001667 RID: 5735 RVA: 0x00047384 File Offset: 0x00045584
		internal void Open(HttpContext context, bool revertImpersonate)
		{
			if (this._Opened)
			{
				return;
			}
			if (revertImpersonate)
			{
				using (new ApplicationImpersonationContext())
				{
					this.Connection.Open();
					goto IL_0034;
				}
			}
			this.Connection.Open();
			IL_0034:
			this._Opened = true;
		}

		// Token: 0x06001668 RID: 5736 RVA: 0x000473DC File Offset: 0x000455DC
		internal void Close()
		{
			if (!this._Opened)
			{
				return;
			}
			this.Connection.Close();
			this._Opened = false;
		}

		// Token: 0x0400169F RID: 5791
		internal SqlConnection _Connection;

		// Token: 0x040016A0 RID: 5792
		private bool _Opened;
	}
}
