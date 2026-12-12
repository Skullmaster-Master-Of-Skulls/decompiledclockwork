using System;
using System.IO;
using System.Xml;
using Spire.Pdf;
using Spire.Pdf.Actions;
using Spire.Pdf.Attachments;
using Spire.Pdf.Fields;
using Spire.Pdf.Widget;
using Spire.Pdf.Xmp;

// Token: 0x02000B5A RID: 2906
internal class spr\u21D8 : spr\u1C3E
{
	// Token: 0x06005B54 RID: 23380 RVA: 0x00490A14 File Offset: 0x0048FA14
	internal spr\u21D8()
	{
		int num = 18;
		this.ᜈ = new spr\u1C3E();
		base..ctor();
		base.ᜀ(PdfNamedAction.b("쒏\ueb91\ue493\uf395", num), new spr\u2017(PdfNamedAction.b("펏\uf391\ue093\uf795\uf497\uf599ﮛ", num)));
	}

	// Token: 0x06005B55 RID: 23381 RVA: 0x00490A64 File Offset: 0x0048FA64
	internal spr\u21D8(spr\u2586 A_0, spr\u1C3E A_1)
	{
		int num = 7;
		this.ᜈ = new spr\u1C3E();
		base..ctor(A_1);
		this.ᜇ = A_0;
		spr\u1C3E spr_u1C3E = spr\u202B.ᜂ(base.ᜈ(PdfNamedAction.b("쮄\ue686\ue488\uee8aﺌ", num))) as spr\u1C3E;
		if (spr_u1C3E != null)
		{
			this.ᜃ = new sprᝏ(spr_u1C3E);
		}
		else
		{
			this.ᜉ = true;
		}
		this.ᜀ();
		base.ᜀ(this);
	}

