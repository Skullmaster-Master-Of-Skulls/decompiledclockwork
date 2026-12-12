using System;
using System.Text.RegularExpressions;
using log4net.Core;

namespace log4net.Filter
{
	/// <summary>
	/// Simple filter to match a string in the rendered message
	/// </summary>
	/// <remarks>
	/// <para>
	/// Simple filter to match a string in the rendered message
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x02000086 RID: 134
	public class StringMatchFilter : FilterSkeleton
	{
		/// <summary>
		/// Initialize and precompile the Regex if required
		/// </summary>
		/// <remarks>
		/// <para>
		/// This is part of the <see cref="T:log4net.Core.IOptionHandler" /> delayed object
		/// activation scheme. The <see cref="M:log4net.Filter.StringMatchFilter.ActivateOptions" /> method must 
		/// be called on this object after the configuration properties have
		/// been set. Until <see cref="M:log4net.Filter.StringMatchFilter.ActivateOptions" /> is called this
		/// object is in an undefined state and must not be used. 
		/// </para>
		/// <para>
		/// If any of the configuration properties are modified then 
		/// <see cref="M:log4net.Filter.StringMatchFilter.ActivateOptions" /> must be called again.
		/// </para>
		/// </remarks>
		// Token: 0x0600047C RID: 1148 RVA: 0x0000E7AF File Offset: 0x0000C9AF
		public override void ActivateOptions()
		{
			if (this.m_stringRegexToMatch != null)
			{
				this.m_regexToMatch = new Regex(this.m_stringRegexToMatch, RegexOptions.Compiled);
			}
		}

		/// <summary>
		/// <see cref="F:log4net.Filter.FilterDecision.Accept" /> when matching <see cref="P:log4net.Filter.StringMatchFilter.StringToMatch" /> or <see cref="P:log4net.Filter.StringMatchFilter.RegexToMatch" />
		/// </summary>
		/// <remarks>
		/// <para>
		/// The <see cref="P:log4net.Filter.StringMatchFilter.AcceptOnMatch" /> property is a flag that determines
		/// the behavior when a matching <see cref="T:log4net.Core.Level" /> is found. If the
		/// flag is set to true then the filter will <see cref="F:log4net.Filter.FilterDecision.Accept" /> the 
		/// logging event, otherwise it will <see cref="F:log4net.Filter.FilterDecision.Neutral" /> the event.
		/// </para>
		/// <para>
		/// The default is <c>true</c> i.e. to <see cref="F:log4net.Filter.FilterDecision.Accept" /> the event.
		/// </para>
		/// </remarks>
		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x0000E7CB File Offset: 0x0000C9CB
		// (set) Token: 0x0600047E RID: 1150 RVA: 0x0000E7D3 File Offset: 0x0000C9D3
		public bool AcceptOnMatch
		{
			get
			{
				return this.m_acceptOnMatch;
			}
			set
			{
				this.m_acceptOnMatch = value;
			}
		}

		/// <summary>
		/// Sets the static string to match
		/// </summary>
		/// <remarks>
		/// <para>
		/// The string that will be substring matched against
		/// the rendered message. If the message contains this
		/// string then the filter will match. If a match is found then
		/// the result depends on the value of <see cref="P:log4net.Filter.StringMatchFilter.AcceptOnMatch" />.
		/// </para>
		/// <para>
		/// One of <see cref="P:log4net.Filter.StringMatchFilter.StringToMatch" /> or <see cref="P:log4net.Filter.StringMatchFilter.RegexToMatch" />
		/// must be specified.
		/// </para>
		/// </remarks>
		// Token: 0x17000104 RID: 260
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x0000E7DC File Offset: 0x0000C9DC
		// (set) Token: 0x06000480 RID: 1152 RVA: 0x0000E7E4 File Offset: 0x0000C9E4
		public string StringToMatch
		{
			get
			{
				return this.m_stringToMatch;
			}
			set
			{
				this.m_stringToMatch = value;
			}
		}

