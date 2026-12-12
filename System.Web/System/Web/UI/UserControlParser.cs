using System;
using System.Collections;
using System.Web.Caching;

namespace System.Web.UI
{
	// Token: 0x02000320 RID: 800
	internal class UserControlParser : TemplateControlParser
	{
		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x06002531 RID: 9521 RVA: 0x0007A7F6 File Offset: 0x000789F6
		internal bool FSharedPartialCaching
		{
			get
			{
				return this._fSharedPartialCaching;
			}
		}

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x06002532 RID: 9522 RVA: 0x0007A7FE File Offset: 0x000789FE
		internal string Provider
		{
			get
			{
				return this._provider;
			}
		}

		// Token: 0x06002533 RID: 9523 RVA: 0x0007A806 File Offset: 0x00078A06
		internal override void ProcessConfigSettings()
		{
			base.ProcessConfigSettings();
			this.ApplyBaseType();
		}

		// Token: 0x06002534 RID: 9524 RVA: 0x0007A814 File Offset: 0x00078A14
		internal virtual void ApplyBaseType()
		{
			if (PageParser.DefaultUserControlBaseType != null)
			{
				base.BaseType = PageParser.DefaultUserControlBaseType;
				return;
			}
			if (base.PagesConfig != null && base.PagesConfig.UserControlBaseTypeInternal != null)
			{
				base.BaseType = base.PagesConfig.UserControlBaseTypeInternal;
			}
		}

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x06002535 RID: 9525 RVA: 0x0007A866 File Offset: 0x00078A66
		internal override Type DefaultBaseType
		{
			get
			{
				return typeof(UserControl);
			}
		}

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x06002536 RID: 9526 RVA: 0x00054CB7 File Offset: 0x00052EB7
		internal override string DefaultDirectiveName
		{
			get
			{
				return "control";
			}
		}

		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x06002537 RID: 9527 RVA: 0x0007A872 File Offset: 0x00078A72
		internal override Type DefaultFileLevelBuilderType
		{
			get
			{
				return typeof(FileLevelUserControlBuilder);
			}
		}

		// Token: 0x06002538 RID: 9528 RVA: 0x0007A87E File Offset: 0x00078A7E
		internal override RootBuilder CreateDefaultFileLevelBuilder()
		{
			return new FileLevelUserControlBuilder();
		}

		// Token: 0x06002539 RID: 9529 RVA: 0x0007A888 File Offset: 0x00078A88
		internal override void ProcessOutputCacheDirective(string directiveName, IDictionary directive)
		{
			Util.GetAndRemoveBooleanAttribute(directive, "shared", ref this._fSharedPartialCaching);
			this._provider = Util.GetAndRemoveNonEmptyAttribute(directive, "providerName");
			if (this._provider == "AspNetInternalProvider")
			{
				this._provider = null;
			}
			OutputCache.ThrowIfProviderNotFound(this._provider);
			string andRemoveNonEmptyAttribute = Util.GetAndRemoveNonEmptyAttribute(directive, "sqldependency");
			if (andRemoveNonEmptyAttribute != null)
			{
				SqlCacheDependency.ValidateOutputCacheDependencyString(andRemoveNonEmptyAttribute, false);
				base.OutputCacheParameters.SqlDependency = andRemoveNonEmptyAttribute;
			}
			base.ProcessOutputCacheDirective(directiveName, directive);
		}

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x0600253A RID: 9530 RVA: 0x0007A906 File Offset: 0x00078B06
		internal override bool FVaryByParamsRequiredOnOutputCache
		{
			get
			{
				return base.OutputCacheParameters.VaryByControl == null;
			}
		}

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x0600253B RID: 9531 RVA: 0x0007A916 File Offset: 0x00078B16
		internal override string UnknownOutputCacheAttributeError
		{
			get
			{
				return "Attr_not_supported_in_ucdirective";
			}
		}

		// Token: 0x04001D6E RID: 7534
		private bool _fSharedPartialCaching;

		// Token: 0x04001D6F RID: 7535
		private string _provider;

		// Token: 0x04001D70 RID: 7536
		internal const string defaultDirectiveName = "control";
	}
}
