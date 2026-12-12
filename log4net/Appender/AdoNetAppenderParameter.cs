using System;
using System.Data;
using log4net.Core;
using log4net.Layout;

namespace log4net.Appender
{
	/// <summary>
	/// Parameter type used by the <see cref="T:log4net.Appender.AdoNetAppender" />.
	/// </summary>
	/// <remarks>
	/// <para>
	/// This class provides the basic database parameter properties
	/// as defined by the <see cref="T:System.Data.IDbDataParameter" /> interface.
	/// </para>
	/// <para>This type can be subclassed to provide database specific
	/// functionality. The two methods that are called externally are
	/// <see cref="M:log4net.Appender.AdoNetAppenderParameter.Prepare(System.Data.IDbCommand)" /> and <see cref="M:log4net.Appender.AdoNetAppenderParameter.FormatValue(System.Data.IDbCommand,log4net.Core.LoggingEvent)" />.
	/// </para>
	/// </remarks>
	// Token: 0x02000009 RID: 9
	public class AdoNetAppenderParameter
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.Appender.AdoNetAppenderParameter" /> class.
		/// </summary>
		/// <remarks>
		/// Default constructor for the AdoNetAppenderParameter class.
		/// </remarks>
		// Token: 0x0600005B RID: 91 RVA: 0x00003059 File Offset: 0x00001259
		public AdoNetAppenderParameter()
		{
			this.Precision = 0;
			this.Scale = 0;
			this.Size = 0;
		}

		/// <summary>
		/// Gets or sets the name of this parameter.
		/// </summary>
		/// <value>
		/// The name of this parameter.
		/// </value>
		/// <remarks>
		/// <para>
		/// The name of this parameter. The parameter name
		/// must match up to a named parameter to the SQL stored procedure
		/// or prepared statement.
		/// </para>
		/// </remarks>
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600005C RID: 92 RVA: 0x0000307D File Offset: 0x0000127D
		// (set) Token: 0x0600005D RID: 93 RVA: 0x00003085 File Offset: 0x00001285
		public string ParameterName
		{
			get
			{
				return this.m_parameterName;
			}
			set
			{
				this.m_parameterName = value;
			}
		}

		/// <summary>
		/// Gets or sets the database type for this parameter.
		/// </summary>
		/// <value>
		/// The database type for this parameter.
		/// </value>
		/// <remarks>
		/// <para>
		/// The database type for this parameter. This property should
		/// be set to the database type from the <see cref="P:log4net.Appender.AdoNetAppenderParameter.DbType" />
		/// enumeration. See <see cref="P:System.Data.IDataParameter.DbType" />.
		/// </para>
		/// <para>
		/// This property is optional. If not specified the ADO.NET provider 
		/// will attempt to infer the type from the value.
		/// </para>
		/// </remarks>
		/// <seealso cref="P:System.Data.IDataParameter.DbType" />
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600005E RID: 94 RVA: 0x0000308E File Offset: 0x0000128E
		// (set) Token: 0x0600005F RID: 95 RVA: 0x00003096 File Offset: 0x00001296
		public DbType DbType
		{
			get
			{
				return this.m_dbType;
			}
			set
			{
				this.m_dbType = value;
				this.m_inferType = false;
			}
		}

		/// <summary>
		/// Gets or sets the precision for this parameter.
		/// </summary>
		/// <value>
		/// The precision for this parameter.
		/// </value>
		/// <remarks>
		/// <para>
		/// The maximum number of digits used to represent the Value.
		/// </para>
		/// <para>
		/// This property is optional. If not specified the ADO.NET provider 
		/// will attempt to infer the precision from the value.
		/// </para>
		/// </remarks>
		/// <seealso cref="P:System.Data.IDbDataParameter.Precision" />
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000060 RID: 96 RVA: 0x000030A6 File Offset: 0x000012A6
		// (set) Token: 0x06000061 RID: 97 RVA: 0x000030AE File Offset: 0x000012AE
		public byte Precision
		{
			get
			{
				return this.m_precision;
			}
			set
			{
				this.m_precision = value;
			}
		}

		/// <summary>
		/// Gets or sets the scale for this parameter.
		/// </summary>
		/// <value>
		/// The scale for this parameter.
		/// </value>
		/// <remarks>
		/// <para>
		/// The number of decimal places to which Value is resolved.
		/// </para>
		/// <para>
		/// This property is optional. If not specified the ADO.NET provider 
		/// will attempt to infer the scale from the value.
		/// </para>
		/// </remarks>
		/// <seealso cref="P:System.Data.IDbDataParameter.Scale" />
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000062 RID: 98 RVA: 0x000030B7 File Offset: 0x000012B7
		// (set) Token: 0x06000063 RID: 99 RVA: 0x000030BF File Offset: 0x000012BF
		public byte Scale
		{
			get
			{
				return this.m_scale;
			}
			set
			{
				this.m_scale = value;
			}
		}

