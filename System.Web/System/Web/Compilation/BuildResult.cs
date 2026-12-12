using System;
using System.Collections;
using System.Globalization;
using System.Threading;
using System.Web.Caching;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x02000810 RID: 2064
	internal abstract class BuildResult
	{
		// Token: 0x060062E4 RID: 25316 RVA: 0x0015B118 File Offset: 0x00159318
		internal static BuildResult CreateBuildResultFromCode(BuildResultTypeCode code, VirtualPath virtualPath)
		{
			BuildResult buildResult;
			switch (code)
			{
			case BuildResultTypeCode.BuildResultCompiledAssembly:
				buildResult = new BuildResultCompiledAssembly();
				goto IL_0072;
			case BuildResultTypeCode.BuildResultCompiledType:
				buildResult = new BuildResultCompiledType();
				goto IL_0072;
			case BuildResultTypeCode.BuildResultCompiledTemplateType:
				buildResult = new BuildResultCompiledTemplateType();
				goto IL_0072;
			case BuildResultTypeCode.BuildResultCustomString:
				buildResult = new BuildResultCustomString();
				goto IL_0072;
			case BuildResultTypeCode.BuildResultMainCodeAssembly:
				buildResult = new BuildResultMainCodeAssembly();
				goto IL_0072;
			case BuildResultTypeCode.BuildResultCodeCompileUnit:
				buildResult = new BuildResultCodeCompileUnit();
				goto IL_0072;
			case BuildResultTypeCode.BuildResultCompiledGlobalAsaxType:
				buildResult = new BuildResultCompiledGlobalAsaxType();
				goto IL_0072;
			case BuildResultTypeCode.BuildResultResourceAssembly:
				buildResult = new BuildResultResourceAssembly();
				goto IL_0072;
			}
			return null;
			IL_0072:
			buildResult.VirtualPath = virtualPath;
			buildResult._nextUpToDateCheck = DateTime.MinValue;
			return buildResult;
		}

		// Token: 0x060062E5 RID: 25317 RVA: 0x0015B1AA File Offset: 0x001593AA
		internal virtual BuildResultTypeCode GetCode()
		{
			return BuildResultTypeCode.Invalid;
		}

		// Token: 0x17001BFE RID: 7166
		// (get) Token: 0x060062E6 RID: 25318 RVA: 0x0015B1AD File Offset: 0x001593AD
		// (set) Token: 0x060062E7 RID: 25319 RVA: 0x0015B1BA File Offset: 0x001593BA
		internal int Flags
		{
			get
			{
				return this._flags.IntegerValue;
			}
			set
			{
				this._flags.IntegerValue = value;
			}
		}

		// Token: 0x17001BFF RID: 7167
		// (get) Token: 0x060062E8 RID: 25320 RVA: 0x0015B1C8 File Offset: 0x001593C8
		// (set) Token: 0x060062E9 RID: 25321 RVA: 0x0015B1D0 File Offset: 0x001593D0
		internal VirtualPath VirtualPath
		{
			get
			{
				return this._virtualPath;
			}
			set
			{
				this._virtualPath = value;
			}
		}

		// Token: 0x17001C00 RID: 7168
		// (get) Token: 0x060062EA RID: 25322 RVA: 0x0015B1D9 File Offset: 0x001593D9
		// (set) Token: 0x060062EB RID: 25323 RVA: 0x0015B1EB File Offset: 0x001593EB
		internal bool UsesCacheDependency
		{
			get
			{
				return this._flags[65536];
			}
			set
			{
				this._flags[65536] = value;
			}
		}

		// Token: 0x17001C01 RID: 7169
		// (get) Token: 0x060062EC RID: 25324 RVA: 0x0015B1FE File Offset: 0x001593FE
		internal bool ShutdownAppDomainOnChange
		{
			get
			{
				return this._flags[1];
			}
		}

		// Token: 0x17001C02 RID: 7170
		// (get) Token: 0x060062ED RID: 25325 RVA: 0x0015B20C File Offset: 0x0015940C
		internal ICollection VirtualPathDependencies
		{
			get
			{
				return this._virtualPathDependencies;
			}
		}

		// Token: 0x17001C03 RID: 7171
		// (get) Token: 0x060062EE RID: 25326 RVA: 0x0015B214 File Offset: 0x00159414
		// (set) Token: 0x060062EF RID: 25327 RVA: 0x0015B222 File Offset: 0x00159422
		internal string VirtualPathDependenciesHash
		{
			get
			{
				this.EnsureVirtualPathDependenciesHashComputed();
				return this._virtualPathDependenciesHash;
			}
			set
			{
				this._virtualPathDependenciesHash = value;
			}
		}

		// Token: 0x17001C04 RID: 7172
		// (get) Token: 0x060062F0 RID: 25328 RVA: 0x0015B22B File Offset: 0x0015942B
		internal bool DependenciesHashComputed
		{
			get
			{
				return this._flags[1048576];
			}
		}

		// Token: 0x060062F1 RID: 25329 RVA: 0x0015B23D File Offset: 0x0015943D
		internal void EnsureVirtualPathDependenciesHashComputed()
		{
			if (!this.DependenciesHashComputed)
			{
				if (this._virtualPathDependencies != null)
				{
					this._virtualPathDependencies.Sort(InvariantComparer.Default);
				}
				this._virtualPathDependenciesHash = this.ComputeSourceDependenciesHashCode(null);
				this._flags[1048576] = true;
			}
		}

		// Token: 0x060062F2 RID: 25330 RVA: 0x0015B27D File Offset: 0x0015947D
		internal void SetVirtualPathDependencies(ArrayList sourceDependencies)
		{
			this._virtualPathDependencies = sourceDependencies;
		}

		// Token: 0x060062F3 RID: 25331 RVA: 0x0015B286 File Offset: 0x00159486
		internal void AddVirtualPathDependencies(ICollection sourceDependencies)
		{
			if (sourceDependencies == null)
			{
				return;
			}
			if (this._virtualPathDependencies == null)
			{
				this._virtualPathDependencies = new ArrayList(sourceDependencies);
				return;
			}
			this._virtualPathDependencies.AddRange(sourceDependencies);
		}

		// Token: 0x17001C05 RID: 7173
		// (get) Token: 0x060062F4 RID: 25332 RVA: 0x000097B7 File Offset: 0x000079B7
		internal virtual bool IsUnloadable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001C06 RID: 7174
		// (get) Token: 0x060062F5 RID: 25333 RVA: 0x000097B7 File Offset: 0x000079B7
		internal virtual bool CacheToDisk
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001C07 RID: 7175
		// (get) Token: 0x060062F6 RID: 25334 RVA: 0x0015B2AD File Offset: 0x001594AD
		// (set) Token: 0x060062F7 RID: 25335 RVA: 0x0015B2C2 File Offset: 0x001594C2
		internal bool CacheToMemory
		{
			get
			{
				return !this._flags[262144];
			}
			set
			{
				this._flags[262144] = !value;
			}
		}

		// Token: 0x17001C08 RID: 7176
		// (get) Token: 0x060062F8 RID: 25336 RVA: 0x0015B2D8 File Offset: 0x001594D8
		internal virtual DateTime MemoryCacheExpiration
		{
			get
			{
				return Cache.NoAbsoluteExpiration;
			}
		}

		// Token: 0x17001C09 RID: 7177
		// (get) Token: 0x060062F9 RID: 25337 RVA: 0x0015B2DF File Offset: 0x001594DF
		internal virtual TimeSpan MemoryCacheSlidingExpiration
		{
			get
			{
				return Cache.NoSlidingExpiration;
			}
		}

		// Token: 0x060062FA RID: 25338 RVA: 0x0015B2E8 File Offset: 0x001594E8
		protected void ReadPreservedFlags(PreservationFileReader pfr)
		{
			string attribute = pfr.GetAttribute("flags");
			if (attribute != null && attribute.Length != 0)
			{
				this.Flags = int.Parse(attribute, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x060062FB RID: 25339 RVA: 0x0015B322 File Offset: 0x00159522
		internal virtual void GetPreservedAttributes(PreservationFileReader pfr)
		{
			this.ReadPreservedFlags(pfr);
		}

		// Token: 0x060062FC RID: 25340 RVA: 0x0015B32C File Offset: 0x0015952C
		internal virtual void SetPreservedAttributes(PreservationFileWriter pfw)
		{
			if (this.Flags != 0)
			{
				pfw.SetAttribute("flags", this.Flags.ToString("x", CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x060062FD RID: 25341 RVA: 0x00006164 File Offset: 0x00004364
		internal virtual void RemoveOutOfDateResources(PreservationFileReader pfw)
		{
		}

		// Token: 0x060062FE RID: 25342 RVA: 0x0015B364 File Offset: 0x00159564
		internal long ComputeHashCode(long hashCode)
		{
			return this.ComputeHashCode(hashCode, 0L);
		}

		// Token: 0x060062FF RID: 25343 RVA: 0x0015B370 File Offset: 0x00159570
		internal long ComputeHashCode(long hashCode1, long hashCode2)
		{
			HashCodeCombiner hashCodeCombiner = new HashCodeCombiner();
			if (hashCode1 != 0L)
			{
				hashCodeCombiner.AddObject(hashCode1);
			}
			if (hashCode2 != 0L)
			{
				hashCodeCombiner.AddObject(hashCode2);
			}
			this.ComputeHashCode(hashCodeCombiner);
			return hashCodeCombiner.CombinedHash;
		}

		// Token: 0x06006300 RID: 25344 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void ComputeHashCode(HashCodeCombiner hashCodeCombiner)
		{
		}

		// Token: 0x06006301 RID: 25345 RVA: 0x0015B3A4 File Offset: 0x001595A4
		internal virtual string ComputeSourceDependenciesHashCode(VirtualPath virtualPath)
		{
			if (this.VirtualPathDependencies == null)
			{
				return string.Empty;
			}
			if (virtualPath == null)
			{
				virtualPath = this.VirtualPath;
			}
			return virtualPath.GetFileHash(this.VirtualPathDependencies);
		}

		// Token: 0x06006302 RID: 25346 RVA: 0x0015B3D4 File Offset: 0x001595D4
		internal bool IsUpToDate(VirtualPath virtualPath, bool ensureIsUpToDate)
		{
			if (!ensureIsUpToDate)
			{
				return true;
			}
			if (this._lock < 0)
			{
				return false;
			}
			DateTime now = DateTime.Now;
			if (now < this._nextUpToDateCheck && !BuildManagerHost.InClientBuildManager)
			{
				return true;
			}
			if (Interlocked.CompareExchange(ref this._lock, 1, 0) != 0)
			{
				return true;
			}
			string text;
			try
			{
				text = this.ComputeSourceDependenciesHashCode(virtualPath);
			}
			catch
			{
				Interlocked.Exchange(ref this._lock, 0);
				throw;
			}
			if (text == null || text != this._virtualPathDependenciesHash)
			{
				this._lock = -1;
				return false;
			}
			this._nextUpToDateCheck = now.AddSeconds(2.0);
			Interlocked.Exchange(ref this._lock, 0);
			return true;
		}

		// Token: 0x0400335F RID: 13151
		protected const int usesCacheDependency = 65536;

		// Token: 0x04003360 RID: 13152
		protected const int usesExistingAssembly = 131072;

		// Token: 0x04003361 RID: 13153
		private const int noMemoryCache = 262144;

		// Token: 0x04003362 RID: 13154
		protected const int hasAppOrSessionObjects = 524288;

		// Token: 0x04003363 RID: 13155
		protected const int dependenciesHashComputed = 1048576;

		// Token: 0x04003364 RID: 13156
		protected SimpleBitVector32 _flags;

		// Token: 0x04003365 RID: 13157
		private VirtualPath _virtualPath;

		// Token: 0x04003366 RID: 13158
		private ArrayList _virtualPathDependencies;

		// Token: 0x04003367 RID: 13159
		private string _virtualPathDependenciesHash;

		// Token: 0x04003368 RID: 13160
		private DateTime _nextUpToDateCheck = DateTime.Now.AddSeconds(2.0);

		// Token: 0x04003369 RID: 13161
		private int _lock;

		// Token: 0x0400336A RID: 13162
		private const int UpdateInterval = 2;
	}
}
