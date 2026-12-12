using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.Web.Services3.Design
{
	// Token: 0x02000108 RID: 264
	public abstract class PolicyAssertion
	{
		// Token: 0x060008AE RID: 2222
		public abstract SoapFilter CreateClientInputFilter(FilterCreationContext context);

		// Token: 0x060008AF RID: 2223
		public abstract SoapFilter CreateClientOutputFilter(FilterCreationContext context);

		// Token: 0x060008B0 RID: 2224
		public abstract SoapFilter CreateServiceInputFilter(FilterCreationContext context);

		// Token: 0x060008B1 RID: 2225
		public abstract SoapFilter CreateServiceOutputFilter(FilterCreationContext context);

		// Token: 0x060008B2 RID: 2226 RVA: 0x00024EA5 File Offset: 0x00023EA5
		public virtual void WriteXml(XmlWriter writer)
		{
			throw new NotImplementedException(SR.GetString("WSE2126"));
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x00024EB6 File Offset: 0x00023EB6
		public virtual void ReadXml(XmlReader reader, IDictionary<string, Type> extensions)
		{
			throw new NotImplementedException(SR.GetString("WSE2125"));
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x00024EC7 File Offset: 0x00023EC7
		public virtual IEnumerable<KeyValuePair<string, Type>> GetExtensions()
		{
			throw new NotImplementedException(SR.GetString("WSE2124"));
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x00024ED8 File Offset: 0x00023ED8
		internal PolicyAssertion DeepClone()
		{
			Policies policies = new Policies();
			policies["clone"] = new Policy(new PolicyAssertion[] { this });
			MemoryStream memoryStream = new MemoryStream();
			XmlWriter xmlWriter = new XmlTextWriter(memoryStream, Encoding.UTF8);
			policies.WriteXml(xmlWriter);
			xmlWriter.Flush();
			memoryStream.Seek(0L, SeekOrigin.Begin);
			policies = new Policies();
			policies.ReadXml(new XmlTextReader(memoryStream));
			return policies["clone"].Assertions[0];
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x00024F58 File Offset: 0x00023F58
		internal static T CreateExtensionInstance<T>(string name, IDictionary<string, Type> extensions) where T : class
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (extensions == null)
			{
				throw new ArgumentNullException("extensions");
			}
			if (!extensions.ContainsKey(name))
			{
				throw new FormatException(string.Format(CultureInfo.InvariantCulture, "Policy extension with name '{0}' is not registered.", new object[] { name }));
			}
			Type type = extensions[name];
			object obj = Activator.CreateInstance(type);
			if (obj == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, "Unable to instantiate policy extension of type {0}.", new object[] { type.AssemblyQualifiedName }));
			}
			T t = obj as T;
			if (t == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, "Type {0} does not derive from {1}", new object[]
				{
					type.AssemblyQualifiedName,
					typeof(T).AssemblyQualifiedName
				}));
			}
			return t;
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x00025038 File Offset: 0x00024038
		internal static bool TryGetAttribute<T>(XmlReader reader, string name, ref T value)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			string attribute = reader.GetAttribute(name);
			if (attribute == null || attribute.Length == 0)
			{
				return false;
			}
			if (typeof(T) == typeof(string))
			{
				value = (T)((object)attribute);
			}
			else if (value is bool)
			{
				if (string.Compare(attribute, "true", StringComparison.OrdinalIgnoreCase) == 0)
				{
					value = (T)((object)true);
				}
				else
				{
					if (string.Compare(attribute, "false", StringComparison.OrdinalIgnoreCase) != 0)
					{
						throw new FormatException(string.Format(CultureInfo.CurrentCulture, "Expected boolean attribute value of 'true' or 'false', but encountered '{0}'.", new object[] { attribute }));
					}
					value = (T)((object)false);
				}
			}
			else if (value is Enum)
			{
				value = (T)((object)Enum.Parse(typeof(T), attribute));
			}
			else
			{
				if (!(value is int))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, "Unsupported attribute type {0}", new object[] { typeof(T).FullName }));
				}
				value = (T)((object)int.Parse(attribute, CultureInfo.InvariantCulture));
			}
			return true;
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x00025198 File Offset: 0x00024198
		internal static void WriteAttribute<T>(XmlWriter writer, string name, T value)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			string text;
			if (typeof(T) == typeof(string))
			{
				text = (string)((object)value);
			}
			else if (value is bool)
			{
				text = (((bool)((object)value)) ? "true" : "false");
			}
			else if (value is Enum)
			{
				text = value.ToString();
			}
			else
			{
				if (!(value is int))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Unsupported attribute type {0}", new object[] { typeof(T).FullName }));
				}
				text = value.ToString();
			}
			writer.WriteAttributeString(name, text);
		}
	}
}