		/// <summary>
		/// Gets or sets the size for this parameter.
		/// </summary>
		/// <value>
		/// The size for this parameter.
		/// </value>
		/// <remarks>
		/// <para>
		/// The maximum size, in bytes, of the data within the column.
		/// </para>
		/// <para>
		/// This property is optional. If not specified the ADO.NET provider 
		/// will attempt to infer the size from the value.
		/// </para>
		/// <para>
		/// For BLOB data types like VARCHAR(max) it may be impossible to infer the value automatically, use -1 as the size in this case.
		/// </para>
		/// </remarks>
		/// <seealso cref="P:System.Data.IDbDataParameter.Size" />
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000064 RID: 100 RVA: 0x000030C8 File Offset: 0x000012C8
		// (set) Token: 0x06000065 RID: 101 RVA: 0x000030D0 File Offset: 0x000012D0
		public int Size
		{
			get
			{
				return this.m_size;
			}
			set
			{
				this.m_size = value;
			}
		}

		/// <summary>
		/// Gets or sets the <see cref="T:log4net.Layout.IRawLayout" /> to use to 
		/// render the logging event into an object for this 
		/// parameter.
		/// </summary>
		/// <value>
		/// The <see cref="T:log4net.Layout.IRawLayout" /> used to render the
		/// logging event into an object for this parameter.
		/// </value>
		/// <remarks>
		/// <para>
		/// The <see cref="T:log4net.Layout.IRawLayout" /> that renders the value for this
		/// parameter.
		/// </para>
		/// <para>
		/// The <see cref="T:log4net.Layout.RawLayoutConverter" /> can be used to adapt
		/// any <see cref="T:log4net.Layout.ILayout" /> into a <see cref="T:log4net.Layout.IRawLayout" />
		/// for use in the property.
		/// </para>
		/// </remarks>
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000066 RID: 102 RVA: 0x000030D9 File Offset: 0x000012D9
		// (set) Token: 0x06000067 RID: 103 RVA: 0x000030E1 File Offset: 0x000012E1
		public IRawLayout Layout
		{
			get
			{
				return this.m_layout;
			}
			set
			{
				this.m_layout = value;
			}
		}

		/// <summary>
		/// Prepare the specified database command object.
		/// </summary>
		/// <param name="command">The command to prepare.</param>
		/// <remarks>
		/// <para>
		/// Prepares the database command object by adding
		/// this parameter to its collection of parameters.
		/// </para>
		/// </remarks>
		// Token: 0x06000068 RID: 104 RVA: 0x000030EC File Offset: 0x000012EC
		public virtual void Prepare(IDbCommand command)
		{
			IDbDataParameter dbDataParameter = command.CreateParameter();
			dbDataParameter.ParameterName = this.ParameterName;
			if (!this.m_inferType)
			{
				dbDataParameter.DbType = this.DbType;
			}
			if (this.Precision != 0)
			{
				dbDataParameter.Precision = this.Precision;
			}
			if (this.Scale != 0)
			{
				dbDataParameter.Scale = this.Scale;
			}
			if (this.Size != 0)
			{
				dbDataParameter.Size = this.Size;
			}
			command.Parameters.Add(dbDataParameter);
		}

		/// <summary>
		/// Renders the logging event and set the parameter value in the command.
		/// </summary>
		/// <param name="command">The command containing the parameter.</param>
		/// <param name="loggingEvent">The event to be rendered.</param>
		/// <remarks>
		/// <para>
		/// Renders the logging event using this parameters layout
		/// object. Sets the value of the parameter on the command object.
		/// </para>
		/// </remarks>
		// Token: 0x06000069 RID: 105 RVA: 0x0000316C File Offset: 0x0000136C
		public virtual void FormatValue(IDbCommand command, LoggingEvent loggingEvent)
		{
			IDbDataParameter dbDataParameter = (IDbDataParameter)command.Parameters[this.ParameterName];
			object obj = this.Layout.Format(loggingEvent);
			if (obj == null)
			{
				obj = DBNull.Value;
			}
			dbDataParameter.Value = obj;
		}

		/// <summary>
		/// The name of this parameter.
		/// </summary>
		// Token: 0x04000021 RID: 33
		private string m_parameterName;

		/// <summary>
		/// The database type for this parameter.
		/// </summary>
		// Token: 0x04000022 RID: 34
		private DbType m_dbType;

		/// <summary>
		/// Flag to infer type rather than use the DbType
		/// </summary>
		// Token: 0x04000023 RID: 35
		private bool m_inferType = true;

		/// <summary>
		/// The precision for this parameter.
		/// </summary>
		// Token: 0x04000024 RID: 36
		private byte m_precision;

		/// <summary>
		/// The scale for this parameter.
		/// </summary>
		// Token: 0x04000025 RID: 37
		private byte m_scale;

		/// <summary>
		/// The size for this parameter.
		/// </summary>
		// Token: 0x04000026 RID: 38
		private int m_size;

		/// <summary>
		/// The <see cref="T:log4net.Layout.IRawLayout" /> to use to render the
		/// logging event into an object for this parameter.
		/// </summary>
		// Token: 0x04000027 RID: 39
		private IRawLayout m_layout;
	}
}
