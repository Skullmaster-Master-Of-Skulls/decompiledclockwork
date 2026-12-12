using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;

namespace Microsoft.Exchange.WebServices.Auth
{
	/// <summary>
	/// Struct that defines a localized string.
	/// </summary>
	// Token: 0x02000005 RID: 5
	[Serializable]
	internal struct LocalizedString : ISerializable, ILocalizedString, IFormattable, IEquatable<LocalizedString>
	{
		/// <summary>
		/// Initializes a new instance of the LocalizedString struct.
		/// </summary>
		/// <param name="id">The id of the localized string.</param>
		/// <param name="resourceManager">Resource Manager capable of loading the string.</param>
		/// <param name="inserts">Strings to be inserted in the message identified by Id.</param>
		// Token: 0x0600000A RID: 10 RVA: 0x000021B6 File Offset: 0x000003B6
		public LocalizedString(string id, ExchangeResourceManager resourceManager, params object[] inserts)
		{
			if (id == null)
			{
				throw new ArgumentNullException("id");
			}
			if (resourceManager == null)
			{
				throw new ArgumentNullException("resourceManager");
			}
			this.Id = id;
			this.ResourceManager = resourceManager;
			this.Inserts = ((inserts != null && inserts.Length > 0) ? inserts : null);
		}

		/// <summary>
		/// Initializes a new instance of the LocalizedString struct.
		/// Encapsulates a string in a LocalizedString.
		/// </summary>
		/// <remarks>
		/// While the rule of thumb says that an implicit conversion
		/// can be used when there's no loss of data, this is not the case 
		/// with this constructor. When going from string to LocalizedString
		/// we don't lose information but we don't gain information
		/// either. The usage pattern of LocalizedString asks that
		/// if a string is to be localizable it should always be
		/// transported around in a LocalizedString. If you are setting
		/// a LocalizedString from a string it is most likely
		/// that you lost data already, somewhere else. To flag this
		/// problem, instead of an implicit conversion we have a constructor
		/// to remind people that this is not your ideal situation. This way 
		/// we can also search for "new LocalizedString" in the code and 
		/// see where we're doing this and come up with a design where
		/// we will not lose the localization information until it's
		/// time to show the string to the user.
		/// Ideally, we would be able to remove all instances where we
		/// need this constructor, but then people would just create a 
		/// localized string "{0}", which would give us just about the 
		/// same thing with less perf.
		/// </remarks>
		/// <param name="value">
		/// String to encapsulate.
		/// Note that if value is null this creates a copy of 
		/// LocalizedString.Empty and ToString will return "", not null.
		/// This is intentional to avoid returning null from ToString().
		/// </param>
		// Token: 0x0600000B RID: 11 RVA: 0x000021F5 File Offset: 0x000003F5
		public LocalizedString(string value)
		{
			this.Id = value;
			this.Inserts = null;
			this.ResourceManager = null;
		}

		/// <summary>
		/// Initializes a new instance of the LocalizedString struct.
		/// Encapsulates a hardcoded formatting string and 
		/// its parameters as a LocalizedString.
		/// </summary>
		/// <param name="format">Formatting string.</param>
		/// <param name="inserts">Insert parameters.</param>
		/// <remarks>
		/// The formatting string is localized "as-is".
		/// This is used to append strings and other things like that.
		/// </remarks>
		// Token: 0x0600000C RID: 12 RVA: 0x0000220C File Offset: 0x0000040C
		private LocalizedString(string format, object[] inserts)
		{
			this.Id = format;
			this.Inserts = inserts;
			this.ResourceManager = null;
		}

		/// <summary>
		/// Initializes a new instance of the LocalizedString struct.
		/// Serialization-required constructor 
		/// </summary>
		/// <param name="info">Holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">Contains contextual information about the source or destination.</param>
		// Token: 0x0600000D RID: 13 RVA: 0x00002224 File Offset: 0x00000424
		private LocalizedString(SerializationInfo info, StreamingContext context)
		{
			this.Inserts = (object[])info.GetValue("inserts", typeof(object[]));
			this.ResourceManager = null;
			this.Id = null;
			try
			{
				string @string = info.GetString("baseName");
				string string2 = info.GetString("assemblyName");
				Assembly assembly = Assembly.Load(string2);
				this.ResourceManager = ExchangeResourceManager.GetResourceManager(@string, assembly);
				this.Id = info.GetString("id");
				if (this.ResourceManager.GetString(this.Id) == null)
				{
					this.ResourceManager = null;
				}
			}
			catch (SerializationException)
			{
				this.ResourceManager = null;
			}
			catch (FileNotFoundException)
			{
				this.ResourceManager = null;
			}
			catch (MissingManifestResourceException)
			{
				this.ResourceManager = null;
			}
			if (this.ResourceManager == null)
			{
				this.Id = info.GetString("fallback");
			}
		}

