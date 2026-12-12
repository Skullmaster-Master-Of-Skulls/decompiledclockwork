using System;
using System.IO;
using System.Security;

namespace log4net.Util.PatternStringConverters
{
	/// <summary>
	/// Write an environment variable to the output
	/// </summary>
	/// <remarks>
	/// <para>
	/// Write an environment variable to the output writer.
	/// The value of the <see cref="P:log4net.Util.PatternConverter.Option" /> determines 
	/// the name of the variable to output.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x020000DC RID: 220
	internal sealed class EnvironmentPatternConverter : PatternConverter
	{
		/// <summary>
		/// Write an environment variable to the output
		/// </summary>
		/// <param name="writer">the writer to write to</param>
		/// <param name="state">null, state is not set</param>
		/// <remarks>
		/// <para>
		/// Writes the environment variable to the output <paramref name="writer" />.
		/// The name of the environment variable to output must be set
		/// using the <see cref="P:log4net.Util.PatternConverter.Option" />
		/// property.
		/// </para>
		/// </remarks>
		// Token: 0x0600066E RID: 1646 RVA: 0x00014A24 File Offset: 0x00012C24
		protected override void Convert(TextWriter writer, object state)
		{
			try
			{
				if (this.Option != null && this.Option.Length > 0)
				{
					string text = Environment.GetEnvironmentVariable(this.Option);
					if (text == null)
					{
						text = Environment.GetEnvironmentVariable(this.Option, EnvironmentVariableTarget.User);
					}
					if (text == null)
					{
						text = Environment.GetEnvironmentVariable(this.Option, EnvironmentVariableTarget.Machine);
					}
					if (text != null && text.Length > 0)
					{
						writer.Write(text);
					}
				}
			}
			catch (SecurityException ex)
			{
				LogLog.Debug(EnvironmentPatternConverter.declaringType, "Security exception while trying to expand environment variables. Error Ignored. No Expansion.", ex);
			}
			catch (Exception ex2)
			{
				LogLog.Error(EnvironmentPatternConverter.declaringType, "Error occurred while converting environment variable.", ex2);
			}
		}

		/// <summary>
		/// The fully qualified type of the EnvironmentPatternConverter class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x0400028E RID: 654
		private static readonly Type declaringType = typeof(EnvironmentPatternConverter);
	}
}
