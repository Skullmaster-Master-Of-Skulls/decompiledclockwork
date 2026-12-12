using System;
using NLog.Config;
using NLog.Layouts;

namespace NLog.LayoutRenderers.Wrappers
{
	/// <summary>
	/// Outputs alternative layout when the inner layout produces empty result.
	/// </summary>
	// Token: 0x0200010A RID: 266
	[ThreadAgnostic]
	[LayoutRenderer("whenEmpty")]
	[AmbientProperty("WhenEmpty")]
	public sealed class WhenEmptyLayoutRendererWrapper : WrapperLayoutRendererBase
	{
		/// <summary>
		/// Gets or sets the layout to be rendered when original layout produced empty result.
		/// </summary>
		/// <docgen category="Transformation Options" order="10" />
		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000766 RID: 1894 RVA: 0x000104FE File Offset: 0x0000E6FE
		// (set) Token: 0x06000767 RID: 1895 RVA: 0x00010506 File Offset: 0x0000E706
		[RequiredParameter]
		public Layout WhenEmpty { get; set; }

		/// <summary>
		/// Transforms the output of another layout.
		/// </summary>
		/// <param name="text">Output to be transform.</param>
		/// <returns>Transformed text.</returns>
		// Token: 0x06000768 RID: 1896 RVA: 0x0001050F File Offset: 0x0000E70F
		protected override string Transform(string text)
		{
			return text;
		}

		/// <summary>
		/// Renders the inner layout contents.
		/// </summary>
		/// <param name="logEvent">The log event.</param>
		/// <returns>
		/// Contents of inner layout.
		/// </returns>
		// Token: 0x06000769 RID: 1897 RVA: 0x00010514 File Offset: 0x0000E714
		protected override string RenderInner(LogEventInfo logEvent)
		{
			string text = base.RenderInner(logEvent);
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			return this.WhenEmpty.Render(logEvent);
		}
	}
}