		/// <summary>
		/// Gets the object itself.
		/// </summary>
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002318 File Offset: 0x00000518
		LocalizedString ILocalizedString.LocalizedString
		{
			get
			{
				return this;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the string is empty.
		/// </summary>
		/// <remarks>
		/// This is slighly faster than comparing the string against LocalizedString.Empty.
		/// </remarks>
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00002320 File Offset: 0x00000520
		public bool IsEmpty
		{
			get
			{
				return null == this.Id;
			}
		}

		/// <summary>
		/// Gets a numeric Id identifying the localized string template without taking the inserts into consideration.
		/// </summary>
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000010 RID: 16 RVA: 0x0000232C File Offset: 0x0000052C
		public int BaseId
		{
			get
			{
				string text = ((this.ResourceManager != null) ? this.ResourceManager.BaseName : string.Empty) + this.Id;
				return text.GetHashCode();
			}
		}

		/// <summary>
		/// Compares both strings.
		/// </summary>
		/// <param name="s1">First string.</param>
		/// <param name="s2">Second string.</param>
		/// <returns>True if objects are equal.</returns>
		// Token: 0x06000011 RID: 17 RVA: 0x00002365 File Offset: 0x00000565
		public static bool operator ==(LocalizedString s1, LocalizedString s2)
		{
			return s1.Equals(s2);
		}

		/// <summary>
		/// Compares both strings.
		/// </summary>
		/// <param name="s1">First string.</param>
		/// <param name="s2">Second string.</param>
		/// <returns>True if objects are not equal.</returns>
		// Token: 0x06000012 RID: 18 RVA: 0x0000236F File Offset: 0x0000056F
		public static bool operator !=(LocalizedString s1, LocalizedString s2)
		{
			return !s1.Equals(s2);
		}

		/// <summary>
		/// Implicit conversion from a LocalizedString to a string.
		/// </summary>
		/// <param name="value">LocalizedString value to convert to a string.</param>
		/// <returns>The string localized in the CurrentCulture.</returns>
		/// <remarks>
		/// While the rule of thumb says that an implicit conversion
		/// should not loose data, this operator is an exception.
		/// The moment a LocalizedString becomes a string, we lose
		/// the localization information and we end up with the
		/// localized string in the current culture - from there
		/// we cannot go back to a fully localizable string.
		/// We allow that because the usage pattern of LocalizedString
		/// is so that by the time we convert a LocalizedString to
		/// a string we are about to show the string to the client.
		/// Most certainly we'll never import that string back
		/// into a LocalizedString again, so it really does not matter
		/// that we're loosing the information.
		/// </remarks>
		// Token: 0x06000013 RID: 19 RVA: 0x0000237C File Offset: 0x0000057C
		public static implicit operator string(LocalizedString value)
		{
			return value.ToString();
		}

		/// <summary>
		/// Joins objects in a localized string.
		/// </summary>
		/// <param name="separator">Separator between strings.</param>
		/// <param name="value">Array of objects to join as strings.</param>
		/// <returns>
		/// A LocalizedString that concatenates the given objects.
		/// </returns>
		// Token: 0x06000014 RID: 20 RVA: 0x0000238C File Offset: 0x0000058C
		public static LocalizedString Join(object separator, object[] value)
		{
			if (value == null || value.Length == 0)
			{
				return LocalizedString.Empty;
			}
			if (separator == null)
			{
				separator = string.Empty;
			}
			object[] array = new object[value.Length + 1];
			array[0] = separator;
			Array.Copy(value, 0, array, 1, value.Length);
			StringBuilder stringBuilder = new StringBuilder(6 * value.Length);
			stringBuilder.Append("{");
			for (int i = 1; i < value.Length; i++)
			{
				stringBuilder.Append(i);
				stringBuilder.Append("}{0}{");
			}
			stringBuilder.Append(value.Length + "}");
			return new LocalizedString(stringBuilder.ToString(), array);
		}

		/// <summary>
		/// Called when the object is serialized. 
		/// </summary>
		/// <remarks>
		/// When serializing the insert parameters we will replace any non-serializable object
		/// with its ToString() version or its ILocalizedString.LocalizedString property.
		/// </remarks>
		/// <param name="info">Holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">Contains contextual information about the source or destination.</param>
		// Token: 0x06000015 RID: 21 RVA: 0x0000242C File Offset: 0x0000062C
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			object[] array = null;
			if (this.Inserts != null && this.Inserts.Length > 0)
			{
				array = new object[this.Inserts.Length];
				for (int i = 0; i < this.Inserts.Length; i++)
				{
					object obj = this.Inserts[i];
					if (obj != null)
					{
						if (obj is ILocalizedString)
						{
							obj = ((ILocalizedString)obj).LocalizedString;
						}
						else if (!obj.GetType().IsSerializable && !(obj is ISerializable))
						{
							object obj2 = LocalizedString.TranslateObject(obj, CultureInfo.InvariantCulture);
							if (obj2 == obj)
							{
								obj = obj.ToString();
							}
							else
							{
								obj = obj2;
							}
						}
					}
					array[i] = obj;
				}
			}
			info.AddValue("inserts", array);
			if (this.ResourceManager != null)
			{
				info.AddValue("baseName", this.ResourceManager.BaseName);
				info.AddValue("assemblyName", this.ResourceManager.AssemblyName);
				info.AddValue("id", this.Id);
				info.AddValue("fallback", this.ResourceManager.GetString(this.Id, CultureInfo.InvariantCulture));
				return;
			}
			info.AddValue("fallback", this.Id);
		}

		/// <summary>
		/// Returns the string localized in the current UI culture.
		/// </summary>
		/// <returns>The localized string.</returns>
		// Token: 0x06000016 RID: 22 RVA: 0x00002551 File Offset: 0x00000751
		public override string ToString()
		{
			return ((IFormattable)this).ToString(null, null);
		}

		/// <summary>
		/// Returns the string localized in the given culture.
		/// </summary>
		/// <param name="formatProvider">
		/// The <see cref="T:System.IFormatProvider" /> to use to format the value or
		/// a <see langword="null" /> reference to obtain the format information 
		/// from the current UI culture. This parameter is usually a 
		/// <see cref="T:System.Globalization.CultureInfo" /> object.
		/// </param>
		/// <returns>The localized string.</returns>
		/// <remarks>
		/// Note that neutral cultures are unable to format
		/// strings that contain numeric or date/time insertion parameters.
		/// </remarks>
		// Token: 0x06000017 RID: 23 RVA: 0x00002565 File Offset: 0x00000765
		public string ToString(IFormatProvider formatProvider)
		{
			return ((IFormattable)this).ToString(null, formatProvider);
		}

		/// <summary>
		/// Returns the string localized in the given culture.
		/// </summary>
		/// <param name="format">
		/// The <see cref="T:System.String" /> specifying the format to use or 
		/// a <see langword="null" /> reference to use the default format 
		/// defined for the type of the <see cref="T:System.IFormattable" /> implementation. 
		/// This parameter is currently ignored.
		/// </param>
		/// <param name="formatProvider">
		/// The <see cref="T:System.IFormatProvider" /> to use to format the value or
		/// a <see langword="null" /> reference to obtain the format information 
		/// from the current UI culture. 
		/// If this parameter is a <see cref="T:System.Globalization.CultureInfo" /> the resulting
		/// string will be localized in the given culture otherwise the
		/// current UI culture will be used to load the string from the
		/// resource file.
		/// </param>
		/// <returns>The string localized in the given culture.</returns>
		// Token: 0x06000018 RID: 24 RVA: 0x0000257C File Offset: 0x0000077C
		string IFormattable.ToString(string format, IFormatProvider formatProvider)
		{
			if (this.IsEmpty)
			{
				return string.Empty;
			}
			format = ((this.ResourceManager != null) ? this.ResourceManager.GetString(this.Id, formatProvider as CultureInfo) : this.Id);
			if (this.Inserts != null && this.Inserts.Length > 0)
			{
				object[] array = new object[this.Inserts.Length];
				for (int i = 0; i < this.Inserts.Length; i++)
				{
					object obj = this.Inserts[i];
					if (obj is ILocalizedString)
					{
						obj = ((ILocalizedString)obj).LocalizedString;
					}
					else
					{
						obj = LocalizedString.TranslateObject(obj, formatProvider);
					}
					array[i] = obj;
				}
				return string.Format(formatProvider, format, array);
			}
			return format;
		}

		/// <summary>
		/// Returns a hash code based on the hash of the resource manager and the hash of the ID.
		/// </summary>
		/// <returns>Hash code of object.</returns>
		// Token: 0x06000019 RID: 25 RVA: 0x00002630 File Offset: 0x00000830
		public override int GetHashCode()
		{
			int num = ((this.Id != null) ? this.Id.GetHashCode() : 0);
			int num2 = ((this.ResourceManager != null) ? this.ResourceManager.GetHashCode() : 0);
			int num3 = num ^ num2;
			if (this.Inserts != null)
			{
				for (int i = 0; i < this.Inserts.Length; i++)
				{
					num3 = num3 ^ i ^ ((this.Inserts[i] != null) ? this.Inserts[i].GetHashCode() : 0);
				}
			}
			return num3;
		}

		/// <summary>
		/// Compares this string with another.
		/// </summary>
		/// <param name="obj">Object to compare</param>
		/// <returns>Returns true if objects are equal.</returns>
		// Token: 0x0600001A RID: 26 RVA: 0x000026AA File Offset: 0x000008AA
		public override bool Equals(object obj)
		{
			return obj is LocalizedString && this.Equals((LocalizedString)obj);
		}

		/// <summary>
		/// Compares this string with another.
		/// </summary>
		/// <param name="obj">Object to compare.</param>
		/// <returns>True if LocalizedString objects are equal.</returns>
		// Token: 0x0600001B RID: 27 RVA: 0x000026C4 File Offset: 0x000008C4
		public bool Equals(LocalizedString obj)
		{
			if (!string.Equals(this.Id, obj.Id, StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			if ((null != this.ResourceManager) ^ (null != obj.ResourceManager))
			{
				return false;
			}
			if (this.ResourceManager != null && !this.ResourceManager.Equals(obj.ResourceManager))
			{
				return false;
			}
			if ((null != this.Inserts) ^ (null != obj.Inserts))
			{
				return false;
			}
			if (this.Inserts != null && obj.Inserts != null)
			{
				if (this.Inserts.Length != obj.Inserts.Length)
				{
					return false;
				}
				for (int i = 0; i < this.Inserts.Length; i++)
				{
					if ((null != this.Inserts[i]) ^ (null != obj.Inserts[i]))
					{
						return false;
					}
					if (this.Inserts[i] != null && obj.Inserts[i] != null && !this.Inserts[i].Equals(obj.Inserts[i]))
					{
						return false;
					}
				}
			}
			return true;
		}

		/// <summary>
		/// Given an object that is not good for serialization or that
		/// returns an awful string in its ToString() this function
		/// will return one that we consider better for the user.
		/// </summary>
		/// <param name="badObject">Object that cannot be serialized</param>
		/// <param name="formatProvider">FormatProvider to use</param>
		/// <returns>A string or LocalizedString to represent the object.</returns>
		// Token: 0x0600001C RID: 28 RVA: 0x000027D0 File Offset: 0x000009D0
		private static object TranslateObject(object badObject, IFormatProvider formatProvider)
		{
			Exception ex = badObject as Exception;
			if (ex != null)
			{
				return ex.Message;
			}
			return badObject;
		}

		/// <summary>
		/// The one and only LocalizedString.Empty.
		/// </summary>
		// Token: 0x0400000B RID: 11
		public static readonly LocalizedString Empty = default(LocalizedString);

		/// <summary>
		/// The id of the localized string.
		/// </summary>
		/// <remarks>
		/// If we don't have a ResourceManager, this is
		/// the formating string we'll use in ToString().
		/// This can happen if we serialize the object and
		/// we are unable to reload the resource manager
		/// when deserializing.
		/// </remarks>
		// Token: 0x0400000C RID: 12
		private readonly string Id;

		/// <summary>
		/// Strings to be inserted in the message identified by Id.
		/// </summary>
		// Token: 0x0400000D RID: 13
		private readonly object[] Inserts;

		/// <summary>
		/// Resource Manager capable of loading the string.
		/// </summary>
		// Token: 0x0400000E RID: 14
		private readonly ExchangeResourceManager ResourceManager;
	}
}
