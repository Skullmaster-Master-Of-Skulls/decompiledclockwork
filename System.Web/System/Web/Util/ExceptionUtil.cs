using System;

namespace System.Web.Util
{
	// Token: 0x020001F8 RID: 504
	internal static class ExceptionUtil
	{
		// Token: 0x060018EC RID: 6380 RVA: 0x0004CB2A File Offset: 0x0004AD2A
		internal static ArgumentException ParameterInvalid(string parameter)
		{
			return new ArgumentException(SR.GetString("Parameter_Invalid", new object[] { parameter }), parameter);
		}

		// Token: 0x060018ED RID: 6381 RVA: 0x0004CB46 File Offset: 0x0004AD46
		internal static ArgumentException ParameterNullOrEmpty(string parameter)
		{
			return new ArgumentException(SR.GetString("Parameter_NullOrEmpty", new object[] { parameter }), parameter);
		}

		// Token: 0x060018EE RID: 6382 RVA: 0x0004CB62 File Offset: 0x0004AD62
		internal static ArgumentException PropertyInvalid(string property)
		{
			return new ArgumentException(SR.GetString("Property_Invalid", new object[] { property }), property);
		}

		// Token: 0x060018EF RID: 6383 RVA: 0x0004CB7E File Offset: 0x0004AD7E
		internal static ArgumentException PropertyNullOrEmpty(string property)
		{
			return new ArgumentException(SR.GetString("Property_NullOrEmpty", new object[] { property }), property);
		}

		// Token: 0x060018F0 RID: 6384 RVA: 0x0004CB9A File Offset: 0x0004AD9A
		internal static InvalidOperationException UnexpectedError(string methodName)
		{
			return new InvalidOperationException(SR.GetString("Unexpected_Error", new object[] { methodName }));
		}
	}
}
