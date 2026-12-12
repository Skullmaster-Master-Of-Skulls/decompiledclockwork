using System;
using System.Diagnostics;

namespace System.Configuration
{
	// Token: 0x0200005E RID: 94
	[DebuggerDisplay("FactoryId {ConfigKey}")]
	internal class FactoryId
	{
		// Token: 0x0600039D RID: 925 RVA: 0x00013890 File Offset: 0x00011A90
		internal FactoryId(string configKey, string group, string name)
		{
			this._configKey = configKey;
			this._group = group;
			this._name = name;
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600039E RID: 926 RVA: 0x000138AD File Offset: 0x00011AAD
		internal string ConfigKey
		{
			get
			{
				return this._configKey;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600039F RID: 927 RVA: 0x000138B5 File Offset: 0x00011AB5
		internal string Group
		{
			get
			{
				return this._group;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x000138BD File Offset: 0x00011ABD
		internal string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x04000266 RID: 614
		private string _configKey;

		// Token: 0x04000267 RID: 615
		private string _group;

		// Token: 0x04000268 RID: 616
		private string _name;
	}
}
