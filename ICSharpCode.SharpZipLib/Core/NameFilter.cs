using System;
using System.Collections;
using System.Text;
using System.Text.RegularExpressions;

namespace ICSharpCode.SharpZipLib.Core
{
	/// <summary>
	/// NameFilter is a string matching class which allows for both positive and negative
	/// matching.
	/// A filter is a sequence of independant <see cref="T:System.Text.RegularExpressions.Regex">regular expressions</see> separated by semi-colons ';'.
	/// To include a semi-colon it may be quoted as in \;. Each expression can be prefixed by a plus '+' sign or
	/// a minus '-' sign to denote the expression is intended to include or exclude names.
	/// If neither a plus or minus sign is found include is the default.
	/// A given name is tested for inclusion before checking exclusions.  Only names matching an include spec 
	/// and not matching an exclude spec are deemed to match the filter.
	/// An empty filter matches any name.
	/// </summary>
	/// <example>The following expression includes all name ending in '.dat' with the exception of 'dummy.dat'
	/// "+\.dat$;-^dummy\.dat$"
	/// </example>
	// Token: 0x02000057 RID: 87
	public class NameFilter : IScanFilter
	{
		/// <summary>
		/// Construct an instance based on the filter expression passed
		/// </summary>
		/// <param name="filter">The filter expression.</param>
		// Token: 0x060003B4 RID: 948 RVA: 0x0001547B File Offset: 0x0001447B
		public NameFilter(string filter)
		{
			this.filter_ = filter;
			this.inclusions_ = new ArrayList();
			this.exclusions_ = new ArrayList();
			this.Compile();
		}

		/// <summary>
		/// Test a string to see if it is a valid regular expression.
		/// </summary>
		/// <param name="expression">The expression to test.</param>
		/// <returns>True if expression is a valid <see cref="T:System.Text.RegularExpressions.Regex" /> false otherwise.</returns>
		// Token: 0x060003B5 RID: 949 RVA: 0x000154A8 File Offset: 0x000144A8
		public static bool IsValidExpression(string expression)
		{
			bool flag = true;
			try
			{
				new Regex(expression, RegexOptions.IgnoreCase | RegexOptions.Singleline);
			}
			catch (ArgumentException)
			{
				flag = false;
			}
			return flag;
		}

