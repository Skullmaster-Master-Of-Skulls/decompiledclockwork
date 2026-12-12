using System;
using System.Data.ProviderBase;

namespace System.Data.Odbc
{
	// Token: 0x020001DF RID: 479
	internal sealed class OdbcConnectionPoolGroupProviderInfo : DbConnectionPoolGroupProviderInfo
	{
		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06001AAE RID: 6830 RVA: 0x0025F0A8 File Offset: 0x0025E4A8
		// (set) Token: 0x06001AAF RID: 6831 RVA: 0x0025F0C8 File Offset: 0x0025E4C8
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

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06001AB0 RID: 6832 RVA: 0x0025F0E8 File Offset: 0x0025E4E8
		// (set) Token: 0x06001AB1 RID: 6833 RVA: 0x0025F108 File Offset: 0x0025E508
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

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06001AB2 RID: 6834 RVA: 0x0025F128 File Offset: 0x0025E528
		internal bool HasQuoteChar
		{
			get
			{
				return this._hasQuoteChar;
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06001AB3 RID: 6835 RVA: 0x0025F148 File Offset: 0x0025E548
		internal bool HasEscapeChar
		{
			get
			{
				return this._hasEscapeChar;
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06001AB4 RID: 6836 RVA: 0x0025F168 File Offset: 0x0025E568
		// (set) Token: 0x06001AB5 RID: 6837 RVA: 0x0025F188 File Offset: 0x0025E588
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

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06001AB6 RID: 6838 RVA: 0x0025F1A8 File Offset: 0x0025E5A8
		// (set) Token: 0x06001AB7 RID: 6839 RVA: 0x0025F1C8 File Offset: 0x0025E5C8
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

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06001AB8 RID: 6840 RVA: 0x0025F1E8 File Offset: 0x0025E5E8
		// (set) Token: 0x06001AB9 RID: 6841 RVA: 0x0025F208 File Offset: 0x0025E608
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

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06001ABA RID: 6842 RVA: 0x0025F228 File Offset: 0x0025E628
		// (set) Token: 0x06001ABB RID: 6843 RVA: 0x0025F248 File Offset: 0x0025E648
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

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06001ABC RID: 6844 RVA: 0x0025F268 File Offset: 0x0025E668
		// (set) Token: 0x06001ABD RID: 6845 RVA: 0x0025F288 File Offset: 0x0025E688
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

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06001ABE RID: 6846 RVA: 0x0025F2A8 File Offset: 0x0025E6A8
		// (set) Token: 0x06001ABF RID: 6847 RVA: 0x0025F2C8 File Offset: 0x0025E6C8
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

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06001AC0 RID: 6848 RVA: 0x0025F2E8 File Offset: 0x0025E6E8
		// (set) Token: 0x06001AC1 RID: 6849 RVA: 0x0025F308 File Offset: 0x0025E708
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

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06001AC2 RID: 6850 RVA: 0x0025F328 File Offset: 0x0025E728
		// (set) Token: 0x06001AC3 RID: 6851 RVA: 0x0025F348 File Offset: 0x0025E748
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

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06001AC4 RID: 6852 RVA: 0x0025F368 File Offset: 0x0025E768
		// (set) Token: 0x06001AC5 RID: 6853 RVA: 0x0025F388 File Offset: 0x0025E788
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

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06001AC6 RID: 6854 RVA: 0x0025F3A8 File Offset: 0x0025E7A8
		// (set) Token: 0x06001AC7 RID: 6855 RVA: 0x0025F3C8 File Offset: 0x0025E7C8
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

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06001AC8 RID: 6856 RVA: 0x0025F3E8 File Offset: 0x0025E7E8
		// (set) Token: 0x06001AC9 RID: 6857 RVA: 0x0025F408 File Offset: 0x0025E808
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

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06001ACA RID: 6858 RVA: 0x0025F428 File Offset: 0x0025E828
		// (set) Token: 0x06001ACB RID: 6859 RVA: 0x0025F448 File Offset: 0x0025E848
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

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06001ACC RID: 6860 RVA: 0x0025F468 File Offset: 0x0025E868
		// (set) Token: 0x06001ACD RID: 6861 RVA: 0x0025F488 File Offset: 0x0025E888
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

		// Token: 0x04000FC6 RID: 4038
		private string _driverName;

		// Token: 0x04000FC7 RID: 4039
		private string _driverVersion;

		// Token: 0x04000FC8 RID: 4040
		private string _quoteChar;

		// Token: 0x04000FC9 RID: 4041
		private char _escapeChar;

		// Token: 0x04000FCA RID: 4042
		private bool _hasQuoteChar;

		// Token: 0x04000FCB RID: 4043
		private bool _hasEscapeChar;

		// Token: 0x04000FCC RID: 4044
		private bool _isV3Driver;

		// Token: 0x04000FCD RID: 4045
		private int _supportedSQLTypes;

		// Token: 0x04000FCE RID: 4046
		private int _testedSQLTypes;

		// Token: 0x04000FCF RID: 4047
		private int _restrictedSQLBindTypes;

		// Token: 0x04000FD0 RID: 4048
		private bool _noCurrentCatalog;

		// Token: 0x04000FD1 RID: 4049
		private bool _noConnectionDead;

		// Token: 0x04000FD2 RID: 4050
		private bool _noQueryTimeout;

		// Token: 0x04000FD3 RID: 4051
		private bool _noSqlSoptSSNoBrowseTable;

		// Token: 0x04000FD4 RID: 4052
		private bool _noSqlSoptSSHiddenColumns;

		// Token: 0x04000FD5 RID: 4053
		private bool _noSqlCASSColumnKey;

		// Token: 0x04000FD6 RID: 4054
		private bool _noSqlPrimaryKeys;
	}
}
