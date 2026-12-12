using System;
using System.IO;

namespace log4net.Util.PatternStringConverters
{
	/// <summary>
	/// Pattern converter for literal string instances in the pattern
	/// </summary>
	/// <remarks>
	/// <para>
	/// Writes the literal string value specified in the 
	/// <see cref="P:log4net.Util.PatternConverter.Option" /> property to 
	/// the output.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x020000DE RID: 222
	internal class LiteralPatternConverter : PatternConverter
	{
		/// <summary>
		/// Set the next converter in the chain
		/// </summary>
		/// <param name="pc">The next pattern converter in the chain</param>
		/// <returns>The next pattern converter</returns>
		/// <remarks>
		/// <para>
		/// Special case the building of the pattern converter chain
		/// for <see cref="T:log4net.Util.PatternStringConverters.LiteralPatternConverter" /> instances. Two adjacent
		/// literals in the pattern can be represented by a single combined
		/// pattern converter. This implementation detects when a 
		/// <see cref="T:log4net.Util.PatternStringConverters.LiteralPatternConverter" /> is added to the chain
		/// after this converter and combines its value with this converter's
		/// literal value.
		/// </para>
		/// </remarks>
		// Token: 0x06000674 RID: 1652 RVA: 0x00014B7C File Offset: 0x00012D7C
		public override PatternConverter SetNext(PatternConverter pc)
		{
			LiteralPatternConverter literalPatternConverter = pc as LiteralPatternConverter;
			if (literalPatternConverter != null)
			{
				this.Option += literalPatternConverter.Option;
				return this;
			}
			return base.SetNext(pc);
		}

		/// <summary>
		/// Write the literal to the output
		/// </summary>
		/// <param name="writer">the writer to write to</param>
		/// <param name="state">null, not set</param>
		/// <remarks>
		/// <para>
		/// Override the formatting behavior to ignore the FormattingInfo
		/// because we have a literal instead.
		/// </para>
		/// <para>
		/// Writes the value of <see cref="P:log4net.Util.PatternConverter.Option" />
		/// to the output <paramref name="writer" />.
		/// </para>
		/// </remarks>
		// Token: 0x06000675 RID: 1653 RVA: 0x00014BB3 File Offset: 0x00012DB3
		public override void Format(TextWriter writer, object state)
		{
			writer.Write(this.Option);
		}

		/// <summary>
		/// Convert this pattern into the rendered message
		/// </summary>
		/// <param name="writer"><see cref="T:System.IO.TextWriter" /> that will receive the formatted result.</param>
		/// <param name="state">null, not set</param>
		/// <remarks>
		/// <para>
		/// This method is not used.
		/// </para>
		/// </remarks>
		// Token: 0x06000676 RID: 1654 RVA: 0x00014BC1 File Offset: 0x00012DC1
		protected override void Convert(TextWriter writer, object state)
		{
			throw new InvalidOperationException("Should never get here because of the overridden Format method");
		}
	}
}
