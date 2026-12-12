using System;
using System.Runtime.Serialization;

namespace System.Data
{
	/// <summary>Represents the exception that is thrown when a duplicate database object name is encountered during an add operation in a <see cref="T:System.Data.DataSet" /> -related object.</summary>
	// Token: 0x020000B0 RID: 176
	[Serializable]
	public class DuplicateNameException : DataException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DuplicateNameException" /> class with serialization information.</summary>
		/// <param name="info">The data that is required to serialize or deserialize an object.</param>
		/// <param name="context">Description of the source and destination of the specified serialized stream.</param>
		// Token: 0x0600093C RID: 2364 RVA: 0x0005C420 File Offset: 0x0005B820
		protected DuplicateNameException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DuplicateNameException" /> class.</summary>
		// Token: 0x0600093D RID: 2365 RVA: 0x0005C438 File Offset: 0x0005B838
		public DuplicateNameException()
			: base(Res.GetString("DataSet_DefaultDuplicateNameException"))
		{
			base.HResult = -2146232030;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DuplicateNameException" /> class with the specified string.</summary>
		/// <param name="s">The string to display when the exception is thrown.</param>
		// Token: 0x0600093E RID: 2366 RVA: 0x0005C460 File Offset: 0x0005B860
		public DuplicateNameException(string s)
			: base(s)
		{
			base.HResult = -2146232030;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DuplicateNameException" /> class with the specified string and exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="innerException">The exception that is the cause of the current exception, or a null reference (<see langword="Nothing" /> in Visual Basic) if no inner exception is specified.</param>
		// Token: 0x0600093F RID: 2367 RVA: 0x0005C480 File Offset: 0x0005B880
		public DuplicateNameException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2146232030;
		}
	}
}
