using System;
using System.Collections.Generic;
using System.Web.Compilation;
using System.Web.Configuration;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x020007AB RID: 1963
	[Serializable]
	internal class HostingEnvironmentParameters
	{
		// Token: 0x17001B20 RID: 6944
		// (get) Token: 0x06005D16 RID: 23830 RVA: 0x00142B67 File Offset: 0x00140D67
		// (set) Token: 0x06005D17 RID: 23831 RVA: 0x00142B6F File Offset: 0x00140D6F
		public HostingEnvironmentFlags HostingFlags
		{
			get
			{
				return this._hostingFlags;
			}
			set
			{
				this._hostingFlags = value;
			}
		}

		// Token: 0x17001B21 RID: 6945
		// (get) Token: 0x06005D18 RID: 23832 RVA: 0x00142B78 File Offset: 0x00140D78
		// (set) Token: 0x06005D19 RID: 23833 RVA: 0x00142B80 File Offset: 0x00140D80
		public string PrecompilationTargetPhysicalDirectory
		{
			get
			{
				return this._precompTargetPhysicalDir;
			}
			set
			{
				this._precompTargetPhysicalDir = FileUtil.FixUpPhysicalDirectory(value);
			}
		}

		// Token: 0x17001B22 RID: 6946
		// (get) Token: 0x06005D1A RID: 23834 RVA: 0x00142B8E File Offset: 0x00140D8E
		// (set) Token: 0x06005D1B RID: 23835 RVA: 0x00142B96 File Offset: 0x00140D96
		public ClientBuildManagerParameter ClientBuildManagerParameter
		{
			get
			{
				return this._clientBuildManagerParameter;
			}
			set
			{
				this._clientBuildManagerParameter = value;
			}
		}

		// Token: 0x17001B23 RID: 6947
		// (get) Token: 0x06005D1C RID: 23836 RVA: 0x00142B9F File Offset: 0x00140D9F
		// (set) Token: 0x06005D1D RID: 23837 RVA: 0x00142BA7 File Offset: 0x00140DA7
		public string IISExpressVersion
		{
			get
			{
				return this._iisExpressVersion;
			}
			set
			{
				this._iisExpressVersion = value;
			}
		}

		// Token: 0x17001B24 RID: 6948
		// (get) Token: 0x06005D1E RID: 23838 RVA: 0x00142BB0 File Offset: 0x00140DB0
		// (set) Token: 0x06005D1F RID: 23839 RVA: 0x00142BB8 File Offset: 0x00140DB8
		public FcnMode FcnMode { get; set; }

		// Token: 0x17001B25 RID: 6949
		// (get) Token: 0x06005D20 RID: 23840 RVA: 0x00142BC1 File Offset: 0x00140DC1
		// (set) Token: 0x06005D21 RID: 23841 RVA: 0x00142BC9 File Offset: 0x00140DC9
		public bool FcnSkipReadAndCacheDacls { get; set; }

		// Token: 0x17001B26 RID: 6950
		// (get) Token: 0x06005D22 RID: 23842 RVA: 0x00142BD2 File Offset: 0x00140DD2
		// (set) Token: 0x06005D23 RID: 23843 RVA: 0x00142BDA File Offset: 0x00140DDA
		public KeyValuePair<string, bool>[] ClrQuirksSwitches { get; set; }

		// Token: 0x040030FB RID: 12539
		private HostingEnvironmentFlags _hostingFlags;

		// Token: 0x040030FC RID: 12540
		private ClientBuildManagerParameter _clientBuildManagerParameter;

		// Token: 0x040030FD RID: 12541
		private string _precompTargetPhysicalDir;

		// Token: 0x040030FE RID: 12542
		private string _iisExpressVersion;
	}
}