	// Token: 0x06005B56 RID: 23382 RVA: 0x00490ADC File Offset: 0x0048FADC
	public PdfViewerPreferences ᜈ()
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
		return this.ᜂ;
	}

	// Token: 0x06005B57 RID: 23383 RVA: 0x00490B20 File Offset: 0x0048FB20
	public void ᜀ(PdfViewerPreferences A_0)
	{
		int num = 11;
		int num2 = 0;
		spr\u1736 spr_u;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				IL_0011:
				break;
			case 1:
				if (this.ᜈ != null)
				{
					num2 = 5;
					continue;
				}
				goto IL_0056;
			case 2:
				this.ᜂ = A_0;
				num2 = 3;
				continue;
			case 3:
				if (base.ᜈ(PdfNamedAction.b("\udf88\ue28a\ue88c\uf88e\uf490\ue192얔\ue596ﲘﶚ\uf89c\ued9e쒠춢욤슦\udaa8", num)) != null)
				{
					num2 = 7;
					continue;
				}
				goto IL_0122;
			case 4:
				goto IL_0196;
			case 5:
				goto IL_00E8;
			case 6:
				this.ᜈ = base.ᜈ(PdfNamedAction.b("\udf88\ue28a\ue88c\uf88e\uf490\ue192얔\ue596ﲘﶚ\uf89c\ued9e쒠춢욤슦\udaa8", num)) as spr\u1C3E;
				spr_u = base.ᜈ(PdfNamedAction.b("\udf88\ue28a\ue88c\uf88e\uf490\ue192얔\ue596ﲘﶚ\uf89c\ued9e쒠춢욤슦\udaa8", num)) as spr\u1736;
				base.ᜀ(PdfNamedAction.b("\udf88\ue28a\ue88c\uf88e\uf490\ue192얔\ue596ﲘﶚ\uf89c\ued9e쒠춢욤슦\udaa8", num), new spr\u1736(A_0));
				if (true)
				{
				}
				num2 = 1;
				continue;
			case 7:
				num2 = 8;
				continue;
			case 8:
				if (this.ᜊ() != null)
				{
					num2 = 6;
					continue;
				}
				goto IL_0122;
			}
			if (this.ᜂ != A_0)
			{
				num2 = 2;
				continue;
			}
			IL_0196:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0011;
			default:
				goto IL_01AC;
			}
			IL_0122:
			base.ᜀ(PdfNamedAction.b("\udf88\ue28a\ue88c\uf88e\uf490\ue192얔\ue596ﲘﶚ\uf89c\ued9e쒠춢욤슦\udaa8", num), new spr\u1736(A_0));
			num2 = 4;
		}
		IL_0056:
		base.ᜁ(PdfNamedAction.b("\udf88\ue28a\ue88c\uf88e\uf490\ue192얔\ue596ﲘﶚ\uf89c\ued9e쒠춢욤슦\udaa8", num), spr_u);
		return;
		IL_00E8:
		base.ᜁ(PdfNamedAction.b("\udf88\ue28a\ue88c\uf88e\uf490\ue192얔\ue596ﲘﶚ\uf89c\ued9e쒠춢욤슦\udaa8", num), new spr\u1C3E(this.ᜈ));
		return;
		IL_01AC:
		if (false)
		{
		}
	}

	// Token: 0x06005B58 RID: 23384 RVA: 0x00490CE0 File Offset: 0x0048FCE0
	internal spr\u2586 ᜊ()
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
		return this.ᜇ;
	}

	// Token: 0x06005B59 RID: 23385 RVA: 0x00490D24 File Offset: 0x0048FD24
	public PdfForm ᜄ()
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
		return this.ᜅ;
	}

	// Token: 0x06005B5A RID: 23386 RVA: 0x00490D68 File Offset: 0x0048FD68
	public void ᜀ(PdfForm A_0)
	{
		int num = 0;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return;
			case 1:
				goto IL_005C;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005C;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			}
			if (this.ᜅ != A_0)
			{
				num2 = 1;
				continue;
			}
			break;
			IL_005C:
			if (true)
			{
			}
			this.ᜅ = A_0;
			base.ᜀ(PdfNamedAction.b("㽽\ue37f\uf081\ueb83삅\ue787\uf889\ue18b", num), new spr\u1736(this.ᜅ));
			num2 = 0;
		}
	}

	// Token: 0x06005B5B RID: 23387 RVA: 0x00490E0C File Offset: 0x0048FE0C
	public sprᝏ ᜁ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_005A;
			case 1:
				goto IL_006A;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005A;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					break;
				}
				break;
			}
			if (!this.ᜉ)
			{
				num = 0;
				continue;
			}
			break;
			IL_005A:
			this.ᜇ();
			num = 1;
		}
		IL_006A:
		return this.ᜃ;
	}

	// Token: 0x06005B5C RID: 23388 RVA: 0x00490E8C File Offset: 0x0048FE8C
	internal spr\u1C3E ᜅ()
	{
		int num = 5;
		spr\u1C3E spr_u1C3E;
		for (;;)
		{
			IL_001D:
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_006B:
				num2 = 0;
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				spr_u1C3E = null;
				num2 = 2;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					spr_u1C3E = spr\u202B.ᜂ(base.ᜈ(PdfNamedAction.b("잂\ue084\uf486ﶈ\uf88a", num))) as spr\u1C3E;
					num2 = 1;
					continue;
				case 1:
					return spr_u1C3E;
				case 2:
					goto IL_004B;
				}
				goto IL_001D;
			}
			IL_004B:
			if (base.ᜆ(PdfNamedAction.b("잂\ue084\uf486ﶈ\uf88a", num)))
			{
				goto IL_006B;
			}
			break;
		}
		return spr_u1C3E;
	}

	// Token: 0x06005B5D RID: 23389 RVA: 0x00490F3C File Offset: 0x0048FF3C
	internal PdfFormWidget ᜂ()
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
		return this.ᜆ;
	}

	// Token: 0x06005B5E RID: 23390 RVA: 0x00490F80 File Offset: 0x0048FF80
	internal void ᜀ(PdfFormWidget A_0)
	{
		int num = 17;
		while (A_0 == null)
		{
			if (true)
			{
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
				throw new ArgumentNullException(PdfNamedAction.b("쎎ﺐ\uf292\uf194\uf296ﶘ\udd9a\uf29c\ued9e철", num));
			}
		}
		this.ᜆ = A_0;
	}

	// Token: 0x06005B5F RID: 23391 RVA: 0x00490FE4 File Offset: 0x0048FFE4
	internal PdfSectionCollection ᜌ()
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
		return this.ᜀ;
	}

	// Token: 0x06005B60 RID: 23392 RVA: 0x00491028 File Offset: 0x00490028
	internal void ᜀ(PdfSectionCollection A_0)
	{
		int num = 12;
		if (true)
		{
		}
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0064;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0064;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 2:
				return;
			}
			if (this.ᜀ != A_0)
			{
				num2 = 0;
				continue;
			}
			break;
			IL_0064:
			this.ᜀ = A_0;
			base.ᜀ(PdfNamedAction.b("\uda89\ued8b\ue98d\uf58f\ue191", num), new spr\u1736(A_0));
			num2 = 2;
		}
	}

	// Token: 0x06005B61 RID: 23393 RVA: 0x004910C8 File Offset: 0x004900C8
	internal PdfAttachmentCollection ᜆ()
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
		return this.ᜁ;
	}

	// Token: 0x06005B62 RID: 23394 RVA: 0x0049110C File Offset: 0x0049010C
	internal void ᜀ(PdfAttachmentCollection A_0)
	{
		int num = 12;
		while (A_0 != null)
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
				this.ᜁ = A_0;
				return;
			}
		}
		if (true)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("욉\ue38b\uef8d\uf48f\uf791\uf093킕\uf797\ue899\uf19b", num));
	}

	// Token: 0x06005B63 RID: 23395 RVA: 0x00491170 File Offset: 0x00490170
	internal XmpMetadata ᜉ()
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
		return this.ᜄ;
	}

	// Token: 0x06005B64 RID: 23396 RVA: 0x004911B4 File Offset: 0x004901B4
	internal void ᜀ(XmpMetadata A_0)
	{
		int num = 7;
		while (A_0 != null)
		{
			if (true)
			{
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
				this.ᜄ = A_0;
				return;
			}
		}
		throw new ArgumentNullException(PdfNamedAction.b("좄\ue286ﶈ\uea8a\ue98c\uee8e\ue590\uf292", num));
	}

	// Token: 0x06005B65 RID: 23397 RVA: 0x00491218 File Offset: 0x00490218
	internal void ᜇ()
	{
		int num = 8;
		if (true)
		{
		}
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				this.ᜃ = new sprᝏ();
				spr\u1736 spr_u = new spr\u1736(this.ᜃ);
				base.ᜀ(PdfNamedAction.b("종\ue987\ue789\ue98bﶍ", num), spr_u);
				num2 = 2;
				continue;
			}
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_0093;
				}
				break;
			}
			if (this.ᜃ != null)
			{
				return;
			}
			num2 = 0;
		}
		IL_0093:
		if (false)
		{
		}
	}

	// Token: 0x06005B66 RID: 23398 RVA: 0x004912C0 File Offset: 0x004902C0
	private void ᜀ()
	{
		int num = 19;
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u23E2 spr_u23E = base.ᜈ(PdfNamedAction.b("\udc90\uf692\ue194\uf696ﶘ漢\ue99cﺞ", num));
				sprᩏ sprᩏ = spr\u202B.ᜂ(spr_u23E) as sprᩏ;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (sprᩏ.ᜈ())
						{
							num2 = 2;
							continue;
						}
						goto IL_0093;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00BB;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					case 2:
						if (true)
						{
						}
						sprᩏ.ᜅ();
						num2 = 6;
						continue;
					case 3:
						goto IL_00BB;
					case 4:
						return;
					case 5:
						if (sprᩏ != null)
						{
							num2 = 1;
							continue;
						}
						return;
					case 6:
						goto IL_0093;
					}
					break;
					IL_0093:
					MemoryStream memoryStream = new MemoryStream(sprᩏ.ᜃ());
					XmlDocument xmlDocument = new XmlDocument();
					num2 = 3;
					continue;
					IL_00BB:
					try
					{
						xmlDocument.Load(memoryStream);
						goto IL_00DF;
					}
					catch (XmlException)
					{
						sprᩏ.ᜅ();
						memoryStream = new MemoryStream(sprᩏ.ᜃ());
						try
						{
							xmlDocument.Load(memoryStream);
						}
						catch (XmlException)
						{
							return;
						}
						goto IL_00DF;
					}
					return;
					IL_00DF:
					this.ᜄ = new XmpMetadata(xmlDocument);
					this.ᜄ.ᜌ = true;
					num2 = 4;
				}
			}
			return;
		}
	}

	// Token: 0x06005B67 RID: 23399 RVA: 0x0049143C File Offset: 0x0049043C
	internal void ᜃ()
	{
		int num = 3;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u1C3E spr_u1C3E = new spr\u1C3E();
		spr_u1C3E.ᜀ(PdfNamedAction.b("튀", num), new spr\u2017(PdfNamedAction.b("욀힂횄\ud886\ud988쾊쮌힎", num)));
		spr_u1C3E.ᜀ(PdfNamedAction.b("캀\uf682\uf184\uf786ﲈﾊ캌\ue08eﾐ\uf792ﲔ\ue396\uf098\uf49a\uf39c횞얠욢쮤펦삨춪쒬쪮쎰", num), new sprᡧ(PdfNamedAction.b("슀쒂쒄펆\uda88ꮊ\ud98c\udd8e놐ꎒꖔꚖ", num)));
		spr_u1C3E.ᜀ(PdfNamedAction.b("좀\ued82\ue384\ue886", num), new sprᡧ(string.Empty));
		spr_u1C3E.ᜀ(PdfNamedAction.b("캀\uf682\uf184\uf786ﲈﾊ캌\ue08eﾐ\uf792ﲔ\ue396\uf098\uf49a\uf39c", num), new sprᡧ(PdfNamedAction.b("튀풂쪄힆ꦈ좊쪌캎얐삒떔쎖쮘뮚궜꾞邠躢钤麦邨麪", num)));
		spr_u1C3E.ᜀ(PdfNamedAction.b("햀廒\uf584\ue286", num), new spr\u2017(PdfNamedAction.b("캀\uf682\uf184\uf786ﲈﾊ쒌\ue18e\ue590\uf692ﮔ\ue396", num)));
		spr_u1C3E.ᜀ(PdfNamedAction.b("펀\ue682\ue284\uee86愈ﾊﾌ\uf68e\udf90\uf292\uf894\uf296", num), new sprᡧ(PdfNamedAction.b("\ue980\uf782\uf184\uf786뎈ꒊꊌ\uf88e\ue690\ue492뮔\uf496\uf698\uf79a\uf29c\ued9e辠첢\ud7a4삦", num)));
		spr\u2077 spr_u = new spr\u2077();
		spr_u.ᜀ(0, spr_u1C3E);
		base.ᜀ(PdfNamedAction.b("캀\uf682\uf184\uf786ﲈﾊ쒌\ue18e\ue590\uf692ﮔ\ue396\uea98", num), spr_u);
	}

	// Token: 0x04003F9A RID: 16282
	private new PdfSectionCollection ᜀ;

	// Token: 0x04003F9B RID: 16283
	private new PdfAttachmentCollection ᜁ;

	// Token: 0x04003F9C RID: 16284
	private new PdfViewerPreferences ᜂ;

	// Token: 0x04003F9D RID: 16285
	private sprᝏ ᜃ;

	// Token: 0x04003F9E RID: 16286
	private new XmpMetadata ᜄ;

	// Token: 0x04003F9F RID: 16287
	private new PdfForm ᜅ;

	// Token: 0x04003FA0 RID: 16288
	private new PdfFormWidget ᜆ;

	// Token: 0x04003FA1 RID: 16289
	private new spr\u2586 ᜇ;

	// Token: 0x04003FA2 RID: 16290
	private spr\u1C3E ᜈ;

	// Token: 0x04003FA3 RID: 16291
	private new bool ᜉ;
}
