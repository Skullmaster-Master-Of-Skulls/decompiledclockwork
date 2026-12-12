using System;
using System.Globalization;
using System.Threading;

namespace System.Web.Services.Protocols
{
	// Token: 0x020000F1 RID: 241
	internal class ScalarFormatter
	{
		// Token: 0x0600080D RID: 2061 RVA: 0x000020FD File Offset: 0x000002FD
		private ScalarFormatter()
		{
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x0003BDBE File Offset: 0x00039FBE
		internal static string ToString(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			if (value is string)
			{
				return (string)value;
			}
			if (value.GetType().IsEnum)
			{
				return ScalarFormatter.EnumToString(value);
			}
			return Convert.ToString(value, CultureInfo.InvariantCulture);
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x0003BDF8 File Offset: 0x00039FF8
		internal static object FromString(string value, Type type)
		{
			object obj;
			try
			{
				if (type == typeof(string))
				{
					obj = value;
				}
				else if (type.IsEnum)
				{
					obj = ScalarFormatter.EnumFromString(value, type);
				}
				else
				{
					obj = Convert.ChangeType(value, type, CultureInfo.InvariantCulture);
				}
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
				{
					throw;
				}
				throw new ArgumentException(Res.GetString("WebChangeTypeFailed", new object[] { value, type.FullName }), "type", ex);
			}
			return obj;
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x0003BE94 File Offset: 0x0003A094
		private static object EnumFromString(string value, Type type)
		{
			return Enum.Parse(type, value);
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x0003BE9D File Offset: 0x0003A09D
		private static string EnumToString(object value)
		{
			return Enum.Format(value.GetType(), value, "G");
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x0003BEB0 File Offset: 0x0003A0B0
		internal static bool IsTypeSupported(Type type)
		{
			return type.IsEnum || type == typeof(int) || type == typeof(string) || type == typeof(long) || type == typeof(byte) || type == typeof(sbyte) || type == typeof(short) || type == typeof(bool) || type == typeof(char) || type == typeof(float) || type == typeof(decimal) || type == typeof(DateTime) || type == typeof(ushort) || type == typeof(uint) || type == typeof(ulong) || type == typeof(double);
		}
	}
}
