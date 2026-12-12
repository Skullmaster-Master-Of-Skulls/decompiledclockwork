using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using NLog.Config;
using NLog.Internal;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// ASP Session variable.
	/// </summary>
	// Token: 0x020000C5 RID: 197
	[LayoutRenderer("asp-session")]
	public class AspSessionValueLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Gets or sets the session variable name.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060005C3 RID: 1475 RVA: 0x0000CF6B File Offset: 0x0000B16B
		// (set) Token: 0x060005C4 RID: 1476 RVA: 0x0000CF73 File Offset: 0x0000B173
		[DefaultParameter]
		[RequiredParameter]
		public string Variable { get; set; }

		/// <summary>
		/// Renders the specified ASP Session variable and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x060005C5 RID: 1477 RVA: 0x0000CF7C File Offset: 0x0000B17C
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			AspHelper.ISessionObject sessionObject = AspHelper.GetSessionObject();
			if (sessionObject != null)
			{
				if (this.Variable != null)
				{
					object value = sessionObject.GetValue(this.Variable);
					builder.Append(Convert.ToString(value, CultureInfo.InvariantCulture));
				}
				Marshal.ReleaseComObject(sessionObject);
			}
		}
	}
}
