using System;
using System.IO;
using System.Text;
using System.Xml;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlReaders.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlSerialization;

// Token: 0x0200046D RID: 1133
internal class spr\u181F : ShapeParser
{
	// Token: 0x0600457B RID: 17787 RVA: 0x002A66F8 File Offset: 0x002A56F8
	public virtual XlsShape ᜀ(XmlReader A_0, ShapeCollectionBase A_1)
	{
		int num = 10;
		for (;;)
		{
			IL_0009:
			int num2 = 5;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0009;
				default:
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						if (!A_0.MoveToAttribute(RecordTableEnumerator.b("㌿㉁ぃ", num), RecordTableEnumerator.b("㔿ぁ⩃籅㭇⥉\u244b⭍㵏㍑❓筕㕗㍙㽛ⱝཟᅡ\u0b63eᱧ䝩ཫŭᵯ䡱\u1b73ၵṷ፹ύ᭽멿\ued81\ue283\ue085\ue187\ue989\ue98b", num)))
						{
							num2 = 3;
							continue;
						}
						goto IL_00EE;
					case 1:
						goto IL_00EC;
					case 2:
						if (A_1 == null)
						{
							num2 = 1;
							continue;
						}
						num2 = 0;
						continue;
					case 3:
						goto IL_0099;
					case 4:
						goto IL_0060;
					}
					if (true)
					{
					}
					if (A_0 == null)
					{
						num2 = 4;
					}
					else
					{
						num2 = 2;
					}
					break;
				}
			}
		}
		IL_0060:
		throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
		IL_0099:
		throw new XmlException();
		IL_00EC:
		throw new ArgumentNullException(RecordTableEnumerator.b("〿⍁㙃⍅♇㹉", num));
		IL_00EE:
		int num3 = int.Parse(A_0.Value);
		A_0.MoveToElement();
		this.ᜀ(num3, A_0, A_1);
		return new XlsShape(A_1.AppImplementation, A_1);
	}

	// Token: 0x0600457C RID: 17788 RVA: 0x002A6820 File Offset: 0x002A5820
	public virtual bool ᜀ(XmlReader A_0, XlsShape A_1, RelationsCollection A_2, string A_3)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			MemoryStream memoryStream;
			for (;;)
			{
				XlsShape xlsShape = (XlsShape)A_1.Clone(A_1.Parent);
				memoryStream = new MemoryStream();
				XmlWriter xmlWriter = UtilityMethods.ᜀ(memoryStream, Encoding.UTF8);
				xmlWriter.WriteNode(A_0, false);
				xmlWriter.Flush();
				xlsShape.XmlDataStream = memoryStream;
				memoryStream.Position = 0L;
				A_0 = UtilityMethods.ᜀ(memoryStream);
				A_0.Read();
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						string value = A_0.Value;
						xlsShape.ImageRelation = (sprᦨ)A_2[value].ᜁ();
						xlsShape.ImageRelationId = value;
						num2 = 1;
						continue;
					}
					case 1:
						goto IL_01E8;
					case 2:
						num2 = 4;
						continue;
					case 3:
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("似娾ⵀ⩂⅄", num), RecordTableEnumerator.b("䠼䴾⽀祂㙄⑆ⅈ⹊⁌⹎≐繒㡔㹖㩘⥚㉜ⱞ\u0e60բᅤ䩦੨Ѫl啮Ṱᕲ፴Ṷ\u1a78Ṻ䝼ၾ\ue780\ue582\uec84\ue486\uec88", num)))
						{
							num2 = 0;
							continue;
						}
						goto IL_01EA;
					case 4:
						if (A_0.LocalName == RecordTableEnumerator.b("吼刾\u2040⑂⁄⍆⡈㽊ⱌ", num))
						{
							num2 = 10;
							continue;
						}
						goto IL_00B7;
					case 5:
						goto IL_017A;
					case 6:
						goto IL_015A;
					case 7:
						goto IL_015A;
					case 8:
						if (A_0.NodeType != XmlNodeType.Element)
						{
							goto IL_00B7;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00CF;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					case 9:
						if (A_0.NodeType == XmlNodeType.None)
						{
							num2 = 5;
							continue;
						}
						num2 = 8;
						continue;
					case 10:
						goto IL_00CF;
					}
					break;
					IL_00B7:
					A_0.Read();
					num2 = 6;
					continue;
					IL_00CF:
					if (true)
					{
					}
					num2 = 3;
					continue;
					IL_015A:
					num2 = 9;
				}
			}
			IL_017A:
			IL_01E8:
			IL_01EA:
			memoryStream.Position = 0L;
			return true;
		}
		}
	}

	// Token: 0x0600457D RID: 17789 RVA: 0x002A6A20 File Offset: 0x002A5A20
	private void ᜀ(int A_0, XmlReader A_1, ShapeCollectionBase A_2)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_009E;
				case 1:
					goto IL_004F;
				case 2:
					if (A_2 == null)
					{
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					goto IL_00B4;
				}
				if (A_1 != null)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
				}
				num2 = 1;
			}
			IL_004F:
			throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
			IL_009E:
			throw new ArgumentNullException(RecordTableEnumerator.b("㌿⩁⅃⍅㱇", num));
			IL_00B4:
			MemoryStream memoryStream = new MemoryStream();
			XmlWriter xmlWriter = UtilityMethods.ᜀ(memoryStream, Encoding.UTF8);
			xmlWriter.WriteNode(A_1, false);
			xmlWriter.Flush();
			XlsWorksheetBase worksheetBase = A_2.WorksheetBase;
			sprᥑ sprᥑ = new sprᥑ(memoryStream);
			worksheetBase.DataHolder.ᜋ().ᜍ().ᜄ()[A_0] = sprᥑ;
			worksheetBase.UnknownVmlShapes = true;
			return;
		}
		}
	}
}
