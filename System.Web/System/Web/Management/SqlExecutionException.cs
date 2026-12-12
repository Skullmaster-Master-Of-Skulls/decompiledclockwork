using System;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Web.Management
{
	/// <summary>Defines a class for SQL execution exceptions in the <see cref="N:System.Web.Management" /> namespace.</summary>
	// Token: 0x02000178 RID: 376
	[Serializable]
	public sealed class SqlExecutionException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Management.SqlExecutionException" /> class.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="server">The SQL Server instance against which the SQL commands are run.</param>
		/// <param name="database">The database against which the SQL commands are run.</param>
		/// <param name="sqlFile">The name of the installation file containing the SQL commands being run.</param>
		/// <param name="commands">The SQL commands being run when the exception occurred.</param>
		/// <param name="sqlException">The <see cref="T:System.Data.SqlClient.SqlException" /> encountered when processing the SQL commands.</param>
		// Token: 0x060014AA RID: 5290 RVA: 0x0003E262 File Offset: 0x0003C462
		public SqlExecutionException(string message, string server, string database, string sqlFile, string commands, SqlException sqlException)
			: base(message)
		{
			this._server = server;
			this._database = database;
			this._sqlFile = sqlFile;
			this._commands = commands;
			this._sqlException = sqlException;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Management.SqlExecutionException" /> class using the passed message.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		// Token: 0x060014AB RID: 5291 RVA: 0x0003E291 File Offset: 0x0003C491
		public SqlExecutionException(string message)
			: base(message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Management.SqlExecutionException" /> class using the passed message and exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="innerException">The <see cref="T:System.Exception" /> encountered.</param>
		// Token: 0x060014AC RID: 5292 RVA: 0x0003E29A File Offset: 0x0003C49A
		public SqlExecutionException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Management.SqlExecutionException" /> class using default values.</summary>
		// Token: 0x060014AD RID: 5293 RVA: 0x0003E2A4 File Offset: 0x0003C4A4
		public SqlExecutionException()
		{
		}

		// Token: 0x060014AE RID: 5294 RVA: 0x0003E2AC File Offset: 0x0003C4AC
		private SqlExecutionException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this._server = info.GetString("_server");
			this._database = info.GetString("_database");
			this._sqlFile = info.GetString("_sqlFile");
			this._commands = info.GetString("_commands");
			this._sqlException = (SqlException)info.GetValue("_sqlException", typeof(SqlException));
		}

		/// <summary>Allows the exception to be serialized.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object to use.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> object to use.</param>
		// Token: 0x060014AF RID: 5295 RVA: 0x0003E328 File Offset: 0x0003C528
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("_server", this._server);
			info.AddValue("_database", this._database);
			info.AddValue("_sqlFile", this._sqlFile);
			info.AddValue("_commands", this._commands);
			info.AddValue("_sqlException", this._sqlException);
		}

		/// <summary>Gets the SQL Server instance being accessed when the exception occurred.</summary>
		/// <returns>The name of the SQL Server instance being accessed when the exception occurred.</returns>
		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x060014B0 RID: 5296 RVA: 0x0003E392 File Offset: 0x0003C592
		public string Server
		{
			get
			{
				return this._server;
			}
		}

		/// <summary>Gets the name of the database being accessed when the exception occurred.</summary>
		/// <returns>The name of the database being accessed when the exception occurred.</returns>
		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x060014B1 RID: 5297 RVA: 0x0003E39A File Offset: 0x0003C59A
		public string Database
		{
			get
			{
				return this._database;
			}
		}

		/// <summary>Gets the path and name of the file containing the SQL commands being run when the exception occurred.</summary>
		/// <returns>The path and name of the file that contains the SQL commands being run when the exception occurred.</returns>
		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x060014B2 RID: 5298 RVA: 0x0003E3A2 File Offset: 0x0003C5A2
		public string SqlFile
		{
			get
			{
				return this._sqlFile;
			}
		}

		/// <summary>Gets the SQL commands being run when the exception occurred.</summary>
		/// <returns>The SQL commands being run when the exception occurred.</returns>
		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x060014B3 RID: 5299 RVA: 0x0003E3AA File Offset: 0x0003C5AA
		public string Commands
		{
			get
			{
				return this._commands;
			}
		}

		/// <summary>Gets the exception encountered when processing the SQL commands.</summary>
		/// <returns>The <see cref="T:System.Data.SqlClient.SqlException" /> encountered when processing the SQL commands.</returns>
		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x060014B4 RID: 5300 RVA: 0x0003E3B2 File Offset: 0x0003C5B2
		public SqlException Exception
		{
			get
			{
				return this._sqlException;
			}
		}

		// Token: 0x0400157B RID: 5499
		private string _server;

		// Token: 0x0400157C RID: 5500
		private string _database;

		// Token: 0x0400157D RID: 5501
		private string _sqlFile;

		// Token: 0x0400157E RID: 5502
		private string _commands;

		// Token: 0x0400157F RID: 5503
		private SqlException _sqlException;
	}
}
