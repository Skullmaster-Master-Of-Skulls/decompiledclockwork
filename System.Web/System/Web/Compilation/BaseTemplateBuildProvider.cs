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
	// Token: 0x020007FC RID: 2044
	internal abstract class BaseTemplateBuildProvider : InternalBuildProvider
	{
		// Token: 0x17001BB8 RID: 7096
		// (get) Token: 0x0600618A RID: 24970 RVA: 0x00151E34 File Offset: 0x00150034
		internal TemplateParser Parser
		{
			get
			{
				return this._parser;
			}
		}

		// Token: 0x17001BB9 RID: 7097
		// (get) Token: 0x0600618B RID: 24971 RVA: 0x00151E34 File Offset: 0x00150034
		internal override IAssemblyDependencyParser AssemblyDependencyParser
		{
			get
			{
				return this._parser;
			}
		}

		// Token: 0x0600618C RID: 24972
		protected abstract TemplateParser CreateParser();

		// Token: 0x0600618D RID: 24973
		internal abstract BaseCodeDomTreeGenerator CreateCodeDomTreeGenerator(TemplateParser parser);

		// Token: 0x0600618E RID: 24974 RVA: 0x00151E3C File Offset: 0x0015003C
		protected internal override CodeCompileUnit GetCodeCompileUnit(out IDictionary linePragmasTable)
		{
			Type codeDomProviderType = this._parser.CompilerType.CodeDomProviderType;
			CodeDomProvider codeDomProvider = CompilationUtil.CreateCodeDomProviderNonPublic(codeDomProviderType);
			BaseCodeDomTreeGenerator baseCodeDomTreeGenerator = this.CreateCodeDomTreeGenerator(this._parser);
			baseCodeDomTreeGenerator.SetDesignerMode();
			CodeCompileUnit codeDomTree = baseCodeDomTreeGenerator.GetCodeDomTree(codeDomProvider, new StringResourceBuilder(), base.VirtualPathObject);
			linePragmasTable = baseCodeDomTreeGenerator.LinePragmasTable;
			return codeDomTree;
		}

		// Token: 0x17001BBA RID: 7098
		// (get) Token: 0x0600618F RID: 24975 RVA: 0x00151E90 File Offset: 0x00150090
		public override CompilerType CodeCompilerType
		{
			get
			{
				this._parser = this.CreateParser();
				if (this.IgnoreParseErrors)
				{
					this._parser.IgnoreParseErrors = true;
				}
				if (base.IgnoreControlProperties)
				{
					this._parser.IgnoreControlProperties = true;
				}
				if (!base.ThrowOnFirstParseError)
				{
					this._parser.ThrowOnFirstParseError = false;
				}
				this._parser.Parse(base.ReferencedAssemblies, base.VirtualPathObject);
				if (!this.Parser.RequiresCompilation)
				{
					return null;
				}
				return this._parser.CompilerType;
			}
		}

		// Token: 0x06006190 RID: 24976 RVA: 0x00151F16 File Offset: 0x00150116
		internal override ICollection GetCompileWithDependencies()
		{
			if (this._parser.CodeFileVirtualPath == null)
			{
				return null;
			}
			return new SingleObjectCollection(this._parser.CodeFileVirtualPath);
		}

		// Token: 0x06006191 RID: 24977 RVA: 0x00151F40 File Offset: 0x00150140
		public override void GenerateCode(AssemblyBuilder assemblyBuilder)
		{
			if (!this.Parser.RequiresCompilation)
			{
				return;
			}
			BaseCodeDomTreeGenerator baseCodeDomTreeGenerator = this.CreateCodeDomTreeGenerator(this._parser);
			CodeCompileUnit codeDomTree = baseCodeDomTreeGenerator.GetCodeDomTree(assemblyBuilder.CodeDomProvider, assemblyBuilder.StringResourceBuilder, base.VirtualPathObject);
			if (codeDomTree != null)
			{
				if (this._parser.AssemblyDependencies != null)
				{
					foreach (object obj in ((IEnumerable)this._parser.AssemblyDependencies))
					{
						Assembly assembly = (Assembly)obj;
						assemblyBuilder.AddAssemblyReference(assembly, codeDomTree);
					}
				}
				assemblyBuilder.AddCodeCompileUnit(this, codeDomTree);
			}
			this._instantiatableFullTypeName = baseCodeDomTreeGenerator.GetInstantiatableFullTypeName();
			if (this._instantiatableFullTypeName != null)
			{
				assemblyBuilder.GenerateTypeFactory(this._instantiatableFullTypeName, codeDomTree);
			}
			this._intermediateFullTypeName = baseCodeDomTreeGenerator.GetIntermediateFullTypeName();
		}

		// Token: 0x06006192 RID: 24978 RVA: 0x0015201C File Offset: 0x0015021C
		public override Type GetGeneratedType(CompilerResults results)
		{
			return this.GetGeneratedType(results, false);
		}

		// Token: 0x06006193 RID: 24979 RVA: 0x00152028 File Offset: 0x00150228
		internal Type GetGeneratedType(CompilerResults results, bool useDelayLoadTypeIfEnabled)
		{
			if (!this.Parser.RequiresCompilation)
			{
				return null;
			}
			string text;
			if (this._instantiatableFullTypeName == null)
			{
				if (!(this.Parser.CodeFileVirtualPath != null))
				{
					return this.Parser.BaseType;
				}
				text = this._intermediateFullTypeName;
			}
			else
			{
				text = this._instantiatableFullTypeName;
			}
			Type type;
			if (useDelayLoadTypeIfEnabled && DelayLoadType.Enabled)
			{
				string fileName = Path.GetFileName(results.PathToAssembly);
				string assemblyNameFromFileName = Util.GetAssemblyNameFromFileName(fileName);
				type = new DelayLoadType(assemblyNameFromFileName, text);
			}
			else
			{
				type = results.CompiledAssembly.GetType(text);
			}
			return type;
		}

		// Token: 0x06006194 RID: 24980 RVA: 0x001520B0 File Offset: 0x001502B0
		internal override BuildResultCompiledType CreateBuildResult(Type t)
		{
			return new BuildResultCompiledTemplateType(t);
		}

		// Token: 0x17001BBB RID: 7099
		// (get) Token: 0x06006195 RID: 24981 RVA: 0x001520B8 File Offset: 0x001502B8
		public override ICollection VirtualPathDependencies
		{
			get
			{
				return this._parser.SourceDependencies;
			}
		}

		// Token: 0x06006196 RID: 24982 RVA: 0x001520C8 File Offset: 0x001502C8
		internal override ICollection GetGeneratedTypeNames()
		{
			if (this._parser.GeneratedClassName == null && this._parser.BaseTypeName == null)
			{
				return null;
			}
			ArrayList arrayList = new ArrayList();
			if (this._parser.GeneratedClassName != null)
			{
				arrayList.Add(this._parser.GeneratedClassName);
			}
			if (this._parser.BaseTypeName != null)
			{
				arrayList.Add(Util.MakeFullTypeName(this._parser.BaseTypeNamespace, this._parser.BaseTypeName));
			}
			return arrayList;
		}

		// Token: 0x040032B9 RID: 12985
		private TemplateParser _parser;

		// Token: 0x040032BA RID: 12986
		private string _instantiatableFullTypeName;

		// Token: 0x040032BB RID: 12987
		private string _intermediateFullTypeName;
	}
}
