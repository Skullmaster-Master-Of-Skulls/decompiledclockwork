using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Xml;
using Spire.CompoundFile.Doc;
using Spire.Doc.Interface;

namespace Spire.Doc.Documents.XML
{
	// Token: 0x02000547 RID: 1351
	public class XDLSReader : IXDLSAttributeReader, IXDLSContentReader
	{
		// Token: 0x0600465E RID: 18014 RVA: 0x0040EAA0 File Offset: 0x0040DAA0
		public XDLSReader(XmlReader reader)
		{
			this.ᜁ = reader;
		}

		// Token: 0x0600465F RID: 18015 RVA: 0x0040EAC8 File Offset: 0x0040DAC8
		public void Deserialize(IDocumentSerializable value)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					if (this.ᜁ.NodeType == XmlNodeType.Element)
					{
						num = 3;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						this.ᜁ.Read();
						break;
					}
					num = 2;
					continue;
				case 2:
					goto IL_0034;
				case 3:
					goto IL_0052;
				}
				goto IL_002A;
				IL_0034:
				num = 1;
				continue;
				IL_002A:
				if (true)
				{
				}
				goto IL_0034;
			}
			IL_0052:
			this.ᜀ(value);
			value.XDLSHolder.AfterDeserialization(value);
		}

		// Token: 0x06004660 RID: 18016 RVA: 0x0040EB70 File Offset: 0x0040DB70
		public bool HasAttribute(string name)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return this.ᜁ.GetAttribute(name) != null;
		}

		// Token: 0x06004661 RID: 18017 RVA: 0x0040EBC0 File Offset: 0x0040DBC0
		public string ReadString(string name)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return this.ᜁ.GetAttribute(name);
		}

		// Token: 0x06004662 RID: 18018 RVA: 0x0040EC08 File Offset: 0x0040DC08
		public int ReadInt(string name)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return XmlConvert.ToInt32(this.ᜁ.GetAttribute(name));
		}

		// Token: 0x06004663 RID: 18019 RVA: 0x0040EC54 File Offset: 0x0040DC54
		public short ReadShort(string name)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return XmlConvert.ToInt16(this.ᜁ.GetAttribute(name));
		}

		// Token: 0x06004664 RID: 18020 RVA: 0x0040ECA0 File Offset: 0x0040DCA0
		public double ReadDouble(string name)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return XmlConvert.ToDouble(this.ᜁ.GetAttribute(name));
		}

		// Token: 0x06004665 RID: 18021 RVA: 0x0040ECEC File Offset: 0x0040DCEC
		public float ReadFloat(string name)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return XmlConvert.ToSingle(this.ᜁ.GetAttribute(name));
		}

		// Token: 0x06004666 RID: 18022 RVA: 0x0040ED38 File Offset: 0x0040DD38
		public bool ReadBoolean(string name)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			string attribute = this.ᜁ.GetAttribute(name);
			return XmlConvert.ToBoolean(attribute);
		}

		// Token: 0x06004667 RID: 18023 RVA: 0x0040ED88 File Offset: 0x0040DD88
		public byte ReadByte(string name)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			string attribute = this.ᜁ.GetAttribute(name);
			return XmlConvert.ToByte(attribute);
		}

		// Token: 0x06004668 RID: 18024 RVA: 0x0040EDD8 File Offset: 0x0040DDD8
		public Enum ReadEnum(string name, Type enumType)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			string attribute = this.ᜁ.GetAttribute(name);
			return (Enum)Enum.Parse(enumType, attribute);
		}

		// Token: 0x06004669 RID: 18025 RVA: 0x0040EE2C File Offset: 0x0040DE2C
		public Color ReadColor(string name)
		{
			int num = 15;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (name.Length != 0)
					{
						goto IL_00A6;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0090;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 1:
					goto IL_0090;
				case 2:
					if (true)
					{
					}
					break;
				case 3:
					goto IL_0046;
				}
				if (name == null)
				{
					num2 = 3;
				}
				else
				{
					num2 = 0;
				}
			}
			IL_0046:
			throw new ArgumentNullException(ClipboardData.b("᭴ᙶᑸṺ", num));
			IL_0090:
			throw new ArgumentException(ClipboardData.b("᭴ᙶᑸṺ嵼剾ꆀ\uf082\uf184\uf586\ue088\ue58a\uea8c꾎\uf290\uf292ﮔ랖\uf798\uf49a\ue99c뾞쎠욢薤슦쒨\udbaa\ud9ac횮", num));
			IL_00A6:
			string attribute = this.ᜁ.GetAttribute(name);
			return this.ᜀ(attribute);
		}

		// Token: 0x0600466A RID: 18026 RVA: 0x0040EEF8 File Offset: 0x0040DEF8
		private Color ᜀ(string A_0)
		{
			int num = 7;
			A_0 = A_0.Replace(ClipboardData.b("乬", num), string.Empty);
			Color color;
			try
			{
				if (true)
				{
				}
				string text = A_0.Substring(0, 2);
				string text2 = A_0.Substring(2, 2);
				string text3 = A_0.Substring(4, 2);
				string text4 = A_0.Substring(6, 2);
				int num2 = int.Parse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
				int num3 = int.Parse(text2, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
				int num4 = int.Parse(text3, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
				int num5 = int.Parse(text4, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
				color = Color.FromArgb(num2, num3, num4, num5);
			}
			catch
			{
				goto IL_0026;
			}
			goto IL_00C1;
			IL_0026:
			return Color.Empty;
			IL_00C1:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0026;
			default:
				if (false)
				{
				}
				return color;
			}
		}

		// Token: 0x0600466B RID: 18027 RVA: 0x0040EFF4 File Offset: 0x0040DFF4
		public DateTime ReadDateTime(string name)
		{
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (name.Length != 0)
					{
						goto IL_00A6;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0090;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 1:
					goto IL_0090;
				case 3:
					goto IL_0046;
				}
				if (name == null)
				{
					if (true)
					{
					}
					num2 = 3;
				}
				else
				{
					num2 = 0;
				}
			}
			IL_0046:
			throw new ArgumentNullException(ClipboardData.b("ࡥ१ݩ५", num));
			IL_0090:
			throw new ArgumentException(ClipboardData.b("ࡥ१ݩ५乭嵯剱ݳɵ\u0a77፹ቻ\u197dꁿ\ue181\ue583\ue885ꢇ\ue489\ue38b揄낏\uf091\uf193뚕ﶗ\uf799\uec9b\uea9d\ud99f", num));
			IL_00A6:
			string attribute = this.ᜁ.GetAttribute(name);
			return XmlConvert.ToDateTime(attribute, XmlDateTimeSerializationMode.Utc);
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x0600466C RID: 18028 RVA: 0x0040F0C0 File Offset: 0x0040E0C0
		public string TagName
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜁ.LocalName;
			}
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x0600466D RID: 18029 RVA: 0x0040F108 File Offset: 0x0040E108
		public XmlNodeType NodeType
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.ᜁ.NodeType;
			}
		}

		// Token: 0x0600466E RID: 18030 RVA: 0x0040F150 File Offset: 0x0040E150
		public string GetAttributeValue(string name)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return this.ᜁ.GetAttribute(name);
		}

		// Token: 0x0600466F RID: 18031 RVA: 0x0040F198 File Offset: 0x0040E198
		public bool ParseElementType(Type enumType, out Enum elementType)
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				Array array2;
				int num3;
				for (;;)
				{
					string[] array = null;
					array2 = null;
					object obj = null;
					int num2 = 11;
					for (;;)
					{
						string attributeValue;
						switch (num2)
						{
						case 0:
							goto IL_0141;
						case 1:
							goto IL_0096;
						case 2:
							if (num3 >= array.Length)
							{
								num2 = 12;
								continue;
							}
							num2 = 8;
							continue;
						case 3:
							goto IL_0141;
						case 4:
							goto IL_0096;
						case 5:
							goto IL_00BF;
						case 6:
							array = Enum.GetNames(enumType);
							array2 = Enum.GetValues(enumType);
							obj = new object[] { array, array2 };
							XDLSReader.ᜀ.Add(enumType, obj);
							goto IL_01DA;
						case 7:
							if (true)
							{
							}
							if (obj == null)
							{
								num2 = 6;
								continue;
							}
							array = (string[])((object[])obj)[0];
							array2 = (Array)((object[])obj)[1];
							num2 = 4;
							continue;
						case 8:
							if (array[num3] == attributeValue)
							{
								num2 = 9;
								continue;
							}
							num3++;
							num2 = 3;
							continue;
						case 9:
							goto IL_013C;
						case 10:
							obj = XDLSReader.ᜀ[enumType];
							num2 = 5;
							continue;
						case 11:
							if (XDLSReader.ᜀ.ContainsKey(enumType))
							{
								num2 = 10;
								continue;
							}
							goto IL_00BF;
						case 12:
							goto IL_017C;
						}
						break;
						IL_0096:
						attributeValue = this.GetAttributeValue(ClipboardData.b("ᱧ፩ᱫ୭", num));
						num3 = 0;
						num2 = 0;
						continue;
						IL_00BF:
						num2 = 7;
						continue;
						IL_0141:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_01DA:
							num2 = 1;
							break;
						default:
							if (false)
							{
							}
							num2 = 2;
							break;
						}
					}
				}
				IL_013C:
				elementType = (Enum)array2.GetValue(num3);
				return true;
				IL_017C:
				elementType = (Enum)array2.GetValue(0);
				return false;
			}
			}
		}

		// Token: 0x06004670 RID: 18032 RVA: 0x0040F3A0 File Offset: 0x0040E3A0
		public bool ReadChildElement(object value)
		{
			for (;;)
			{
				IL_0020:
				IDocumentSerializable documentSerializable = value as IDocumentSerializable;
				for (;;)
				{
					IL_0027:
					int num = 4;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							IXDLSSerializableCollection ixdlsserializableCollection;
							if (ixdlsserializableCollection != null)
							{
								num = 1;
								continue;
							}
							return false;
						}
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0027;
							default:
							{
								if (false)
								{
								}
								IXDLSSerializableCollection ixdlsserializableCollection;
								this.ᜀ(ixdlsserializableCollection);
								num = 3;
								continue;
							}
							}
							break;
						case 2:
							goto IL_0097;
						case 3:
							goto IL_004B;
						case 4:
						{
							if (documentSerializable != null)
							{
								num = 5;
								continue;
							}
							IXDLSSerializableCollection ixdlsserializableCollection = value as IXDLSSerializableCollection;
							num = 0;
							continue;
						}
						case 5:
							this.ᜀ(documentSerializable);
							num = 2;
							continue;
						}
						goto IL_0020;
					}
				}
			}
			IL_004B:
			IL_0097:
			if (true)
			{
			}
			return true;
		}

		// Token: 0x06004671 RID: 18033 RVA: 0x0040F45C File Offset: 0x0040E45C
		public object ReadChildElement(Type type)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return this.ᜂ.ᜀ(this.ᜁ, type);
		}

		// Token: 0x06004672 RID: 18034 RVA: 0x0040F4AC File Offset: 0x0040E4AC
		public string ReadChildStringContent()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			string empty = string.Empty;
			return this.ᜁ.ReadInnerXml();
		}

		// Token: 0x06004673 RID: 18035 RVA: 0x0040F4FC File Offset: 0x0040E4FC
		public byte[] ReadChildBinaryElement()
		{
			switch (0)
			{
			default:
			{
				byte[] array2;
				byte[] array;
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00F5:
					array = new byte[array2.Length * 2];
					num = 0;
					break;
				default:
					if (false)
					{
					}
					goto IL_0047;
				}
				XmlReader xmlReader;
				int num2;
				for (;;)
				{
					IL_002C:
					switch (num)
					{
					case 0:
						if (xmlReader.EOF)
						{
							num = 3;
							continue;
						}
						goto IL_0094;
					case 1:
						goto IL_0094;
					case 2:
						if (true)
						{
						}
						if (num2 >= array.Length)
						{
							num = 4;
							continue;
						}
						return array2;
					case 3:
						return array2;
					case 4:
						goto IL_00F5;
					}
					goto IL_0047;
					IL_0094:
					num2 = xmlReader.ReadElementContentAsBase64(array, 0, array.Length);
					byte[] array3 = new byte[array2.Length + num2];
					array2.CopyTo(array3, 0);
					Array.Copy(array, 0, array3, array2.Length, num2);
					array2 = array3;
					num = 2;
				}
				return array2;
				IL_0047:
				xmlReader = this.ᜁ;
				num2 = 0;
				array2 = new byte[0];
				array = new byte[1000];
				num = 1;
				goto IL_002C;
			}
			}
		}

		// Token: 0x06004674 RID: 18036 RVA: 0x0040F604 File Offset: 0x0040E604
		internal Image ᜀ()
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return this.ᜀ(false);
		}

		// Token: 0x06004675 RID: 18037 RVA: 0x0040F648 File Offset: 0x0040E648
		internal Image ᜀ(bool A_0)
		{
			Image image;
			for (;;)
			{
				image = null;
				byte[] array = this.ReadChildBinaryElement();
				int num = 0;
				for (;;)
				{
					MemoryStream memoryStream;
					switch (num)
					{
					case 0:
						if (array.Length > 0)
						{
							num = 3;
							continue;
						}
						return image;
					case 1:
						return image;
					case 2:
						return image;
					case 3:
						goto IL_006D;
					case 4:
						image = new Metafile(memoryStream);
						num = 2;
						continue;
					case 5:
						if (!A_0)
						{
							image = new Bitmap(memoryStream);
							num = 1;
							continue;
						}
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_006D;
						default:
							if (false)
							{
							}
							num = 4;
							continue;
						}
						break;
					}
					break;
					IL_006D:
					memoryStream = new MemoryStream(array);
					num = 5;
				}
			}
			return image;
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x06004676 RID: 18038 RVA: 0x0040F708 File Offset: 0x0040E708
		public XmlReader InnerReader
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.ᜁ;
			}
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x06004677 RID: 18039 RVA: 0x0040F74C File Offset: 0x0040E74C
		public IXDLSAttributeReader AttributeReader
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this;
			}
		}

		// Token: 0x06004678 RID: 18040 RVA: 0x0040F788 File Offset: 0x0040E788
		private void ᜀ(IDocumentSerializable A_0)
		{
			int num = 15;
			int num2 = 7;
			for (;;)
			{
				bool flag;
				int depth;
				switch (num2)
				{
				case 0:
					goto IL_0087;
				case 1:
					if (flag)
					{
						num2 = 15;
						continue;
					}
					return;
				case 2:
					if (this.ᜁ.Depth > depth)
					{
						num2 = 5;
						continue;
					}
					goto IL_01FB;
				case 3:
					return;
				case 4:
					if (!A_0.ReadXmlContent(this))
					{
						num2 = 9;
						continue;
					}
					goto IL_0228;
				case 5:
					if (true)
					{
					}
					num2 = 10;
					continue;
				case 6:
					this.ᜁ.ReadEndElement();
					goto IL_01A8;
				case 8:
					A_0.XDLSHolder.ID = XmlConvert.ToInt32(this.ᜁ.GetAttribute(ClipboardData.b("ᱴ፶", num)));
					num2 = 13;
					continue;
				case 9:
					this.ᜁ.Skip();
					num2 = 17;
					continue;
				case 10:
					if (this.ᜁ.EOF)
					{
						num2 = 11;
						continue;
					}
					num2 = 12;
					continue;
				case 11:
					goto IL_01FB;
				case 12:
					if (this.ᜁ.NodeType != XmlNodeType.Element)
					{
						num2 = 14;
						continue;
					}
					num2 = 4;
					continue;
				case 13:
					goto IL_025B;
				case 14:
					this.ᜁ.Read();
					num2 = 20;
					continue;
				case 15:
					num2 = 19;
					continue;
				case 16:
					num2 = 23;
					continue;
				case 17:
					goto IL_0228;
				case 18:
					goto IL_0287;
				case 19:
					goto IL_0228;
				case 20:
					goto IL_0228;
				case 21:
					if (!this.ᜁ.HasAttributes)
					{
						goto IL_0287;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01A8;
					default:
						if (false)
						{
						}
						num2 = 16;
						continue;
					}
					break;
				case 22:
					if (this.ᜁ.NodeType == XmlNodeType.EndElement)
					{
						num2 = 6;
						continue;
					}
					return;
				case 23:
					if (this.ᜁ.MoveToAttribute(ClipboardData.b("ᱴ፶", num)))
					{
						num2 = 8;
						continue;
					}
					goto IL_025B;
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 21;
				continue;
				IL_01A8:
				num2 = 3;
				continue;
				IL_01FB:
				num2 = 22;
				continue;
				IL_0228:
				num2 = 2;
				continue;
				IL_025B:
				A_0.ReadXmlAttributes(this);
				this.ᜁ.MoveToElement();
				num2 = 18;
				continue;
				IL_0287:
				flag = !this.ᜁ.IsEmptyElement;
				depth = this.ᜁ.Depth;
				this.ᜁ.ReadStartElement();
				num2 = 1;
			}
			IL_0087:
			this.ᜁ.Skip();
		}

		// Token: 0x06004679 RID: 18041 RVA: 0x0040FA8C File Offset: 0x0040EA8C
		private void ᜀ(IXDLSSerializableCollection A_0)
		{
			for (;;)
			{
				bool flag = !this.ᜁ.IsEmptyElement;
				int depth = this.ᜁ.Depth;
				this.ᜁ.ReadStartElement();
				int num = 9;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00F9;
					case 1:
						num = 6;
						continue;
					case 2:
					{
						IDocumentSerializable documentSerializable = A_0.AddNewItem(this);
						this.ᜀ(documentSerializable);
						num = 11;
						continue;
					}
					case 3:
						goto IL_0138;
					case 4:
						if (this.ᜁ.NodeType == XmlNodeType.EndElement)
						{
							num = 5;
							continue;
						}
						return;
					case 5:
						this.ᜁ.ReadEndElement();
						num = 12;
						continue;
					case 6:
						if (this.ᜁ.EOF)
						{
							num = 0;
							continue;
						}
						num = 10;
						continue;
					case 7:
						goto IL_013A;
					case 8:
						if (this.ᜁ.Depth > depth)
						{
							num = 1;
							continue;
						}
						goto IL_00F9;
					case 9:
						if (flag)
						{
							num = 14;
							continue;
						}
						return;
					case 10:
						if (this.ᜁ.NodeType != XmlNodeType.Element)
						{
							num = 13;
							continue;
						}
						num = 15;
						continue;
					case 11:
						goto IL_013A;
					case 12:
						goto IL_0179;
					case 13:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0138;
						default:
							if (false)
							{
							}
							this.ᜁ.Read();
							num = 7;
							continue;
						}
						break;
					case 14:
						num = 3;
						continue;
					case 15:
						if (this.ᜁ.LocalName == A_0.TagItemName)
						{
							num = 2;
							continue;
						}
						goto IL_013A;
					}
					break;
					IL_00F9:
					num = 4;
					continue;
					IL_013A:
					num = 8;
					continue;
					IL_0138:
					goto IL_013A;
				}
			}
			IL_0179:
			if (true)
			{
			}
		}

		// Token: 0x0600467A RID: 18042 RVA: 0x0040FC88 File Offset: 0x0040EC88
		// Note: this type is marked as 'beforefieldinit'.
		static XDLSReader()
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			XDLSReader.ᜀ = new Dictionary<Type, object>();
		}

		// Token: 0x040036A5 RID: 13989
		private bool \u2593\u0091\u0090\u00A8;

		// Token: 0x040036A6 RID: 13990
		private static Dictionary<Type, object> ᜀ;

		// Token: 0x040036A7 RID: 13991
		private XmlReader ᜁ;

		// Token: 0x040036A8 RID: 13992
		private spr\u1B3B ᜂ = new spr\u1B3B();
	}
}
