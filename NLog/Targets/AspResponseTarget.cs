using System;
using System.Runtime.InteropServices;
using NLog.Internal;

namespace NLog.Targets
{
	/// <summary>
	/// Outputs log messages through the ASP Response object.
	/// </summary>
	/// <seealso href="https://github.com/nlog/nlog/wiki/AspResponse-target">Documentation on NLog Wiki</seealso>
	// Token: 0x02000147 RID: 327
	[Target("AspResponse")]
	public sealed class AspResponseTarget : TargetWithLayout
	{
		/// <summary>
		/// Gets or sets a value indicating whether to add &lt;!-- --&gt; comments around all written texts.
		/// </summary>
		/// <docgen category="Layout Options" order="100" />
		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000B92 RID: 2962 RVA: 0x0001AC34 File Offset: 0x00018E34
		// (set) Token: 0x06000B93 RID: 2963 RVA: 0x0001AC3C File Offset: 0x00018E3C
		public bool AddComments { get; set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.AspResponseTarget" /> class.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		// Token: 0x06000B94 RID: 2964 RVA: 0x0001AC45 File Offset: 0x00018E45
		public AspResponseTarget()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.AspResponseTarget" /> class with a name.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		/// <param name="name">Name of the target.</param>
		// Token: 0x06000B95 RID: 2965 RVA: 0x0001AC4D File Offset: 0x00018E4D
		public AspResponseTarget(string name)
			: this()
		{
			base.Name = name;
		}

		/// <summary>
		/// Outputs the rendered logging event through the <c>OutputDebugString()</c> Win32 API.
		/// </summary>
		/// <param name="logEvent">The logging event.</param>
		// Token: 0x06000B96 RID: 2966 RVA: 0x0001AC5C File Offset: 0x00018E5C
		protected override void Write(LogEventInfo logEvent)
		{
			AspHelper.IResponse responseObject = AspHelper.GetResponseObject();
			if (responseObject != null)
			{
				if (this.AddComments)
				{
					responseObject.Write("<!-- " + this.Layout.Render(logEvent) + "-->");
				}
				else
				{
					responseObject.Write(this.Layout.Render(logEvent));
				}
				Marshal.ReleaseComObject(responseObject);
			}
		}
	}
}
