using System;
using System.Runtime.Serialization;

namespace System.Data
{
	/// <summary>Represents the exception that is thrown when errors are generated using ADO.NET components.</summary>
	// Token: 0x020000AD RID: 173
	[Serializable]
	public class DataException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataException" /> class with the specified serialization information and context.</summary>
		/// <param name="info">The data necessary to serialize or deserialize an object.</param>
		/// <param name="context">Description of the source and destination of the specified serialized stream.</param>
		// Token: 0x06000930 RID: 2352 RVA: 0x0005C2A8 File Offset: 0x0005B6A8
		protected DataException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataException" /> class. This is the default constructor.</summary>
		// Token: 0x06000931 RID: 2353 RVA: 0x0005C2C0 File Offset: 0x0005B6C0
		public DataException()
			: base(Res.GetString("DataSet_DefaultDataException"))
		{
			base.HResult = -2146232032;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataException" /> class with the specified string.</summary>
		/// <param name="s">The string to display when the exception is thrown.</param>
		// Token: 0x06000932 RID: 2354 RVA: 0x0005C2E8 File Offset: 0x0005B6E8
		public DataException(string s)
			: base(s)
		{
			base.HResult = -2146232032;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataException" /> class with the specified string and inner exception.</summary>
		/// <param name="s">The string to display when the exception is thrown.</param>
		/// <param name="innerException">A reference to an inner exception.</param>
		// Token: 0x06000933 RID: 2355 RVA: 0x0005C308 File Offset: 0x0005B708
		public DataException(string s, Exception innerException)
			: base(s, innerException)
		{
		}
	}
}
