using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Web.Configuration;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x020007F5 RID: 2037
	internal class CbmCodeGeneratorBuildProviderHost : AssemblyBuilder
	{
		// Token: 0x0600612B RID: 24875 RVA: 0x0014FE10 File Offset: 0x0014E010
		internal CbmCodeGeneratorBuildProviderHost(CompilationSection compConfig, ICollection referencedAssemblies, CompilerType compilerType, string generatedFilesDir, string outputAssemblyName)
			: base(compConfig, referencedAssemblies, compilerType, outputAssemblyName)
		{
			if (Directory.Exists(generatedFilesDir))
			{
				foreach (object obj in ((IEnumerable)FileEnumerator.Create(generatedFilesDir)))
				{
					FileData fileData = (FileData)obj;
					if (!fileData.IsDirectory)
					{
						File.Delete(fileData.FullName);
					}
				}
			}
			Directory.CreateDirectory(generatedFilesDir);
			this._generatedFilesDir = generatedFilesDir;
		}

		// Token: 0x0600612C RID: 24876 RVA: 0x0014FE9C File Offset: 0x0014E09C
		internal override TextWriter CreateCodeFile(BuildProvider buildProvider, out string filename)
		{
			string text = BuildManager.GetCacheKeyFromVirtualPath(buildProvider.VirtualPathObject);
			text = Path.Combine(this._generatedFilesDir, text);
			text = FileUtil.TruncatePathIfNeeded(text, 10);
			text = text + "." + this._codeProvider.FileExtension;
			filename = text;
			BuildManager.GenerateFileTable[buildProvider.VirtualPathObject.VirtualPathStringNoTrailingSlash] = text;
			Stream stream = new FileStream(text, FileMode.Create, FileAccess.Write, FileShare.Read);
			return new StreamWriter(stream, Encoding.UTF8);
		}

		// Token: 0x0600612D RID: 24877 RVA: 0x0014FF10 File Offset: 0x0014E110
		internal override void AddBuildProvider(BuildProvider buildProvider)
		{
			if (buildProvider is SourceFileBuildProvider)
			{
				return;
			}
			base.AddBuildProvider(buildProvider);
		}

		// Token: 0x04003282 RID: 12930
		private string _generatedFilesDir;
	}
}
