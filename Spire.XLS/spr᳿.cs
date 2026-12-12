using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Interfaces;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Charts;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlReaders.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlSerialization;

// Token: 0x02000581 RID: 1409
internal class spr\u1CFF
{
	// Token: 0x060054CA RID: 21706 RVA: 0x00354678 File Offset: 0x00353678
	static spr\u1CFF()
	{
		int num = 7;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u1CFF.ᜀ = new Dictionary<ChartLinePatternType, KeyValuePair<string, string>>();
		spr\u1CFF.ᜁ = new string[9][];
		spr\u1CFF.ᜂ = new string[9][];
		spr\u1CFF.ᜃ = new string[6][];
		spr\u1CFF.ᜄ = new string[13][];
		spr\u1CFF.ᜅ = new string[11][];
		spr\u1CFF.ᜆ = new string[15][];
		spr\u1CFF.ᜀ.Add(ChartLinePatternType.Solid, new KeyValuePair<string, string>(RecordTableEnumerator.b("丼倾ⵀ⩂⅄", num), string.Empty));
		spr\u1CFF.ᜀ.Add(ChartLinePatternType.Dash, new KeyValuePair<string, string>(RecordTableEnumerator.b("儼堾Հ≂㙄⽆", num), string.Empty));
		spr\u1CFF.ᜀ.Add(ChartLinePatternType.Dot, new KeyValuePair<string, string>(RecordTableEnumerator.b("丼䘾㉀\u0742⑄㑆ⅈ", num), string.Empty));
		spr\u1CFF.ᜀ.Add(ChartLinePatternType.DashDot, new KeyValuePair<string, string>(RecordTableEnumerator.b("儼堾Հ≂㙄⽆\u0d48⑊㥌", num), string.Empty));
		spr\u1CFF.ᜀ.Add(ChartLinePatternType.DashDotDot, new KeyValuePair<string, string>(RecordTableEnumerator.b("儼堾Հ≂㙄⽆\u0d48⑊㥌\u0b4e㹐❒", num), string.Empty));
		spr\u1CFF.ᜀ.Add(ChartLinePatternType.DarkGray, new KeyValuePair<string, string>(RecordTableEnumerator.b("丼倾ⵀ⩂⅄", num), RecordTableEnumerator.b("䴼尾㕀瑂灄", num)));
		spr\u1CFF.ᜀ.Add(ChartLinePatternType.MediumGray, new KeyValuePair<string, string>(RecordTableEnumerator.b("丼倾ⵀ⩂⅄", num), RecordTableEnumerator.b("䴼尾㕀療畄", num)));
		spr\u1CFF.ᜀ.Add(ChartLinePatternType.LightGray, new KeyValuePair<string, string>(RecordTableEnumerator.b("丼倾ⵀ⩂⅄", num), RecordTableEnumerator.b("䴼尾㕀煂灄", num)));
		spr\u1CFF.ᜁ[0] = new string[]
		{
			RecordTableEnumerator.b("࠼\u0f3e祀獂畄", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("\u0e3c\u073e灀獂畄", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("儼", num),
			RecordTableEnumerator.b("\u0d3c", num)
		};
		spr\u1CFF.ᜁ[1] = new string[]
		{
			RecordTableEnumerator.b("࠼\u0f3e祀獂畄", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("\u0e3c\u073e灀獂畄", num),
			RecordTableEnumerator.b("༼࠾煀獂畄睆祈", num),
			RecordTableEnumerator.b("䤼匾", num),
			RecordTableEnumerator.b("\u0d3c", num)
		};
		spr\u1CFF.ᜁ[2] = new string[]
		{
			RecordTableEnumerator.b("࠼\u0f3e祀獂畄", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("\u0e3c\u073e灀獂畄", num),
			RecordTableEnumerator.b("࠼\u0b3e煀獂畄睆祈", num),
			RecordTableEnumerator.b("䤼", num),
			RecordTableEnumerator.b("\u0d3c", num)
		};
		spr\u1CFF.ᜁ[3] = new string[]
		{
			RecordTableEnumerator.b("࠼\u0f3e祀獂畄", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("\u0e3c\u073e灀獂畄", num),
			RecordTableEnumerator.b("\u0c3c\u0c3e瑀獂畄睆祈筊", num),
			RecordTableEnumerator.b("弼䴾", num),
			RecordTableEnumerator.b("\u0d3c", num)
		};
		spr\u1CFF.ᜁ[4] = new string[]
		{
			RecordTableEnumerator.b("\u0b3c\u0c3e瑀獂畄", num),
			RecordTableEnumerator.b("\u0c3c\u0f3e獀獂畄睆", num),
			RecordTableEnumerator.b("\u0c3c\u0f3e獀獂畄睆", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("帼䬾㍀", num),
			RecordTableEnumerator.b("\u0d3c", num)
		};
		spr\u1CFF.ᜁ[5] = new string[]
		{
			RecordTableEnumerator.b("࠼\u0f3e祀獂畄", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("\u0e3c\u073e灀獂畄", num),
			RecordTableEnumerator.b("\u0c3c\u093e獀獂畄睆祈筊", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("\u0d3c", num)
		};
		spr\u1CFF.ᜁ[6] = new string[]
		{
			RecordTableEnumerator.b("࠼\u0f3e祀獂畄", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("\u0e3c\u073e灀獂畄", num),
			RecordTableEnumerator.b("\u0c3c\u0f3e祀獂畄睆祈筊", num),
			RecordTableEnumerator.b("似", num),
			RecordTableEnumerator.b("\u0d3c", num)
		};
		spr\u1CFF.ᜁ[7] = new string[]
		{
			RecordTableEnumerator.b("࠼\u0f3e祀獂畄", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("\u0e3c\u073e灀獂畄", num),
			RecordTableEnumerator.b("\u0c3c\u073e础獂畄睆祈筊", num),
			RecordTableEnumerator.b("弼匾", num),
			RecordTableEnumerator.b("\u0d3c", num)
		};
		spr\u1CFF.ᜁ[8] = new string[]
		{
			RecordTableEnumerator.b("࠼\u0f3e祀獂畄", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("\u0e3c\u073e灀獂畄", num),
			RecordTableEnumerator.b("Լ\u0e3e煀獂畄睆祈", num),
			RecordTableEnumerator.b("䤼䴾", num),
			RecordTableEnumerator.b("\u0d3c", num)
		};
		spr\u1CFF.ᜂ[0] = new string[]
		{
			RecordTableEnumerator.b("\u0b3c\u0c3e瑀獂畄", num),
			RecordTableEnumerator.b("࠼\u0f3e祀獂畄", num),
			RecordTableEnumerator.b("Լ\u0e3e煀獂畄睆祈", num)
		};
		spr\u1CFF.ᜂ[1] = new string[]
		{
			RecordTableEnumerator.b("\u0b3c\u0c3e瑀獂畄", num),
			RecordTableEnumerator.b("࠼\u0f3e祀獂畄", num),
			RecordTableEnumerator.b("\u0c3c\u093e獀獂畄睆祈筊", num)
		};
		spr\u1CFF.ᜂ[2] = new string[]
		{
			RecordTableEnumerator.b("\u0b3c\u0c3e瑀獂畄", num),
			RecordTableEnumerator.b("࠼\u0f3e祀獂畄", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num)
		};
		spr\u1CFF.ᜂ[3] = new string[]
		{
			RecordTableEnumerator.b("\u0b3c\u0c3e瑀獂畄", num),
			RecordTableEnumerator.b("࠼\u0f3e祀獂畄", num),
			RecordTableEnumerator.b("\u0c3c\u0f3e祀獂畄睆祈筊", num)
		};
		spr\u1CFF.ᜂ[4] = new string[]
		{
			RecordTableEnumerator.b("\u0b3c\u0c3e瑀獂畄", num),
			RecordTableEnumerator.b("࠼\u0f3e祀獂畄", num),
			RecordTableEnumerator.b("\u0c3c\u073e础獂畄睆祈筊", num)
		};
		spr\u1CFF.ᜂ[5] = new string[]
		{
			RecordTableEnumerator.b("\u0b3c\u0c3e瑀獂畄", num),
			RecordTableEnumerator.b("࠼\u0f3e祀獂畄", num),
			RecordTableEnumerator.b("༼࠾煀獂畄睆祈", num)
		};
		spr\u1CFF.ᜂ[6] = new string[]
		{
			RecordTableEnumerator.b("\u0c3c\u0e3e畀灂畄睆", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num)
		};
		spr\u1CFF.ᜂ[7] = new string[]
		{
			RecordTableEnumerator.b("\u0b3c\u0c3e瑀獂畄", num),
			RecordTableEnumerator.b("࠼\u0f3e祀獂畄", num),
			RecordTableEnumerator.b("࠼\u0b3e煀獂畄睆祈", num)
		};
		spr\u1CFF.ᜂ[8] = new string[]
		{
			RecordTableEnumerator.b("\u0b3c\u0c3e瑀獂畄", num),
			RecordTableEnumerator.b("࠼\u0f3e祀獂畄", num),
			RecordTableEnumerator.b("\u0c3c\u0c3e瑀獂畄睆祈筊", num)
		};
		spr\u1CFF.ᜃ[0] = new string[]
		{
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num)
		};
		spr\u1CFF.ᜃ[1] = new string[]
		{
			RecordTableEnumerator.b("\u0a3c\u093e獀獂畄", num),
			RecordTableEnumerator.b("\u0c3c\u073e础獂畄睆祈筊", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("༼\u0c3e煀獂畄", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("\u103c\u0e3e獀獂畄睆祈筊", num),
			RecordTableEnumerator.b("弼匾", num),
			RecordTableEnumerator.b("\u0d3c", num)
		};
		spr\u1CFF.ᜃ[2] = new string[]
		{
			RecordTableEnumerator.b("\u0a3c\u093e獀獂畄", num),
			RecordTableEnumerator.b("༼࠾煀獂畄睆祈", num),
			RecordTableEnumerator.b("\u0c3c\u0d3e癀獂畄", num),
			RecordTableEnumerator.b("\u103c\u0d3e牀獂畄睆", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("\u103c\u073e煀獂煄睆祈", num),
			RecordTableEnumerator.b("弼匾", num),
			RecordTableEnumerator.b("\u0d3c", num)
		};
		spr\u1CFF.ᜃ[3] = new string[]
		{
			RecordTableEnumerator.b("\u0a3c\u093e獀獂畄", num),
			RecordTableEnumerator.b("\u0c3c\u0c3e瑀獂畄睆祈筊", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("༼\u0c3e煀獂畄", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("\u0c3c\u0d3e煀獂畄睆祈", num),
			RecordTableEnumerator.b("弼䴾", num),
			RecordTableEnumerator.b("\u0d3c", num)
		};
		spr\u1CFF.ᜃ[4] = new string[]
		{
			RecordTableEnumerator.b("\u0a3c\u093e獀獂畄", num),
			RecordTableEnumerator.b("Լ\u0e3e煀獂畄睆祈", num),
			RecordTableEnumerator.b("\u0c3c\u0d3e癀獂畄", num),
			RecordTableEnumerator.b("\u103c\u0d3e牀獂畄睆", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("Լ\u0f3e煀睂畄睆", num),
			RecordTableEnumerator.b("弼䴾", num),
			RecordTableEnumerator.b("\u0d3c", num)
		};
		spr\u1CFF.ᜃ[5] = new string[]
		{
			RecordTableEnumerator.b("\u0c3c\u0a3e獀睂畄睆", num),
			RecordTableEnumerator.b("࠼\u0b3e煀獂畄睆祈", num),
			RecordTableEnumerator.b("\u0e3c\u0e3e癀療畄睆", num),
			RecordTableEnumerator.b("\u103c\u0e3e础獂畄睆", num),
			RecordTableEnumerator.b("м\u0f3e煀獂畄", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("\u0d3c", num)
		};
		spr\u1CFF.ᜄ[0] = new string[]
		{
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num)
		};
		spr\u1CFF.ᜄ[1] = new string[]
		{
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("尼儾♀⽂⁄", num)
		};
		spr\u1CFF.ᜄ[2] = new string[]
		{
			RecordTableEnumerator.b("\u0c3c\u0e3e畀灂畄睆", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("尼䴾㕀\u0742⁄⑆♈", num)
		};
		spr\u1CFF.ᜄ[3] = new string[]
		{
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num)
		};
		spr\u1CFF.ᜄ[4] = new string[]
		{
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("帼倾⽀㕂⁄㽆", num)
		};
		spr\u1CFF.ᜄ[5] = new string[]
		{
			RecordTableEnumerator.b("\u0c3c\u093e瑀牂畄睆", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("帼倾⹀⽂ᙄ⭆⡈╊㥌", num)
		};
		spr\u1CFF.ᜄ[6] = new string[]
		{
			RecordTableEnumerator.b("\u0c3c\u0c3e础瑂畄睆", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("帼䴾⹀あ㙄", num)
		};
		spr\u1CFF.ᜄ[7] = new string[]
		{
			RecordTableEnumerator.b("\u0c3c\u0c3e础瑂畄睆", num),
			RecordTableEnumerator.b("\u0c3c\u0c3e础瑂畄睆", num),
			RecordTableEnumerator.b("夼嘾㝀ⱂㅄ", num)
		};
		spr\u1CFF.ᜄ[8] = new string[]
		{
			RecordTableEnumerator.b("\u0c3c\u0e3e畀灂畄睆", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("唼帾㍀❂D⍆⹈⹊", num)
		};
		spr\u1CFF.ᜄ[9] = new string[]
		{
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("似娾ⵀ≂㵄≆ⵈɊ⍌㱎㑐❒", num)
		};
		spr\u1CFF.ᜄ[10] = new string[]
		{
			RecordTableEnumerator.b("\u0c3c\u0f3e灀畂畄睆", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("似嘾⍀⽂⁄㍆", num)
		};
		spr\u1CFF.ᜄ[11] = new string[]
		{
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("匼䨾ⵀ⽂", num),
			RecordTableEnumerator.b("丼匾⹀㍂⁄", num)
		};
		spr\u1CFF.ᜄ[12] = new string[]
		{
			RecordTableEnumerator.b("\u0c3c\u0a3e獀睂畄睆", num),
			RecordTableEnumerator.b("࠼\u0f3e祀獂畄", num),
			RecordTableEnumerator.b("丼倾❀㝂ᝄ⡆㱈╊⥌", num)
		};
		spr\u1CFF.ᜅ[0] = new string[] { RecordTableEnumerator.b("值帾㕀㝂⁄", num) };
		spr\u1CFF.ᜅ[1] = new string[] { RecordTableEnumerator.b("匼䨾ⵀ⽂", num) };
		spr\u1CFF.ᜅ[2] = new string[] { RecordTableEnumerator.b("䴼匾\u2040あㅄ⹆⩈", num) };
		spr\u1CFF.ᜅ[3] = new string[] { RecordTableEnumerator.b("值娾㕀≂⥄", num) };
		spr\u1CFF.ᜅ[4] = new string[] { RecordTableEnumerator.b("夼吾р❂≄≆", num) };
		spr\u1CFF.ᜅ[5] = new string[] { RecordTableEnumerator.b("丼倾❀㝂D⍆⹈⹊", num) };
		spr\u1CFF.ᜅ[6] = new string[] { RecordTableEnumerator.b("嬼匾\u2040㝂", num) };
		spr\u1CFF.ᜅ[7] = new string[] { RecordTableEnumerator.b("儼娾♀≂♄㹆Ṉ≊㽌⩎㝐⅒㑔㩖㱘", num) };
		spr\u1CFF.ᜅ[8] = new string[] { RecordTableEnumerator.b("䴼倾㙀❂⁄㕆", num) };
		spr\u1CFF.ᜅ[9] = new string[] { RecordTableEnumerator.b("䤼䴾\u2040ⵂ㙄⭆㱈⡊⡌ⅎ═\u0352㩔⁖㵘㹚⽜", num) };
		spr\u1CFF.ᜅ[10] = new string[] { RecordTableEnumerator.b("值帾㕀㝂⁄", num) };
		spr\u1CFF.ᜆ[0] = new string[] { RecordTableEnumerator.b("䤼圾㍀♂⁄ᝆ㵈", num) };
		spr\u1CFF.ᜆ[1] = new string[] { RecordTableEnumerator.b("弼帾ⵀ≂⭄⑆ⱈ⽊", num) };
		spr\u1CFF.ᜆ[2] = new string[] { RecordTableEnumerator.b("弼䴾⡀⑂ⵄ㍆ᭈ⑊≌≎", num) };
		spr\u1CFF.ᜆ[3] = new string[] { RecordTableEnumerator.b("帼圾⡀⽂⥄㹆", num) };
		spr\u1CFF.ᜆ[4] = new string[] { RecordTableEnumerator.b("帼倾⽀㝂㝄♆㩈㽊\u244cⅎ㙐", num) };
		spr\u1CFF.ᜆ[5] = new string[] { RecordTableEnumerator.b("嬼匾\u2040㝂", num) };
		spr\u1CFF.ᜆ[6] = new string[] { RecordTableEnumerator.b("嬼匾⹀ⱂ⅄", num) };
		spr\u1CFF.ᜆ[7] = new string[] { RecordTableEnumerator.b("嬼䴾⑀♂㽄⹆❈ⱊ", num) };
		spr\u1CFF.ᜆ[8] = new string[] { RecordTableEnumerator.b("娼匾⹀㑂", num) };
		spr\u1CFF.ᜆ[9] = new string[] { RecordTableEnumerator.b("唼帾㍀あⵄ", num) };
		spr\u1CFF.ᜆ[10] = new string[] { RecordTableEnumerator.b("值倾㍀ⵂⱄ⥆⹈", num) };
		spr\u1CFF.ᜆ[11] = new string[] { RecordTableEnumerator.b("丼倾❀㝂", num) };
		spr\u1CFF.ᜆ[12] = new string[] { RecordTableEnumerator.b("丼䨾⽀ㅂⱄ㑆ⱈ", num) };
		spr\u1CFF.ᜆ[13] = new string[] { RecordTableEnumerator.b("丼䨾⽀あ⁄㍆", num) };
		spr\u1CFF.ᜆ[14] = new string[] { RecordTableEnumerator.b("䤼䠾⹀ፂㅄ", num) };
	}

	// Token: 0x060054CB RID: 21707 RVA: 0x00355A98 File Offset: 0x00354A98
	public static void ᜀ(XmlWriter A_0, IChartFillBorder A_1, XlsChart A_2, bool A_3)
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
		spr\u1CFF.ᜀ(A_0, A_1, A_2, A_3, false);
	}

	// Token: 0x060054CC RID: 21708 RVA: 0x00355AE0 File Offset: 0x00354AE0
	public static void ᜀ(XmlWriter A_0, IChartFillBorder A_1, XlsChart A_2, bool A_3, bool A_4)
	{
		int num = 13;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_003C;
			case 1:
				if (true)
				{
				}
				if (A_2 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 5;
				continue;
			case 2:
				return;
			case 3:
				goto IL_00C3;
			case 5:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				goto IL_00C5;
			}
			if (A_0 == null)
			{
				num2 = 0;
			}
			else
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00C3;
				}
				if (false)
				{
				}
				num2 = 1;
			}
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑂㝄⹆㵈⹊㽌", num));
		IL_00C3:
		throw new ArgumentNullException(RecordTableEnumerator.b("⁂ⵄ♆㭈㽊", num));
		IL_00C5:
		sprᡟ sprᡟ = A_2.DataHolder;
		sprវ sprវ = sprᡟ.ᜋ();
		RelationsCollection relationsCollection = A_2.Relations;
		spr\u1CFF.ᜀ(A_0, A_1, sprវ, relationsCollection, A_3, A_4);
	}

	// Token: 0x060054CD RID: 21709 RVA: 0x00355BD4 File Offset: 0x00354BD4
	public static void ᜀ(XmlWriter A_0, IChartFillBorder A_1, sprវ A_2, RelationsCollection A_3, bool A_4, bool A_5)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 18;
			for (;;)
			{
				spr\u1C26 spr_u1C;
				switch (num2)
				{
				case 0:
					spr\u1CFF.ᜀ(A_0, spr_u1C, A_2, A_3);
					num2 = 2;
					continue;
				case 1:
					num2 = 7;
					continue;
				case 2:
					goto IL_041B;
				case 3:
					if (A_1 == null)
					{
						num2 = 17;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("ㅁ㑃ᙅ㩇", num), RecordTableEnumerator.b("⩁ぃ㉅㡇灉捋慍⍏ㅑ㱓㍕㕗㭙⽛灝ཟቡţࡥ\u1067ݩk\u086dὯqᥳ\u1775౷ॹ剻ᅽ\uf27f\ue581ꮃ\ue285慎\ueb89ﮋ\ue78dﺏ\uf591煉歹랗ꢙ겛꺝隟趡잣캥즧\ud8a9\ud8ab", num));
					num2 = 14;
					continue;
				case 4:
					if (A_1.HasLineProperties)
					{
						num2 = 13;
						continue;
					}
					goto IL_017A;
				case 5:
					if (A_1.Interior.Pattern == ExcelPatternType.None)
					{
						num2 = 10;
						continue;
					}
					goto IL_0328;
				case 6:
					goto IL_01A2;
				case 7:
					if (!A_1.Shadow.HasCustomStyle)
					{
						num2 = 21;
						continue;
					}
					goto IL_0224;
				case 8:
				{
					IFormat3D format3D = A_1.Format3D;
					spr\u1CFF.ᜀ(A_0, format3D);
					num2 = 15;
					continue;
				}
				case 9:
					if (A_1.HasShadow)
					{
						num2 = 1;
						continue;
					}
					goto IL_0224;
				case 10:
					num2 = 27;
					continue;
				case 11:
					goto IL_00C6;
				case 12:
					if (!A_1.Interior.UseDefaultFormat)
					{
						num2 = 31;
						continue;
					}
					goto IL_01CA;
				case 13:
				{
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_039A;
						}
					}
					IL_039A:
					if (false)
					{
					}
					XlsChartBorder lineProperties = A_1.LineProperties;
					num2 = 28;
					continue;
				}
				case 14:
					if (A_1.HasInterior)
					{
						num2 = 23;
						continue;
					}
					goto IL_041B;
				case 15:
					goto IL_026A;
				case 16:
					goto IL_017A;
				case 17:
					return;
				case 19:
					if (spr_u1C != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_041B;
				case 20:
					if (A_1.Interior.Pattern == ExcelPatternType.None)
					{
						num2 = 30;
						continue;
					}
					goto IL_041B;
				case 21:
				{
					IShadow shadow = A_1.Shadow;
					spr\u1CFF.ᜀ(A_0, shadow, A_1.Shadow.HasCustomStyle);
					num2 = 6;
					continue;
				}
				case 22:
					if (A_1.HasFormat3D)
					{
						num2 = 8;
						continue;
					}
					goto IL_0443;
				case 23:
					num2 = 12;
					continue;
				case 24:
					goto IL_01A2;
				case 25:
					goto IL_041B;
				case 26:
					num2 = 32;
					continue;
				case 27:
					if (A_1.Fill.FillType != ShapeFillType.Pattern)
					{
						num2 = 26;
						continue;
					}
					goto IL_01CA;
				case 28:
				{
					XlsChartBorder lineProperties;
					if (!lineProperties.UseDefaultFormat)
					{
						if (true)
						{
						}
						num2 = 33;
						continue;
					}
					goto IL_017A;
				}
				case 29:
					goto IL_0328;
				case 30:
					A_0.WriteElementString(RecordTableEnumerator.b("ⱁ⭃Eⅇ♉⁋", num), RecordTableEnumerator.b("⩁ぃ㉅㡇灉捋慍⍏ㅑ㱓㍕㕗㭙⽛灝ཟቡţࡥ\u1067ݩk\u086dὯqᥳ\u1775౷ॹ剻ᅽ\uf27f\ue581ꮃ\ue285慎\ueb89ﮋ\ue78dﺏ\uf591煉歹랗ꢙ겛꺝隟趡즣장솧쒩", num), string.Empty);
					num2 = 25;
					continue;
				case 31:
					num2 = 5;
					continue;
				case 32:
					if (A_1.Fill.FillType != ShapeFillType.SolidColor)
					{
						num2 = 29;
						continue;
					}
					goto IL_01CA;
				case 33:
				{
					XlsChartBorder lineProperties;
					spr\u1CFF.ᜀ(A_0, lineProperties, A_4, A_2.\u171C(), A_5);
					num2 = 16;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 11;
					continue;
				}
				num2 = 3;
				continue;
				IL_017A:
				num2 = 9;
				continue;
				IL_01A2:
				num2 = 22;
				continue;
				IL_01CA:
				num2 = 20;
				continue;
				IL_0224:
				IShadow shadow2 = A_1.Shadow;
				spr\u1CFF.ᜀ(A_0, shadow2, A_1.Shadow.HasCustomStyle);
				num2 = 24;
				continue;
				IL_0328:
				spr_u1C = A_1.Fill as spr\u1C26;
				num2 = 19;
				continue;
				IL_041B:
				num2 = 4;
			}
			IL_00C6:
			throw new ArgumentNullException(RecordTableEnumerator.b("㕁㙃⽅㱇⽉㹋", num));
			IL_026A:
			IL_0443:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x060054CE RID: 21710 RVA: 0x0035602C File Offset: 0x0035502C
	internal static void ᜀ(XmlWriter A_0, IShadow A_1, bool A_2)
	{
		int num = 15;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0041;
			case 1:
				if (A_1.ShadowPrespectiveType != XLSXChartPrespectiveType.None)
				{
					num2 = 5;
					continue;
				}
				goto IL_00EB;
			case 2:
				goto IL_00E6;
			case 4:
				if (A_1.ShadowOuterType != XLSXChartShadowOuterType.None)
				{
					num2 = 2;
					continue;
				}
				num2 = 1;
				continue;
			case 5:
				goto IL_005E;
			}
			if (A_1.ShadowInnerType != XLSXChartShadowInnerType.None)
			{
				num2 = 0;
			}
			else
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E6;
				}
				if (true)
				{
				}
				if (false)
				{
				}
				num2 = 4;
			}
		}
		IL_0041:
		int num3 = A_1.ShadowInnerType - XLSXChartShadowInnerType.InsideDiagonalBottomLeft;
		spr\u1CFF.ᜂ(A_0, num3, A_2, A_1);
		return;
		IL_005E:
		int shadowPrespectiveType = (int)A_1.ShadowPrespectiveType;
		spr\u1CFF.ᜀ(A_0, shadowPrespectiveType, A_2, A_1);
		return;
		IL_00E6:
		int num4 = A_1.ShadowOuterType - XLSXChartShadowOuterType.OffsetRight;
		spr\u1CFF.ᜁ(A_0, num4, A_2, A_1);
		return;
		IL_00EB:
		A_0.WriteElementString(RecordTableEnumerator.b("⁄ⅆ⽈⹊⹌㭎ᵐ⁒⅔", num), RecordTableEnumerator.b("ⵄ㍆㵈㭊睌恎繐⁒㙔㽖㱘㙚㱜ⱞ你\u0c62ᕤɦݨ፪l\u036eᝰᱲݴ\u1a76ᡸ\u0f7a\u0e7c兾\uee80\uf182\ue284ꢆ\ued88力\uec8c\uf88e\uf890ﶒ\uf294殺\uf598뒚꾜꾞醠関誤쪦좨슪쎬", num), string.Empty);
	}

	// Token: 0x060054CF RID: 21711 RVA: 0x0035614C File Offset: 0x0035514C
	internal static void ᜂ(XmlWriter A_0, int A_1, bool A_2, IShadow A_3)
	{
		int num = 2;
		switch (0)
		{
		default:
			for (;;)
			{
				A_0.WriteStartElement(RecordTableEnumerator.b("崷尹娻嬽⌿㙁ࡃ㕅㱇", num), RecordTableEnumerator.b("倷丹䠻丽稿流歃㕅⭇≉⥋⍍ㅏ⅑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f山\u1b73ѵί啹\u187b౽\ue17f\uf581\ued83\ue885\uef87\ue789\ue08bꆍꊏꊑ꒓ꂕ랗\uf799ﶛ\uf79d캟", num));
				A_0.WriteStartElement(RecordTableEnumerator.b("儷吹刻嬽㈿ᅁⱃ≅㽇", num), RecordTableEnumerator.b("倷丹䠻丽稿流歃㕅⭇≉⥋⍍ㅏ⅑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f山\u1b73ѵί啹\u187b౽\ue17f\uf581\ued83\ue885\uef87\ue789\ue08bꆍꊏꊑ꒓ꂕ랗\uf799ﶛ\uf79d캟", num));
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (A_2)
						{
							num2 = 11;
							continue;
						}
						A_0.WriteAttributeString(RecordTableEnumerator.b("娷嘹䤻䰽ሿ⍁⁃", num), spr\u1CFF.ᜂ[A_1][0].ToString());
						num2 = 6;
						continue;
					case 1:
						goto IL_00E7;
					case 2:
						goto IL_02FB;
					case 3:
						if (A_1 != 6)
						{
							num2 = 20;
							continue;
						}
						goto IL_048A;
					case 4:
						goto IL_00E7;
					case 5:
						if (!spr\u1CFF.ᜂ[A_1][1].Equals(RecordTableEnumerator.b("嘷伹倻刽", num)))
						{
							num2 = 9;
							continue;
						}
						goto IL_02FB;
					case 6:
						goto IL_01A9;
					case 7:
						if (!spr\u1CFF.ᜂ[A_1][2].Equals(RecordTableEnumerator.b("嘷伹倻刽", num)))
						{
							num2 = 17;
							continue;
						}
						goto IL_00E7;
					case 8:
						A_0.WriteStartElement(RecordTableEnumerator.b("夷嘹䰻嘽ℿ", num), RecordTableEnumerator.b("倷丹䠻丽稿流歃㕅⭇≉⥋⍍ㅏ⅑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f山\u1b73ѵί啹\u187b౽\ue17f\uf581\ued83\ue885\uef87\ue789\ue08bꆍꊏꊑ꒓ꂕ랗\uf799ﶛ\uf79d캟", num));
						A_0.WriteAttributeString(RecordTableEnumerator.b("丷嬹倻", num), A_3.Transparency.ToString());
						A_0.WriteEndElement();
						num2 = 13;
						continue;
					case 9:
						A_0.WriteAttributeString(RecordTableEnumerator.b("尷匹伻䨽", num), spr\u1CFF.ᜂ[A_1][1].ToString());
						num2 = 23;
						continue;
					case 10:
						goto IL_02F6;
					case 11:
						A_0.WriteAttributeString(RecordTableEnumerator.b("娷嘹䤻䰽ሿ⍁⁃", num), A_3.Blur.ToString());
						num2 = 12;
						continue;
					case 12:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01C7;
						default:
							if (false)
							{
							}
							goto IL_01A9;
						}
						break;
					case 13:
						goto IL_022B;
					case 14:
						if (A_2)
						{
							num2 = 22;
							continue;
						}
						num2 = 5;
						continue;
					case 15:
						A_0.WriteAttributeString(RecordTableEnumerator.b("尷匹主", num), A_3.Angle.ToString());
						num2 = 4;
						continue;
					case 16:
						if (A_3.Transparency != 0)
						{
							num2 = 8;
							continue;
						}
						goto IL_048A;
					case 17:
						A_0.WriteAttributeString(RecordTableEnumerator.b("尷匹主", num), spr\u1CFF.ᜂ[A_1][2].ToString());
						num2 = 1;
						continue;
					case 18:
						if (A_2)
						{
							num2 = 19;
							continue;
						}
						num2 = 3;
						continue;
					case 19:
						num2 = 16;
						continue;
					case 20:
						A_0.WriteStartElement(RecordTableEnumerator.b("夷嘹䰻嘽ℿ", num), RecordTableEnumerator.b("倷丹䠻丽稿流歃㕅⭇≉⥋⍍ㅏ⅑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f山\u1b73ѵί啹\u187b౽\ue17f\uf581\ued83\ue885\uef87\ue789\ue08bꆍꊏꊑ꒓ꂕ랗\uf799ﶛ\uf79d캟", num));
						A_0.WriteAttributeString(RecordTableEnumerator.b("丷嬹倻", num), RecordTableEnumerator.b("ഷਹ\u0c3b\u0e3d瀿", num));
						A_0.WriteEndElement();
						num2 = 10;
						continue;
					case 21:
						if (A_2)
						{
							num2 = 15;
							continue;
						}
						num2 = 7;
						continue;
					case 22:
						goto IL_01C7;
					case 23:
						goto IL_02FB;
					}
					break;
					IL_00E7:
					A_0.WriteStartElement(RecordTableEnumerator.b("䬷䠹嬻尽\u033f⹁㙃", num), RecordTableEnumerator.b("倷丹䠻丽稿流歃㕅⭇≉⥋⍍ㅏ⅑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f山\u1b73ѵί啹\u187b౽\ue17f\uf581\ued83\ue885\uef87\ue789\ue08bꆍꊏꊑ꒓ꂕ랗\uf799ﶛ\uf79d캟", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("丷嬹倻", num), (A_3.Color.ToArgb() & 16777215).ToString(RecordTableEnumerator.b("怷హ", num)));
					num2 = 18;
					continue;
					IL_01A9:
					num2 = 14;
					continue;
					IL_01C7:
					if (true)
					{
					}
					A_0.WriteAttributeString(RecordTableEnumerator.b("尷匹伻䨽", num), A_3.Distance.ToString());
					num2 = 2;
					continue;
					IL_02FB:
					num2 = 21;
				}
			}
			IL_022B:
			IL_02F6:
			IL_048A:
			A_0.WriteEndElement();
			A_0.WriteEndElement();
			A_0.WriteEndElement();
			return;
		}
	}

	// Token: 0x060054D0 RID: 21712 RVA: 0x003565F8 File Offset: 0x003555F8
	internal static void ᜁ(XmlWriter A_0, int A_1, bool A_2, IShadow A_3)
	{
		int num = 13;
		switch (0)
		{
		default:
			for (;;)
			{
				A_0.WriteStartElement(RecordTableEnumerator.b("♂⍄ⅆⱈ⡊㥌\u034e≐❒", num), RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\ue386ﮈ\uea8a戴\ue68eﾐ\uf492\uf894ﮖ뚘ꦚ궜꾞鞠貢좤욦삨얪", num));
				A_0.WriteStartElement(RecordTableEnumerator.b("ⱂい㍆ⱈ㥊Ṍ❎㕐\u2452", num), RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\ue386ﮈ\uea8a戴\ue68eﾐ\uf492\uf894ﮖ뚘ꦚ궜꾞鞠貢좤욦삨얪", num));
				int num2 = 17;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						A_0.WriteStartElement(RecordTableEnumerator.b("≂⥄㝆ⅈ⩊", num), RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\ue386ﮈ\uea8a戴\ue68eﾐ\uf492\uf894ﮖ뚘ꦚ궜꾞鞠貢좤욦삨얪", num));
						A_0.WriteAttributeString(RecordTableEnumerator.b("㕂⑄⭆", num), A_3.Transparency.ToString());
						A_0.WriteEndElement();
						num2 = 29;
						continue;
					case 1:
						goto IL_0552;
					case 2:
						goto IL_04B1;
					case 3:
						goto IL_0401;
					case 4:
						goto IL_0145;
					case 5:
						A_0.WriteAttributeString(RecordTableEnumerator.b("あ㵄", num), spr\u1CFF.ᜁ[A_1][1].ToString());
						num2 = 2;
						continue;
					case 6:
						A_0.WriteAttributeString(RecordTableEnumerator.b("あ㵄", num), A_3.Size.ToString());
						A_0.WriteAttributeString(RecordTableEnumerator.b("あ㱄", num), A_3.Size.ToString());
						num2 = 21;
						continue;
					case 7:
						goto IL_024D;
					case 8:
						goto IL_0145;
					case 9:
						if (!spr\u1CFF.ᜁ[A_1][3].Equals(RecordTableEnumerator.b("ⵂい⭆╈", num)))
						{
							num2 = 19;
							continue;
						}
						goto IL_0145;
					case 10:
						goto IL_0406;
					case 11:
						A_0.WriteAttributeString(RecordTableEnumerator.b("≂⥄⁆❈", num), spr\u1CFF.ᜁ[A_1][5].ToString());
						num2 = 27;
						continue;
					case 12:
						if (true)
						{
						}
						if (A_2)
						{
							num2 = 6;
							continue;
						}
						num2 = 31;
						continue;
					case 13:
						A_0.WriteAttributeString(RecordTableEnumerator.b("❂ⱄ㑆㵈", num), A_3.Distance.ToString());
						num2 = 4;
						continue;
					case 14:
						goto IL_024D;
					case 15:
						if (A_2)
						{
							num2 = 30;
							continue;
						}
						A_0.WriteStartElement(RecordTableEnumerator.b("≂⥄㝆ⅈ⩊", num), RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\ue386ﮈ\uea8a戴\ue68eﾐ\uf492\uf894ﮖ뚘ꦚ궜꾞鞠貢좤욦삨얪", num));
						A_0.WriteAttributeString(RecordTableEnumerator.b("㕂⑄⭆", num), RecordTableEnumerator.b("睂畄睆祈筊", num));
						A_0.WriteEndElement();
						num2 = 3;
						continue;
					case 16:
						A_0.WriteAttributeString(RecordTableEnumerator.b("❂ⱄ㕆", num), spr\u1CFF.ᜁ[A_1][4].ToString());
						num2 = 24;
						continue;
					case 17:
						if (A_2)
						{
							num2 = 26;
							continue;
						}
						A_0.WriteAttributeString(RecordTableEnumerator.b("⅂⥄㉆㭈᥊ⱌ⭎", num), spr\u1CFF.ᜁ[A_1][0].ToString());
						num2 = 7;
						continue;
					case 18:
						if (A_2)
						{
							num2 = 13;
							continue;
						}
						num2 = 9;
						continue;
					case 19:
						A_0.WriteAttributeString(RecordTableEnumerator.b("❂ⱄ㑆㵈", num), spr\u1CFF.ᜁ[A_1][3].ToString());
						num2 = 8;
						continue;
					case 20:
						A_0.WriteAttributeString(RecordTableEnumerator.b("あ㱄", num), spr\u1CFF.ᜁ[A_1][2].ToString());
						num2 = 10;
						continue;
					case 21:
						goto IL_0406;
					case 22:
						if (A_2)
						{
							num2 = 25;
							continue;
						}
						num2 = 32;
						continue;
					case 23:
						if (A_3.Transparency != 0)
						{
							num2 = 0;
							continue;
						}
						goto IL_0683;
					case 24:
						goto IL_0552;
					case 25:
						A_0.WriteAttributeString(RecordTableEnumerator.b("❂ⱄ㕆", num), A_3.Angle.ToString());
						num2 = 1;
						continue;
					case 26:
						A_0.WriteAttributeString(RecordTableEnumerator.b("⅂⥄㉆㭈᥊ⱌ⭎", num), A_3.Blur.ToString());
						num2 = 14;
						continue;
					case 27:
						goto IL_01A6;
					case 28:
						if (!spr\u1CFF.ᜁ[A_1][5].Equals(RecordTableEnumerator.b("ⵂい⭆╈", num)))
						{
							num2 = 11;
							continue;
						}
						goto IL_01A6;
					case 29:
						goto IL_030D;
					case 30:
						num2 = 23;
						continue;
					case 31:
						IL_0174:
						if (!spr\u1CFF.ᜁ[A_1][1].Equals(RecordTableEnumerator.b("ⵂい⭆╈", num)))
						{
							num2 = 5;
							continue;
						}
						goto IL_04B1;
					case 32:
						if (!spr\u1CFF.ᜁ[A_1][4].Equals(RecordTableEnumerator.b("ⵂい⭆╈", num)))
						{
							num2 = 16;
							continue;
						}
						goto IL_0552;
					case 33:
						if (!spr\u1CFF.ᜁ[A_1][2].Equals(RecordTableEnumerator.b("ⵂい⭆╈", num)))
						{
							num2 = 20;
							continue;
						}
						goto IL_0406;
					}
					break;
					IL_0145:
					num2 = 22;
					continue;
					IL_0552:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0174;
					default:
						if (false)
						{
						}
						num2 = 28;
						continue;
					}
					IL_01A6:
					A_0.WriteAttributeString(RecordTableEnumerator.b("ㅂ⩄㍆Ṉ≊㥌❎ɐ㭒㑔❖㱘", num), spr\u1CFF.ᜁ[A_1][6].ToString());
					A_0.WriteStartElement(RecordTableEnumerator.b("あ㝄⁆⭈ࡊ⅌㵎", num), RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\ue386ﮈ\uea8a戴\ue68eﾐ\uf492\uf894ﮖ뚘ꦚ궜꾞鞠貢좤욦삨얪", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("㕂⑄⭆", num), (A_3.Color.ToArgb() & 16777215).ToString(RecordTableEnumerator.b("\u1b42獄", num)));
					num2 = 15;
					continue;
					IL_024D:
					num2 = 12;
					continue;
					IL_0406:
					num2 = 18;
					continue;
					IL_04B1:
					num2 = 33;
				}
			}
			IL_030D:
			IL_0401:
			IL_0683:
			A_0.WriteEndElement();
			A_0.WriteEndElement();
			A_0.WriteEndElement();
			return;
		}
	}

	// Token: 0x060054D1 RID: 21713 RVA: 0x00356C9C File Offset: 0x00355C9C
	internal static void ᜀ(XmlWriter A_0, int A_1, bool A_2, IShadow A_3)
	{
		int num = 15;
		switch (0)
		{
		default:
			for (;;)
			{
				A_0.WriteStartElement(RecordTableEnumerator.b("⁄ⅆ⽈⹊⹌㭎ᵐ⁒⅔", num), RecordTableEnumerator.b("ⵄ㍆㵈㭊睌恎繐⁒㙔㽖㱘㙚㱜ⱞ你\u0c62ᕤɦݨ፪l\u036eᝰᱲݴ\u1a76ᡸ\u0f7a\u0e7c兾\uee80\uf182\ue284ꢆ\ued88力\uec8c\uf88e\uf890ﶒ\uf294殺\uf598뒚꾜꾞醠関誤쪦좨슪쎬", num));
				A_0.WriteStartElement(RecordTableEnumerator.b("⩄㉆㵈⹊㽌ᱎ㥐㝒≔", num), RecordTableEnumerator.b("ⵄ㍆㵈㭊睌恎繐⁒㙔㽖㱘㙚㱜ⱞ你\u0c62ᕤɦݨ፪l\u036eᝰᱲݴ\u1a76ᡸ\u0f7a\u0e7c兾\uee80\uf182\ue284ꢆ\ued88力\uec8c\uf88e\uf890ﶒ\uf294殺\uf598뒚꾜꾞醠関誤쪦좨슪쎬", num));
				int num2 = 17;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0469;
					case 1:
						A_0.WriteAttributeString(RecordTableEnumerator.b("❄⭆㱈㥊Ὄ⹎㕐", num), A_3.Blur.ToString());
						A_0.WriteAttributeString(RecordTableEnumerator.b("⅄⹆㭈", num), A_3.Angle.ToString());
						num2 = 30;
						continue;
					case 2:
						if (!spr\u1CFF.ᜃ[A_1][4].Equals(RecordTableEnumerator.b("⭄㉆╈❊", num)))
						{
							num2 = 9;
							continue;
						}
						goto IL_01BD;
					case 3:
						if (A_3.Transparency != 0)
						{
							num2 = 8;
							continue;
						}
						goto IL_06CE;
					case 4:
						A_0.WriteAttributeString(RecordTableEnumerator.b("⹄㽆", num), spr\u1CFF.ᜃ[A_1][5].ToString());
						num2 = 29;
						continue;
					case 5:
						A_0.WriteAttributeString(RecordTableEnumerator.b("㙄㹆", num), spr\u1CFF.ᜃ[A_1][3].ToString());
						num2 = 32;
						continue;
					case 6:
						goto IL_0116;
					case 7:
						if (A_2)
						{
							num2 = 0;
							continue;
						}
						num2 = 23;
						continue;
					case 8:
						A_0.WriteStartElement(RecordTableEnumerator.b("⑄⭆㥈⍊ⱌ", num), RecordTableEnumerator.b("ⵄ㍆㵈㭊睌恎繐⁒㙔㽖㱘㙚㱜ⱞ你\u0c62ᕤɦݨ፪l\u036eᝰᱲݴ\u1a76ᡸ\u0f7a\u0e7c兾\uee80\uf182\ue284ꢆ\ued88力\uec8c\uf88e\uf890ﶒ\uf294殺\uf598뒚꾜꾞醠関誤쪦좨슪쎬", num));
						A_0.WriteAttributeString(RecordTableEnumerator.b("㍄♆╈", num), A_3.Transparency.ToString());
						A_0.WriteEndElement();
						num2 = 21;
						continue;
					case 9:
						A_0.WriteAttributeString(RecordTableEnumerator.b("㙄㽆", num), spr\u1CFF.ᜃ[A_1][4].ToString());
						num2 = 12;
						continue;
					case 10:
						A_0.WriteAttributeString(RecordTableEnumerator.b("⑄⭆⹈╊", num), spr\u1CFF.ᜃ[A_1][6].ToString());
						num2 = 6;
						continue;
					case 11:
						if (A_2)
						{
							num2 = 15;
							continue;
						}
						num2 = 34;
						continue;
					case 12:
						goto IL_01BD;
					case 13:
						if (A_1 != 4)
						{
							num2 = 19;
							continue;
						}
						A_0.WriteAttributeString(RecordTableEnumerator.b("㍄♆╈", num), RecordTableEnumerator.b("瑄牆祈筊経", num));
						num2 = 22;
						continue;
					case 14:
						A_0.WriteAttributeString(RecordTableEnumerator.b("⅄⹆㩈㽊", num), spr\u1CFF.ᜃ[A_1][2].ToString());
						num2 = 24;
						continue;
					case 15:
						A_0.WriteAttributeString(RecordTableEnumerator.b("㙄㹆", num), A_3.Size.ToString());
						A_0.WriteAttributeString(RecordTableEnumerator.b("㙄㽆", num), A_3.Size.ToString());
						num2 = 31;
						continue;
					case 16:
						goto IL_03AD;
					case 17:
						if (A_2)
						{
							num2 = 1;
							continue;
						}
						A_0.WriteAttributeString(RecordTableEnumerator.b("❄⭆㱈㥊Ὄ⹎㕐", num), spr\u1CFF.ᜃ[A_1][0].ToString());
						A_0.WriteAttributeString(RecordTableEnumerator.b("⅄⹆㭈", num), spr\u1CFF.ᜃ[A_1][1].ToString());
						num2 = 20;
						continue;
					case 18:
						goto IL_0499;
					case 19:
						A_0.WriteAttributeString(RecordTableEnumerator.b("㍄♆╈", num), RecordTableEnumerator.b("睄睆祈筊経", num));
						num2 = 25;
						continue;
					case 20:
						goto IL_027C;
					case 21:
						goto IL_0566;
					case 22:
						goto IL_039B;
					case 23:
						if (!spr\u1CFF.ᜃ[A_1][2].Equals(RecordTableEnumerator.b("⭄㉆╈❊", num)))
						{
							num2 = 14;
							continue;
						}
						goto IL_0499;
					case 24:
						goto IL_0499;
					case 25:
						goto IL_039B;
					case 26:
						num2 = 3;
						continue;
					case 27:
						if (A_2)
						{
							num2 = 26;
							continue;
						}
						A_0.WriteStartElement(RecordTableEnumerator.b("⑄⭆㥈⍊ⱌ", num), RecordTableEnumerator.b("ⵄ㍆㵈㭊睌恎繐⁒㙔㽖㱘㙚㱜ⱞ你\u0c62ᕤɦݨ፪l\u036eᝰᱲݴ\u1a76ᡸ\u0f7a\u0e7c兾\uee80\uf182\ue284ꢆ\ued88力\uec8c\uf88e\uf890ﶒ\uf294殺\uf598뒚꾜꾞醠関誤쪦좨슪쎬", num));
						num2 = 13;
						continue;
					case 28:
						if (!spr\u1CFF.ᜃ[A_1][6].Equals(RecordTableEnumerator.b("⭄㉆╈❊", num)))
						{
							num2 = 10;
							continue;
						}
						goto IL_0116;
					case 29:
						goto IL_056B;
					case 30:
						if (true)
						{
						}
						goto IL_027C;
					case 31:
						goto IL_01BD;
					case 32:
						goto IL_05D9;
					case 33:
						if (!spr\u1CFF.ᜃ[A_1][5].Equals(RecordTableEnumerator.b("⭄㉆╈❊", num)))
						{
							num2 = 4;
							continue;
						}
						goto IL_056B;
					case 34:
						if (spr\u1CFF.ᜃ[A_1][3].Equals(RecordTableEnumerator.b("⭄㉆╈❊", num)))
						{
							goto IL_05D9;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0469;
						default:
							if (false)
							{
							}
							num2 = 5;
							continue;
						}
						break;
					}
					break;
					IL_0116:
					A_0.WriteAttributeString(RecordTableEnumerator.b("㝄⡆㵈\u1c4a\u244c㭎㥐R㵔㙖⥘㹚", num), spr\u1CFF.ᜃ[A_1][7].ToString());
					A_0.WriteStartElement(RecordTableEnumerator.b("㙄㕆⹈⥊\u0e4c⍎⍐", num), RecordTableEnumerator.b("ⵄ㍆㵈㭊睌恎繐⁒㙔㽖㱘㙚㱜ⱞ你\u0c62ᕤɦݨ፪l\u036eᝰᱲݴ\u1a76ᡸ\u0f7a\u0e7c兾\uee80\uf182\ue284ꢆ\ued88力\uec8c\uf88e\uf890ﶒ\uf294殺\uf598뒚꾜꾞醠関誤쪦좨슪쎬", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("㍄♆╈", num), (A_3.Color.ToArgb() & 16777215).ToString(RecordTableEnumerator.b("ᵄ煆", num)));
					num2 = 27;
					continue;
					IL_01BD:
					num2 = 33;
					continue;
					IL_027C:
					num2 = 7;
					continue;
					IL_039B:
					A_0.WriteEndElement();
					num2 = 16;
					continue;
					IL_0469:
					A_0.WriteAttributeString(RecordTableEnumerator.b("⅄⹆㩈㽊", num), A_3.Distance.ToString());
					num2 = 18;
					continue;
					IL_0499:
					num2 = 11;
					continue;
					IL_056B:
					num2 = 28;
					continue;
					IL_05D9:
					num2 = 2;
				}
			}
			IL_03AD:
			IL_0566:
			IL_06CE:
			A_0.WriteEndElement();
			A_0.WriteEndElement();
			A_0.WriteEndElement();
			return;
		}
	}

	// Token: 0x060054D2 RID: 21714 RVA: 0x0035738C File Offset: 0x0035638C
	internal static void ᜀ(XmlWriter A_0, IFormat3D A_1)
	{
		int num = 14;
		switch (0)
		{
		default:
			for (;;)
			{
				bool flag = A_1.BevelBottomType == XLSXChartBevelType.None;
				bool flag2 = A_1.BevelTopType == XLSXChartBevelType.None;
				bool flag3 = A_1.MaterialType == XLSXChartMaterialType.None;
				int num2 = 13;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00E0;
					case 1:
						if (A_1.BevelBottomType != XLSXChartBevelType.None)
						{
							num2 = 18;
							continue;
						}
						goto IL_0382;
					case 2:
						num2 = 10;
						continue;
					case 3:
						num2 = 4;
						continue;
					case 4:
						if (flag2)
						{
							num2 = 2;
							continue;
						}
						goto IL_0224;
					case 5:
						goto IL_00BB;
					case 6:
						goto IL_013C;
					case 7:
						goto IL_00E0;
					case 8:
						goto IL_01EC;
					case 9:
					{
						int lightingType = (int)A_1.LightingType;
						spr\u1CFF.ᜃ(A_0, lightingType);
						num2 = 0;
						continue;
					}
					case 10:
						if (flag3)
						{
							num2 = 15;
							continue;
						}
						goto IL_0224;
					case 11:
					{
						int bevelTopType = (int)A_1.BevelTopType;
						spr\u1CFF.ᜁ(A_0, bevelTopType);
						num2 = 6;
						continue;
					}
					case 12:
						if (A_1.BevelTopType != XLSXChartBevelType.None)
						{
							num2 = 11;
							continue;
						}
						goto IL_013C;
					case 13:
						if (flag)
						{
							num2 = 3;
							continue;
						}
						goto IL_0224;
					case 14:
						if (true)
						{
						}
						if (A_1.MaterialType != XLSXChartMaterialType.None)
						{
							num2 = 17;
							continue;
						}
						A_0.WriteStartElement(RecordTableEnumerator.b("㝃㙅筇⹉", num), RecordTableEnumerator.b("ⱃ㉅㱇㩉癋慍罏⅑㝓㹕㵗㝙㵛ⵝ也ൡᑣ\u0365٧ቩūɭᙯᵱٳ᭵\u1977\u0e79\u0f7b偽\uef7f\uf081\ue383ꦅ\uec87\uf889\ued8b轢憐ﲑ\uf393ﮕ\uf497떙꺛꺝邟钡讣쮥즧쎩슫", num));
						num2 = 5;
						continue;
					case 15:
						return;
					case 16:
						if (A_1.LightingType != XLSXChartLightingType.ThreePoint)
						{
							num2 = 9;
							continue;
						}
						goto IL_01F1;
					case 17:
					{
						A_0.WriteStartElement(RecordTableEnumerator.b("㝃㙅筇⹉", num), RecordTableEnumerator.b("ⱃ㉅㱇㩉癋慍罏⅑㝓㹕㵗㝙㵛ⵝ也ൡᑣ\u0365٧ቩūɭᙯᵱٳ᭵\u1977\u0e79\u0f7b偽\uef7f\uf081\ue383ꦅ\uec87\uf889\ued8b轢憐ﲑ\uf393ﮕ\uf497떙꺛꺝邟钡讣쮥즧쎩슫", num));
						int num3 = A_1.MaterialType - XLSXChartMaterialType.Matte;
						spr\u1CFF.ᜂ(A_0, num3);
						num2 = 19;
						continue;
					}
					case 18:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01F1;
						default:
						{
							if (false)
							{
							}
							int bevelBottomType = (int)A_1.BevelBottomType;
							spr\u1CFF.ᜀ(A_0, bevelBottomType);
							num2 = 8;
							continue;
						}
						}
						break;
					case 19:
						goto IL_00BB;
					}
					break;
					IL_00BB:
					num2 = 12;
					continue;
					IL_00E0:
					A_0.WriteAttributeString(RecordTableEnumerator.b("⁃⽅㩇", num), RecordTableEnumerator.b("ぃ", num));
					A_0.WriteEndElement();
					A_0.WriteEndElement();
					num2 = 14;
					continue;
					IL_013C:
					num2 = 1;
					continue;
					IL_01F1:
					A_0.WriteAttributeString(RecordTableEnumerator.b("㙃⽅⽇", num), spr\u1CFF.ᜆ[0][0].ToString());
					num2 = 7;
					continue;
					IL_0224:
					A_0.WriteStartElement(RecordTableEnumerator.b("㝃╅ⵇ⑉⥋絍㑏", num), RecordTableEnumerator.b("ⱃ㉅㱇㩉癋慍罏⅑㝓㹕㵗㝙㵛ⵝ也ൡᑣ\u0365٧ቩūɭᙯᵱٳ᭵\u1977\u0e79\u0f7b偽\uef7f\uf081\ue383ꦅ\uec87\uf889\ued8b轢憐ﲑ\uf393ﮕ\uf497떙꺛꺝邟钡讣쮥즧쎩슫", num));
					A_0.WriteStartElement(RecordTableEnumerator.b("❃❅╇⽉㹋⽍", num), RecordTableEnumerator.b("ⱃ㉅㱇㩉癋慍罏⅑㝓㹕㵗㝙㵛ⵝ也ൡᑣ\u0365٧ቩūɭᙯᵱٳ᭵\u1977\u0e79\u0f7b偽\uef7f\uf081\ue383ꦅ\uec87\uf889\ued8b轢憐ﲑ\uf393ﮕ\uf497떙꺛꺝邟钡讣쮥즧쎩슫", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("㑃㑅㭇㹉", num), RecordTableEnumerator.b("⭃㑅㱇≉⍋⥍≏㍑\u2453㹕ㅗ㥙\u1a5bⱝཟౡ\u1063", num));
					A_0.WriteEndElement();
					A_0.WriteStartElement(RecordTableEnumerator.b("⡃⽅⽇≉㡋ᱍ㥏㕑", num), RecordTableEnumerator.b("ⱃ㉅㱇㩉癋慍罏⅑㝓㹕㵗㝙㵛ⵝ也ൡᑣ\u0365٧ቩūɭᙯᵱٳ᭵\u1977\u0e79\u0f7b偽\uef7f\uf081\ue383ꦅ\uec87\uf889\ued8b轢憐ﲑ\uf393ﮕ\uf497떙꺛꺝邟钡讣쮥즧쎩슫", num));
					num2 = 16;
				}
			}
			return;
			IL_01EC:
			IL_0382:
			A_0.WriteEndElement();
			return;
		}
	}

	// Token: 0x060054D3 RID: 21715 RVA: 0x00357724 File Offset: 0x00356724
	internal static void ᜃ(XmlWriter A_0, int A_1)
	{
		int num = 16;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		A_0.WriteAttributeString(RecordTableEnumerator.b("㑅ⅇⵉ", num), spr\u1CFF.ᜆ[A_1][0].ToString());
	}

	// Token: 0x060054D4 RID: 21716 RVA: 0x0035778C File Offset: 0x0035678C
	internal static void ᜂ(XmlWriter A_0, int A_1)
	{
		int num = 16;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		A_0.WriteAttributeString(RecordTableEnumerator.b("㙅㩇㥉㡋\u034dㅏ♑ㅓ\u2455ㅗ㭙せ", num), spr\u1CFF.ᜅ[A_1][0].ToString());
	}

	// Token: 0x060054D5 RID: 21717 RVA: 0x003577F4 File Offset: 0x003567F4
	internal static void ᜁ(XmlWriter A_0, int A_1)
	{
		int num = 14;
		for (;;)
		{
			A_0.WriteStartElement(RecordTableEnumerator.b("♃⍅㹇⽉⁋ᩍ", num), RecordTableEnumerator.b("ⱃ㉅㱇㩉癋慍罏⅑㝓㹕㵗㝙㵛ⵝ也ൡᑣ\u0365٧ቩūɭᙯᵱٳ᭵\u1977\u0e79\u0f7b偽\uef7f\uf081\ue383ꦅ\uec87\uf889\ued8b轢憐ﲑ\uf393ﮕ\uf497떙꺛꺝邟钡讣쮥즧쎩슫", num));
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0095;
				case 1:
					goto IL_008A;
				case 2:
					A_0.WriteAttributeString(RecordTableEnumerator.b("㍃", num), spr\u1CFF.ᜄ[A_1][0].ToString());
					num2 = 7;
					continue;
				case 3:
					if (!spr\u1CFF.ᜄ[A_1][0].Equals(RecordTableEnumerator.b("⩃㍅⑇♉", num)))
					{
						num2 = 2;
						continue;
					}
					goto IL_017E;
				case 4:
					if (!spr\u1CFF.ᜄ[A_1][1].Equals(RecordTableEnumerator.b("⩃㍅⑇♉", num)))
					{
						num2 = 6;
						continue;
					}
					goto IL_008A;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0095;
					default:
						if (false)
						{
						}
						A_0.WriteAttributeString(RecordTableEnumerator.b("㑃㑅㭇㹉", num), spr\u1CFF.ᜄ[A_1][2].ToString());
						num2 = 8;
						continue;
					}
					break;
				case 6:
					A_0.WriteAttributeString(RecordTableEnumerator.b("ⱃ", num), spr\u1CFF.ᜄ[A_1][1].ToString());
					num2 = 1;
					continue;
				case 7:
					goto IL_017E;
				case 8:
					goto IL_017C;
				}
				break;
				IL_008A:
				num2 = 0;
				continue;
				IL_0095:
				if (true)
				{
				}
				if (!spr\u1CFF.ᜄ[A_1][2].Equals(RecordTableEnumerator.b("⩃㍅⑇♉", num)))
				{
					num2 = 5;
					continue;
				}
				goto IL_01BA;
				IL_017E:
				num2 = 4;
			}
		}
		IL_017C:
		IL_01BA:
		A_0.WriteEndElement();
	}

	// Token: 0x060054D6 RID: 21718 RVA: 0x003579C4 File Offset: 0x003569C4
	internal static void ᜀ(XmlWriter A_0, int A_1)
	{
		int num = 11;
		for (;;)
		{
			A_0.WriteStartElement(RecordTableEnumerator.b("⍀♂㍄≆╈\u094a", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue184\uf586\ue888ﲊ\ue48c\ue18e\uf690ﺒ璉뢖ꮘꮚ궜ꦞ躠캢쒤캦잨", num));
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_009D;
				case 1:
					if (!spr\u1CFF.ᜄ[A_1][0].Equals(RecordTableEnumerator.b("⽀㙂⥄⭆", num)))
					{
						num2 = 4;
						continue;
					}
					goto IL_017E;
				case 2:
					goto IL_017E;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009D;
					default:
						if (false)
						{
						}
						A_0.WriteAttributeString(RecordTableEnumerator.b("ㅀㅂ㙄㍆", num), spr\u1CFF.ᜄ[A_1][2].ToString());
						num2 = 6;
						continue;
					}
					break;
				case 4:
					A_0.WriteAttributeString(RecordTableEnumerator.b("㙀", num), spr\u1CFF.ᜄ[A_1][0].ToString());
					num2 = 2;
					continue;
				case 5:
					goto IL_008A;
				case 6:
					goto IL_017C;
				case 7:
					A_0.WriteAttributeString(RecordTableEnumerator.b("⥀", num), spr\u1CFF.ᜄ[A_1][1].ToString());
					num2 = 5;
					continue;
				case 8:
					if (!spr\u1CFF.ᜄ[A_1][1].Equals(RecordTableEnumerator.b("⽀㙂⥄⭆", num)))
					{
						num2 = 7;
						continue;
					}
					goto IL_008A;
				}
				break;
				IL_008A:
				if (true)
				{
				}
				num2 = 0;
				continue;
				IL_009D:
				if (!spr\u1CFF.ᜄ[A_1][2].Equals(RecordTableEnumerator.b("⽀㙂⥄⭆", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_01BA;
				IL_017E:
				num2 = 8;
			}
		}
		IL_017C:
		IL_01BA:
		A_0.WriteEndElement();
	}

	// Token: 0x060054D7 RID: 21719 RVA: 0x00357B94 File Offset: 0x00356B94
	internal static void ᜀ(XmlWriter A_0, spr\u1C26 A_1, sprវ A_2, RelationsCollection A_3)
	{
		int num = 9;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				num2 = 4;
				continue;
			case 2:
				goto IL_0040;
			case 3:
			{
				if (A_1 == null)
				{
					num2 = 6;
					continue;
				}
				ShapeFillType fillType = A_1.FillType;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007B;
				default:
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				break;
			}
			case 4:
				goto IL_0162;
			case 5:
			{
				ShapeFillType fillType;
				switch (fillType)
				{
				case ShapeFillType.SolidColor:
					goto IL_0057;
				case ShapeFillType.Pattern:
					goto IL_00BC;
				case ShapeFillType.Texture:
					goto IL_009E;
				case ShapeFillType.Picture:
					goto IL_0042;
				case ShapeFillType.UnknownGradient:
				case (ShapeFillType)5:
				case (ShapeFillType)6:
					goto IL_0164;
				case ShapeFillType.Gradient:
					goto IL_00DD;
				default:
					num2 = 1;
					continue;
				}
				break;
			}
			case 6:
				return;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			IL_007B:
			if (true)
			{
			}
			num2 = 3;
		}
		IL_0040:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠾㍀⩂ㅄ≆㭈", num));
		IL_0042:
		spr\u1CFF.ᜀ(A_0, A_1.Picture, A_2, A_3, A_1.ᜂ());
		return;
		IL_0057:
		spr\u1CFF.ᜀ(A_0, A_1.ᜁ(), false, A_2.\u171C(), 1.0 - A_1.Transparency);
		return;
		IL_009E:
		spr\u1CFF.ᜀ(A_0, A_1, A_2, A_3);
		return;
		IL_00BC:
		spr\u1CFF.ᜀ(A_0, A_1.ᜁ(), false, A_1.ᜀ(), false, A_1.Pattern, A_2.\u171C());
		return;
		IL_00DD:
		spr\u1CFF.ᜀ(A_0, A_1, A_2.\u171C());
		return;
		IL_0162:
		IL_0164:
		throw new NotImplementedException();
	}

	// Token: 0x060054D8 RID: 21720 RVA: 0x00357D0C File Offset: 0x00356D0C
	public static void ᜀ(XmlWriter A_0, IChartTextArea A_1, XlsWorkbook A_2, RelationsCollection A_3, double A_4)
	{
		int num = 4;
		for (;;)
		{
			IL_0009:
			int num2 = 4;
			for (;;)
			{
				sprវ sprវ;
				switch (num2)
				{
				case 0:
				{
					XlsChartTextArea xlsChartTextArea;
					if (xlsChartTextArea.HasText)
					{
						num2 = 7;
						continue;
					}
					goto IL_0132;
				}
				case 1:
					goto IL_0132;
				case 2:
				{
					if (A_1 == null)
					{
						num2 = 3;
						continue;
					}
					XlsChartTextArea xlsChartTextArea = A_1 as XlsChartTextArea;
					sprវ = A_2.DataHolder;
					A_0.WriteStartElement(RecordTableEnumerator.b("丹唻䨽ⰿ❁", num), RecordTableEnumerator.b("刹䠻䨽〿硁歃楅㭇⥉\u244b⭍㵏㍑❓硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű婳\u1975\u0a77ᵹ卻\u1a7d\uf27f\ue381\uf383\uef85\ue687\ued89\ue18b\ue28d뾏ꂑ꒓ꚕ꺗떙ﾛ\uf69d솟킡킣", num));
					num2 = 0;
					continue;
				}
				case 3:
					goto IL_00DC;
				case 5:
					goto IL_004C;
				case 6:
				{
					XlsChartTextArea xlsChartTextArea;
					if (xlsChartTextArea.ParagraphType == ChartParagraphType.Default)
					{
						num2 = 9;
						continue;
					}
					goto IL_0188;
				}
				case 7:
					spr\u1CFF.ᜂ(A_0, A_1, A_2, A_4);
					num2 = 1;
					continue;
				case 8:
					goto IL_0112;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						spr\u1CFF.ᜃ(A_0, A_1, A_2, A_4);
						num2 = 8;
						continue;
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				if (true)
				{
				}
				num2 = 2;
				continue;
				IL_0132:
				spr\u1CFF.ᜁ(A_0, A_1);
				spr\u1CFF.ᜀ(A_0, A_1);
				spr\u1CFF.ᜀ(A_0, A_1.FrameFormat, sprវ, A_3, false, false);
				num2 = 6;
			}
		}
		IL_004C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴹主圽㐿❁㙃", num));
		IL_00DC:
		throw new ArgumentNullException(RecordTableEnumerator.b("丹夻䘽㐿\u0341㙃⍅⥇", num));
		IL_0112:
		IL_0188:
		A_0.WriteEndElement();
	}

	// Token: 0x060054D9 RID: 21721 RVA: 0x00357EA8 File Offset: 0x00356EA8
	public static void ᜀ(XmlWriter A_0, string A_1, string A_2)
	{
		int num = 17;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		spr\u1CFF.ᜀ(A_0, A_1, RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\uef8aﾌ\uee8e\ue690朗ﮔ\uf096\uf498\uf79a늜궞醠鎢鎤袦쪨쎪첬\uddae얰", num), A_2);
	}

	// Token: 0x060054DA RID: 21722 RVA: 0x00357F04 File Offset: 0x00356F04
	public static void ᜀ(XmlWriter A_0, string A_1, string A_2, string A_3)
	{
		int num = 17;
		int num2 = 5;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0077;
			default:
				if (false)
				{
				}
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					if (A_1 == null)
					{
						num2 = 1;
						continue;
					}
					num2 = 2;
					continue;
				case 1:
					goto IL_00D6;
				case 2:
					if (A_3 == null)
					{
						num2 = 4;
						continue;
					}
					goto IL_00D8;
				case 3:
					goto IL_0062;
				case 4:
					goto IL_0077;
				}
				if (A_0 == null)
				{
					num2 = 3;
				}
				else
				{
					num2 = 0;
				}
				break;
			}
		}
		IL_0062:
		throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
		IL_0077:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅆ⡈❊㡌⩎", num));
		IL_00D6:
		throw new ArgumentNullException(RecordTableEnumerator.b("㍆⡈ⱊ\u034c⹎㱐㙒", num));
		IL_00D8:
		A_0.WriteStartElement(A_1, A_2);
		A_0.WriteAttributeString(RecordTableEnumerator.b("ㅆ⡈❊", num), A_3);
		A_0.WriteEndElement();
	}

	// Token: 0x060054DB RID: 21723 RVA: 0x0035800C File Offset: 0x0035700C
	public static void ᜀ(XmlWriter A_0, string A_1, bool A_2)
	{
		int num = 7;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00EB;
			case 1:
				goto IL_0044;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0046;
				default:
					if (false)
					{
					}
					if (A_1 == null)
					{
						num2 = 0;
						continue;
					}
					A_0.WriteStartElement(A_1, RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㑚ⵜ㩞འ᭢ࡤ୦ཨѪὬɮၰݲٴ奶ᙸॺ\u1a7c偾\ue580\uf182\ue484\uf086\ue088\ue58a\uea8c\ue28e\ufd90벒ꞔꞖꦘ궚늜ﲞ즠슢\ud7a4펦", num));
					num2 = 4;
					continue;
				}
				break;
			case 4:
				if (!A_2)
				{
					num2 = 6;
					continue;
				}
				num2 = 7;
				continue;
			case 5:
				goto IL_004E;
			case 6:
				goto IL_0046;
			case 7:
				goto IL_009C;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			num2 = 3;
			continue;
			IL_0046:
			num2 = 5;
		}
		IL_0044:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨼䴾⡀㝂⁄㕆", num));
		IL_004E:
		string text = RecordTableEnumerator.b("\u0d3c", num);
		goto IL_0126;
		IL_009C:
		text = RecordTableEnumerator.b("\u0c3c", num);
		goto IL_0126;
		IL_00EB:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䤼帾♀\u0d42⑄⩆ⱈ", num));
		IL_0126:
		string text2 = text;
		A_0.WriteAttributeString(RecordTableEnumerator.b("䬼帾ⵀ", num), text2);
		A_0.WriteEndElement();
	}

	// Token: 0x060054DC RID: 21724 RVA: 0x0035815C File Offset: 0x0035715C
	public static void ᜀ(XmlWriter A_0, IChartBorder A_1, IWorkbook A_2)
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
		spr\u1CFF.ᜀ(A_0, A_1 as XlsChartBorder, false, A_2, false);
	}

	// Token: 0x060054DD RID: 21725 RVA: 0x003581A8 File Offset: 0x003571A8
	public static void ᜀ(XmlWriter A_0, Color A_1, bool A_2, string A_3, string A_4, IWorkbook A_5, double A_6)
	{
		int num = 7;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_4 != null)
				{
					num2 = 1;
					continue;
				}
				goto IL_0051;
			case 1:
				num2 = 7;
				continue;
			case 2:
				goto IL_0086;
			case 3:
				goto IL_004F;
			case 5:
				goto IL_0051;
			case 6:
				goto IL_00E8;
			case 7:
			{
				if (A_4.Length == 0)
				{
					num2 = 5;
					continue;
				}
				OColor ocolor = new OColor(spr\u1D39.ᜁ);
				spr\u1CFF.ᜀ(A_0, A_1, A_2, ocolor, A_2, A_4, A_5, A_6);
				num2 = 6;
				continue;
			}
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			num2 = 0;
			continue;
			IL_0051:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00A9;
			default:
				if (false)
				{
				}
				spr\u1CFF.ᜀ(A_0, A_1, A_2, A_5, A_6);
				num2 = 2;
				break;
			}
		}
		IL_004F:
		goto IL_00A9;
		IL_0086:
		goto IL_0116;
		IL_00A9:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨼䴾⡀㝂⁄㕆", num));
		IL_00E8:
		IL_0116:
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䴼䴾㉀㝂ń♆㩈⍊", num), RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㑚ⵜ㩞འ᭢ࡤ୦ཨѪὬɮၰݲٴ奶ᙸॺ\u1a7c偾\ue580\uf182\ue484\uf086\ue088\ue58a\uea8c\ue28e\ufd90벒ꞔꞖꦘ궚늜\uf29e삠쪢쮤", num), A_3);
	}

