using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Web.UI;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x02000822 RID: 2082
	internal class StandardDiskBuildResultCache : DiskBuildResultCache
	{
		// Token: 0x06006393 RID: 25491 RVA: 0x0015CCF0 File Offset: 0x0015AEF0
		internal StandardDiskBuildResultCache(string cacheDir)
			: base(cacheDir)
		{
			base.EnsureDiskCacheDirectoryCreated();
			this.FindSatelliteDirectories();
		}

		// Token: 0x06006394 RID: 25492 RVA: 0x0015CD05 File Offset: 0x0015AF05
		private string GetSpecialFilesCombinedHashFileName()
		{
			return BuildManager.WebHashFilePath;
		}

		// Token: 0x06006395 RID: 25493 RVA: 0x0015CD0C File Offset: 0x0015AF0C
		internal Tuple<long, long> GetPreservedSpecialFilesCombinedHash()
		{
			string specialFilesCombinedHashFileName = this.GetSpecialFilesCombinedHashFileName();
			return StandardDiskBuildResultCache.GetPreservedSpecialFilesCombinedHash(specialFilesCombinedHashFileName);
		}

		// Token: 0x06006396 RID: 25494 RVA: 0x0015CD28 File Offset: 0x0015AF28
		internal static Tuple<long, long> GetPreservedSpecialFilesCombinedHash(string fileName)
		{
			if (!FileUtil.FileExists(fileName))
			{
				return Tuple.Create<long, long>(0L, 0L);
			}
			try
			{
				string[] array = Util.StringFromFile(fileName).Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
				long num;
				long num2;
				if (array.Length == 2 && long.TryParse(array[0], NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out num) && long.TryParse(array[1], NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out num2))
				{
					return Tuple.Create<long, long>(num, num2);
				}
			}
			catch
			{
			}
			return Tuple.Create<long, long>(0L, 0L);
		}

		// Token: 0x06006397 RID: 25495 RVA: 0x0015CDBC File Offset: 0x0015AFBC
		internal void SavePreservedSpecialFilesCombinedHash(Tuple<long, long> hash)
		{
			string specialFilesCombinedHashFileName = this.GetSpecialFilesCombinedHashFileName();
			StandardDiskBuildResultCache.SavePreservedSpecialFilesCombinedHash(specialFilesCombinedHashFileName, hash);
		}

		// Token: 0x06006398 RID: 25496 RVA: 0x0015CDD8 File Offset: 0x0015AFD8
		internal static void SavePreservedSpecialFilesCombinedHash(string hashFilePath, Tuple<long, long> hash)
		{
			string directoryName = Path.GetDirectoryName(hashFilePath);
			if (!FileUtil.DirectoryExists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			using (StreamWriter streamWriter = new StreamWriter(hashFilePath, false, Encoding.UTF8))
			{
				streamWriter.Write(hash.Item1.ToString("x", CultureInfo.InvariantCulture));
				streamWriter.Write(';');
				streamWriter.Write(hash.Item2.ToString("x", CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x06006399 RID: 25497 RVA: 0x0015CE68 File Offset: 0x0015B068
		private void FindSatelliteDirectories()
		{
			string[] directories = Directory.GetDirectories(this._cacheDir);
			foreach (string text in directories)
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
				if (!(fileNameWithoutExtension == "assembly") && !(fileNameWithoutExtension == "hash") && Util.IsCultureName(fileNameWithoutExtension))
				{
					if (StandardDiskBuildResultCache._satelliteDirectories == null)
					{
						StandardDiskBuildResultCache._satelliteDirectories = new ArrayList();
					}
					StandardDiskBuildResultCache._satelliteDirectories.Add(Path.Combine(this._cacheDir, text));
				}
			}
		}

		// Token: 0x0600639A RID: 25498 RVA: 0x0015CEEC File Offset: 0x0015B0EC
		internal static void RemoveSatelliteAssemblies(string baseAssemblyName)
		{
			if (StandardDiskBuildResultCache._satelliteDirectories == null)
			{
				return;
			}
			string text = baseAssemblyName + ".resources";
			foreach (object obj in StandardDiskBuildResultCache._satelliteDirectories)
			{
				string text2 = (string)obj;
				string text3 = Path.Combine(text2, text);
				Util.DeleteFileIfExistsNoException(text3 + ".dll");
				Util.DeleteFileIfExistsNoException(text3 + ".pdb");
			}
		}

		// Token: 0x0600639B RID: 25499 RVA: 0x0015CF7C File Offset: 0x0015B17C
		internal void RemoveOldTempFiles()
		{
			this.RemoveCodegenResourceDir();
			string text = this._cacheDir + "\\";
			foreach (object obj in ((IEnumerable)FileEnumerator.Create(text)))
			{
				FileData fileData = (FileData)obj;
				if (!fileData.IsDirectory)
				{
					string extension = Path.GetExtension(fileData.Name);
					if (!(extension == ".dll") && !(extension == ".pdb") && !(extension == ".web") && !(extension == ".ccu") && !(extension == ".prof") && !(extension == ".compiled"))
					{
						if (extension != ".delete")
						{
							int num = fileData.Name.LastIndexOf('.');
							if (num > 0)
							{
								string text2 = fileData.Name.Substring(0, num);
								int num2 = text2.LastIndexOf('.');
								if (num2 > 0)
								{
									text2 = text2.Substring(0, num2);
								}
								if (FileUtil.FileExists(text + text2 + ".dll"))
								{
									continue;
								}
								if (FileUtil.FileExists(text + "App_Web_" + text2 + ".dll"))
								{
									continue;
								}
							}
							try
							{
								File.Delete(fileData.FullName);
							}
							catch
							{
							}
						}
						else
						{
							DiskBuildResultCache.CheckAndRemoveDotDeleteFile(new FileInfo(fileData.FullName));
						}
					}
				}
			}
		}

		// Token: 0x0600639C RID: 25500 RVA: 0x0015D12C File Offset: 0x0015B32C
		private void RemoveCodegenResourceDir()
		{
			string codegenResourceDir = BuildManager.CodegenResourceDir;
			if (Directory.Exists(codegenResourceDir))
			{
				try
				{
					Directory.Delete(codegenResourceDir, true);
				}
				catch
				{
				}
			}
		}

		// Token: 0x0600639D RID: 25501 RVA: 0x0015D164 File Offset: 0x0015B364
		internal void RemoveAllCodegenFiles()
		{
			this.RemoveCodegenResourceDir();
			foreach (object obj in ((IEnumerable)FileEnumerator.Create(this._cacheDir)))
			{
				FileData fileData = (FileData)obj;
				if (fileData.IsDirectory)
				{
					if (fileData.Name == "assembly" || fileData.Name == "hash" || StringUtil.StringStartsWith(fileData.Name, "Sources_"))
					{
						continue;
					}
					try
					{
						this.DeleteFilesInDirectory(fileData.FullName);
						continue;
					}
					catch
					{
						continue;
					}
				}
				DiskBuildResultCache.TryDeleteFile(fileData.FullName);
			}
			AppDomainSetup setupInformation = Thread.GetDomain().SetupInformation;
			UnsafeNativeMethods.DeleteShadowCache(setupInformation.CachePath, setupInformation.ApplicationName);
		}

		// Token: 0x0600639E RID: 25502 RVA: 0x0015D248 File Offset: 0x0015B448
		internal void DeleteFilesInDirectory(string path)
		{
			foreach (object obj in ((IEnumerable)FileEnumerator.Create(path)))
			{
				FileData fileData = (FileData)obj;
				if (fileData.IsDirectory)
				{
					Directory.Delete(fileData.FullName, true);
				}
				else
				{
					Util.RemoveOrRenameFile(fileData.FullName);
				}
			}
		}

		// Token: 0x04003391 RID: 13201
		private const string fusionCacheDirectoryName = "assembly";

		// Token: 0x04003392 RID: 13202
		private const string webHashDirectoryName = "hash";

		// Token: 0x04003393 RID: 13203
		private static ArrayList _satelliteDirectories;
	}
}
