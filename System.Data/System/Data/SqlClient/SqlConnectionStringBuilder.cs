using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Data.Common;
using System.Globalization;
using System.Reflection;

namespace System.Data.SqlClient
{
	// Token: 0x020002D7 RID: 727
	[TypeConverter(typeof(SqlConnectionStringBuilder.SqlConnectionStringBuilderConverter))]
	[DefaultProperty("DataSource")]
	public sealed class SqlConnectionStringBuilder : DbConnectionStringBuilder
	{
		// Token: 0x0600252F RID: 9519 RVA: 0x0029AF68 File Offset: 0x0029A368
		static SqlConnectionStringBuilder()
		{
			string[] array = new string[]
			{
				null, null, null, null, null, null, null, null, null, null,
				null, null, null, null, null, null, null, null, null, null,
				null, null, null, null, null, null, null, null, null, null,
				"ApplicationIntent"
			};
			array[23] = "Application Name";
			array[12] = "Asynchronous Processing";
			array[2] = "AttachDbFilename";
			array[13] = "Connection Reset";
			array[27] = "Context Connection";
			array[16] = "Connect Timeout";
			array[24] = "Current Language";
			array[0] = "Data Source";
			array[17] = "Encrypt";
			array[8] = "Enlist";
			array[1] = "Failover Partner";
			array[3] = "Initial Catalog";
			array[4] = "Integrated Security";
			array[19] = "Load Balance Timeout";
			array[11] = "Max Pool Size";
			array[10] = "Min Pool Size";
			array[14] = "MultipleActiveResultSets";
			array[29] = "MultiSubnetFailover";
			array[20] = "Network Library";
			array[21] = "Packet Size";
			array[7] = "Password";
			array[5] = "Persist Security Info";
			array[9] = "Pooling";
			array[15] = "Replication";
			array[28] = "Transaction Binding";
			array[18] = "TrustServerCertificate";
			array[22] = "Type System Version";
			array[6] = "User ID";
			array[26] = "User Instance";
			array[25] = "Workstation ID";
			SqlConnectionStringBuilder._validKeywords = array;
			SqlConnectionStringBuilder._keywords = new Dictionary<string, SqlConnectionStringBuilder.Keywords>(52, StringComparer.OrdinalIgnoreCase)
			{
				{
					"ApplicationIntent",
					SqlConnectionStringBuilder.Keywords.ApplicationIntent
				},
				{
					"Application Name",
					SqlConnectionStringBuilder.Keywords.ApplicationName
				},
				{
					"Asynchronous Processing",
					SqlConnectionStringBuilder.Keywords.AsynchronousProcessing
				},
				{
					"AttachDbFilename",
					SqlConnectionStringBuilder.Keywords.AttachDBFilename
				},
				{
					"Connect Timeout",
					SqlConnectionStringBuilder.Keywords.ConnectTimeout
				},
				{
					"Connection Reset",
					SqlConnectionStringBuilder.Keywords.ConnectionReset
				},
				{
					"Context Connection",
					SqlConnectionStringBuilder.Keywords.ContextConnection
				},
				{
					"Current Language",
					SqlConnectionStringBuilder.Keywords.CurrentLanguage
				},
				{
					"Data Source",
					SqlConnectionStringBuilder.Keywords.DataSource
				},
				{
					"Encrypt",
					SqlConnectionStringBuilder.Keywords.Encrypt
				},
				{
					"Enlist",
					SqlConnectionStringBuilder.Keywords.Enlist
				},
				{
					"Failover Partner",
					SqlConnectionStringBuilder.Keywords.FailoverPartner
				},
				{
					"Initial Catalog",
					SqlConnectionStringBuilder.Keywords.InitialCatalog
				},
				{
					"Integrated Security",
					SqlConnectionStringBuilder.Keywords.IntegratedSecurity
				},
				{
					"Load Balance Timeout",
					SqlConnectionStringBuilder.Keywords.LoadBalanceTimeout
				},
				{
					"MultipleActiveResultSets",
					SqlConnectionStringBuilder.Keywords.MultipleActiveResultSets
				},
				{
					"Max Pool Size",
					SqlConnectionStringBuilder.Keywords.MaxPoolSize
				},
				{
					"Min Pool Size",
					SqlConnectionStringBuilder.Keywords.MinPoolSize
				},
				{
					"MultiSubnetFailover",
					SqlConnectionStringBuilder.Keywords.MultiSubnetFailover
				},
				{
					"Network Library",
					SqlConnectionStringBuilder.Keywords.NetworkLibrary
				},
				{
					"Packet Size",
					SqlConnectionStringBuilder.Keywords.PacketSize
				},
				{
					"Password",
					SqlConnectionStringBuilder.Keywords.Password
				},
				{
					"Persist Security Info",
					SqlConnectionStringBuilder.Keywords.PersistSecurityInfo
				},
				{
					"Pooling",
					SqlConnectionStringBuilder.Keywords.Pooling
				},
				{
					"Replication",
					SqlConnectionStringBuilder.Keywords.Replication
				},
				{
					"Transaction Binding",
					SqlConnectionStringBuilder.Keywords.TransactionBinding
				},
				{
					"TrustServerCertificate",
					SqlConnectionStringBuilder.Keywords.TrustServerCertificate
				},
				{
					"Type System Version",
					SqlConnectionStringBuilder.Keywords.TypeSystemVersion
				},
				{
					"User ID",
					SqlConnectionStringBuilder.Keywords.UserID
				},
				{
					"User Instance",
					SqlConnectionStringBuilder.Keywords.UserInstance
				},
				{
					"Workstation ID",
					SqlConnectionStringBuilder.Keywords.WorkstationID
				},
				{
					"app",
					SqlConnectionStringBuilder.Keywords.ApplicationName
				},
				{
					"async",
					SqlConnectionStringBuilder.Keywords.AsynchronousProcessing
				},
				{
					"extended properties",
					SqlConnectionStringBuilder.Keywords.AttachDBFilename
				},
				{
					"initial file name",
					SqlConnectionStringBuilder.Keywords.AttachDBFilename
				},
				{
					"connection timeout",
					SqlConnectionStringBuilder.Keywords.ConnectTimeout
				},
				{
					"timeout",
					SqlConnectionStringBuilder.Keywords.ConnectTimeout
				},
				{
					"language",
					SqlConnectionStringBuilder.Keywords.CurrentLanguage
				},
				{
					"addr",
					SqlConnectionStringBuilder.Keywords.DataSource
				},
				{
					"address",
					SqlConnectionStringBuilder.Keywords.DataSource
				},
				{
					"network address",
					SqlConnectionStringBuilder.Keywords.DataSource
				},
				{
					"server",
					SqlConnectionStringBuilder.Keywords.DataSource
				},
				{
					"database",
					SqlConnectionStringBuilder.Keywords.InitialCatalog
				},
				{
					"trusted_connection",
					SqlConnectionStringBuilder.Keywords.IntegratedSecurity
				},
				{
					"connection lifetime",
					SqlConnectionStringBuilder.Keywords.LoadBalanceTimeout
				},
				{
					"net",
					SqlConnectionStringBuilder.Keywords.NetworkLibrary
				},
				{
					"network",
					SqlConnectionStringBuilder.Keywords.NetworkLibrary
				},
				{
					"pwd",
					SqlConnectionStringBuilder.Keywords.Password
				},
				{
					"persistsecurityinfo",
					SqlConnectionStringBuilder.Keywords.PersistSecurityInfo
				},
				{
					"uid",
					SqlConnectionStringBuilder.Keywords.UserID
				},
				{
					"user",
					SqlConnectionStringBuilder.Keywords.UserID
				},
				{
					"wsid",
					SqlConnectionStringBuilder.Keywords.WorkstationID
				}
			};
		}

		// Token: 0x06002530 RID: 9520 RVA: 0x0029B338 File Offset: 0x0029A738
		public SqlConnectionStringBuilder()
			: this(null)
		{
		}

