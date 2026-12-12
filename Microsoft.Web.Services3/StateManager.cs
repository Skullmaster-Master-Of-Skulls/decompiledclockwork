using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Microsoft.Web.Services3
{
	// Token: 0x0200004E RID: 78
	public class StateManager : IXmlSerializable
	{
		// Token: 0x060002E5 RID: 741 RVA: 0x0000B75C File Offset: 0x0000A75C
		public StateManager()
		{
			this.state = new Dictionary<string, Dictionary<Type, object>>();
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0000B770 File Offset: 0x0000A770
		public StateManager(StateManager other)
			: this()
		{
			if (other == null)
			{
				throw new ArgumentNullException("other");
			}
			foreach (string text in other.state.Keys)
			{
				this.state[text] = new Dictionary<Type, object>(other.state[text]);
			}
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0000B7F4 File Offset: 0x0000A7F4
		public T Set<T>(T value)
		{
			return this.Set<T>(value, string.Empty);
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x0000B802 File Offset: 0x0000A802
		public T Set<T>(T value, string actor)
		{
			return (T)((object)this.SetInternal(value, typeof(T), actor));
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0000B820 File Offset: 0x0000A820
		private object SetInternal(object value, Type key, string actor)
		{
			if (actor == null)
			{
				throw new ArgumentNullException("actor");
			}
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			object obj;
			if (this.state.ContainsKey(actor))
			{
				if (this.state[actor].ContainsKey(key))
				{
					obj = this.state[actor][key];
				}
				else
				{
					obj = null;
				}
			}
			else
			{
				obj = null;
				this.state[actor] = new Dictionary<Type, object>();
			}
			this.state[actor][key] = value;
			return obj;
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0000B8AB File Offset: 0x0000A8AB
		public T Get<T>()
		{
			return this.Get<T>(string.Empty);
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0000B8B8 File Offset: 0x0000A8B8
		public T Get<T>(string actor)
		{
			if (actor == null)
			{
				throw new ArgumentNullException("actor");
			}
			T t;
			if (this.state.ContainsKey(actor))
			{
				if (this.state[actor].ContainsKey(typeof(T)))
				{
					t = (T)((object)this.state[actor][typeof(T)]);
				}
				else
				{
					t = default(T);
				}
			}
			else
			{
				t = default(T);
			}
			return t;
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0000B934 File Offset: 0x0000A934
		public void WriteXml(XmlWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			writer.WriteStartElement("state");
			foreach (string text in this.state.Keys)
			{
				writer.WriteStartElement("actor");
				writer.WriteAttributeString("name", text);
				this.WriteStateForActor(writer, text);
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0000B9CC File Offset: 0x0000A9CC
		private void WriteStateForActor(XmlWriter writer, string actor)
		{
			Dictionary<Type, object> dictionary = this.state[actor];
			foreach (Type type in dictionary.Keys)
			{
				if (typeof(IXmlSerializable).IsAssignableFrom(type))
				{
					writer.WriteStartElement("entry");
					writer.WriteAttributeString("type", type.AssemblyQualifiedName);
					object obj = dictionary[type];
					((IXmlSerializable)obj).WriteXml(writer);
					writer.WriteEndElement();
				}
			}
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0000BA70 File Offset: 0x0000AA70
		public void ReadXml(XmlReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			bool isEmptyElement = reader.IsEmptyElement;
			reader.ReadStartElement("state");
			while (reader.MoveToContent() == XmlNodeType.Element && reader.Name == "actor")
			{
				string attribute = reader.GetAttribute("name");
				if (attribute == null)
				{
					throw new FormatException("State manager cannot deserialize state because the 'name' attribute on the 'actor' element is missing.");
				}
				bool isEmptyElement2 = reader.IsEmptyElement;
				reader.ReadStartElement();
				this.ReadStateForActor(reader, attribute);
				if (!isEmptyElement2)
				{
					reader.ReadEndElement();
				}
			}
			if (!isEmptyElement)
			{
				reader.ReadEndElement();
			}
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0000BAFC File Offset: 0x0000AAFC
		private void ReadStateForActor(XmlReader reader, string actor)
		{
			while (reader.MoveToContent() == XmlNodeType.Element && reader.Name == "entry")
			{
				string attribute = reader.GetAttribute("type");
				if (attribute == null)
				{
					throw new FormatException("State manager cannot deserialize state because the 'type' attribute on the 'entry' element is missing.");
				}
				bool isEmptyElement = reader.IsEmptyElement;
				reader.ReadStartElement();
				Type type = TypeHelper.GetType(attribute, true, false);
				object obj = Activator.CreateInstance(type);
				if (obj == null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "State manager cannot deserialize state because type '{0}' cannot be instantiated.", new object[] { attribute }));
				}
				IXmlSerializable xmlSerializable = obj as IXmlSerializable;
				if (xmlSerializable == null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "State manager cannot deserialize state because type '{0}' does not implement IXmlSerializable.", new object[] { attribute }));
				}
				xmlSerializable.ReadXml(reader);
				this.SetInternal(obj, obj.GetType(), actor);
				if (!isEmptyElement)
				{
					reader.ReadEndElement();
				}
			}
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0000BBDA File Offset: 0x0000ABDA
		public XmlSchema GetSchema()
		{
			return null;
		}

		// Token: 0x040003CC RID: 972
		private Dictionary<string, Dictionary<Type, object>> state;
	}
}
