using System;
using System.Runtime.Serialization;

namespace System.Data
{
	/// <summary>Represents the exception that is thrown when you try to insert a null value into a column where <see cref="P:System.Data.DataColumn.AllowDBNull" /> is set to <see langword="false" />.</summary>
	// Token: 0x020000B4 RID: 180
	[Serializable]
	public class NoNullAllowedException : DataException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.NoNullAllowedException" /> class with serialization information.</summary>
		/// <param name="info">The data that is required to serialize or deserialize an object.</param>
		/// <param name="context">Description of the source and destination of the specified serialized stream.</param>
		// Token: 0x0600094C RID: 2380 RVA: 0x0005C620 File Offset: 0x0005BA20
		protected NoNullAllowedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.NoNullAllowedException" /> class.</summary>
		// Token: 0x0600094D RID: 2381 RVA: 0x0005C638 File Offset: 0x0005BA38
		public NoNullAllowedException()
			: base(Res.GetString("DataSet_DefaultNoNullAllowedException"))
		{
			base.HResult = -2146232026;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.NoNullAllowedException" /> class with the specified string.</summary>
		/// <param name="s">The string to display when the exception is thrown.</param>
		// Token: 0x0600094E RID: 2382 RVA: 0x0005C660 File Offset: 0x0005BA60
		public NoNullAllowedException(string s)
			: base(s)
		{
			base.HResult = -2146232026;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.NoNullAllowedException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="innerException">The exception that is the cause of the current exception, or a null reference (<see langword="Nothing" /> in Visual Basic) if no inner exception is specified.</param>
		// Token: 0x0600094F RID: 2383 RVA: 0x0005C680 File Offset: 0x0005BA80
		public NoNullAllowedException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2146232026;
		}
	}
}
