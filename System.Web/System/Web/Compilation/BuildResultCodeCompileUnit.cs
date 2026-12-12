using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x0200081E RID: 2078
	internal class BuildResultCodeCompileUnit : BuildResult
	{
		// Token: 0x0600635E RID: 25438 RVA: 0x0015B7A0 File Offset: 0x001599A0
		internal BuildResultCodeCompileUnit()
		{
		}

		// Token: 0x0600635F RID: 25439 RVA: 0x0015C008 File Offset: 0x0015A208
		internal BuildResultCodeCompileUnit(Type codeDomProviderType, CodeCompileUnit codeCompileUnit, CompilerParameters compilerParameters, IDictionary linePragmasTable)
		{
			this._codeDomProviderType = codeDomProviderType;
			this._codeCompileUnit = codeCompileUnit;
			this._compilerParameters = compilerParameters;
			this._linePragmasTable = linePragmasTable;
		}

		// Token: 0x17001C24 RID: 7204
		// (get) Token: 0x06006360 RID: 25440 RVA: 0x0015C02D File Offset: 0x0015A22D
		internal Type CodeDomProviderType
		{
			get
			{
				return this._codeDomProviderType;
			}
		}

		// Token: 0x17001C25 RID: 7205
		// (get) Token: 0x06006361 RID: 25441 RVA: 0x0015C035 File Offset: 0x0015A235
		internal CodeCompileUnit CodeCompileUnit
		{
			get
			{
				return this._codeCompileUnit;
			}
		}

		// Token: 0x17001C26 RID: 7206
		// (get) Token: 0x06006362 RID: 25442 RVA: 0x0015C03D File Offset: 0x0015A23D
		internal CompilerParameters CompilerParameters
		{
			get
			{
				return this._compilerParameters;
			}
		}

		// Token: 0x17001C27 RID: 7207
		// (get) Token: 0x06006363 RID: 25443 RVA: 0x0015C045 File Offset: 0x0015A245
		internal IDictionary LinePragmasTable
		{
			get
			{
				return this._linePragmasTable;
			}
		}

		// Token: 0x17001C28 RID: 7208
		// (get) Token: 0x06006364 RID: 25444 RVA: 0x000097B7 File Offset: 0x000079B7
		internal override bool CacheToDisk
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06006365 RID: 25445 RVA: 0x0015C04D File Offset: 0x0015A24D
		internal override BuildResultTypeCode GetCode()
		{
			return BuildResultTypeCode.BuildResultCodeCompileUnit;
		}

		// Token: 0x06006366 RID: 25446 RVA: 0x0015C050 File Offset: 0x0015A250
		private string GetPreservationFileName()
		{
			return this._cacheKey + ".ccu";
		}

		// Token: 0x06006367 RID: 25447 RVA: 0x0015C064 File Offset: 0x0015A264
		protected override void ComputeHashCode(HashCodeCombiner hashCodeCombiner)
		{
			base.ComputeHashCode(hashCodeCombiner);
			CompilationSection compilationConfig = MTConfigUtil.GetCompilationConfig(base.VirtualPath);
			hashCodeCombiner.AddObject(compilationConfig.RecompilationHash);
			PagesSection pagesConfig = MTConfigUtil.GetPagesConfig(base.VirtualPath);
			hashCodeCombiner.AddObject(Util.GetRecompilationHash(pagesConfig));
		}

		// Token: 0x06006368 RID: 25448 RVA: 0x0015C0A8 File Offset: 0x0015A2A8
		internal override void GetPreservedAttributes(PreservationFileReader pfr)
		{
			base.GetPreservedAttributes(pfr);
			string text = pfr.GetAttribute("CCUpreservationFileName");
			text = Path.Combine(HttpRuntime.CodegenDirInternal, text);
			using (FileStream fileStream = File.Open(text, FileMode.Open))
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				this._codeCompileUnit = binaryFormatter.Deserialize(fileStream) as CodeCompileUnit;
				this._codeDomProviderType = (Type)binaryFormatter.Deserialize(fileStream);
				this._compilerParameters = (CompilerParameters)binaryFormatter.Deserialize(fileStream);
				this._linePragmasTable = binaryFormatter.Deserialize(fileStream) as IDictionary;
			}
		}

		// Token: 0x06006369 RID: 25449 RVA: 0x0015C148 File Offset: 0x0015A348
		internal void SetCacheKey(string cacheKey)
		{
			this._cacheKey = cacheKey;
		}

		// Token: 0x0600636A RID: 25450 RVA: 0x0015C154 File Offset: 0x0015A354
		internal override void SetPreservedAttributes(PreservationFileWriter pfw)
		{
			base.SetPreservedAttributes(pfw);
			string text = this.GetPreservationFileName();
			pfw.SetAttribute("CCUpreservationFileName", text);
			text = Path.Combine(HttpRuntime.CodegenDirInternal, text);
			using (FileStream fileStream = File.Open(text, FileMode.Create))
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				if (this._codeCompileUnit != null)
				{
					binaryFormatter.Serialize(fileStream, this._codeCompileUnit);
				}
				else
				{
					binaryFormatter.Serialize(fileStream, new object());
				}
				binaryFormatter.Serialize(fileStream, this._codeDomProviderType);
				binaryFormatter.Serialize(fileStream, this._compilerParameters);
				if (this._linePragmasTable != null)
				{
					binaryFormatter.Serialize(fileStream, this._linePragmasTable);
				}
				else
				{
					binaryFormatter.Serialize(fileStream, new object());
				}
			}
		}

		// Token: 0x0600636B RID: 25451 RVA: 0x0015C214 File Offset: 0x0015A414
		internal override void RemoveOutOfDateResources(PreservationFileReader pfr)
		{
			string text = pfr.GetAttribute("CCUpreservationFileName");
			text = Path.Combine(HttpRuntime.CodegenDirInternal, text);
			File.Delete(text);
		}

		// Token: 0x04003380 RID: 13184
		private Type _codeDomProviderType;

		// Token: 0x04003381 RID: 13185
		private CodeCompileUnit _codeCompileUnit;

		// Token: 0x04003382 RID: 13186
		private CompilerParameters _compilerParameters;

		// Token: 0x04003383 RID: 13187
		private IDictionary _linePragmasTable;

		// Token: 0x04003384 RID: 13188
		private string _cacheKey;

		// Token: 0x04003385 RID: 13189
		private const string fileNameAttribute = "CCUpreservationFileName";
	}
}
