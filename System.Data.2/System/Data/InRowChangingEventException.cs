using System;
using System.Runtime.Serialization;

namespace System.Data
{
	/// <summary>Represents the exception that is thrown when you call the <see cref="M:System.Data.DataRow.EndEdit" /> method within the <see cref="E:System.Data.DataTable.RowChanging" /> event.</summary>
	// Token: 0x020000B1 RID: 177
	[Serializable]
	public class InRowChangingEventException : DataException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.InRowChangingEventException" /> class with serialization information.</summary>
		/// <param name="info">The data that is required to serialize or deserialize an object.</param>
		/// <param name="context">Description of the source and destination of the specified serialized stream.</param>
		// Token: 0x06000940 RID: 2368 RVA: 0x0005C4A0 File Offset: 0x0005B8A0
		protected InRowChangingEventException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.InRowChangingEventException" /> class.</summary>
		// Token: 0x06000941 RID: 2369 RVA: 0x0005C4B8 File Offset: 0x0005B8B8
		public InRowChangingEventException()
			: base(Res.GetString("DataSet_DefaultInRowChangingEventException"))
		{
			base.HResult = -2146232029;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.InRowChangingEventException" /> class with the specified string.</summary>
		/// <param name="s">The string to display when the exception is thrown.</param>
		// Token: 0x06000942 RID: 2370 RVA: 0x0005C4E0 File Offset: 0x0005B8E0
		public InRowChangingEventException(string s)
			: base(s)
		{
			base.HResult = -2146232029;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.InRowChangingEventException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="innerException">The exception that is the cause of the current exception, or a null reference (<see langword="Nothing" /> in Visual Basic) if no inner exception is specified.</param>
		// Token: 0x06000943 RID: 2371 RVA: 0x0005C500 File Offset: 0x0005B900
		public InRowChangingEventException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2146232029;
		}
	}
}
