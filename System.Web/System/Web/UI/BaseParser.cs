using System;
using System.Text.RegularExpressions;
using System.Web.Compilation;
using System.Web.Hosting;
using System.Web.RegularExpressions;

namespace System.Web.UI
{
	/// <summary>Provides a base set of functionality for classes involved in parsing ASP.NET page requests and server controls.</summary>
	// Token: 0x0200023F RID: 575
	public class BaseParser
	{
		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x06001ACE RID: 6862 RVA: 0x00053FFF File Offset: 0x000521FF
		internal VirtualPath BaseVirtualDir
		{
			get
			{
				return this._baseVirtualDir;
			}
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06001ACF RID: 6863 RVA: 0x00054007 File Offset: 0x00052207
		// (set) Token: 0x06001AD0 RID: 6864 RVA: 0x0005400F File Offset: 0x0005220F
		internal VirtualPath CurrentVirtualPath
		{
			get
			{
				return this._currentVirtualPath;
			}
			set
			{
				this._currentVirtualPath = value;
				if (value == null)
				{
					return;
				}
				this._baseVirtualDir = value.Parent;
			}
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06001AD1 RID: 6865 RVA: 0x0005402E File Offset: 0x0005222E
		internal string CurrentVirtualPathString
		{
			get
			{
				return VirtualPath.GetVirtualPathString(this.CurrentVirtualPath);
			}
		}

		// Token: 0x06001AD2 RID: 6866 RVA: 0x0005403B File Offset: 0x0005223B
		internal VirtualPath ResolveVirtualPath(VirtualPath virtualPath)
		{
			return VirtualPathProvider.CombineVirtualPathsInternal(this.CurrentVirtualPath, virtualPath);
		}

		// Token: 0x06001AD3 RID: 6867 RVA: 0x00054049 File Offset: 0x00052249
		private bool IsVersion40OrAbove()
		{
			if (HostingEnvironment.IsHosted)
			{
				return MultiTargetingUtil.IsTargetFramework40OrAbove;
			}
			return TargetFrameworkUtil.IsSupportedType(typeof(TagRegex35));
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06001AD4 RID: 6868 RVA: 0x00054067 File Offset: 0x00052267
		internal Regex TagRegex
		{
			get
			{
				if (this._tagRegex == null)
				{
					this._tagRegex = (this.IsVersion40OrAbove() ? BaseParser.tagRegex40 : BaseParser.tagRegex35);
				}
				return this._tagRegex;
			}
		}

		// Token: 0x0400185C RID: 6236
		private VirtualPath _baseVirtualDir;

		// Token: 0x0400185D RID: 6237
		private VirtualPath _currentVirtualPath;

		// Token: 0x0400185E RID: 6238
		private Regex _tagRegex;

		// Token: 0x0400185F RID: 6239
		private static readonly Regex tagRegex35 = new TagRegex35();

		// Token: 0x04001860 RID: 6240
		private static readonly Regex tagRegex40 = new TagRegex();

		// Token: 0x04001861 RID: 6241
		internal static readonly Regex directiveRegex = new DirectiveRegex();

		// Token: 0x04001862 RID: 6242
		internal static readonly Regex endtagRegex = new EndTagRegex();

		// Token: 0x04001863 RID: 6243
		internal static readonly Regex aspCodeRegex = new AspCodeRegex();

		// Token: 0x04001864 RID: 6244
		internal static readonly Regex aspExprRegex = new AspExprRegex();

		// Token: 0x04001865 RID: 6245
		internal static readonly Regex aspEncodedExprRegex = new AspEncodedExprRegex();

		// Token: 0x04001866 RID: 6246
		internal static readonly Regex databindExprRegex = new DatabindExprRegex();

		// Token: 0x04001867 RID: 6247
		internal static readonly Regex commentRegex = new CommentRegex();

		// Token: 0x04001868 RID: 6248
		internal static readonly Regex includeRegex = new IncludeRegex();

		// Token: 0x04001869 RID: 6249
		internal static readonly Regex textRegex = new TextRegex();

		// Token: 0x0400186A RID: 6250
		internal static readonly Regex gtRegex = new GTRegex();

		// Token: 0x0400186B RID: 6251
		internal static readonly Regex ltRegex = new LTRegex();

		// Token: 0x0400186C RID: 6252
		internal static readonly Regex serverTagsRegex = new ServerTagsRegex();

		// Token: 0x0400186D RID: 6253
		internal static readonly Regex runatServerRegex = new RunatServerRegex();
	}
}
