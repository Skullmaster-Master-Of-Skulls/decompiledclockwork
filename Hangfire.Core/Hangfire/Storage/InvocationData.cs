using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Threading;
using Hangfire.Common;
using Hangfire.Server;

namespace Hangfire.Storage
{
	// Token: 0x0200003E RID: 62
	public class InvocationData
	{
		// Token: 0x060001D6 RID: 470 RVA: 0x00006D00 File Offset: 0x00004F00
		public InvocationData(string type, string method, string parameterTypes, string arguments)
		{
			this.Type = type;
			this.Method = method;
			this.ParameterTypes = parameterTypes;
			this.Arguments = arguments;
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x00006D28 File Offset: 0x00004F28
		public string Type { get; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x00006D30 File Offset: 0x00004F30
		public string Method { get; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x00006D38 File Offset: 0x00004F38
		public string ParameterTypes { get; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001DA RID: 474 RVA: 0x00006D40 File Offset: 0x00004F40
		// (set) Token: 0x060001DB RID: 475 RVA: 0x00006D48 File Offset: 0x00004F48
		public string Arguments { get; set; }

		// Token: 0x060001DC RID: 476 RVA: 0x00006D54 File Offset: 0x00004F54
		public Job Deserialize()
		{
			Job job;
			try
			{
				Type type = global::System.Type.GetType(this.Type, true, true);
				Type[] array = JobHelper.FromJson<Type[]>(this.ParameterTypes);
				MethodInfo nonOpenMatchingMethod = type.GetNonOpenMatchingMethod(this.Method, array);
				if (nonOpenMatchingMethod == null)
				{
					throw new InvalidOperationException(string.Format("The type `{0}` does not contain a method with signature `{1}({2})`", type.FullName, this.Method, string.Join(", ", array.Select<Type, string>((Type x) => x.Name))));
				}
				string[] array2 = JobHelper.FromJson<string[]>(this.Arguments);
				object[] array3 = InvocationData.DeserializeArguments(nonOpenMatchingMethod, array2);
				job = new Job(type, nonOpenMatchingMethod, array3);
			}
			catch (Exception ex)
			{
				throw new JobLoadException("Could not load the job. See inner exception for the details.", ex);
			}
			return job;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00006E2C File Offset: 0x0000502C
		public static InvocationData Serialize(Job job)
		{
			return new InvocationData(job.Type.AssemblyQualifiedName, job.Method.Name, JobHelper.ToJson((from x in job.Method.GetParameters()
				select x.ParameterType).ToArray<Type>()), JobHelper.ToJson(InvocationData.SerializeArguments(job.Args)));
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00006EA4 File Offset: 0x000050A4
		internal static string[] SerializeArguments(IReadOnlyCollection<object> arguments)
		{
			List<string> list = new List<string>(arguments.Count);
			foreach (object obj in arguments)
			{
				string text;
				if (obj != null)
				{
					if (obj is DateTime)
					{
						text = ((DateTime)obj).ToString("o", CultureInfo.InvariantCulture);
					}
					else if (obj is CancellationToken)
					{
						text = null;
					}
					else
					{
						text = JobHelper.ToJson(obj);
					}
				}
				else
				{
					text = null;
				}
				list.Add(text);
			}
			return list.ToArray();
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00006F5C File Offset: 0x0000515C
		internal static object[] DeserializeArguments(MethodInfo methodInfo, string[] arguments)
		{
			ParameterInfo[] parameters = methodInfo.GetParameters();
			List<object> list = new List<object>(arguments.Length);
			for (int i = 0; i < parameters.Length; i++)
			{
				ParameterInfo parameterInfo = parameters[i];
				string text = arguments[i];
				object obj;
				if (CoreBackgroundJobPerformer.Substitutions.ContainsKey(parameterInfo.ParameterType))
				{
					obj = (parameterInfo.ParameterType.GetTypeInfo().IsValueType ? Activator.CreateInstance(parameterInfo.ParameterType) : null);
				}
				else
				{
					obj = InvocationData.DeserializeArgument(text, parameterInfo.ParameterType);
				}
				list.Add(obj);
			}
			return list.ToArray();
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00007000 File Offset: 0x00005200
		private static object DeserializeArgument(string argument, Type type)
		{
			object obj;
			try
			{
				obj = ((argument != null) ? JobHelper.FromJson(argument, type) : null);
			}
			catch (Exception ex)
			{
				DateTime dateTime;
				if (type == typeof(object))
				{
					obj = argument;
				}
				else if (InvocationData.ParseDateTimeArgument(argument, out dateTime))
				{
					obj = dateTime;
				}
				else
				{
					try
					{
						TypeConverter converter = TypeDescriptor.GetConverter(type);
						if (converter.GetType() == typeof(ReferenceConverter))
						{
							ExceptionDispatchInfo.Capture(ex).Throw();
							throw;
						}
						obj = converter.ConvertFromInvariantString(argument);
					}
					catch (Exception)
					{
						ExceptionDispatchInfo.Capture(ex).Throw();
						throw;
					}
				}
			}
			return obj;
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x000070C8 File Offset: 0x000052C8
		internal static bool ParseDateTimeArgument(string argument, out DateTime value)
		{
			DateTime dateTime;
			bool flag = DateTime.TryParseExact(argument, "MM/dd/yyyy HH:mm:ss.ffff", CultureInfo.CurrentCulture, DateTimeStyles.None, out dateTime);
			if (!flag)
			{
				flag = DateTime.TryParse(argument, null, DateTimeStyles.RoundtripKind, out dateTime);
			}
			value = dateTime;
			return flag;
		}
	}
}
