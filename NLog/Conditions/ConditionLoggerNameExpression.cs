using System;

namespace NLog.Conditions
{
	/// <summary>
	/// Condition logger name expression (represented by the <b>logger</b> keyword).
	/// </summary>
	// Token: 0x0200002F RID: 47
	internal sealed class ConditionLoggerNameExpression : ConditionExpression
	{
		/// <summary>
		/// Returns a string representation of this expression.
		/// </summary>
		/// <returns>A <b>logger</b> string.</returns>
		// Token: 0x060000CC RID: 204 RVA: 0x000035CB File Offset: 0x000017CB
		public override string ToString()
		{
			return "logger";
		}

		/// <summary>
		/// Evaluates to the logger name.
		/// </summary>
		/// <param name="context">Evaluation context.</param>
		/// <returns>The logger name.</returns>
		// Token: 0x060000CD RID: 205 RVA: 0x000035D2 File Offset: 0x000017D2
		protected override object EvaluateNode(LogEventInfo context)
		{
			return context.LoggerName;
		}
	}
}
