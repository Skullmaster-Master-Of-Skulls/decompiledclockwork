using System;
using System.Collections;
using System.Configuration;
using System.IO;

namespace log4net.Util.PatternStringConverters
{
	/// <summary>
	/// AppSetting pattern converter
	/// </summary>
	/// <remarks>
	/// <para>
	/// This pattern converter reads appSettings from the application configuration file.
	/// </para>
	/// <para>
	/// If the <see cref="P:log4net.Util.PatternConverter.Option" /> is specified then that will be used to
	/// lookup a single appSettings value. If no <see cref="P:log4net.Util.PatternConverter.Option" /> is specified
	/// then all appSettings will be dumped as a list of key value pairs.
	/// </para>
	/// <para>
	/// A typical use is to specify a base directory for log files, e.g.
	/// <example>
	/// <![CDATA[
	/// <log4net>
	///    <appender name="MyAppender" type="log4net.Appender.RollingFileAppender">
	///      <file type="log4net.Util.PatternString" value="appsetting{LogDirectory}MyApp.log"/>
	///       ...
	///   </appender>
	/// </log4net>
	/// ]]>
	/// </example>
	/// </para>
	/// </remarks>
	// Token: 0x020000D9 RID: 217
	internal sealed class AppSettingPatternConverter : PatternConverter
	{
		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x000147A4 File Offset: 0x000129A4
		private static IDictionary AppSettingsDictionary
		{
			get
			{
				if (AppSettingPatternConverter._appSettingsHashTable == null)
				{
					Hashtable hashtable = new Hashtable();
					foreach (object obj in ConfigurationManager.AppSettings)
					{
						string text = (string)obj;
						hashtable.Add(text, ConfigurationManager.AppSettings[text]);
					}
					AppSettingPatternConverter._appSettingsHashTable = hashtable;
				}
				return AppSettingPatternConverter._appSettingsHashTable;
			}
		}

		/// <summary>
		/// Write the property value to the output
		/// </summary>
		/// <param name="writer"><see cref="T:System.IO.TextWriter" /> that will receive the formatted result.</param>
		/// <param name="state">null, state is not set</param>
		/// <remarks>
		/// <para>
		/// Writes out the value of a named property. The property name
		/// should be set in the <see cref="P:log4net.Util.PatternConverter.Option" />
		/// property.
		/// </para>
		/// <para>
		/// If the <see cref="P:log4net.Util.PatternConverter.Option" /> is set to <c>null</c>
		/// then all the properties are written as key value pairs.
		/// </para>
		/// </remarks>
		// Token: 0x06000665 RID: 1637 RVA: 0x00014820 File Offset: 0x00012A20
		protected override void Convert(TextWriter writer, object state)
		{
			if (this.Option != null)
			{
				PatternConverter.WriteObject(writer, null, ConfigurationManager.AppSettings[this.Option]);
				return;
			}
			PatternConverter.WriteDictionary(writer, null, AppSettingPatternConverter.AppSettingsDictionary);
		}

		// Token: 0x0400028A RID: 650
		private static Hashtable _appSettingsHashTable;
	}
}
