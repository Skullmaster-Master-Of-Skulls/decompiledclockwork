using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Hangfire.Common;

namespace Hangfire.Dashboard
{
	// Token: 0x020000C2 RID: 194
	internal static class JobMethodCallRenderer
	{
		// Token: 0x0600051D RID: 1309 RVA: 0x0000DDA8 File Offset: 0x0000BFA8
		public static NonEscapedString Render(Job job)
		{
			if (job == null)
			{
				return new NonEscapedString("<em>Can not find the target method.</em>");
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(JobMethodCallRenderer.WrapKeyword("using"));
			stringBuilder.Append(" ");
			stringBuilder.Append(JobMethodCallRenderer.Encode(job.Type.Namespace));
			stringBuilder.Append(";");
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			string text = null;
			if (!job.Method.IsStatic)
			{
				text = JobMethodCallRenderer.GetNameWithoutGenericArity(job.Type);
				if (job.Type.GetTypeInfo().IsInterface && text[0] == 'I' && char.IsUpper(text[1]))
				{
					text = text.Substring(1);
				}
				text = char.ToLower(text[0]).ToString() + text.Substring(1);
				stringBuilder.Append(JobMethodCallRenderer.WrapKeyword("var"));
				stringBuilder.Append(string.Format(" {0} = Activate&lt;{1}&gt;();", JobMethodCallRenderer.Encode(text), JobMethodCallRenderer.WrapType(JobMethodCallRenderer.Encode(job.Type.ToGenericTypeString()))));
				stringBuilder.AppendLine();
			}
			if (job.Method.GetCustomAttribute<AsyncStateMachineAttribute>() != null)
			{
				stringBuilder.Append(string.Format("{0} ", JobMethodCallRenderer.WrapKeyword("await")));
			}
			stringBuilder.Append((!job.Method.IsStatic) ? JobMethodCallRenderer.Encode(text) : JobMethodCallRenderer.WrapType(JobMethodCallRenderer.Encode(job.Type.ToGenericTypeString())));
			stringBuilder.Append(".");
			stringBuilder.Append(JobMethodCallRenderer.Encode(job.Method.Name));
			if (job.Method.IsGenericMethod)
			{
				string[] array = (from x in job.Method.GetGenericArguments()
					select JobMethodCallRenderer.WrapType(x.Name)).ToArray<string>();
				stringBuilder.Append(string.Format("&lt;{0}&gt;", string.Join(", ", array)));
			}
			stringBuilder.Append("(");
			ParameterInfo[] parameters = job.Method.GetParameters();
			List<string> list = new List<string>(parameters.Length);
			int num = 0;
			for (int i = 0; i < parameters.Length; i++)
			{
				ParameterInfo parameterInfo = parameters[i];
				if (i < job.Arguments.Length)
				{
					string text2 = job.Arguments[i];
					if (text2 != null && text2.Length > 4096)
					{
						list.Add(JobMethodCallRenderer.Encode("<VALUE IS TOO BIG>"));
					}
					else
					{
						Type ienumerableGenericArgument = JobMethodCallRenderer.GetIEnumerableGenericArgument(parameterInfo.ParameterType);
						bool flag = true;
						object obj;
						try
						{
							obj = JobHelper.FromJson(text2, parameterInfo.ParameterType);
						}
						catch (Exception)
						{
							obj = text2;
							flag = false;
						}
						string text3;
						if (ienumerableGenericArgument == null || obj == null)
						{
							text3 = JobMethodCallRenderer.ArgumentRenderer.GetRenderer(parameterInfo.ParameterType).Render(flag, (obj != null) ? obj.ToString() : null, text2);
						}
						else
						{
							List<string> list2 = new List<string>();
							foreach (object obj2 in ((IEnumerable)obj))
							{
								JobMethodCallRenderer.ArgumentRenderer renderer = JobMethodCallRenderer.ArgumentRenderer.GetRenderer(ienumerableGenericArgument);
								list2.Add(renderer.Render(flag, (obj2 != null) ? obj2.ToString() : null, JobHelper.ToJson(obj2)));
							}
							text3 = string.Format("{0}{1} {{ {2} }}", JobMethodCallRenderer.WrapKeyword("new"), parameterInfo.ParameterType.IsArray ? " []" : "", string.Join(", ", list2));
						}
						list.Add(text3);
						num += text3.Length;
					}
				}
				else
				{
					list.Add(JobMethodCallRenderer.Encode("<NO VALUE>"));
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				ParameterInfo parameterInfo2 = parameters[j];
				string text4 = "top";
				string text5 = list[j];
				if (num > 100)
				{
					stringBuilder.AppendLine();
					stringBuilder.Append("    ");
					text4 = "left";
				}
				else if (j > 0)
				{
					stringBuilder.Append(" ");
				}
				stringBuilder.Append(string.Format("<span title=\"{0}\" data-placement=\"{1}\">", parameterInfo2.Name, text4));
				stringBuilder.Append(text5);
				stringBuilder.Append("</span>");
				if (j < list.Count - 1)
				{
					stringBuilder.Append(",");
				}
			}
			stringBuilder.Append(");");
			return new NonEscapedString(stringBuilder.ToString());
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x0000E2B0 File Offset: 0x0000C4B0
		private static string WrapIdentifier(string value)
		{
			return value;
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x0000E2B4 File Offset: 0x0000C4B4
		private static string WrapKeyword(string value)
		{
			return JobMethodCallRenderer.Span("keyword", value);
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x0000E2C4 File Offset: 0x0000C4C4
		private static string WrapType(string value)
		{
			return JobMethodCallRenderer.Span("type", value);
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x0000E2D4 File Offset: 0x0000C4D4
		private static string WrapString(string value)
		{
			return JobMethodCallRenderer.Span("string", value);
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x0000E2E4 File Offset: 0x0000C4E4
		private static string Span(string @class, string value)
		{
			return string.Format("<span class=\"{0}\">{1}</span>", @class, value);
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x0000E2F4 File Offset: 0x0000C4F4
		private static string Encode(string value)
		{
			return WebUtility.HtmlEncode(value);
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0000E2FC File Offset: 0x0000C4FC
		private static Type GetIEnumerableGenericArgument(Type type)
		{
			if (type == typeof(string))
			{
				return null;
			}
			return (from x in type.GetTypeInfo().ImplementedInterfaces
				where x.GetTypeInfo().IsGenericType && x.GetTypeInfo().GetGenericTypeDefinition() == typeof(IEnumerable<>)
				select x.GetTypeInfo().GetAllGenericArguments()[0]).FirstOrDefault<Type>();
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x0000E384 File Offset: 0x0000C584
		public static string GetNameWithoutGenericArity(Type t)
		{
			string name = t.Name;
			int num = name.IndexOf('`');
			if (num != -1)
			{
				return name.Substring(0, num);
			}
			return name;
		}

		// Token: 0x040001B1 RID: 433
		private const int MaxArgumentToRenderSize = 4096;

		// Token: 0x020001BC RID: 444
		private class ArgumentRenderer
		{
			// Token: 0x06000BFC RID: 3068 RVA: 0x000248F4 File Offset: 0x00022AF4
			private ArgumentRenderer()
			{
				this._enclosingString = "\"";
				this._valueRenderer = delegate(string value)
				{
					if (value != null)
					{
						return JobMethodCallRenderer.WrapString(value);
					}
					return JobMethodCallRenderer.WrapKeyword("null");
				};
			}

			// Token: 0x06000BFD RID: 3069 RVA: 0x00024930 File Offset: 0x00022B30
			public string Render(bool isJson, string deserializedValue, string rawValue)
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (this._deserializationType != null)
				{
					if (rawValue == null)
					{
						return JobMethodCallRenderer.WrapKeyword("null");
					}
					stringBuilder.Append(JobMethodCallRenderer.WrapIdentifier(isJson ? "FromJson" : "Deserialize"));
					stringBuilder.Append("&lt;").Append(JobMethodCallRenderer.WrapType(JobMethodCallRenderer.Encode(this._deserializationType.Name))).Append(JobMethodCallRenderer.WrapIdentifier("&gt;"))
						.Append("(");
					stringBuilder.Append(JobMethodCallRenderer.WrapString(JobMethodCallRenderer.Encode("\"" + rawValue.Replace("\"", "\\\"") + "\"")));
				}
				else
				{
					if (deserializedValue != null)
					{
						stringBuilder.Append(this._enclosingString);
					}
					stringBuilder.Append(this._valueRenderer(JobMethodCallRenderer.Encode(deserializedValue)));
					if (deserializedValue != null)
					{
						stringBuilder.Append(this._enclosingString);
					}
				}
				if (this._deserializationType != null)
				{
					stringBuilder.Append(")");
				}
				return stringBuilder.ToString();
			}

			// Token: 0x06000BFE RID: 3070 RVA: 0x00024A60 File Offset: 0x00022C60
			public static JobMethodCallRenderer.ArgumentRenderer GetRenderer(Type type)
			{
				if (type.GetTypeInfo().IsEnum)
				{
					return new JobMethodCallRenderer.ArgumentRenderer
					{
						_enclosingString = string.Empty,
						_valueRenderer = (string value) => string.Format("{0}.{1}", JobMethodCallRenderer.WrapType(type.Name), value)
					};
				}
				if (JobMethodCallRenderer.ArgumentRenderer.IsNumericType(type))
				{
					return new JobMethodCallRenderer.ArgumentRenderer
					{
						_enclosingString = string.Empty,
						_valueRenderer = new Func<string, string>(JobMethodCallRenderer.WrapIdentifier)
					};
				}
				if (type == typeof(bool))
				{
					JobMethodCallRenderer.ArgumentRenderer argumentRenderer = new JobMethodCallRenderer.ArgumentRenderer();
					argumentRenderer._valueRenderer = (string value) => JobMethodCallRenderer.WrapKeyword(value.ToLowerInvariant());
					argumentRenderer._enclosingString = string.Empty;
					return argumentRenderer;
				}
				if (type == typeof(char))
				{
					return new JobMethodCallRenderer.ArgumentRenderer
					{
						_enclosingString = "'"
					};
				}
				if (type == typeof(string) || type == typeof(object))
				{
					return new JobMethodCallRenderer.ArgumentRenderer
					{
						_enclosingString = "\""
					};
				}
				if (type == typeof(TimeSpan) || type == typeof(DateTime))
				{
					return new JobMethodCallRenderer.ArgumentRenderer
					{
						_enclosingString = string.Empty,
						_valueRenderer = (string value) => string.Format("{0}.Parse({1})", JobMethodCallRenderer.WrapType(type.Name), JobMethodCallRenderer.WrapString(string.Format("\"{0}\"", value)))
					};
				}
				if (type == typeof(CancellationToken))
				{
					JobMethodCallRenderer.ArgumentRenderer argumentRenderer2 = new JobMethodCallRenderer.ArgumentRenderer();
					argumentRenderer2._enclosingString = string.Empty;
					argumentRenderer2._valueRenderer = (string value) => string.Format("{0}.None", JobMethodCallRenderer.WrapType("CancellationToken"));
					return argumentRenderer2;
				}
				return new JobMethodCallRenderer.ArgumentRenderer
				{
					_deserializationType = type
				};
			}

			// Token: 0x06000BFF RID: 3071 RVA: 0x00024C68 File Offset: 0x00022E68
			private static bool IsNumericType(Type type)
			{
				if (type == null)
				{
					return false;
				}
				switch (type.GetTypeCode())
				{
				case TypeCode.Object:
					return JobMethodCallRenderer.ArgumentRenderer.IsNullableType(type) && JobMethodCallRenderer.ArgumentRenderer.IsNumericType(Nullable.GetUnderlyingType(type));
				case TypeCode.SByte:
				case TypeCode.Byte:
				case TypeCode.Int16:
				case TypeCode.UInt16:
				case TypeCode.Int32:
				case TypeCode.UInt32:
				case TypeCode.Int64:
				case TypeCode.UInt64:
				case TypeCode.Single:
				case TypeCode.Double:
				case TypeCode.Decimal:
					return true;
				}
				return false;
			}

			// Token: 0x06000C00 RID: 3072 RVA: 0x00024CF4 File Offset: 0x00022EF4
			private static bool IsNullableType(Type type)
			{
				return type.GetTypeInfo().IsGenericType && type.GetTypeInfo().GetGenericTypeDefinition() == typeof(Nullable<>);
			}

			// Token: 0x040003C6 RID: 966
			private string _enclosingString;

			// Token: 0x040003C7 RID: 967
			private Type _deserializationType;

			// Token: 0x040003C8 RID: 968
			private Func<string, string> _valueRenderer;
		}
	}
}
