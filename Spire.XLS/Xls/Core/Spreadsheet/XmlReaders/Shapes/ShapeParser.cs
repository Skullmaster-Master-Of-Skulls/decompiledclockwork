using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlSerialization;

namespace Spire.Xls.Core.Spreadsheet.XmlReaders.Shapes
{
	// Token: 0x020001AE RID: 430
	public abstract class ShapeParser
	{
		// Token: 0x06001754 RID: 5972
		public abstract XlsShape ParseShapeType(XmlReader reader, ShapeCollectionBase shapes);

		// Token: 0x06001755 RID: 5973
		public abstract bool ParseShape(XmlReader reader, XlsShape defaultShape, RelationsCollection relations, string parentItemPath);

		// Token: 0x06001756 RID: 5974 RVA: 0x000E1310 File Offset: 0x000E0310
		public static Stream ReadNodeAsStream(XmlReader reader)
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
			return ShapeParser.ReadNodeAsStream(reader, false);
		}

		// Token: 0x06001757 RID: 5975 RVA: 0x000E1354 File Offset: 0x000E0354
		public static Stream ReadNodeAsStream(XmlReader reader, bool writeNamespaces)
		{
			int num = 5;
			while (reader == null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				if (true)
				{
				}
				if (false)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("䤺堼帾╀♂㝄", num));
			}
			MemoryStream memoryStream = new MemoryStream();
			XmlWriter xmlWriter = UtilityMethods.ᜀ(memoryStream, Encoding.UTF8);
			xmlWriter.WriteNode(reader, writeNamespaces);
			xmlWriter.Flush();
			return memoryStream;
		}

		// Token: 0x06001758 RID: 5976 RVA: 0x000E13D4 File Offset: 0x000E03D4
		public static void WriteNodeFromStream(XmlWriter writer, Stream stream)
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
			ShapeParser.WriteNodeFromStream(writer, stream, false);
		}

		// Token: 0x06001759 RID: 5977 RVA: 0x000E1418 File Offset: 0x000E0418
		public static void WriteNodeFromStream(XmlWriter writer, Stream stream, bool writeNamespaces)
		{
			int num = 8;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (stream == null)
					{
						num2 = 1;
						continue;
					}
					goto IL_00A1;
				case 1:
					goto IL_0083;
				case 3:
					goto IL_0034;
				}
				if (writer == null)
				{
					num2 = 3;
				}
				else
				{
					num2 = 0;
				}
			}
			IL_0034:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				IL_00A1:
				XmlReader xmlReader = UtilityMethods.ᜀ(stream);
				writer.WriteNode(xmlReader, writeNamespaces);
				writer.Flush();
				return;
			}
			default:
				if (false)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("䤽㈿⭁ぃ⍅㩇", num));
			}
			IL_0083:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䴽㐿ぁ⅃❅╇", num));
		}

		// Token: 0x0600175A RID: 5978 RVA: 0x000E14DC File Offset: 0x000E04DC
		protected void ParseAnchor(XmlReader reader, XlsShape shape)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00AB;
					case 1:
					{
						if (shape == null)
						{
							num2 = 5;
							continue;
						}
						string text = reader.ReadElementContentAsString();
						string[] array = text.Split(new char[] { ',' });
						num2 = 6;
						continue;
					}
					case 3:
						goto IL_0067;
					case 4:
						if (true)
						{
						}
						goto IL_00AB;
					case 5:
						goto IL_00A6;
					case 6:
					{
						string[] array;
						if (array.Length != 8)
						{
							num2 = 8;
							continue;
						}
						int num3 = 0;
						int num4 = array.Length;
						num2 = 0;
						continue;
					}
					case 7:
						goto IL_00C7;
					case 8:
						goto IL_0144;
					case 9:
					{
						int num3;
						int num4;
						if (num3 >= num4)
						{
							num2 = 7;
							continue;
						}
						string[] array;
						array[num3] = array[num3].Trim();
						num3++;
						num2 = 4;
						continue;
					}
					}
					if (reader == null)
					{
						num2 = 3;
						continue;
					}
					num2 = 1;
					continue;
					IL_00AB:
					num2 = 9;
				}
				IL_0067:
				throw new ArgumentNullException(RecordTableEnumerator.b("ぁ⅃❅ⱇ⽉㹋", num));
				IL_00A6:
				throw new ArgumentNullException(RecordTableEnumerator.b("ㅁⱃ❅㡇⽉", num));
				IL_00C7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A6;
				default:
				{
					if (false)
					{
					}
					sprᮋ sprᮋ = shape.ClientAnchor;
					string[] array;
					int num5 = int.Parse(array[0]);
					int num6 = int.Parse(array[1]);
					sprᮋ.ᜇ(num5);
					sprᮋ.ᜀ(shape.ᜆ(num5 + 1, num6, true));
					shape.ᜐ();
					num5 = int.Parse(array[2]);
					num6 = int.Parse(array[3]);
					sprᮋ.ᜆ(num5);
					sprᮋ.ᜁ(shape.ᜆ(num5 + 1, num6, false));
					num5 = int.Parse(array[4]);
					num6 = int.Parse(array[5]);
					sprᮋ.ᜂ(num5);
					sprᮋ.ᜃ(shape.ᜆ(num5 + 1, num6, true));
					num5 = int.Parse(array[6]);
					num6 = int.Parse(array[7]);
					sprᮋ.ᜅ(num5);
					sprᮋ.ᜄ(shape.ᜆ(num5 + 1, num6, false));
					shape.UpdateHeight();
					shape.UpdateWidth();
					return;
				}
				}
				IL_0144:
				throw new XmlException(RecordTableEnumerator.b("ᕁ㙃⥅♇ⵉ汋⽍㹏ㅑ㱓㥕⩗穙㩛ㅝ\u125fཡգብ", num));
			}
			}
		}

		// Token: 0x0600175B RID: 5979 RVA: 0x000E1740 File Offset: 0x000E0740
		protected Dictionary<string, string> SplitStyle(string styleValue)
		{
			switch (0)
			{
			default:
			{
				Dictionary<string, string> dictionary;
				for (;;)
				{
					dictionary = new Dictionary<string, string>();
					int num = 4;
					for (;;)
					{
						int num3;
						switch (num)
						{
						case 0:
							goto IL_00E4;
						case 1:
						{
							int num2;
							if (num2 >= 0)
							{
								num = 7;
								continue;
							}
							goto IL_005B;
						}
						case 2:
						{
							string[] array = styleValue.Split(new char[] { ';' });
							num3 = 0;
							int num4 = array.Length;
							num = 8;
							continue;
						}
						case 3:
							goto IL_005B;
						case 4:
							if (styleValue != null)
							{
								num = 2;
								continue;
							}
							goto IL_0137;
						case 5:
							goto IL_0137;
						case 6:
						{
							int num4;
							if (num3 >= num4)
							{
								num = 5;
								continue;
							}
							string[] array;
							string text = array[num3];
							int num2 = text.IndexOf(':');
							num = 1;
							continue;
						}
						case 7:
						{
							int num2;
							string text;
							string text2 = text.Substring(0, num2).Trim();
							string text3 = text.Substring(num2 + 1, text.Length - num2 - 1).Trim();
							dictionary.Add(text2, text3);
							num = 3;
							continue;
						}
						case 8:
							goto IL_00E4;
						}
						break;
						IL_005B:
						num3++;
						if (true)
						{
						}
						num = 0;
						continue;
						IL_00E4:
						num = 6;
						continue;
						IL_0137:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						}
						goto Block_4;
					}
				}
				Block_4:
				if (false)
				{
				}
				return dictionary;
			}
			}
		}
	}
}
