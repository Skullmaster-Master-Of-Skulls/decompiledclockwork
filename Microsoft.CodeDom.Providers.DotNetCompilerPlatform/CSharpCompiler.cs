using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace Microsoft.CodeDom.Providers.DotNetCompilerPlatform
{
	// Token: 0x02000003 RID: 3
	internal class CSharpCompiler : Compiler
	{
		// Token: 0x06000019 RID: 25 RVA: 0x000029B4 File Offset: 0x00000BB4
		public CSharpCompiler(CodeDomProvider codeDomProvider, ICompilerSettings compilerSettings = null)
			: base(codeDomProvider, compilerSettings)
		{
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600001A RID: 26 RVA: 0x000029BE File Offset: 0x00000BBE
		protected override string FileExtension
		{
			get
			{
				return ".cs";
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000029C8 File Offset: 0x00000BC8
		protected override void ProcessCompilerOutputLine(CompilerResults results, string line)
		{
			if (CSharpCompiler.outputRegSimple == null)
			{
				CSharpCompiler.outputRegWithFileAndLine = new Regex("(^(.*)(\\(([0-9]+),([0-9]+)\\)): )(error|warning) ([A-Z]+[0-9]+) ?: (.*)");
				CSharpCompiler.outputRegSimple = new Regex("(error|warning) ([A-Z]+[0-9]+) ?: (.*)");
			}
			Match match = CSharpCompiler.outputRegWithFileAndLine.Match(line);
			bool flag;
			if (match.Success)
			{
				flag = true;
			}
			else
			{
				match = CSharpCompiler.outputRegSimple.Match(line);
				flag = false;
			}
			if (match.Success)
			{
				CompilerError compilerError = new CompilerError();
				if (flag)
				{
					compilerError.FileName = match.Groups[2].Value;
					compilerError.Line = int.Parse(match.Groups[4].Value, CultureInfo.InvariantCulture);
					compilerError.Column = int.Parse(match.Groups[5].Value, CultureInfo.InvariantCulture);
				}
				if (string.Compare(match.Groups[flag ? 6 : 1].Value, "warning", StringComparison.OrdinalIgnoreCase) == 0)
				{
					compilerError.IsWarning = true;
				}
				compilerError.ErrorNumber = match.Groups[flag ? 7 : 2].Value;
				compilerError.ErrorText = match.Groups[flag ? 8 : 3].Value;
				results.Errors.Add(compilerError);
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002B09 File Offset: 0x00000D09
		protected override string FullPathsOption
		{
			get
			{
				return " /fullpaths ";
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002B10 File Offset: 0x00000D10
		protected override void FixUpCompilerParameters(CompilerParameters options)
		{
			base.FixUpCompilerParameters(options);
			List<string> list = new List<string>(5);
			list.AddRange(new string[] { "1659", "1699", "1701" });
			list.Add("612");
			list.Add("618");
			CompilationUtil.PrependCompilerOption(options, "/nowarn:" + string.Join(";", list));
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002B84 File Offset: 0x00000D84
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
			string location = typeof(object).Assembly.Location;
			string text = parameters.CoreAssemblyFileName;
			if (string.IsNullOrWhiteSpace(text))
			{
				text = location;
			}
			if (!string.IsNullOrWhiteSpace(text))
			{
				stringBuilder.Append("/nostdlib+ ");
				stringBuilder.Append("/R:\"").Append(text.Trim()).Append("\" ");
			}
			string text2 = null;
			try
			{
				Assembly assembly = Assembly.Load("System.Runtime, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a");
				text2 = assembly.Location;
			}
			catch
			{
			}
			if (text2 != null)
			{
				stringBuilder.Append(string.Format("/R:\"{0}\" ", text2));
			}
			foreach (string text3 in parameters.ReferencedAssemblies)
			{
				stringBuilder.Append("/R:");
				stringBuilder.Append("\"");
				stringBuilder.Append(text3);
				stringBuilder.Append("\"");
				stringBuilder.Append(" ");
			}
			stringBuilder.Append("/out:");
			stringBuilder.Append("\"");
			stringBuilder.Append(parameters.OutputAssembly);
			stringBuilder.Append("\"");
			stringBuilder.Append(" ");
			if (parameters.IncludeDebugInformation)
			{
				stringBuilder.Append("/D:DEBUG ");
				stringBuilder.Append("/debug+ ");
				stringBuilder.Append("/optimize- ");
			}
			else
			{
				stringBuilder.Append("/debug- ");
				stringBuilder.Append("/optimize+ ");
			}
			if (parameters.Win32Resource != null)
			{
				stringBuilder.Append("/win32res:\"" + parameters.Win32Resource + "\" ");
			}
			foreach (string text4 in parameters.EmbeddedResources)
			{
				stringBuilder.Append("/res:\"");
				stringBuilder.Append(text4);
				stringBuilder.Append("\" ");
			}
			foreach (string text5 in parameters.LinkedResources)
			{
				stringBuilder.Append("/linkres:\"");
				stringBuilder.Append(text5);
				stringBuilder.Append("\" ");
			}
			if (parameters.TreatWarningsAsErrors)
			{
				stringBuilder.Append("/warnaserror+ ");
			}
			else
			{
				stringBuilder.Append("/warnaserror- ");
			}
			if (parameters.WarningLevel >= 0)
			{
				stringBuilder.Append("/w:" + parameters.WarningLevel + " ");
			}
			if (parameters.CompilerOptions != null)
			{
				stringBuilder.Append(parameters.CompilerOptions + " ");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000004 RID: 4
		private static volatile Regex outputRegWithFileAndLine;

		// Token: 0x04000005 RID: 5
		private static volatile Regex outputRegSimple;
	}
}
