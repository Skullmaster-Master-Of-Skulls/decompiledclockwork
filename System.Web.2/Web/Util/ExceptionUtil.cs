using System;

namespace System.Web.Util
{
	// Token: 0x02000761 RID: 1889
	internal static class ExceptionUtil
	{
		// Token: 0x06005BE1 RID: 23521 RVA: 0x00170804 File Offset: 0x0016F804
		internal static ArgumentException ParameterInvalid(string parameter)
		{
			return new ArgumentException(SR.GetString("Parameter_Invalid", new object[] { parameter }), parameter);
		}

		// Token: 0x06005BE2 RID: 23522 RVA: 0x00170830 File Offset: 0x0016F830
		internal static ArgumentException ParameterNullOrEmpty(string parameter)
		{
			return new ArgumentException(SR.GetString("Parameter_NullOrEmpty", new object[] { parameter }), parameter);
		}

		// Token: 0x06005BE3 RID: 23523 RVA: 0x0017085C File Offset: 0x0016F85C
		internal static ArgumentException PropertyInvalid(string property)
		{
			return new ArgumentException(SR.GetString("Property_Invalid", new object[] { property }), property);
		}

		// Token: 0x06005BE4 RID: 23524 RVA: 0x00170888 File Offset: 0x0016F888
		internal static ArgumentException PropertyNullOrEmpty(string property)
		{
			return new ArgumentException(SR.GetString("Property_NullOrEmpty", new object[] { property }), property);
		}

		// Token: 0x06005BE5 RID: 23525 RVA: 0x001708B4 File Offset: 0x0016F8B4
		internal static InvalidOperationException UnexpectedError(string methodName)
		{
			return new InvalidOperationException(SR.GetString("Unexpected_Error", new object[] { methodName }));
		}
	}
}
