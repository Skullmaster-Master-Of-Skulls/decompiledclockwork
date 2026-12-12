using System;
using log4net.Util;

namespace log4net.Layout
{
	/// <summary>
	/// A flexible layout configurable with pattern string that re-evaluates on each call.
	/// </summary>
	/// <remarks>
	/// <para>This class is built on <see cref="T:log4net.Layout.PatternLayout"></see> and provides all the
	/// features and capabilities of PatternLayout.  PatternLayout is a 'static' class
	/// in that its layout is done once at configuration time.  This class will recreate
	/// the layout on each reference.</para>
	/// <para>One important difference between PatternLayout and DynamicPatternLayout is the
	/// treatment of the Header and Footer parameters in the configuration.  The Header and Footer
	/// parameters for DynamicPatternLayout must be syntactically in the form of a PatternString,
	/// but should not be marked as type log4net.Util.PatternString.  Doing so causes the
	/// pattern to be statically converted at configuration time and causes DynamicPatternLayout
	/// to perform the same as PatternLayout.</para>
	/// <para>Please see <see cref="T:log4net.Layout.PatternLayout" /> for complete documentation.</para>
	/// <example>
	/// &lt;layout type="log4net.Layout.DynamicPatternLayout"&gt;
	///   &lt;param name="Header" value="%newline**** Trace Opened     Local: %date{yyyy-MM-dd HH:mm:ss.fff}     UTC: %utcdate{yyyy-MM-dd HH:mm:ss.fff} ****%newline" /&gt;
	///   &lt;param name="Footer" value="**** Trace Closed %date{yyyy-MM-dd HH:mm:ss.fff} ****%newline" /&gt;
	/// &lt;/layout&gt;
	/// </example>
	/// </remarks>
	// Token: 0x020000A9 RID: 169
	public class DynamicPatternLayout : PatternLayout
	{
		/// <summary>
		/// Constructs a DynamicPatternLayout using the DefaultConversionPattern
		/// </summary>
		/// <remarks>
		/// <para>
		/// The default pattern just produces the application supplied message.
		/// </para>
		/// </remarks>
		// Token: 0x060004F9 RID: 1273 RVA: 0x0000FE1A File Offset: 0x0000E01A
		public DynamicPatternLayout()
		{
		}

		/// <summary>
		/// Constructs a DynamicPatternLayout using the supplied conversion pattern
		/// </summary>
		/// <param name="pattern">the pattern to use</param>
		/// <remarks>
		/// </remarks>
		// Token: 0x060004FA RID: 1274 RVA: 0x0000FE42 File Offset: 0x0000E042
		public DynamicPatternLayout(string pattern)
			: base(pattern)
		{
		}

		/// <summary>
		/// The header for the layout format.
		/// </summary>
		/// <value>the layout header</value>
		/// <remarks>
		/// <para>
		/// The Header text will be appended before any logging events
		/// are formatted and appended.
		/// </para>
		/// The pattern will be formatted on each get operation.
		/// </remarks>
		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x0000FE6B File Offset: 0x0000E06B
		// (set) Token: 0x060004FC RID: 1276 RVA: 0x0000FE78 File Offset: 0x0000E078
		public override string Header
		{
			get
			{
				return this.m_headerPatternString.Format();
			}
			set
			{
				base.Header = value;
				this.m_headerPatternString = new PatternString(value);
			}
		}

		/// <summary>
		/// The footer for the layout format.
		/// </summary>
		/// <value>the layout footer</value>
		/// <remarks>
		/// <para>
		/// The Footer text will be appended after all the logging events
		/// have been formatted and appended.
		/// </para>
		/// The pattern will be formatted on each get operation.
		/// </remarks>
		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x0000FE8D File Offset: 0x0000E08D
		// (set) Token: 0x060004FE RID: 1278 RVA: 0x0000FE9A File Offset: 0x0000E09A
		public override string Footer
		{
			get
			{
				return this.m_footerPatternString.Format();
			}
			set
			{
				base.Footer = value;
				this.m_footerPatternString = new PatternString(value);
			}
		}

		/// <summary>
		/// The header PatternString
		/// </summary>
		// Token: 0x04000210 RID: 528
		private PatternString m_headerPatternString = new PatternString("");

		/// <summary>
		/// The footer PatternString
		/// </summary>
		// Token: 0x04000211 RID: 529
		private PatternString m_footerPatternString = new PatternString("");
	}
}
