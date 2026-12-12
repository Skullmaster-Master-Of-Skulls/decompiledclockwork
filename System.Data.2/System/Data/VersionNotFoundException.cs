using System;
using System.Runtime.Serialization;

namespace System.Data
{
	/// <summary>Represents the exception that is thrown when you try to return a version of a <see cref="T:System.Data.DataRow" /> that has been deleted.</summary>
	// Token: 0x020000B7 RID: 183
	[Serializable]
	public class VersionNotFoundException : DataException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.VersionNotFoundException" /> class with serialization information.</summary>
		/// <param name="info">The data that is required to serialize or deserialize an object.</param>
		/// <param name="context">Description of the source and destination of the specified serialized stream.</param>
		// Token: 0x06000958 RID: 2392 RVA: 0x0005C7A0 File Offset: 0x0005BBA0
		protected VersionNotFoundException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.VersionNotFoundException" /> class.</summary>
		// Token: 0x06000959 RID: 2393 RVA: 0x0005C7B8 File Offset: 0x0005BBB8
		public VersionNotFoundException()
			: base(Res.GetString("DataSet_DefaultVersionNotFoundException"))
		{
			base.HResult = -2146232023;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.VersionNotFoundException" /> class with the specified string.</summary>
		/// <param name="s">The string to display when the exception is thrown.</param>
		// Token: 0x0600095A RID: 2394 RVA: 0x0005C7E0 File Offset: 0x0005BBE0
		public VersionNotFoundException(string s)
			: base(s)
		{
			base.HResult = -2146232023;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.VersionNotFoundException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="innerException">The exception that is the cause of the current exception, or a null reference (<see langword="Nothing" /> in Visual Basic) if no inner exception is specified.</param>
		// Token: 0x0600095B RID: 2395 RVA: 0x0005C800 File Offset: 0x0005BC00
		public VersionNotFoundException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2146232023;
		}
	}
}
