using System;
using System.Text;
using NLog.Config;
using NLog.Internal;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// Mapped Diagnostic Logical Context item (based on CallContext).
	/// </summary>
	// Token: 0x020000DF RID: 223
	[LayoutRenderer("mdlc")]
	public class MdlcLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Gets or sets the name of the item.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x0000E9D7 File Offset: 0x0000CBD7
		// (set) Token: 0x06000678 RID: 1656 RVA: 0x0000E9DF File Offset: 0x0000CBDF
		[DefaultParameter]
		[RequiredParameter]
		public string Item { get; set; }

		/// <summary>
		/// Renders the specified MDLC item and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x06000679 RID: 1657 RVA: 0x0000E9E8 File Offset: 0x0000CBE8
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			object @object = MappedDiagnosticsLogicalContext.GetObject(this.Item);
			builder.Append(@object, logEvent, base.LoggingConfiguration);
		}
	}
}
