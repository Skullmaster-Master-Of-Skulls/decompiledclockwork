using System;
using System.Data.ProviderBase;

namespace System.Data.OleDb
{
	// Token: 0x02000246 RID: 582
	internal sealed class OleDbConnectionPoolGroupProviderInfo : DbConnectionPoolGroupProviderInfo
	{
		// Token: 0x060024CC RID: 9420 RVA: 0x000FB11C File Offset: 0x000FA51C
		internal OleDbConnectionPoolGroupProviderInfo()
		{
		}

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x060024CD RID: 9421 RVA: 0x000FB130 File Offset: 0x000FA530
		internal bool HasQuoteFix
		{
			get
			{
				return this._hasQuoteFix;
			}
		}

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x060024CE RID: 9422 RVA: 0x000FB144 File Offset: 0x000FA544
		internal string QuotePrefix
		{
			get
			{
				return this._quotePrefix;
			}
		}

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x060024CF RID: 9423 RVA: 0x000FB158 File Offset: 0x000FA558
		internal string QuoteSuffix
		{
			get
			{
				return this._quoteSuffix;
			}
		}

		// Token: 0x060024D0 RID: 9424 RVA: 0x000FB16C File Offset: 0x000FA56C
		internal void SetQuoteFix(string prefix, string suffix)
		{
			this._quotePrefix = prefix;
			this._quoteSuffix = suffix;
			this._hasQuoteFix = true;
		}

		// Token: 0x040015AB RID: 5547
		private bool _hasQuoteFix;

		// Token: 0x040015AC RID: 5548
		private string _quotePrefix;

		// Token: 0x040015AD RID: 5549
		private string _quoteSuffix;
	}
}
