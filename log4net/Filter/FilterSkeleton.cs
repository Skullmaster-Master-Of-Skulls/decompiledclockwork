using System;
using log4net.Core;

namespace log4net.Filter
{
	/// <summary>
	/// Subclass this type to implement customized logging event filtering
	/// </summary>
	/// <remarks>
	/// <para>
	/// Users should extend this class to implement customized logging
	/// event filtering. Note that <see cref="T:log4net.Repository.Hierarchy.Logger" /> and 
	/// <see cref="T:log4net.Appender.AppenderSkeleton" />, the parent class of all standard
	/// appenders, have built-in filtering rules. It is suggested that you
	/// first use and understand the built-in rules before rushing to write
	/// your own custom filters.
	/// </para>
	/// <para>
	/// This abstract class assumes and also imposes that filters be
	/// organized in a linear chain. The <see cref="M:log4net.Filter.FilterSkeleton.Decide(log4net.Core.LoggingEvent)" />
	/// method of each filter is called sequentially, in the order of their 
	/// addition to the chain.
	/// </para>
	/// <para>
	/// The <see cref="M:log4net.Filter.FilterSkeleton.Decide(log4net.Core.LoggingEvent)" /> method must return one
	/// of the integer constants <see cref="F:log4net.Filter.FilterDecision.Deny" />, 
	/// <see cref="F:log4net.Filter.FilterDecision.Neutral" /> or <see cref="F:log4net.Filter.FilterDecision.Accept" />.
	/// </para>
	/// <para>
	/// If the value <see cref="F:log4net.Filter.FilterDecision.Deny" /> is returned, then the log event is dropped 
	/// immediately without consulting with the remaining filters.
	/// </para>
	/// <para>
	/// If the value <see cref="F:log4net.Filter.FilterDecision.Neutral" /> is returned, then the next filter
	/// in the chain is consulted. If there are no more filters in the
	/// chain, then the log event is logged. Thus, in the presence of no
	/// filters, the default behavior is to log all logging events.
	/// </para>
	/// <para>
	/// If the value <see cref="F:log4net.Filter.FilterDecision.Accept" /> is returned, then the log
	/// event is logged without consulting the remaining filters.
	/// </para>
	/// <para>
	/// The philosophy of log4net filters is largely inspired from the
	/// Linux ipchains.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x02000080 RID: 128
	public abstract class FilterSkeleton : IFilter, IOptionHandler
	{
		/// <summary>
		/// Initialize the filter with the options set
		/// </summary>
		/// <remarks>
		/// <para>
		/// This is part of the <see cref="T:log4net.Core.IOptionHandler" /> delayed object
		/// activation scheme. The <see cref="M:log4net.Filter.FilterSkeleton.ActivateOptions" /> method must 
		/// be called on this object after the configuration properties have
		/// been set. Until <see cref="M:log4net.Filter.FilterSkeleton.ActivateOptions" /> is called this
		/// object is in an undefined state and must not be used. 
		/// </para>
		/// <para>
		/// If any of the configuration properties are modified then 
		/// <see cref="M:log4net.Filter.FilterSkeleton.ActivateOptions" /> must be called again.
		/// </para>
		/// <para>
		/// Typically filter's options become active immediately on set, 
		/// however this method must still be called. 
		/// </para>
		/// </remarks>
		// Token: 0x06000460 RID: 1120 RVA: 0x0000E5D7 File Offset: 0x0000C7D7
		public virtual void ActivateOptions()
		{
		}

		/// <summary>
		/// Decide if the <see cref="T:log4net.Core.LoggingEvent" /> should be logged through an appender.
		/// </summary>
		/// <param name="loggingEvent">The <see cref="T:log4net.Core.LoggingEvent" /> to decide upon</param>
		/// <returns>The decision of the filter</returns>
		/// <remarks>
		/// <para>
		/// If the decision is <see cref="F:log4net.Filter.FilterDecision.Deny" />, then the event will be
		/// dropped. If the decision is <see cref="F:log4net.Filter.FilterDecision.Neutral" />, then the next
		/// filter, if any, will be invoked. If the decision is <see cref="F:log4net.Filter.FilterDecision.Accept" /> then
		/// the event will be logged without consulting with other filters in
		/// the chain.
		/// </para>
		/// <para>
		/// This method is marked <c>abstract</c> and must be implemented
		/// in a subclass.
		/// </para>
		/// </remarks>
		// Token: 0x06000461 RID: 1121
		public abstract FilterDecision Decide(LoggingEvent loggingEvent);

		/// <summary>
		/// Property to get and set the next filter
		/// </summary>
		/// <value>
		/// The next filter in the chain
		/// </value>
		/// <remarks>
		/// <para>
		/// Filters are typically composed into chains. This property allows the next filter in 
		/// the chain to be accessed.
		/// </para>
		/// </remarks>
		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x0000E5D9 File Offset: 0x0000C7D9
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x0000E5E1 File Offset: 0x0000C7E1
		public IFilter Next
		{
			get
			{
				return this.m_next;
			}
			set
			{
				this.m_next = value;
			}
		}

		/// <summary>
		/// Points to the next filter in the filter chain.
		/// </summary>
		/// <remarks>
		/// <para>
		/// See <see cref="P:log4net.Filter.FilterSkeleton.Next" /> for more information.
		/// </para>
		/// </remarks>
		// Token: 0x040001E2 RID: 482
		private IFilter m_next;
	}
}
