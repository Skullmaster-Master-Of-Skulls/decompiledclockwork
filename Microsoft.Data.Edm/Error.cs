using System;

namespace Microsoft.Data.Edm
{
	/// <summary>
	///    Strongly-typed and parameterized exception factory.
	/// </summary>
	// Token: 0x02000244 RID: 580
	internal static class Error
	{
		/// <summary>
		/// The exception that is thrown when a null reference (Nothing in Visual Basic) is passed to a method that does not accept it as a valid argument.
		/// </summary>
		// Token: 0x06000E54 RID: 3668 RVA: 0x0002C393 File Offset: 0x0002A593
		internal static Exception ArgumentNull(string paramName)
		{
			return new ArgumentNullException(paramName);
		}

		/// <summary>
		/// The exception that is thrown when the value of an argument is outside the allowable range of values as defined by the invoked method.
		/// </summary>
		// Token: 0x06000E55 RID: 3669 RVA: 0x0002C39B File Offset: 0x0002A59B
		internal static Exception ArgumentOutOfRange(string paramName)
		{
			return new ArgumentOutOfRangeException(paramName);
		}

		/// <summary>
		/// The exception that is thrown when the author has yet to implement the logic at this point in the program. This can act as an exception based TODO tag.
		/// </summary>
		// Token: 0x06000E56 RID: 3670 RVA: 0x0002C3A3 File Offset: 0x0002A5A3
		internal static Exception NotImplemented()
		{
			return new NotImplementedException();
		}

		/// <summary>
		/// The exception that is thrown when an invoked method is not supported, or when there is an attempt to read, seek, or write to a stream that does not support the invoked functionality. 
		/// </summary>
		// Token: 0x06000E57 RID: 3671 RVA: 0x0002C3AA File Offset: 0x0002A5AA
		internal static Exception NotSupported()
		{
			return new NotSupportedException();
		}
	}
}
