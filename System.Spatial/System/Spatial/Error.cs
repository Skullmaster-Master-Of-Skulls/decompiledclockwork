using System;

namespace System.Spatial
{
	/// <summary>
	///    Strongly-typed and parameterized exception factory.
	/// </summary>
	// Token: 0x0200008F RID: 143
	internal static class Error
	{
		/// <summary>
		/// The exception that is thrown when a null reference (Nothing in Visual Basic) is passed to a method that does not accept it as a valid argument.
		/// </summary>
		// Token: 0x060003AA RID: 938 RVA: 0x0000A027 File Offset: 0x00008227
		internal static Exception ArgumentNull(string paramName)
		{
			return new ArgumentNullException(paramName);
		}

		/// <summary>
		/// The exception that is thrown when the value of an argument is outside the allowable range of values as defined by the invoked method.
		/// </summary>
		// Token: 0x060003AB RID: 939 RVA: 0x0000A02F File Offset: 0x0000822F
		internal static Exception ArgumentOutOfRange(string paramName)
		{
			return new ArgumentOutOfRangeException(paramName);
		}

		/// <summary>
		/// The exception that is thrown when the author has yet to implement the logic at this point in the program. This can act as an exception based TODO tag.
		/// </summary>
		// Token: 0x060003AC RID: 940 RVA: 0x0000A037 File Offset: 0x00008237
		internal static Exception NotImplemented()
		{
			return new NotImplementedException();
		}

		/// <summary>
		/// The exception that is thrown when an invoked method is not supported, or when there is an attempt to read, seek, or write to a stream that does not support the invoked functionality. 
		/// </summary>
		// Token: 0x060003AD RID: 941 RVA: 0x0000A03E File Offset: 0x0000823E
		internal static Exception NotSupported()
		{
			return new NotSupportedException();
		}
	}
}
