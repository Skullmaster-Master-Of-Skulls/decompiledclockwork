using System;
using System.Text;

namespace System.Web.UI
{
	// Token: 0x020002E1 RID: 737
	internal class DesignTimePageThemeParser : PageThemeParser
	{
		// Token: 0x06002252 RID: 8786 RVA: 0x00070150 File Offset: 0x0006E350
		internal DesignTimePageThemeParser(string virtualDirPath)
			: base(null, null, null)
		{
			this._themePhysicalPath = virtualDirPath;
		}

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x06002253 RID: 8787 RVA: 0x00070162 File Offset: 0x0006E362
		internal string ThemePhysicalPath
		{
			get
			{
				return this._themePhysicalPath;
			}
		}

		// Token: 0x06002254 RID: 8788 RVA: 0x0007016A File Offset: 0x0006E36A
		internal override void ParseInternal()
		{
			if (base.Text != null)
			{
				base.ParseString(base.Text, base.CurrentVirtualPath, Encoding.UTF8);
			}
		}

		// Token: 0x04001C34 RID: 7220
		private string _themePhysicalPath;
	}
}
