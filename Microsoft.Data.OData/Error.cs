using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	///    Strongly-typed and parameterized exception factory.
	/// </summary>
	// Token: 0x020002B7 RID: 695
	internal static class Error
	{
		/// <summary>
		/// The exception that is thrown when a null reference (Nothing in Visual Basic) is passed to a method that does not accept it as a valid argument.
		/// </summary>
		// Token: 0x06001B70 RID: 7024 RVA: 0x0005BF9F File Offset: 0x0005A19F
		internal static Exception ArgumentNull(string paramName)
		{
			return new ArgumentNullException(paramName);
		}

		/// <summary>
		/// The exception that is thrown when the value of an argument is outside the allowable range of values as defined by the invoked method.
		/// </summary>
		// Token: 0x06001B71 RID: 7025 RVA: 0x0005BFA7 File Offset: 0x0005A1A7
		internal static Exception ArgumentOutOfRange(string paramName)
		{
			return new ArgumentOutOfRangeException(paramName);
		}

		/// <summary>
		/// The exception that is thrown when the author has yet to implement the logic at this point in the program. This can act as an exception based TODO tag.
		/// </summary>
		// Token: 0x06001B72 RID: 7026 RVA: 0x0005BFAF File Offset: 0x0005A1AF
		internal static Exception NotImplemented()
		{
			return new NotImplementedException();
		}

		/// <summary>
		/// The exception that is thrown when an invoked method is not supported, or when there is an attempt to read, seek, or write to a stream that does not support the invoked functionality. 
		/// </summary>
		// Token: 0x06001B73 RID: 7027 RVA: 0x0005BFB6 File Offset: 0x0005A1B6
		internal static Exception NotSupported()
		{
			return new NotSupportedException();
		}
	}
}
