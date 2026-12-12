using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using System.Text;
using System.Web.Configuration;
using System.Web.Management;
using System.Web.Security.Cryptography;
using System.Web.UI.WebControls;

namespace System.Web.UI
{
	/// <summary>Serializes and deserializes object graphs that represent the state of an object. This class cannot be inherited.</summary>
	// Token: 0x020002CA RID: 714
	public sealed class ObjectStateFormatter : IStateFormatter, IStateFormatter2, IFormatter
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.ObjectStateFormatter" /> class. </summary>
		// Token: 0x06002023 RID: 8227 RVA: 0x00066535 File Offset: 0x00064735
		public ObjectStateFormatter()
			: this(null)
		{
		}

		// Token: 0x06002024 RID: 8228 RVA: 0x0006653E File Offset: 0x0006473E
		internal ObjectStateFormatter(byte[] macEncodingKey)
			: this(null, true)
		{
			this._macKeyBytes = macEncodingKey;
			if (macEncodingKey != null)
			{
				this._forceLegacyCryptography = true;
			}
		}

		// Token: 0x06002025 RID: 8229 RVA: 0x00066559 File Offset: 0x00064759
		internal ObjectStateFormatter(Page page, bool throwOnErrorDeserializing)
		{
			this._page = page;
			this._throwOnErrorDeserializing = throwOnErrorDeserializing;
		}

		// Token: 0x06002026 RID: 8230 RVA: 0x00066570 File Offset: 0x00064770
		internal List<string> GetSpecificPurposes()
		{
			if (this._specificPurposes == null)
			{
				if (this._page == null)
				{
					return null;
				}
				List<string> list = new List<string>
				{
					"TemplateSourceDirectory: " + this._page.TemplateSourceDirectory.ToUpperInvariant(),
					"Type: " + this._page.GetType().Name.ToUpperInvariant()
				};
				if (this._page.ViewStateUserKey != null)
				{
					list.Add("ViewStateUserKey: " + this._page.ViewStateUserKey);
				}
				this._specificPurposes = list;
			}
			return this._specificPurposes;
		}

		// Token: 0x06002027 RID: 8231 RVA: 0x00066614 File Offset: 0x00064814
		private byte[] GetMacKeyModifier()
		{
			if (this._macKeyBytes == null)
			{
				if (this._page == null)
				{
					return null;
				}
				uint clientStateIdentifier = this._page.GetClientStateIdentifier();
				string viewStateUserKey = this._page.ViewStateUserKey;
				if (viewStateUserKey != null)
				{
					int byteCount = Encoding.Unicode.GetByteCount(viewStateUserKey);
					this._macKeyBytes = new byte[byteCount + 4];
					Encoding.Unicode.GetBytes(viewStateUserKey, 0, viewStateUserKey.Length, this._macKeyBytes, 4);
				}
				else
				{
					this._macKeyBytes = new byte[4];
				}
				this._macKeyBytes[0] = (byte)clientStateIdentifier;
				this._macKeyBytes[1] = (byte)(clientStateIdentifier >> 8);
				this._macKeyBytes[2] = (byte)(clientStateIdentifier >> 16);
				this._macKeyBytes[3] = (byte)(clientStateIdentifier >> 24);
			}
			return this._macKeyBytes;
		}

		// Token: 0x06002028 RID: 8232 RVA: 0x000666C9 File Offset: 0x000648C9
		private void AddDeserializationStringReference(string s)
		{
			if (this._stringTableCount == 255)
			{
				this._stringTableCount = 0;
			}
			this._stringList[this._stringTableCount] = s;
			this._stringTableCount++;
		}

		// Token: 0x06002029 RID: 8233 RVA: 0x000666FB File Offset: 0x000648FB
		private void AddDeserializationTypeReference(Type type)
		{
			this._typeList.Add(type);
		}

		// Token: 0x0600202A RID: 8234 RVA: 0x0006670C File Offset: 0x0006490C
		private void AddSerializationStringReference(string s)
		{
			if (this._stringTableCount == 255)
			{
				this._stringTableCount = 0;
			}
			string text = this._stringList[this._stringTableCount];
			if (text != null)
			{
				this._stringTable.Remove(text);
			}
			this._stringTable[s] = this._stringTableCount;
			this._stringList[this._stringTableCount] = s;
			this._stringTableCount++;
		}

		// Token: 0x0600202B RID: 8235 RVA: 0x00066780 File Offset: 0x00064980
		private void AddSerializationTypeReference(Type type)
		{
			int count = this._typeTable.Count;
			this._typeTable[type] = count;
		}

