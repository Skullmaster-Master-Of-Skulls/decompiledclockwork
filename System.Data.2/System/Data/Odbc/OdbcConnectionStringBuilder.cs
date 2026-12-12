using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Data.Common;
using System.Globalization;
using System.Reflection;

namespace System.Data.Odbc
{
	/// <summary>Provides a simple way to create and manage the contents of connection strings used by the <see cref="T:System.Data.Odbc.OdbcConnection" /> class.</summary>
	// Token: 0x02000296 RID: 662
	[TypeConverter(typeof(OdbcConnectionStringBuilder.OdbcConnectionStringBuilderConverter))]
	[DefaultProperty("Driver")]
	public sealed class OdbcConnectionStringBuilder : DbConnectionStringBuilder
	{
		// Token: 0x0600283F RID: 10303 RVA: 0x0010CEBC File Offset: 0x0010C2BC
		static OdbcConnectionStringBuilder()
		{
			string[] array = new string[] { null, "Driver" };
			array[0] = "Dsn";
			OdbcConnectionStringBuilder._validKeywords = array;
			OdbcConnectionStringBuilder._keywords = new Dictionary<string, OdbcConnectionStringBuilder.Keywords>(2, StringComparer.OrdinalIgnoreCase)
			{
				{
					"Driver",
					OdbcConnectionStringBuilder.Keywords.Driver
				},
				{
					"Dsn",
					OdbcConnectionStringBuilder.Keywords.Dsn
				}
			};
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Odbc.OdbcConnectionStringBuilder" /> class.</summary>
		// Token: 0x06002840 RID: 10304 RVA: 0x0010CF10 File Offset: 0x0010C310
		public OdbcConnectionStringBuilder()
			: this(null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Odbc.OdbcConnectionStringBuilder" /> class. The provided connection string provides the data for the instance's internal connection information.</summary>
		/// <param name="connectionString">The basis for the object's internal connection information. Parsed into key/value pairs.</param>
		/// <exception cref="T:System.ArgumentException">The connection string is incorrectly formatted (perhaps missing the required "=" within a key/value pair).</exception>
		// Token: 0x06002841 RID: 10305 RVA: 0x0010CF24 File Offset: 0x0010C324
		public OdbcConnectionStringBuilder(string connectionString)
			: base(true)
		{
			if (!ADP.IsEmpty(connectionString))
			{
				base.ConnectionString = connectionString;
			}
		}

		/// <summary>Gets or sets the value associated with the specified key. In C#, this property is the indexer.</summary>
		/// <param name="keyword">The key of the item to get or set.</param>
		/// <returns>The value associated with the specified key.</returns>
		/// <exception cref="T:System.ArgumentException">The connection string is incorrectly formatted (perhaps missing the required "=" within a key/value pair).</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="keyword" /> is a null reference (<see langword="Nothing" /> in Visual Basic).</exception>
		// Token: 0x1700068A RID: 1674
		public override object this[string keyword]
		{
			get
			{
				ADP.CheckArgumentNull(keyword, "keyword");
				OdbcConnectionStringBuilder.Keywords keywords;
				if (OdbcConnectionStringBuilder._keywords.TryGetValue(keyword, out keywords))
				{
					return this.GetAt(keywords);
				}
				return base[keyword];
			}
			set
			{
				ADP.CheckArgumentNull(keyword, "keyword");
				if (value == null)
				{
					this.Remove(keyword);
					return;
				}
				OdbcConnectionStringBuilder.Keywords keywords;
				if (!OdbcConnectionStringBuilder._keywords.TryGetValue(keyword, out keywords))
				{
					base[keyword] = value;
					base.ClearPropertyDescriptors();
					this._knownKeywords = null;
					return;
				}
				if (keywords == OdbcConnectionStringBuilder.Keywords.Dsn)
				{
					this.Dsn = OdbcConnectionStringBuilder.ConvertToString(value);
					return;
				}
				if (keywords == OdbcConnectionStringBuilder.Keywords.Driver)
				{
					this.Driver = OdbcConnectionStringBuilder.ConvertToString(value);
					return;
				}
				throw ADP.KeywordNotSupported(keyword);
			}
		}

		/// <summary>Gets or sets the name of the ODBC driver associated with the connection.</summary>
		/// <returns>The value of the <see cref="P:System.Data.Odbc.OdbcConnectionStringBuilder.Driver" /> property, or <see langword="String.Empty" /> if none has been supplied.</returns>
		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x06002844 RID: 10308 RVA: 0x0010D008 File Offset: 0x0010C408
		// (set) Token: 0x06002845 RID: 10309 RVA: 0x0010D01C File Offset: 0x0010C41C
		[RefreshProperties(RefreshProperties.All)]
		[ResDescription("DbConnectionString_Driver")]
		[ResCategory("DataCategory_Source")]
		[DisplayName("Driver")]
		public string Driver
		{
			get
			{
				return this._driver;
			}
			set
			{
				this.SetValue("Driver", value);
				this._driver = value;
			}
		}

		/// <summary>Gets or sets the name of the data source name (DSN) associated with the connection.</summary>
		/// <returns>The value of the <see cref="P:System.Data.Odbc.OdbcConnectionStringBuilder.Dsn" /> property, or <see langword="String.Empty" /> if none has been supplied.</returns>
		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06002846 RID: 10310 RVA: 0x0010D03C File Offset: 0x0010C43C
		// (set) Token: 0x06002847 RID: 10311 RVA: 0x0010D050 File Offset: 0x0010C450
		[ResCategory("DataCategory_NamedConnectionString")]
		[ResDescription("DbConnectionString_DSN")]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Dsn")]
		public string Dsn
		{
			get
			{
				return this._dsn;
			}
			set
			{
				this.SetValue("Dsn", value);
				this._dsn = value;
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.ICollection" /> that contains the keys in the <see cref="T:System.Data.Odbc.OdbcConnectionStringBuilder" />.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> that contains the keys in the <see cref="T:System.Data.Odbc.OdbcConnectionStringBuilder" />.</returns>
		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06002848 RID: 10312 RVA: 0x0010D070 File Offset: 0x0010C470
		public override ICollection Keys
		{
			get
			{
				string[] array = this._knownKeywords;
				if (array == null)
				{
					array = OdbcConnectionStringBuilder._validKeywords;
					int num = 0;
					foreach (object obj in base.Keys)
					{
						string text = (string)obj;
						bool flag = true;
						foreach (string text2 in array)
						{
							if (text2 == text)
							{
								flag = false;
								break;
							}
						}
						if (flag)
						{
							num++;
						}
					}
					if (0 < num)
					{
						string[] array3 = new string[array.Length + num];
						array.CopyTo(array3, 0);
						int num2 = array.Length;
						foreach (object obj2 in base.Keys)
						{
							string text3 = (string)obj2;
							bool flag2 = true;
							foreach (string text4 in array)
							{
								if (text4 == text3)
								{
									flag2 = false;
									break;
								}
							}
							if (flag2)
							{
								array3[num2++] = text3;
							}
						}
						array = array3;
					}
					this._knownKeywords = array;
				}
				return new ReadOnlyCollection<string>(array);
			}
		}

		/// <summary>Clears the contents of the <see cref="T:System.Data.Odbc.OdbcConnectionStringBuilder" /> instance.</summary>
		// Token: 0x06002849 RID: 10313 RVA: 0x0010D1E0 File Offset: 0x0010C5E0
		public override void Clear()
		{
			base.Clear();
			for (int i = 0; i < OdbcConnectionStringBuilder._validKeywords.Length; i++)
			{
				this.Reset((OdbcConnectionStringBuilder.Keywords)i);
			}
			this._knownKeywords = OdbcConnectionStringBuilder._validKeywords;
		}

		/// <summary>Determines whether the <see cref="T:System.Data.Odbc.OdbcConnectionStringBuilder" /> contains a specific key.</summary>
		/// <param name="keyword">The key to locate in the <see cref="T:System.Data.Odbc.OdbcConnectionStringBuilder" />.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Data.Odbc.OdbcConnectionStringBuilder" /> contains an element that has the specified key; otherwise <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="keyword" /> is null (<see langword="Nothing" /> in Visual Basic).</exception>
		// Token: 0x0600284A RID: 10314 RVA: 0x0010D218 File Offset: 0x0010C618
		public override bool ContainsKey(string keyword)
		{
			ADP.CheckArgumentNull(keyword, "keyword");
			return OdbcConnectionStringBuilder._keywords.ContainsKey(keyword) || base.ContainsKey(keyword);
		}

		// Token: 0x0600284B RID: 10315 RVA: 0x0010D248 File Offset: 0x0010C648
		private static string ConvertToString(object value)
		{
			return DbConnectionStringBuilderUtil.ConvertToString(value);
		}

		// Token: 0x0600284C RID: 10316 RVA: 0x0010D25C File Offset: 0x0010C65C
		private object GetAt(OdbcConnectionStringBuilder.Keywords index)
		{
			if (index == OdbcConnectionStringBuilder.Keywords.Dsn)
			{
				return this.Dsn;
			}
			if (index == OdbcConnectionStringBuilder.Keywords.Driver)
			{
				return this.Driver;
			}
			throw ADP.KeywordNotSupported(OdbcConnectionStringBuilder._validKeywords[(int)index]);
		}

		/// <summary>Removes the entry with the specified key from the <see cref="T:System.Data.Odbc.OdbcConnectionStringBuilder" /> instance.</summary>
		/// <param name="keyword">The key of the key/value pair to be removed from the connection string in this <see cref="T:System.Data.Odbc.OdbcConnectionStringBuilder" />.</param>
		/// <returns>
		///   <see langword="true" /> if the key existed within the connection string and was removed; <see langword="false" /> if the key did not exist.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="keyword" /> is null (<see langword="Nothing" /> in Visual Basic).</exception>
		// Token: 0x0600284D RID: 10317 RVA: 0x0010D28C File Offset: 0x0010C68C
		public override bool Remove(string keyword)
		{
			ADP.CheckArgumentNull(keyword, "keyword");
			if (base.Remove(keyword))
			{
				OdbcConnectionStringBuilder.Keywords keywords;
				if (OdbcConnectionStringBuilder._keywords.TryGetValue(keyword, out keywords))
				{
					this.Reset(keywords);
				}
				else
				{
					base.ClearPropertyDescriptors();
					this._knownKeywords = null;
				}
				return true;
			}
			return false;
		}

		// Token: 0x0600284E RID: 10318 RVA: 0x0010D2D8 File Offset: 0x0010C6D8
		private void Reset(OdbcConnectionStringBuilder.Keywords index)
		{
			if (index == OdbcConnectionStringBuilder.Keywords.Dsn)
			{
				this._dsn = "";
				return;
			}
			if (index == OdbcConnectionStringBuilder.Keywords.Driver)
			{
				this._driver = "";
				return;
			}
			throw ADP.KeywordNotSupported(OdbcConnectionStringBuilder._validKeywords[(int)index]);
		}

		// Token: 0x0600284F RID: 10319 RVA: 0x0010D310 File Offset: 0x0010C710
		private void SetValue(string keyword, string value)
		{
			ADP.CheckArgumentNull(value, keyword);
			base[keyword] = value;
		}

		/// <summary>Retrieves a value corresponding to the supplied key from this <see cref="T:System.Data.Odbc.OdbcConnectionStringBuilder" />.</summary>
		/// <param name="keyword">The key of the item to retrieve.</param>
		/// <param name="value">The value corresponding to <paramref name="keyword" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="keyword" /> was found within the connection string; otherwise <see langword="false" />.</returns>
		// Token: 0x06002850 RID: 10320 RVA: 0x0010D32C File Offset: 0x0010C72C
		public override bool TryGetValue(string keyword, out object value)
		{
			ADP.CheckArgumentNull(keyword, "keyword");
			OdbcConnectionStringBuilder.Keywords keywords;
			if (OdbcConnectionStringBuilder._keywords.TryGetValue(keyword, out keywords))
			{
				value = this.GetAt(keywords);
				return true;
			}
			return base.TryGetValue(keyword, out value);
		}

		// Token: 0x04001A7E RID: 6782
		private static readonly string[] _validKeywords;

		// Token: 0x04001A7F RID: 6783
		private static readonly Dictionary<string, OdbcConnectionStringBuilder.Keywords> _keywords;

		// Token: 0x04001A80 RID: 6784
		private string[] _knownKeywords;

		// Token: 0x04001A81 RID: 6785
		private string _dsn = "";

		// Token: 0x04001A82 RID: 6786
		private string _driver = "";

		// Token: 0x0200041C RID: 1052
		private enum Keywords
		{
			// Token: 0x040022B9 RID: 8889
			Dsn,
			// Token: 0x040022BA RID: 8890
			Driver
		}

		// Token: 0x0200041D RID: 1053
		internal sealed class OdbcConnectionStringBuilderConverter : ExpandableObjectConverter
		{
			// Token: 0x060035E4 RID: 13796 RVA: 0x00147A00 File Offset: 0x00146E00
			public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
			{
				return typeof(InstanceDescriptor) == destinationType || base.CanConvertTo(context, destinationType);
			}

			// Token: 0x060035E5 RID: 13797 RVA: 0x00147A2C File Offset: 0x00146E2C
			public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
			{
				if (destinationType == null)
				{
					throw ADP.ArgumentNull("destinationType");
				}
				if (typeof(InstanceDescriptor) == destinationType)
				{
					OdbcConnectionStringBuilder odbcConnectionStringBuilder = value as OdbcConnectionStringBuilder;
					if (odbcConnectionStringBuilder != null)
					{
						return this.ConvertToInstanceDescriptor(odbcConnectionStringBuilder);
					}
				}
				return base.ConvertTo(context, culture, value, destinationType);
			}

			// Token: 0x060035E6 RID: 13798 RVA: 0x00147A80 File Offset: 0x00146E80
			private InstanceDescriptor ConvertToInstanceDescriptor(OdbcConnectionStringBuilder options)
			{
				Type[] array = new Type[] { typeof(string) };
				object[] array2 = new object[] { options.ConnectionString };
				ConstructorInfo constructor = typeof(OdbcConnectionStringBuilder).GetConstructor(array);
				return new InstanceDescriptor(constructor, array2);
			}
		}
	}
}
