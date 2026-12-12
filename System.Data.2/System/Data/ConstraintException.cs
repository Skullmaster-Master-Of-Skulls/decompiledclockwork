using System;
using System.Runtime.Serialization;

namespace System.Data
{
	/// <summary>Represents the exception that is thrown when attempting an action that violates a constraint.</summary>
	// Token: 0x020000AE RID: 174
	[Serializable]
	public class ConstraintException : DataException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.ConstraintException" /> class using the specified serialization and stream context.</summary>
		/// <param name="info">The data necessary to serialize or deserialize an object.</param>
		/// <param name="context">Description of the source and destination of the specified serialized stream.</param>
		// Token: 0x06000934 RID: 2356 RVA: 0x0005C320 File Offset: 0x0005B720
		protected ConstraintException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.ConstraintException" /> class. This is the default constructor.</summary>
		// Token: 0x06000935 RID: 2357 RVA: 0x0005C338 File Offset: 0x0005B738
		public ConstraintException()
			: base(Res.GetString("DataSet_DefaultConstraintException"))
		{
			base.HResult = -2146232022;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.ConstraintException" /> class with the specified string.</summary>
		/// <param name="s">The string to display when the exception is thrown.</param>
		// Token: 0x06000936 RID: 2358 RVA: 0x0005C360 File Offset: 0x0005B760
		public ConstraintException(string s)
			: base(s)
		{
			base.HResult = -2146232022;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.ConstraintException" /> class using the specified string and inner exception.</summary>
		/// <param name="message">The string to display when the exception is thrown.</param>
		/// <param name="innerException">Gets the <see langword="Exception" /> instance that caused the current exception.</param>
		// Token: 0x06000937 RID: 2359 RVA: 0x0005C380 File Offset: 0x0005B780
		public ConstraintException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2146232022;
		}
	}
}
