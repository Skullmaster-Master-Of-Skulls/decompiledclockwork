using System;
using System.CodeDom.Compiler;
using System.IO;
using System.Security.AccessControl;
using System.Threading;
using Microsoft.Win32;

namespace System.Configuration.Internal
{
	// Token: 0x020000C0 RID: 192
	internal class WriteFileContext
	{
		// Token: 0x060007A5 RID: 1957 RVA: 0x00020374 File Offset: 0x0001E574
		internal WriteFileContext(string filename, string templateFilename)
		{
			string directoryOrRootName = UrlPath.GetDirectoryOrRootName(filename);
			this._templateFilename = templateFilename;
			this._tempFiles = new TempFileCollection(directoryOrRootName);
			try
			{
				this._tempNewFilename = this._tempFiles.AddExtension("newcfg");
			}
			catch
			{
				((IDisposable)this._tempFiles).Dispose();
				this._tempFiles = null;
				throw;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x060007A7 RID: 1959 RVA: 0x000203EA File Offset: 0x0001E5EA
		internal string TempNewFilename
		{
			get
			{
				return this._tempNewFilename;
			}
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x000203F4 File Offset: 0x0001E5F4
		internal void Complete(string filename, bool success)
		{
			try
			{
				if (success)
				{
					if (File.Exists(filename))
					{
						this.ValidateWriteAccess(filename);
						this.DuplicateFileAttributes(filename, this._tempNewFilename);
					}
					else if (this._templateFilename != null)
					{
						this.DuplicateTemplateAttributes(this._templateFilename, this._tempNewFilename);
					}
					this.ReplaceFile(this._tempNewFilename, filename);
					this._tempFiles.KeepFiles = true;
				}
			}
			finally
			{
				((IDisposable)this._tempFiles).Dispose();
				this._tempFiles = null;
			}
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x0002047C File Offset: 0x0001E67C
		private void DuplicateFileAttributes(string source, string destination)
		{
			FileAttributes attributes = File.GetAttributes(source);
			File.SetAttributes(destination, attributes);
			DateTime creationTimeUtc = File.GetCreationTimeUtc(source);
			File.SetCreationTimeUtc(destination, creationTimeUtc);
			this.DuplicateTemplateAttributes(source, destination);
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x000204B0 File Offset: 0x0001E6B0
		private void DuplicateTemplateAttributes(string source, string destination)
		{
			if (this.IsWinNT)
			{
				FileSecurity accessControl = File.GetAccessControl(source, AccessControlSections.Access);
				accessControl.SetAccessRuleProtection(accessControl.AreAccessRulesProtected, true);
				File.SetAccessControl(destination, accessControl);
				return;
			}
			FileAttributes attributes = File.GetAttributes(source);
			File.SetAttributes(destination, attributes);
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x000204F0 File Offset: 0x0001E6F0
		private void ValidateWriteAccess(string filename)
		{
			FileStream fileStream = null;
			try
			{
				fileStream = new FileStream(filename, FileMode.Open, FileAccess.Write, FileShare.ReadWrite);
			}
			catch (UnauthorizedAccessException)
			{
				throw;
			}
			catch (IOException)
			{
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
				if (fileStream != null)
				{
					fileStream.Close();
				}
			}
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x00020554 File Offset: 0x0001E754
		private void ReplaceFile(string Source, string Target)
		{
			int num = 0;
			bool flag = this.AttemptMove(Source, Target);
			while (!flag && num < 10000 && File.Exists(Target) && !this.FileIsWriteLocked(Target))
			{
				Thread.Sleep(100);
				num += 100;
				flag = this.AttemptMove(Source, Target);
			}
			if (!flag)
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_write_failed", new object[] { Target }));
			}
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x000205C0 File Offset: 0x0001E7C0
		private bool AttemptMove(string Source, string Target)
		{
			bool flag = false;
			if (this.IsWinNT)
			{
				flag = UnsafeNativeMethods.MoveFileEx(Source, Target, 1);
			}
			else
			{
				try
				{
					File.Copy(Source, Target, true);
					flag = true;
				}
				catch
				{
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x00020608 File Offset: 0x0001E808
		private bool FileIsWriteLocked(string FileName)
		{
			Stream stream = null;
			bool flag = true;
			if (!FileUtil.FileExists(FileName, true))
			{
				return false;
			}
			try
			{
				FileShare fileShare = FileShare.Read;
				if (this.IsWinNT)
				{
					fileShare |= FileShare.Delete;
				}
				stream = new FileStream(FileName, FileMode.Open, FileAccess.Read, fileShare);
				flag = false;
			}
			finally
			{
				if (stream != null)
				{
					stream.Close();
					stream = null;
				}
			}
			return flag;
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x060007AF RID: 1967 RVA: 0x00020660 File Offset: 0x0001E860
		private bool IsWinNT
		{
			get
			{
				if (!WriteFileContext._osPlatformDetermined)
				{
					WriteFileContext._osPlatform = Environment.OSVersion.Platform;
					WriteFileContext._osPlatformDetermined = true;
				}
				return WriteFileContext._osPlatform == PlatformID.Win32NT;
			}
		}

		// Token: 0x0400045C RID: 1116
		private const int SAVING_TIMEOUT = 10000;

		// Token: 0x0400045D RID: 1117
		private const int SAVING_RETRY_INTERVAL = 100;

		// Token: 0x0400045E RID: 1118
		private static volatile bool _osPlatformDetermined = false;

		// Token: 0x0400045F RID: 1119
		private static volatile PlatformID _osPlatform;

		// Token: 0x04000460 RID: 1120
		private TempFileCollection _tempFiles;

		// Token: 0x04000461 RID: 1121
		private string _tempNewFilename;

		// Token: 0x04000462 RID: 1122
		private string _templateFilename;
	}
}
