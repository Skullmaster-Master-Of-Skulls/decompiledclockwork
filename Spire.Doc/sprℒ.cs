using System;
using System.Collections;
using System.IO;
using System.Text;
using Spire.CompoundFile.Doc;

// Token: 0x02000256 RID: 598
internal class sprℒ
{
	// Token: 0x06001DF8 RID: 7672 RVA: 0x001D9B90 File Offset: 0x001D8B90
	internal static MemoryStream ᜀ(string A_0, byte[] A_1)
	{
		int num = 13;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		sprℛ sprℛ = new sprℛ(sprℒ.ᜀ(A_0));
		BinaryWriter binaryWriter = new BinaryWriter(new MemoryStream(A_1.Length + 4));
		binaryWriter.Write(A_1.Length);
		binaryWriter.Write(A_1);
		sprℛ.ᜃ().Add(ClipboardData.b("牲㩴᭶ᱸ䩺䵼ㅾ\ue080\uf782\uec84\uf186\uec88", num), binaryWriter.BaseStream);
		MemoryStream memoryStream = new MemoryStream();
		sprℛ.ᜂ(memoryStream);
		return memoryStream;
	}

	// Token: 0x06001DF9 RID: 7673 RVA: 0x001D9C30 File Offset: 0x001D8C30
	internal static string ᜀ(BinaryReader A_0)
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
		return sprℒ.ᜀ(A_0, A_0.ReadInt32());
	}

	// Token: 0x06001DFA RID: 7674 RVA: 0x001D9C78 File Offset: 0x001D8C78
	internal static string ᜀ(BinaryReader A_0, int A_1)
	{
		string text;
		for (;;)
		{
			text = "";
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0026;
					default:
						goto IL_007A;
					}
					break;
				case 1:
					if (A_1 > 0)
					{
						goto IL_0026;
					}
					return text;
				case 2:
				{
					byte[] array = A_0.ReadBytes(A_1 - 1);
					A_0.ReadByte();
					text = Encoding.GetEncoding(1251).GetString(array);
					num = 0;
					continue;
				}
				}
				break;
				IL_0026:
				num = 2;
			}
		}
		IL_007A:
		if (true)
		{
		}
		if (false)
		{
		}
		return text;
	}

	// Token: 0x06001DFB RID: 7675 RVA: 0x001D9D10 File Offset: 0x001D8D10
	internal static void ᜁ(BinaryWriter A_0, string A_1)
	{
		for (;;)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 3;
					continue;
				case 2:
					goto IL_0035;
				case 3:
					goto IL_0044;
				}
				if (A_1 != null)
				{
					num = 0;
				}
				else
				{
					num = 2;
				}
			}
			IL_0044:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_005A;
			}
		}
		IL_0035:
		string text = "";
		goto IL_0075;
		IL_005A:
		if (true)
		{
		}
		if (false)
		{
		}
		text = A_1;
		IL_0075:
		A_1 = text;
		A_0.Write(A_1.Length + 1);
		A_0.Write(Encoding.GetEncoding(1251).GetBytes(A_1));
		A_0.Write(0);
	}

	// Token: 0x06001DFC RID: 7676 RVA: 0x001D9DC0 File Offset: 0x001D8DC0
	internal static void ᜀ(BinaryWriter A_0, string A_1)
	{
		while (!spr\u1CC6.ᜋ(A_1))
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
			A_0.Write(0);
			return;
		}
		sprℒ.ᜁ(A_0, A_1);
	}

	// Token: 0x06001DFD RID: 7677 RVA: 0x001D9E14 File Offset: 0x001D8E14
	internal static void ᜀ(spr\u1B02 A_0, spr\u23AC A_1)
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
		MemoryStream memoryStream = new MemoryStream();
		A_1.ᜀ(new BinaryWriter(memoryStream));
		A_0[A_1.ᜀ()] = memoryStream;
	}

	// Token: 0x06001DFE RID: 7678 RVA: 0x001D9E70 File Offset: 0x001D8E70
	internal static Guid ᜀ(string A_0)
	{
		object obj;
		for (;;)
		{
			obj = sprℒ.ᜈ[A_0];
			if (obj == null)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_003F;
			}
		}
		if (true)
		{
		}
		return Guid.Empty;
		IL_003F:
		if (false)
		{
		}
		return new Guid((string)obj);
	}

	// Token: 0x06001DFF RID: 7679 RVA: 0x001D9ED0 File Offset: 0x001D8ED0
	static sprℒ()
	{
		int num = 11;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		sprℒ.ᜈ = new Hashtable();
		sprℒ.ᜈ.Add(ClipboardData.b("㱰\u2072ㅴնᡸ౺", num), ClipboardData.b("\u0a70䍲䕴䝶䩸䭺䵼佾뚀꺂떄랆릈뮊ꂌ뾎ꆐꎒꖔ몖\uda98ꮚ궜꾞負鎢閤鞦馨鮪鶬龮膰莲薴莶辸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("ⅰㅲݴɶ\u0a78፺", num), ClipboardData.b("\u0a70䍲䕴䝶䩸䭺䵼佾\ue080꺂떄랆릈뮊ꂌ뾎ꆐꎒꖔ몖\uda98ꮚ궜꾞負鎢閤鞦馨鮪鶬龮膰莲薴莶辸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("㑰ɲtᙶ൸ቺቼᅾ", num), ClipboardData.b("\u0a70䍲䕴䝶䩸䭺䵼佾쎀꺂떄랆릈뮊ꂌ뾎ꆐꎒꖔ몖\uda98ꮚ궜꾞負鎢閤鞦馨鮪鶬龮膰莲薴莶辸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("ⅰቲᙴᱶᡸᱺ\u187c", num), ClipboardData.b("\u0a70䍲䕴䝶䩸䭺䵼佾슀꺂떄랆릈뮊ꂌ뾎ꆐꎒꖔ몖\uda98ꮚ궜꾞負鎢閤鞦馨鮪鶬龮膰莲薴莶辸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("≰ᱲt\u1976ᵸ⥺\u187c᱾", num), ClipboardData.b("\u0a70䍲䕴䝶䩸䭺䵼佾얀꺂떄랆릈뮊ꂌ뾎ꆐꎒꖔ몖\uda98ꮚ궜꾞負鎢閤鞦馨鮪鶬龮膰莲薴莶辸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("㱰⍲ᥴᙶxṺ\u0f7c", num), ClipboardData.b("\u0a70䍲䕴䝶䩸䭺䵼佾쒀꺂떄랆릈뮊ꂌ뾎ꆐꎒꖔ몖\uda98ꮚ궜꾞負鎢閤鞦馨鮪鶬龮膰莲薴莶辸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("♰⍲㉴նᡸ\u0b7aᕼᙾ\ue280놂뒄", num), ClipboardData.b("\u0a70䍲䕴䝶䵸\u187a䕼᭾릀꺂떄랆릈뮊ꂌ뾎ꆐꎒꖔ몖滛ꮚ궜꾞負鎢閤鞦馨鮪鶬龮膰莲薴莶辸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("ⅰᱲɴቶ\u0b78⭺ቼᙾ\uef80\uf782ꮄ풆\ue188\ue48a戴ꆎꂐꆒ", num), ClipboardData.b("\u0a70ひ㍴䍶㽸乺䡼㥾떀꺂분솆놈벊ꂌ뮎햐Ꞓꊔ몖ꆘꮚ\udf9c\udd9e負隢鶤鞦醨骪鮬鮮\uf3b0\uf1b2蚴\uf1b6膸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("ⅰᱲɴቶ\u0b78⭺ቼᙾ\uef80\uf782ꮄ풆\ue188\ue48a戴ꆎꚐ", num), ClipboardData.b("\u0a70㙲㑴䁶㭸㩺㡼䡾놀꺂쎄얆몈즊ꂌ뺎ꂐ킒톔몖\ud898ꊚ궜겞負鎢閤\ue6a6\ue8a8鮪鶬骮肰莲\uf0b4\uf6b6誸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("ⅰᱲɴቶ\u0b78⭺ቼᙾ\uef80\uf782ꮄ풆\ue188\ue48a戴ꆎꦐ", num), ClipboardData.b("\u0a70䕲䅴佶䡸䍺㥼乾놀꺂놄솆낈즊ꂌ뺎ꂐ킒펔몖ꆘ궚\ud89c\ude9e負鎢閤\ue6a6\ue8a8鮪鶬\uedae袰膲貴\uf2b6膸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("ⅰᱲɴቶ\u0b78⭺ቼᙾ\uef80\uf782ꮄ풆\ue188\ue48a戴슎\uf090\uf092\ue794\uf896\udc98\uf59aﲜﶞ춠욢솤覦風馪", num), ClipboardData.b("\u0a70㝲㙴䝶䭸䭺乼乾뚀꺂삄놆첈릊ꂌ뮎킐ꖒꞔ몖\udb98ꊚ\udb9c\ude9e負\ue1a2隤\ue2a6\uefa8\ueeaa鲬馮螰膲莴\uf1b6趸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("ⅰᱲɴቶ\u0b78⭺ቼᙾ\uef80\uf782ꮄ풆\ue588\ue28a\ue98c\uea8e뾐ꊒꞔ", num), ClipboardData.b("\u0a70䍲䅴佶㱸㥺䥼䱾쒀꺂랄랆번늊ꂌ뮎ꎐꆒ펔몖ꂘ꺚\ud89c꾞負隢邤邦\ueda8\ueaaa钬馮膰育趴\uf6b6ﾸ욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("ⅰᱲɴቶ\u0b78⭺ቼᙾ\uef80\uf782ꮄ풆\ue588\ue28a\ue98c\uea8e뾐꒒", num), ClipboardData.b("\u0a70㙲㑴䁶㭸㩺㡼䡾낀꺂쎄얆몈즊ꂌ뺎ꂐ킒톔몖\ud898ꊚ궜겞負鎢閤\ue6a6\ue8a8鮪鶬骮肰莲\uf0b4\uf6b6誸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("ⅰᱲɴቶ\u0b78⭺ቼᙾ\uef80\uf782ꮄ풆\ue588\ue28a\ue98c\uea8e뾐ꮒ", num), ClipboardData.b("\u0a70䕲䅴佶䡸䍺㥼乾낀꺂놄솆낈즊ꂌ뺎ꂐ킒펔몖ꆘ궚\ud89c\ude9e負鎢閤\ue6a6\ue8a8鮪鶬\uedae袰膲貴\uf2b6膸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("ⅰᱲɴቶ\u0b78⭺ቼᙾ\uef80\uf782ꮄ풆\ue588\ue28a\ue98c\uea8e\udc90\uf292\uf694\ue596\uf698\ude9a\uf39cﺞ쎠쾢삤쎦螨骪龬", num), ClipboardData.b("\u0a70䁲㙴䙶䅸㹺㱼㩾떀꺂임쒆뮈뺊ꂌ뮎ꂐꂒꆔ몖\udb98겚\ud99c\ud99e負銢\ue0a4\ue4a6\ue8a8骪麬鲮蚰\uf7b2\uf1b4\uf3b6視욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("ⅰᱲɴቶ\u0b78⭺ቼᙾ\uef80\uf782ꮄ풆\ue588\ue28a\ue98c\uea8e슐ﮒ杖\ue096래ꪚ꾜", num), ClipboardData.b("\u0a70ひ㍴䍶㽸乺䡼㥾떀꺂분솆놈벊ꂌ뮎햐Ꞓꊔ몖ꆘꮚ\udf9c\udd9e負隢鶤鞦醨骪鮬鮮\uf3b0\uf1b2蚴\uf1b6膸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("ⅰᱲɴቶ\u0b78⭺ቼᙾ\uef80\uf782ꮄ풆\ue588\ue28a\ue98c\uea8e슐ﮒ杖\ue096래ꎚ", num), ClipboardData.b("\u0a70䕲䅴佶䡸䍺㥼乾놀꺂놄솆낈즊ꂌ뺎ꂐ킒펔몖ꆘ궚\ud89c\ude9e負鎢閤\ue6a6\ue8a8鮪鶬\uedae袰膲貴\uf2b6膸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("ⅰᱲɴቶ\u0b78⭺ቼᙾ\uef80\uf782ꮄ풆\ue588\ue28a\ue98c\uea8e슐ﮒ杖\ue096풘漢ﺜ\ued9e캠\ue6a2쮤욦쮨잪좬쮮龰芲螴", num), ClipboardData.b("\u0a70㝲㙴䝶䭸䭺乼乾뚀꺂삄놆첈릊ꂌ뮎킐ꖒꞔ몖\udb98ꊚ\udb9c\ude9e負\ue1a2隤\ue2a6\uefa8\ueeaa鲬馮螰膲莴\uf1b6趸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("ⅰᱲɴቶ\u0b78⭺ቼᙾ\uef80\uf782ꮄ펆\uec88\ue68aﶌ\ue38e\uf090\ue792\uf094릖ꢘꦚ", num), ClipboardData.b("\u0a70䑲䁴㍶䥸䩺䵼䡾놀꺂뒄떆몈뾊ꂌ뮎ꖐ횒겔몖ꆘꦚ\udb9cꦞ負\ue7a2\ue7a4銦\ueba8颪钬\ueeae薰蒲\uf6b4蚶誸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("ⅰᱲɴቶ\u0b78⭺ቼᙾ\uef80\uf782ꮄ펆\uec88\ue68aﶌ\ue38e\uf090\ue792\uf094릖ꆘ", num), ClipboardData.b("\u0a70䕲䅴佶䡸䍺㥼乾낀꺂놄솆낈즊ꂌ뺎ꂐ킒펔몖ꆘ궚\ud89c\ude9e負鎢閤\ue6a6\ue8a8鮪鶬\uedae袰膲貴\uf2b6膸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("ⅰᱲɴቶ\u0b78⭺ቼᙾ\uef80\uf782ꮄ펆\uec88\ue68aﶌ\ue38e\uf090\ue792\uf094\uda96\uf898\uf89a\uef9c\uf09e\ue4a0춢쒤얦얨캪즬膮肰膲", num), ClipboardData.b("\u0a70㉲㑴䙶䵸㵺䑼㱾뢀꺂뎄떆쮈뺊ꂌ뮎Ꞑꂒꊔ몖ꆘ\uda9a\ude9cꮞ負鮢\ue3a4閦鲨\ue9aa\uebac鶮袰\uf7b2肴\uf6b6躸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("ⅰᱲɴቶ\u0b78⭺ቼᙾ\uef80\uf782ꮄ킆\ue088\uf18a\uec8cﶎ\uf590붒궔", num), ClipboardData.b("\u0a70䕲䅴佶䡸䍺㥼乾놀꺂놄솆낈즊ꂌ뺎ꂐ킒펔몖ꆘ궚\ud89c\ude9e負鎢閤\ue6a6\ue8a8鮪鶬\uedae袰膲貴\uf2b6膸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("♰ᱲݴ፶坸㽺ቼ᱾\uf480\uee82\ue084\ue986ﶈꖊ벌붎", num), ClipboardData.b("\u0a70㕲䅴䁶䱸佺㹼䙾쎀꺂뎄뎆쾈뺊ꂌ뮎펐Ꞓꖔ몖ꆘ\uda9a\udb9cꮞ負関銤麦麨颪龬\ueeae\uf2b0莲莴螶躸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("♰ᱲݴ፶坸㽺ቼ᱾\uf480\uee82\ue084\ue986ﶈꖊ뮌", num), ClipboardData.b("\u0a70䍲䕴䝶䭸䭺䑼佾놀꺂떄랆릈뮊ꂌ뾎ꆐꎒꖔ몖\uda98ꮚ궜꾞負鎢閤鞦馨鮪鶬龮膰莲薴莶辸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("♰ᱲݴ፶坸㽺ቼ᱾\uf480\uee82\ue084\ue986ﶈꖊ떌", num), ClipboardData.b("\u0a70䍲䕴䝶䭸䭺䑼佾란꺂떄랆릈뮊ꂌ뾎ꆐꎒꖔ몖\uda98ꮚ궜꾞負鎢閤鞦馨鮪鶬龮膰莲薴莶辸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("♰ᱲݴ፶坸㽺ቼ᱾\uf480\uee82\ue084\ue986ﶈ욊\uec8c\uec8e\ue390ﲒ킔練\uf898連\uf19c爵얠趢钤閦", num), ClipboardData.b("\u0a70䉲䵴㙶䥸䵺㽼䥾쎀꺂랄솆몈춊ꂌ뮎풐ꆒ힔몖\ud898궚겜꺞負隢鞤\ue5a6\ueca8鶪麬麮\uf3b0膲\uf1b4薶许욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("♰ᱲݴ፶坸㑺ർ\u1a7e\uef80잂\uea84\ue486ﲈ\ue68a\ue88c\ue18e\ue590잒\uf094\uef96\ued98떚겜궞", num), ClipboardData.b("\u0a70䉲㝴䕶佸䩺㽼䵾뎀꺂쒄쒆뾈쪊ꂌ뮎풐ꖒ궔몖\ud898ꎚꪜ꾞負\ue2a2\ue7a4銦馨鎪鶬\ueaae覰薲趴肶\ufbb8욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("♰ᱲݴ፶坸⭺ᑼ᱾\uf580\uf682\uf784\ue286ꞈ붊", num), ClipboardData.b("\u0a70䍲䕴䝶䭸䭺䑼佾낀꺂떄랆릈뮊ꂌ뾎ꆐꎒꖔ몖\uda98ꮚ궜꾞負鎢閤鞦馨鮪鶬龮膰莲薴莶辸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("♰ᱲݴ፶坸⭺ᑼ᱾\uf580\uf682\uf784\ue286ꞈ뎊", num), ClipboardData.b("\u0a70䍲䕴䝶䭸䭺䑼佾뚀꺂떄랆릈뮊ꂌ뾎ꆐꎒꖔ몖\uda98ꮚ궜꾞負鎢閤鞦馨鮪鶬龮膰莲薴莶辸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("♰ᱲݴ፶坸⥺⥼㥾꾀뮂", num), ClipboardData.b("\u0a70䍲䕴䝶䭸䭺䑼佾란꺂떄랆릈뮊ꂌ뾎ꆐꎒꖔ몖\uda98ꮚ궜꾞負鎢閤鞦馨鮪鶬龮膰莲薴莶辸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("♰ᱲݴ፶坸⽺\u187cቾ\uf180\uef82\ue484\uf386\uec88ꖊ벌붎", num), ClipboardData.b("\u0a70䩲䑴䕶㡸㥺㹼䩾뎀꺂뚄놆첈릊ꂌ뮎Ꚑꊒꆔ몖ꆘ\ude9aꮜ궞負\ue2a2鶤\ue5a6麨颪\ueeac\ueeae蒰\uf6b2蚴躶覸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("♰ᱲݴ፶坸⽺\u187cቾ\uf180\uef82\ue484\uf386\uec88ꖊ떌", num), ClipboardData.b("\u0a70䍲䕴䝶䭸䭺䑼佾란꺂떄랆릈뮊ꂌ뾎ꆐꎒꖔ몖\uda98ꮚ궜꾞負鎢閤鞦馨鮪鶬龮膰莲薴莶辸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("♰ᱲݴ፶坸⽺\u187cቾ\uf180\uef82\ue484\uf386\uec88욊\uec8c\uec8e\ue390ﲒ킔練\uf898連\uf19c爵얠趢钤閦", num), ClipboardData.b("\u0a70䭲㑴䅶䭸佺乼䝾릀꺂쒄욆뮈벊ꂌ뮎ꊐ횒ꖔ몖ꆘꊚ\udb9cꞞ負醢\ue4a4隦鮨\ue9aa\uebac\ue9ae蚰\uf1b2\uf6b4\uf4b6ﶸ욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("㑰୲ᙴቶᕸ啺㱼\u0f7e\uf180\uef82\uec84\ue486\ue888ﾊ\ue48c\ue08eﾐ붒꒔ꖖ", num), ClipboardData.b("\u0a70䍲䕴䝶䭸佺䡼佾놀꺂떄랆릈뮊ꂌ뾎ꆐꎒꖔ몖\uda98ꮚ궜꾞負鎢閤鞦馨鮪鶬龮膰莲薴莶辸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("㑰୲ᙴቶᕸ啺㹼\u177e\ue080\uf182\uf184ꦆ번", num), ClipboardData.b("\u0a70䍲䕴䝶䭸䭺䕼乾낀꺂떄랆릈뮊ꂌ뾎ꆐꎒꖔ몖\uda98ꮚ궜꾞負鎢閤鞦馨鮪鶬龮膰莲薴莶辸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("㑰୲ᙴቶᕸ啺㹼\u177e\ue080\uf182\uf184ꦆ놈", num), ClipboardData.b("\u0a70䍲䕴䝶䭸䭺䕼䵾낀꺂떄랆릈뮊ꂌ뾎ꆐꎒꖔ몖\uda98ꮚ궜꾞負鎢閤鞦馨鮪鶬龮膰莲薴莶辸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("㑰୲ᙴቶᕸ啺㹼Ȿ힀", num), ClipboardData.b("\u0a70䍲䕴䝶䭸䭺䕼䱾뎀꺂떄랆릈뮊ꂌ뾎ꆐꎒꖔ몖\uda98ꮚ궜꾞負鎢閤鞦馨鮪鶬龮膰莲薴莶辸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("㑰୲ᙴቶᕸ啺㉼\u0f7e\ue480\ued82솄\ue886\uea88ﺊ\ue08c\uea8eﾐ\ue792요\ue796\ueb98ﺚﲜﮞ튠쮢삤슦\udda8薪鲬鶮", num), ClipboardData.b("\u0a70㙲㑴㕶㩸㹺㹼㭾쎀꺂욄쒆뢈좊ꂌ뮎킐ꖒ펔몖\udb98꾚\ud89c겞負钢\ue3a4龦醨鎪\uecac骮\uf0b0\uf7b2\uf3b4\uf4b6膸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("㑰୲ᙴቶᕸ啺\u2e7c\u177e\ue480\ue682\uf184ꦆ뢈릊", num), ClipboardData.b("\u0a70䍲䕴䝶䭸䭺䕼䱾놀꺂떄랆릈뮊ꂌ뾎ꆐꎒꖔ몖\uda98ꮚ궜꾞負鎢閤鞦馨鮪鶬龮膰莲薴莶辸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("㑰୲ᙴቶᕸ啺\u2e7c\u177e\ue480\ue682\uf184ꦆ번", num), ClipboardData.b("\u0a70䍲䕴䝶䭸䭺䕼乾놀꺂떄랆릈뮊ꂌ뾎ꆐꎒꖔ몖\uda98ꮚ궜꾞負鎢閤鞦馨鮪鶬龮膰莲薴莶辸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("㑰୲ᙴቶᕸ啺\u2e7c\u177e\ue480\ue682\uf184ꦆ놈", num), ClipboardData.b("\u0a70䍲䕴䝶䭸䭺䕼䵾놀꺂떄랆릈뮊ꂌ뾎ꆐꎒꖔ몖\uda98ꮚ궜꾞負鎢閤鞦馨鮪鶬龮膰莲薴莶辸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("㑰୲ᙴቶᕸ啺\u2e7c\u177e\ue480\ue682\uf184얆\ue088\ue58a\uec8cﶎ\ue890\ude92\uf494\uf496\ueb98\uf49a\ud89c\uf19e삠솢즤슦춨薪鲬鶮", num), ClipboardData.b("\u0a70䍲䕴䝶䭸䭺䕼䱾늀꺂떄랆릈뮊ꂌ뾎ꆐꎒꖔ몖\uda98ꮚ궜꾞負鎢閤鞦馨鮪鶬龮膰莲薴莶辸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("㑰୲ᙴቶᕸ啺\u2e7c\u177e\ue480\ue682\uf184쪆\ue888\ue88aﾌ\ue08e풐ﶒ\uf494\uf596\uf598ﺚ列놞邠醢", num), ClipboardData.b("\u0a70䍲䕴䝶䭸䭺䕼䱾뎀꺂떄랆릈뮊ꂌ뾎ꆐꎒꖔ몖\uda98ꮚ궜꾞負鎢閤鞦馨鮪鶬龮膰莲薴莶辸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("㑰୲ᙴቶᕸ啺⥼\u1a7e\uec80\uf382\ue984\ue686ﶈ\uee8aꎌ랎", num), ClipboardData.b("\u0a70䍲䕴䝶䭸䭺䕼䵾놀꺂떄랆릈뮊ꂌ뾎ꆐꎒꖔ몖\uda98ꮚ궜꾞負鎢閤鞦馨鮪鶬龮膰莲薴莶辸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("㑰୲ᙴቶᕸ啺⥼\u1a7e\uec80\uf382\ue984\ue686ﶈ\uee8a삌\uee8e\uf290\ue192杖튖\uf798漢ﾜ\uf39e쒠잢", num), ClipboardData.b("\u0a70䍲䕴䝶䭸䭺䕼䱾뎀꺂떄랆릈뮊ꂌ뾎ꆐꎒꖔ몖\uda98ꮚ궜꾞負鎢閤鞦馨鮪鶬龮膰莲薴莶辸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("ⅰቲᱴ\u1976൸啺\u2d7cᙾ\ue280\uf782\uf084\uf586\uec88", num), ClipboardData.b("\u0a70㝲䙴㉶䩸佺㽼䵾낀꺂버쎆뺈뺊ꂌ뺎ꆐꊒ풔몖ꆘ\ud89a꺜\udb9e負鎢閤\ue6a6\ue8a8鮪鶬麮\uf0b0芲莴芶许욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("ⅰᱲɴቶ\u0b78⭺ቼᙾ\uef80\uf782ꮄ좆麗\uee8a\ue38c쮎ﺐ\uf092\ue094殺ﲘ\uf59a\ue99c쾞펠욢횤슦잨\udfaa첬\udbae\ud8b0\udcb2\udbb4馶袸覺", num), ClipboardData.b("\u0a70\u1072䝴佶䭸佺䱼䡾\ue380꺂랄놆뾈릊ꂌ뮎ꖐ\uf192궔몖ꆘ漢꒜ꮞ負邢잤솦쾨鶪鲬첮蒰莲貴螶覸욺", num));
		sprℒ.ᜈ.Add(ClipboardData.b("ṰͲ\u1074\u1976ᵸᑺṼ\u0a7e\uec80\ue682\ueb84\uf386ꞈ쾊ﾌ\uee8e\ue690힒杖\uf496\uec98\uf69a\uf89c\uf19e햠趢钤", num), ClipboardData.b("\u0a70䝲䅴佶㭸㥺䩼䡾낀꺂욄솆첈릊ꂌ뮎Ꚑ킒ꆔ몖\udb98\ud89a\ud99c\ud99e負銢\ue3a4\ue5a6\uefa8颪骬鞮\uf4b0膲薴薶視욺", num));
	}

	// Token: 0x06001E00 RID: 7680 RVA: 0x001DA640 File Offset: 0x001D9640
	internal static void ᜀ(Stream A_0, Stream A_1)
	{
		int num = 9;
		while (A_0 != null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (false)
				{
				}
				A_0.Position = 0L;
				sprῑ sprῑ = new sprῑ(A_0);
				spr\u21B5 spr_u21B = sprῑ.ᜀ(null, ClipboardData.b("ݮհݲմ䵶噸呺\u0e7c᱾\ue980\ue682\ue884\ue686愈ꖊ\ue28cﾎ\uf490ﶒ\ued94殺\uf598ﶚ\uf29c\ued9e철슢톤풦螨쒪\udfac좮麰\udcb2펴톶킸\ud8ba\ud8bc\ufbbe껀ꃂ냄\uaac6곈ꗊ만\ue0ce\ue3d0\ue3d2\ue5d4\ue1d6\uf6d8\ua9da룜돞胠韢賤裦蟨飪藬蛮臰胲\udaf4飶鿸鷺铼鳾搀䜂樄搆簈昊栌愎攐", num));
				StreamReader streamReader = new StreamReader(spr_u21B.ᜅ());
				string text = streamReader.ReadToEnd();
				text = text.Replace(ClipboardData.b("\u196eᡰrᱴᕶၸ\u177aᑼ\u0b7e\uf880뺂Ꞅ\uef86\ue088\uef8a\ue98c\uea8eﾐ높", num), "");
				spr_u21B.ᜀ(new MemoryStream());
				StreamWriter streamWriter = new StreamWriter(spr_u21B.ᜅ(), streamReader.CurrentEncoding);
				streamWriter.Write(text);
				streamWriter.Flush();
				sprῑ.ᜀ(A_1);
				return;
			}
			}
		}
		if (true)
		{
		}
	}

	// Token: 0x06001E01 RID: 7681 RVA: 0x001DA710 File Offset: 0x001D9710
	internal static void ᜀ(Stream A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 6;
			BinaryReader binaryReader;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00B5;
				case 1:
				{
					if (A_0.Position >= A_0.Length)
					{
						num = 7;
						continue;
					}
					int num2 = (int)binaryReader.ReadInt16();
					int num3 = (int)binaryReader.ReadInt16();
					num = 3;
					continue;
				}
				case 2:
					goto IL_00B2;
				case 3:
				{
					int num2;
					if (num2 == 61)
					{
						num = 2;
						continue;
					}
					int num3;
					A_0.Position += (long)num3;
					num = 5;
					continue;
				}
				case 4:
					goto IL_004F;
				case 5:
					goto IL_00B5;
				case 7:
					goto IL_00DB;
				}
				if (A_0 == null)
				{
					num = 4;
					continue;
				}
				A_0.Position = 0L;
				binaryReader = new BinaryReader(A_0);
				num = 0;
				continue;
				IL_00B5:
				num = 1;
			}
			IL_004F:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
				if (false)
				{
				}
				return;
			}
			IL_00B2:
			binaryReader.ReadInt16();
			binaryReader.ReadInt16();
			binaryReader.ReadInt16();
			binaryReader.ReadInt16();
			int num4 = (int)binaryReader.ReadByte();
			num4 = sprṝ.ᜀ(num4, 1, false);
			A_0.Position -= 1L;
			A_0.WriteByte((byte)num4);
			return;
			IL_00DB:
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x04001F8C RID: 8076
	internal const string ᜀ = "\u0001Ole10Native";

	// Token: 0x04001F8D RID: 8077
	internal const string ᜁ = "\u0003OCXNAME";

	// Token: 0x04001F8E RID: 8078
	internal const string ᜂ = "\u0003ObjInfo";

	// Token: 0x04001F8F RID: 8079
	internal const string ᜃ = "\u0003PRINT";

	// Token: 0x04001F90 RID: 8080
	internal const string ᜄ = "\u0003OCXDATA";

	// Token: 0x04001F91 RID: 8081
	internal const string ᜅ = "\u0001CompObj";

	// Token: 0x04001F92 RID: 8082
	internal const string ᜆ = "\u0003LinkInfo";

	// Token: 0x04001F93 RID: 8083
	internal const int ᜇ = 1281;

	// Token: 0x04001F94 RID: 8084
	private static readonly Hashtable ᜈ;
}
