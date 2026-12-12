using System;
using System.Data.Common;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for an event that is raised by the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control after a data operation has completed.</summary>
	// Token: 0x020004D8 RID: 1240
	public class SqlDataSourceStatusEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.SqlDataSourceStatusEventArgs" /> class, using the specified output parameters, return value, and number of rows affected by the database operation.</summary>
		/// <param name="command">The <see cref="T:System.Data.Common.DbCommand" /> that represents the database query, command, or stored procedure that is submitted to the database by the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control. </param>
		/// <param name="affectedRows">The number of rows affected by the database operation, if applicable. </param>
		/// <param name="exception">An <see cref="T:System.Exception" /> thrown by the database operation, if applicable.</param>
		// Token: 0x06003D93 RID: 15763 RVA: 0x000C61BA File Offset: 0x000C43BA
		public SqlDataSourceStatusEventArgs(DbCommand command, int affectedRows, Exception exception)
		{
			this._command = command;
			this._affectedRows = affectedRows;
			this._exception = exception;
		}

		/// <summary>Gets the number of rows affected by a database operation.</summary>
		/// <returns>The number of rows affected by a database operation. The default value is -1.</returns>
		// Token: 0x170011FA RID: 4602
		// (get) Token: 0x06003D94 RID: 15764 RVA: 0x000C61D7 File Offset: 0x000C43D7
		public int AffectedRows
		{
			get
			{
				return this._affectedRows;
			}
		}

		/// <summary>Gets the database command submitted to the database.</summary>
		/// <returns>The <see cref="T:System.Data.Common.DbCommand" /> object that represents the database command submitted to the database.</returns>
		// Token: 0x170011FB RID: 4603
		// (get) Token: 0x06003D95 RID: 15765 RVA: 0x000C61DF File Offset: 0x000C43DF
		public DbCommand Command
		{
			get
			{
				return this._command;
			}
		}

		/// <summary>Gets a wrapper for any exceptions thrown by the database during a data operation.</summary>
		/// <returns>An <see cref="T:System.Exception" /> that wraps any exceptions thrown by the database in its <see cref="P:System.Exception.InnerException" /> property.</returns>
		// Token: 0x170011FC RID: 4604
		// (get) Token: 0x06003D96 RID: 15766 RVA: 0x000C61E7 File Offset: 0x000C43E7
		public Exception Exception
		{
			get
			{
				return this._exception;
			}
		}

		/// <summary>Gets or sets a value indicating whether an exception thrown by the database has been handled.</summary>
		/// <returns>
		///     <see langword="true" /> if an exception thrown by the database has been handled and should not be thrown by the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control; otherwise, <see langword="false" />.</returns>
		// Token: 0x170011FD RID: 4605
		// (get) Token: 0x06003D97 RID: 15767 RVA: 0x000C61EF File Offset: 0x000C43EF
		// (set) Token: 0x06003D98 RID: 15768 RVA: 0x000C61F7 File Offset: 0x000C43F7
		public bool ExceptionHandled
		{
			get
			{
				return this._exceptionHandled;
			}
			set
			{
				this._exceptionHandled = value;
			}
		}

		// Token: 0x040023C5 RID: 9157
		private DbCommand _command;

		// Token: 0x040023C6 RID: 9158
		private Exception _exception;

		// Token: 0x040023C7 RID: 9159
		private bool _exceptionHandled;

		// Token: 0x040023C8 RID: 9160
		private int _affectedRows;
	}
}
