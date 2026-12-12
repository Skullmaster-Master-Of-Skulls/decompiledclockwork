using System;
using System.Collections;
using System.Globalization;
using log4net.Core;

namespace log4net.Util
{
	/// <summary>
	/// Most of the work of the <see cref="T:log4net.Layout.PatternLayout" /> class
	/// is delegated to the PatternParser class.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The <c>PatternParser</c> processes a pattern string and
	/// returns a chain of <see cref="T:log4net.Util.PatternConverter" /> objects.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x0200010D RID: 269
	public sealed class PatternParser
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="pattern">The pattern to parse.</param>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Util.PatternParser" /> class 
		/// with the specified pattern string.
		/// </para>
		/// </remarks>
		// Token: 0x060007C3 RID: 1987 RVA: 0x0001822D File Offset: 0x0001642D
		public PatternParser(string pattern)
		{
			this.m_pattern = pattern;
		}

		/// <summary>
		/// Parses the pattern into a chain of pattern converters.
		/// </summary>
		/// <returns>The head of a chain of pattern converters.</returns>
		/// <remarks>
		/// <para>
		/// Parses the pattern into a chain of pattern converters.
		/// </para>
		/// </remarks>
		// Token: 0x060007C4 RID: 1988 RVA: 0x00018248 File Offset: 0x00016448
		public PatternConverter Parse()
		{
			string[] array = this.BuildCache();
			this.ParseInternal(this.m_pattern, array);
			return this.m_head;
		}

		/// <summary>
		/// Get the converter registry used by this parser
		/// </summary>
		/// <value>
		/// The converter registry used by this parser
		/// </value>
		/// <remarks>
		/// <para>
		/// Get the converter registry used by this parser
		/// </para>
		/// </remarks>
		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060007C5 RID: 1989 RVA: 0x0001826F File Offset: 0x0001646F
		public Hashtable PatternConverters
		{
			get
			{
				return this.m_patternConverters;
			}
		}

		/// <summary>
		/// Build the unified cache of converters from the static and instance maps
		/// </summary>
		/// <returns>the list of all the converter names</returns>
		/// <remarks>
		/// <para>
		/// Build the unified cache of converters from the static and instance maps
		/// </para>
		/// </remarks>
		// Token: 0x060007C6 RID: 1990 RVA: 0x00018278 File Offset: 0x00016478
		private string[] BuildCache()
		{
			string[] array = new string[this.m_patternConverters.Keys.Count];
			this.m_patternConverters.Keys.CopyTo(array, 0);
			Array.Sort(array, 0, array.Length, PatternParser.StringLengthComparer.Instance);
			return array;
		}

		/// <summary>
		/// Internal method to parse the specified pattern to find specified matches
		/// </summary>
		/// <param name="pattern">the pattern to parse</param>
		/// <param name="matches">the converter names to match in the pattern</param>
		/// <remarks>
		/// <para>
		/// The matches param must be sorted such that longer strings come before shorter ones.
		/// </para>
		/// </remarks>
		// Token: 0x060007C7 RID: 1991 RVA: 0x000182C0 File Offset: 0x000164C0
		private void ParseInternal(string pattern, string[] matches)
		{
			int i = 0;
			while (i < pattern.Length)
			{
				int num = pattern.IndexOf('%', i);
				if (num < 0 || num == pattern.Length - 1)
				{
					this.ProcessLiteral(pattern.Substring(i));
					i = pattern.Length;
				}
				else if (pattern[num + 1] == '%')
				{
					this.ProcessLiteral(pattern.Substring(i, num - i + 1));
					i = num + 2;
				}
				else
				{
					this.ProcessLiteral(pattern.Substring(i, num - i));
					i = num + 1;
					FormattingInfo formattingInfo = new FormattingInfo();
					if (i < pattern.Length && pattern[i] == '-')
					{
						formattingInfo.LeftAlign = true;
						i++;
					}
					while (i < pattern.Length && char.IsDigit(pattern[i]))
					{
						if (formattingInfo.Min < 0)
						{
							formattingInfo.Min = 0;
						}
						formattingInfo.Min = formattingInfo.Min * 10 + int.Parse(pattern[i].ToString(), NumberFormatInfo.InvariantInfo);
						i++;
					}
					if (i < pattern.Length && pattern[i] == '.')
					{
						i++;
					}
					while (i < pattern.Length && char.IsDigit(pattern[i]))
					{
						if (formattingInfo.Max == 2147483647)
						{
							formattingInfo.Max = 0;
						}
						formattingInfo.Max = formattingInfo.Max * 10 + int.Parse(pattern[i].ToString(), NumberFormatInfo.InvariantInfo);
						i++;
					}
					int num2 = pattern.Length - i;
					for (int j = 0; j < matches.Length; j++)
					{
						string text = matches[j];
						if (text.Length <= num2 && string.Compare(pattern, i, text, 0, text.Length) == 0)
						{
							i += matches[j].Length;
							string text2 = null;
							if (i < pattern.Length && pattern[i] == '{')
							{
								i++;
								int num3 = pattern.IndexOf('}', i);
								if (num3 >= 0)
								{
									text2 = pattern.Substring(i, num3 - i);
									i = num3 + 1;
								}
							}
							this.ProcessConverter(matches[j], text2, formattingInfo);
							break;
						}
					}
				}
			}
		}

