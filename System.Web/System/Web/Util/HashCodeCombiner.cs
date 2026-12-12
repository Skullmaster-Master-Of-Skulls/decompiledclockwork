using System;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.Security.Cryptography;
using System.Web.UI;

namespace System.Web.Util
{
	// Token: 0x02000202 RID: 514
	internal class HashCodeCombiner
	{
		// Token: 0x06001934 RID: 6452 RVA: 0x0004E21E File Offset: 0x0004C41E
		internal HashCodeCombiner()
		{
			this._combinedHash = 5381L;
		}

		// Token: 0x06001935 RID: 6453 RVA: 0x0004E232 File Offset: 0x0004C432
		internal HashCodeCombiner(long initialCombinedHash)
		{
			this._combinedHash = initialCombinedHash;
		}

		// Token: 0x06001936 RID: 6454 RVA: 0x0004E241 File Offset: 0x0004C441
		internal static int CombineHashCodes(int h1, int h2)
		{
			return ((h1 << 5) + h1) ^ h2;
		}

		// Token: 0x06001937 RID: 6455 RVA: 0x0004E24A File Offset: 0x0004C44A
		internal static int CombineHashCodes(int h1, int h2, int h3)
		{
			return HashCodeCombiner.CombineHashCodes(HashCodeCombiner.CombineHashCodes(h1, h2), h3);
		}

		// Token: 0x06001938 RID: 6456 RVA: 0x0004E259 File Offset: 0x0004C459
		internal static int CombineHashCodes(int h1, int h2, int h3, int h4)
		{
			return HashCodeCombiner.CombineHashCodes(HashCodeCombiner.CombineHashCodes(h1, h2), HashCodeCombiner.CombineHashCodes(h3, h4));
		}

		// Token: 0x06001939 RID: 6457 RVA: 0x0004E26E File Offset: 0x0004C46E
		internal static int CombineHashCodes(int h1, int h2, int h3, int h4, int h5)
		{
			return HashCodeCombiner.CombineHashCodes(HashCodeCombiner.CombineHashCodes(h1, h2, h3, h4), h5);
		}

		// Token: 0x0600193A RID: 6458 RVA: 0x0004E280 File Offset: 0x0004C480
		internal static string GetDirectoryHash(VirtualPath virtualDir)
		{
			HashCodeCombiner hashCodeCombiner = new HashCodeCombiner();
			hashCodeCombiner.AddDirectory(virtualDir.MapPathInternal());
			return hashCodeCombiner.CombinedHashString;
		}

		// Token: 0x0600193B RID: 6459 RVA: 0x0004E2A8 File Offset: 0x0004C4A8
		internal void AddArray(string[] a)
		{
			if (a != null)
			{
				int num = a.Length;
				for (int i = 0; i < num; i++)
				{
					this.AddObject(a[i]);
				}
			}
		}

		// Token: 0x0600193C RID: 6460 RVA: 0x0004E2D1 File Offset: 0x0004C4D1
		internal void AddInt(int n)
		{
			this._combinedHash = ((this._combinedHash << 5) + this._combinedHash) ^ (long)n;
		}

		// Token: 0x0600193D RID: 6461 RVA: 0x0004E2EB File Offset: 0x0004C4EB
		internal void AddObject(int n)
		{
			this.AddInt(n);
		}

		// Token: 0x0600193E RID: 6462 RVA: 0x0004E2F4 File Offset: 0x0004C4F4
		internal void AddObject(byte b)
		{
			this.AddInt(b.GetHashCode());
		}

		// Token: 0x0600193F RID: 6463 RVA: 0x0004E303 File Offset: 0x0004C503
		internal void AddObject(long l)
		{
			this.AddInt(l.GetHashCode());
		}

		// Token: 0x06001940 RID: 6464 RVA: 0x0004E312 File Offset: 0x0004C512
		internal void AddObject(bool b)
		{
			this.AddInt(b.GetHashCode());
		}

		// Token: 0x06001941 RID: 6465 RVA: 0x0004E321 File Offset: 0x0004C521
		internal void AddObject(string s)
		{
			if (s != null)
			{
				this.AddInt(StringUtil.GetStringHashCode(s));
			}
		}

		// Token: 0x06001942 RID: 6466 RVA: 0x0004E332 File Offset: 0x0004C532
		internal void AddObject(Type t)
		{
			if (t != null)
			{
				this.AddObject(Util.GetAssemblyQualifiedTypeName(t));
			}
		}

		// Token: 0x06001943 RID: 6467 RVA: 0x0004E349 File Offset: 0x0004C549
		internal void AddObject(object o)
		{
			if (o != null)
			{
				this.AddInt(o.GetHashCode());
			}
		}

		// Token: 0x06001944 RID: 6468 RVA: 0x0004E35A File Offset: 0x0004C55A
		internal void AddCaseInsensitiveString(string s)
		{
			if (s != null)
			{
				this.AddInt(StringUtil.GetNonRandomizedHashCode(s, true));
			}
		}

		// Token: 0x06001945 RID: 6469 RVA: 0x0004E36C File Offset: 0x0004C56C
		internal void AddDateTime(DateTime dt)
		{
			this.AddInt(dt.GetHashCode());
		}

