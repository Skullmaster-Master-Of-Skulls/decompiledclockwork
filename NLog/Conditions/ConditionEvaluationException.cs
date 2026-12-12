using System;
using System.Runtime.Serialization;

namespace NLog.Conditions
{
	/// <summary>
	/// Exception during evaluation of condition expression.
	/// </summary>
	// Token: 0x0200002B RID: 43
	[Serializable]
	public class ConditionEvaluationException : Exception
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Conditions.ConditionEvaluationException" /> class.
		/// </summary>
		// Token: 0x060000BB RID: 187 RVA: 0x0000350C File Offset: 0x0000170C
		public ConditionEvaluationException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Conditions.ConditionEvaluationException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		// Token: 0x060000BC RID: 188 RVA: 0x00003514 File Offset: 0x00001714
		public ConditionEvaluationException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Conditions.ConditionEvaluationException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="innerException">The inner exception.</param>
		// Token: 0x060000BD RID: 189 RVA: 0x0000351D File Offset: 0x0000171D
		public ConditionEvaluationException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Conditions.ConditionEvaluationException" /> class.
		/// </summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">
		/// The <paramref name="info" /> parameter is null.
		/// </exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">
		/// The class name is null or <see cref="P:System.Exception.HResult" /> is zero (0).
		/// </exception>
		// Token: 0x060000BE RID: 190 RVA: 0x00003527 File Offset: 0x00001727
		protected ConditionEvaluationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
