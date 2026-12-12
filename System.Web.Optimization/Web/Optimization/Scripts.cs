using System;

namespace System.Web.Optimization
{
	/// <summary>Represents a type that allows queuing and rendering script elements.</summary>
	// Token: 0x0200002B RID: 43
	public static class Scripts
	{
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600014E RID: 334 RVA: 0x00005372 File Offset: 0x00003572
		// (set) Token: 0x0600014F RID: 335 RVA: 0x00005387 File Offset: 0x00003587
		internal static HttpContextBase Context
		{
			get
			{
				return Scripts._context ?? new HttpContextWrapper(HttpContext.Current);
			}
			set
			{
				Scripts._context = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000150 RID: 336 RVA: 0x0000538F File Offset: 0x0000358F
		private static AssetManager Manager
		{
			get
			{
				return AssetManager.GetInstance(Scripts.Context);
			}
		}

		/// <summary>Gets or sets the default format string for defining how script tags are rendered.</summary>
		/// <returns>The default format string for defining how script tags are rendered.</returns>
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000151 RID: 337 RVA: 0x0000539B File Offset: 0x0000359B
		// (set) Token: 0x06000152 RID: 338 RVA: 0x000053A2 File Offset: 0x000035A2
		public static string DefaultTagFormat
		{
			get
			{
				return Scripts._defaultTagFormat;
			}
			set
			{
				Scripts._defaultTagFormat = value;
			}
		}

		/// <summary>Renders script tags for the following paths.</summary>
		/// <returns>The HTML string containing the script tag or tags for the bundle.</returns>
		/// <param name="paths">Set of virtual paths for which to generate script tags.</param>
		// Token: 0x06000153 RID: 339 RVA: 0x000053AA File Offset: 0x000035AA
		public static IHtmlString Render(params string[] paths)
		{
			return Scripts.RenderFormat(Scripts.DefaultTagFormat, paths);
		}

		/// <summary>Renders script tags for a set of paths based on a format string.</summary>
		/// <returns>The HTML string containing the script tag or tags for the bundle.</returns>
		/// <param name="tagFormat">The format string for defining the rendered script tags.</param>
		/// <param name="paths">Set of virtual paths for which to generate script tags.</param>
		// Token: 0x06000154 RID: 340 RVA: 0x000053B8 File Offset: 0x000035B8
		public static IHtmlString RenderFormat(string tagFormat, params string[] paths)
		{
			if (string.IsNullOrEmpty(tagFormat))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("tagFormat");
			}
			if (paths == null)
			{
				throw new ArgumentNullException("paths");
			}
			foreach (string text in paths)
			{
				if (string.IsNullOrEmpty(text))
				{
					throw ExceptionUtil.ParameterNullOrEmpty("paths");
				}
			}
			return Scripts.Manager.RenderExplicit(tagFormat, paths);
		}

		/// <summary>Returns a fingerprinted URL if the <paramref name="virtualPath" /> is to a bundle, otherwise returns the resolve URL.</summary>
		/// <returns>A <see cref="T:System.Web.IHtmlString" /> that represents the URL.</returns>
		/// <param name="virtualPath">The virtual path.</param>
		// Token: 0x06000155 RID: 341 RVA: 0x00005419 File Offset: 0x00003619
		public static IHtmlString Url(string virtualPath)
		{
			return Scripts.Manager.ResolveUrl(virtualPath);
		}

		// Token: 0x04000075 RID: 117
		private static HttpContextBase _context;

		// Token: 0x04000076 RID: 118
		private static string _defaultTagFormat = "<script src=\"{0}\"></script>";
	}
}
