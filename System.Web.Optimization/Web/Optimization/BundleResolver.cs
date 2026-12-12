using System;
using System.Collections.Generic;

namespace System.Web.Optimization
{
	/// <summary>Represents a class that determine if a script reference is a bundle, and what it contains to prevent duplicate script references.</summary>
	// Token: 0x02000011 RID: 17
	public class BundleResolver : IBundleResolver
	{
		/// <summary>Gets or sets the ScriptManager that reflects against <see cref="P:System.Web.Optimization.BundleResolver.Current" />.</summary>
		/// <returns>The ScriptManager that reflects against <see cref="P:System.Web.Optimization.BundleResolver.Current" />.</returns>
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00003B45 File Offset: 0x00001D45
		// (set) Token: 0x0600009D RID: 157 RVA: 0x00003B55 File Offset: 0x00001D55
		public static IBundleResolver Current
		{
			get
			{
				return BundleResolver._current ?? BundleResolver._default;
			}
			set
			{
				BundleResolver._current = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00003B5D File Offset: 0x00001D5D
		// (set) Token: 0x0600009F RID: 159 RVA: 0x00003B65 File Offset: 0x00001D65
		private BundleCollection Bundles { get; set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00003B6E File Offset: 0x00001D6E
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x00003B84 File Offset: 0x00001D84
		internal HttpContextBase Context
		{
			get
			{
				return this._context ?? new HttpContextWrapper(HttpContext.Current);
			}
			set
			{
				this._context = value;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Optimization.BundleResolver" /> class.</summary>
		// Token: 0x060000A2 RID: 162 RVA: 0x00003B8D File Offset: 0x00001D8D
		public BundleResolver()
			: this(BundleTable.Bundles)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Optimization.BundleResolver" /> class with the specified bundle.</summary>
		/// <param name="bundles">The bundles of objects.</param>
		// Token: 0x060000A3 RID: 163 RVA: 0x00003B9A File Offset: 0x00001D9A
		public BundleResolver(BundleCollection bundles)
			: this(bundles, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Optimization.BundleResolver" /> class with the specified bundle and context.</summary>
		/// <param name="bundles">The bundles of object.</param>
		/// <param name="context">The HttpContextBase.</param>
		// Token: 0x060000A4 RID: 164 RVA: 0x00003BA4 File Offset: 0x00001DA4
		public BundleResolver(BundleCollection bundles, HttpContextBase context)
		{
			this.Bundles = bundles;
			this.Context = context;
		}

		/// <summary>Determines if the virtualPath is to a bundle.</summary>
		/// <returns>The virtualPath.</returns>
		/// <param name="virtualPath">The virtual file path.</param>
		// Token: 0x060000A5 RID: 165 RVA: 0x00003BBA File Offset: 0x00001DBA
		public bool IsBundleVirtualPath(string virtualPath)
		{
			return ExceptionUtil.ValidateVirtualPath(virtualPath, "virtualPath") == null && this.Bundles.GetBundleFor(virtualPath) != null;
		}

		/// <summary>Returns an enumeration of actual file paths to the contents of the bundle.</summary>
		/// <returns>The actual file paths to the contents of the bundle.</returns>
		/// <param name="virtualPath">The virtual file path.</param>
		// Token: 0x060000A6 RID: 166 RVA: 0x00003BE0 File Offset: 0x00001DE0
		public IEnumerable<string> GetBundleContents(string virtualPath)
		{
			if (ExceptionUtil.ValidateVirtualPath(virtualPath, "virtualPath") != null)
			{
				return null;
			}
			Bundle bundleFor = this.Bundles.GetBundleFor(virtualPath);
			if (bundleFor == null)
			{
				return null;
			}
			List<string> list = new List<string>();
			BundleContext bundleContext = new BundleContext(this.Context, this.Bundles, virtualPath);
			BundleResponse bundleResponse = bundleFor.GetBundleResponse(bundleContext);
			foreach (BundleFile bundleFile in bundleResponse.Files)
			{
				list.Add(bundleFile.IncludedVirtualPath);
			}
			return list;
		}

		/// <summary>Gets the versioned url for the bundle or returns the virtualPath unchanged if it does not point to a bundle.</summary>
		/// <returns>The versioned url for the bundle.</returns>
		/// <param name="virtualPath">The virtual file path.</param>
		// Token: 0x060000A7 RID: 167 RVA: 0x00003C7C File Offset: 0x00001E7C
		public string GetBundleUrl(string virtualPath)
		{
			if (ExceptionUtil.ValidateVirtualPath(virtualPath, "virtualPath") != null)
			{
				return null;
			}
			return this.Bundles.ResolveBundleUrl(virtualPath);
		}

		// Token: 0x04000030 RID: 48
		private static BundleResolver _default = new BundleResolver();

		// Token: 0x04000031 RID: 49
		private static IBundleResolver _current;

		// Token: 0x04000032 RID: 50
		private HttpContextBase _context;
	}
}
