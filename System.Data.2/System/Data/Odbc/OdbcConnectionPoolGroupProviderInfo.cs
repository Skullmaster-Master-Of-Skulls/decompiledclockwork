using System;
using System.Data.ProviderBase;

namespace System.Data.Odbc
{
	// Token: 0x02000294 RID: 660
	internal sealed class OdbcConnectionPoolGroupProviderInfo : DbConnectionPoolGroupProviderInfo
	{
		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x0600281B RID: 10267 RVA: 0x0010CB68 File Offset: 0x0010BF68
		// (set) Token: 0x0600281C RID: 10268 RVA: 0x0010CB7C File Offset: 0x0010BF7C
		internal string DriverName
		{
			get
			{
				return this._driverName;
			}
			set
			{
				this._driverName = value;
			}
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x0600281D RID: 10269 RVA: 0x0010CB90 File Offset: 0x0010BF90
		// (set) Token: 0x0600281E RID: 10270 RVA: 0x0010CBA4 File Offset: 0x0010BFA4
		internal string DriverVersion
		{
			get
			{
				return this._driverVersion;
			}
			set
			{
				this._driverVersion = value;
			}
		}

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x0600281F RID: 10271 RVA: 0x0010CBB8 File Offset: 0x0010BFB8
		internal bool HasQuoteChar
		{
			get
			{
				return this._hasQuoteChar;
			}
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x06002820 RID: 10272 RVA: 0x0010CBCC File Offset: 0x0010BFCC
		internal bool HasEscapeChar
		{
			get
			{
				return this._hasEscapeChar;
			}
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x06002821 RID: 10273 RVA: 0x0010CBE0 File Offset: 0x0010BFE0
		// (set) Token: 0x06002822 RID: 10274 RVA: 0x0010CBF4 File Offset: 0x0010BFF4
		internal string QuoteChar
		{
			get
			{
				return this._quoteChar;
			}
			set
			{
				this._quoteChar = value;
				this._hasQuoteChar = true;
			}
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06002823 RID: 10275 RVA: 0x0010CC10 File Offset: 0x0010C010
		// (set) Token: 0x06002824 RID: 10276 RVA: 0x0010CC24 File Offset: 0x0010C024
		internal char EscapeChar
		{
			get
			{
				return this._escapeChar;
			}
			set
			{
				this._escapeChar = value;
				this._hasEscapeChar = true;
			}
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06002825 RID: 10277 RVA: 0x0010CC40 File Offset: 0x0010C040
		// (set) Token: 0x06002826 RID: 10278 RVA: 0x0010CC54 File Offset: 0x0010C054
		internal bool IsV3Driver
		{
			get
			{
				return this._isV3Driver;
			}
			set
			{
				this._isV3Driver = value;
			}
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06002827 RID: 10279 RVA: 0x0010CC68 File Offset: 0x0010C068
		// (set) Token: 0x06002828 RID: 10280 RVA: 0x0010CC7C File Offset: 0x0010C07C
		internal int SupportedSQLTypes
		{
			get
			{
				return this._supportedSQLTypes;
			}
			set
			{
				this._supportedSQLTypes = value;
			}
		}

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06002829 RID: 10281 RVA: 0x0010CC90 File Offset: 0x0010C090
		// (set) Token: 0x0600282A RID: 10282 RVA: 0x0010CCA4 File Offset: 0x0010C0A4
		internal int TestedSQLTypes
		{
			get
			{
				return this._testedSQLTypes;
			}
			set
			{
				this._testedSQLTypes = value;
			}
		}

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x0600282B RID: 10283 RVA: 0x0010CCB8 File Offset: 0x0010C0B8
		// (set) Token: 0x0600282C RID: 10284 RVA: 0x0010CCCC File Offset: 0x0010C0CC
		internal int RestrictedSQLBindTypes
		{
			get
			{
				return this._restrictedSQLBindTypes;
			}
			set
			{
				this._restrictedSQLBindTypes = value;
			}
		}

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x0600282D RID: 10285 RVA: 0x0010CCE0 File Offset: 0x0010C0E0
		// (set) Token: 0x0600282E RID: 10286 RVA: 0x0010CCF4 File Offset: 0x0010C0F4
		internal bool NoCurrentCatalog
		{
			get
			{
				return this._noCurrentCatalog;
			}
			set
			{
				this._noCurrentCatalog = value;
			}
		}

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x0600282F RID: 10287 RVA: 0x0010CD08 File Offset: 0x0010C108
		// (set) Token: 0x06002830 RID: 10288 RVA: 0x0010CD1C File Offset: 0x0010C11C
		internal bool NoConnectionDead
		{
			get
			{
				return this._noConnectionDead;
			}
			set
			{
				this._noConnectionDead = value;
			}
		}

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x06002831 RID: 10289 RVA: 0x0010CD30 File Offset: 0x0010C130
		// (set) Token: 0x06002832 RID: 10290 RVA: 0x0010CD44 File Offset: 0x0010C144
		internal bool NoQueryTimeout
		{
			get
			{
				return this._noQueryTimeout;
			}
			set
			{
				this._noQueryTimeout = value;
			}
		}

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x06002833 RID: 10291 RVA: 0x0010CD58 File Offset: 0x0010C158
		// (set) Token: 0x06002834 RID: 10292 RVA: 0x0010CD6C File Offset: 0x0010C16C
		internal bool NoSqlSoptSSNoBrowseTable
		{
			get
			{
				return this._noSqlSoptSSNoBrowseTable;
			}
			set
			{
				this._noSqlSoptSSNoBrowseTable = value;
			}
		}

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06002835 RID: 10293 RVA: 0x0010CD80 File Offset: 0x0010C180
		// (set) Token: 0x06002836 RID: 10294 RVA: 0x0010CD94 File Offset: 0x0010C194
		internal bool NoSqlSoptSSHiddenColumns
		{
			get
			{
				return this._noSqlSoptSSHiddenColumns;
			}
			set
			{
				this._noSqlSoptSSHiddenColumns = value;
			}
		}

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x06002837 RID: 10295 RVA: 0x0010CDA8 File Offset: 0x0010C1A8
		// (set) Token: 0x06002838 RID: 10296 RVA: 0x0010CDBC File Offset: 0x0010C1BC
		internal bool NoSqlCASSColumnKey
		{
			get
			{
				return this._noSqlCASSColumnKey;
			}
			set
			{
				this._noSqlCASSColumnKey = value;
			}
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x06002839 RID: 10297 RVA: 0x0010CDD0 File Offset: 0x0010C1D0
		// (set) Token: 0x0600283A RID: 10298 RVA: 0x0010CDE4 File Offset: 0x0010C1E4
		internal bool NoSqlPrimaryKeys
		{
			get
			{
				return this._noSqlPrimaryKeys;
			}
			set
			{
				this._noSqlPrimaryKeys = value;
			}
		}

		// Token: 0x04001A6C RID: 6764
		private string _driverName;

		// Token: 0x04001A6D RID: 6765
		private string _driverVersion;

		// Token: 0x04001A6E RID: 6766
		private string _quoteChar;

		// Token: 0x04001A6F RID: 6767
		private char _escapeChar;

		// Token: 0x04001A70 RID: 6768
		private bool _hasQuoteChar;

		// Token: 0x04001A71 RID: 6769
		private bool _hasEscapeChar;

		// Token: 0x04001A72 RID: 6770
		private bool _isV3Driver;

		// Token: 0x04001A73 RID: 6771
		private int _supportedSQLTypes;

		// Token: 0x04001A74 RID: 6772
		private int _testedSQLTypes;

		// Token: 0x04001A75 RID: 6773
		private int _restrictedSQLBindTypes;

		// Token: 0x04001A76 RID: 6774
		private bool _noCurrentCatalog;

		// Token: 0x04001A77 RID: 6775
		private bool _noConnectionDead;

		// Token: 0x04001A78 RID: 6776
		private bool _noQueryTimeout;

		// Token: 0x04001A79 RID: 6777
		private bool _noSqlSoptSSNoBrowseTable;

		// Token: 0x04001A7A RID: 6778
		private bool _noSqlSoptSSHiddenColumns;

		// Token: 0x04001A7B RID: 6779
		private bool _noSqlCASSColumnKey;

		// Token: 0x04001A7C RID: 6780
		private bool _noSqlPrimaryKeys;
	}
}
