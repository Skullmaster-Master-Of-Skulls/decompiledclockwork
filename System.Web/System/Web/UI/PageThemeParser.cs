using System;
using System.Collections;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x020002E0 RID: 736
	internal class PageThemeParser : BaseTemplateParser
	{
		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x06002246 RID: 8774 RVA: 0x0006FF91 File Offset: 0x0006E191
		internal VirtualPath VirtualDirPath
		{
			get
			{
				return this._virtualDirPath;
			}
		}

		// Token: 0x06002247 RID: 8775 RVA: 0x0006FF99 File Offset: 0x0006E199
		internal PageThemeParser(VirtualPath virtualDirPath, IList skinFileList, IList cssFileList)
		{
			this._virtualDirPath = virtualDirPath;
			this._skinFileList = skinFileList;
			this._cssFileList = cssFileList;
		}

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x06002248 RID: 8776 RVA: 0x0006FFB6 File Offset: 0x0006E1B6
		internal ICollection CssFileList
		{
			get
			{
				return this._cssFileList;
			}
		}

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x06002249 RID: 8777 RVA: 0x0006FFBE File Offset: 0x0006E1BE
		internal override Type DefaultBaseType
		{
			get
			{
				return typeof(PageTheme);
			}
		}

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x0600224A RID: 8778 RVA: 0x0006FFCA File Offset: 0x0006E1CA
		internal override string DefaultDirectiveName
		{
			get
			{
				return "skin";
			}
		}

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x0600224B RID: 8779 RVA: 0x00007722 File Offset: 0x00005922
		internal override bool IsCodeAllowed
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x0600224C RID: 8780 RVA: 0x0006FFD1 File Offset: 0x0006E1D1
		// (set) Token: 0x0600224D RID: 8781 RVA: 0x0006FFD9 File Offset: 0x0006E1D9
		internal ControlBuilder CurrentSkinBuilder
		{
			get
			{
				return this._currentSkinBuilder;
			}
			set
			{
				this._currentSkinBuilder = value;
			}
		}

		// Token: 0x0600224E RID: 8782 RVA: 0x0006FFE2 File Offset: 0x0006E1E2
		internal override RootBuilder CreateDefaultFileLevelBuilder()
		{
			return new FileLevelPageThemeBuilder();
		}

		// Token: 0x0600224F RID: 8783 RVA: 0x0006FFEC File Offset: 0x0006E1EC
		internal override void ParseInternal()
		{
			if (this._skinFileList != null)
			{
				foreach (object obj in this._skinFileList)
				{
					string text = (string)obj;
					base.ParseFile(null, text);
				}
			}
			base.AddSourceDependency(this._virtualDirPath);
		}

		// Token: 0x06002250 RID: 8784 RVA: 0x0007005C File Offset: 0x0006E25C
		internal override void ProcessDirective(string directiveName, IDictionary directive)
		{
			if (directiveName == null || directiveName.Length == 0 || StringUtil.EqualsIgnoreCase(directiveName, this.DefaultDirectiveName))
			{
				if (this._mainDirectiveProcessed)
				{
					base.ProcessError(SR.GetString("Only_one_directive_allowed", new object[] { this.DefaultDirectiveName }));
					return;
				}
				this.ProcessMainDirective(directive);
				this._mainDirectiveProcessed = true;
				return;
			}
			else
			{
				if (StringUtil.EqualsIgnoreCase(directiveName, "register"))
				{
					base.ProcessDirective(directiveName, directive);
					return;
				}
				base.ProcessError(SR.GetString("Unknown_directive", new object[] { directiveName }));
				return;
			}
		}

		// Token: 0x06002251 RID: 8785 RVA: 0x000700EC File Offset: 0x0006E2EC
		internal override bool ProcessMainDirectiveAttribute(string deviceName, string name, string value, IDictionary parseData)
		{
			if (name == "classname" || name == "compilationmode" || name == "inherits")
			{
				base.ProcessError(SR.GetString("Attr_not_supported_in_directive", new object[] { name, this.DefaultDirectiveName }));
				return false;
			}
			return base.ProcessMainDirectiveAttribute(deviceName, name, value, parseData);
		}

		// Token: 0x04001C2E RID: 7214
		internal const string defaultDirectiveName = "skin";

		// Token: 0x04001C2F RID: 7215
		private bool _mainDirectiveProcessed;

		// Token: 0x04001C30 RID: 7216
		private IList _skinFileList;

		// Token: 0x04001C31 RID: 7217
		private IList _cssFileList;

		// Token: 0x04001C32 RID: 7218
		private ControlBuilder _currentSkinBuilder;

		// Token: 0x04001C33 RID: 7219
		private VirtualPath _virtualDirPath;
	}
}
