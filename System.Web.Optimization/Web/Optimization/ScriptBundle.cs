using System;

namespace System.Web.Optimization
{
	/// <summary>Represents a bundle that does Js Minification.</summary>
	// Token: 0x0200002C RID: 44
	public class ScriptBundle : Bundle
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Optimization.ScriptBundle" /> class that takes a virtual path for the bundle.</summary>
		/// <param name="virtualPath">The virtual path for the bundle.</param>
		// Token: 0x06000157 RID: 343 RVA: 0x00005432 File Offset: 0x00003632
		public ScriptBundle(string virtualPath)
			: this(virtualPath, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Optimization.ScriptBundle" /> class that takes virtual path and cdnPath for the bundle.</summary>
		/// <param name="virtualPath">The virtual path for the bundle.</param>
		/// <param name="cdnPath">The path of a Content Delivery Network (CDN).</param>
		// Token: 0x06000158 RID: 344 RVA: 0x0000543C File Offset: 0x0000363C
		public ScriptBundle(string virtualPath, string cdnPath)
			: base(virtualPath, cdnPath, new IBundleTransform[]
			{
				new JsMinify()
			})
		{
			base.ConcatenationToken = ";" + Environment.NewLine;
		}
	}
}