		// Token: 0x06001946 RID: 6470 RVA: 0x0004E303 File Offset: 0x0004C503
		private void AddFileSize(long fileSize)
		{
			this.AddInt(fileSize.GetHashCode());
		}

		// Token: 0x06001947 RID: 6471 RVA: 0x0004E37C File Offset: 0x0004C57C
		private void AddFileVersionInfo(FileVersionInfo fileVersionInfo)
		{
			this.AddInt(fileVersionInfo.FileMajorPart.GetHashCode());
			this.AddInt(fileVersionInfo.FileMinorPart.GetHashCode());
			this.AddInt(fileVersionInfo.FileBuildPart.GetHashCode());
			this.AddInt(fileVersionInfo.FilePrivatePart.GetHashCode());
		}

		// Token: 0x06001948 RID: 6472 RVA: 0x0004E3D9 File Offset: 0x0004C5D9
		private void AddFileContentHashKey(string fileContentHashKey)
		{
			this.AddInt(StringUtil.GetNonRandomizedHashCode(fileContentHashKey, false));
		}

		// Token: 0x06001949 RID: 6473 RVA: 0x0004E3E8 File Offset: 0x0004C5E8
		internal void AddFileContentHash(string fileName)
		{
			byte[] array = File.ReadAllBytes(fileName);
			byte[] array2 = CryptoUtil.ComputeSHA256Hash(array);
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < array2.Length; i++)
			{
				stringBuilder.Append(array2[i].ToString("X2", CultureInfo.InvariantCulture));
			}
			this.AddFileContentHashKey(stringBuilder.ToString());
		}

		// Token: 0x0600194A RID: 6474 RVA: 0x0004E440 File Offset: 0x0004C640
		internal void AddFile(string fileName)
		{
			if (FileUtil.FileExists(fileName))
			{
				this.AddExistingFile(fileName);
				return;
			}
			if (FileUtil.DirectoryExists(fileName))
			{
				this.AddDirectory(fileName);
				return;
			}
		}

		// Token: 0x0600194B RID: 6475 RVA: 0x0004E464 File Offset: 0x0004C664
		private void AddExistingFile(string fileName)
		{
			this.AddInt(StringUtil.GetStringHashCode(fileName));
			FileInfo fileInfo = new FileInfo(fileName);
			if (!AppSettings.PortableCompilationOutput)
			{
				this.AddDateTime(fileInfo.CreationTimeUtc);
			}
			this.AddDateTime(fileInfo.LastWriteTimeUtc);
			this.AddFileSize(fileInfo.Length);
		}

		// Token: 0x0600194C RID: 6476 RVA: 0x0004E4B0 File Offset: 0x0004C6B0
		internal void AddExistingFileVersion(string fileName)
		{
			this.AddInt(StringUtil.GetStringHashCode(fileName));
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(fileName);
			this.AddFileVersionInfo(versionInfo);
		}

		// Token: 0x0600194D RID: 6477 RVA: 0x0004E4D8 File Offset: 0x0004C6D8
		internal void AddDirectory(string directoryName)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(directoryName);
			if (!directoryInfo.Exists)
			{
				return;
			}
			this.AddObject(directoryName);
			foreach (object obj in ((IEnumerable)FileEnumerator.Create(directoryName)))
			{
				FileData fileData = (FileData)obj;
				if (fileData.IsDirectory)
				{
					this.AddDirectory(fileData.FullName);
				}
				else
				{
					this.AddExistingFile(fileData.FullName);
				}
			}
			if (!AppSettings.PortableCompilationOutput)
			{
				this.AddDateTime(directoryInfo.CreationTimeUtc);
				this.AddDateTime(directoryInfo.LastWriteTimeUtc);
			}
		}

		// Token: 0x0600194E RID: 6478 RVA: 0x0004E584 File Offset: 0x0004C784
		internal void AddResourcesDirectory(string directoryName)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(directoryName);
			if (!directoryInfo.Exists)
			{
				return;
			}
			this.AddObject(directoryName);
			foreach (object obj in ((IEnumerable)FileEnumerator.Create(directoryName)))
			{
				FileData fileData = (FileData)obj;
				if (fileData.IsDirectory)
				{
					this.AddResourcesDirectory(fileData.FullName);
				}
				else
				{
					string fullName = fileData.FullName;
					if (Util.GetCultureName(fullName) == null)
					{
						this.AddExistingFile(fullName);
					}
				}
			}
			if (!AppSettings.PortableCompilationOutput)
			{
				this.AddDateTime(directoryInfo.CreationTimeUtc);
			}
		}

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x0600194F RID: 6479 RVA: 0x0004E630 File Offset: 0x0004C830
		internal long CombinedHash
		{
			get
			{
				return this._combinedHash;
			}
		}

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x06001950 RID: 6480 RVA: 0x0004E638 File Offset: 0x0004C838
		internal int CombinedHash32
		{
			get
			{
				return this._combinedHash.GetHashCode();
			}
		}

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x06001951 RID: 6481 RVA: 0x0004E645 File Offset: 0x0004C845
		internal string CombinedHashString
		{
			get
			{
				return this._combinedHash.ToString("x", CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x040017B6 RID: 6070
		private long _combinedHash;
	}
}
