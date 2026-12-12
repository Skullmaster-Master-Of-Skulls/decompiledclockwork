using System;

namespace System.Web.UI
{
	// Token: 0x020002DE RID: 734
	internal class FileLevelPageThemeBuilder : RootBuilder
	{
		// Token: 0x06002231 RID: 8753 RVA: 0x0006FCC5 File Offset: 0x0006DEC5
		public override void AppendLiteralString(string s)
		{
			if (s != null && !Util.IsWhiteSpaceString(s))
			{
				throw new HttpException(SR.GetString("Literal_content_not_allowed", new object[]
				{
					SR.GetString("Page_theme_skin_file"),
					s.Trim()
				}));
			}
			base.AppendLiteralString(s);
		}

		// Token: 0x06002232 RID: 8754 RVA: 0x0006FD08 File Offset: 0x0006DF08
		public override void AppendSubBuilder(ControlBuilder subBuilder)
		{
			Type controlType = subBuilder.ControlType;
			if (!typeof(Control).IsAssignableFrom(controlType))
			{
				throw new HttpException(SR.GetString("Page_theme_only_controls_allowed", new object[] { (controlType == null) ? string.Empty : controlType.ToString() }));
			}
			if (base.InPageTheme && !ThemeableAttribute.IsTypeThemeable(subBuilder.ControlType))
			{
				throw new HttpParseException(SR.GetString("Type_theme_disabled", new object[] { subBuilder.ControlType.FullName }), null, subBuilder.VirtualPath, null, subBuilder.Line);
			}
			base.AppendSubBuilder(subBuilder);
		}
	}
}
