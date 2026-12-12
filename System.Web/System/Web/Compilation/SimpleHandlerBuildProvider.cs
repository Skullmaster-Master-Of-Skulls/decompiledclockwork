using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Web.UI;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x0200085F RID: 2143
	[BuildProviderAppliesTo(BuildProviderAppliesTo.Web)]
	internal abstract class SimpleHandlerBuildProvider : InternalBuildProvider
	{
		// Token: 0x17001C74 RID: 7284
		// (get) Token: 0x06006550 RID: 25936 RVA: 0x0016479E File Offset: 0x0016299E
		internal override IAssemblyDependencyParser AssemblyDependencyParser
		{
			get
			{
				return this._parser;
			}
		}

		// Token: 0x06006551 RID: 25937
		protected abstract SimpleWebHandlerParser CreateParser();

		// Token: 0x17001C75 RID: 7285
		// (get) Token: 0x06006552 RID: 25938 RVA: 0x001647A8 File Offset: 0x001629A8
		public override CompilerType CodeCompilerType
		{
			get
			{
				this._parser = this.CreateParser();
				this._parser.SetBuildProvider(this);
				this._parser.IgnoreParseErrors = this.IgnoreParseErrors;
				this._parser.Parse(base.ReferencedAssemblies);
				return this._parser.CompilerType;
			}
		}

		// Token: 0x06006553 RID: 25939 RVA: 0x001647FC File Offset: 0x001629FC
		protected internal override CodeCompileUnit GetCodeCompileUnit(out IDictionary linePragmasTable)
		{
			CodeCompileUnit codeModel = this._parser.GetCodeModel();
			linePragmasTable = this._parser.GetLinePragmasTable();
			return codeModel;
		}

		// Token: 0x06006554 RID: 25940 RVA: 0x00164824 File Offset: 0x00162A24
		public override void GenerateCode(AssemblyBuilder assemblyBuilder)
		{
			CodeCompileUnit codeModel = this._parser.GetCodeModel();
			if (codeModel == null)
			{
				return;
			}
			assemblyBuilder.AddCodeCompileUnit(this, codeModel);
			if (this._parser.AssemblyDependencies != null)
			{
				foreach (object obj in this._parser.AssemblyDependencies)
				{
					Assembly assembly = (Assembly)obj;
					assemblyBuilder.AddAssemblyReference(assembly, codeModel);
				}
			}
		}

		// Token: 0x06006555 RID: 25941 RVA: 0x001648A8 File Offset: 0x00162AA8
		public override Type GetGeneratedType(CompilerResults results)
		{
			Type type;
			if (this._parser.HasInlineCode)
			{
				type = this._parser.GetTypeToCache(results.CompiledAssembly);
			}
			else
			{
				type = this._parser.GetTypeToCache(null);
			}
			return type;
		}

		// Token: 0x17001C76 RID: 7286
		// (get) Token: 0x06006556 RID: 25942 RVA: 0x001648E4 File Offset: 0x00162AE4
		public override ICollection VirtualPathDependencies
		{
			get
			{
				return this._parser.SourceDependencies;
			}
		}

		// Token: 0x06006557 RID: 25943 RVA: 0x001648F1 File Offset: 0x00162AF1
		internal CompilerType GetDefaultCompilerTypeForLanguageInternal(string language)
		{
			return base.GetDefaultCompilerTypeForLanguage(language);
		}

		// Token: 0x06006558 RID: 25944 RVA: 0x001648FA File Offset: 0x00162AFA
		internal CompilerType GetDefaultCompilerTypeInternal()
		{
			return base.GetDefaultCompilerType();
		}

		// Token: 0x06006559 RID: 25945 RVA: 0x00164902 File Offset: 0x00162B02
		internal TextReader OpenReaderInternal()
		{
			return base.OpenReader();
		}

		// Token: 0x0600655A RID: 25946 RVA: 0x0016490A File Offset: 0x00162B0A
		internal override ICollection GetGeneratedTypeNames()
		{
			return new SingleObjectCollection(this._parser.TypeName);
		}

		// Token: 0x04003430 RID: 13360
		private SimpleWebHandlerParser _parser;
	}
}
