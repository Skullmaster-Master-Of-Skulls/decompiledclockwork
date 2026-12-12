using System;
using System.Collections;
using System.Web.Configuration;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x020007D3 RID: 2003
	internal class MapPathBasedVirtualPathEnumerator : MarshalByRefObject, IEnumerator, IDisposable
	{
		// Token: 0x06006012 RID: 24594 RVA: 0x0014BC40 File Offset: 0x00149E40
		internal MapPathBasedVirtualPathEnumerator(VirtualPath virtualPath, RequestedEntryType requestedEntryType)
		{
			if (virtualPath.IsRelative)
			{
				throw new ArgumentException(SR.GetString("Invalid_app_VirtualPath"), "virtualPath");
			}
			this._virtualPath = virtualPath;
			this._requestedEntryType = requestedEntryType;
			string text;
			if (!ServerConfig.UseServerConfig)
			{
				text = this._virtualPath.MapPathInternal();
			}
			else
			{
				IServerConfig instance = ServerConfig.GetInstance();
				this._serverConfig2 = instance as IServerConfig2;
				text = instance.MapPath(null, this._virtualPath);
				if (this._requestedEntryType != RequestedEntryType.Files)
				{
					if (this._serverConfig2 == null)
					{
						string[] virtualSubdirs = instance.GetVirtualSubdirs(this._virtualPath, false);
						if (virtualSubdirs != null)
						{
							this._exclude = new Hashtable(StringComparer.OrdinalIgnoreCase);
							foreach (string text2 in virtualSubdirs)
							{
								this._exclude[text2] = text2;
							}
						}
					}
					string[] virtualSubdirs2 = instance.GetVirtualSubdirs(this._virtualPath, true);
					if (virtualSubdirs2 != null)
					{
						this._virtualPaths = new Hashtable(StringComparer.OrdinalIgnoreCase);
						foreach (string text3 in virtualSubdirs2)
						{
							VirtualPath virtualPath2 = this._virtualPath.SimpleCombineWithDir(text3);
							string text4 = instance.MapPath(null, virtualPath2);
							if (FileUtil.DirectoryExists(text4))
							{
								this._virtualPaths[text3] = new MapPathBasedVirtualDirectory(virtualPath2.VirtualPathString);
							}
						}
						this._virtualEnumerator = this._virtualPaths.Values.GetEnumerator();
					}
				}
			}
			this._fileEnumerator = FileEnumerator.Create(text);
			this._useFileEnumerator = false;
		}

		// Token: 0x06006013 RID: 24595 RVA: 0x0000298D File Offset: 0x00000B8D
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x06006014 RID: 24596 RVA: 0x0014BDB9 File Offset: 0x00149FB9
		void IDisposable.Dispose()
		{
			if (this._fileEnumerator != null)
			{
				((IDisposable)this._fileEnumerator).Dispose();
				this._fileEnumerator = null;
			}
		}

		// Token: 0x06006015 RID: 24597 RVA: 0x0014BDDC File Offset: 0x00149FDC
		bool IEnumerator.MoveNext()
		{
			bool flag = false;
			if (this._virtualEnumerator != null)
			{
				flag = this._virtualEnumerator.MoveNext();
			}
			if (!flag)
			{
				this._useFileEnumerator = true;
				for (;;)
				{
					flag = this._fileEnumerator.MoveNext();
					if (!flag)
					{
						break;
					}
					FileData fileData = (FileData)this._fileEnumerator.Current;
					if (!fileData.IsHidden)
					{
						if (fileData.IsDirectory)
						{
							if (this._requestedEntryType != RequestedEntryType.Files)
							{
								string name = fileData.Name;
								if ((this._virtualPaths == null || !this._virtualPaths.Contains(name)) && (this._exclude == null || !this._exclude.Contains(name)))
								{
									if (this._serverConfig2 == null || this._serverConfig2.IsWithinApp(UrlPath.SimpleCombine(this._virtualPath.VirtualPathString, name)))
									{
										break;
									}
								}
							}
						}
						else if (this._requestedEntryType != RequestedEntryType.Directories)
						{
							break;
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x17001B7D RID: 7037
		// (get) Token: 0x06006016 RID: 24598 RVA: 0x0014BEB4 File Offset: 0x0014A0B4
		internal VirtualFileBase Current
		{
			get
			{
				if (!this._useFileEnumerator)
				{
					return (VirtualFileBase)this._virtualEnumerator.Current;
				}
				FileData fileData = (FileData)this._fileEnumerator.Current;
				VirtualPath virtualPath;
				if (fileData.IsDirectory)
				{
					virtualPath = this._virtualPath.SimpleCombineWithDir(fileData.Name);
					return new MapPathBasedVirtualDirectory(virtualPath.VirtualPathString);
				}
				virtualPath = this._virtualPath.SimpleCombine(fileData.Name);
				FindFileData findFileData = fileData.GetFindFileData();
				return new MapPathBasedVirtualFile(virtualPath.VirtualPathString, fileData.FullName, findFileData);
			}
		}

		// Token: 0x17001B7E RID: 7038
		// (get) Token: 0x06006017 RID: 24599 RVA: 0x0014BF3C File Offset: 0x0014A13C
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x06006018 RID: 24600 RVA: 0x0004D8B4 File Offset: 0x0004BAB4
		void IEnumerator.Reset()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0400323A RID: 12858
		private VirtualPath _virtualPath;

		// Token: 0x0400323B RID: 12859
		private Hashtable _exclude;

		// Token: 0x0400323C RID: 12860
		private Hashtable _virtualPaths;

		// Token: 0x0400323D RID: 12861
		private IEnumerator _fileEnumerator;

		// Token: 0x0400323E RID: 12862
		private IEnumerator _virtualEnumerator;

		// Token: 0x0400323F RID: 12863
		private bool _useFileEnumerator;

		// Token: 0x04003240 RID: 12864
		private RequestedEntryType _requestedEntryType;

		// Token: 0x04003241 RID: 12865
		private IServerConfig2 _serverConfig2;
	}
}
