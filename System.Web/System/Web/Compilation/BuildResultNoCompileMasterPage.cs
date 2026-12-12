using System;
using System.Collections;
using System.Globalization;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x0200081D RID: 2077
	internal class BuildResultNoCompileMasterPage : BuildResultNoCompileUserControl
	{
		// Token: 0x0600635C RID: 25436 RVA: 0x0015BF73 File Offset: 0x0015A173
		internal BuildResultNoCompileMasterPage(Type baseType, TemplateParser parser)
			: base(baseType, parser)
		{
			this._placeHolderList = ((MasterPageParser)parser).PlaceHolderList;
		}

		// Token: 0x0600635D RID: 25437 RVA: 0x0015BF90 File Offset: 0x0015A190
		public override object CreateInstance()
		{
			MasterPage masterPage = (MasterPage)base.CreateInstance();
			foreach (object obj in this._placeHolderList)
			{
				string text = (string)obj;
				masterPage.ContentPlaceHolders.Add(text.ToLower(CultureInfo.InvariantCulture));
			}
			return masterPage;
		}

		// Token: 0x0400337F RID: 13183
		private ICollection _placeHolderList;
	}
}
