using System;
using System.Text;
using NLog.Config;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// A string literal.
	/// </summary>
	/// <remarks>
	/// This is used to escape '${' sequence 
	/// as ;${literal:text=${}'
	/// </remarks>
	// Token: 0x020000D9 RID: 217
	[ThreadAgnostic]
	[AppDomainFixedOutput]
	[LayoutRenderer("literal")]
	public class LiteralLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.LiteralLayoutRenderer" /> class.
		/// </summary>
		// Token: 0x06000647 RID: 1607 RVA: 0x0000DFD6 File Offset: 0x0000C1D6
		public LiteralLayoutRenderer()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.LiteralLayoutRenderer" /> class.
		/// </summary>
		/// <param name="text">The literal text value.</param>
		/// <remarks>This is used by the layout compiler.</remarks>
		// Token: 0x06000648 RID: 1608 RVA: 0x0000DFDE File Offset: 0x0000C1DE
		public LiteralLayoutRenderer(string text)
		{
			this.Text = text;
		}

		/// <summary>
		/// Gets or sets the literal text.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000649 RID: 1609 RVA: 0x0000DFED File Offset: 0x0000C1ED
		// (set) Token: 0x0600064A RID: 1610 RVA: 0x0000DFF5 File Offset: 0x0000C1F5
		public string Text { get; set; }

		/// <summary>
		/// Renders the specified string literal and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x0600064B RID: 1611 RVA: 0x0000DFFE File Offset: 0x0000C1FE
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			builder.Append(this.Text);
		}
	}
}