		// Token: 0x0600202C RID: 8236 RVA: 0x000667AB File Offset: 0x000649AB
		[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.SerializationFormatter)]
		internal object DeserializeWithAssert(Stream inputStream)
		{
			return this.Deserialize(inputStream);
		}

		/// <summary>Deserializes an object state graph from its binary-serialized form that is contained in the specified <see cref="T:System.IO.Stream" /> object.</summary>
		/// <param name="inputStream">A <see cref="T:System.IO.Stream" /> that the <see cref="T:System.Web.UI.ObjectStateFormatter" /> deserializes into an initialized <see langword="object" />. </param>
		/// <returns>An object that represents a deserialized object state graph.</returns>
		/// <exception cref="T:System.ArgumentNullException">The specified <paramref name="inputStream" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">An exception occurs during deserialization of the <see cref="T:System.IO.Stream" />. The exception message is appended to the message of the <see cref="T:System.ArgumentException" />.</exception>
		// Token: 0x0600202D RID: 8237 RVA: 0x000667B4 File Offset: 0x000649B4
		public object Deserialize(Stream inputStream)
		{
			if (inputStream == null)
			{
				throw new ArgumentNullException("inputStream");
			}
			Exception ex = null;
			this.InitializeDeserializer();
			ObjectStateFormatter.SerializerBinaryReader serializerBinaryReader = new ObjectStateFormatter.SerializerBinaryReader(inputStream);
			try
			{
				byte b = serializerBinaryReader.ReadByte();
				if (b == 255)
				{
					byte b2 = serializerBinaryReader.ReadByte();
					if (b2 == 1)
					{
						return this.DeserializeValue(serializerBinaryReader);
					}
				}
			}
			catch (Exception ex2)
			{
				ex = ex2;
			}
			throw new ArgumentException(SR.GetString("InvalidSerializedData"), ex);
		}

		/// <summary>Deserializes an object state graph from its serialized base64-encoded string form.</summary>
		/// <param name="inputString">A string that the <see cref="T:System.Web.UI.ObjectStateFormatter" /> deserializes into an initialized object.</param>
		/// <returns>An object that represents a deserialized object state graph.</returns>
		/// <exception cref="T:System.ArgumentNullException">The specified <paramref name="inputString" /> is <see langword="null" /> or has a <see cref="P:System.String.Length" /> of 0.</exception>
		/// <exception cref="T:System.ArgumentException">The serialized data is invalid.</exception>
		/// <exception cref="T:System.Web.HttpException">The machine authentication code (MAC) validation check that is performed when deserializing view state fails.</exception>
		// Token: 0x0600202E RID: 8238 RVA: 0x00066830 File Offset: 0x00064A30
		public object Deserialize(string inputString)
		{
			return this.Deserialize(inputString, Purpose.User_ObjectStateFormatter_Serialize);
		}

		// Token: 0x0600202F RID: 8239 RVA: 0x00066840 File Offset: 0x00064A40
		private object Deserialize(string inputString, Purpose purpose)
		{
			if (string.IsNullOrEmpty(inputString))
			{
				throw new ArgumentNullException("inputString");
			}
			byte[] array = Convert.FromBase64String(inputString);
			int num = array.Length;
			try
			{
				if (AspNetCryptoServiceProvider.Instance.IsDefaultProvider && !this._forceLegacyCryptography)
				{
					if (this._page != null && (this._page.ContainsEncryptedViewState || this._page.EnableViewStateMac))
					{
						Purpose purpose2 = purpose.AppendSpecificPurposes(this.GetSpecificPurposes());
						ICryptoService cryptoService = AspNetCryptoServiceProvider.Instance.GetCryptoService(purpose2, CryptoServiceOptions.None);
						byte[] array2 = cryptoService.Unprotect(array);
						array = array2;
						num = array2.Length;
					}
				}
				else if (this._page != null && this._page.ContainsEncryptedViewState)
				{
					array = MachineKeySection.EncryptOrDecryptData(false, array, this.GetMacKeyModifier(), 0, num);
					num = array.Length;
				}
				else if ((this._page != null && this._page.EnableViewStateMac) || this._macKeyBytes != null)
				{
					array = MachineKeySection.GetDecodedData(array, this.GetMacKeyModifier(), 0, num, ref num);
				}
			}
			catch
			{
				PerfCounters.IncrementCounter(AppPerfCounter.VIEWSTATE_MAC_FAIL);
				ViewStateException.ThrowMacValidationError(null, inputString);
			}
			object obj = null;
			MemoryStream memoryStream = ObjectStateFormatter.GetMemoryStream();
			try
			{
				memoryStream.Write(array, 0, num);
				memoryStream.Position = 0L;
				obj = this.Deserialize(memoryStream);
			}
			finally
			{
				ObjectStateFormatter.ReleaseMemoryStream(memoryStream);
			}
			return obj;
		}

		// Token: 0x06002030 RID: 8240 RVA: 0x0006698C File Offset: 0x00064B8C
		private IndexedString DeserializeIndexedString(ObjectStateFormatter.SerializerBinaryReader reader, byte token)
		{
			if (token == 31)
			{
				int num = (int)reader.ReadByte();
				return new IndexedString(this._stringList[num]);
			}
			string text = reader.ReadString();
			this.AddDeserializationStringReference(text);
			return new IndexedString(text);
		}

		// Token: 0x06002031 RID: 8241 RVA: 0x000669C8 File Offset: 0x00064BC8
		private Type DeserializeType(ObjectStateFormatter.SerializerBinaryReader reader)
		{
			byte b = reader.ReadByte();
			if (b == 43)
			{
				int num = reader.ReadEncodedInt32();
				return (Type)this._typeList[num];
			}
			string text = reader.ReadString();
			Type type = null;
			try
			{
				if (b == 42)
				{
					type = HttpContext.SystemWebAssembly.GetType(text, true);
				}
				else
				{
					type = Type.GetType(text, true);
				}
			}
			catch (Exception ex)
			{
				if (this._throwOnErrorDeserializing)
				{
					throw;
				}
				WebBaseEvent.RaiseSystemEvent(SR.GetString("Webevent_msg_OSF_Deserialization_Type", new object[] { text }), this, 3011, 0, ex);
			}
			this.AddDeserializationTypeReference(type);
			return type;
		}

		// Token: 0x06002032 RID: 8242 RVA: 0x00066A6C File Offset: 0x00064C6C
		private object DeserializeValue(ObjectStateFormatter.SerializerBinaryReader reader)
		{
			byte b = reader.ReadByte();
			switch (b)
			{
			case 1:
				return reader.ReadInt16();
			case 2:
				return reader.ReadEncodedInt32();
			case 3:
				return reader.ReadByte();
			case 4:
				return reader.ReadChar();
			case 5:
				return reader.ReadString();
			case 6:
				return DateTime.FromBinary(reader.ReadInt64());
			case 7:
				return reader.ReadDouble();
			case 8:
				return reader.ReadSingle();
			case 9:
				return Color.FromArgb(reader.ReadInt32());
			case 10:
				return Color.FromKnownColor((KnownColor)reader.ReadEncodedInt32());
			case 11:
			{
				Type type = this.DeserializeType(reader);
				int num = reader.ReadEncodedInt32();
				return Enum.ToObject(type, num);
			}
			case 12:
				return Color.Empty;
			case 13:
			case 14:
			case 17:
			case 18:
			case 19:
			case 26:
			case 32:
			case 33:
			case 34:
			case 35:
			case 36:
			case 37:
			case 38:
			case 39:
			case 41:
			case 42:
			case 43:
			case 44:
			case 45:
			case 46:
			case 47:
			case 48:
			case 49:
				break;
			case 15:
				return new Pair(this.DeserializeValue(reader), this.DeserializeValue(reader));
			case 16:
				return new Triplet(this.DeserializeValue(reader), this.DeserializeValue(reader), this.DeserializeValue(reader));
			case 20:
			{
				Type type2 = this.DeserializeType(reader);
				int num2 = reader.ReadEncodedInt32();
				Array array = Array.CreateInstance(type2, num2);
				for (int i = 0; i < num2; i++)
				{
					array.SetValue(this.DeserializeValue(reader), i);
				}
				return array;
			}
			case 21:
			{
				int num3 = reader.ReadEncodedInt32();
				string[] array2 = new string[num3];
				for (int j = 0; j < num3; j++)
				{
					array2[j] = reader.ReadString();
				}
				return array2;
			}
			case 22:
			{
				int num4 = reader.ReadEncodedInt32();
				ArrayList arrayList = new ArrayList(num4);
				for (int k = 0; k < num4; k++)
				{
					arrayList.Add(this.DeserializeValue(reader));
				}
				return arrayList;
			}
			case 23:
			case 24:
			{
				int num5 = reader.ReadEncodedInt32();
				IDictionary dictionary;
				if (b == 23)
				{
					dictionary = new Hashtable(num5);
				}
				else
				{
					dictionary = new HybridDictionary(num5);
				}
				for (int l = 0; l < num5; l++)
				{
					dictionary.Add(this.DeserializeValue(reader), this.DeserializeValue(reader));
				}
				return dictionary;
			}
			case 25:
				return this.DeserializeType(reader);
			case 27:
				return new Unit(reader.ReadDouble(), (UnitType)reader.ReadInt32());
			case 28:
				return Unit.Empty;
			case 29:
				return EventValidationStore.DeserializeFrom(reader.BaseStream);
			case 30:
			case 31:
				return this.DeserializeIndexedString(reader, b);
			case 40:
			{
				object obj = null;
				Type type3 = this.DeserializeType(reader);
				string text = reader.ReadString();
				if (type3 != null)
				{
					TypeConverter converter = TypeDescriptor.GetConverter(type3);
					try
					{
						obj = converter.ConvertFromInvariantString(text);
					}
					catch (Exception ex)
					{
						if (this._throwOnErrorDeserializing)
						{
							throw;
						}
						WebBaseEvent.RaiseSystemEvent(SR.GetString("Webevent_msg_OSF_Deserialization_String", new object[] { type3.AssemblyQualifiedName }), this, 3011, 0, ex);
					}
				}
				return obj;
			}
			case 50:
			{
				int num6 = reader.ReadEncodedInt32();
				byte[] array3 = new byte[num6];
				if (num6 != 0)
				{
					reader.Read(array3, 0, num6);
				}
				object obj2 = null;
				MemoryStream memoryStream = ObjectStateFormatter.GetMemoryStream();
				try
				{
					memoryStream.Write(array3, 0, num6);
					memoryStream.Position = 0L;
					IFormatter formatter = new BinaryFormatter();
					obj2 = formatter.Deserialize(memoryStream);
				}
				catch (Exception ex2)
				{
					if (this._throwOnErrorDeserializing)
					{
						throw;
					}
					WebBaseEvent.RaiseSystemEvent(SR.GetString("Webevent_msg_OSF_Deserialization_Binary"), this, 3011, 0, ex2);
				}
				finally
				{
					ObjectStateFormatter.ReleaseMemoryStream(memoryStream);
				}
				return obj2;
			}
			default:
				if (b != 60)
				{
					switch (b)
					{
					case 100:
						return null;
					case 101:
						return string.Empty;
					case 102:
						return 0;
					case 103:
						return true;
					case 104:
						return false;
					}
				}
				else
				{
					Type type4 = this.DeserializeType(reader);
					int num7 = reader.ReadEncodedInt32();
					int num8 = reader.ReadEncodedInt32();
					if (num8 > num7)
					{
						throw new InvalidOperationException(SR.GetString("InvalidSerializedData"));
					}
					Array array4 = Array.CreateInstance(type4, num7);
					for (int m = 0; m < num8; m++)
					{
						int num9 = reader.ReadEncodedInt32();
						if (num9 >= num7 || num9 < 0)
						{
							throw new InvalidOperationException(SR.GetString("InvalidSerializedData"));
						}
						array4.SetValue(this.DeserializeValue(reader), num9);
					}
					return array4;
				}
				break;
			}
			throw new InvalidOperationException(SR.GetString("InvalidSerializedData"));
		}

		// Token: 0x06002033 RID: 8243 RVA: 0x00066F3C File Offset: 0x0006513C
		private static MemoryStream GetMemoryStream()
		{
			return new MemoryStream(2048);
		}

		// Token: 0x06002034 RID: 8244 RVA: 0x00066F48 File Offset: 0x00065148
		private void InitializeDeserializer()
		{
			this._typeList = new ArrayList();
			for (int i = 0; i < ObjectStateFormatter.KnownTypes.Length; i++)
			{
				this.AddDeserializationTypeReference(ObjectStateFormatter.KnownTypes[i]);
			}
			this._stringList = new string[255];
			this._stringTableCount = 0;
		}

		// Token: 0x06002035 RID: 8245 RVA: 0x00066F98 File Offset: 0x00065198
		private void InitializeSerializer()
		{
			this._typeTable = new HybridDictionary();
			for (int i = 0; i < ObjectStateFormatter.KnownTypes.Length; i++)
			{
				this.AddSerializationTypeReference(ObjectStateFormatter.KnownTypes[i]);
			}
			this._stringList = new string[255];
			this._stringTable = new Hashtable(StringComparer.Ordinal);
			this._stringTableCount = 0;
		}

		// Token: 0x06002036 RID: 8246 RVA: 0x00066FF6 File Offset: 0x000651F6
		private static void ReleaseMemoryStream(MemoryStream stream)
		{
			stream.Dispose();
		}

		/// <summary>Serializes an object state graph to a base64-encoded string.</summary>
		/// <param name="stateGraph">The object to serialize.</param>
		/// <returns>A base-64 encoded string that represents the serialized object state of the <paramref name="stateGraph" /> parameter.</returns>
		// Token: 0x06002037 RID: 8247 RVA: 0x00066FFE File Offset: 0x000651FE
		public string Serialize(object stateGraph)
		{
			return this.Serialize(stateGraph, Purpose.User_ObjectStateFormatter_Serialize);
		}

		// Token: 0x06002038 RID: 8248 RVA: 0x0006700C File Offset: 0x0006520C
		private string Serialize(object stateGraph, Purpose purpose)
		{
			string text = null;
			MemoryStream memoryStream = ObjectStateFormatter.GetMemoryStream();
			try
			{
				this.Serialize(memoryStream, stateGraph);
				memoryStream.SetLength(memoryStream.Position);
				byte[] array = memoryStream.GetBuffer();
				int num = (int)memoryStream.Length;
				if (AspNetCryptoServiceProvider.Instance.IsDefaultProvider && !this._forceLegacyCryptography)
				{
					if (this._page != null && (this._page.RequiresViewStateEncryptionInternal || this._page.EnableViewStateMac))
					{
						Purpose purpose2 = purpose.AppendSpecificPurposes(this.GetSpecificPurposes());
						ICryptoService cryptoService = AspNetCryptoServiceProvider.Instance.GetCryptoService(purpose2, CryptoServiceOptions.None);
						byte[] array2 = cryptoService.Protect(memoryStream.ToArray());
						array = array2;
						num = array2.Length;
					}
				}
				else if (this._page != null && this._page.RequiresViewStateEncryptionInternal)
				{
					array = MachineKeySection.EncryptOrDecryptData(true, array, this.GetMacKeyModifier(), 0, num);
					num = array.Length;
				}
				else if ((this._page != null && this._page.EnableViewStateMac) || this._macKeyBytes != null)
				{
					array = MachineKeySection.GetEncodedData(array, this.GetMacKeyModifier(), 0, ref num);
				}
				text = Convert.ToBase64String(array, 0, num);
			}
			finally
			{
				ObjectStateFormatter.ReleaseMemoryStream(memoryStream);
			}
			return text;
		}

		// Token: 0x06002039 RID: 8249 RVA: 0x00067134 File Offset: 0x00065334
		[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.SerializationFormatter)]
		internal void SerializeWithAssert(Stream outputStream, object stateGraph)
		{
			this.Serialize(outputStream, stateGraph);
		}

		/// <summary>Serializes an object state graph to the specified <see cref="T:System.IO.Stream" /> object.</summary>
		/// <param name="outputStream">A <see cref="T:System.IO.Stream" /> to which the <see cref="T:System.Web.UI.ObjectStateFormatter" /> serializes the state of the specified object.</param>
		/// <param name="stateGraph">The object to serialize.</param>
		/// <exception cref="T:System.ArgumentNullException">The specified <paramref name="inputStream" /> is <see langword="null" />.</exception>
		// Token: 0x0600203A RID: 8250 RVA: 0x00067140 File Offset: 0x00065340
		public void Serialize(Stream outputStream, object stateGraph)
		{
			if (outputStream == null)
			{
				throw new ArgumentNullException("outputStream");
			}
			this.InitializeSerializer();
			ObjectStateFormatter.SerializerBinaryWriter serializerBinaryWriter = new ObjectStateFormatter.SerializerBinaryWriter(outputStream);
			serializerBinaryWriter.Write(byte.MaxValue);
			serializerBinaryWriter.Write(1);
			this.SerializeValue(serializerBinaryWriter, stateGraph);
		}

		// Token: 0x0600203B RID: 8251 RVA: 0x00067184 File Offset: 0x00065384
		private void SerializeIndexedString(ObjectStateFormatter.SerializerBinaryWriter writer, string s)
		{
			object obj = this._stringTable[s];
			if (obj != null)
			{
				writer.Write(31);
				writer.Write((byte)((int)obj));
				return;
			}
			this.AddSerializationStringReference(s);
			writer.Write(30);
			writer.Write(s);
		}

		// Token: 0x0600203C RID: 8252 RVA: 0x000671D0 File Offset: 0x000653D0
		private void SerializeType(ObjectStateFormatter.SerializerBinaryWriter writer, Type type)
		{
			object obj = this._typeTable[type];
			if (obj != null)
			{
				writer.Write(43);
				writer.WriteEncoded((int)obj);
				return;
			}
			this.AddSerializationTypeReference(type);
			if (type.Assembly == HttpContext.SystemWebAssembly)
			{
				writer.Write(42);
				writer.Write(type.FullName);
				return;
			}
			writer.Write(41);
			writer.Write(type.AssemblyQualifiedName);
		}

		// Token: 0x0600203D RID: 8253 RVA: 0x00067244 File Offset: 0x00065444
		private void SerializeValue(ObjectStateFormatter.SerializerBinaryWriter writer, object value)
		{
			try
			{
				Stack stack = new Stack();
				stack.Push(value);
				do
				{
					value = stack.Pop();
					if (value == null)
					{
						writer.Write(100);
					}
					else if (value is string)
					{
						string text = (string)value;
						if (text.Length == 0)
						{
							writer.Write(101);
						}
						else
						{
							writer.Write(5);
							writer.Write(text);
						}
					}
					else if (value is int)
					{
						int num = (int)value;
						if (num == 0)
						{
							writer.Write(102);
						}
						else
						{
							writer.Write(2);
							writer.WriteEncoded(num);
						}
					}
					else if (value is Pair)
					{
						writer.Write(15);
						Pair pair = (Pair)value;
						stack.Push(pair.Second);
						stack.Push(pair.First);
					}
					else if (value is Triplet)
					{
						writer.Write(16);
						Triplet triplet = (Triplet)value;
						stack.Push(triplet.Third);
						stack.Push(triplet.Second);
						stack.Push(triplet.First);
					}
					else if (value is IndexedString)
					{
						this.SerializeIndexedString(writer, ((IndexedString)value).Value);
					}
					else if (value.GetType() == typeof(ArrayList))
					{
						writer.Write(22);
						ArrayList arrayList = (ArrayList)value;
						writer.WriteEncoded(arrayList.Count);
						for (int i = arrayList.Count - 1; i >= 0; i--)
						{
							stack.Push(arrayList[i]);
						}
					}
					else if (value is bool)
					{
						if ((bool)value)
						{
							writer.Write(103);
						}
						else
						{
							writer.Write(104);
						}
					}
					else if (value is byte)
					{
						writer.Write(3);
						writer.Write((byte)value);
					}
					else if (value is char)
					{
						writer.Write(4);
						writer.Write((char)value);
					}
					else if (value is DateTime)
					{
						writer.Write(6);
						writer.Write(((DateTime)value).ToBinary());
					}
					else if (value is double)
					{
						writer.Write(7);
						writer.Write((double)value);
					}
					else if (value is short)
					{
						writer.Write(1);
						writer.Write((short)value);
					}
					else if (value is float)
					{
						writer.Write(8);
						writer.Write((float)value);
					}
					else
					{
						if (value is IDictionary)
						{
							bool flag = false;
							if (value.GetType() == typeof(Hashtable))
							{
								writer.Write(23);
								flag = true;
							}
							else if (value.GetType() == typeof(HybridDictionary))
							{
								writer.Write(24);
								flag = true;
							}
							if (flag)
							{
								IDictionary dictionary = (IDictionary)value;
								writer.WriteEncoded(dictionary.Count);
								if (dictionary.Count == 0)
								{
									goto IL_06E4;
								}
								using (IDictionaryEnumerator enumerator = dictionary.GetEnumerator())
								{
									while (enumerator.MoveNext())
									{
										object obj = enumerator.Current;
										DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
										stack.Push(dictionaryEntry.Value);
										stack.Push(dictionaryEntry.Key);
									}
									goto IL_06E4;
								}
							}
						}
						if (value is EventValidationStore)
						{
							writer.Write(29);
							((EventValidationStore)value).SerializeTo(writer.BaseStream);
						}
						else if (value is Type)
						{
							writer.Write(25);
							this.SerializeType(writer, (Type)value);
						}
						else
						{
							Type type = value.GetType();
							if (value is Array)
							{
								if (((Array)value).Rank <= 1)
								{
									Type elementType = type.GetElementType();
									if (elementType == typeof(string))
									{
										string[] array = (string[])value;
										bool flag2 = false;
										for (int j = 0; j < array.Length; j++)
										{
											if (array[j] == null)
											{
												flag2 = true;
												break;
											}
										}
										if (!flag2)
										{
											writer.Write(21);
											writer.WriteEncoded(array.Length);
											for (int k = 0; k < array.Length; k++)
											{
												writer.Write(array[k]);
											}
											goto IL_06E4;
										}
									}
									Array array2 = (Array)value;
									if (array2.Length > 3)
									{
										int num2 = array2.Length / 4 + 1;
										int num3 = 0;
										List<int> list = new List<int>(num2);
										for (int l = 0; l < array2.Length; l++)
										{
											if (array2.GetValue(l) != null)
											{
												num3++;
												if (num3 >= num2)
												{
													break;
												}
												list.Add(l);
											}
										}
										if (num3 < num2)
										{
											writer.Write(60);
											this.SerializeType(writer, elementType);
											writer.WriteEncoded(array2.Length);
											writer.WriteEncoded(num3);
											using (List<int>.Enumerator enumerator2 = list.GetEnumerator())
											{
												while (enumerator2.MoveNext())
												{
													int num4 = enumerator2.Current;
													writer.WriteEncoded(num4);
													this.SerializeValue(writer, array2.GetValue(num4));
												}
												goto IL_06E4;
											}
										}
									}
									writer.Write(20);
									this.SerializeType(writer, elementType);
									writer.WriteEncoded(array2.Length);
									for (int m = array2.Length - 1; m >= 0; m--)
									{
										stack.Push(array2.GetValue(m));
									}
								}
							}
							else
							{
								if (type.IsEnum)
								{
									Type underlyingType = Enum.GetUnderlyingType(type);
									if (underlyingType == typeof(int))
									{
										writer.Write(11);
										this.SerializeType(writer, type);
										writer.WriteEncoded((int)value);
										goto IL_06E4;
									}
								}
								if (type == typeof(Color))
								{
									Color color = (Color)value;
									if (color.IsEmpty)
									{
										writer.Write(12);
									}
									else if (!color.IsNamedColor)
									{
										writer.Write(9);
										writer.Write(color.ToArgb());
									}
									else
									{
										writer.Write(10);
										writer.WriteEncoded((int)color.ToKnownColor());
									}
								}
								else if (value is Unit)
								{
									Unit unit = (Unit)value;
									if (unit.IsEmpty)
									{
										writer.Write(28);
									}
									else
									{
										writer.Write(27);
										writer.Write(unit.Value);
										writer.Write((int)unit.Type);
									}
								}
								else
								{
									TypeConverter converter = TypeDescriptor.GetConverter(type);
									bool flag3 = Util.CanConvertToFrom(converter, typeof(string));
									if (flag3)
									{
										writer.Write(40);
										this.SerializeType(writer, type);
										writer.Write(converter.ConvertToInvariantString(null, value));
									}
									else
									{
										IFormatter formatter = new BinaryFormatter();
										MemoryStream memoryStream = new MemoryStream(256);
										formatter.Serialize(memoryStream, value);
										byte[] buffer = memoryStream.GetBuffer();
										int num5 = (int)memoryStream.Length;
										writer.Write(50);
										writer.WriteEncoded(num5);
										if (buffer.Length != 0)
										{
											writer.Write(buffer, 0, num5);
										}
									}
								}
							}
						}
					}
					IL_06E4:;
				}
				while (stack.Count > 0);
			}
			catch (Exception ex)
			{
				if (value != null)
				{
					throw new ArgumentException(SR.GetString("ErrorSerializingValue", new object[]
					{
						value.ToString(),
						value.GetType().FullName
					}), ex);
				}
				throw ex;
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.ObjectStateFormatter.Deserialize(System.String)" />.</summary>
		/// <param name="serializedState"> A string that the <see cref="T:System.Web.UI.IStateFormatter" /> deserializes into an initialized object.</param>
		/// <returns>An object that represents the state of an ASP.NET server control.</returns>
		// Token: 0x0600203E RID: 8254 RVA: 0x000679C8 File Offset: 0x00065BC8
		object IStateFormatter.Deserialize(string serializedState)
		{
			return this.Deserialize(serializedState);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.ObjectStateFormatter.Serialize(System.Object)" />.</summary>
		/// <param name="state"> The object that represents the view state of the Web server control to serialize to string form.</param>
		/// <returns>A string that represents a Web server control's view state.</returns>
		// Token: 0x0600203F RID: 8255 RVA: 0x000679D1 File Offset: 0x00065BD1
		string IStateFormatter.Serialize(object state)
		{
			return this.Serialize(state);
		}

		/// <summary>For a description of this member, see <see cref="P:System.Runtime.Serialization.Formatter.Binder" />.</summary>
		/// <returns>The <see cref="T:System.Runtime.Serialization.SerializationBinder" /> that performs type lookups during deserialization.</returns>
		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x06002040 RID: 8256 RVA: 0x0000298D File Offset: 0x00000B8D
		// (set) Token: 0x06002041 RID: 8257 RVA: 0x00006164 File Offset: 0x00004364
		SerializationBinder IFormatter.Binder
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Runtime.Serialization.IFormatter.Context" />.</summary>
		/// <returns>The <see cref="T:System.Runtime.Serialization.StreamingContext" /> used for serialization and deserialization.</returns>
		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x06002042 RID: 8258 RVA: 0x000679DA File Offset: 0x00065BDA
		// (set) Token: 0x06002043 RID: 8259 RVA: 0x00006164 File Offset: 0x00004364
		StreamingContext IFormatter.Context
		{
			get
			{
				return new StreamingContext(StreamingContextStates.All);
			}
			set
			{
			}
		}

		/// <summary>For a description of this member, see <see cref="T:System.Runtime.Serialization.SurrogateSelector" />.</summary>
		/// <returns>The <see cref="T:System.Runtime.Serialization.SurrogateSelector" /> used by this formatter.</returns>
		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06002044 RID: 8260 RVA: 0x0000298D File Offset: 0x00000B8D
		// (set) Token: 0x06002045 RID: 8261 RVA: 0x00006164 File Offset: 0x00004364
		ISurrogateSelector IFormatter.SurrogateSelector
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.ObjectStateFormatter.Deserialize(System.IO.Stream)" />.</summary>
		/// <param name="serializationStream">The stream that contains the data to deserialize.</param>
		/// <returns>The top object of the deserialized graph.</returns>
		// Token: 0x06002046 RID: 8262 RVA: 0x000667AB File Offset: 0x000649AB
		object IFormatter.Deserialize(Stream serializationStream)
		{
			return this.Deserialize(serializationStream);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.ObjectStateFormatter.Serialize(System.IO.Stream,System.Object)" />.</summary>
		/// <param name="serializationStream">The stream where the formatter puts the serialized data. This stream can reference a variety of backing stores (such as files, network, memory, and so on). </param>
		/// <param name="stateGraph">The object, or root of the object graph, to serialize. All child objects of this root object are automatically serialized. </param>
		// Token: 0x06002047 RID: 8263 RVA: 0x00067134 File Offset: 0x00065334
		void IFormatter.Serialize(Stream serializationStream, object stateGraph)
		{
			this.Serialize(serializationStream, stateGraph);
		}

		// Token: 0x06002048 RID: 8264 RVA: 0x000679E6 File Offset: 0x00065BE6
		object IStateFormatter2.Deserialize(string serializedState, Purpose purpose)
		{
			return this.Deserialize(serializedState, purpose);
		}

		// Token: 0x06002049 RID: 8265 RVA: 0x000679F0 File Offset: 0x00065BF0
		string IStateFormatter2.Serialize(object state, Purpose purpose)
		{
			return this.Serialize(state, purpose);
		}

		// Token: 0x04001AD7 RID: 6871
		private const byte Token_Int16 = 1;

		// Token: 0x04001AD8 RID: 6872
		private const byte Token_Int32 = 2;

		// Token: 0x04001AD9 RID: 6873
		private const byte Token_Byte = 3;

		// Token: 0x04001ADA RID: 6874
		private const byte Token_Char = 4;

		// Token: 0x04001ADB RID: 6875
		private const byte Token_String = 5;

		// Token: 0x04001ADC RID: 6876
		private const byte Token_DateTime = 6;

		// Token: 0x04001ADD RID: 6877
		private const byte Token_Double = 7;

		// Token: 0x04001ADE RID: 6878
		private const byte Token_Single = 8;

		// Token: 0x04001ADF RID: 6879
		private const byte Token_Color = 9;

		// Token: 0x04001AE0 RID: 6880
		private const byte Token_KnownColor = 10;

		// Token: 0x04001AE1 RID: 6881
		private const byte Token_IntEnum = 11;

		// Token: 0x04001AE2 RID: 6882
		private const byte Token_EmptyColor = 12;

		// Token: 0x04001AE3 RID: 6883
		private const byte Token_Pair = 15;

		// Token: 0x04001AE4 RID: 6884
		private const byte Token_Triplet = 16;

		// Token: 0x04001AE5 RID: 6885
		private const byte Token_Array = 20;

		// Token: 0x04001AE6 RID: 6886
		private const byte Token_StringArray = 21;

		// Token: 0x04001AE7 RID: 6887
		private const byte Token_ArrayList = 22;

		// Token: 0x04001AE8 RID: 6888
		private const byte Token_Hashtable = 23;

		// Token: 0x04001AE9 RID: 6889
		private const byte Token_HybridDictionary = 24;

		// Token: 0x04001AEA RID: 6890
		private const byte Token_Type = 25;

		// Token: 0x04001AEB RID: 6891
		private const byte Token_Unit = 27;

		// Token: 0x04001AEC RID: 6892
		private const byte Token_EmptyUnit = 28;

		// Token: 0x04001AED RID: 6893
		private const byte Token_EventValidationStore = 29;

		// Token: 0x04001AEE RID: 6894
		private const byte Token_IndexedStringAdd = 30;

		// Token: 0x04001AEF RID: 6895
		private const byte Token_IndexedString = 31;

		// Token: 0x04001AF0 RID: 6896
		private const byte Token_StringFormatted = 40;

		// Token: 0x04001AF1 RID: 6897
		private const byte Token_TypeRefAdd = 41;

		// Token: 0x04001AF2 RID: 6898
		private const byte Token_TypeRefAddLocal = 42;

		// Token: 0x04001AF3 RID: 6899
		private const byte Token_TypeRef = 43;

		// Token: 0x04001AF4 RID: 6900
		private const byte Token_BinarySerialized = 50;

		// Token: 0x04001AF5 RID: 6901
		private const byte Token_SparseArray = 60;

		// Token: 0x04001AF6 RID: 6902
		private const byte Token_Null = 100;

		// Token: 0x04001AF7 RID: 6903
		private const byte Token_EmptyString = 101;

		// Token: 0x04001AF8 RID: 6904
		private const byte Token_ZeroInt32 = 102;

		// Token: 0x04001AF9 RID: 6905
		private const byte Token_True = 103;

		// Token: 0x04001AFA RID: 6906
		private const byte Token_False = 104;

		// Token: 0x04001AFB RID: 6907
		private static readonly Type[] KnownTypes = new Type[]
		{
			typeof(object),
			typeof(int),
			typeof(string),
			typeof(bool)
		};

		// Token: 0x04001AFC RID: 6908
		private const byte Marker_Format = 255;

		// Token: 0x04001AFD RID: 6909
		private const byte Marker_Version_1 = 1;

		// Token: 0x04001AFE RID: 6910
		private const int StringTableSize = 255;

		// Token: 0x04001AFF RID: 6911
		private IDictionary _typeTable;

		// Token: 0x04001B00 RID: 6912
		private IDictionary _stringTable;

		// Token: 0x04001B01 RID: 6913
		private IList _typeList;

		// Token: 0x04001B02 RID: 6914
		private int _stringTableCount;

		// Token: 0x04001B03 RID: 6915
		private string[] _stringList;

		// Token: 0x04001B04 RID: 6916
		private byte[] _macKeyBytes;

		// Token: 0x04001B05 RID: 6917
		private readonly bool _forceLegacyCryptography;

		// Token: 0x04001B06 RID: 6918
		private List<string> _specificPurposes;

		// Token: 0x04001B07 RID: 6919
		private bool _throwOnErrorDeserializing;

		// Token: 0x04001B08 RID: 6920
		private Page _page;

		// Token: 0x0200096F RID: 2415
		private sealed class SerializerBinaryReader : BinaryReader
		{
			// Token: 0x060069FF RID: 27135 RVA: 0x0017752A File Offset: 0x0017572A
			public SerializerBinaryReader(Stream stream)
				: base(stream)
			{
			}

			// Token: 0x06006A00 RID: 27136 RVA: 0x00177533 File Offset: 0x00175733
			public int ReadEncodedInt32()
			{
				return base.Read7BitEncodedInt();
			}
		}

		// Token: 0x02000970 RID: 2416
		private sealed class SerializerBinaryWriter : BinaryWriter
		{
			// Token: 0x06006A01 RID: 27137 RVA: 0x0017753B File Offset: 0x0017573B
			public SerializerBinaryWriter(Stream stream)
				: base(stream)
			{
			}

			// Token: 0x06006A02 RID: 27138 RVA: 0x001788A8 File Offset: 0x00176AA8
			public void WriteEncoded(int value)
			{
				uint num;
				for (num = (uint)value; num >= 128U; num >>= 7)
				{
					this.Write((byte)(num | 128U));
				}
				this.Write((byte)num);
			}
		}
	}
}
