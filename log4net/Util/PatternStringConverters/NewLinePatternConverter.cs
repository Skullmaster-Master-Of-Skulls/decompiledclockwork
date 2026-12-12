using System;
using log4net.Core;

namespace log4net.Util.PatternStringConverters
{
	/// <summary>
	/// Writes a newline to the output
	/// </summary>
	/// <remarks>
	/// <para>
	/// Writes the system dependent line terminator to the output.
	/// This behavior can be overridden by setting the <see cref="P:log4net.Util.PatternConverter.Option" />:
	/// </para>
	/// <list type="definition">
	///   <listheader>
	///     <term>Option Value</term>
	///     <description>Output</description>
	///   </listheader>
	///   <item>
	///     <term>DOS</term>
	///     <description>DOS or Windows line terminator <c>"\r\n"</c></description>
	///   </item>
	///   <item>
	///     <term>UNIX</term>
	///     <description>UNIX line terminator <c>"\n"</c></description>
	///   </item>
	/// </list>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x020000DF RID: 223
	internal sealed class NewLinePatternConverter : LiteralPatternConverter, IOptionHandler
	{
		/// <summary>
		/// Initialize the converter
		/// </summary>
		/// <remarks>
		/// <para>
		/// This is part of the <see cref="T:log4net.Core.IOptionHandler" /> delayed object
		/// activation scheme. The <see cref="M:log4net.Util.PatternStringConverters.NewLinePatternConverter.ActivateOptions" /> method must 
		/// be called on this object after the configuration properties have
		/// been set. Until <see cref="M:log4net.Util.PatternStringConverters.NewLinePatternConverter.ActivateOptions" /> is called this
		/// object is in an undefined state and must not be used. 
		/// </para>
		/// <para>
		/// If any of the configuration properties are modified then 
		/// <see cref="M:log4net.Util.PatternStringConverters.NewLinePatternConverter.ActivateOptions" /> must be called again.
		/// </para>
		/// </remarks>
		// Token: 0x06000678 RID: 1656 RVA: 0x00014BD8 File Offset: 0x00012DD8
		public void ActivateOptions()
		{
			if (SystemInfo.EqualsIgnoringCase(this.Option, "DOS"))
			{
				this.Option = "\r\n";
				return;
			}
			if (SystemInfo.EqualsIgnoringCase(this.Option, "UNIX"))
			{
				this.Option = "\n";
				return;
			}
			this.Option = SystemInfo.NewLine;
		}
	}
}
