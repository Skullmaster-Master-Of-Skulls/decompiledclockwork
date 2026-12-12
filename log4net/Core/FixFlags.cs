using System;

namespace log4net.Core
{
	/// <summary>
	/// Flags passed to the <see cref="P:log4net.Core.LoggingEvent.Fix" /> property
	/// </summary>
	/// <remarks>
	/// <para>
	/// Flags passed to the <see cref="P:log4net.Core.LoggingEvent.Fix" /> property
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x0200006F RID: 111
	[Flags]
	public enum FixFlags
	{
		/// <summary>
		/// Fix the MDC
		/// </summary>
		// Token: 0x040001A8 RID: 424
		[Obsolete("Replaced by composite Properties")]
		Mdc = 1,
		/// <summary>
		/// Fix the NDC
		/// </summary>
		// Token: 0x040001A9 RID: 425
		Ndc = 2,
		/// <summary>
		/// Fix the rendered message
		/// </summary>
		// Token: 0x040001AA RID: 426
		Message = 4,
		/// <summary>
		/// Fix the thread name
		/// </summary>
		// Token: 0x040001AB RID: 427
		ThreadName = 8,
		/// <summary>
		/// Fix the callers location information
		/// </summary>
		/// <remarks>
		/// CAUTION: Very slow to generate
		/// </remarks>
		// Token: 0x040001AC RID: 428
		LocationInfo = 16,
		/// <summary>
		/// Fix the callers windows user name
		/// </summary>
		/// <remarks>
		/// CAUTION: Slow to generate
		/// </remarks>
		// Token: 0x040001AD RID: 429
		UserName = 32,
		/// <summary>
		/// Fix the domain friendly name
		/// </summary>
		// Token: 0x040001AE RID: 430
		Domain = 64,
		/// <summary>
		/// Fix the callers principal name
		/// </summary>
		/// <remarks>
		/// CAUTION: May be slow to generate
		/// </remarks>
		// Token: 0x040001AF RID: 431
		Identity = 128,
		/// <summary>
		/// Fix the exception text
		/// </summary>
		// Token: 0x040001B0 RID: 432
		Exception = 256,
		/// <summary>
		/// Fix the event properties. Active properties must implement <see cref="T:log4net.Core.IFixingRequired" /> in order to be eligible for fixing.
		/// </summary>
		// Token: 0x040001B1 RID: 433
		Properties = 512,
		/// <summary>
		/// No fields fixed
		/// </summary>
		// Token: 0x040001B2 RID: 434
		None = 0,
		/// <summary>
		/// All fields fixed
		/// </summary>
		// Token: 0x040001B3 RID: 435
		All = 268435455,
		/// <summary>
		/// Partial fields fixed
		/// </summary>
		/// <remarks>
		/// <para>
		/// This set of partial fields gives good performance. The following fields are fixed:
		/// </para>
		/// <list type="bullet">
		/// <item><description><see cref="F:log4net.Core.FixFlags.Message" /></description></item>
		/// <item><description><see cref="F:log4net.Core.FixFlags.ThreadName" /></description></item>
		/// <item><description><see cref="F:log4net.Core.FixFlags.Exception" /></description></item>
		/// <item><description><see cref="F:log4net.Core.FixFlags.Domain" /></description></item>
		/// <item><description><see cref="F:log4net.Core.FixFlags.Properties" /></description></item>
		/// </list>
		/// </remarks>
		// Token: 0x040001B4 RID: 436
		Partial = 844
	}
}
