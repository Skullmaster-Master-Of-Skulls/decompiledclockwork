using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using Google.Apis.Logging;
using Google.Apis.Util;

namespace Google.Apis.Requests.Parameters
{
	/// <summary>
	/// Utility class for iterating on <see cref="T:Google.Apis.Util.RequestParameterAttribute" /> properties in a request object.
	/// </summary>
	// Token: 0x02000016 RID: 22
	public static class ParameterUtils
	{
		/// <summary>
		/// Creates a <see cref="T:System.Net.Http.FormUrlEncodedContent" /> with all the specified parameters in 
		/// the input request. It uses reflection to iterate over all properties with
		/// <see cref="T:Google.Apis.Util.RequestParameterAttribute" /> attribute.
		/// </summary>
		/// <param name="request">
		/// A request object which contains properties with 
		/// <see cref="T:Google.Apis.Util.RequestParameterAttribute" /> attribute. Those properties will be serialized
		/// to the returned <see cref="T:System.Net.Http.FormUrlEncodedContent" />.
		/// </param>
		/// <returns>
		/// A <see cref="T:System.Net.Http.FormUrlEncodedContent" /> which contains the all the given object required 
		/// values.
		/// </returns>
		// Token: 0x0600006E RID: 110 RVA: 0x00003140 File Offset: 0x00001340
		public static FormUrlEncodedContent CreateFormUrlEncodedContent(object request)
		{
			IList<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
			ParameterUtils.IterateParameters(request, delegate(RequestParameterType type, string name, object value)
			{
				list.Add(new KeyValuePair<string, string>(name, value.ToString()));
			});
			return new FormUrlEncodedContent(list);
		}

		/// <summary>
		/// Creates a parameter dictionary by using reflection to iterate over all properties with
		/// <see cref="T:Google.Apis.Util.RequestParameterAttribute" /> attribute.
		/// </summary>
		/// <param name="request">
		/// A request object which contains properties with 
		/// <see cref="T:Google.Apis.Util.RequestParameterAttribute" /> attribute. Those properties will be set
		/// in the output dictionary.
		/// </param>
		// Token: 0x0600006F RID: 111 RVA: 0x0000317C File Offset: 0x0000137C
		public static IDictionary<string, object> CreateParameterDictionary(object request)
		{
			Dictionary<string, object> dict = new Dictionary<string, object>();
			ParameterUtils.IterateParameters(request, delegate(RequestParameterType type, string name, object value)
			{
				dict.Add(name, value);
			});
			return dict;
		}

		/// <summary>
		/// Sets query parameters in the given builder with all all properties with the
		/// <see cref="T:Google.Apis.Util.RequestParameterAttribute" /> attribute.
		/// </summary>
		/// <param name="builder">The request builder</param>
		/// <param name="request">
		/// A request object which contains properties with 
		/// <see cref="T:Google.Apis.Util.RequestParameterAttribute" /> attribute. Those properties will be set in the 
		/// given request builder object
		/// </param>
		// Token: 0x06000070 RID: 112 RVA: 0x000031B4 File Offset: 0x000013B4
		public static void InitParameters(RequestBuilder builder, object request)
		{
			ParameterUtils.IterateParameters(request, delegate(RequestParameterType type, string name, object value)
			{
				builder.AddParameter(type, name, value.ToString());
			});
		}

		/// <summary>
		/// Iterates over all <see cref="T:Google.Apis.Util.RequestParameterAttribute" /> properties in the request
		/// object and invokes the specified action for each of them.
		/// </summary>
		/// <param name="request">A request object</param>
		/// <param name="action">An action to invoke which gets the parameter type, name and its value</param>
		// Token: 0x06000071 RID: 113 RVA: 0x000031E0 File Offset: 0x000013E0
		private static void IterateParameters(object request, Action<RequestParameterType, string, object> action)
		{
			foreach (PropertyInfo propertyInfo in request.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
			{
				RequestParameterAttribute requestParameterAttribute = propertyInfo.GetCustomAttributes(typeof(RequestParameterAttribute), false).FirstOrDefault<object>() as RequestParameterAttribute;
				if (requestParameterAttribute != null)
				{
					string text = requestParameterAttribute.Name ?? propertyInfo.Name.ToLower();
					Type propertyType = propertyInfo.PropertyType;
					object value = propertyInfo.GetValue(request, null);
					if (propertyType.GetTypeInfo().IsValueType || value != null)
					{
						if (requestParameterAttribute.Type == RequestParameterType.UserDefinedQueries)
						{
							if (typeof(IEnumerable<KeyValuePair<string, string>>).IsAssignableFrom(value.GetType()))
							{
								using (IEnumerator<KeyValuePair<string, string>> enumerator = ((IEnumerable<KeyValuePair<string, string>>)value).GetEnumerator())
								{
									while (enumerator.MoveNext())
									{
										KeyValuePair<string, string> keyValuePair = enumerator.Current;
										action(RequestParameterType.Query, keyValuePair.Key, keyValuePair.Value);
									}
									goto IL_0106;
								}
							}
							ParameterUtils.Logger.Warning("Parameter marked with RequestParameterType.UserDefinedQueries attribute was not of type IEnumerable<KeyValuePair<string, string>> and will be skipped.", new object[0]);
						}
						else
						{
							action(requestParameterAttribute.Type, text, value);
						}
					}
				}
				IL_0106:;
			}
		}

		// Token: 0x04000025 RID: 37
		private static readonly ILogger Logger = ApplicationContext.Logger.ForType(typeof(ParameterUtils));
	}
}
