using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Microsoft.Web.Services3.Configuration;

namespace Microsoft.Web.Services3.Design
{
	// Token: 0x02000136 RID: 310
	public class Policies : IDictionary<string, Policy>, ICollection<KeyValuePair<string, Policy>>, IEnumerable<KeyValuePair<string, Policy>>, IEnumerable, IXmlSerializable
	{
		// Token: 0x17000222 RID: 546
		// (get) Token: 0x060009DF RID: 2527 RVA: 0x0002A93E File Offset: 0x0002993E
		public static Policies Default
		{
			get
			{
				if (Policies.defaultPolicies == null)
				{
					if (WebServicesConfiguration.PolicyConfiguration != null)
					{
						Policies.defaultPolicies = WebServicesConfiguration.PolicyConfiguration.GetPolicies();
					}
					else
					{
						Policies.defaultPolicies = new Policies();
					}
				}
				return Policies.defaultPolicies;
			}
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x0002A96E File Offset: 0x0002996E
		public Policies()
		{
			this.policies = new Dictionary<string, Policy>();
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x0002A981 File Offset: 0x00029981
		public void WriteXml(XmlWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			writer.WriteStartElement("policies");
			writer.WriteAttributeString("xmlns", Policies.PolicyNamespace);
			this.WriteExtensions(writer);
			this.WritePolicies(writer);
			writer.WriteEndElement();
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x0002A9C0 File Offset: 0x000299C0
		private void WriteExtensions(XmlWriter writer)
		{
			IDictionary<string, Type> dictionary = this.CollectExtensions();
			writer.WriteStartElement("extensions");
			foreach (string text in dictionary.Keys)
			{
				writer.WriteStartElement("extension");
				writer.WriteAttributeString("name", text);
				writer.WriteAttributeString("type", dictionary[text].AssemblyQualifiedName);
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x0002AA54 File Offset: 0x00029A54
		private IDictionary<string, Type> CollectExtensions()
		{
			Dictionary<string, Type> dictionary = new Dictionary<string, Type>();
			foreach (Policy policy in this.policies.Values)
			{
				foreach (PolicyAssertion policyAssertion in policy.Assertions)
				{
					IEnumerable<KeyValuePair<string, Type>> extensions = policyAssertion.GetExtensions();
					if (extensions != null)
					{
						foreach (KeyValuePair<string, Type> keyValuePair in extensions)
						{
							if (dictionary.ContainsKey(keyValuePair.Key) && dictionary[keyValuePair.Key] != keyValuePair.Value)
							{
								throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, "Two or more CLR types are bound to the same policy identifer '{0}'", new object[] { keyValuePair.Key }));
							}
							dictionary[keyValuePair.Key] = keyValuePair.Value;
						}
					}
				}
			}
			return dictionary;
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x0002AB9C File Offset: 0x00029B9C
		private void WritePolicies(XmlWriter writer)
		{
			foreach (string text in this.policies.Keys)
			{
				this.policies[text].WriteXml(writer, text);
			}
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x0002AC00 File Offset: 0x00029C00
		public void ReadXml(XmlReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			try
			{
				bool isEmptyElement = reader.IsEmptyElement;
				reader.ReadStartElement("policies");
				if (!isEmptyElement)
				{
					IDictionary<string, Type> dictionary = this.ReadExtensions(reader);
					this.ReadPolicies(reader, dictionary);
					reader.ReadEndElement();
				}
			}
			catch (Exception ex)
			{
				throw new FormatException("Failed parsing the policy document.", ex);
			}
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x0002AC68 File Offset: 0x00029C68
		private void ReadPolicies(XmlReader reader, IDictionary<string, Type> extensions)
		{
			while (reader.MoveToContent() == XmlNodeType.Element && reader.Name == "policy")
			{
				string text;
				Policy policy = Policy.ReadFrom(reader, extensions, out text);
				if (this.ContainsKey(text))
				{
					throw new FormatException(string.Format(CultureInfo.CurrentCulture, "Policy with name '{0}' is defined multiple times.", new object[] { text }));
				}
				this[text] = policy;
			}
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x0002ACD0 File Offset: 0x00029CD0
		private IDictionary<string, Type> ReadExtensions(XmlReader reader)
		{
			Dictionary<string, Type> dictionary = new Dictionary<string, Type>();
			reader.MoveToContent();
			if (reader.LocalName == "extensions")
			{
				bool isEmptyElement = reader.IsEmptyElement;
				reader.ReadStartElement("extensions");
				if (!isEmptyElement)
				{
					while (reader.MoveToContent() == XmlNodeType.Element && reader.Name == "extension")
					{
						string text = null;
						if (!PolicyAssertion.TryGetAttribute<string>(reader, "name", ref text))
						{
							throw new FormatException("All 'extension' elements in policy must specify 'name' attribute.");
						}
						string text2 = null;
						if (!PolicyAssertion.TryGetAttribute<string>(reader, "type", ref text2))
						{
							throw new FormatException("All 'extension' elements in policy must specify 'type' attribute.");
						}
						if (dictionary.ContainsKey(text))
						{
							throw new FormatException(string.Format(CultureInfo.CurrentCulture, "Policy extension with name '{0}' is defined multiple times.", new object[] { text }));
						}
						bool isEmptyElement2 = reader.IsEmptyElement;
						reader.ReadStartElement();
						if (!isEmptyElement2)
						{
							reader.ReadEndElement();
						}
						dictionary[text] = Type.GetType(text2, true, false);
					}
					reader.ReadEndElement();
				}
			}
			this.AddBuiltInExtensions(dictionary);
			return dictionary;
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x0002ADD4 File Offset: 0x00029DD4
		private void AddBuiltInExtensions(Dictionary<string, Type> extensions)
		{
			this.AddBuiltInExtension(extensions, "usernameForCertificateSecurity", typeof(UsernameForCertificateAssertion));
			this.AddBuiltInExtension(extensions, "usernameOverTransportSecurity", typeof(UsernameOverTransportAssertion));
			this.AddBuiltInExtension(extensions, "kerberosSecurity", typeof(KerberosAssertion));
			this.AddBuiltInExtension(extensions, "anonymousForCertificateSecurity", typeof(AnonymousForCertificateAssertion));
			this.AddBuiltInExtension(extensions, "mutualCertificate10Security", typeof(MutualCertificate10Assertion));
			this.AddBuiltInExtension(extensions, "mutualCertificate11Security", typeof(MutualCertificate11Assertion));
			this.AddBuiltInExtension(extensions, "authorization", typeof(AuthorizationAssertion));
			this.AddBuiltInExtension(extensions, "kerberos", typeof(KerberosTokenProvider));
			this.AddBuiltInExtension(extensions, "x509", typeof(X509TokenProvider));
			this.AddBuiltInExtension(extensions, "username", typeof(UsernameTokenProvider));
			this.AddBuiltInExtension(extensions, "requireSoapHeader", typeof(RequireSoapHeaderAssertion));
			this.AddBuiltInExtension(extensions, "requireActionHeader", typeof(RequireActionHeaderAssertion));
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x0002AEE9 File Offset: 0x00029EE9
		private void AddBuiltInExtension(Dictionary<string, Type> extensions, string name, Type type)
		{
			if (!extensions.ContainsKey(name))
			{
				extensions[name] = type;
			}
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x0002AEFC File Offset: 0x00029EFC
		public XmlSchema GetSchema()
		{
			return null;
		}

		// Token: 0x17000223 RID: 547
		public Policy this[string key]
		{
			get
			{
				return this.policies[key];
			}
			set
			{
				this.policies[key] = value;
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x060009ED RID: 2541 RVA: 0x0002AF1C File Offset: 0x00029F1C
		public ICollection<string> Keys
		{
			get
			{
				return this.policies.Keys;
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x060009EE RID: 2542 RVA: 0x0002AF29 File Offset: 0x00029F29
		public ICollection<Policy> Values
		{
			get
			{
				return this.policies.Values;
			}
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x0002AF36 File Offset: 0x00029F36
		public bool ContainsKey(string key)
		{
			return this.policies.ContainsKey(key);
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x0002AF44 File Offset: 0x00029F44
		public void Add(string key, Policy value)
		{
			this.policies.Add(key, value);
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x0002AF53 File Offset: 0x00029F53
		public bool Remove(string key)
		{
			return this.policies.Remove(key);
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x0002AF61 File Offset: 0x00029F61
		public bool TryGetValue(string key, out Policy value)
		{
			return this.policies.TryGetValue(key, out value);
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x060009F3 RID: 2547 RVA: 0x0002AF70 File Offset: 0x00029F70
		public int Count
		{
			get
			{
				return ((ICollection<KeyValuePair<string, Policy>>)this.policies).Count;
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x060009F4 RID: 2548 RVA: 0x0002AF7D File Offset: 0x00029F7D
		public bool IsReadOnly
		{
			get
			{
				return ((ICollection<KeyValuePair<string, Policy>>)this.policies).IsReadOnly;
			}
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x0002AF8A File Offset: 0x00029F8A
		void ICollection<KeyValuePair<string, Policy>>.Add(KeyValuePair<string, Policy> item)
		{
			((ICollection<KeyValuePair<string, Policy>>)this.policies).Add(item);
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x0002AF98 File Offset: 0x00029F98
		public void Clear()
		{
			((ICollection<KeyValuePair<string, Policy>>)this.policies).Clear();
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x0002AFA5 File Offset: 0x00029FA5
		bool ICollection<KeyValuePair<string, Policy>>.Contains(KeyValuePair<string, Policy> item)
		{
			return ((ICollection<KeyValuePair<string, Policy>>)this.policies).Contains(item);
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x0002AFB3 File Offset: 0x00029FB3
		void ICollection<KeyValuePair<string, Policy>>.CopyTo(KeyValuePair<string, Policy>[] array, int arrayIndex)
		{
			((ICollection<KeyValuePair<string, Policy>>)this.policies).CopyTo(array, arrayIndex);
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x0002AFC2 File Offset: 0x00029FC2
		bool ICollection<KeyValuePair<string, Policy>>.Remove(KeyValuePair<string, Policy> item)
		{
			return ((ICollection<KeyValuePair<string, Policy>>)this.policies).Remove(item);
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x0002AFD0 File Offset: 0x00029FD0
		IEnumerator<KeyValuePair<string, Policy>> IEnumerable<KeyValuePair<string, Policy>>.GetEnumerator()
		{
			return ((IEnumerable<KeyValuePair<string, Policy>>)this.policies).GetEnumerator();
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x0002AFDD File Offset: 0x00029FDD
		public IEnumerator GetEnumerator()
		{
			return ((IEnumerable)this.policies).GetEnumerator();
		}

		// Token: 0x040006AC RID: 1708
		private static readonly string PolicyNamespace = "http://schemas.microsoft.com/wse/2005/06/policy";

		// Token: 0x040006AD RID: 1709
		private Dictionary<string, Policy> policies;

		// Token: 0x040006AE RID: 1710
		private static Policies defaultPolicies;
	}
}
