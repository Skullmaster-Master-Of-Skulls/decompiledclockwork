using System;
using NLog.Common;
using NLog.Config;

namespace NLog.Targets.Wrappers
{
	/// <summary>
	/// Base class for targets wrap other (single) targets.
	/// </summary>
	// Token: 0x02000174 RID: 372
	public abstract class WrapperTargetBase : Target
	{
		/// <summary>
		/// Gets or sets the target that is wrapped by this target.
		/// </summary>
		/// <docgen category="General Options" order="11" />
		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000E00 RID: 3584 RVA: 0x00022078 File Offset: 0x00020278
		// (set) Token: 0x06000E01 RID: 3585 RVA: 0x00022080 File Offset: 0x00020280
		[RequiredParameter]
		public Target WrappedTarget { get; set; }

		/// <summary>
		/// Returns the text representation of the object. Used for diagnostics.
		/// </summary>
		/// <returns>A string that describes the target.</returns>
		// Token: 0x06000E02 RID: 3586 RVA: 0x0002208C File Offset: 0x0002028C
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				base.ToString(),
				"(",
				this.WrappedTarget,
				")"
			});
		}

		/// <summary>
		/// Flush any pending log messages (in case of asynchronous targets).
		/// </summary>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		// Token: 0x06000E03 RID: 3587 RVA: 0x000220C8 File Offset: 0x000202C8
		protected override void FlushAsync(AsyncContinuation asyncContinuation)
		{
			this.WrappedTarget.Flush(asyncContinuation);
		}

		/// <summary>
		/// Writes logging event to the log target. Must be overridden in inheriting
		/// classes.
		/// </summary>
		/// <param name="logEvent">Logging event to be written out.</param>
		// Token: 0x06000E04 RID: 3588 RVA: 0x000220D6 File Offset: 0x000202D6
		protected sealed override void Write(LogEventInfo logEvent)
		{
			throw new NotSupportedException("This target must not be invoked in a synchronous way.");
		}
	}
}
