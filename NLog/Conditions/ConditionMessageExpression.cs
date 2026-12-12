using System;

namespace NLog.Conditions
{
	/// <summary>
	/// Condition message expression (represented by the <b>message</b> keyword).
	/// </summary>
	// Token: 0x02000030 RID: 48
	internal sealed class ConditionMessageExpression : ConditionExpression
	{
		/// <summary>
		/// Returns a string representation of this expression.
		/// </summary>
		/// <returns>The '<b>message</b>' string.</returns>
		// Token: 0x060000CF RID: 207 RVA: 0x000035E2 File Offset: 0x000017E2
		public override string ToString()
		{
			return "message";
		}

		/// <summary>
		/// Evaluates to the logger message.
		/// </summary>
		/// <param name="context">Evaluation context.</param>
		/// <returns>The logger message.</returns>
		// Token: 0x060000D0 RID: 208 RVA: 0x000035E9 File Offset: 0x000017E9
		protected override object EvaluateNode(LogEventInfo context)
		{
			return context.FormattedMessage;
		}
	}
}
