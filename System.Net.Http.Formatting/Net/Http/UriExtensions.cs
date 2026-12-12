using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Net.Http.Formatting;
using System.Web.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace System.Net.Http
{
	/// <summary>Contains extension methods to allow strongly typed objects to be read from the query component of <see cref="T:System.Uri" /> instances. </summary>
	// Token: 0x02000073 RID: 115
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class UriExtensions
	{
		/// <summary>Parses the query portion of the specified URI.</summary>
		/// <returns>A  <see cref="T:System.Collections.Specialized.NameValueCollection" /> that contains the query parameters.</returns>
		/// <param name="address">The URI to parse.</param>
		// Token: 0x060003C1 RID: 961 RVA: 0x0000FB11 File Offset: 0x0000DD11
		public static NameValueCollection ParseQueryString(this Uri address)
		{
			if (address == null)
			{
				throw Error.ArgumentNull("address");
			}
			return new FormDataCollection(address).ReadAsNameValueCollection();
		}

		/// <summary>Reads HTML form URL encoded data provided in the <see cref="T:System.Uri" /> query component as a <see cref="T:Newtonsoft.Json.Linq.JObject" /> object.</summary>
		/// <returns>true if the query component can be read as <see cref="T:Newtonsoft.Json.Linq.JObject" />; otherwise false.</returns>
		/// <param name="address">The <see cref="T:System.Uri" /> instance from which to read.</param>
		/// <param name="value">An object to be initialized with this instance or null if the conversion cannot be performed.</param>
		// Token: 0x060003C2 RID: 962 RVA: 0x0000FB34 File Offset: 0x0000DD34
		public static bool TryReadQueryAsJson(this Uri address, out JObject value)
		{
			if (address == null)
			{
				throw Error.ArgumentNull("address");
			}
			IEnumerable<KeyValuePair<string, string>> enumerable = new FormDataCollection(address);
			return FormUrlEncodedJson.TryParse(enumerable, out value);
		}

		/// <summary>Reads HTML form URL encoded data provided in the URI query string as an object of a specified type.</summary>
		/// <returns>true if the query component of the URI can be read as the specified type; otherwise, false.</returns>
		/// <param name="address">The URI to read.</param>
		/// <param name="type">The type of object to read.</param>
		/// <param name="value">When this method returns, contains an object that is initialized from the query component of the URI. This parameter is treated as uninitialized.</param>
		// Token: 0x060003C3 RID: 963 RVA: 0x0000FB64 File Offset: 0x0000DD64
		public static bool TryReadQueryAs(this Uri address, Type type, out object value)
		{
			if (address == null)
			{
				throw Error.ArgumentNull("address");
			}
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			IEnumerable<KeyValuePair<string, string>> enumerable = new FormDataCollection(address);
			JObject jobject;
			if (FormUrlEncodedJson.TryParse(enumerable, out jobject))
			{
				using (JTokenReader jtokenReader = new JTokenReader(jobject))
				{
					value = new JsonSerializer().Deserialize(jtokenReader, type);
				}
				return true;
			}
			value = null;
			return false;
		}

		/// <summary>Reads HTML form URL encoded data provided in the URI query string as an object of a specified type.</summary>
		/// <returns>true if the query component of the URI can be read as the specified type; otherwise, false.</returns>
		/// <param name="address">The URI to read.</param>
		/// <param name="value">When this method returns, contains an object that is initialized from the query component of the URI. This parameter is treated as uninitialized.</param>
		/// <typeparam name="T">The type of object to read.</typeparam>
		// Token: 0x060003C4 RID: 964 RVA: 0x0000FBE4 File Offset: 0x0000DDE4
		public static bool TryReadQueryAs<T>(this Uri address, out T value)
		{
			if (address == null)
			{
				throw Error.ArgumentNull("address");
			}
			IEnumerable<KeyValuePair<string, string>> enumerable = new FormDataCollection(address);
			JObject jobject;
			if (FormUrlEncodedJson.TryParse(enumerable, out jobject))
			{
				value = jobject.ToObject<T>();
				return true;
			}
			value = default(T);
			return false;
		}
	}
}
