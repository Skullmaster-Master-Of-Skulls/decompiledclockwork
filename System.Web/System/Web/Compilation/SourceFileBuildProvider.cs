using System;
using System.CodeDom;
using System.Collections;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x02000862 RID: 2146
	internal sealed class SourceFileBuildProvider : InternalBuildProvider
	{
		// Token: 0x17001C77 RID: 7287
		// (get) Token: 0x06006560 RID: 25952 RVA: 0x0016493E File Offset: 0x00162B3E
		public override CompilerType CodeCompilerType
		{
			get
			{
				return CompilationUtil.GetCompilerInfoFromVirtualPath(base.VirtualPathObject);
			}
		}

		// Token: 0x06006561 RID: 25953 RVA: 0x0016494C File Offset: 0x00162B4C
		private void EnsureCodeCompileUnit()
		{
			if (this._snippetCompileUnit == null)
			{
				string text = Util.StringFromVirtualPath(base.VirtualPathObject);
				this._snippetCompileUnit = new CodeSnippetCompileUnit(text);
				this._snippetCompileUnit.LinePragma = BaseCodeDomTreeGenerator.CreateCodeLinePragmaHelper(base.VirtualPath, 1);
			}
		}

		// Token: 0x06006562 RID: 25954 RVA: 0x00164990 File Offset: 0x00162B90
		public override void GenerateCode(AssemblyBuilder assemblyBuilder)
		{
			this.EnsureCodeCompileUnit();
			assemblyBuilder.AddCodeCompileUnit(this, this._snippetCompileUnit);
		}

		// Token: 0x06006563 RID: 25955 RVA: 0x001649A5 File Offset: 0x00162BA5
		protected internal override CodeCompileUnit GetCodeCompileUnit(out IDictionary linePragmasTable)
		{
			this.EnsureCodeCompileUnit();
			linePragmasTable = new Hashtable();
			linePragmasTable[1] = this._snippetCompileUnit.LinePragma;
			return this._snippetCompileUnit;
		}

		// Token: 0x17001C78 RID: 7288
		// (get) Token: 0x06006564 RID: 25956 RVA: 0x001649D2 File Offset: 0x00162BD2
		// (set) Token: 0x06006565 RID: 25957 RVA: 0x001649DA File Offset: 0x00162BDA
		internal BuildProvider OwningBuildProvider
		{
			get
			{
				return this._owningBuildProvider;
			}
			set
			{
				this._owningBuildProvider = value;
			}
		}

		// Token: 0x04003431 RID: 13361
		private CodeSnippetCompileUnit _snippetCompileUnit;

		// Token: 0x04003432 RID: 13362
		private BuildProvider _owningBuildProvider;
	}
}
