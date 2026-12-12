using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an entry in the MapiTypeConverter map.
	/// </summary>
	// Token: 0x0200029F RID: 671
	internal class MapiTypeConverterMapEntry
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.MapiTypeConverterMapEntry" /> class.
		/// </summary>
		/// <param name="type">The type.</param>
		/// <remarks>
		/// By default, converting a type to string is done by calling value.ToString. Instances
		/// can override this behavior.
		/// By default, converting a string to the appropriate value type is done by calling Convert.ChangeType
		/// Instances may override this behavior.
		/// </remarks>
		// Token: 0x060017AA RID: 6058 RVA: 0x000408C0 File Offset: 0x0003F8C0
		internal MapiTypeConverterMapEntry(Type type)
		{
			EwsUtilities.Assert(MapiTypeConverterMapEntry.defaultValueMap.Member.ContainsKey(type), "MapiTypeConverterMapEntry ctor", string.Format("No default value entry for type {0}", type.Name));
			this.Type = type;
			this.ConvertToString = (object o) => (string)Convert.ChangeType(o, typeof(string), CultureInfo.InvariantCulture);
			this.Parse = (string s) => Convert.ChangeType(s, type, CultureInfo.InvariantCulture);
		}

		/// <summary>
		/// Change value to a value of compatible type.
		/// </summary>
		/// <param name="value">The value.</param>
		/// <returns>New value.</returns>
		/// <remarks>
		/// The type of a simple value should match exactly or be convertible to the appropriate type. An 
		/// array value has to be a single dimension (rank), contain at least one value and contain 
		/// elements that exactly match the expected type. (We could relax this last requirement so that,
		/// for example, you could pass an array of Int32 that could be converted to an array of Double
		/// but that seems like overkill).
		/// </remarks>
		// Token: 0x060017AB RID: 6059 RVA: 0x0004095C File Offset: 0x0003F95C
		internal object ChangeType(object value)
		{
			if (this.IsArray)
			{
				this.ValidateValueAsArray(value);
				return value;
			}
			if (value.GetType() == this.Type)
			{
				return value;
			}
			object obj;
			try
			{
				obj = Convert.ChangeType(value, this.Type, CultureInfo.InvariantCulture);
			}
			catch (InvalidCastException ex)
			{
				throw new ArgumentException(string.Format(Strings.ValueOfTypeCannotBeConverted, value, value.GetType(), this.Type), ex);
			}
			return obj;
		}

		/// <summary>
		/// Converts a string to value consistent with type.
		/// </summary>
		/// <param name="stringValue">String to convert to a value.</param>
		/// <returns>Value.</returns>
		// Token: 0x060017AC RID: 6060 RVA: 0x000409D4 File Offset: 0x0003F9D4
		internal object ConvertToValue(string stringValue)
		{
			object obj;
			try
			{
				obj = this.Parse(stringValue);
			}
			catch (FormatException ex)
			{
				throw new ServiceXmlDeserializationException(string.Format(Strings.ValueCannotBeConverted, stringValue, this.Type), ex);
			}
			catch (InvalidCastException ex2)
			{
				throw new ServiceXmlDeserializationException(string.Format(Strings.ValueCannotBeConverted, stringValue, this.Type), ex2);
			}
			catch (OverflowException ex3)
			{
				throw new ServiceXmlDeserializationException(string.Format(Strings.ValueCannotBeConverted, stringValue, this.Type), ex3);
			}
			return obj;
		}

		/// <summary>
		/// Converts a string to value consistent with type (or uses the default value if the string is null or empty).
		/// </summary>
		/// <param name="stringValue">String to convert to a value.</param>
		/// <returns>Value.</returns>
		/// <remarks>For array types, this method is called for each array element.</remarks>
		// Token: 0x060017AD RID: 6061 RVA: 0x00040A74 File Offset: 0x0003FA74
		internal object ConvertToValueOrDefault(string stringValue)
		{
			if (!string.IsNullOrEmpty(stringValue))
			{
				return this.ConvertToValue(stringValue);
			}
			return this.DefaultValue;
		}

		/// <summary>
		/// Validates array value.
		/// </summary>
		/// <param name="value">The value.</param>
		// Token: 0x060017AE RID: 6062 RVA: 0x00040A8C File Offset: 0x0003FA8C
		private void ValidateValueAsArray(object value)
		{
			Array array = value as Array;
			if (array == null)
			{
				throw new ArgumentException(string.Format(Strings.IncompatibleTypeForArray, value.GetType(), this.Type));
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException(Strings.ArrayMustHaveSingleDimension);
			}
			if (array.Length == 0)
			{
				throw new ArgumentException(Strings.ArrayMustHaveAtLeastOneElement);
			}
			if (array.GetType().GetElementType() != this.Type)
			{
				throw new ArgumentException(string.Format(Strings.IncompatibleTypeForArray, value.GetType(), this.Type));
			}
		}

		/// <summary>
		/// Gets or sets the string parser.
		/// </summary>
		/// <remarks>For array types, this method is called for each array element.</remarks>
		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x060017AF RID: 6063 RVA: 0x00040B29 File Offset: 0x0003FB29
		// (set) Token: 0x060017B0 RID: 6064 RVA: 0x00040B31 File Offset: 0x0003FB31
		internal Func<string, object> Parse { get; set; }

		/// <summary>
		/// Gets or sets the string to object converter.
		/// </summary>
		/// <remarks>For array types, this method is called for each array element.</remarks>
		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x060017B1 RID: 6065 RVA: 0x00040B3A File Offset: 0x0003FB3A
		// (set) Token: 0x060017B2 RID: 6066 RVA: 0x00040B42 File Offset: 0x0003FB42
		internal Func<object, string> ConvertToString { get; set; }

		/// <summary>
		/// Gets or sets the type.
		/// </summary>
		/// <remarks>For array types, this is the type of an element.</remarks>
		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x060017B3 RID: 6067 RVA: 0x00040B4B File Offset: 0x0003FB4B
		// (set) Token: 0x060017B4 RID: 6068 RVA: 0x00040B53 File Offset: 0x0003FB53
		internal Type Type { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether this instance is array.
		/// </summary>
		/// <value><c>true</c> if this instance is array; otherwise, <c>false</c>.</value>
		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x060017B5 RID: 6069 RVA: 0x00040B5C File Offset: 0x0003FB5C
		// (set) Token: 0x060017B6 RID: 6070 RVA: 0x00040B64 File Offset: 0x0003FB64
		internal bool IsArray { get; set; }

		/// <summary>
		/// Gets the default value for the type.
		/// </summary>
		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x060017B7 RID: 6071 RVA: 0x00040B6D File Offset: 0x0003FB6D
		internal object DefaultValue
		{
			get
			{
				return MapiTypeConverterMapEntry.defaultValueMap.Member[this.Type];
			}
		}

		/// <summary>
		/// Map CLR types used for MAPI properties to matching default values.
		/// </summary>
		// Token: 0x04001373 RID: 4979
		private static LazyMember<Dictionary<Type, object>> defaultValueMap = new LazyMember<Dictionary<Type, object>>(() => new Dictionary<Type, object>
		{
			{
				typeof(bool),
				false
			},
			{
				typeof(byte[]),
				null
			},
			{
				typeof(short),
				0
			},
			{
				typeof(int),
				0
			},
			{
				typeof(long),
				0L
			},
			{
				typeof(float),
				0f
			},
			{
				typeof(double),
				0.0
			},
			{
				typeof(DateTime),
				DateTime.MinValue
			},
			{
				typeof(Guid),
				Guid.Empty
			},
			{
				typeof(string),
				null
			}
		});
	}
}