		/// <summary>
		/// Sets the regular expression to match
		/// </summary>
		/// <remarks>
		/// <para>
		/// The regular expression pattern that will be matched against
		/// the rendered message. If the message matches this
		/// pattern then the filter will match. If a match is found then
		/// the result depends on the value of <see cref="P:log4net.Filter.StringMatchFilter.AcceptOnMatch" />.
		/// </para>
		/// <para>
		/// One of <see cref="P:log4net.Filter.StringMatchFilter.StringToMatch" /> or <see cref="P:log4net.Filter.StringMatchFilter.RegexToMatch" />
		/// must be specified.
		/// </para>
		/// </remarks>
		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x0000E7ED File Offset: 0x0000C9ED
		// (set) Token: 0x06000482 RID: 1154 RVA: 0x0000E7F5 File Offset: 0x0000C9F5
		public string RegexToMatch
		{
			get
			{
				return this.m_stringRegexToMatch;
			}
			set
			{
				this.m_stringRegexToMatch = value;
			}
		}

		/// <summary>
		/// Check if this filter should allow the event to be logged
		/// </summary>
		/// <param name="loggingEvent">the event being logged</param>
		/// <returns>see remarks</returns>
		/// <remarks>
		/// <para>
		/// The rendered message is matched against the <see cref="P:log4net.Filter.StringMatchFilter.StringToMatch" />.
		/// If the <see cref="P:log4net.Filter.StringMatchFilter.StringToMatch" /> occurs as a substring within
		/// the message then a match will have occurred. If no match occurs
		/// this function will return <see cref="F:log4net.Filter.FilterDecision.Neutral" />
		/// allowing other filters to check the event. If a match occurs then
		/// the value of <see cref="P:log4net.Filter.StringMatchFilter.AcceptOnMatch" /> is checked. If it is
		/// true then <see cref="F:log4net.Filter.FilterDecision.Accept" /> is returned otherwise
		/// <see cref="F:log4net.Filter.FilterDecision.Deny" /> is returned.
		/// </para>
		/// </remarks>
		// Token: 0x06000483 RID: 1155 RVA: 0x0000E800 File Offset: 0x0000CA00
		public override FilterDecision Decide(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			string renderedMessage = loggingEvent.RenderedMessage;
			if (renderedMessage == null || (this.m_stringToMatch == null && this.m_regexToMatch == null))
			{
				return FilterDecision.Neutral;
			}
			if (this.m_regexToMatch != null)
			{
				if (!this.m_regexToMatch.Match(renderedMessage).Success)
				{
					return FilterDecision.Neutral;
				}
				if (this.m_acceptOnMatch)
				{
					return FilterDecision.Accept;
				}
				return FilterDecision.Deny;
			}
			else
			{
				if (this.m_stringToMatch == null)
				{
					return FilterDecision.Neutral;
				}
				if (renderedMessage.IndexOf(this.m_stringToMatch) == -1)
				{
					return FilterDecision.Neutral;
				}
				if (this.m_acceptOnMatch)
				{
					return FilterDecision.Accept;
				}
				return FilterDecision.Deny;
			}
		}

		/// <summary>
		/// Flag to indicate the behavior when we have a match
		/// </summary>
		// Token: 0x040001EE RID: 494
		protected bool m_acceptOnMatch = true;

		/// <summary>
		/// The string to substring match against the message
		/// </summary>
		// Token: 0x040001EF RID: 495
		protected string m_stringToMatch;

		/// <summary>
		/// A string regex to match
		/// </summary>
		// Token: 0x040001F0 RID: 496
		protected string m_stringRegexToMatch;

		/// <summary>
		/// A regex object to match (generated from m_stringRegexToMatch)
		/// </summary>
		// Token: 0x040001F1 RID: 497
		protected Regex m_regexToMatch;
	}
}