		/// <summary>
		/// Process a parsed literal
		/// </summary>
		/// <param name="text">the literal text</param>
		// Token: 0x060007C8 RID: 1992 RVA: 0x000184D9 File Offset: 0x000166D9
		private void ProcessLiteral(string text)
		{
			if (text.Length > 0)
			{
				this.ProcessConverter("literal", text, new FormattingInfo());
			}
		}

		/// <summary>
		/// Process a parsed converter pattern
		/// </summary>
		/// <param name="converterName">the name of the converter</param>
		/// <param name="option">the optional option for the converter</param>
		/// <param name="formattingInfo">the formatting info for the converter</param>
		// Token: 0x060007C9 RID: 1993 RVA: 0x000184F8 File Offset: 0x000166F8
		private void ProcessConverter(string converterName, string option, FormattingInfo formattingInfo)
		{
			LogLog.Debug(PatternParser.declaringType, string.Concat(new object[]
			{
				"Converter [", converterName, "] Option [", option, "] Format [min=", formattingInfo.Min, ",max=", formattingInfo.Max, ",leftAlign=", formattingInfo.LeftAlign,
				"]"
			}));
			ConverterInfo converterInfo = (ConverterInfo)this.m_patternConverters[converterName];
			if (converterInfo == null)
			{
				LogLog.Error(PatternParser.declaringType, "Unknown converter name [" + converterName + "] in conversion pattern.");
				return;
			}
			PatternConverter patternConverter = null;
			try
			{
				patternConverter = (PatternConverter)Activator.CreateInstance(converterInfo.Type);
			}
			catch (Exception ex)
			{
				LogLog.Error(PatternParser.declaringType, "Failed to create instance of Type [" + converterInfo.Type.FullName + "] using default constructor. Exception: " + ex.ToString());
			}
			patternConverter.FormattingInfo = formattingInfo;
			patternConverter.Option = option;
			patternConverter.Properties = converterInfo.Properties;
			IOptionHandler optionHandler = patternConverter as IOptionHandler;
			if (optionHandler != null)
			{
				optionHandler.ActivateOptions();
			}
			this.AddConverter(patternConverter);
		}

		/// <summary>
		/// Resets the internal state of the parser and adds the specified pattern converter 
		/// to the chain.
		/// </summary>
		/// <param name="pc">The pattern converter to add.</param>
		// Token: 0x060007CA RID: 1994 RVA: 0x00018644 File Offset: 0x00016844
		private void AddConverter(PatternConverter pc)
		{
			if (this.m_head == null)
			{
				this.m_tail = pc;
				this.m_head = pc;
				return;
			}
			this.m_tail = this.m_tail.SetNext(pc);
		}

		// Token: 0x040002E2 RID: 738
		private const char ESCAPE_CHAR = '%';

		/// <summary>
		/// The first pattern converter in the chain
		/// </summary>
		// Token: 0x040002E3 RID: 739
		private PatternConverter m_head;

		/// <summary>
		///  the last pattern converter in the chain
		/// </summary>
		// Token: 0x040002E4 RID: 740
		private PatternConverter m_tail;

		/// <summary>
		/// The pattern
		/// </summary>
		// Token: 0x040002E5 RID: 741
		private string m_pattern;

		/// <summary>
		/// Internal map of converter identifiers to converter types
		/// </summary>
		/// <remarks>
		/// <para>
		/// This map overrides the static s_globalRulesRegistry map.
		/// </para>
		/// </remarks>
		// Token: 0x040002E6 RID: 742
		private Hashtable m_patternConverters = new Hashtable();

		/// <summary>
		/// The fully qualified type of the PatternParser class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x040002E7 RID: 743
		private static readonly Type declaringType = typeof(PatternParser);

		/// <summary>
		/// Sort strings by length
		/// </summary>
		/// <remarks>
		/// <para>
		/// <see cref="T:System.Collections.IComparer" /> that orders strings by string length.
		/// The longest strings are placed first
		/// </para>
		/// </remarks>
		// Token: 0x0200010E RID: 270
		private sealed class StringLengthComparer : IComparer
		{
			// Token: 0x060007CC RID: 1996 RVA: 0x0001868D File Offset: 0x0001688D
			private StringLengthComparer()
			{
			}

			// Token: 0x060007CD RID: 1997 RVA: 0x00018698 File Offset: 0x00016898
			public int Compare(object x, object y)
			{
				string text = x as string;
				string text2 = y as string;
				if (text == null && text2 == null)
				{
					return 0;
				}
				if (text == null)
				{
					return 1;
				}
				if (text2 == null)
				{
					return -1;
				}
				return text2.Length.CompareTo(text.Length);
			}

			// Token: 0x040002E8 RID: 744
			public static readonly PatternParser.StringLengthComparer Instance = new PatternParser.StringLengthComparer();
		}
	}
}
