using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Configuration;

namespace Microsoft.CodeDom.Providers.DotNetCompilerPlatform
{
	// Token: 0x0200000A RID: 10
	internal class VBCompiler : Compiler
	{
		// Token: 0x0600002F RID: 47 RVA: 0x0000301E File Offset: 0x0000121E
		public VBCompiler(CodeDomProvider codeDomProvider, ICompilerSettings compilerSettings = null)
			: base(codeDomProvider, compilerSettings)
		{
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00003028 File Offset: 0x00001228
		protected override string FileExtension
		{
			get
			{
				return ".vb";
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00003030 File Offset: 0x00001230
		protected override void ProcessCompilerOutputLine(CompilerResults results, string line)
		{
			if (VBCompiler.outputReg == null)
			{
				VBCompiler.outputReg = new Regex("^([^(]*)\\(?([0-9]*)\\)? ?:? ?(error|warning) ([A-Z]+[0-9]+) ?: ((.|\\n)*)");
			}
			Match match = VBCompiler.outputReg.Match(line);
			if (match.Success)
			{
				CompilerError compilerError = new CompilerError();
				compilerError.FileName = match.Groups[1].Value;
				string value = match.Groups[2].Value;
				if (value != null && value.Length > 0)
				{
					compilerError.Line = int.Parse(value, CultureInfo.InvariantCulture);
				}
				if (string.Compare(match.Groups[3].Value, "warning", StringComparison.OrdinalIgnoreCase) == 0)
				{
					compilerError.IsWarning = true;
				}
				compilerError.ErrorNumber = match.Groups[4].Value;
				compilerError.ErrorText = match.Groups[5].Value;
				results.Errors.Add(compilerError);
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x0000311C File Offset: 0x0000131C
		protected override void FixUpCompilerParameters(CompilerParameters options)
		{
			base.FixUpCompilerParameters(options);
			CompilationUtil.PrependCompilerOption(options, " /optionInfer+");
			List<string> list = new List<string>(3);
			VBCompiler.AddVBGlobalNamespaceImports(options);
			VBCompiler.AddVBMyFlags(options);
			list.Add("41008");
			list.Add("40000");
			list.Add("40008");
			if (list.Count > 0)
			{
				CompilationUtil.PrependCompilerOption(options, "/nowarn:" + string.Join(",", list));
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00003194 File Offset: 0x00001394
		protected override string CmdArgsFromParameters(CompilerParameters parameters)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (parameters.GenerateExecutable)
			{
				stringBuilder.Append("/t:exe ");
				if (parameters.MainClass != null && parameters.MainClass.Length > 0)
				{
					stringBuilder.Append("/main:");
					stringBuilder.Append(parameters.MainClass);
					stringBuilder.Append(" ");
				}
			}
			else
			{
				stringBuilder.Append("/t:library ");
			}
			stringBuilder.Append("/utf8output ");
			string text = parameters.CoreAssemblyFileName;
			string text2;
			if (string.IsNullOrWhiteSpace(parameters.CoreAssemblyFileName) && VBCompiler.TryGetProbableCoreAssemblyFilePath(parameters, out text2))
			{
				text = text2;
			}
			if (!string.IsNullOrWhiteSpace(text))
			{
				string text3 = text.Trim();
				string directoryName = Path.GetDirectoryName(text3);
				stringBuilder.Append("/nostdlib ");
				stringBuilder.Append("/sdkpath:\"").Append(directoryName).Append("\" ");
				stringBuilder.Append("/R:\"").Append(text3).Append("\" ");
			}
			string text4 = null;
			try
			{
				Assembly assembly = Assembly.Load("System.Runtime, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a");
				text4 = assembly.Location;
			}
			catch
			{
			}
			if (text4 != null)
			{
				stringBuilder.Append(string.Format("/R:\"{0}\" ", text4));
			}
			foreach (string text5 in parameters.ReferencedAssemblies)
			{
				string fileName = Path.GetFileName(text5);
				if (string.Compare(fileName, "Microsoft.VisualBasic.dll", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(fileName, "mscorlib.dll", StringComparison.OrdinalIgnoreCase) != 0)
				{
					stringBuilder.Append("/R:");
					stringBuilder.Append("\"");
					stringBuilder.Append(text5);
					stringBuilder.Append("\"");
					stringBuilder.Append(" ");
				}
			}
			stringBuilder.Append("/out:");
			stringBuilder.Append("\"");
			stringBuilder.Append(parameters.OutputAssembly);
			stringBuilder.Append("\"");
			stringBuilder.Append(" ");
			if (parameters.IncludeDebugInformation)
			{
				stringBuilder.Append("/D:DEBUG=1 ");
				stringBuilder.Append("/debug+ ");
			}
			else
			{
				stringBuilder.Append("/debug- ");
			}
			if (parameters.Win32Resource != null)
			{
				stringBuilder.Append("/win32resource:\"" + parameters.Win32Resource + "\" ");
			}
			foreach (string text6 in parameters.EmbeddedResources)
			{
				stringBuilder.Append("/res:\"");
				stringBuilder.Append(text6);
				stringBuilder.Append("\" ");
			}
			foreach (string text7 in parameters.LinkedResources)
			{
				stringBuilder.Append("/linkres:\"");
				stringBuilder.Append(text7);
				stringBuilder.Append("\" ");
			}
			if (parameters.TreatWarningsAsErrors)
			{
				stringBuilder.Append("/warnaserror+ ");
			}
			if (parameters.CompilerOptions != null)
			{
				stringBuilder.Append(parameters.CompilerOptions + " ");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00003508 File Offset: 0x00001708
		protected override string FullPathsOption
		{
			get
			{
				return "";
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00003510 File Offset: 0x00001710
		internal static bool TryGetProbableCoreAssemblyFilePath(CompilerParameters parameters, out string coreAssemblyFilePath)
		{
			string text = null;
			char[] array = new char[] { Path.DirectorySeparatorChar };
			string text2 = Path.Combine("Reference Assemblies", "Microsoft", "Framework");
			foreach (string text3 in parameters.ReferencedAssemblies)
			{
				if (Path.GetFileName(text3).Equals("mscorlib.dll", StringComparison.OrdinalIgnoreCase))
				{
					coreAssemblyFilePath = string.Empty;
					return false;
				}
				if (text3.IndexOf(text2, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					string[] array2 = text3.Split(array, StringSplitOptions.RemoveEmptyEntries);
					for (int i = 0; i < array2.Length - 5; i++)
					{
						if (string.Equals(array2[i], "Reference Assemblies", StringComparison.OrdinalIgnoreCase) && array2[i + 4].StartsWith("v", StringComparison.OrdinalIgnoreCase))
						{
							if (text != null)
							{
								if (!string.Equals(text, Path.GetDirectoryName(text3), StringComparison.OrdinalIgnoreCase))
								{
									coreAssemblyFilePath = string.Empty;
									return false;
								}
							}
							else
							{
								text = Path.GetDirectoryName(text3);
							}
						}
					}
				}
			}
			if (text != null)
			{
				coreAssemblyFilePath = Path.Combine(text, "mscorlib.dll");
				return true;
			}
			coreAssemblyFilePath = string.Empty;
			return false;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x0000364C File Offset: 0x0000184C
		private static void AddVBMyFlags(CompilerParameters compilParams)
		{
			if (compilParams.CompilerOptions == null)
			{
				compilParams.CompilerOptions = VBCompiler.MySupport;
				return;
			}
			compilParams.CompilerOptions = VBCompiler.MySupport + " " + compilParams.CompilerOptions;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00003680 File Offset: 0x00001880
		private static void AddVBGlobalNamespaceImports(CompilerParameters compilParams)
		{
			if (VBCompiler.VBImportsString == null)
			{
				PagesSection pagesSection = (PagesSection)WebConfigurationManager.GetSection("system.web/pages");
				if (pagesSection.Namespaces == null)
				{
					VBCompiler.VBImportsString = string.Empty;
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("/imports:");
					bool flag = false;
					if (pagesSection.Namespaces.AutoImportVBNamespace)
					{
						stringBuilder.Append("Microsoft.VisualBasic");
						flag = true;
					}
					foreach (object obj in pagesSection.Namespaces)
					{
						NamespaceInfo namespaceInfo = (NamespaceInfo)obj;
						if (flag)
						{
							stringBuilder.Append(',');
						}
						stringBuilder.Append(namespaceInfo.Namespace);
						flag = true;
					}
					VBCompiler.VBImportsString = stringBuilder.ToString();
				}
			}
			if (VBCompiler.VBImportsString.Length > 0)
			{
				CompilationUtil.PrependCompilerOption(compilParams, VBCompiler.VBImportsString);
			}
		}

		// Token: 0x0400000D RID: 13
		internal static string MySupport = "/define:_MYTYPE=\\\"Web\\\"";

		// Token: 0x0400000E RID: 14
		internal static string VBImportsString;

		// Token: 0x0400000F RID: 15
		private static volatile Regex outputReg;
	}
}
