using System;
using NLog.Conditions;
using NLog.Config;
using NLog.Layouts;

namespace NLog.LayoutRenderers.Wrappers
{
	/// <summary>
	/// Only outputs the inner layout when the specified condition has been met.
	/// </summary>
	// Token: 0x0200010B RID: 267
	[ThreadAgnostic]
	[LayoutRenderer("when")]
	[AmbientProperty("When")]
	public sealed class WhenLayoutRendererWrapper : WrapperLayoutRendererBase
	{
		/// <summary>
		/// Gets or sets the condition that must be met for the <see cref="P:NLog.LayoutRenderers.Wrappers.WrapperLayoutRendererBase.Inner" /> layout to be printed.
		/// </summary>
		/// <docgen category="Transformation Options" order="10" />
		// Token: 0x1700014B RID: 331
		// (get) Token: 0x0600076B RID: 1899 RVA: 0x00010547 File Offset: 0x0000E747
		// (set) Token: 0x0600076C RID: 1900 RVA: 0x0001054F File Offset: 0x0000E74F
		[RequiredParameter]
		public ConditionExpression When { get; set; }

		/// <summary>
		/// If <see cref="P:NLog.LayoutRenderers.Wrappers.WhenLayoutRendererWrapper.When" /> is not met, print this layout.
		/// </summary>
		// Token: 0x1700014C RID: 332
		// (get) Token: 0x0600076D RID: 1901 RVA: 0x00010558 File Offset: 0x0000E758
		// (set) Token: 0x0600076E RID: 1902 RVA: 0x00010560 File Offset: 0x0000E760
		public Layout Else { get; set; }

		/// <summary>
		/// Transforms the output of another layout.
		/// </summary>
		/// <param name="text">Output to be transform.</param>
		/// <returns>Transformed text.</returns>
		// Token: 0x0600076F RID: 1903 RVA: 0x00010569 File Offset: 0x0000E769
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
		// Token: 0x06000770 RID: 1904 RVA: 0x0001056C File Offset: 0x0000E76C
		protected override string RenderInner(LogEventInfo logEvent)
		{
			if (this.When == null || true.Equals(this.When.Evaluate(logEvent)))
			{
				return base.RenderInner(logEvent);
			}
			if (this.Else != null)
			{
				return this.Else.Render(logEvent);
			}
			return string.Empty;
		}
	}
}
