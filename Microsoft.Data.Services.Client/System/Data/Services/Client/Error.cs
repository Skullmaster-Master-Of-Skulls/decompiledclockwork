using System;
using System.Linq.Expressions;

namespace System.Data.Services.Client
{
	/// <summary>
	///    Strongly-typed and parameterized exception factory.
	/// </summary>
	/// <summary>
	///    Strongly-typed and parameterized exception factory.
	/// </summary>
	// Token: 0x02000111 RID: 273
	internal static class Error
	{
		/// <summary>
		/// create and trace new ArgumentException
		/// </summary>
		/// <param name="message">exception message</param>
		/// <param name="parameterName">parameter name in error</param>
		/// <returns>ArgumentException</returns>
		// Token: 0x060008EC RID: 2284 RVA: 0x00024C1C File Offset: 0x00022E1C
		internal static ArgumentException Argument(string message, string parameterName)
		{
			return Error.Trace<ArgumentException>(new ArgumentException(message, parameterName));
		}

		/// <summary>
		/// create and trace new InvalidOperationException
		/// </summary>
		/// <param name="message">exception message</param>
		/// <returns>InvalidOperationException</returns>
		// Token: 0x060008ED RID: 2285 RVA: 0x00024C2A File Offset: 0x00022E2A
		internal static InvalidOperationException InvalidOperation(string message)
		{
			return Error.Trace<InvalidOperationException>(new InvalidOperationException(message));
		}

		/// <summary>
		/// create and trace new InvalidOperationException
		/// </summary>
		/// <param name="message">exception message</param>
		/// <param name="innerException">innerException</param>
		/// <returns>InvalidOperationException</returns>
		// Token: 0x060008EE RID: 2286 RVA: 0x00024C37 File Offset: 0x00022E37
		internal static InvalidOperationException InvalidOperation(string message, Exception innerException)
		{
			return Error.Trace<InvalidOperationException>(new InvalidOperationException(message, innerException));
		}

		/// <summary>
		/// Create and trace a NotSupportedException with a message
		/// </summary>
		/// <param name="message">Message for the exception</param>
		/// <returns>NotSupportedException</returns>
		// Token: 0x060008EF RID: 2287 RVA: 0x00024C45 File Offset: 0x00022E45
		internal static NotSupportedException NotSupported(string message)
		{
			return Error.Trace<NotSupportedException>(new NotSupportedException(message));
		}

		/// <summary>
		/// create and throw a ThrowObjectDisposed with a type name
		/// </summary>
		/// <param name="type">type being thrown on</param>
		// Token: 0x060008F0 RID: 2288 RVA: 0x00024C52 File Offset: 0x00022E52
		internal static void ThrowObjectDisposed(Type type)
		{
			throw Error.Trace<ObjectDisposedException>(new ObjectDisposedException(type.ToString()));
		}

		/// <summary>
		/// create and trace a 
		/// </summary>
		/// <param name="errorCode">errorCode</param>
		/// <param name="message">message</param>
		/// <returns>InvalidOperationException</returns>
		// Token: 0x060008F1 RID: 2289 RVA: 0x00024C64 File Offset: 0x00022E64
		internal static InvalidOperationException HttpHeaderFailure(int errorCode, string message)
		{
			return Error.Trace<InvalidOperationException>(new InvalidOperationException(message));
		}

		/// <summary>method not supported</summary>
		/// <param name="m">method</param>
		/// <returns>exception to throw</returns>
		// Token: 0x060008F2 RID: 2290 RVA: 0x00024C71 File Offset: 0x00022E71
		internal static NotSupportedException MethodNotSupported(MethodCallExpression m)
		{
			return Error.NotSupported(Strings.ALinq_MethodNotSupported(m.Method.Name));
		}

		/// <summary>throw an exception because unexpected batch content was encounted</summary>
		/// <param name="value">internal error</param>
		// Token: 0x060008F3 RID: 2291 RVA: 0x00024C88 File Offset: 0x00022E88
		internal static void ThrowBatchUnexpectedContent(InternalError value)
		{
			throw Error.InvalidOperation(Strings.Batch_UnexpectedContent((int)value));
		}

		/// <summary>throw an exception because expected batch content was not encountered</summary>
		/// <param name="value">internal error</param>
		// Token: 0x060008F4 RID: 2292 RVA: 0x00024C9A File Offset: 0x00022E9A
		internal static void ThrowBatchExpectedResponse(InternalError value)
		{
			throw Error.InvalidOperation(Strings.Batch_ExpectedResponse((int)value));
		}

		/// <summary>unexpected xml when reading web responses</summary>
		/// <param name="value">internal error</param>
		/// <returns>exception to throw</returns>
		// Token: 0x060008F5 RID: 2293 RVA: 0x00024CAC File Offset: 0x00022EAC
		internal static InvalidOperationException InternalError(InternalError value)
		{
			return Error.InvalidOperation(Strings.Context_InternalError((int)value));
		}

		/// <summary>throw exception for unexpected xml when reading web responses</summary>
		/// <param name="value">internal error</param>
		// Token: 0x060008F6 RID: 2294 RVA: 0x00024CBE File Offset: 0x00022EBE
		internal static void ThrowInternalError(InternalError value)
		{
			throw Error.InternalError(value);
		}

		/// <summary>
		/// Trace the exception
		/// </summary>
		/// <typeparam name="T">type of the exception</typeparam>
		/// <param name="exception">exception object to trace</param>
		/// <returns>the exception parameter</returns>
		// Token: 0x060008F7 RID: 2295 RVA: 0x00024CC6 File Offset: 0x00022EC6
		private static T Trace<T>(T exception) where T : Exception
		{
			return exception;
		}

		/// <summary>
		/// The exception that is thrown when a null reference (Nothing in Visual Basic) is passed to a method that does not accept it as a valid argument.
		/// </summary>
		// Token: 0x060008F8 RID: 2296 RVA: 0x00024CC9 File Offset: 0x00022EC9
		internal static Exception ArgumentNull(string paramName)
		{
			return new ArgumentNullException(paramName);
		}

		/// <summary>
		/// The exception that is thrown when the value of an argument is outside the allowable range of values as defined by the invoked method.
		/// </summary>
		// Token: 0x060008F9 RID: 2297 RVA: 0x00024CD1 File Offset: 0x00022ED1
		internal static Exception ArgumentOutOfRange(string paramName)
		{
			return new ArgumentOutOfRangeException(paramName);
		}

		/// <summary>
		/// The exception that is thrown when the author has yet to implement the logic at this point in the program. This can act as an exception based TODO tag.
		/// </summary>
		// Token: 0x060008FA RID: 2298 RVA: 0x00024CD9 File Offset: 0x00022ED9
		internal static Exception NotImplemented()
		{
			return new NotImplementedException();
		}

		/// <summary>
		/// The exception that is thrown when an invoked method is not supported, or when there is an attempt to read, seek, or write to a stream that does not support the invoked functionality. 
		/// </summary>
		// Token: 0x060008FB RID: 2299 RVA: 0x00024CE0 File Offset: 0x00022EE0
		internal static Exception NotSupported()
		{
			return new NotSupportedException();
		}
	}
}
