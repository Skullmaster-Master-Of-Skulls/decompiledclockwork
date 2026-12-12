using System;
using System.IO;
using log4net.Core;

namespace log4net.Util.PatternStringConverters
{
	/// <summary>
	/// A Pattern converter that generates a string of random characters
	/// </summary>
	/// <remarks>
	/// <para>
	/// The converter generates a string of random characters. By default
	/// the string is length 4. This can be changed by setting the <see cref="P:log4net.Util.PatternConverter.Option" />
	/// to the string value of the length required.
	/// </para>
	/// <para>
	/// The random characters in the string are limited to uppercase letters
	/// and numbers only.
	/// </para>
	/// <para>
	/// The random number generator used by this class is not cryptographically secure.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x020000E2 RID: 226
	internal sealed class RandomStringPatternConverter : PatternConverter, IOptionHandler
	{
		/// <summary>
		/// Initialize the converter options
		/// </summary>
		/// <remarks>
		/// <para>
		/// This is part of the <see cref="T:log4net.Core.IOptionHandler" /> delayed object
		/// activation scheme. The <see cref="M:log4net.Util.PatternStringConverters.RandomStringPatternConverter.ActivateOptions" /> method must 
		/// be called on this object after the configuration properties have
		/// been set. Until <see cref="M:log4net.Util.PatternStringConverters.RandomStringPatternConverter.ActivateOptions" /> is called this
		/// object is in an undefined state and must not be used. 
		/// </para>
		/// <para>
		/// If any of the configuration properties are modified then 
		/// <see cref="M:log4net.Util.PatternStringConverters.RandomStringPatternConverter.ActivateOptions" /> must be called again.
		/// </para>
		/// </remarks>
		// Token: 0x0600067F RID: 1663 RVA: 0x00014D1C File Offset: 0x00012F1C
		public void ActivateOptions()
		{
			string option = this.Option;
			if (option != null && option.Length > 0)
			{
				int num;
				if (SystemInfo.TryParse(option, out num))
				{
					this.m_length = num;
					return;
				}
				LogLog.Error(RandomStringPatternConverter.declaringType, "RandomStringPatternConverter: Could not convert Option [" + option + "] to Length Int32");
			}
		}

		/// <summary>
		/// Write a randoim string to the output
		/// </summary>
		/// <param name="writer">the writer to write to</param>
		/// <param name="state">null, state is not set</param>
		/// <remarks>
		/// <para>
		/// Write a randoim string to the output <paramref name="writer" />.
		/// </para>
		/// </remarks>
		// Token: 0x06000680 RID: 1664 RVA: 0x00014D68 File Offset: 0x00012F68
		protected override void Convert(TextWriter writer, object state)
		{
			try
			{
				lock (RandomStringPatternConverter.s_random)
				{
					for (int i = 0; i < this.m_length; i++)
					{
						int num = RandomStringPatternConverter.s_random.Next(36);
						if (num < 26)
						{
							char c = (char)(65 + num);
							writer.Write(c);
						}
						else if (num < 36)
						{
							char c2 = (char)(48 + (num - 26));
							writer.Write(c2);
						}
						else
						{
							writer.Write('X');
						}
					}
				}
			}
			catch (Exception ex)
			{
				LogLog.Error(RandomStringPatternConverter.declaringType, "Error occurred while converting.", ex);
			}
		}

		/// <summary>
		/// Shared random number generator
		/// </summary>
		// Token: 0x04000291 RID: 657
		private static readonly Random s_random = new Random();

		/// <summary>
		/// Length of random string to generate. Default length 4.
		/// </summary>
		// Token: 0x04000292 RID: 658
		private int m_length = 4;

		/// <summary>
		/// The fully qualified type of the RandomStringPatternConverter class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x04000293 RID: 659
		private static readonly Type declaringType = typeof(RandomStringPatternConverter);
	}
}
