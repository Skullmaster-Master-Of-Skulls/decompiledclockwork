using System;
using NLog.Config;
using NLog.Internal;

namespace NLog.LayoutRenderers.Wrappers
{
	/// <summary>
	/// Encodes the result of another layout output for use with URLs.
	/// </summary>
	// Token: 0x02000109 RID: 265
	[ThreadAgnostic]
	[LayoutRenderer("url-encode")]
	public sealed class UrlEncodeLayoutRendererWrapper : WrapperLayoutRendererBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.Wrappers.UrlEncodeLayoutRendererWrapper" /> class.
		/// </summary>
		// Token: 0x06000762 RID: 1890 RVA: 0x000104D0 File Offset: 0x0000E6D0
		public UrlEncodeLayoutRendererWrapper()
		{
			this.SpaceAsPlus = true;
		}

		/// <summary>
		/// Gets or sets a value indicating whether spaces should be translated to '+' or '%20'.
		/// </summary>
		/// <value>A value of <c>true</c> if space should be translated to '+'; otherwise, <c>false</c>.</value>
		/// <docgen category="Transformation Options" order="10" />
		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000763 RID: 1891 RVA: 0x000104DF File Offset: 0x0000E6DF
		// (set) Token: 0x06000764 RID: 1892 RVA: 0x000104E7 File Offset: 0x0000E6E7
		public bool SpaceAsPlus { get; set; }

		/// <summary>
		/// Transforms the output of another layout.
		/// </summary>
		/// <param name="text">Output to be transform.</param>
		/// <returns>Transformed text.</returns>
		// Token: 0x06000765 RID: 1893 RVA: 0x000104F0 File Offset: 0x0000E6F0
		protected override string Transform(string text)
		{
			return UrlHelper.UrlEncode(text, this.SpaceAsPlus);
		}
	}
}
