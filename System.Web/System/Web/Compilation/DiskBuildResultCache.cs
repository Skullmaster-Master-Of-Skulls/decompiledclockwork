using System;
using System.IO;
using System.Threading;
using System.Web.Hosting;
using System.Web.UI;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x02000821 RID: 2081
	internal abstract class DiskBuildResultCache : BuildResultCache
	{
		// Token: 0x06006380 RID: 25472 RVA: 0x0015C824 File Offset: 0x0015AA24
		internal DiskBuildResultCache(string cacheDir)
		{
			this._cacheDir = cacheDir;
			if (DiskBuildResultCache.s_maxRecompilations < 0)
			{
				DiskBuildResultCache.s_maxRecompilations = CompilationUtil.GetRecompilationsBeforeAppRestarts();
			}
		}

		// Token: 0x06006381 RID: 25473 RVA: 0x0015C848 File Offset: 0x0015AA48
		protected void EnsureDiskCacheDirectoryCreated()
		{
			if (!FileUtil.DirectoryExists(this._cacheDir))
			{
				try
				{
					Directory.CreateDirectory(this._cacheDir);
				}
				catch (IOException ex)
				{
					throw new HttpException(SR.GetString("Failed_to_create_temp_dir", new object[] { HttpRuntime.GetSafePath(this._cacheDir) }), ex);
				}
			}
		}

		// Token: 0x06006382 RID: 25474 RVA: 0x0015C8A8 File Offset: 0x0015AAA8
		internal override BuildResult GetBuildResult(string cacheKey, VirtualPath virtualPath, long hashCode, bool ensureIsUpToDate)
		{
			string preservedDataFileName = this.GetPreservedDataFileName(cacheKey);
			PreservationFileReader preservationFileReader = new PreservationFileReader(this, this.PrecompilationMode);
			return preservationFileReader.ReadBuildResultFromFile(virtualPath, preservedDataFileName, hashCode, ensureIsUpToDate);
		}

		// Token: 0x06006383 RID: 25475 RVA: 0x0015C8DC File Offset: 0x0015AADC
		internal override void CacheBuildResult(string cacheKey, BuildResult result, long hashCode, DateTime utcStart)
		{
			if (!result.CacheToDisk)
			{
				return;
			}
			if (HostingEnvironment.ShutdownInitiated)
			{
				BuildResultCompiledAssemblyBase buildResultCompiledAssemblyBase = result as BuildResultCompiledAssemblyBase;
				if (buildResultCompiledAssemblyBase != null && buildResultCompiledAssemblyBase.ResultAssembly != null && !buildResultCompiledAssemblyBase.UsesExistingAssembly)
				{
					this.MarkAssemblyAndRelatedFilesForDeletion(buildResultCompiledAssemblyBase.ResultAssembly.GetName().Name);
				}
				return;
			}
			string preservedDataFileName = this.GetPreservedDataFileName(cacheKey);
			PreservationFileWriter preservationFileWriter = new PreservationFileWriter(this.PrecompilationMode);
			preservationFileWriter.SaveBuildResultToFile(preservedDataFileName, result, hashCode);
		}

		// Token: 0x06006384 RID: 25476 RVA: 0x0015C950 File Offset: 0x0015AB50
		private void MarkAssemblyAndRelatedFilesForDeletion(string assemblyName)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(this._cacheDir);
			string text = assemblyName.Substring("App_Web_".Length);
			FileInfo[] files = directoryInfo.GetFiles("*" + text + ".*");
			foreach (FileInfo fileInfo in files)
			{
				DiskBuildResultCache.CreateDotDeleteFile(fileInfo);
			}
		}

		// Token: 0x06006385 RID: 25477 RVA: 0x0015C9B2 File Offset: 0x0015ABB2
		private string GetPreservedDataFileName(string cacheKey)
		{
			cacheKey = Util.MakeValidFileName(cacheKey);
			cacheKey = Path.Combine(this._cacheDir, cacheKey);
			cacheKey = FileUtil.TruncatePathIfNeeded(cacheKey, 9);
			return cacheKey + ".compiled";
		}

		// Token: 0x17001C29 RID: 7209
		// (get) Token: 0x06006386 RID: 25478 RVA: 0x00007722 File Offset: 0x00005922
		protected virtual bool PrecompilationMode
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001C2A RID: 7210
		// (get) Token: 0x06006387 RID: 25479 RVA: 0x0015C9DF File Offset: 0x0015ABDF
		internal static bool InUseAssemblyWasDeleted
		{
			get
			{
				return DiskBuildResultCache.s_inUseAssemblyWasDeleted;
			}
		}

		// Token: 0x06006388 RID: 25480 RVA: 0x0015C9E6 File Offset: 0x0015ABE6
		internal static void ResetAssemblyDeleted()
		{
			DiskBuildResultCache.s_inUseAssemblyWasDeleted = false;
		}

		// Token: 0x06006389 RID: 25481 RVA: 0x0015C9F0 File Offset: 0x0015ABF0
		internal virtual void RemoveAssemblyAndRelatedFiles(string assemblyName)
		{
			if (!assemblyName.StartsWith("App_Web_", StringComparison.Ordinal))
			{
				return;
			}
			string text = assemblyName.Substring("App_Web_".Length);
			bool flag = false;
			try
			{
				CompilationLock.GetLock(ref flag);
				DirectoryInfo directoryInfo = new DirectoryInfo(this._cacheDir);
				FileInfo[] files = directoryInfo.GetFiles("*" + text + ".*");
				foreach (FileInfo fileInfo in files)
				{
					if (fileInfo.Extension == ".dll")
					{
						string assemblyCacheKey = BuildResultCache.GetAssemblyCacheKey(fileInfo.FullName);
						HttpRuntime.Cache.InternalCache.Remove(assemblyCacheKey);
						DiskBuildResultCache.RemoveAssembly(fileInfo);
						StandardDiskBuildResultCache.RemoveSatelliteAssemblies(assemblyName);
					}
					else if (fileInfo.Extension == ".delete")
					{
						DiskBuildResultCache.CheckAndRemoveDotDeleteFile(fileInfo);
					}
					else
					{
						DiskBuildResultCache.TryDeleteFile(fileInfo);
					}
				}
			}
			finally
			{
				if (flag)
				{
					CompilationLock.ReleaseLock();
				}
				DiskBuildResultCache.ShutDownAppDomainIfRequired();
			}
		}

		// Token: 0x0600638A RID: 25482 RVA: 0x0015CAF0 File Offset: 0x0015ACF0
		internal static void RemoveAssembly(FileInfo f)
		{
			if (HostingEnvironment.ShutdownInitiated)
			{
				DiskBuildResultCache.CreateDotDeleteFile(f);
				return;
			}
			if (DiskBuildResultCache.HasDotDeleteFile(f.FullName))
			{
				return;
			}
			if (DiskBuildResultCache.TryDeleteFile(f))
			{
				return;
			}
			if (++DiskBuildResultCache.s_recompilations == DiskBuildResultCache.s_maxRecompilations)
			{
				DiskBuildResultCache.s_shutdownStatus = 1;
			}
			DiskBuildResultCache.s_inUseAssemblyWasDeleted = true;
		}

		// Token: 0x0600638B RID: 25483 RVA: 0x0015CB42 File Offset: 0x0015AD42
		internal static void ShutDownAppDomainIfRequired()
		{
			if (DiskBuildResultCache.s_shutdownStatus == 1 && Interlocked.Exchange(ref DiskBuildResultCache.s_shutdownStatus, 2) == 1)
			{
				ThreadPool.QueueUserWorkItem(new WaitCallback(DiskBuildResultCache.ShutdownCallBack));
			}
		}

		// Token: 0x0600638C RID: 25484 RVA: 0x0015CB6C File Offset: 0x0015AD6C
		private static void ShutdownCallBack(object state)
		{
			HttpRuntime.ShutdownAppDomain(ApplicationShutdownReason.MaxRecompilationsReached, "Recompilation limit of " + DiskBuildResultCache.s_maxRecompilations.ToString() + " reached");
		}

		// Token: 0x0600638D RID: 25485 RVA: 0x0015CB8F File Offset: 0x0015AD8F
		internal static bool TryDeleteFile(string s)
		{
			return DiskBuildResultCache.TryDeleteFile(new FileInfo(s));
		}

		// Token: 0x0600638E RID: 25486 RVA: 0x0015CB9C File Offset: 0x0015AD9C
		internal static bool TryDeleteFile(FileInfo f)
		{
			if (f.Extension == ".delete")
			{
				return DiskBuildResultCache.CheckAndRemoveDotDeleteFile(f);
			}
			try
			{
				f.Delete();
				return true;
			}
			catch
			{
			}
			DiskBuildResultCache.CreateDotDeleteFile(f);
			return false;
		}

		// Token: 0x0600638F RID: 25487 RVA: 0x0015CBEC File Offset: 0x0015ADEC
		internal static bool CheckAndRemoveDotDeleteFile(FileInfo f)
		{
			if (f.Extension != ".delete")
			{
				return false;
			}
			string text = Path.GetDirectoryName(f.FullName) + Path.DirectorySeparatorChar.ToString() + Path.GetFileNameWithoutExtension(f.FullName);
			if (FileUtil.FileExists(text))
			{
				try
				{
					File.Delete(text);
				}
				catch
				{
					return false;
				}
			}
			try
			{
				f.Delete();
			}
			catch
			{
			}
			return true;
		}

		// Token: 0x06006390 RID: 25488 RVA: 0x0015CC78 File Offset: 0x0015AE78
		internal static bool HasDotDeleteFile(string s)
		{
			return File.Exists(s + ".delete");
		}

		// Token: 0x06006391 RID: 25489 RVA: 0x0015CC8C File Offset: 0x0015AE8C
		private static void CreateDotDeleteFile(FileInfo f)
		{
			if (f.Extension == ".delete")
			{
				return;
			}
			string text = f.FullName + ".delete";
			if (!File.Exists(text))
			{
				try
				{
					new StreamWriter(text).Close();
				}
				catch
				{
				}
			}
		}

		// Token: 0x04003388 RID: 13192
		protected const string preservationFileExtension = ".compiled";

		// Token: 0x04003389 RID: 13193
		protected string _cacheDir;

		// Token: 0x0400338A RID: 13194
		private static int s_recompilations;

		// Token: 0x0400338B RID: 13195
		private static int s_maxRecompilations = -1;

		// Token: 0x0400338C RID: 13196
		private static bool s_inUseAssemblyWasDeleted;

		// Token: 0x0400338D RID: 13197
		protected const string dotDelete = ".delete";

		// Token: 0x0400338E RID: 13198
		private static int s_shutdownStatus;

		// Token: 0x0400338F RID: 13199
		private const int SHUTDOWN_NEEDED = 1;

		// Token: 0x04003390 RID: 13200
		private const int SHUTDOWN_STARTED = 2;
	}
}
