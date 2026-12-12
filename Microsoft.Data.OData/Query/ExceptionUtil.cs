using System;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Helper class for throwing exceptions during URI parsing.
	/// </summary>
	// Token: 0x0200000F RID: 15
	internal static class ExceptionUtil
	{
		/// <summary>Creates a new "Resource Not Found" exception.</summary>
		/// <param name="identifier">segment identifier information for which resource was not found.</param>
		/// <returns>A new exception to indicate the requested resource cannot be found.</returns>
		// Token: 0x06000055 RID: 85 RVA: 0x00002EEB File Offset: 0x000010EB
		internal static ODataException CreateResourceNotFound(string identifier)
		{
			return ExceptionUtil.ResourceNotFoundError(Strings.RequestUriProcessor_ResourceNotFound(identifier));
		}

		/// <summary>Creates a new "Resource Not Found" exception.</summary>
		/// <param name="errorMessage">Plain text error message for this exception.</param>
		/// <returns>A new exception to indicate the requested resource cannot be found.</returns>
		// Token: 0x06000056 RID: 86 RVA: 0x00002EF8 File Offset: 0x000010F8
		internal static ODataException ResourceNotFoundError(string errorMessage)
		{
			return new ODataUnrecognizedPathException(errorMessage);
		}

		/// <summary>Creates a new exception to indicate a syntax error.</summary>
		/// <returns>A new exception to indicate a syntax error.</returns>
		// Token: 0x06000057 RID: 87 RVA: 0x00002F00 File Offset: 0x00001100
		internal static ODataException CreateSyntaxError()
		{
			return ExceptionUtil.CreateBadRequestError(Strings.RequestUriProcessor_SyntaxError);
		}

		/// <summary>
		/// Creates a new exception to indicate BadRequest error.
		/// </summary>
		/// <param name="message">Plain text error message for this exception.</param>
		/// <returns>A new exception to indicate a bad request error.</returns>
		// Token: 0x06000058 RID: 88 RVA: 0x00002F0C File Offset: 0x0000110C
		internal static ODataException CreateBadRequestError(string message)
		{
			return new ODataException(message);
		}

		/// <summary>Checks the specific value for syntax validity.</summary>
		/// <param name="valid">Whether syntax is valid.</param>
		/// <remarks>This helper method is used to keep syntax check code more terse.</remarks>
		// Token: 0x06000059 RID: 89 RVA: 0x00002F14 File Offset: 0x00001114
		internal static void ThrowSyntaxErrorIfNotValid(bool valid)
		{
			if (!valid)
			{
				throw ExceptionUtil.CreateSyntaxError();
			}
		}

		/// <summary>Checks the specifid value for syntax validity.</summary>
		/// <param name="resourceExists">Whether syntax is valid.</param>
		/// <param name="identifier">segment indentifier for which the resource was null.</param>
		/// <remarks>This helper method is used to keep syntax check code more terse.</remarks>
		// Token: 0x0600005A RID: 90 RVA: 0x00002F1F File Offset: 0x0000111F
		internal static void ThrowIfResourceDoesNotExist(bool resourceExists, string identifier)
		{
			if (!resourceExists)
			{
				throw ExceptionUtil.CreateResourceNotFound(identifier);
			}
		}
	}
}
