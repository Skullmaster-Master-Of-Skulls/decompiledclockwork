using System;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x0200081C RID: 2076
	internal class BuildResultNoCompileUserControl : BuildResultNoCompileTemplateControl
	{
		// Token: 0x0600635A RID: 25434 RVA: 0x0015BEFC File Offset: 0x0015A0FC
		internal BuildResultNoCompileUserControl(Type baseType, TemplateParser parser)
			: base(baseType, parser)
		{
			UserControlParser userControlParser = (UserControlParser)parser;
			OutputCacheParameters outputCacheParameters = userControlParser.OutputCacheParameters;
			if (outputCacheParameters != null && outputCacheParameters.Duration > 0)
			{
				this._cachingAttribute = new PartialCachingAttribute(outputCacheParameters.Duration, outputCacheParameters.VaryByParam, outputCacheParameters.VaryByControl, outputCacheParameters.VaryByCustom, outputCacheParameters.SqlDependency, userControlParser.FSharedPartialCaching);
				this._cachingAttribute.ProviderName = userControlParser.Provider;
			}
		}

		// Token: 0x17001C23 RID: 7203
		// (get) Token: 0x0600635B RID: 25435 RVA: 0x0015BF6B File Offset: 0x0015A16B
		internal PartialCachingAttribute CachingAttribute
		{
			get
			{
				return this._cachingAttribute;
			}
		}

		// Token: 0x0400337E RID: 13182
		private PartialCachingAttribute _cachingAttribute;
	}
}
