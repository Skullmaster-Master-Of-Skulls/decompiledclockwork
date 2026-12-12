using System;
using System.Globalization;
using System.Text;

namespace System.Web.Services.Diagnostics
{
	// Token: 0x0200002A RID: 42
	internal class TraceMethod
	{
		// Token: 0x0600013D RID: 317 RVA: 0x000055F7 File Offset: 0x000037F7
		internal TraceMethod(object target, string name, params object[] args)
		{
			this.target = target;
			this.name = name;
			this.args = args;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00005614 File Offset: 0x00003814
		public override string ToString()
		{
			if (this.call == null)
			{
				this.call = TraceMethod.CallString(this.target, this.name, this.args);
			}
			return this.call;
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00005644 File Offset: 0x00003844
		internal static string CallString(object target, string method, params object[] args)
		{
			StringBuilder stringBuilder = new StringBuilder();
			TraceMethod.WriteObjectId(stringBuilder, target);
			stringBuilder.Append(':');
			stringBuilder.Append(':');
			stringBuilder.Append(method);
			stringBuilder.Append('(');
			for (int i = 0; i < args.Length; i++)
			{
				object obj = args[i];
				TraceMethod.WriteObjectId(stringBuilder, obj);
				if (obj != null)
				{
					stringBuilder.Append('=');
					TraceMethod.WriteValue(stringBuilder, obj);
				}
				if (i + 1 < args.Length)
				{
					stringBuilder.Append(',');
					stringBuilder.Append(' ');
				}
			}
			stringBuilder.Append(')');
			return stringBuilder.ToString();
		}

		// Token: 0x06000140 RID: 320 RVA: 0x000056D8 File Offset: 0x000038D8
		internal static string MethodId(object target, string method)
		{
			StringBuilder stringBuilder = new StringBuilder();
			TraceMethod.WriteObjectId(stringBuilder, target);
			stringBuilder.Append(':');
			stringBuilder.Append(':');
			stringBuilder.Append(method);
			return stringBuilder.ToString();
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00005714 File Offset: 0x00003914
		private static void WriteObjectId(StringBuilder sb, object o)
		{
			if (o == null)
			{
				sb.Append("(null)");
				return;
			}
			if (o is Type)
			{
				Type type = (Type)o;
				sb.Append(type.FullName);
				if (!type.IsAbstract || !type.IsSealed)
				{
					sb.Append('#');
					sb.Append(TraceMethod.HashString(o));
					return;
				}
			}
			else
			{
				sb.Append(o.GetType().FullName);
				sb.Append('#');
				sb.Append(TraceMethod.HashString(o));
			}
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0000579C File Offset: 0x0000399C
		private static void WriteValue(StringBuilder sb, object o)
		{
			if (o == null)
			{
				return;
			}
			if (o is string)
			{
				sb.Append('"');
				sb.Append(o);
				sb.Append('"');
				return;
			}
			Type type = o.GetType();
			if (type.IsArray)
			{
				sb.Append('[');
				sb.Append(((Array)o).Length);
				sb.Append(']');
				return;
			}
			string text = o.ToString();
			if (type.FullName == text)
			{
				sb.Append('.');
				sb.Append('.');
				return;
			}
			sb.Append(text);
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00005834 File Offset: 0x00003A34
		private static string HashString(object objectValue)
		{
			if (objectValue == null)
			{
				return "(null)";
			}
			return objectValue.GetHashCode().ToString(NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x04000246 RID: 582
		private object target;

		// Token: 0x04000247 RID: 583
		private string name;

		// Token: 0x04000248 RID: 584
		private object[] args;

		// Token: 0x04000249 RID: 585
		private string call;
	}
}
