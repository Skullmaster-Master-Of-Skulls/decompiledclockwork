using System;

namespace System.Web.UI
{
	/// <summary>Parses master page files.</summary>
	// Token: 0x020002C3 RID: 707
	public class FileLevelMasterPageControlBuilder : FileLevelPageControlBuilder
	{
		// Token: 0x06001FF1 RID: 8177 RVA: 0x0006579C File Offset: 0x0006399C
		internal override void AddContentTemplate(object obj, string templateName, ITemplate template)
		{
			MasterPage masterPage = (MasterPage)obj;
			masterPage.AddContentTemplate(templateName, template);
		}
	}
}
