using System;
using System.IO;
using System.Text;
using NLog.Config;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// System special folder path (includes My Documents, My Music, Program Files, Desktop, and more).
	/// </summary>
	// Token: 0x020000EF RID: 239
	[LayoutRenderer("specialfolder")]
	[AppDomainFixedOutput]
	public class SpecialFolderLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Gets or sets the system special folder to use.
		/// </summary>
		/// <remarks>
		/// Full list of options is available at <a href="http://msdn2.microsoft.com/en-us/system.environment.specialfolder.aspx">MSDN</a>.
		/// The most common ones are:
		/// <ul>
		/// <li><b>ApplicationData</b> - roaming application data for current user.</li>
		/// <li><b>CommonApplicationData</b> - application data for all users.</li>
		/// <li><b>MyDocuments</b> - My Documents</li>
		/// <li><b>DesktopDirectory</b> - Desktop directory</li>
		/// <li><b>LocalApplicationData</b> - non roaming application data</li>
		/// <li><b>Personal</b> - user profile directory</li>
		/// <li><b>System</b> - System directory</li>
		/// </ul>
		/// </remarks>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060006D8 RID: 1752 RVA: 0x0000F5F0 File Offset: 0x0000D7F0
		// (set) Token: 0x060006D9 RID: 1753 RVA: 0x0000F5F8 File Offset: 0x0000D7F8
		[DefaultParameter]
		public Environment.SpecialFolder Folder { get; set; }

		/// <summary>
		/// Gets or sets the name of the file to be Path.Combine()'d with the directory name.
		/// </summary>
		/// <docgen category="Advanced Options" order="10" />
		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x0000F601 File Offset: 0x0000D801
		// (set) Token: 0x060006DB RID: 1755 RVA: 0x0000F609 File Offset: 0x0000D809
		public string File { get; set; }

		/// <summary>
		/// Gets or sets the name of the directory to be Path.Combine()'d with the directory name.
		/// </summary>
		/// <docgen category="Advanced Options" order="10" />
		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060006DC RID: 1756 RVA: 0x0000F612 File Offset: 0x0000D812
		// (set) Token: 0x060006DD RID: 1757 RVA: 0x0000F61A File Offset: 0x0000D81A
		public string Dir { get; set; }

		/// <summary>
		/// Renders the directory where NLog is located and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x060006DE RID: 1758 RVA: 0x0000F624 File Offset: 0x0000D824
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			string text = Environment.GetFolderPath(this.Folder);
			if (this.Dir != null)
			{
				text = Path.Combine(text, this.Dir);
			}
			if (this.File != null)
			{
				text = Path.Combine(text, this.File);
			}
			builder.Append(text);
		}
	}
}
