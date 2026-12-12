using System;
using System.Text;
using NLog.Config;
using NLog.Layouts;

namespace NLog.LayoutRenderers.Wrappers
{
	/// <summary>
	/// Base class for <see cref="T:NLog.LayoutRenderers.LayoutRenderer" />s which wrapping other <see cref="T:NLog.LayoutRenderers.LayoutRenderer" />s. 
	///
	/// This has the <see cref="P:NLog.LayoutRenderers.Wrappers.WrapperLayoutRendererBase.Inner" /> property (which is default) and can be used to wrap.
	/// </summary>
	/// <example>
	/// ${uppercase:${level}} //[DefaultParameter]
	/// ${uppercase:Inner=${level}} 
	/// </example>
	// Token: 0x020000FA RID: 250
	public abstract class WrapperLayoutRendererBase : LayoutRenderer
	{
		/// <summary>
		/// Gets or sets the wrapped layout.
		///
		/// [DefaultParameter] so Inner: is not required if it's the first
		/// </summary>
		/// <docgen category="Transformation Options" order="10" />
		// Token: 0x17000133 RID: 307
		// (get) Token: 0x0600070E RID: 1806 RVA: 0x0000FCAE File Offset: 0x0000DEAE
		// (set) Token: 0x0600070F RID: 1807 RVA: 0x0000FCB6 File Offset: 0x0000DEB6
		[DefaultParameter]
		public Layout Inner { get; set; }

		/// <summary>
		/// Renders the inner message, processes it and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x06000710 RID: 1808 RVA: 0x0000FCC0 File Offset: 0x0000DEC0
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			string text = this.RenderInner(logEvent);
			builder.Append(this.Transform(text));
		}

		/// <summary>
		/// Transforms the output of another layout.
		/// </summary>
		/// <param name="text">Output to be transform.</param>
		/// <remarks>If the <see cref="T:NLog.LogEventInfo" /> is needed, overwrite <see cref="M:NLog.LayoutRenderers.Wrappers.WrapperLayoutRendererBase.Append(System.Text.StringBuilder,NLog.LogEventInfo)" />.</remarks>
		/// <returns>Transformed text.</returns>
		// Token: 0x06000711 RID: 1809
		protected abstract string Transform(string text);

		/// <summary>
		/// Renders the inner layout contents.
		/// </summary>
		/// <param name="logEvent">The log event.</param>
		/// <returns>Contents of inner layout.</returns>
		// Token: 0x06000712 RID: 1810 RVA: 0x0000FCE3 File Offset: 0x0000DEE3
		protected virtual string RenderInner(LogEventInfo logEvent)
		{
			return this.Inner.Render(logEvent);
		}
	}
}
