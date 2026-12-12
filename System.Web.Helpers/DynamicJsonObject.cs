using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Globalization;
using System.Linq;
using System.Web.Helpers.Resources;

namespace System.Web.Helpers
{
	/// <summary>Represents a collection of values as a JavaScript-like object by using the capabilities of the Dynamic Language Runtime.</summary>
	// Token: 0x0200000F RID: 15
	public class DynamicJsonObject : DynamicObject
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Helpers.DynamicJsonObject" /> class using the specified field values.</summary>
		/// <param name="values">A dictionary of property names and values to add to the <see cref="T:System.Web.Helpers.DynamicJsonObject" /> instance as dynamic members.</param>
		// Token: 0x06000085 RID: 133 RVA: 0x00003BC8 File Offset: 0x00001DC8
		public DynamicJsonObject(IDictionary<string, object> values)
		{
			this._values = values.ToDictionary<KeyValuePair<string, object>, string, object>((KeyValuePair<string, object> p) => p.Key, (KeyValuePair<string, object> p) => Json.WrapObject(p.Value), StringComparer.OrdinalIgnoreCase);
		}

		/// <summary>Converts the <see cref="T:System.Web.Helpers.DynamicJsonObject" /> instance to a compatible type.</summary>
		/// <returns>true in all cases.</returns>
		/// <param name="binder">Provides information about the conversion operation.</param>
		/// <param name="result">When this method returns, contains the result of the type conversion operation. This parameter is passed uninitialized.</param>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Web.Helpers.DynamicJsonObject" /> instance could not be converted to the specified type.</exception>
		// Token: 0x06000086 RID: 134 RVA: 0x00003C28 File Offset: 0x00001E28
		public override bool TryConvert(ConvertBinder binder, out object result)
		{
			result = null;
			if (binder.Type.IsAssignableFrom(this._values.GetType()))
			{
				result = this._values;
				return true;
			}
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, HelpersResources.Json_UnableToConvertType, new object[] { binder.Type }));
		}

		/// <summary>Gets the value of a <see cref="T:System.Web.Helpers.DynamicJsonObject" /> field using the specified name.</summary>
		/// <returns>true in all cases.</returns>
		/// <param name="binder">Provides information about the get operation.</param>
		/// <param name="result">When this method returns, contains the value of the field, or null if the get operation was unsuccessful. This parameter is passed uninitialized.</param>
		// Token: 0x06000087 RID: 135 RVA: 0x00003C81 File Offset: 0x00001E81
		public override bool TryGetMember(GetMemberBinder binder, out object result)
		{
			result = this.GetValue(binder.Name);
			return true;
		}

		/// <summary>Sets the value of a <see cref="T:System.Web.Helpers.DynamicJsonObject" /> field using the specified name.</summary>
		/// <returns>true in all cases.</returns>
		/// <param name="binder">Provides information about the set operation.</param>
		/// <param name="value">The value to set the field to.</param>
		// Token: 0x06000088 RID: 136 RVA: 0x00003C92 File Offset: 0x00001E92
		public override bool TrySetMember(SetMemberBinder binder, object value)
		{
			this._values[binder.Name] = Json.WrapObject(value);
			return true;
		}

		/// <summary>Sets the value of a <see cref="T:System.Web.Helpers.DynamicJsonObject" /> field using the specified index.</summary>
		/// <returns>true in all cases.</returns>
		/// <param name="binder">Provides information about the indexed set operation.</param>
		/// <param name="indexes">An array that contains a single object that indexes the field by name. The object must be convertible to a string that specifies the name of the JSON field to return. If multiple indexes are specified, no field is changed or added.</param>
		/// <param name="value">The value to set the field to.</param>
		// Token: 0x06000089 RID: 137 RVA: 0x00003CAC File Offset: 0x00001EAC
		public override bool TrySetIndex(SetIndexBinder binder, object[] indexes, object value)
		{
			string key = DynamicJsonObject.GetKey(indexes);
			if (!string.IsNullOrEmpty(key))
			{
				this._values[key] = Json.WrapObject(value);
			}
			return true;
		}

		/// <summary>Gets the value of a <see cref="T:System.Web.Helpers.DynamicJsonObject" /> field using the specified index.</summary>
		/// <returns>true in all cases.</returns>
		/// <param name="binder">Provides information about the indexed get operation.</param>
		/// <param name="indexes">An array that contains a single object that indexes the field by name. The object must be convertible to a string that specifies the name of the JSON field to return. If multiple indexes are specified, <paramref name="result" /> contains null when this method returns.</param>
		/// <param name="result">When this method returns, contains the value of the indexed field, or null if the get operation was unsuccessful. This parameter is passed uninitialized.</param>
		// Token: 0x0600008A RID: 138 RVA: 0x00003CDC File Offset: 0x00001EDC
		public override bool TryGetIndex(GetIndexBinder binder, object[] indexes, out object result)
		{
			string key = DynamicJsonObject.GetKey(indexes);
			result = null;
			if (!string.IsNullOrEmpty(key))
			{
				result = this.GetValue(key);
			}
			return true;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00003D05 File Offset: 0x00001F05
		private static string GetKey(object[] indexes)
		{
			if (indexes.Length == 1)
			{
				return (string)indexes[0];
			}
			return null;
		}

		/// <summary>Returns a list that contains the name of all dynamic members (JSON fields) of the <see cref="T:System.Web.Helpers.DynamicJsonObject" /> instance.</summary>
		/// <returns>A list that contains the name of every dynamic member (JSON field).</returns>
		// Token: 0x0600008C RID: 140 RVA: 0x00003D17 File Offset: 0x00001F17
		public override IEnumerable<string> GetDynamicMemberNames()
		{
			return this._values.Keys;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00003D24 File Offset: 0x00001F24
		private object GetValue(string name)
		{
			object obj;
			if (this._values.TryGetValue(name, out obj))
			{
				return obj;
			}
			return null;
		}

		// Token: 0x0400002F RID: 47
		private readonly IDictionary<string, object> _values;
	}
}