	// Token: 0x060054DE RID: 21726 RVA: 0x003582F0 File Offset: 0x003572F0
	public static void ᜀ(XmlWriter A_0, OColor A_1, bool A_2, OColor A_3, bool A_4, string A_5, IWorkbook A_6, double A_7)
	{
		int num = 15;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_0057;
			case 2:
				if (!A_4)
				{
					num2 = 4;
					continue;
				}
				goto IL_01FA;
			case 3:
				goto IL_01A6;
			case 4:
				A_0.WriteStartElement(RecordTableEnumerator.b("❄⁆\u0a48❊㽌", num), RecordTableEnumerator.b("ⵄ㍆㵈㭊睌恎繐⁒㙔㽖㱘㙚㱜ⱞ你\u0c62ᕤɦݨ፪l\u036eᝰᱲݴ\u1a76ᡸ\u0f7a\u0e7c兾\uee80\uf182\ue284ꢆ\ued88力\uec8c\uf88e\uf890ﶒ\uf294殺\uf598뒚꾜꾞醠関誤쪦좨슪쎬", num));
				spr\u1CFF.ᜀ(A_0, A_3.ᜁ(A_6), A_7);
				A_0.WriteEndElement();
				if (true)
				{
				}
				num2 = 11;
				continue;
			case 5:
				goto IL_012E;
			case 6:
				A_0.WriteStartElement(RecordTableEnumerator.b("⍄⁆\u0a48❊㽌", num), RecordTableEnumerator.b("ⵄ㍆㵈㭊睌恎繐⁒㙔㽖㱘㙚㱜ⱞ你\u0c62ᕤɦݨ፪l\u036eᝰᱲݴ\u1a76ᡸ\u0f7a\u0e7c兾\uee80\uf182\ue284ꢆ\ued88力\uec8c\uf88e\uf890ﶒ\uf294殺\uf598뒚꾜꾞醠関誤쪦좨슪쎬", num));
				spr\u1CFF.ᜀ(A_0, A_1.ᜁ(A_6), A_7);
				A_0.WriteEndElement();
				num2 = 3;
				continue;
			case 7:
				if (A_5.Length == 0)
				{
					num2 = 9;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("㕄♆㵈㽊\u0b4c♎㵐㽒", num), RecordTableEnumerator.b("ⵄ㍆㵈㭊睌恎繐⁒㙔㽖㱘㙚㱜ⱞ你\u0c62ᕤɦݨ፪l\u036eᝰᱲݴ\u1a76ᡸ\u0f7a\u0e7c兾\uee80\uf182\ue284ꢆ\ued88力\uec8c\uf88e\uf890ﶒ\uf294殺\uf598뒚꾜꾞醠関誤쪦좨슪쎬", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("㕄㕆㩈㽊", num), A_5);
				num2 = 10;
				continue;
			case 8:
				num2 = 7;
				continue;
			case 9:
				goto IL_01F8;
			case 10:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_012E;
				default:
					if (false)
					{
					}
					if (!A_2)
					{
						num2 = 6;
						continue;
					}
					goto IL_01A6;
				}
				break;
			case 11:
				goto IL_0190;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			num2 = 5;
			continue;
			IL_012E:
			if (A_5 != null)
			{
				num2 = 8;
				continue;
			}
			goto IL_01C2;
			IL_01A6:
			num2 = 2;
		}
		IL_0057:
		throw new ArgumentNullException(RecordTableEnumerator.b("㉄㕆⁈㽊⡌㵎", num));
		IL_0190:
		goto IL_01FA;
		IL_01C2:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㙄㍆㭈ᭊ㽌⩎≐㙒⅔", num));
		IL_01F8:
		goto IL_01C2;
		IL_01FA:
		A_0.WriteEndElement();
	}

	// Token: 0x060054DF RID: 21727 RVA: 0x00358500 File Offset: 0x00357500
	public static void ᜀ(XmlWriter A_0, OColor A_1, bool A_2, OColor A_3, bool A_4, GradientPatternType A_5, IWorkbook A_6)
	{
		int num = 0;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006A;
				default:
					goto IL_011A;
				}
				break;
			case 1:
				goto IL_0053;
			case 2:
				if (!A_2)
				{
					num2 = 6;
					continue;
				}
				goto IL_0053;
			case 3:
				goto IL_0047;
			case 4:
				goto IL_006A;
			case 5:
				if (!A_4)
				{
					num2 = 4;
					continue;
				}
				goto IL_018F;
			case 6:
				A_0.WriteStartElement(RecordTableEnumerator.b("倵強礹倻䰽", num), RecordTableEnumerator.b("帵䰷丹䰻н漿流㝃╅⁇⽉⅋⽍⍏籑㭓♕㵗㑙\u245b㍝\u0c5fѡ\u0b63ᑥէ୩ᡫᵭ幯ᵱٳᅵ坷ṹ\u0e7bώ\uf77f\ueb81\uea83\ue185\ue587\ue689ꎋ벍ꂏꊑꊓ릕\uf597ﮙ\uf59b\uf09d", num));
				spr\u1CFF.ᜀ(A_0, A_1.ᜁ(A_6));
				A_0.WriteEndElement();
				num2 = 1;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			A_0.WriteStartElement(RecordTableEnumerator.b("䘵夷丹䠻砽⤿⹁⡃", num), RecordTableEnumerator.b("帵䰷丹䰻н漿流㝃╅⁇⽉⅋⽍⍏籑㭓♕㵗㑙\u245b㍝\u0c5fѡ\u0b63ᑥէ୩ᡫᵭ幯ᵱٳᅵ坷ṹ\u0e7bώ\uf77f\ueb81\uea83\ue185\ue587\ue689ꎋ벍ꂏꊑꊓ릕\uf597ﮙ\uf59b\uf09d", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("䘵䨷䤹䠻", num), ((XLSXGradientPattern)A_5).ToString());
			if (true)
			{
			}
			num2 = 2;
			continue;
			IL_0053:
			num2 = 5;
			continue;
			IL_006A:
			A_0.WriteStartElement(RecordTableEnumerator.b("吵強礹倻䰽", num), RecordTableEnumerator.b("帵䰷丹䰻н漿流㝃╅⁇⽉⅋⽍⍏籑㭓♕㵗㑙\u245b㍝\u0c5fѡ\u0b63ᑥէ୩ᡫᵭ幯ᵱٳᅵ坷ṹ\u0e7bώ\uf77f\ueb81\uea83\ue185\ue587\ue689ꎋ벍ꂏꊑꊓ릕\uf597ﮙ\uf59b\uf09d", num));
			spr\u1CFF.ᜀ(A_0, A_3.ᜁ(A_6));
			A_0.WriteEndElement();
			num2 = 0;
		}
		IL_0047:
		throw new ArgumentNullException(RecordTableEnumerator.b("䄵䨷匹䠻嬽㈿", num));
		IL_011A:
		if (false)
		{
		}
		IL_018F:
		A_0.WriteEndElement();
	}

	// Token: 0x060054E0 RID: 21728 RVA: 0x003586A4 File Offset: 0x003576A4
	public static void ᜀ(XmlWriter A_0, OColor A_1, bool A_2, IWorkbook A_3, double A_4)
	{
		int num = 17;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				break;
			case 1:
				goto IL_0075;
			case 2:
				goto IL_005E;
			case 3:
				if (!A_2)
				{
					num2 = 2;
					continue;
				}
				goto IL_00D2;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005E;
				default:
					goto IL_0056;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			A_0.WriteStartElement(RecordTableEnumerator.b("㑆♈❊\u244c⭎ᝐ㩒㥔㭖", num), RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\uef8aﾌ\uee8e\ue690朗ﮔ\uf096\uf498\uf79a늜궞醠鎢鎤袦쒨쪪쒬솮", num));
			num2 = 3;
			continue;
			IL_005E:
			spr\u1CFF.ᜀ(A_0, A_1.ᜁ(A_3), A_4);
			num2 = 1;
		}
		IL_0056:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
		IL_0075:
		IL_00D2:
		A_0.WriteEndElement();
	}

	// Token: 0x060054E1 RID: 21729 RVA: 0x0035878C File Offset: 0x0035778C
	public static void ᜀ(XmlWriter A_0, Color A_1)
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
		spr\u1CFF.ᜀ(A_0, A_1, -1.0);
	}

	// Token: 0x060054E2 RID: 21730 RVA: 0x003587D8 File Offset: 0x003577D8
	public static void ᜀ(XmlWriter A_0, ExcelColors A_1, IWorkbook A_2)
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
		spr\u1CFF.ᜀ(A_0, A_2.GetPaletteColor(A_1), -1.0);
	}

	// Token: 0x060054E3 RID: 21731 RVA: 0x0035882C File Offset: 0x0035782C
	public static void ᜀ(XmlWriter A_0, Color A_1, double A_2)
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
		int num = Convert.ToInt32(A_2 * 100000.0);
		spr\u1CFF.ᜀ(A_0, A_1, num, -1, -1);
	}

	// Token: 0x060054E4 RID: 21732 RVA: 0x00358884 File Offset: 0x00357884
	public static void ᜀ(XmlWriter A_0, Color A_1, int A_2, int A_3, int A_4)
	{
		int num = 17;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				A_0.WriteElementString(RecordTableEnumerator.b("⁆⡈♊⁌⹎", num), RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\uef8aﾌ\uee8e\ue690朗ﮔ\uf096\uf498\uf79a늜궞醠鎢鎤袦쒨쪪쒬솮", num), string.Empty);
				A_0.WriteStartElement(RecordTableEnumerator.b("㑆ⅈ⩊⥌⩎", num), RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\uef8aﾌ\uee8e\ue690朗ﮔ\uf096\uf498\uf79a늜궞醠鎢鎤袦쒨쪪쒬솮", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("ㅆ⡈❊", num), A_4.ToString());
				A_0.WriteEndElement();
				A_0.WriteElementString(RecordTableEnumerator.b("⹆❈㵊\u0a4c⹎㱐㹒㑔", num), RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\uef8aﾌ\uee8e\ue690朗ﮔ\uf096\uf498\uf79a늜궞醠鎢鎤袦쒨쪪쒬솮", num), string.Empty);
				goto IL_00FB;
			case 2:
				if (A_2 >= 0)
				{
					num2 = 3;
					continue;
				}
				goto IL_010B;
			case 3:
				A_0.WriteStartElement(RecordTableEnumerator.b("♆╈㭊╌⹎", num), RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\uef8aﾌ\uee8e\ue690朗ﮔ\uf096\uf498\uf79a늜궞醠鎢鎤袦쒨쪪쒬솮", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("ㅆ⡈❊", num), A_2.ToString());
				A_0.WriteEndElement();
				num2 = 12;
				continue;
			case 4:
				if (A_3 >= 0)
				{
					num2 = 7;
					continue;
				}
				goto IL_031A;
			case 5:
				goto IL_0106;
			case 6:
				num2 = 2;
				continue;
			case 7:
				A_0.WriteElementString(RecordTableEnumerator.b("⁆⡈♊⁌⹎", num), RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\uef8aﾌ\uee8e\ue690朗ﮔ\uf096\uf498\uf79a늜궞醠鎢鎤袦쒨쪪쒬솮", num), string.Empty);
				A_0.WriteStartElement(RecordTableEnumerator.b("㍆⁈╊㥌", num), RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\uef8aﾌ\uee8e\ue690朗ﮔ\uf096\uf498\uf79a늜궞醠鎢鎤袦쒨쪪쒬솮", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("ㅆ⡈❊", num), A_3.ToString());
				A_0.WriteEndElement();
				A_0.WriteElementString(RecordTableEnumerator.b("⹆❈㵊\u0a4c⹎㱐㹒㑔", num), RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\uef8aﾌ\uee8e\ue690朗ﮔ\uf096\uf498\uf79a늜궞醠鎢鎤袦쒨쪪쒬솮", num), string.Empty);
				num2 = 9;
				continue;
			case 8:
				goto IL_0065;
			case 9:
				goto IL_0251;
			case 10:
				if (A_4 >= 0)
				{
					num2 = 0;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00FB;
				default:
					if (false)
					{
					}
					num2 = 4;
					continue;
				}
				break;
			case 11:
				if (A_2 != 100000)
				{
					num2 = 6;
					continue;
				}
				goto IL_010B;
			case 12:
				goto IL_010B;
			}
			if (A_0 == null)
			{
				num2 = 8;
				continue;
			}
			A_0.WriteStartElement(RecordTableEnumerator.b("㑆㭈ⱊ⽌\u0c4e㵐⅒", num), RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\uef8aﾌ\uee8e\ue690朗ﮔ\uf096\uf498\uf79a늜궞醠鎢鎤袦쒨쪪쒬솮", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("ㅆ⡈❊", num), (A_1.ToArgb() & 16777215).ToString(RecordTableEnumerator.b("\u1f46罈", num)));
			num2 = 11;
			continue;
			IL_00FB:
			num2 = 5;
			continue;
			IL_010B:
			if (true)
			{
			}
			num2 = 10;
		}
		IL_0065:
		throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
		IL_0106:
		IL_0251:
		IL_031A:
		A_0.WriteEndElement();
	}

	// Token: 0x060054E5 RID: 21733 RVA: 0x00358BB4 File Offset: 0x00357BB4
	private static void ᜀ(XmlWriter A_0, XlsChartBorder A_1, bool A_2, IWorkbook A_3, bool A_4)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00B5;
			default:
				if (false)
				{
				}
				num2 = 11;
				break;
			}
			for (;;)
			{
				IL_003E:
				ChartLinePatternType pattern;
				int num3;
				switch (num2)
				{
				case 0:
				{
					if (pattern == ChartLinePatternType.Solid)
					{
						num2 = 10;
						continue;
					}
					KeyValuePair<string, string> keyValuePair = spr\u1CFF.ᜀ[pattern];
					string key = keyValuePair.Key;
					string value = keyValuePair.Value;
					spr\u1CFF.ᜀ(A_0, A_1.Color, A_1.UseDefaultLineColor, key, value, A_3, 1.0 - A_1.Transparency);
					num2 = 25;
					continue;
				}
				case 1:
					if (pattern == ChartLinePatternType.None)
					{
						num2 = 3;
						continue;
					}
					num2 = 0;
					continue;
				case 2:
					num3 = 12700;
					num2 = 27;
					continue;
				case 3:
					A_0.WriteElementString(RecordTableEnumerator.b("❈⑊\u0b4c♎㵐㽒", num), RecordTableEnumerator.b("ⅈ㽊㥌㽎歐籒穔\u2456㩘㍚㡜㉞`\u1062䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280궂\uea84\uf586\uee88ꒊ\ue98cﶎ\uf090\ue492ﲔ練ﺘ\uf69a\uf19c낞鎠鎢閤醦蚨욪첬욮\udfb0", num), string.Empty);
					num2 = 22;
					continue;
				case 4:
					if (A_1.LineWeightString != null)
					{
						num2 = 20;
						continue;
					}
					goto IL_03C9;
				case 5:
					if (num3 != -1)
					{
						if (true)
						{
						}
						num2 = 23;
						continue;
					}
					num2 = 4;
					continue;
				case 6:
					goto IL_0329;
				case 7:
					return;
				case 8:
					spr\u1CFF.ᜀ(A_0, A_1.Fill, A_3);
					num2 = 12;
					continue;
				case 9:
					goto IL_03C9;
				case 10:
					spr\u1CFF.ᜀ(A_0, A_1.Color, A_1.UseDefaultLineColor, A_3, 1.0 - A_1.Transparency);
					A_0.WriteStartElement(RecordTableEnumerator.b("㥈㥊㹌㭎ᕐ㉒♔㽖", num), RecordTableEnumerator.b("ⅈ㽊㥌㽎歐籒穔\u2456㩘㍚㡜㉞`\u1062䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280궂\uea84\uf586\uee88ꒊ\ue98cﶎ\uf090\ue492ﲔ練ﺘ\uf69a\uf19c낞鎠鎢閤醦蚨욪첬욮\udfb0", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("㽈⩊⅌", num), RecordTableEnumerator.b("㩈⑊⅌♎㕐", num));
					A_0.WriteEndElement();
					num2 = 24;
					continue;
				case 12:
					goto IL_02C8;
				case 13:
					goto IL_02E0;
				case 14:
					goto IL_00C7;
				case 15:
					if (A_4)
					{
						num2 = 6;
						continue;
					}
					goto IL_042B;
				case 16:
					if (A_1 == null)
					{
						num2 = 7;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("╈╊", num), RecordTableEnumerator.b("ⅈ㽊㥌㽎歐籒穔\u2456㩘㍚㡜㉞`\u1062䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280궂\uea84\uf586\uee88ꒊ\ue98cﶎ\uf090\ue492ﲔ練ﺘ\uf69a\uf19c낞鎠鎢閤醦蚨욪첬욮\udfb0", num));
					num2 = 18;
					continue;
				case 17:
					if (num3 == 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_03F8;
				case 18:
					if (A_1.UseDefaultFormat)
					{
						num2 = 21;
						continue;
					}
					goto IL_0329;
				case 19:
					goto IL_03C9;
				case 20:
					A_0.WriteAttributeString(RecordTableEnumerator.b("㹈", num), A_1.LineWeightString);
					num2 = 9;
					continue;
				case 21:
					num2 = 15;
					continue;
				case 22:
					goto IL_02C8;
				case 23:
					num3 = (int)(((short)A_1.Weight + 1) * 12700);
					num2 = 17;
					continue;
				case 24:
					goto IL_02C8;
				case 25:
					goto IL_02C8;
				case 26:
					if (A_1.HasGradientFill)
					{
						num2 = 8;
						continue;
					}
					num2 = 1;
					continue;
				case 27:
					goto IL_03F8;
				}
				goto IL_00B5;
				IL_02C8:
				spr\u1CFF.ᜀ(A_0, A_1.JoinType);
				num2 = 13;
				continue;
				IL_0329:
				num3 = (int)((short)A_1.Weight);
				num2 = 5;
				continue;
				IL_03C9:
				pattern = A_1.Pattern;
				num2 = 26;
				continue;
				IL_03F8:
				A_0.WriteAttributeString(RecordTableEnumerator.b("㹈", num), num3.ToString());
				num2 = 19;
			}
			IL_00C7:
			throw new ArgumentNullException(RecordTableEnumerator.b("㹈㥊\u244c㭎㑐⅒", num));
			IL_02E0:
			IL_042B:
			A_0.WriteEndElement();
			return;
			IL_00B5:
			if (A_0 == null)
			{
				num2 = 14;
				goto IL_003E;
			}
			num2 = 16;
			goto IL_003E;
		}
		}
	}

	// Token: 0x060054E6 RID: 21734 RVA: 0x00358FF4 File Offset: 0x00357FF4
	private static void ᜀ(XmlWriter A_0, XLSXBorderJoinType A_1)
	{
		int num = 2;
		int num2 = 5;
		for (;;)
		{
			string text;
			switch (num2)
			{
			case 0:
				goto IL_011C;
			case 1:
				goto IL_011C;
			case 2:
				num2 = 1;
				continue;
			case 3:
				switch (A_1)
				{
				case XLSXBorderJoinType.Round:
					text = RecordTableEnumerator.b("䨷唹䤻倽\u243f", num);
					num2 = 0;
					continue;
				case XLSXBorderJoinType.Bevel:
					text = RecordTableEnumerator.b("娷弹䨻嬽ⰿ", num);
					num2 = 7;
					continue;
				case XLSXBorderJoinType.Mitter:
					text = RecordTableEnumerator.b("唷匹䠻嬽㈿", num);
					num2 = 8;
					continue;
				default:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009B;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				}
				break;
			case 4:
				if (text != null)
				{
					num2 = 9;
					continue;
				}
				return;
			case 6:
				goto IL_005A;
			case 7:
				goto IL_011C;
			case 8:
				goto IL_011C;
			case 9:
				if (true)
				{
				}
				A_0.WriteElementString(text, RecordTableEnumerator.b("倷丹䠻丽稿流歃㕅⭇≉⥋⍍ㅏ⅑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f山\u1b73ѵί啹\u187b౽\ue17f\uf581\ued83\ue885\uef87\ue789\ue08bꆍꊏꊑ꒓ꂕ랗\uf799ﶛ\uf79d캟", num), string.Empty);
				num2 = 10;
				continue;
			case 10:
				return;
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			text = null;
			IL_009B:
			num2 = 3;
			continue;
			IL_011C:
			num2 = 4;
		}
		IL_005A:
		throw new ArgumentNullException(RecordTableEnumerator.b("伷䠹唻䨽┿ぁ", num));
	}

	// Token: 0x060054E7 RID: 21735 RVA: 0x0035916C File Offset: 0x0035816C
	private static void ᜀ(XmlWriter A_0, Image A_1, sprវ A_2, RelationsCollection A_3, bool A_4)
	{
		int num = 18;
		int num2 = 9;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0272;
			case 1:
				goto IL_0333;
			case 2:
				if (A_4)
				{
					num2 = 4;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("㭇㹉㹋⭍\u244fㅑ㱓", num), RecordTableEnumerator.b("⁇㹉㡋㹍橏絑筓╕㭗㉙㥛㍝şᅡ䩣॥ᡧཀྵɫ᙭ᵯṱታ\u1975\u0a77\u1779ᵻ\u0a7d\uf37f겁\ueb83\uf485\uef87ꖉ\ue88bﲍ\uf18f\ue591ﶓ\uf895ﾗ\uf799\uf09b놝銟銡钣邥螧잩춫잭\udeaf", num));
				A_0.WriteElementString(RecordTableEnumerator.b("⹇⍉⁋≍ɏ㝑㝓≕", num), RecordTableEnumerator.b("⁇㹉㡋㹍橏絑筓╕㭗㉙㥛㍝şᅡ䩣॥ᡧཀྵɫ᙭ᵯṱታ\u1975\u0a77\u1779ᵻ\u0a7d\uf37f겁\ueb83\uf485\uef87ꖉ\ue88bﲍ\uf18f\ue591ﶓ\uf895ﾗ\uf799\uf09b놝銟銡钣邥螧잩춫잭\udeaf", num), string.Empty);
				A_0.WriteEndElement();
				num2 = 6;
				continue;
			case 3:
				goto IL_016E;
			case 4:
				A_0.WriteStartElement(RecordTableEnumerator.b("㱇⍉⁋⭍", num), RecordTableEnumerator.b("⁇㹉㡋㹍橏絑筓╕㭗㉙㥛㍝şᅡ䩣॥ᡧཀྵɫ᙭ᵯṱታ\u1975\u0a77\u1779ᵻ\u0a7d\uf37f겁\ueb83\uf485\uef87ꖉ\ue88bﲍ\uf18f\ue591ﶓ\uf895ﾗ\uf799\uf09b놝銟銡钣邥螧잩춫잭\udeaf", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("㱇㉉", num), RecordTableEnumerator.b("硇", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("㱇㍉", num), RecordTableEnumerator.b("硇", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("㭇㉉", num), RecordTableEnumerator.b("祇穉籋繍恏扑", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("㭇㍉", num), RecordTableEnumerator.b("祇穉籋繍恏扑", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("⹇♉╋㹍", num), RecordTableEnumerator.b("♇╉≋⭍", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("⥇♉⭋⁍", num), RecordTableEnumerator.b("㱇♉", num));
				A_0.WriteEndElement();
				num2 = 0;
				continue;
			case 5:
				goto IL_014D;
			case 6:
				goto IL_0315;
			case 7:
			{
				if (A_3 == null)
				{
					num2 = 5;
					continue;
				}
				string text = A_2.ᜀ(A_1, null);
				string text2 = A_3.GenerateRelationId();
				A_3[text2] = new sprᦨ('/' + text, RecordTableEnumerator.b("⁇㹉㡋㹍橏絑筓╕㭗㉙㥛㍝şᅡ䩣॥ᡧཀྵɫ᙭ᵯṱታ\u1975\u0a77\u1779ᵻ\u0a7d\uf37f겁\ueb83\uf485\uef87ꖉ\ue38b\ue88d\uf68fﮑ\uf793\uf395\udc97\uf599ﾛ\ueb9d춟잡쪣튥螧颩鲫麭蚯鶱욳펵풷\udbb9좻ힽ꾿곁럃껅ꇇ뫉뿋\ue1cd맏뿑뗓뇕뷗", num));
				A_0.WriteStartElement(RecordTableEnumerator.b("⩇♉╋㹍ᙏ㭑㡓㩕", num), RecordTableEnumerator.b("⁇㹉㡋㹍橏絑筓╕㭗㉙㥛㍝şᅡ䩣॥ᡧཀྵɫ᙭ᵯṱታ\u1975\u0a77\u1779ᵻ\u0a7d\uf37f겁\ueb83\uf485\uef87ꖉ\ue88bﲍ\uf18f\ue591ﶓ\uf895ﾗ\uf799\uf09b놝銟銡钣邥螧잩춫잭\udeaf", num));
				A_0.WriteStartElement(RecordTableEnumerator.b("⩇♉╋㹍", num), RecordTableEnumerator.b("⁇㹉㡋㹍橏絑筓╕㭗㉙㥛㍝şᅡ䩣॥ᡧཀྵɫ᙭ᵯṱታ\u1975\u0a77\u1779ᵻ\u0a7d\uf37f겁\ueb83\uf485\uef87ꖉ\ue88bﲍ\uf18f\ue591ﶓ\uf895ﾗ\uf799\uf09b놝銟銡钣邥螧잩춫잭\udeaf", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("ⵇ❉⹋⭍㑏", num), RecordTableEnumerator.b("⁇㹉㡋㹍橏絑筓╕㭗㉙㥛㍝şᅡ䩣॥ᡧཀྵɫ᙭ᵯṱታ\u1975\u0a77\u1779ᵻ\u0a7d\uf37f겁\ueb83\uf485\uef87ꖉ\ue38b\ue88d\uf68fﮑ\uf793\uf395\udc97\uf599ﾛ\ueb9d춟잡쪣튥螧颩鲫麭蚯鶱욳펵풷\udbb9좻ힽ꾿곁럃껅ꇇ뫉뿋", num), text2);
				A_0.WriteEndElement();
				goto IL_0112;
			}
			case 8:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 10;
				continue;
			case 10:
				if (A_2 == null)
				{
					num2 = 1;
					continue;
				}
				num2 = 7;
				continue;
			case 11:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0112;
				default:
					goto IL_028D;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 11;
				continue;
			}
			num2 = 8;
			continue;
			IL_0112:
			num2 = 2;
		}
		IL_014D:
		throw new ArgumentNullException(RecordTableEnumerator.b("㩇⽉⁋⽍\u244f㭑㭓㡕⭗", num));
		IL_016E:
		throw new ArgumentNullException(RecordTableEnumerator.b("ⅇ❉ⵋ⥍㕏", num));
		IL_0272:
		goto IL_035D;
		IL_028D:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("㽇㡉╋㩍㕏⁑", num));
		IL_0315:
		goto IL_035D;
		IL_0333:
		throw new ArgumentNullException(RecordTableEnumerator.b("⁇╉⁋⩍㕏⁑", num));
		IL_035D:
		A_0.WriteEndElement();
	}

	// Token: 0x060054E8 RID: 21736 RVA: 0x003594DC File Offset: 0x003584DC
	private static void ᜀ(XmlWriter A_0, IShapeFill A_1, sprវ A_2, RelationsCollection A_3)
	{
		int num = 9;
		switch (0)
		{
		default:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				int num2 = 8;
				Image image;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00CF;
					case 1:
						goto IL_01A2;
					case 2:
						if (A_2 == null)
						{
							num2 = 11;
							continue;
						}
						num2 = 4;
						continue;
					case 3:
						if (A_1 == null)
						{
							num2 = 9;
							continue;
						}
						num2 = 2;
						continue;
					case 4:
					{
						if (A_3 == null)
						{
							num2 = 0;
							continue;
						}
						GradientTextureType texture = A_1.Texture;
						num2 = 6;
						continue;
					}
					case 5:
						goto IL_0093;
					case 6:
					{
						GradientTextureType texture;
						if (texture != GradientTextureType.UserDefined)
						{
							num2 = 7;
							continue;
						}
						image = A_1.Picture;
						num2 = 1;
						continue;
					}
					case 7:
					{
						string text = RecordTableEnumerator.b("款⑀㭂ㅄ", num);
						GradientTextureType texture;
						int num3 = (int)texture;
						byte[] resData = XlsShapeFill.GetResData(text + num3.ToString());
						byte[] array = new byte[resData.Length - 25];
						Array.Copy(resData, 25, array, 0, array.Length);
						MemoryStream memoryStream = new MemoryStream();
						XlsShapeFill.ᜀ(memoryStream, resData);
						memoryStream.Write(array, 0, array.Length);
						image = spr\u17FF.ᜀ(memoryStream);
						num2 = 10;
						continue;
					}
					case 9:
						goto IL_00F2;
					case 10:
						goto IL_0162;
					case 11:
						goto IL_01C2;
					}
					if (A_0 == null)
					{
						num2 = 5;
					}
					else
					{
						num2 = 3;
					}
				}
				IL_0093:
				break;
				IL_00CF:
				throw new ArgumentNullException(RecordTableEnumerator.b("䴾⑀⽂⑄㍆⁈⑊⍌㱎", num));
				IL_00F2:
				throw new ArgumentNullException(RecordTableEnumerator.b("朾ⵀあ\u0344⹆╈❊", num));
				IL_0162:
				IL_01A2:
				goto IL_01EC;
				IL_01C2:
				throw new ArgumentNullException(RecordTableEnumerator.b("圾⹀⽂⅄≆㭈", num));
				IL_01EC:
				spr\u1CFF.ᜀ(A_0, image, A_2, A_3, (A_1 as spr\u1C26).ᜂ());
				return;
			}
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䠾㍀⩂ㅄ≆㭈", num));
		}
	}

	// Token: 0x060054E9 RID: 21737 RVA: 0x003596EC File Offset: 0x003586EC
	private static void ᜀ(XmlWriter A_0, IShapeFill A_1, IWorkbook A_2)
	{
		switch (0)
		{
		default:
		{
			GradientStops gradientStops;
			spr\u208B spr_u208B;
			for (;;)
			{
				XlsShapeFill xlsShapeFill = (XlsShapeFill)A_1;
				gradientStops = xlsShapeFill.GradientStops;
				GradientStops preservedGradient = xlsShapeFill.PreservedGradient;
				spr_u208B = new spr\u208B();
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 7;
						continue;
					case 1:
						goto IL_00C0;
					case 2:
						goto IL_010C;
					case 3:
						goto IL_011A;
					case 4:
						if (gradientStops == null)
						{
							num = 0;
							continue;
						}
						goto IL_00C0;
					case 5:
						num = 8;
						continue;
					case 6:
						if (preservedGradient != null)
						{
							if (true)
							{
							}
							num = 5;
							continue;
						}
						goto IL_011C;
					case 7:
						if ((A_1 as spr\u1C26).ᜄ())
						{
							num = 1;
							continue;
						}
						goto IL_010C;
					case 8:
						if (preservedGradient[0].Position <= 10000)
						{
							goto IL_011C;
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
							num = 2;
							continue;
						}
						break;
					}
					break;
					IL_00C0:
					num = 6;
					continue;
					IL_010C:
					gradientStops = preservedGradient;
					num = 3;
				}
			}
			IL_011A:
			IL_011C:
			spr_u208B.ᜁ(A_0, gradientStops, A_2);
			return;
		}
		}
	}

	// Token: 0x060054EA RID: 21738 RVA: 0x00359820 File Offset: 0x00358820
	private void ᜅ(XmlWriter A_0, IChartTextArea A_1)
	{
		int num = 18;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		throw new Exception(RecordTableEnumerator.b("᱇≉⥋湍㵏㝑⁓㹕㝗㹙籛ㅝ\u125f䉡\u0b63ᙥ൧ᡩ൫\u1a6d\u196fᵱ\u1a73噵ᅷॹ屻ၽ\uef7f\uf681ꒃ\uef85\ue587憎\ue08b\ueb8dﶏ\uf791望\ue295ﶗﺙ늛", num));
	}

	// Token: 0x060054EB RID: 21739 RVA: 0x00359878 File Offset: 0x00358878
	private static void ᜃ(XmlWriter A_0, IChartTextArea A_1, IWorkbook A_2, double A_3)
	{
		int num = 8;
		for (;;)
		{
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0046;
				case 1:
					goto IL_00C3;
				case 2:
					return;
				case 4:
					if (A_2 == null)
					{
						num2 = 1;
						continue;
					}
					num2 = 5;
					continue;
				case 5:
					if (A_1 == null)
					{
						num2 = 2;
						continue;
					}
					goto IL_00C5;
				}
				if (A_0 == null)
				{
					num2 = 0;
				}
				else
				{
					num2 = 4;
				}
			}
			IL_0046:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_008F;
			}
		}
		return;
		IL_008F:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䤽㈿⭁ぃ⍅㩇", num));
		IL_00C3:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("尽⼿ⵁ⽃", num));
		IL_00C5:
		A_0.WriteStartElement(RecordTableEnumerator.b("䨽㠿ቁ㙃", num), RecordTableEnumerator.b("嘽㐿㙁㑃籅杇敉㽋ⵍ㡏㝑㥓㝕⭗瑙㍛⹝՟ౡᱣ\u0b65ѧ౩\u036bᱭᵯ፱sյ噷ᕹ\u0e7b\u197d꽿\ue681\uf683\ue785ﾇ\ue389\ue28b\ue98dﶏﺑ뮓꒕ꢗꪙꪛ놝쎟쪡얣풥\udca7", num));
		A_0.WriteStartElement(RecordTableEnumerator.b("尽⼿♁㵃ᙅ㩇", num), RecordTableEnumerator.b("嘽㐿㙁㑃籅杇敉㽋ⵍ㡏㝑㥓㝕⭗瑙㍛⹝՟ౡᱣ\u0b65ѧ౩\u036bᱭᵯ፱sյ噷ᕹ\u0e7b\u197d꽿\ue681\uf683\ue785ﾇ\ue389\ue28b\ue98dﶏﺑ뮓꒕ꢗꪙꪛ놝춟쎡춣좥", num));
		A_0.WriteEndElement();
		A_0.WriteStartElement(RecordTableEnumerator.b("刽㌿㙁ᝃ㉅ㅇ♉⥋", num), RecordTableEnumerator.b("嘽㐿㙁㑃籅杇敉㽋ⵍ㡏㝑㥓㝕⭗瑙㍛⹝՟ౡᱣ\u0b65ѧ౩\u036bᱭᵯ፱sյ噷ᕹ\u0e7b\u197d꽿\ue681\uf683\ue785ﾇ\ue389\ue28b\ue98dﶏﺑ뮓꒕ꢗꪙꪛ놝춟쎡춣좥", num));
		A_0.WriteEndElement();
		A_0.WriteStartElement(RecordTableEnumerator.b("丽", num), RecordTableEnumerator.b("嘽㐿㙁㑃籅杇敉㽋ⵍ㡏㝑㥓㝕⭗瑙㍛⹝՟ౡᱣ\u0b65ѧ౩\u036bᱭᵯ፱sյ噷ᕹ\u0e7b\u197d꽿\ue681\uf683\ue785ﾇ\ue389\ue28b\ue98dﶏﺑ뮓꒕ꢗꪙꪛ놝춟쎡춣좥", num));
		A_0.WriteStartElement(RecordTableEnumerator.b("丽ဿぁ", num), RecordTableEnumerator.b("嘽㐿㙁㑃籅杇敉㽋ⵍ㡏㝑㥓㝕⭗瑙㍛⹝՟ౡᱣ\u0b65ѧ౩\u036bᱭᵯ፱sյ噷ᕹ\u0e7b\u197d꽿\ue681\uf683\ue785ﾇ\ue389\ue28b\ue98dﶏﺑ뮓꒕ꢗꪙꪛ놝춟쎡춣좥", num));
		spr\u1CFF.ᜀ(A_0, A_1, RecordTableEnumerator.b("娽┿⑁ᙃᙅ㩇", num), A_2, A_3);
		A_0.WriteEndElement();
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x060054EC RID: 21740 RVA: 0x00359A2C File Offset: 0x00358A2C
	internal static void ᜂ(XmlWriter A_0, IChartTextArea A_1, IWorkbook A_2, double A_3)
	{
		int num = 15;
		int num2 = 16;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_013E;
			case 1:
				if (A_1 is XlsChartDataLabels)
				{
					num2 = 7;
					continue;
				}
				goto IL_01A5;
			case 2:
				spr\u1CFF.ᜂ(A_0, A_1);
				num2 = 14;
				continue;
			case 3:
				goto IL_00E7;
			case 4:
				if ((A_1 as XlsChartDataLabels).HasFormula)
				{
					num2 = 17;
					continue;
				}
				goto IL_01A5;
			case 5:
				goto IL_01A5;
			case 6:
				goto IL_01A5;
			case 7:
				num2 = 4;
				continue;
			case 8:
			{
				bool flag;
				if (flag)
				{
					num2 = 2;
					continue;
				}
				spr\u1CFF.ᜀ(A_0, A_1, A_2, RecordTableEnumerator.b("㝄⹆⩈⍊", num), A_3);
				if (true)
				{
				}
				num2 = 0;
				continue;
			}
			case 9:
			{
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("ㅄ㽆", num), RecordTableEnumerator.b("ⵄ㍆㵈㭊睌恎繐⁒㙔㽖㱘㙚㱜ⱞ你\u0c62ᕤɦݨ፪l\u036eᝰᱲݴ\u1a76ᡸ\u0f7a\u0e7c兾\uee80\uf182\ue284ꢆ\ued88力\uec8c\uf88e\uf890ﶒ\uf294殺\uf598뒚꾜꾞醠関誤쒦솨쪪\udfac\udbae", num));
				bool flag = false;
				num2 = 15;
				continue;
			}
			case 10:
				num2 = 12;
				continue;
			case 11:
				goto IL_006C;
			case 12:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0191;
				default:
					if (false)
					{
					}
					if ((A_1 as XlsChartTextArea).IsFormula)
					{
						num2 = 13;
						continue;
					}
					goto IL_0080;
				}
				break;
			case 13:
			{
				bool flag = true;
				num2 = 5;
				continue;
			}
			case 14:
				goto IL_00C6;
			case 15:
				if (A_1 is XlsChartTextArea)
				{
					num2 = 10;
					continue;
				}
				goto IL_0080;
			case 17:
			{
				bool flag = true;
				num2 = 6;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 11;
				continue;
			}
			num2 = 9;
			continue;
			IL_0080:
			num2 = 1;
			continue;
			IL_01A5:
			num2 = 8;
		}
		IL_006C:
		goto IL_0191;
		IL_00C6:
		goto IL_021F;
		IL_00E7:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅄ≆ㅈ㽊\u0c4c㵎㑐㉒", num));
		IL_013E:
		goto IL_021F;
		IL_0191:
		throw new ArgumentNullException(RecordTableEnumerator.b("㉄㕆⁈㽊⡌㵎", num));
		IL_021F:
		A_0.WriteEndElement();
	}

	// Token: 0x060054ED RID: 21741 RVA: 0x00359C60 File Offset: 0x00358C60
	public static void ᜀ(XmlWriter A_0, IChartTextArea A_1, IWorkbook A_2, string A_3, double A_4)
	{
		int num = 0;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_00A1;
			case 1:
				goto IL_008B;
			case 2:
				goto IL_003C;
			}
			IL_0029:
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 2;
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
				num2 = 0;
				continue;
			}
			goto IL_0029;
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䄵䨷匹䠻嬽㈿", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("䈵崷䈹䠻缽㈿❁╃", num));
		IL_00A1:
		A_0.WriteStartElement(A_3, RecordTableEnumerator.b("帵䰷丹䰻н漿流㝃╅⁇⽉⅋⽍⍏籑㭓♕㵗㑙\u245b㍝\u0c5fѡ\u0b63ᑥէ୩ᡫᵭ幯ᵱٳᅵ坷ṹ\u0e7bώ\uf77f\ueb81\uea83\ue185\ue587\ue689ꎋ벍ꂏꊑꊓ릕ﮗ\uf299ﶛ\uec9d풟", num));
		spr\u1CFF.ᜄ(A_0, A_1);
		spr\u1CFF.ᜃ(A_0, A_1);
		spr\u1CFF.ᜁ(A_0, A_1, A_2, A_4);
		A_0.WriteEndElement();
	}

	// Token: 0x060054EE RID: 21742 RVA: 0x00359D44 File Offset: 0x00358D44
	private static void ᜄ(XmlWriter A_0, IChartTextArea A_1)
	{
		int num = 12;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0138;
			case 1:
			{
				sprᮟ sprᮟ;
				int num3 = sprᮟ.TextRotationAngle * 60000;
				A_0.WriteAttributeString(RecordTableEnumerator.b("ぁ⭃㉅", num), num3.ToString());
				num2 = 4;
				continue;
			}
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0071;
				default:
				{
					if (false)
					{
					}
					if (true)
					{
					}
					sprᮟ sprᮟ;
					if (sprᮟ.ᜂ())
					{
						num2 = 1;
						continue;
					}
					goto IL_013D;
				}
				}
				break;
			case 3:
			{
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("⁁⭃≅ㅇᩉ㹋", num), RecordTableEnumerator.b("⩁ぃ㉅㡇灉捋慍⍏ㅑ㱓㍕㕗㭙⽛灝ཟቡţࡥ\u1067ݩk\u086dὯqᥳ\u1775౷ॹ剻ᅽ\uf27f\ue581ꮃ\ue285慎\ueb89ﮋ\ue78dﺏ\uf591煉歹랗ꢙ겛꺝隟趡즣장솧쒩", num));
				sprᮟ sprᮟ = A_1 as XlsChartTextArea;
				goto IL_0071;
			}
			case 4:
				goto IL_011A;
			case 5:
				goto IL_0043;
			}
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			num2 = 3;
			continue;
			IL_0071:
			num2 = 2;
		}
		IL_0043:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕁㙃⽅㱇⽉㹋", num));
		IL_011A:
		goto IL_013D;
		IL_0138:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙁⅃㹅㱇\u0b49㹋⭍ㅏ", num));
		IL_013D:
		A_0.WriteEndElement();
	}

	// Token: 0x060054EF RID: 21743 RVA: 0x00359E94 File Offset: 0x00358E94
	private static void ᜃ(XmlWriter A_0, IChartTextArea A_1)
	{
		int num = 11;
		for (;;)
		{
			if (true)
			{
			}
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_003C;
				case 1:
					if (A_1 == null)
					{
						num2 = 3;
						continue;
					}
					goto IL_007B;
				case 3:
					goto IL_0065;
				}
				if (A_0 == null)
				{
					num2 = 0;
				}
				else
				{
					num2 = 1;
				}
			}
			IL_007B:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0091;
			}
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙀ㅂⱄ㍆ⱈ㥊", num));
		IL_0065:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕀♂㵄㍆ࡈ㥊⡌⹎", num));
		IL_0091:
		if (false)
		{
		}
		A_0.WriteStartElement(RecordTableEnumerator.b("ⵀあㅄᑆ㵈㉊⅌⩎", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue184\uf586\ue888ﲊ\ue48c\ue18e\uf690ﺒ璉뢖ꮘꮚ궜ꦞ躠캢쒤캦잨", num));
		A_0.WriteEndElement();
	}

	// Token: 0x060054F0 RID: 21744 RVA: 0x00359F6C File Offset: 0x00358F6C
	private static void ᜁ(XmlWriter A_0, IChartTextArea A_1, IWorkbook A_2, double A_3)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			int num2 = 14;
			for (;;)
			{
				int num3;
				int num4;
				string[] array;
				switch (num2)
				{
				case 0:
					num2 = 10;
					continue;
				case 1:
					if ((A_1 as XlsChartTextArea).ChartAlRuns != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_012C;
				case 2:
					if (A_1 is XlsChartTextArea)
					{
						num2 = 15;
						continue;
					}
					goto IL_012C;
				case 3:
					goto IL_00D9;
				case 4:
					goto IL_01F5;
				case 5:
					num2 = 12;
					continue;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01F5;
					default:
						if (false)
						{
						}
						goto IL_0159;
					}
					break;
				case 7:
					if (num3 >= num4)
					{
						num2 = 8;
						continue;
					}
					spr\u1CFF.ᜀ(A_0, A_1, array[num3], A_2, A_3);
					num3++;
					num2 = 6;
					continue;
				case 8:
					return;
				case 9:
					goto IL_0075;
				case 10:
					if ((A_1 as XlsChartTextArea).ChartAlRuns.ᜀ().Length > 0)
					{
						num2 = 4;
						continue;
					}
					goto IL_012C;
				case 11:
					goto IL_0159;
				case 12:
					if ((A_1 as XlsChartTextArea).ChartAlRuns.ᜀ() != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_012C;
				case 13:
					if (A_1 == null)
					{
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					num2 = 2;
					continue;
				case 15:
					num2 = 1;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 9;
					continue;
				}
				num2 = 13;
				continue;
				IL_012C:
				array = A_1.Text.Split(new char[] { '\n' });
				num3 = 0;
				num4 = array.Length;
				num2 = 11;
				continue;
				IL_0159:
				num2 = 7;
			}
			IL_0075:
			throw new ArgumentNullException(RecordTableEnumerator.b("㹈㥊\u244c㭎㑐⅒", num));
			IL_00D9:
			throw new ArgumentNullException(RecordTableEnumerator.b("㵈⹊㕌㭎ၐ⅒ご㙖", num));
			IL_01F5:
			spr\u1CFF.ᜀ(A_0, A_1, A_2, A_3);
			return;
		}
		}
	}

	// Token: 0x060054F1 RID: 21745 RVA: 0x0035A19C File Offset: 0x0035919C
	private static void ᜀ(XmlWriter A_0, IChartTextArea A_1, IWorkbook A_2, double A_3)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			for (;;)
			{
				int num3;
				int num4;
				int num5;
				switch (num2)
				{
				case 0:
					goto IL_023C;
				case 1:
					if (num3 < (A_1 as XlsChartTextArea).ChartAlRuns.ᜀ().Length - 1)
					{
						num2 = 11;
						continue;
					}
					num4 = A_1.Text.Length - (int)(A_1 as XlsChartTextArea).ChartAlRuns.ᜀ()[num3].ᜂ();
					num2 = 10;
					continue;
				case 2:
					if (A_1 == null)
					{
						num2 = 13;
						continue;
					}
					if (true)
					{
					}
					num2 = 9;
					continue;
				case 3:
					goto IL_023C;
				case 5:
					goto IL_033E;
				case 6:
					if (num3 >= (A_1 as XlsChartTextArea).ChartAlRuns.ᜀ().Length)
					{
						num2 = 8;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("㩇", num), RecordTableEnumerator.b("⁇㹉㡋㹍橏絑筓╕㭗㉙㥛㍝şᅡ䩣॥ᡧཀྵɫ᙭ᵯṱታ\u1975\u0a77\u1779ᵻ\u0a7d\uf37f겁\ueb83\uf485\uef87ꖉ\ue88bﲍ\uf18f\ue591ﶓ\uf895ﾗ\uf799\uf09b놝銟銡钣邥螧잩춫잭\udeaf", num));
					num5 = 0;
					num4 = 0;
					num5 = (int)(A_1 as XlsChartTextArea).ChartAlRuns.ᜀ()[num3].ᜂ();
					num2 = 1;
					continue;
				case 7:
					goto IL_0070;
				case 8:
					goto IL_026C;
				case 9:
					if (A_2 == null)
					{
						num2 = 5;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0067;
					default:
						if (false)
						{
						}
						A_0.WriteStartElement(RecordTableEnumerator.b("㡇", num), RecordTableEnumerator.b("⁇㹉㡋㹍橏絑筓╕㭗㉙㥛㍝şᅡ䩣॥ᡧཀྵɫ᙭ᵯṱታ\u1975\u0a77\u1779ᵻ\u0a7d\uf37f겁\ueb83\uf485\uef87ꖉ\ue88bﲍ\uf18f\ue591ﶓ\uf895ﾗ\uf799\uf09b놝銟銡钣邥螧잩춫잭\udeaf", num));
						A_0.WriteStartElement(RecordTableEnumerator.b("㡇ᩉ㹋", num), RecordTableEnumerator.b("⁇㹉㡋㹍橏絑筓╕㭗㉙㥛㍝şᅡ䩣॥ᡧཀྵɫ᙭ᵯṱታ\u1975\u0a77\u1779ᵻ\u0a7d\uf37f겁\ueb83\uf485\uef87ꖉ\ue88bﲍ\uf18f\ue591ﶓ\uf895ﾗ\uf799\uf09b놝銟銡钣邥螧잩춫잭\udeaf", num));
						A_0.WriteStartElement(RecordTableEnumerator.b("ⱇ⽉⩋ᱍO⁑", num), RecordTableEnumerator.b("⁇㹉㡋㹍橏絑筓╕㭗㉙㥛㍝şᅡ䩣॥ᡧཀྵɫ᙭ᵯṱታ\u1975\u0a77\u1779ᵻ\u0a7d\uf37f겁\ueb83\uf485\uef87ꖉ\ue88bﲍ\uf18f\ue591ﶓ\uf895ﾗ\uf799\uf09b놝銟銡钣邥螧잩춫잭\udeaf", num));
						A_0.WriteEndElement();
						A_0.WriteEndElement();
						num3 = 0;
						num2 = 3;
						continue;
					}
					break;
				case 10:
					goto IL_0163;
				case 11:
					num4 = (int)(A_1 as XlsChartTextArea).ChartAlRuns.ᜀ()[num3 + 1].ᜂ() - num5;
					num2 = 12;
					continue;
				case 12:
					goto IL_0163;
				case 13:
					goto IL_015E;
				}
				goto IL_0061;
				IL_0067:
				num2 = 7;
				continue;
				IL_0061:
				if (A_0 == null)
				{
					goto IL_0067;
				}
				num2 = 2;
				continue;
				IL_0163:
				string text = A_1.Text.Substring(num5, num4);
				(A_1 as XlsChartTextArea).ᜀ((int)(A_1 as XlsChartTextArea).ChartAlRuns.ᜀ()[num3].ᜀ());
				spr\u1CFF.ᜀ(A_0, A_1, RecordTableEnumerator.b("㩇ᩉ㹋", num), A_2, A_3);
				A_0.WriteStartElement(RecordTableEnumerator.b("㱇", num), RecordTableEnumerator.b("⁇㹉㡋㹍橏絑筓╕㭗㉙㥛㍝şᅡ䩣॥ᡧཀྵɫ᙭ᵯṱታ\u1975\u0a77\u1779ᵻ\u0a7d\uf37f겁\ueb83\uf485\uef87ꖉ\ue88bﲍ\uf18f\ue591ﶓ\uf895ﾗ\uf799\uf09b놝銟銡钣邥螧잩춫잭\udeaf", num));
				A_0.WriteString(text);
				A_0.WriteEndElement();
				A_0.WriteEndElement();
				num3++;
				num2 = 0;
				continue;
				IL_023C:
				num2 = 6;
			}
			IL_0070:
			throw new ArgumentNullException(RecordTableEnumerator.b("㽇㡉╋㩍㕏⁑", num));
			IL_015E:
			throw new ArgumentNullException(RecordTableEnumerator.b("㱇⽉㑋㩍ᅏ⁑ㅓ㝕", num));
			IL_026C:
			A_0.WriteEndElement();
			return;
			IL_033E:
			throw new ArgumentNullException(RecordTableEnumerator.b("⩇╉⍋╍", num));
		}
		}
	}

	// Token: 0x060054F2 RID: 21746 RVA: 0x0035A4F4 File Offset: 0x003594F4
	private static void ᜀ(XmlWriter A_0, IChartTextArea A_1, string A_2, IWorkbook A_3, double A_4)
	{
		int num = 2;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		A_0.WriteStartElement(RecordTableEnumerator.b("䠷", num), RecordTableEnumerator.b("倷丹䠻丽稿流歃㕅⭇≉⥋⍍ㅏ⅑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f山\u1b73ѵί啹\u187b౽\ue17f\uf581\ued83\ue885\uef87\ue789\ue08bꆍꊏꊑ꒓ꂕ랗\uf799ﶛ\uf79d캟", num));
		A_0.WriteStartElement(RecordTableEnumerator.b("䠷樹主", num), RecordTableEnumerator.b("倷丹䠻丽稿流歃㕅⭇≉⥋⍍ㅏ⅑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f山\u1b73ѵί啹\u187b౽\ue17f\uf581\ued83\ue885\uef87\ue789\ue08bꆍꊏꊑ꒓ꂕ랗\uf799ﶛ\uf79d캟", num));
		A_0.WriteStartElement(RecordTableEnumerator.b("尷弹娻氽ဿぁ", num), RecordTableEnumerator.b("倷丹䠻丽稿流歃㕅⭇≉⥋⍍ㅏ⅑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f山\u1b73ѵί啹\u187b౽\ue17f\uf581\ued83\ue885\uef87\ue789\ue08bꆍꊏꊑ꒓ꂕ랗\uf799ﶛ\uf79d캟", num));
		A_0.WriteEndElement();
		A_0.WriteEndElement();
		A_0.WriteStartElement(RecordTableEnumerator.b("䨷", num), RecordTableEnumerator.b("倷丹䠻丽稿流歃㕅⭇≉⥋⍍ㅏ⅑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f山\u1b73ѵί啹\u187b౽\ue17f\uf581\ued83\ue885\uef87\ue789\ue08bꆍꊏꊑ꒓ꂕ랗\uf799ﶛ\uf79d캟", num));
		spr\u1CFF.ᜀ(A_0, A_1, RecordTableEnumerator.b("䨷樹主", num), A_3, A_4);
		A_0.WriteStartElement(RecordTableEnumerator.b("䰷", num), RecordTableEnumerator.b("倷丹䠻丽稿流歃㕅⭇≉⥋⍍ㅏ⅑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f山\u1b73ѵί啹\u187b౽\ue17f\uf581\ued83\ue885\uef87\ue789\ue08bꆍꊏꊑ꒓ꂕ랗\uf799ﶛ\uf79d캟", num));
		A_0.WriteString(A_2);
		A_0.WriteEndElement();
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x060054F3 RID: 21747 RVA: 0x0035A620 File Offset: 0x00359620
	public static void ᜀ(XmlWriter A_0, IFont A_1, string A_2, IWorkbook A_3, double A_4)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 55;
			for (;;)
			{
				string text;
				int num3;
				string text2;
				IInternalFont internalFont;
				string text3;
				switch (num2)
				{
				case 0:
					goto IL_0444;
				case 1:
					goto IL_0658;
				case 2:
					if (A_1.Underline != FontUnderlineType.Single)
					{
						num2 = 52;
						continue;
					}
					num2 = 58;
					continue;
				case 3:
					num2 = 21;
					continue;
				case 4:
					text = RecordTableEnumerator.b("瑄", num);
					goto IL_0255;
				case 5:
					goto IL_01F6;
				case 6:
					A_0.WriteAttributeString(RecordTableEnumerator.b("㙄㍆㭈≊♌⩎", num), RecordTableEnumerator.b("㙄⥆⹈ᡊ㥌㵎㡐㡒ご", num));
					num2 = 42;
					continue;
				case 7:
					num2 = 43;
					continue;
				case 8:
				{
					string language;
					A_0.WriteAttributeString(RecordTableEnumerator.b("⥄♆❈ⱊ", num), language);
					num2 = 56;
					continue;
				}
				case 9:
				{
					string language;
					if (language != null)
					{
						num2 = 8;
						continue;
					}
					goto IL_0493;
				}
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0178;
					default:
						if (false)
						{
						}
						goto IL_0468;
					}
					break;
				case 11:
					if (num3 != 0)
					{
						num2 = 47;
						continue;
					}
					goto IL_01F6;
				case 12:
					if (A_1.Underline != FontUnderlineType.None)
					{
						num2 = 28;
						continue;
					}
					goto IL_0468;
				case 13:
					num3 = 30000;
					num2 = 0;
					continue;
				case 14:
					num2 = 16;
					continue;
				case 15:
					goto IL_06E0;
				case 16:
					text2 = RecordTableEnumerator.b("畄", num);
					goto IL_0548;
				case 17:
					goto IL_01D2;
				case 18:
					if (!A_1.IsItalic)
					{
						num2 = 7;
						continue;
					}
					goto IL_0152;
				case 19:
					if (A_1.FontName != RecordTableEnumerator.b("ل♆╈≊⽌㵎㡐", num))
					{
						num2 = 37;
						continue;
					}
					goto IL_0852;
				case 20:
				{
					string language = internalFont.Font.Language;
					num2 = 9;
					continue;
				}
				case 21:
					if (internalFont.Font.\u1716.Bold != null)
					{
						num2 = 15;
						continue;
					}
					goto IL_0690;
				case 22:
					goto IL_06B8;
				case 23:
					if (internalFont != null)
					{
						num2 = 20;
						continue;
					}
					goto IL_0493;
				case 24:
					goto IL_012E;
				case 25:
					if (internalFont.Font.\u1716 != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_0690;
				case 26:
					if (!A_1.IsAutoColor)
					{
						num2 = 31;
						continue;
					}
					goto IL_077C;
				case 27:
					goto IL_0690;
				case 28:
					num2 = 2;
					continue;
				case 29:
					num2 = 59;
					continue;
				case 30:
					if (!A_1.IsItalic)
					{
						num2 = 14;
						continue;
					}
					num2 = 46;
					continue;
				case 31:
					A_0.WriteStartElement(RecordTableEnumerator.b("㙄⡆╈≊⥌\u094e㡐㽒㥔", num), RecordTableEnumerator.b("ⵄ㍆㵈㭊睌恎繐⁒㙔㽖㱘㙚㱜ⱞ你\u0c62ᕤɦݨ፪l\u036eᝰᱲݴ\u1a76ᡸ\u0f7a\u0e7c兾\uee80\uf182\ue284ꢆ\ued88力\uec8c\uf88e\uf890ﶒ\uf294殺\uf598뒚꾜꾞醠関誤쪦좨슪쎬", num));
					spr\u1CFF.ᜀ(A_0, A_1.Color);
					A_0.WriteEndElement();
					num2 = 53;
					continue;
				case 32:
					if (A_1.IsSuperscript)
					{
						num2 = 13;
						continue;
					}
					goto IL_0444;
				case 33:
					text3 = RecordTableEnumerator.b("⅄╆╈", num);
					goto IL_080D;
				case 34:
					text = RecordTableEnumerator.b("畄", num);
					goto IL_0255;
				case 35:
					goto IL_037C;
				case 36:
					num2 = 25;
					continue;
				case 37:
					A_0.WriteStartElement(RecordTableEnumerator.b("⥄♆㵈≊⍌", num), RecordTableEnumerator.b("ⵄ㍆㵈㭊睌恎繐⁒㙔㽖㱘㙚㱜ⱞ你\u0c62ᕤɦݨ፪l\u036eᝰᱲݴ\u1a76ᡸ\u0f7a\u0e7c兾\uee80\uf182\ue284ꢆ\ued88力\uec8c\uf88e\uf890ﶒ\uf294殺\uf598뒚꾜꾞醠関誤쪦좨슪쎬", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("ㅄ㹆㥈⹊⭌⹎㉐㙒", num), A_1.FontName);
					A_0.WriteEndElement();
					A_0.WriteStartElement(RecordTableEnumerator.b("⁄♆", num), RecordTableEnumerator.b("ⵄ㍆㵈㭊睌恎繐⁒㙔㽖㱘㙚㱜ⱞ你\u0c62ᕤɦݨ፪l\u036eᝰᱲݴ\u1a76ᡸ\u0f7a\u0e7c兾\uee80\uf182\ue284ꢆ\ued88力\uec8c\uf88e\uf890ﶒ\uf294殺\uf598뒚꾜꾞醠関誤쪦좨슪쎬", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("ㅄ㹆㥈⹊⭌⹎㉐㙒", num), A_1.FontName);
					A_0.WriteEndElement();
					A_0.WriteStartElement(RecordTableEnumerator.b("♄㑆", num), RecordTableEnumerator.b("ⵄ㍆㵈㭊睌恎繐⁒㙔㽖㱘㙚㱜ⱞ你\u0c62ᕤɦݨ፪l\u036eᝰᱲݴ\u1a76ᡸ\u0f7a\u0e7c兾\uee80\uf182\ue284ꢆ\ued88力\uec8c\uf88e\uf890ﶒ\uf294殺\uf598뒚꾜꾞醠関誤쪦좨슪쎬", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("ㅄ㹆㥈⹊⭌⹎㉐㙒", num), A_1.FontName);
					A_0.WriteEndElement();
					num2 = 35;
					continue;
				case 38:
					if (A_1.IsSubscript)
					{
						num2 = 44;
						continue;
					}
					goto IL_06B8;
				case 39:
					if (A_1 == null)
					{
						num2 = 1;
						continue;
					}
					num2 = 57;
					continue;
				case 40:
					goto IL_0615;
				case 41:
					if (A_1.IsStrikethrough)
					{
						num2 = 6;
						continue;
					}
					goto IL_04F2;
				case 42:
					goto IL_04F2;
				case 43:
					if (internalFont.Font.\u1716 != null)
					{
						num2 = 29;
						continue;
					}
					goto IL_0615;
				case 44:
					num3 = -25000;
					num2 = 22;
					continue;
				case 45:
					num2 = 34;
					continue;
				case 46:
					text2 = RecordTableEnumerator.b("瑄", num);
					goto IL_0548;
				case 47:
					A_0.WriteAttributeString(RecordTableEnumerator.b("❄♆㩈⹊⅌♎㽐㙒", num), num3.ToString());
					num2 = 5;
					continue;
				case 48:
					if (A_2.Length == 0)
					{
						num2 = 17;
						continue;
					}
					A_0.WriteStartElement(A_2, RecordTableEnumerator.b("ⵄ㍆㵈㭊睌恎繐⁒㙔㽖㱘㙚㱜ⱞ你\u0c62ᕤɦݨ፪l\u036eᝰᱲݴ\u1a76ᡸ\u0f7a\u0e7c兾\uee80\uf182\ue284ꢆ\ued88力\uec8c\uf88e\uf890ﶒ\uf294殺\uf598뒚꾜꾞醠関誤쪦좨슪쎬", num));
					num2 = 54;
					continue;
				case 49:
					if (!A_1.IsBold)
					{
						num2 = 36;
						continue;
					}
					goto IL_06E0;
				case 50:
					goto IL_0152;
				case 51:
					num2 = 48;
					continue;
				case 52:
					num2 = 33;
					continue;
				case 53:
					goto IL_077C;
				case 54:
					if (!A_1.IsBold)
					{
						num2 = 45;
						continue;
					}
					goto IL_0178;
				case 56:
					goto IL_0493;
				case 57:
					if (A_2 != null)
					{
						num2 = 51;
						continue;
					}
					goto IL_0578;
				case 58:
					text3 = RecordTableEnumerator.b("㙄⥆⹈", num);
					goto IL_080D;
				case 59:
					if (internalFont.Font.\u1716.Italic != null)
					{
						num2 = 50;
						continue;
					}
					goto IL_0615;
				}
				if (A_0 == null)
				{
					num2 = 24;
					continue;
				}
				num2 = 39;
				continue;
				IL_0152:
				string text4;
				A_0.WriteAttributeString(RecordTableEnumerator.b("ⱄ", num), text4);
				num2 = 40;
				continue;
				IL_0178:
				num2 = 4;
				continue;
				IL_01F6:
				num2 = 26;
				continue;
				IL_0255:
				string text5 = text;
				num2 = 30;
				continue;
				IL_0444:
				num2 = 11;
				continue;
				IL_0468:
				num3 = 0;
				num2 = 38;
				continue;
				IL_0493:
				num2 = 49;
				continue;
				IL_04F2:
				int num4 = (int)(A_1.Size * 100.0);
				A_0.WriteAttributeString(RecordTableEnumerator.b("㙄㵆", num), num4.ToString());
				num2 = 12;
				continue;
				IL_0548:
				text4 = text2;
				internalFont = A_1 as IInternalFont;
				if (true)
				{
				}
				num2 = 23;
				continue;
				IL_0615:
				num2 = 41;
				continue;
				IL_0690:
				num2 = 18;
				continue;
				IL_06B8:
				num2 = 32;
				continue;
				IL_06E0:
				A_0.WriteAttributeString(RecordTableEnumerator.b("❄", num), text5);
				num2 = 27;
				continue;
				IL_077C:
				num2 = 19;
				continue;
				IL_080D:
				string text6 = text3;
				A_0.WriteAttributeString(RecordTableEnumerator.b("い", num), text6);
				num2 = 10;
			}
			IL_012E:
			throw new ArgumentNullException(RecordTableEnumerator.b("㉄㕆⁈㽊⡌㵎", num));
			IL_01D2:
			goto IL_0578;
			IL_037C:
			goto IL_0852;
			IL_0578:
			throw new ArgumentException(RecordTableEnumerator.b("⡄♆⁈╊᥌⹎㙐ᵒ㑔㩖㱘", num));
			IL_0658:
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅄ≆ㅈ㽊\u0c4c㵎㑐㉒", num));
			IL_0852:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x060054F4 RID: 21748 RVA: 0x0035AE88 File Offset: 0x00359E88
	private static void ᜂ(XmlWriter A_0, IChartTextArea A_1)
	{
		int num = 5;
		string text;
		for (;;)
		{
			text = A_1.Text;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (text[0] == '=')
					{
						num2 = 2;
						continue;
					}
					goto IL_00B1;
				case 1:
					if (A_0 == null)
					{
						num2 = 3;
						continue;
					}
					if (true)
					{
					}
					num2 = 0;
					continue;
				case 2:
					text = UtilityMethods.ᜀ(text);
					num2 = 4;
					continue;
				case 3:
					goto IL_003F;
				case 4:
					goto IL_005A;
				}
				break;
			}
		}
		IL_003F:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_005A:
			break;
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䰺似嘾㕀♂㝄", num));
		}
		IL_00B1:
		A_0.WriteStartElement(RecordTableEnumerator.b("䠺䤼䴾ፀ♂⍄", num), RecordTableEnumerator.b("区䤼䬾ㅀ祂橄框㩈⡊╌⩎㱐㉒♔祖㙘⭚㡜ㅞᥠ\u0e62।Ŧ٨ᥪl\u0e6eհr孴ᡶ\u0b78ᱺ剼᭾\uf380\ue282\uf284\uee86\ue788\uec8a\ue08c\ue38e뺐ꆒꖔꞖ꾘뒚ﺜ\uf79e삠톢톤", num));
		A_0.WriteElementString(RecordTableEnumerator.b("崺", num), RecordTableEnumerator.b("区䤼䬾ㅀ祂橄框㩈⡊╌⩎㱐㉒♔祖㙘⭚㡜ㅞᥠ\u0e62।Ŧ٨ᥪl\u0e6eհr孴ᡶ\u0b78ᱺ剼᭾\uf380\ue282\uf284\uee86\ue788\uec8a\ue08c\ue38e뺐ꆒꖔꞖ꾘뒚ﺜ\uf79e삠톢톤", num), text);
		A_0.WriteElementString(RecordTableEnumerator.b("䠺䤼䴾ɀ≂♄⽆ⱈ", num), RecordTableEnumerator.b("区䤼䬾ㅀ祂橄框㩈⡊╌⩎㱐㉒♔祖㙘⭚㡜ㅞᥠ\u0e62।Ŧ٨ᥪl\u0e6eհr孴ᡶ\u0b78ᱺ剼᭾\uf380\ue282\uf284\uee86\ue788\uec8a\ue08c\ue38e뺐ꆒꖔꞖ꾘뒚ﺜ\uf79e삠톢톤", num), string.Empty);
		A_0.WriteEndElement();
	}

	// Token: 0x060054F5 RID: 21749 RVA: 0x0035AFB8 File Offset: 0x00359FB8
	internal static void ᜁ(XmlWriter A_0, IChartTextArea A_1)
	{
		Stream stream;
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0065:
			stream.Position = 0L;
			ShapeParser.WriteNodeFromStream(A_0, stream);
			num = 2;
			break;
		default:
			if (false)
			{
			}
			goto IL_003A;
		}
		for (;;)
		{
			IL_0028:
			switch (num)
			{
			case 0:
				goto IL_0063;
			case 1:
				if (true)
				{
				}
				if (stream != null)
				{
					num = 0;
					continue;
				}
				return;
			case 2:
				return;
			}
			goto IL_003A;
		}
		IL_0063:
		goto IL_0065;
		IL_003A:
		sprᮟ sprᮟ = A_1 as sprᮟ;
		stream = sprᮟ.ᜁ();
		num = 1;
		goto IL_0028;
	}

	// Token: 0x060054F6 RID: 21750 RVA: 0x0035B044 File Offset: 0x0035A044
	private static void ᜀ(XmlWriter A_0, IChartTextArea A_1)
	{
		int num = 0;
		int num2 = 0;
		for (;;)
		{
			Stream stream;
			switch (num2)
			{
			case 1:
				stream.Position = 0L;
				ShapeParser.WriteNodeFromStream(A_0, stream);
				num2 = 2;
				continue;
			case 2:
				goto IL_005B;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0065;
				default:
					goto IL_009C;
				}
				break;
			case 4:
				if (stream != null)
				{
					num2 = 1;
					continue;
				}
				return;
			}
			if (A_1 == null)
			{
				num2 = 3;
				continue;
			}
			IL_0065:
			stream = ((XlsChartTextArea)A_1).OverlayStream;
			num2 = 4;
		}
		IL_005B:
		if (true)
		{
		}
		return;
		IL_009C:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䈵崷䈹䠻缽㈿❁╃", num));
	}

	// Token: 0x04002900 RID: 10496
	private static Dictionary<ChartLinePatternType, KeyValuePair<string, string>> ᜀ;

	// Token: 0x04002901 RID: 10497
	internal static string[][] ᜁ;

	// Token: 0x04002902 RID: 10498
	internal static string[][] ᜂ;

	// Token: 0x04002903 RID: 10499
	internal static string[][] ᜃ;

	// Token: 0x04002904 RID: 10500
	internal static string[][] ᜄ;

	// Token: 0x04002905 RID: 10501
	internal static string[][] ᜅ;

	// Token: 0x04002906 RID: 10502
	internal static string[][] ᜆ;
}
