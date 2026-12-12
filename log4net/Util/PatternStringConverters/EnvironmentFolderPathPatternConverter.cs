using System;
using System.IO;
using System.Security;

namespace log4net.Util.PatternStringConverters
{
	/// <summary>
	/// Write an <see cref="T:System.Environment.SpecialFolder" /> folder path to the output
	/// </summary>
	/// <remarks>
	/// <para>
	/// Write an special path environment folder path to the output writer.
	/// The value of the <see cref="P:log4net.Util.PatternConverter.Option" /> determines 
	/// the name of the variable to output. <see cref="P:log4net.Util.PatternConverter.Option" />
	/// should be a value in the <see cref="T:System.Environment.SpecialFolder" /> enumeration.
	/// </para>
	/// </remarks>
	/// <author>Ron Grabowski</author>
	// Token: 0x020000DB RID: 219
	internal sealed class EnvironmentFolderPathPatternConverter : PatternConverter
	{
		/// <summary>
		/// Write an special path environment folder path to the output
		/// </summary>
		/// <param name="writer">the writer to write to</param>
		/// <param name="state">null, state is not set</param>
		/// <remarks>
		/// <para>
		/// Writes the special path environment folder path to the output <paramref name="writer" />.
		/// The name of the special path environment folder path to output must be set
		/// using the <see cref="P:log4net.Util.PatternConverter.Option" />
		/// property.
		/// </para>
		/// </remarks>
		// Token: 0x0600066B RID: 1643 RVA: 0x00014968 File Offset: 0x00012B68
		protected override void Convert(TextWriter writer, object state)
		{
			try
			{
				if (this.Option != null && this.Option.Length > 0)
				{
					Environment.SpecialFolder specialFolder = (Environment.SpecialFolder)Enum.Parse(typeof(Environment.SpecialFolder), this.Option, true);
					string folderPath = Environment.GetFolderPath(specialFolder);
					if (folderPath != null && folderPath.Length > 0)
					{
						writer.Write(folderPath);
					}
				}
			}
			catch (SecurityException ex)
			{
				LogLog.Debug(EnvironmentFolderPathPatternConverter.declaringType, "Security exception while trying to expand environment variables. Error Ignored. No Expansion.", ex);
			}
			catch (Exception ex2)
			{
				LogLog.Error(EnvironmentFolderPathPatternConverter.declaringType, "Error occurred while converting environment variable.", ex2);
			}
		}

		/// <summary>
		/// The fully qualified type of the EnvironmentFolderPathPatternConverter class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x0400028D RID: 653
		private static readonly Type declaringType = typeof(EnvironmentFolderPathPatternConverter);
	}
}