		/// <summary>
		/// Test an expression to see if it is valid as a filter.
		/// </summary>
		/// <param name="toTest">The filter expression to test.</param>
		/// <returns>True if the expression is valid, false otherwise.</returns>
		// Token: 0x060003B6 RID: 950 RVA: 0x000154D8 File Offset: 0x000144D8
		public static bool IsValidFilterExpression(string toTest)
		{
			bool flag = true;
			try
			{
				if (toTest != null)
				{
					string[] array = NameFilter.SplitQuoted(toTest);
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i] != null && array[i].Length > 0)
						{
							string text;
							if (array[i][0] == '+')
							{
								text = array[i].Substring(1, array[i].Length - 1);
							}
							else if (array[i][0] == '-')
							{
								text = array[i].Substring(1, array[i].Length - 1);
							}
							else
							{
								text = array[i];
							}
							new Regex(text, RegexOptions.IgnoreCase | RegexOptions.Singleline);
						}
					}
				}
			}
			catch (ArgumentException)
			{
				flag = false;
			}
			return flag;
		}

		/// <summary>
		/// Split a string into its component pieces
		/// </summary>
		/// <param name="original">The original string</param>
		/// <returns>Returns an array of <see cref="T:System.String" /> values containing the individual filter elements.</returns>
		// Token: 0x060003B7 RID: 951 RVA: 0x0001557C File Offset: 0x0001457C
		public static string[] SplitQuoted(string original)
		{
			char c = '\\';
			char[] array = new char[] { ';' };
			ArrayList arrayList = new ArrayList();
			if (original != null && original.Length > 0)
			{
				int i = -1;
				StringBuilder stringBuilder = new StringBuilder();
				while (i < original.Length)
				{
					i++;
					if (i >= original.Length)
					{
						arrayList.Add(stringBuilder.ToString());
					}
					else if (original[i] == c)
					{
						i++;
						if (i >= original.Length)
						{
							throw new ArgumentException("Missing terminating escape character", "original");
						}
						if (Array.IndexOf<char>(array, original[i]) < 0)
						{
							stringBuilder.Append(c);
						}
						stringBuilder.Append(original[i]);
					}
					else if (Array.IndexOf<char>(array, original[i]) >= 0)
					{
						arrayList.Add(stringBuilder.ToString());
						stringBuilder.Length = 0;
					}
					else
					{
						stringBuilder.Append(original[i]);
					}
				}
			}
			return (string[])arrayList.ToArray(typeof(string));
		}

		/// <summary>
		/// Convert this filter to its string equivalent.
		/// </summary>
		/// <returns>The string equivalent for this filter.</returns>
		// Token: 0x060003B8 RID: 952 RVA: 0x0001568C File Offset: 0x0001468C
		public override string ToString()
		{
			return this.filter_;
		}

		/// <summary>
		/// Test a value to see if it is included by the filter.
		/// </summary>
		/// <param name="name">The value to test.</param>
		/// <returns>True if the value is included, false otherwise.</returns>
		// Token: 0x060003B9 RID: 953 RVA: 0x00015694 File Offset: 0x00014694
		public bool IsIncluded(string name)
		{
			bool flag = false;
			if (this.inclusions_.Count == 0)
			{
				flag = true;
			}
			else
			{
				foreach (object obj in this.inclusions_)
				{
					Regex regex = (Regex)obj;
					if (regex.IsMatch(name))
					{
						flag = true;
						break;
					}
				}
			}
			return flag;
		}

		/// <summary>
		/// Test a value to see if it is excluded by the filter.
		/// </summary>
		/// <param name="name">The value to test.</param>
		/// <returns>True if the value is excluded, false otherwise.</returns>
		// Token: 0x060003BA RID: 954 RVA: 0x00015708 File Offset: 0x00014708
		public bool IsExcluded(string name)
		{
			bool flag = false;
			foreach (object obj in this.exclusions_)
			{
				Regex regex = (Regex)obj;
				if (regex.IsMatch(name))
				{
					flag = true;
					break;
				}
			}
			return flag;
		}

		/// <summary>
		/// Test a value to see if it matches the filter.
		/// </summary>
		/// <param name="name">The value to test.</param>
		/// <returns>True if the value matches, false otherwise.</returns>
		// Token: 0x060003BB RID: 955 RVA: 0x0001576C File Offset: 0x0001476C
		public bool IsMatch(string name)
		{
			return this.IsIncluded(name) && !this.IsExcluded(name);
		}

		/// <summary>
		/// Compile this filter.
		/// </summary>
		// Token: 0x060003BC RID: 956 RVA: 0x00015784 File Offset: 0x00014784
		private void Compile()
		{
			if (this.filter_ == null)
			{
				return;
			}
			string[] array = NameFilter.SplitQuoted(this.filter_);
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != null && array[i].Length > 0)
				{
					bool flag = array[i][0] != '-';
					string text;
					if (array[i][0] == '+')
					{
						text = array[i].Substring(1, array[i].Length - 1);
					}
					else if (array[i][0] == '-')
					{
						text = array[i].Substring(1, array[i].Length - 1);
					}
					else
					{
						text = array[i];
					}
					if (flag)
					{
						this.inclusions_.Add(new Regex(text, RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline));
					}
					else
					{
						this.exclusions_.Add(new Regex(text, RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline));
					}
				}
			}
		}

		// Token: 0x040002A7 RID: 679
		private string filter_;

		// Token: 0x040002A8 RID: 680
		private ArrayList inclusions_;

		// Token: 0x040002A9 RID: 681
		private ArrayList exclusions_;
	}
}
