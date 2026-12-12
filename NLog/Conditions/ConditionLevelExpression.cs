using System;

namespace NLog.Conditions
{
	/// <summary>
	/// Condition level expression (represented by the <b>level</b> keyword).
	/// </summary>
	// Token: 0x0200002D RID: 45
	internal sealed class ConditionLevelExpression : ConditionExpression
	{
		/// <summary>
		/// Returns a string representation of the expression.
		/// </summary>
		/// <returns>The '<b>level</b>' string.</returns>
		// Token: 0x060000C4 RID: 196 RVA: 0x0000356C File Offset: 0x0000176C
		public override string ToString()
		{
			return "level";
		}

		/// <summary>
		/// Evaluates to the current log level.
		/// </summary>
		/// <param name="context">Evaluation context. Ignored.</param>
		/// <returns>The <see cref="T:NLog.LogLevel" /> object representing current log level.</returns>
		// Token: 0x060000C5 RID: 197 RVA: 0x00003573 File Offset: 0x00001773
		protected override object EvaluateNode(LogEventInfo context)
		{
			return context.Level;
		}
	}
}
