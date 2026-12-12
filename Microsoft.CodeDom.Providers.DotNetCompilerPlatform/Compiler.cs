using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;

namespace Microsoft.CodeDom.Providers.DotNetCompilerPlatform
{
	// Token: 0x02000002 RID: 2
	internal abstract class Compiler : ICodeCompiler
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000002D0
		public Compiler(CodeDomProvider codeDomProvider, ICompilerSettings compilerSettings)
		{
			this._codeDomProvider = codeDomProvider;
			this._compilerSettings = compilerSettings;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020E8 File Offset: 0x000002E8
		public CompilerResults CompileAssemblyFromDom(CompilerParameters options, CodeCompileUnit compilationUnit)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			if (compilationUnit == null)
			{
				throw new ArgumentNullException("compilationUnit");
			}
			return this.CompileAssemblyFromDomBatch(options, new CodeCompileUnit[] { compilationUnit });
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002150 File Offset: 0x00000350
		public CompilerResults CompileAssemblyFromDomBatch(CompilerParameters options, CodeCompileUnit[] compilationUnits)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			if (compilationUnits == null)
			{
				throw new ArgumentNullException("compilationUnits");
			}
			CompilerResults compilerResults;
			try
			{
				IEnumerable<string> enumerable = compilationUnits.Select<CodeCompileUnit, string>(delegate(CodeCompileUnit c)
				{
					StringWriter stringWriter = new StringWriter();
					this._codeDomProvider.GenerateCodeFromCompileUnit(c, stringWriter, new CodeGeneratorOptions());
					return stringWriter.ToString();
				});
				compilerResults = this.FromSourceBatch(options, enumerable.ToArray<string>());
			}
			finally
			{
				options.TempFiles.Delete();
			}
			return compilerResults;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000021C0 File Offset: 0x000003C0
		public CompilerResults CompileAssemblyFromFile(CompilerParameters options, string fileName)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			if (fileName == null)
			{
				throw new ArgumentNullException("fileName");
			}
			return this.CompileAssemblyFromFileBatch(options, new string[] { fileName });
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000021FC File Offset: 0x000003FC
		public CompilerResults CompileAssemblyFromFileBatch(CompilerParameters options, string[] fileNames)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			if (fileNames == null)
			{
				throw new ArgumentNullException("fileNames");
			}
			CompilerResults compilerResults;
			try
			{
				foreach (string text in fileNames)
				{
					using (File.OpenRead(text))
					{
					}
				}
				compilerResults = this.FromFileBatch(options, fileNames);
			}
			finally
			{
				options.TempFiles.Delete();
			}
			return compilerResults;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002288 File Offset: 0x00000488
		public CompilerResults CompileAssemblyFromSource(CompilerParameters options, string source)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			return this.CompileAssemblyFromSourceBatch(options, new string[] { source });
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000022C4 File Offset: 0x000004C4
		public CompilerResults CompileAssemblyFromSourceBatch(CompilerParameters options, string[] sources)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			if (sources == null)
			{
				throw new ArgumentNullException("sources");
			}
			CompilerResults compilerResults;
			try
			{
				compilerResults = this.FromSourceBatch(options, sources);
			}
			finally
			{
				options.TempFiles.Delete();
			}
			return compilerResults;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000008 RID: 8
		protected abstract string FileExtension { get; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00002318 File Offset: 0x00000518
		protected virtual string CompilerName
		{
			get
			{
				if (this._compilerFullPath == null)
				{
					this._compilerFullPath = this._compilerSettings.CompilerFullPath;
					using (File.OpenRead(this._compilerFullPath))
					{
					}
				}
				return this._compilerFullPath;
			}
		}

		// Token: 0x0600000A RID: 10
		protected abstract void ProcessCompilerOutputLine(CompilerResults results, string line);

		// Token: 0x0600000B RID: 11
		protected abstract string CmdArgsFromParameters(CompilerParameters options);

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000C RID: 12
		protected abstract string FullPathsOption { get; }

		// Token: 0x0600000D RID: 13 RVA: 0x0000236C File Offset: 0x0000056C
		protected virtual void FixUpCompilerParameters(CompilerParameters options)
		{
			Compiler.FixTreatWarningsAsErrors(options);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002374 File Offset: 0x00000574
		private string GetCompilationArgumentString(CompilerParameters options)
		{
			this.FixUpCompilerParameters(options);
			return this.CmdArgsFromParameters(options);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002384 File Offset: 0x00000584
		private static void FixTreatWarningsAsErrors(CompilerParameters parameters)
		{
			parameters.TreatWarningsAsErrors = false;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002390 File Offset: 0x00000590
		private CompilerResults FromSourceBatch(CompilerParameters options, string[] sources)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			if (sources == null)
			{
				throw new ArgumentNullException("sources");
			}
			new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Demand();
			string[] array = new string[sources.Length];
			CompilerResults compilerResults = null;
			try
			{
				WindowsImpersonationContext windowsImpersonationContext = Compiler.RevertImpersonation();
				try
				{
					for (int i = 0; i < sources.Length; i++)
					{
						string text = options.TempFiles.AddExtension(i + this.FileExtension);
						FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.Write, FileShare.Read);
						try
						{
							using (StreamWriter streamWriter = new StreamWriter(fileStream, Encoding.UTF8))
							{
								streamWriter.Write(sources[i]);
								streamWriter.Flush();
							}
						}
						finally
						{
							fileStream.Close();
						}
						array[i] = text;
					}
					compilerResults = this.FromFileBatch(options, array);
				}
				finally
				{
					Compiler.ReImpersonate(windowsImpersonationContext);
				}
			}
			catch
			{
				throw;
			}
			return compilerResults;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002498 File Offset: 0x00000698
		private CompilerResults FromFileBatch(CompilerParameters options, string[] fileNames)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			if (fileNames == null)
			{
				throw new ArgumentNullException("fileNames");
			}
			new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Demand();
			string text = null;
			int num = 0;
			CompilerResults compilerResults = new CompilerResults(options.TempFiles);
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.ControlEvidence);
			securityPermission.Assert();
			try
			{
				compilerResults.Evidence = options.Evidence;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			bool flag = false;
			if (options.OutputAssembly == null || options.OutputAssembly.Length == 0)
			{
				string text2 = (options.GenerateExecutable ? "exe" : "dll");
				options.OutputAssembly = compilerResults.TempFiles.AddExtension(text2, !options.GenerateInMemory);
				new FileStream(options.OutputAssembly, FileMode.Create, FileAccess.ReadWrite).Close();
				flag = true;
			}
			string text3 = "pdb";
			if (options.CompilerOptions != null && -1 != CultureInfo.InvariantCulture.CompareInfo.IndexOf(options.CompilerOptions, "/debug:pdbonly", CompareOptions.IgnoreCase))
			{
				compilerResults.TempFiles.AddExtension(text3, true);
			}
			else
			{
				compilerResults.TempFiles.AddExtension(text3);
			}
			string text4 = this.GetCompilationArgumentString(options) + " " + Compiler.JoinStringArray(fileNames, " ");
			string responseFileCmdArgs = this.GetResponseFileCmdArgs(options, text4);
			string text5 = null;
			if (responseFileCmdArgs != null)
			{
				text5 = text4;
				text4 = responseFileCmdArgs;
			}
			if (this._compilerSettings.CompilerServerTimeToLive > 0)
			{
				text4 = string.Format("/shared /keepalive:\"{0}\" {1}", this._compilerSettings.CompilerServerTimeToLive, text4);
			}
			this.Compile(options, this.CompilerName, text4, ref text, ref num);
			compilerResults.NativeCompilerReturnValue = num;
			if (num != 0 || options.WarningLevel > 0)
			{
				string[] array = Compiler.ReadAllLines(text, Encoding.UTF8, FileShare.ReadWrite);
				bool flag2 = false;
				foreach (string text6 in array)
				{
					if (!flag2 && text5 != null && text6.Contains(text4))
					{
						flag2 = true;
						string text7 = string.Format("{0}>{1} {2}", Environment.CurrentDirectory, this.CompilerName, text5);
						compilerResults.Output.Add(text7);
					}
					else
					{
						compilerResults.Output.Add(text6);
					}
					this.ProcessCompilerOutputLine(compilerResults, text6);
				}
				if (num != 0 && flag)
				{
					File.Delete(options.OutputAssembly);
				}
			}
			if (num != 0 || compilerResults.Errors.HasErrors || !options.GenerateInMemory)
			{
				compilerResults.PathToAssembly = options.OutputAssembly;
				return compilerResults;
			}
			byte[] array3 = File.ReadAllBytes(options.OutputAssembly);
			byte[] array4 = null;
			try
			{
				string text8 = options.TempFiles.BasePath + "." + text3;
				if (File.Exists(text8))
				{
					array4 = File.ReadAllBytes(text8);
				}
			}
			catch
			{
				array4 = null;
			}
			SecurityPermission securityPermission2 = new SecurityPermission(SecurityPermissionFlag.ControlEvidence);
			securityPermission2.Assert();
			try
			{
				compilerResults.CompiledAssembly = Assembly.Load(array3, array4, options.Evidence);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return compilerResults;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x0000278C File Offset: 0x0000098C
		private static void ReImpersonate(WindowsImpersonationContext impersonation)
		{
			impersonation.Undo();
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002794 File Offset: 0x00000994
		[SecurityPermission(SecurityAction.Assert, ControlPrincipal = true, UnmanagedCode = true)]
		[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
		private static WindowsImpersonationContext RevertImpersonation()
		{
			return WindowsIdentity.Impersonate(new IntPtr(0));
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000027A4 File Offset: 0x000009A4
		private static string[] ReadAllLines(string file, Encoding encoding, FileShare share)
		{
			string[] array;
			using (FileStream fileStream = File.Open(file, FileMode.Open, FileAccess.Read, share))
			{
				List<string> list = new List<string>();
				using (StreamReader streamReader = new StreamReader(fileStream, encoding))
				{
					string text;
					while ((text = streamReader.ReadLine()) != null)
					{
						list.Add(text);
					}
				}
				array = list.ToArray();
			}
			return array;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0000281C File Offset: 0x00000A1C
		private void Compile(CompilerParameters options, string compilerFullPath, string arguments, ref string outputFile, ref int nativeReturnValue)
		{
			string text = null;
			string text2 = "\"" + compilerFullPath + "\" " + arguments;
			outputFile = options.TempFiles.AddExtension("out");
			nativeReturnValue = Executor.ExecWaitWithCapture(options.UserToken, text2, Environment.CurrentDirectory, options.TempFiles, ref outputFile, ref text);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002870 File Offset: 0x00000A70
		private string GetResponseFileCmdArgs(CompilerParameters options, string cmdArgs)
		{
			string text = options.TempFiles.AddExtension("cmdline");
			FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.Write, FileShare.Read);
			try
			{
				using (StreamWriter streamWriter = new StreamWriter(fileStream, Encoding.UTF8))
				{
					streamWriter.Write(cmdArgs);
					streamWriter.Flush();
				}
			}
			finally
			{
				fileStream.Close();
			}
			return string.Concat(new string[] { "/noconfig ", this.FullPathsOption, "@\"", text, "\"" });
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002914 File Offset: 0x00000B14
		private static string JoinStringArray(string[] sa, string separator)
		{
			if (sa == null || sa.Length == 0)
			{
				return string.Empty;
			}
			if (sa.Length == 1)
			{
				return "\"" + sa[0] + "\"";
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < sa.Length - 1; i++)
			{
				stringBuilder.Append("\"");
				stringBuilder.Append(sa[i]);
				stringBuilder.Append("\"");
				stringBuilder.Append(separator);
			}
			stringBuilder.Append("\"");
			stringBuilder.Append(sa[sa.Length - 1]);
			stringBuilder.Append("\"");
			return stringBuilder.ToString();
		}

		// Token: 0x04000001 RID: 1
		private readonly CodeDomProvider _codeDomProvider;

		// Token: 0x04000002 RID: 2
		private readonly ICompilerSettings _compilerSettings;

		// Token: 0x04000003 RID: 3
		private string _compilerFullPath;
	}
}