		// Token: 0x06002531 RID: 9521 RVA: 0x0029B358 File Offset: 0x0029A758
		public SqlConnectionStringBuilder(string connectionString)
		{
			if (!ADP.IsEmpty(connectionString))
			{
				base.ConnectionString = connectionString;
			}
		}

		// Token: 0x170005C8 RID: 1480
		public override object this[string keyword]
		{
			get
			{
				SqlConnectionStringBuilder.Keywords index = this.GetIndex(keyword);
				return this.GetAt(index);
			}
			set
			{
				Bid.Trace("<comm.SqlConnectionStringBuilder.set_Item|API> keyword='%ls'\n", keyword);
				if (value == null)
				{
					this.Remove(keyword);
					return;
				}
				switch (this.GetIndex(keyword))
				{
				case SqlConnectionStringBuilder.Keywords.DataSource:
					this.DataSource = SqlConnectionStringBuilder.ConvertToString(value);
					return;
				case SqlConnectionStringBuilder.Keywords.FailoverPartner:
					this.FailoverPartner = SqlConnectionStringBuilder.ConvertToString(value);
					return;
				case SqlConnectionStringBuilder.Keywords.AttachDBFilename:
					this.AttachDBFilename = SqlConnectionStringBuilder.ConvertToString(value);
					return;
				case SqlConnectionStringBuilder.Keywords.InitialCatalog:
					this.InitialCatalog = SqlConnectionStringBuilder.ConvertToString(value);
					return;
				case SqlConnectionStringBuilder.Keywords.IntegratedSecurity:
					this.IntegratedSecurity = SqlConnectionStringBuilder.ConvertToIntegratedSecurity(value);
					return;
				case SqlConnectionStringBuilder.Keywords.PersistSecurityInfo:
					this.PersistSecurityInfo = SqlConnectionStringBuilder.ConvertToBoolean(value);
					return;
				case SqlConnectionStringBuilder.Keywords.UserID:
					this.UserID = SqlConnectionStringBuilder.ConvertToString(value);
					return;
				case SqlConnectionStringBuilder.Keywords.Password:
					this.Password = SqlConnectionStringBuilder.ConvertToString(value);
					return;
				case SqlConnectionStringBuilder.Keywords.Enlist:
					this.Enlist = SqlConnectionStringBuilder.ConvertToBoolean(value);
					return;
				case SqlConnectionStringBuilder.Keywords.Pooling:
					this.Pooling = SqlConnectionStringBuilder.ConvertToBoolean(value);
					return;
				case SqlConnectionStringBuilder.Keywords.MinPoolSize:
					this.MinPoolSize = SqlConnectionStringBuilder.ConvertToInt32(value);
					return;
				case SqlConnectionStringBuilder.Keywords.MaxPoolSize:
					this.MaxPoolSize = SqlConnectionStringBuilder.ConvertToInt32(value);
					return;
				case SqlConnectionStringBuilder.Keywords.AsynchronousProcessing:
					this.AsynchronousProcessing = SqlConnectionStringBuilder.ConvertToBoolean(value);
					return;
				case SqlConnectionStringBuilder.Keywords.ConnectionReset:
					this.ConnectionReset = SqlConnectionStringBuilder.ConvertToBoolean(value);
					return;
				case SqlConnectionStringBuilder.Keywords.MultipleActiveResultSets:
					this.MultipleActiveResultSets = SqlConnectionStringBuilder.ConvertToBoolean(value);
					return;
				case SqlConnectionStringBuilder.Keywords.Replication:
					this.Replication = SqlConnectionStringBuilder.ConvertToBoolean(value);
					return;
				case SqlConnectionStringBuilder.Keywords.ConnectTimeout:
					this.ConnectTimeout = SqlConnectionStringBuilder.ConvertToInt32(value);
					return;
				case SqlConnectionStringBuilder.Keywords.Encrypt:
					this.Encrypt = SqlConnectionStringBuilder.ConvertToBoolean(value);
					return;
				case SqlConnectionStringBuilder.Keywords.TrustServerCertificate:
					this.TrustServerCertificate = SqlConnectionStringBuilder.ConvertToBoolean(value);
					return;
				case SqlConnectionStringBuilder.Keywords.LoadBalanceTimeout:
					this.LoadBalanceTimeout = SqlConnectionStringBuilder.ConvertToInt32(value);
					return;
				case SqlConnectionStringBuilder.Keywords.NetworkLibrary:
					this.NetworkLibrary = SqlConnectionStringBuilder.ConvertToString(value);
					return;
				case SqlConnectionStringBuilder.Keywords.PacketSize:
					this.PacketSize = SqlConnectionStringBuilder.ConvertToInt32(value);
					return;
				case SqlConnectionStringBuilder.Keywords.TypeSystemVersion:
					this.TypeSystemVersion = SqlConnectionStringBuilder.ConvertToString(value);
					return;
				case SqlConnectionStringBuilder.Keywords.ApplicationName:
					this.ApplicationName = SqlConnectionStringBuilder.ConvertToString(value);
					return;
				case SqlConnectionStringBuilder.Keywords.CurrentLanguage:
					this.CurrentLanguage = SqlConnectionStringBuilder.ConvertToString(value);
					return;
				case SqlConnectionStringBuilder.Keywords.WorkstationID:
					this.WorkstationID = SqlConnectionStringBuilder.ConvertToString(value);
					return;
				case SqlConnectionStringBuilder.Keywords.UserInstance:
					this.UserInstance = SqlConnectionStringBuilder.ConvertToBoolean(value);
					return;
				case SqlConnectionStringBuilder.Keywords.ContextConnection:
					this.ContextConnection = SqlConnectionStringBuilder.ConvertToBoolean(value);
					return;
				case SqlConnectionStringBuilder.Keywords.TransactionBinding:
					this.TransactionBinding = SqlConnectionStringBuilder.ConvertToString(value);
					return;
				case SqlConnectionStringBuilder.Keywords.MultiSubnetFailover:
					this.MultiSubnetFailover = SqlConnectionStringBuilder.ConvertToBoolean(value);
					return;
				case SqlConnectionStringBuilder.Keywords.ApplicationIntent:
					this.ApplicationIntent = SqlConnectionStringBuilder.ConvertToApplicationIntent(keyword, value);
					return;
				default:
					throw ADP.KeywordNotSupported(keyword);
				}
			}
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06002534 RID: 9524 RVA: 0x0029B6B8 File Offset: 0x0029AAB8
		// (set) Token: 0x06002535 RID: 9525 RVA: 0x0029B6D8 File Offset: 0x0029AAD8
		internal ApplicationIntent ApplicationIntent
		{
			get
			{
				return this._applicationIntent;
			}
			set
			{
				if (!DbConnectionStringBuilderUtil.IsValidApplicationIntentValue(value))
				{
					throw ADP.InvalidEnumerationValue(typeof(ApplicationIntent), (int)value);
				}
				this.SetApplicationIntentValue(value);
				this._applicationIntent = value;
			}
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06002536 RID: 9526 RVA: 0x0029B718 File Offset: 0x0029AB18
		// (set) Token: 0x06002537 RID: 9527 RVA: 0x0029B738 File Offset: 0x0029AB38
		internal bool MultiSubnetFailover
		{
			get
			{
				return this._multiSubnetFailover;
			}
			set
			{
				this.SetValue("MultiSubnetFailover", value);
				this._multiSubnetFailover = value;
			}
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06002538 RID: 9528 RVA: 0x0029B758 File Offset: 0x0029AB58
		// (set) Token: 0x06002539 RID: 9529 RVA: 0x0029B778 File Offset: 0x0029AB78
		[ResCategory("DataCategory_Context")]
		[DisplayName("Application Name")]
		[ResDescription("DbConnectionString_ApplicationName")]
		[RefreshProperties(RefreshProperties.All)]
		public string ApplicationName
		{
			get
			{
				return this._applicationName;
			}
			set
			{
				this.SetValue("Application Name", value);
				this._applicationName = value;
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x0600253A RID: 9530 RVA: 0x0029B798 File Offset: 0x0029AB98
		// (set) Token: 0x0600253B RID: 9531 RVA: 0x0029B7B8 File Offset: 0x0029ABB8
		[ResCategory("DataCategory_Initialization")]
		[ResDescription("DbConnectionString_AsynchronousProcessing")]
		[DisplayName("Asynchronous Processing")]
		[RefreshProperties(RefreshProperties.All)]
		public bool AsynchronousProcessing
		{
			get
			{
				return this._asynchronousProcessing;
			}
			set
			{
				this.SetValue("Asynchronous Processing", value);
				this._asynchronousProcessing = value;
			}
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x0600253C RID: 9532 RVA: 0x0029B7D8 File Offset: 0x0029ABD8
		// (set) Token: 0x0600253D RID: 9533 RVA: 0x0029B7F8 File Offset: 0x0029ABF8
		[Editor("System.Windows.Forms.Design.FileNameEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[ResDescription("DbConnectionString_AttachDBFilename")]
		[ResCategory("DataCategory_Source")]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("AttachDbFilename")]
		public string AttachDBFilename
		{
			get
			{
				return this._attachDBFilename;
			}
			set
			{
				this.SetValue("AttachDbFilename", value);
				this._attachDBFilename = value;
			}
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x0600253E RID: 9534 RVA: 0x0029B818 File Offset: 0x0029AC18
		// (set) Token: 0x0600253F RID: 9535 RVA: 0x0029B838 File Offset: 0x0029AC38
		[RefreshProperties(RefreshProperties.All)]
		[Browsable(false)]
		[Obsolete("ConnectionReset has been deprecated.  SqlConnection will ignore the 'connection reset' keyword and always reset the connection")]
		[ResCategory("DataCategory_Pooling")]
		[ResDescription("DbConnectionString_ConnectionReset")]
		[DisplayName("Connection Reset")]
		public bool ConnectionReset
		{
			get
			{
				return this._connectionReset;
			}
			set
			{
				this.SetValue("Connection Reset", value);
				this._connectionReset = value;
			}
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06002540 RID: 9536 RVA: 0x0029B858 File Offset: 0x0029AC58
		// (set) Token: 0x06002541 RID: 9537 RVA: 0x0029B878 File Offset: 0x0029AC78
		[ResCategory("DataCategory_Source")]
		[DisplayName("Context Connection")]
		[RefreshProperties(RefreshProperties.All)]
		[ResDescription("DbConnectionString_ContextConnection")]
		public bool ContextConnection
		{
			get
			{
				return this._contextConnection;
			}
			set
			{
				this.SetValue("Context Connection", value);
				this._contextConnection = value;
			}
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06002542 RID: 9538 RVA: 0x0029B898 File Offset: 0x0029AC98
		// (set) Token: 0x06002543 RID: 9539 RVA: 0x0029B8B8 File Offset: 0x0029ACB8
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Initialization")]
		[DisplayName("Connect Timeout")]
		[ResDescription("DbConnectionString_ConnectTimeout")]
		public int ConnectTimeout
		{
			get
			{
				return this._connectTimeout;
			}
			set
			{
				if (value < 0)
				{
					throw ADP.InvalidConnectionOptionValue("Connect Timeout");
				}
				this.SetValue("Connect Timeout", value);
				this._connectTimeout = value;
			}
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06002544 RID: 9540 RVA: 0x0029B8E8 File Offset: 0x0029ACE8
		// (set) Token: 0x06002545 RID: 9541 RVA: 0x0029B908 File Offset: 0x0029AD08
		[ResCategory("DataCategory_Initialization")]
		[ResDescription("DbConnectionString_CurrentLanguage")]
		[DisplayName("Current Language")]
		[RefreshProperties(RefreshProperties.All)]
		public string CurrentLanguage
		{
			get
			{
				return this._currentLanguage;
			}
			set
			{
				this.SetValue("Current Language", value);
				this._currentLanguage = value;
			}
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06002546 RID: 9542 RVA: 0x0029B928 File Offset: 0x0029AD28
		// (set) Token: 0x06002547 RID: 9543 RVA: 0x0029B948 File Offset: 0x0029AD48
		[ResDescription("DbConnectionString_DataSource")]
		[ResCategory("DataCategory_Source")]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Data Source")]
		[TypeConverter(typeof(SqlConnectionStringBuilder.SqlDataSourceConverter))]
		public string DataSource
		{
			get
			{
				return this._dataSource;
			}
			set
			{
				this.SetValue("Data Source", value);
				this._dataSource = value;
			}
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06002548 RID: 9544 RVA: 0x0029B968 File Offset: 0x0029AD68
		// (set) Token: 0x06002549 RID: 9545 RVA: 0x0029B988 File Offset: 0x0029AD88
		[RefreshProperties(RefreshProperties.All)]
		[ResDescription("DbConnectionString_Encrypt")]
		[ResCategory("DataCategory_Security")]
		[DisplayName("Encrypt")]
		public bool Encrypt
		{
			get
			{
				return this._encrypt;
			}
			set
			{
				this.SetValue("Encrypt", value);
				this._encrypt = value;
			}
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x0600254A RID: 9546 RVA: 0x0029B9A8 File Offset: 0x0029ADA8
		// (set) Token: 0x0600254B RID: 9547 RVA: 0x0029B9C8 File Offset: 0x0029ADC8
		[RefreshProperties(RefreshProperties.All)]
		[ResDescription("DbConnectionString_TrustServerCertificate")]
		[ResCategory("DataCategory_Security")]
		[DisplayName("TrustServerCertificate")]
		public bool TrustServerCertificate
		{
			get
			{
				return this._trustServerCertificate;
			}
			set
			{
				this.SetValue("TrustServerCertificate", value);
				this._trustServerCertificate = value;
			}
		}

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x0600254C RID: 9548 RVA: 0x0029B9E8 File Offset: 0x0029ADE8
		// (set) Token: 0x0600254D RID: 9549 RVA: 0x0029BA08 File Offset: 0x0029AE08
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Pooling")]
		[DisplayName("Enlist")]
		[ResDescription("DbConnectionString_Enlist")]
		public bool Enlist
		{
			get
			{
				return this._enlist;
			}
			set
			{
				this.SetValue("Enlist", value);
				this._enlist = value;
			}
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x0600254E RID: 9550 RVA: 0x0029BA28 File Offset: 0x0029AE28
		// (set) Token: 0x0600254F RID: 9551 RVA: 0x0029BA48 File Offset: 0x0029AE48
		[TypeConverter(typeof(SqlConnectionStringBuilder.SqlDataSourceConverter))]
		[ResDescription("DbConnectionString_FailoverPartner")]
		[DisplayName("Failover Partner")]
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Source")]
		public string FailoverPartner
		{
			get
			{
				return this._failoverPartner;
			}
			set
			{
				this.SetValue("Failover Partner", value);
				this._failoverPartner = value;
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06002550 RID: 9552 RVA: 0x0029BA68 File Offset: 0x0029AE68
		// (set) Token: 0x06002551 RID: 9553 RVA: 0x0029BA88 File Offset: 0x0029AE88
		[ResCategory("DataCategory_Source")]
		[RefreshProperties(RefreshProperties.All)]
		[ResDescription("DbConnectionString_InitialCatalog")]
		[DisplayName("Initial Catalog")]
		[TypeConverter(typeof(SqlConnectionStringBuilder.SqlInitialCatalogConverter))]
		public string InitialCatalog
		{
			get
			{
				return this._initialCatalog;
			}
			set
			{
				this.SetValue("Initial Catalog", value);
				this._initialCatalog = value;
			}
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06002552 RID: 9554 RVA: 0x0029BAA8 File Offset: 0x0029AEA8
		// (set) Token: 0x06002553 RID: 9555 RVA: 0x0029BAC8 File Offset: 0x0029AEC8
		[ResCategory("DataCategory_Security")]
		[DisplayName("Integrated Security")]
		[ResDescription("DbConnectionString_IntegratedSecurity")]
		[RefreshProperties(RefreshProperties.All)]
		public bool IntegratedSecurity
		{
			get
			{
				return this._integratedSecurity;
			}
			set
			{
				this.SetValue("Integrated Security", value);
				this._integratedSecurity = value;
			}
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06002554 RID: 9556 RVA: 0x0029BAE8 File Offset: 0x0029AEE8
		// (set) Token: 0x06002555 RID: 9557 RVA: 0x0029BB08 File Offset: 0x0029AF08
		[RefreshProperties(RefreshProperties.All)]
		[ResDescription("DbConnectionString_LoadBalanceTimeout")]
		[DisplayName("Load Balance Timeout")]
		[ResCategory("DataCategory_Pooling")]
		public int LoadBalanceTimeout
		{
			get
			{
				return this._loadBalanceTimeout;
			}
			set
			{
				if (value < 0)
				{
					throw ADP.InvalidConnectionOptionValue("Load Balance Timeout");
				}
				this.SetValue("Load Balance Timeout", value);
				this._loadBalanceTimeout = value;
			}
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06002556 RID: 9558 RVA: 0x0029BB38 File Offset: 0x0029AF38
		// (set) Token: 0x06002557 RID: 9559 RVA: 0x0029BB58 File Offset: 0x0029AF58
		[DisplayName("Max Pool Size")]
		[ResDescription("DbConnectionString_MaxPoolSize")]
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Pooling")]
		public int MaxPoolSize
		{
			get
			{
				return this._maxPoolSize;
			}
			set
			{
				if (value < 1)
				{
					throw ADP.InvalidConnectionOptionValue("Max Pool Size");
				}
				this.SetValue("Max Pool Size", value);
				this._maxPoolSize = value;
			}
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06002558 RID: 9560 RVA: 0x0029BB88 File Offset: 0x0029AF88
		// (set) Token: 0x06002559 RID: 9561 RVA: 0x0029BBA8 File Offset: 0x0029AFA8
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Pooling")]
		[ResDescription("DbConnectionString_MinPoolSize")]
		[DisplayName("Min Pool Size")]
		public int MinPoolSize
		{
			get
			{
				return this._minPoolSize;
			}
			set
			{
				if (value < 0)
				{
					throw ADP.InvalidConnectionOptionValue("Min Pool Size");
				}
				this.SetValue("Min Pool Size", value);
				this._minPoolSize = value;
			}
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x0600255A RID: 9562 RVA: 0x0029BBD8 File Offset: 0x0029AFD8
		// (set) Token: 0x0600255B RID: 9563 RVA: 0x0029BBF8 File Offset: 0x0029AFF8
		[ResCategory("DataCategory_Advanced")]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("MultipleActiveResultSets")]
		[ResDescription("DbConnectionString_MultipleActiveResultSets")]
		public bool MultipleActiveResultSets
		{
			get
			{
				return this._multipleActiveResultSets;
			}
			set
			{
				this.SetValue("MultipleActiveResultSets", value);
				this._multipleActiveResultSets = value;
			}
		}

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x0600255C RID: 9564 RVA: 0x0029BC18 File Offset: 0x0029B018
		// (set) Token: 0x0600255D RID: 9565 RVA: 0x0029BC38 File Offset: 0x0029B038
		[TypeConverter(typeof(SqlConnectionStringBuilder.NetworkLibraryConverter))]
		[DisplayName("Network Library")]
		[ResCategory("DataCategory_Advanced")]
		[ResDescription("DbConnectionString_NetworkLibrary")]
		[RefreshProperties(RefreshProperties.All)]
		public string NetworkLibrary
		{
			get
			{
				return this._networkLibrary;
			}
			set
			{
				if (value != null)
				{
					string text;
					switch (text = value.Trim().ToLower(CultureInfo.InvariantCulture))
					{
					case "dbmsadsn":
						value = "dbmsadsn";
						goto IL_011F;
					case "dbmsvinn":
						value = "dbmsvinn";
						goto IL_011F;
					case "dbmsspxn":
						value = "dbmsspxn";
						goto IL_011F;
					case "dbmsrpcn":
						value = "dbmsrpcn";
						goto IL_011F;
					case "dbnmpntw":
						value = "dbnmpntw";
						goto IL_011F;
					case "dbmslpcn":
						value = "dbmslpcn";
						goto IL_011F;
					case "dbmssocn":
						value = "dbmssocn";
						goto IL_011F;
					case "dbmsgnet":
						value = "dbmsgnet";
						goto IL_011F;
					}
					throw ADP.InvalidConnectionOptionValue("Network Library");
				}
				IL_011F:
				this.SetValue("Network Library", value);
				this._networkLibrary = value;
			}
		}

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x0600255E RID: 9566 RVA: 0x0029BD78 File Offset: 0x0029B178
		// (set) Token: 0x0600255F RID: 9567 RVA: 0x0029BD98 File Offset: 0x0029B198
		[DisplayName("Packet Size")]
		[ResDescription("DbConnectionString_PacketSize")]
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Advanced")]
		public int PacketSize
		{
			get
			{
				return this._packetSize;
			}
			set
			{
				if (value < 512 || 32768 < value)
				{
					throw SQL.InvalidPacketSizeValue();
				}
				this.SetValue("Packet Size", value);
				this._packetSize = value;
			}
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06002560 RID: 9568 RVA: 0x0029BDD8 File Offset: 0x0029B1D8
		// (set) Token: 0x06002561 RID: 9569 RVA: 0x0029BDF8 File Offset: 0x0029B1F8
		[DisplayName("Password")]
		[ResCategory("DataCategory_Security")]
		[ResDescription("DbConnectionString_Password")]
		[PasswordPropertyText(true)]
		[RefreshProperties(RefreshProperties.All)]
		public string Password
		{
			get
			{
				return this._password;
			}
			set
			{
				this.SetValue("Password", value);
				this._password = value;
			}
		}

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06002562 RID: 9570 RVA: 0x0029BE18 File Offset: 0x0029B218
		// (set) Token: 0x06002563 RID: 9571 RVA: 0x0029BE38 File Offset: 0x0029B238
		[RefreshProperties(RefreshProperties.All)]
		[ResDescription("DbConnectionString_PersistSecurityInfo")]
		[DisplayName("Persist Security Info")]
		[ResCategory("DataCategory_Security")]
		public bool PersistSecurityInfo
		{
			get
			{
				return this._persistSecurityInfo;
			}
			set
			{
				this.SetValue("Persist Security Info", value);
				this._persistSecurityInfo = value;
			}
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06002564 RID: 9572 RVA: 0x0029BE58 File Offset: 0x0029B258
		// (set) Token: 0x06002565 RID: 9573 RVA: 0x0029BE78 File Offset: 0x0029B278
		[ResCategory("DataCategory_Pooling")]
		[ResDescription("DbConnectionString_Pooling")]
		[DisplayName("Pooling")]
		[RefreshProperties(RefreshProperties.All)]
		public bool Pooling
		{
			get
			{
				return this._pooling;
			}
			set
			{
				this.SetValue("Pooling", value);
				this._pooling = value;
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06002566 RID: 9574 RVA: 0x0029BE98 File Offset: 0x0029B298
		// (set) Token: 0x06002567 RID: 9575 RVA: 0x0029BEB8 File Offset: 0x0029B2B8
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Replication")]
		[ResDescription("DbConnectionString_Replication")]
		[ResCategory("DataCategory_Replication")]
		public bool Replication
		{
			get
			{
				return this._replication;
			}
			set
			{
				this.SetValue("Replication", value);
				this._replication = value;
			}
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06002568 RID: 9576 RVA: 0x0029BED8 File Offset: 0x0029B2D8
		// (set) Token: 0x06002569 RID: 9577 RVA: 0x0029BEF8 File Offset: 0x0029B2F8
		[ResDescription("DbConnectionString_TransactionBinding")]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Transaction Binding")]
		[ResCategory("DataCategory_Advanced")]
		public string TransactionBinding
		{
			get
			{
				return this._transactionBinding;
			}
			set
			{
				this.SetValue("Transaction Binding", value);
				this._transactionBinding = value;
			}
		}

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x0600256A RID: 9578 RVA: 0x0029BF18 File Offset: 0x0029B318
		// (set) Token: 0x0600256B RID: 9579 RVA: 0x0029BF38 File Offset: 0x0029B338
		[ResDescription("DbConnectionString_TypeSystemVersion")]
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Advanced")]
		[DisplayName("Type System Version")]
		public string TypeSystemVersion
		{
			get
			{
				return this._typeSystemVersion;
			}
			set
			{
				this.SetValue("Type System Version", value);
				this._typeSystemVersion = value;
			}
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x0600256C RID: 9580 RVA: 0x0029BF58 File Offset: 0x0029B358
		// (set) Token: 0x0600256D RID: 9581 RVA: 0x0029BF78 File Offset: 0x0029B378
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("User ID")]
		[ResCategory("DataCategory_Security")]
		[ResDescription("DbConnectionString_UserID")]
		public string UserID
		{
			get
			{
				return this._userID;
			}
			set
			{
				this.SetValue("User ID", value);
				this._userID = value;
			}
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x0600256E RID: 9582 RVA: 0x0029BF98 File Offset: 0x0029B398
		// (set) Token: 0x0600256F RID: 9583 RVA: 0x0029BFB8 File Offset: 0x0029B3B8
		[ResDescription("DbConnectionString_UserInstance")]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("User Instance")]
		[ResCategory("DataCategory_Source")]
		public bool UserInstance
		{
			get
			{
				return this._userInstance;
			}
			set
			{
				this.SetValue("User Instance", value);
				this._userInstance = value;
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06002570 RID: 9584 RVA: 0x0029BFD8 File Offset: 0x0029B3D8
		// (set) Token: 0x06002571 RID: 9585 RVA: 0x0029BFF8 File Offset: 0x0029B3F8
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Workstation ID")]
		[ResCategory("DataCategory_Context")]
		[ResDescription("DbConnectionString_WorkstationID")]
		public string WorkstationID
		{
			get
			{
				return this._workstationID;
			}
			set
			{
				this.SetValue("Workstation ID", value);
				this._workstationID = value;
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06002572 RID: 9586 RVA: 0x0029C018 File Offset: 0x0029B418
		public override bool IsFixedSize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06002573 RID: 9587 RVA: 0x0029C028 File Offset: 0x0029B428
		public override ICollection Keys
		{
			get
			{
				return new ReadOnlyCollection<string>(SqlConnectionStringBuilder._validKeywords);
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06002574 RID: 9588 RVA: 0x0029C048 File Offset: 0x0029B448
		public override ICollection Values
		{
			get
			{
				object[] array = new object[SqlConnectionStringBuilder._validKeywords.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = this.GetAt((SqlConnectionStringBuilder.Keywords)i);
				}
				return new ReadOnlyCollection<object>(array);
			}
		}

		// Token: 0x06002575 RID: 9589 RVA: 0x0029C088 File Offset: 0x0029B488
		public override void Clear()
		{
			base.Clear();
			for (int i = 0; i < SqlConnectionStringBuilder._validKeywords.Length; i++)
			{
				this.Reset((SqlConnectionStringBuilder.Keywords)i);
			}
		}

		// Token: 0x06002576 RID: 9590 RVA: 0x0029C0B8 File Offset: 0x0029B4B8
		public override bool ContainsKey(string keyword)
		{
			ADP.CheckArgumentNull(keyword, "keyword");
			return SqlConnectionStringBuilder._keywords.ContainsKey(keyword);
		}

		// Token: 0x06002577 RID: 9591 RVA: 0x0029C0E8 File Offset: 0x0029B4E8
		private static bool ConvertToBoolean(object value)
		{
			return DbConnectionStringBuilderUtil.ConvertToBoolean(value);
		}

		// Token: 0x06002578 RID: 9592 RVA: 0x0029C108 File Offset: 0x0029B508
		private static int ConvertToInt32(object value)
		{
			return DbConnectionStringBuilderUtil.ConvertToInt32(value);
		}

		// Token: 0x06002579 RID: 9593 RVA: 0x0029C128 File Offset: 0x0029B528
		private static bool ConvertToIntegratedSecurity(object value)
		{
			return DbConnectionStringBuilderUtil.ConvertToIntegratedSecurity(value);
		}

		// Token: 0x0600257A RID: 9594 RVA: 0x0029C148 File Offset: 0x0029B548
		private static string ConvertToString(object value)
		{
			return DbConnectionStringBuilderUtil.ConvertToString(value);
		}

		// Token: 0x0600257B RID: 9595 RVA: 0x0029C168 File Offset: 0x0029B568
		private static ApplicationIntent ConvertToApplicationIntent(string keyword, object value)
		{
			return DbConnectionStringBuilderUtil.ConvertToApplicationIntent(keyword, value);
		}

		// Token: 0x0600257C RID: 9596 RVA: 0x0029C188 File Offset: 0x0029B588
		private object GetAt(SqlConnectionStringBuilder.Keywords index)
		{
			switch (index)
			{
			case SqlConnectionStringBuilder.Keywords.DataSource:
				return this.DataSource;
			case SqlConnectionStringBuilder.Keywords.FailoverPartner:
				return this.FailoverPartner;
			case SqlConnectionStringBuilder.Keywords.AttachDBFilename:
				return this.AttachDBFilename;
			case SqlConnectionStringBuilder.Keywords.InitialCatalog:
				return this.InitialCatalog;
			case SqlConnectionStringBuilder.Keywords.IntegratedSecurity:
				return this.IntegratedSecurity;
			case SqlConnectionStringBuilder.Keywords.PersistSecurityInfo:
				return this.PersistSecurityInfo;
			case SqlConnectionStringBuilder.Keywords.UserID:
				return this.UserID;
			case SqlConnectionStringBuilder.Keywords.Password:
				return this.Password;
			case SqlConnectionStringBuilder.Keywords.Enlist:
				return this.Enlist;
			case SqlConnectionStringBuilder.Keywords.Pooling:
				return this.Pooling;
			case SqlConnectionStringBuilder.Keywords.MinPoolSize:
				return this.MinPoolSize;
			case SqlConnectionStringBuilder.Keywords.MaxPoolSize:
				return this.MaxPoolSize;
			case SqlConnectionStringBuilder.Keywords.AsynchronousProcessing:
				return this.AsynchronousProcessing;
			case SqlConnectionStringBuilder.Keywords.ConnectionReset:
				return this.ConnectionReset;
			case SqlConnectionStringBuilder.Keywords.MultipleActiveResultSets:
				return this.MultipleActiveResultSets;
			case SqlConnectionStringBuilder.Keywords.Replication:
				return this.Replication;
			case SqlConnectionStringBuilder.Keywords.ConnectTimeout:
				return this.ConnectTimeout;
			case SqlConnectionStringBuilder.Keywords.Encrypt:
				return this.Encrypt;
			case SqlConnectionStringBuilder.Keywords.TrustServerCertificate:
				return this.TrustServerCertificate;
			case SqlConnectionStringBuilder.Keywords.LoadBalanceTimeout:
				return this.LoadBalanceTimeout;
			case SqlConnectionStringBuilder.Keywords.NetworkLibrary:
				return this.NetworkLibrary;
			case SqlConnectionStringBuilder.Keywords.PacketSize:
				return this.PacketSize;
			case SqlConnectionStringBuilder.Keywords.TypeSystemVersion:
				return this.TypeSystemVersion;
			case SqlConnectionStringBuilder.Keywords.ApplicationName:
				return this.ApplicationName;
			case SqlConnectionStringBuilder.Keywords.CurrentLanguage:
				return this.CurrentLanguage;
			case SqlConnectionStringBuilder.Keywords.WorkstationID:
				return this.WorkstationID;
			case SqlConnectionStringBuilder.Keywords.UserInstance:
				return this.UserInstance;
			case SqlConnectionStringBuilder.Keywords.ContextConnection:
				return this.ContextConnection;
			case SqlConnectionStringBuilder.Keywords.TransactionBinding:
				return this.TransactionBinding;
			case SqlConnectionStringBuilder.Keywords.MultiSubnetFailover:
				return this.MultiSubnetFailover;
			case SqlConnectionStringBuilder.Keywords.ApplicationIntent:
				return this.ApplicationIntent;
			default:
				throw ADP.KeywordNotSupported(SqlConnectionStringBuilder._validKeywords[(int)index]);
			}
		}

		// Token: 0x0600257D RID: 9597 RVA: 0x0029C368 File Offset: 0x0029B768
		private SqlConnectionStringBuilder.Keywords GetIndex(string keyword)
		{
			ADP.CheckArgumentNull(keyword, "keyword");
			SqlConnectionStringBuilder.Keywords keywords;
			if (SqlConnectionStringBuilder._keywords.TryGetValue(keyword, out keywords))
			{
				return keywords;
			}
			throw ADP.KeywordNotSupported(keyword);
		}

		// Token: 0x0600257E RID: 9598 RVA: 0x0029C398 File Offset: 0x0029B798
		protected override void GetProperties(Hashtable propertyDescriptors)
		{
			foreach (object obj in TypeDescriptor.GetProperties(this, true))
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
				bool flag = false;
				string displayName = propertyDescriptor.DisplayName;
				bool flag2;
				if ("Integrated Security" == displayName)
				{
					flag = true;
					flag2 = propertyDescriptor.IsReadOnly;
				}
				else
				{
					if (!("Password" == displayName) && !("User ID" == displayName))
					{
						continue;
					}
					flag2 = this.IntegratedSecurity;
				}
				Attribute[] attributesFromCollection = base.GetAttributesFromCollection(propertyDescriptor.Attributes);
				propertyDescriptors[displayName] = new DbConnectionStringBuilderDescriptor(propertyDescriptor.Name, propertyDescriptor.ComponentType, propertyDescriptor.PropertyType, flag2, attributesFromCollection)
				{
					RefreshOnChange = flag
				};
			}
			base.GetProperties(propertyDescriptors);
		}

		// Token: 0x0600257F RID: 9599 RVA: 0x0029C498 File Offset: 0x0029B898
		public override bool Remove(string keyword)
		{
			ADP.CheckArgumentNull(keyword, "keyword");
			SqlConnectionStringBuilder.Keywords keywords;
			if (SqlConnectionStringBuilder._keywords.TryGetValue(keyword, out keywords) && base.Remove(SqlConnectionStringBuilder._validKeywords[(int)keywords]))
			{
				this.Reset(keywords);
				return true;
			}
			return false;
		}

		// Token: 0x06002580 RID: 9600 RVA: 0x0029C4D8 File Offset: 0x0029B8D8
		private void Reset(SqlConnectionStringBuilder.Keywords index)
		{
			switch (index)
			{
			case SqlConnectionStringBuilder.Keywords.DataSource:
				this._dataSource = "";
				return;
			case SqlConnectionStringBuilder.Keywords.FailoverPartner:
				this._failoverPartner = "";
				return;
			case SqlConnectionStringBuilder.Keywords.AttachDBFilename:
				this._attachDBFilename = "";
				return;
			case SqlConnectionStringBuilder.Keywords.InitialCatalog:
				this._initialCatalog = "";
				return;
			case SqlConnectionStringBuilder.Keywords.IntegratedSecurity:
				this._integratedSecurity = false;
				return;
			case SqlConnectionStringBuilder.Keywords.PersistSecurityInfo:
				this._persistSecurityInfo = false;
				return;
			case SqlConnectionStringBuilder.Keywords.UserID:
				this._userID = "";
				return;
			case SqlConnectionStringBuilder.Keywords.Password:
				this._password = "";
				return;
			case SqlConnectionStringBuilder.Keywords.Enlist:
				this._enlist = true;
				return;
			case SqlConnectionStringBuilder.Keywords.Pooling:
				this._pooling = true;
				return;
			case SqlConnectionStringBuilder.Keywords.MinPoolSize:
				this._minPoolSize = 0;
				return;
			case SqlConnectionStringBuilder.Keywords.MaxPoolSize:
				this._maxPoolSize = 100;
				return;
			case SqlConnectionStringBuilder.Keywords.AsynchronousProcessing:
				this._asynchronousProcessing = false;
				return;
			case SqlConnectionStringBuilder.Keywords.ConnectionReset:
				this._connectionReset = true;
				return;
			case SqlConnectionStringBuilder.Keywords.MultipleActiveResultSets:
				this._multipleActiveResultSets = false;
				return;
			case SqlConnectionStringBuilder.Keywords.Replication:
				this._replication = false;
				return;
			case SqlConnectionStringBuilder.Keywords.ConnectTimeout:
				this._connectTimeout = 15;
				return;
			case SqlConnectionStringBuilder.Keywords.Encrypt:
				this._encrypt = false;
				return;
			case SqlConnectionStringBuilder.Keywords.TrustServerCertificate:
				this._trustServerCertificate = false;
				return;
			case SqlConnectionStringBuilder.Keywords.LoadBalanceTimeout:
				this._loadBalanceTimeout = 0;
				return;
			case SqlConnectionStringBuilder.Keywords.NetworkLibrary:
				this._networkLibrary = "";
				return;
			case SqlConnectionStringBuilder.Keywords.PacketSize:
				this._packetSize = 8000;
				return;
			case SqlConnectionStringBuilder.Keywords.TypeSystemVersion:
				this._typeSystemVersion = "Latest";
				return;
			case SqlConnectionStringBuilder.Keywords.ApplicationName:
				this._applicationName = ".Net SqlClient Data Provider";
				return;
			case SqlConnectionStringBuilder.Keywords.CurrentLanguage:
				this._currentLanguage = "";
				return;
			case SqlConnectionStringBuilder.Keywords.WorkstationID:
				this._workstationID = "";
				return;
			case SqlConnectionStringBuilder.Keywords.UserInstance:
				this._userInstance = false;
				return;
			case SqlConnectionStringBuilder.Keywords.ContextConnection:
				this._contextConnection = false;
				return;
			case SqlConnectionStringBuilder.Keywords.TransactionBinding:
				this._transactionBinding = "Implicit Unbind";
				return;
			case SqlConnectionStringBuilder.Keywords.MultiSubnetFailover:
				this._multiSubnetFailover = false;
				return;
			case SqlConnectionStringBuilder.Keywords.ApplicationIntent:
				this._applicationIntent = ApplicationIntent.ReadWrite;
				return;
			default:
				throw ADP.KeywordNotSupported(SqlConnectionStringBuilder._validKeywords[(int)index]);
			}
		}

		// Token: 0x06002581 RID: 9601 RVA: 0x0029C6A8 File Offset: 0x0029BAA8
		private void SetValue(string keyword, bool value)
		{
			base[keyword] = value.ToString(null);
		}

		// Token: 0x06002582 RID: 9602 RVA: 0x0029C6C8 File Offset: 0x0029BAC8
		private void SetValue(string keyword, int value)
		{
			base[keyword] = value.ToString(null);
		}

		// Token: 0x06002583 RID: 9603 RVA: 0x0029C6E8 File Offset: 0x0029BAE8
		private void SetValue(string keyword, string value)
		{
			ADP.CheckArgumentNull(value, keyword);
			base[keyword] = value;
		}

		// Token: 0x06002584 RID: 9604 RVA: 0x0029C708 File Offset: 0x0029BB08
		private void SetApplicationIntentValue(ApplicationIntent value)
		{
			base["ApplicationIntent"] = DbConnectionStringBuilderUtil.ApplicationIntentToString(value);
		}

		// Token: 0x06002585 RID: 9605 RVA: 0x0029C728 File Offset: 0x0029BB28
		public override bool ShouldSerialize(string keyword)
		{
			ADP.CheckArgumentNull(keyword, "keyword");
			SqlConnectionStringBuilder.Keywords keywords;
			return SqlConnectionStringBuilder._keywords.TryGetValue(keyword, out keywords) && base.ShouldSerialize(SqlConnectionStringBuilder._validKeywords[(int)keywords]);
		}

		// Token: 0x06002586 RID: 9606 RVA: 0x0029C768 File Offset: 0x0029BB68
		public override bool TryGetValue(string keyword, out object value)
		{
			SqlConnectionStringBuilder.Keywords keywords;
			if (SqlConnectionStringBuilder._keywords.TryGetValue(keyword, out keywords))
			{
				value = this.GetAt(keywords);
				return true;
			}
			value = null;
			return false;
		}

		// Token: 0x040017C5 RID: 6085
		private static readonly string[] _validKeywords;

		// Token: 0x040017C6 RID: 6086
		private static readonly Dictionary<string, SqlConnectionStringBuilder.Keywords> _keywords;

		// Token: 0x040017C7 RID: 6087
		private ApplicationIntent _applicationIntent;

		// Token: 0x040017C8 RID: 6088
		private string _applicationName = ".Net SqlClient Data Provider";

		// Token: 0x040017C9 RID: 6089
		private string _attachDBFilename = "";

		// Token: 0x040017CA RID: 6090
		private string _currentLanguage = "";

		// Token: 0x040017CB RID: 6091
		private string _dataSource = "";

		// Token: 0x040017CC RID: 6092
		private string _failoverPartner = "";

		// Token: 0x040017CD RID: 6093
		private string _initialCatalog = "";

		// Token: 0x040017CE RID: 6094
		private string _networkLibrary = "";

		// Token: 0x040017CF RID: 6095
		private string _password = "";

		// Token: 0x040017D0 RID: 6096
		private string _transactionBinding = "Implicit Unbind";

		// Token: 0x040017D1 RID: 6097
		private string _typeSystemVersion = "Latest";

		// Token: 0x040017D2 RID: 6098
		private string _userID = "";

		// Token: 0x040017D3 RID: 6099
		private string _workstationID = "";

		// Token: 0x040017D4 RID: 6100
		private int _connectTimeout = 15;

		// Token: 0x040017D5 RID: 6101
		private int _loadBalanceTimeout;

		// Token: 0x040017D6 RID: 6102
		private int _maxPoolSize = 100;

		// Token: 0x040017D7 RID: 6103
		private int _minPoolSize;

		// Token: 0x040017D8 RID: 6104
		private int _packetSize = 8000;

		// Token: 0x040017D9 RID: 6105
		private bool _asynchronousProcessing;

		// Token: 0x040017DA RID: 6106
		private bool _connectionReset = true;

		// Token: 0x040017DB RID: 6107
		private bool _contextConnection;

		// Token: 0x040017DC RID: 6108
		private bool _encrypt;

		// Token: 0x040017DD RID: 6109
		private bool _trustServerCertificate;

		// Token: 0x040017DE RID: 6110
		private bool _enlist = true;

		// Token: 0x040017DF RID: 6111
		private bool _integratedSecurity;

		// Token: 0x040017E0 RID: 6112
		private bool _multipleActiveResultSets;

		// Token: 0x040017E1 RID: 6113
		private bool _multiSubnetFailover;

		// Token: 0x040017E2 RID: 6114
		private bool _persistSecurityInfo;

		// Token: 0x040017E3 RID: 6115
		private bool _pooling = true;

		// Token: 0x040017E4 RID: 6116
		private bool _replication;

		// Token: 0x040017E5 RID: 6117
		private bool _userInstance;

		// Token: 0x020002D8 RID: 728
		private enum Keywords
		{
			// Token: 0x040017E7 RID: 6119
			DataSource,
			// Token: 0x040017E8 RID: 6120
			FailoverPartner,
			// Token: 0x040017E9 RID: 6121
			AttachDBFilename,
			// Token: 0x040017EA RID: 6122
			InitialCatalog,
			// Token: 0x040017EB RID: 6123
			IntegratedSecurity,
			// Token: 0x040017EC RID: 6124
			PersistSecurityInfo,
			// Token: 0x040017ED RID: 6125
			UserID,
			// Token: 0x040017EE RID: 6126
			Password,
			// Token: 0x040017EF RID: 6127
			Enlist,
			// Token: 0x040017F0 RID: 6128
			Pooling,
			// Token: 0x040017F1 RID: 6129
			MinPoolSize,
			// Token: 0x040017F2 RID: 6130
			MaxPoolSize,
			// Token: 0x040017F3 RID: 6131
			AsynchronousProcessing,
			// Token: 0x040017F4 RID: 6132
			ConnectionReset,
			// Token: 0x040017F5 RID: 6133
			MultipleActiveResultSets,
			// Token: 0x040017F6 RID: 6134
			Replication,
			// Token: 0x040017F7 RID: 6135
			ConnectTimeout,
			// Token: 0x040017F8 RID: 6136
			Encrypt,
			// Token: 0x040017F9 RID: 6137
			TrustServerCertificate,
			// Token: 0x040017FA RID: 6138
			LoadBalanceTimeout,
			// Token: 0x040017FB RID: 6139
			NetworkLibrary,
			// Token: 0x040017FC RID: 6140
			PacketSize,
			// Token: 0x040017FD RID: 6141
			TypeSystemVersion,
			// Token: 0x040017FE RID: 6142
			ApplicationName,
			// Token: 0x040017FF RID: 6143
			CurrentLanguage,
			// Token: 0x04001800 RID: 6144
			WorkstationID,
			// Token: 0x04001801 RID: 6145
			UserInstance,
			// Token: 0x04001802 RID: 6146
			ContextConnection,
			// Token: 0x04001803 RID: 6147
			TransactionBinding,
			// Token: 0x04001804 RID: 6148
			MultiSubnetFailover,
			// Token: 0x04001805 RID: 6149
			ApplicationIntent
		}

		// Token: 0x020002D9 RID: 729
		private sealed class NetworkLibraryConverter : TypeConverter
		{
			// Token: 0x06002588 RID: 9608 RVA: 0x0029C7B8 File Offset: 0x0029BBB8
			public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
			{
				return typeof(string) == sourceType || base.CanConvertFrom(context, sourceType);
			}

			// Token: 0x06002589 RID: 9609 RVA: 0x0029C7E8 File Offset: 0x0029BBE8
			public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
			{
				string text = value as string;
				if (text == null)
				{
					return base.ConvertFrom(context, culture, value);
				}
				text = text.Trim();
				if (StringComparer.OrdinalIgnoreCase.Equals(text, "Named Pipes (DBNMPNTW)"))
				{
					return "dbnmpntw";
				}
				if (StringComparer.OrdinalIgnoreCase.Equals(text, "Shared Memory (DBMSSOCN)"))
				{
					return "dbmslpcn";
				}
				if (StringComparer.OrdinalIgnoreCase.Equals(text, "TCP/IP (DBMSGNET)"))
				{
					return "dbmssocn";
				}
				if (StringComparer.OrdinalIgnoreCase.Equals(text, "VIA (DBMSGNET)"))
				{
					return "dbmsgnet";
				}
				return text;
			}

			// Token: 0x0600258A RID: 9610 RVA: 0x0029C878 File Offset: 0x0029BC78
			public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
			{
				return typeof(string) == destinationType || base.CanConvertTo(context, destinationType);
			}

			// Token: 0x0600258B RID: 9611 RVA: 0x0029C8A8 File Offset: 0x0029BCA8
			public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
			{
				string text = value as string;
				if (text != null && destinationType == typeof(string))
				{
					string text2;
					if ((text2 = text.Trim().ToLower(CultureInfo.InvariantCulture)) != null)
					{
						if (text2 == "dbnmpntw")
						{
							return "Named Pipes (DBNMPNTW)";
						}
						if (text2 == "dbmslpcn")
						{
							return "Shared Memory (DBMSSOCN)";
						}
						if (text2 == "dbmssocn")
						{
							return "TCP/IP (DBMSGNET)";
						}
						if (text2 == "dbmsgnet")
						{
							return "VIA (DBMSGNET)";
						}
					}
					return text;
				}
				return base.ConvertTo(context, culture, value, destinationType);
			}

			// Token: 0x0600258C RID: 9612 RVA: 0x0029C948 File Offset: 0x0029BD48
			public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
			{
				return true;
			}

			// Token: 0x0600258D RID: 9613 RVA: 0x0029C958 File Offset: 0x0029BD58
			public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
			{
				return false;
			}

			// Token: 0x0600258E RID: 9614 RVA: 0x0029C968 File Offset: 0x0029BD68
			public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
			{
				if (context != null)
				{
					object instance = context.Instance;
				}
				TypeConverter.StandardValuesCollection standardValuesCollection = this._standardValues;
				if (standardValuesCollection == null)
				{
					string[] array = new string[] { "Named Pipes (DBNMPNTW)", "Shared Memory (DBMSSOCN)", "TCP/IP (DBMSGNET)", "VIA (DBMSGNET)" };
					standardValuesCollection = new TypeConverter.StandardValuesCollection(array);
					this._standardValues = standardValuesCollection;
				}
				return standardValuesCollection;
			}

			// Token: 0x04001806 RID: 6150
			private const string NamedPipes = "Named Pipes (DBNMPNTW)";

			// Token: 0x04001807 RID: 6151
			private const string SharedMemory = "Shared Memory (DBMSSOCN)";

			// Token: 0x04001808 RID: 6152
			private const string TCPIP = "TCP/IP (DBMSGNET)";

			// Token: 0x04001809 RID: 6153
			private const string VIA = "VIA (DBMSGNET)";

			// Token: 0x0400180A RID: 6154
			private TypeConverter.StandardValuesCollection _standardValues;
		}

		// Token: 0x020002DA RID: 730
		private sealed class SqlDataSourceConverter : StringConverter
		{
			// Token: 0x06002590 RID: 9616 RVA: 0x0029C9E8 File Offset: 0x0029BDE8
			public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
			{
				return true;
			}

			// Token: 0x06002591 RID: 9617 RVA: 0x0029C9F8 File Offset: 0x0029BDF8
			public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
			{
				return false;
			}

			// Token: 0x06002592 RID: 9618 RVA: 0x0029CA08 File Offset: 0x0029BE08
			public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
			{
				TypeConverter.StandardValuesCollection standardValuesCollection = this._standardValues;
				if (this._standardValues == null)
				{
					DataTable dataSources = SqlClientFactory.Instance.CreateDataSourceEnumerator().GetDataSources();
					DataColumn dataColumn = dataSources.Columns["ServerName"];
					DataColumn dataColumn2 = dataSources.Columns["InstanceName"];
					DataRowCollection rows = dataSources.Rows;
					string[] array = new string[rows.Count];
					for (int i = 0; i < array.Length; i++)
					{
						string text = rows[i][dataColumn] as string;
						string text2 = rows[i][dataColumn2] as string;
						if (text2 == null || text2.Length == 0 || "MSSQLSERVER" == text2)
						{
							array[i] = text;
						}
						else
						{
							array[i] = text + "\\" + text2;
						}
					}
					Array.Sort<string>(array);
					standardValuesCollection = new TypeConverter.StandardValuesCollection(array);
					this._standardValues = standardValuesCollection;
				}
				return standardValuesCollection;
			}

			// Token: 0x0400180B RID: 6155
			private TypeConverter.StandardValuesCollection _standardValues;
		}

		// Token: 0x020002DB RID: 731
		private sealed class SqlInitialCatalogConverter : StringConverter
		{
			// Token: 0x06002594 RID: 9620 RVA: 0x0029CB18 File Offset: 0x0029BF18
			public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
			{
				return this.GetStandardValuesSupportedInternal(context);
			}

			// Token: 0x06002595 RID: 9621 RVA: 0x0029CB38 File Offset: 0x0029BF38
			private bool GetStandardValuesSupportedInternal(ITypeDescriptorContext context)
			{
				bool flag = false;
				if (context != null)
				{
					SqlConnectionStringBuilder sqlConnectionStringBuilder = context.Instance as SqlConnectionStringBuilder;
					if (sqlConnectionStringBuilder != null && 0 < sqlConnectionStringBuilder.DataSource.Length && (sqlConnectionStringBuilder.IntegratedSecurity || 0 < sqlConnectionStringBuilder.UserID.Length))
					{
						flag = true;
					}
				}
				return flag;
			}

			// Token: 0x06002596 RID: 9622 RVA: 0x0029CB88 File Offset: 0x0029BF88
			public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
			{
				return false;
			}

			// Token: 0x06002597 RID: 9623 RVA: 0x0029CB98 File Offset: 0x0029BF98
			public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
			{
				if (this.GetStandardValuesSupportedInternal(context))
				{
					List<string> list = new List<string>();
					try
					{
						SqlConnectionStringBuilder sqlConnectionStringBuilder = (SqlConnectionStringBuilder)context.Instance;
						using (SqlConnection sqlConnection = new SqlConnection())
						{
							sqlConnection.ConnectionString = sqlConnectionStringBuilder.ConnectionString;
							using (SqlCommand sqlCommand = new SqlCommand("SELECT name FROM master.dbo.sysdatabases ORDER BY name", sqlConnection))
							{
								sqlConnection.Open();
								using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
								{
									while (sqlDataReader.Read())
									{
										list.Add(sqlDataReader.GetString(0));
									}
								}
							}
						}
					}
					catch (SqlException ex)
					{
						ADP.TraceExceptionWithoutRethrow(ex);
					}
					return new TypeConverter.StandardValuesCollection(list);
				}
				return null;
			}
		}

		// Token: 0x020002DC RID: 732
		internal sealed class SqlConnectionStringBuilderConverter : ExpandableObjectConverter
		{
			// Token: 0x06002599 RID: 9625 RVA: 0x0029CCC8 File Offset: 0x0029C0C8
			public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
			{
				return typeof(InstanceDescriptor) == destinationType || base.CanConvertTo(context, destinationType);
			}

			// Token: 0x0600259A RID: 9626 RVA: 0x0029CCF8 File Offset: 0x0029C0F8
			public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
			{
				if (destinationType == null)
				{
					throw ADP.ArgumentNull("destinationType");
				}
				if (typeof(InstanceDescriptor) == destinationType)
				{
					SqlConnectionStringBuilder sqlConnectionStringBuilder = value as SqlConnectionStringBuilder;
					if (sqlConnectionStringBuilder != null)
					{
						return this.ConvertToInstanceDescriptor(sqlConnectionStringBuilder);
					}
				}
				return base.ConvertTo(context, culture, value, destinationType);
			}

			// Token: 0x0600259B RID: 9627 RVA: 0x0029CD48 File Offset: 0x0029C148
			private InstanceDescriptor ConvertToInstanceDescriptor(SqlConnectionStringBuilder options)
			{
				Type[] array = new Type[] { typeof(string) };
				object[] array2 = new object[] { options.ConnectionString };
				ConstructorInfo constructor = typeof(SqlConnectionStringBuilder).GetConstructor(array);
				return new InstanceDescriptor(constructor, array2);
			}
		}
	}
}
