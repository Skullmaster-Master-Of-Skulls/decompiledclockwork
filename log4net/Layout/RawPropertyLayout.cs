using System;
using log4net.Core;

namespace log4net.Layout
{
	/// <summary>
	/// Extract the value of a property from the <see cref="T:log4net.Core.LoggingEvent" />
	/// </summary>
	/// <remarks>
	/// <para>
	/// Extract the value of a property from the <see cref="T:log4net.Core.LoggingEvent" />
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x020000AF RID: 175
	public class RawPropertyLayout : IRawLayout
	{
		/// <summary>
		/// The name of the value to lookup in the LoggingEvent Properties collection.
		/// </summary>
		/// <value>
		/// Value to lookup in the LoggingEvent Properties collection
		/// </value>
		/// <remarks>
		/// <para>
		/// String name of the property to lookup in the <see cref="T:log4net.Core.LoggingEvent" />.
		/// </para>
		/// </remarks>
		// Token: 0x17000117 RID: 279
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x0000FF6A File Offset: 0x0000E16A
		// (set) Token: 0x0600050C RID: 1292 RVA: 0x0000FF72 File Offset: 0x0000E172
		public string Key
		{
			get
			{
				return this.m_key;
			}
			set
			{
				this.m_key = value;
			}
		}

		/// <summary>
		/// Lookup the property for <see cref="P:log4net.Layout.RawPropertyLayout.Key" />
		/// </summary>
		/// <param name="loggingEvent">The event to format</param>
		/// <returns>returns property value</returns>
		/// <remarks>
		/// <para>
		/// Looks up and returns the object value of the property
		/// named <see cref="P:log4net.Layout.RawPropertyLayout.Key" />. If there is no property defined
		/// with than name then <c>null</c> will be returned.
		/// </para>
		/// </remarks>
		// Token: 0x0600050D RID: 1293 RVA: 0x0000FF7B File Offset: 0x0000E17B
		public virtual object Format(LoggingEvent loggingEvent)
		{
			return loggingEvent.LookupProperty(this.m_key);
		}

		// Token: 0x04000213 RID: 531
		private string m_key;
	}
}
