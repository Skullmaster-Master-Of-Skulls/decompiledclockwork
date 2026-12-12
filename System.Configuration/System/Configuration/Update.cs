using System;

namespace System.Configuration
{
	// Token: 0x0200009D RID: 157
	internal abstract class Update
	{
		// Token: 0x06000631 RID: 1585 RVA: 0x0001D55E File Offset: 0x0001B75E
		internal Update(string configKey, bool moved, string updatedXml)
		{
			this._configKey = configKey;
			this._moved = moved;
			this._updatedXml = updatedXml;
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000632 RID: 1586 RVA: 0x0001D57B File Offset: 0x0001B77B
		internal string ConfigKey
		{
			get
			{
				return this._configKey;
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x0001D583 File Offset: 0x0001B783
		internal bool Moved
		{
			get
			{
				return this._moved;
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x0001D58B File Offset: 0x0001B78B
		internal string UpdatedXml
		{
			get
			{
				return this._updatedXml;
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x0001D593 File Offset: 0x0001B793
		// (set) Token: 0x06000636 RID: 1590 RVA: 0x0001D59B File Offset: 0x0001B79B
		internal bool Retrieved
		{
			get
			{
				return this._retrieved;
			}
			set
			{
				this._retrieved = value;
			}
		}

		// Token: 0x0400035F RID: 863
		private bool _moved;

		// Token: 0x04000360 RID: 864
		private bool _retrieved;

		// Token: 0x04000361 RID: 865
		private string _configKey;

		// Token: 0x04000362 RID: 866
		private string _updatedXml;
	}
}
