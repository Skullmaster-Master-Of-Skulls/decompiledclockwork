using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Collections;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Charts;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.PivotTables;
using Spire.Xls.Core.Spreadsheet.XmlSerialization;

// Token: 0x020003AF RID: 943
internal class sprᡟ : IDisposable
{
	// Token: 0x06003919 RID: 14617 RVA: 0x001FCF20 File Offset: 0x001FBF20
	public sprᡟ(sprវ A_0, sprᦨ A_1, string A_2)
	{
		int num = 7;
		this.ᜆ = new MemoryStream();
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(RecordTableEnumerator.b("唼倾ⵀ❂⁄㕆", num));
		}
		if (A_1 == null)
		{
			throw new ArgumentNullException(RecordTableEnumerator.b("似娾ⵀ≂ㅄ⹆♈╊", num));
		}
		this.ᜄ = A_0.ᜀ(A_1, A_2);
		this.ᜅ = A_0;
	}

	// Token: 0x0600391A RID: 14618 RVA: 0x001FCF90 File Offset: 0x001FBF90
	public sprᡟ(sprវ A_0, spr\u2570 A_1)
	{
		int num = 2;
		this.ᜆ = new MemoryStream();
		base..ctor();
		if (A_1 == null)
		{
			throw new ArgumentNullException(RecordTableEnumerator.b("儷丹夻匽", num));
		}
		this.ᜄ = A_1;
		this.ᜅ = A_0;
	}

	// Token: 0x0600391B RID: 14619 RVA: 0x001FCFE0 File Offset: 0x001FBFE0
	public sprវ ᜋ()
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
		return this.ᜅ;
	}

	// Token: 0x0600391C RID: 14620 RVA: 0x001FD024 File Offset: 0x001FC024
	public spr\u2570 ᜉ()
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

	// Token: 0x0600391D RID: 14621 RVA: 0x001FD068 File Offset: 0x001FC068
	public void ᜀ(spr\u2570 A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x0600391E RID: 14622 RVA: 0x001FD0AC File Offset: 0x001FC0AC
	public string ᜌ()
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
		return this.ᜈ;
	}

	// Token: 0x0600391F RID: 14623 RVA: 0x001FD0F0 File Offset: 0x001FC0F0
	public void ᜂ(string A_0)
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
		this.ᜈ = A_0;
	}

	// Token: 0x06003920 RID: 14624 RVA: 0x001FD134 File Offset: 0x001FC134
	public string ᜍ()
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
		return this.ᜉ;
	}

	// Token: 0x06003921 RID: 14625 RVA: 0x001FD178 File Offset: 0x001FC178
	public void ᜅ(string A_0)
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
		this.ᜉ = A_0;
	}

	// Token: 0x06003922 RID: 14626 RVA: 0x001FD1BC File Offset: 0x001FC1BC
	public RelationsCollection ᜇ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0008;
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜊ = new RelationsCollection();
				num = 1;
				continue;
			case 1:
				goto IL_006F;
			}
			IL_001C:
			if (this.ᜊ == null)
			{
				num = 0;
				continue;
			}
			break;
			IL_0008:
			goto IL_001C;
		}
		IL_006F:
		return this.ᜊ;
	}

	// Token: 0x06003923 RID: 14627 RVA: 0x001FD240 File Offset: 0x001FC240
	public RelationsCollection ᜈ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_006F;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					this.ᜋ = new RelationsCollection();
					num = 0;
					continue;
				}
				break;
			}
			IL_001C:
			if (true)
			{
			}
			if (this.ᜋ == null)
			{
				num = 1;
				continue;
			}
			break;
			goto IL_001C;
		}
		IL_006F:
		return this.ᜋ;
	}

	// Token: 0x06003924 RID: 14628 RVA: 0x001FD2C4 File Offset: 0x001FC2C4
	public RelationsCollection ᜏ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0008;
				}
				if (false)
				{
				}
				this.ᜌ = new RelationsCollection();
				if (true)
				{
				}
				num = 2;
				continue;
			case 2:
				goto IL_006F;
			}
			IL_001C:
			if (this.ᜌ == null)
			{
				num = 1;
				continue;
			}
			break;
			IL_0008:
			goto IL_001C;
		}
		IL_006F:
		return this.ᜌ;
	}

	// Token: 0x06003925 RID: 14629 RVA: 0x001FD348 File Offset: 0x001FC348
	public string ᜎ()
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
		return this.ᜍ;
	}

	// Token: 0x06003926 RID: 14630 RVA: 0x001FD38C File Offset: 0x001FC38C
	public void ᜄ(string A_0)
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
		this.ᜍ = A_0;
	}

	// Token: 0x06003927 RID: 14631 RVA: 0x001FD3D0 File Offset: 0x001FC3D0
	public string ᜅ()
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
		return this.ᜎ;
	}

	// Token: 0x06003928 RID: 14632 RVA: 0x001FD414 File Offset: 0x001FC414
	public void ᜁ(string A_0)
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
		this.ᜎ = A_0;
	}

	// Token: 0x06003929 RID: 14633 RVA: 0x001FD458 File Offset: 0x001FC458
	public string ᜆ()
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
		return this.ᜏ;
	}

	// Token: 0x0600392A RID: 14634 RVA: 0x001FD49C File Offset: 0x001FC49C
	public void ᜆ(string A_0)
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
		this.ᜏ = A_0;
	}

	// Token: 0x0600392B RID: 14635 RVA: 0x001FD4E0 File Offset: 0x001FC4E0
	public string ᜊ()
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
		return this.ᜐ;
	}

	// Token: 0x0600392C RID: 14636 RVA: 0x001FD524 File Offset: 0x001FC524
	public void ᜃ(string A_0)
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
		this.ᜐ = A_0;
	}

	// Token: 0x0600392D RID: 14637 RVA: 0x001FD568 File Offset: 0x001FC568
	public Stream ᜐ()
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
		return this.ᜑ;
	}

	// Token: 0x0600392E RID: 14638 RVA: 0x001FD5AC File Offset: 0x001FC5AC
	public void ᜀ(Stream A_0)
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
		this.ᜑ = A_0;
	}

	// Token: 0x0600392F RID: 14639 RVA: 0x001FD5F0 File Offset: 0x001FC5F0
	public void ᜀ(List<spr\u21A7> A_0, XlsWorksheet A_1)
	{
		int num = 8;
		int num2 = 2;
		for (;;)
		{
			XmlReader xmlReader;
			spr\u2306 spr_u;
			switch (num2)
			{
			case 0:
				num2 = 3;
				continue;
			case 1:
				xmlReader.Read();
				num2 = 7;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0115;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 3:
				if (this.ᜇ.Length != 0L)
				{
					num2 = 4;
					continue;
				}
				return;
			case 4:
				this.ᜇ.Position = 0L;
				spr_u = this.ᜅ.\u1718();
				xmlReader = UtilityMethods.ᜀ(this.ᜇ);
				num2 = 6;
				continue;
			case 5:
				return;
			case 6:
				if (xmlReader.LocalName == RecordTableEnumerator.b("䰽⼿ⵁぃ", num))
				{
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				goto IL_0115;
			case 7:
				goto IL_0115;
			}
			if (this.ᜇ != null)
			{
				num2 = 0;
				continue;
			}
			break;
			IL_0115:
			spr_u.ᜀ(xmlReader, A_1.ConditionalFormats, A_0);
			xmlReader.Close();
			this.ᜇ.Close();
			this.ᜇ = null;
			num2 = 5;
		}
	}

	// Token: 0x06003930 RID: 14640 RVA: 0x001FD748 File Offset: 0x001FC748
	public void ᜁ(XlsWorksheet A_0, Dictionary<int, int> A_1)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			string text3;
			for (;;)
			{
				spr\u2306 spr_u = this.ᜅ.\u1718();
				string text = this.ᜄ.ᜇ();
				int num2 = text.LastIndexOf('/');
				string text2 = text.Substring(0, num2);
				text3 = text.Insert(num2, '/' + RecordTableEnumerator.b("昸䤺堼匾㉀", num)) + RecordTableEnumerator.b("\u1738䤺堼匾㉀", num);
				spr\u2570 spr_u2 = this.ᜅ.\u1714().ᜃ(text3);
				int num3 = 0;
				for (;;)
				{
					XmlReader xmlReader;
					switch (num3)
					{
					case 0:
						if (spr_u2 != null)
						{
							num3 = 1;
							continue;
						}
						goto IL_012A;
					case 1:
						xmlReader = UtilityMethods.ᜀ(spr_u2.ᜐ());
						this.ᜊ = spr_u.ᜧ(xmlReader);
						this.ᜊ.ItemPath = text3;
						num3 = 5;
						continue;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0194;
						default:
							if (false)
							{
							}
							this.ᜇ(text);
							num3 = 6;
							continue;
						}
						break;
					case 3:
						goto IL_0194;
					case 4:
						if (this.ᜊ != null)
						{
							num3 = 3;
							continue;
						}
						goto IL_01EE;
					case 5:
						if (true)
						{
						}
						goto IL_012A;
					case 6:
						goto IL_01EC;
					case 7:
						if (this.ᜊ.Count > 0)
						{
							num3 = 2;
							continue;
						}
						goto IL_01EE;
					}
					break;
					IL_012A:
					this.ᜄ.ᜀ(true);
					xmlReader = UtilityMethods.ᜀ(this.ᜄ.ᜐ());
					spr_u.ᜀ(xmlReader, A_0, text2, ref this.ᜆ, ref this.ᜇ, this.ᜅ.\u1717(), this.ᜅ.ᜣ(), A_1);
					num3 = 4;
					continue;
					IL_0194:
					num3 = 7;
				}
			}
			IL_01EC:
			IL_01EE:
			this.ᜅ.ᜣ().Add(this.ᜄ.ᜇ(), null);
			this.ᜅ.ᜣ().Add(text3, null);
			this.ᜄ = null;
			return;
		}
		}
	}

	// Token: 0x06003931 RID: 14641 RVA: 0x001FD97C File Offset: 0x001FC97C
	internal void ᜇ(string A_0)
	{
		int num = 1;
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			this.\u1712 = new Dictionary<string, RelationsCollection>();
			RelationsCollection relationsCollection = new RelationsCollection();
			new RelationsCollection();
			IEnumerator enumerator = this.ᜊ.GetEnumerator();
			try
			{
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						KeyValuePair<string, sprᦨ> keyValuePair;
						if (keyValuePair.Value.ᜃ() == RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㙄⑆ⅈ⹊⁌⹎≐絒㩔❖㱘㕚╜㉞ൠբ\u0a64ᕦѨ੪ᥬᱮ彰ᱲݴၶ噸ᑺ᭼\u197e\ue880\ue082\ue084쎆\ue688\ue88a\uf88c\ue28e\uf490ﶒ\ue194뢖ꮘꮚ궜ꦞ躠톢삤쮦좨\udfaa쒬삮\udfb0삲\uddb4\udeb6즸좺銼쾾\ua8c0뗂\uaac4돆鷈\uaaca꿌ꏎ듐", num))
						{
							num2 = 6;
							continue;
						}
						goto IL_011A;
					}
					case 3:
						num2 = 7;
						continue;
					case 4:
						goto IL_011A;
					case 5:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 3;
							continue;
						}
						KeyValuePair<string, sprᦨ> keyValuePair = (KeyValuePair<string, sprᦨ>)enumerator.Current;
						num2 = 0;
						continue;
					}
					case 6:
					{
						KeyValuePair<string, sprᦨ> keyValuePair;
						relationsCollection.ᜀ(keyValuePair.Value);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num2 = 4;
							continue;
						}
						break;
					}
					case 7:
						goto IL_0145;
					}
					IL_00C3:
					num2 = 5;
					continue;
					goto IL_00C3;
					IL_011A:
					relationsCollection.ItemPath = this.ᜊ.ItemPath;
					num2 = 1;
				}
				IL_0145:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (disposable != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_018B;
						case 1:
							goto IL_0189;
						case 2:
							disposable.Dispose();
							num2 = 1;
							continue;
						}
						break;
					}
				}
				IL_0189:
				IL_018B:;
			}
			this.\u1712.Add(A_0, relationsCollection);
			return;
		}
		}
	}

	// Token: 0x06003932 RID: 14642 RVA: 0x001FDB34 File Offset: 0x001FCB34
	internal void ᜀ(IWorksheet A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 2;
			for (;;)
			{
				Dictionary<string, RelationsCollection>.Enumerator enumerator;
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					if (this.\u1712.Count > 0)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					goto IL_0103;
				case 3:
					num = 0;
					continue;
				case 4:
					try
					{
						num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00F3;
							case 1:
								goto IL_00EA;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00EA;
								default:
									if (false)
									{
									}
									break;
								}
								break;
							case 4:
							{
								if (!enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								KeyValuePair<string, RelationsCollection> keyValuePair = enumerator.Current;
								string key = keyValuePair.Key;
								int num2 = key.LastIndexOf('/');
								string text = key.Substring(0, num2);
								this.ᜀ(A_0, text, keyValuePair.Value);
								num = 3;
								continue;
							}
							}
							IL_00CD:
							num = 4;
							continue;
							goto IL_00CD;
							IL_00EA:
							num = 0;
						}
						IL_00F3:
						return;
					}
					finally
					{
						((IDisposable)enumerator).Dispose();
					}
					goto IL_0103;
				}
				if (this.\u1712 != null)
				{
					num = 3;
					continue;
				}
				break;
				IL_0103:
				enumerator = this.\u1712.GetEnumerator();
				num = 4;
			}
			return;
		}
		}
	}

	// Token: 0x06003933 RID: 14643 RVA: 0x001FDCAC File Offset: 0x001FCCAC
	internal void ᜁ(XlsChart A_0)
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
		spr\u2306 spr_u = this.ᜅ.\u1718();
		string text = this.ᜄ.ᜇ();
		int num = text.LastIndexOf('/');
		text.Substring(0, num);
		string text2 = sprវ.ᜁ(text);
		this.ᜊ = this.ᜅ.ᜇ(text2);
		XmlReader xmlReader = UtilityMethods.ᜀ(this.ᜄ.ᜐ());
		spr_u.ᜁ(xmlReader, A_0);
	}

	// Token: 0x06003934 RID: 14644 RVA: 0x001FDD48 File Offset: 0x001FCD48
	public void ᜀ(XlsWorksheet A_0, Dictionary<int, int> A_1, Dictionary<XlsPivotCache, string> A_2)
	{
		int num = 6;
		if (A_0 == null)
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
				throw new ArgumentNullException(RecordTableEnumerator.b("伻嘽┿❁ぃ", num));
			}
		}
		if (true)
		{
		}
		this.ᜀ(A_0, A_1);
		this.ᜂ(A_0);
		this.ᜀ(A_0);
		this.ᜀ(A_0, null);
		this.ᜁ(A_0);
		this.ᜀ(A_0, A_2);
		this.ᜃ();
	}

	// Token: 0x06003935 RID: 14645 RVA: 0x001FDDD8 File Offset: 0x001FCDD8
	private void ᜁ(XlsWorksheet A_0)
	{
		int num = 11;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
			{
				if (!A_0.HasOleObjects)
				{
					num2 = 2;
					continue;
				}
				sprᜭ sprᜭ = (sprᜭ)A_0.OleObjects;
				List<IOleObject>.Enumerator enumerator = sprᜭ.GetEnumerator();
				num2 = 3;
				continue;
			}
			case 2:
				goto IL_0144;
			case 3:
				goto IL_0164;
			case 4:
				goto IL_004D;
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				num2 = 4;
			}
			else
			{
				num2 = 1;
			}
		}
		IL_004D:
		throw new ArgumentNullException(RecordTableEnumerator.b("㉀⭂⁄≆㵈", num));
		IL_0144:
		return;
		IL_0164:
		try
		{
			num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 2:
				{
					List<IOleObject>.Enumerator enumerator;
					if (!enumerator.MoveNext())
					{
						num2 = 6;
						continue;
					}
					sprᰑ sprᰑ = (sprᰑ)enumerator.Current;
					num2 = 4;
					continue;
				}
				case 3:
					goto IL_0101;
				case 4:
				{
					sprᰑ sprᰑ;
					if (sprᰑ.ᜉ() == OleLinkType.Embed)
					{
						num2 = 5;
						continue;
					}
					break;
				}
				case 5:
				{
					sprᰑ sprᰑ;
					this.ᜀ(A_0, sprᰑ);
					num2 = 0;
					continue;
				}
				case 6:
					num2 = 3;
					continue;
				}
				IL_0080:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0101;
				default:
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				goto IL_0080;
			}
			IL_0101:
			return;
		}
		finally
		{
			List<IOleObject>.Enumerator enumerator;
			((IDisposable)enumerator).Dispose();
		}
	}

	// Token: 0x06003936 RID: 14646 RVA: 0x001FDF60 File Offset: 0x001FCF60
	private void ᜀ(XlsWorksheet A_0, sprᰑ A_1)
	{
		int num = 15;
		MemoryStream memoryStream;
		string text;
		for (;;)
		{
			spr\u1B7A spr_u1B7A = this.ᜅ.ᜍ();
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					memoryStream = (MemoryStream)A_1.ᜃ();
					num2 = 3;
					continue;
				case 1:
					if (true)
					{
					}
					A_1.ᜆ(spr\u20E9.ᜁ());
					num2 = 5;
					continue;
				case 2:
					if (A_1.ᜁ() == null)
					{
						num2 = 1;
						continue;
					}
					goto IL_008F;
				case 3:
					goto IL_0067;
				case 4:
					goto IL_0102;
				case 5:
					goto IL_008F;
				case 6:
					if (A_1.ᜈ())
					{
						num2 = 0;
						continue;
					}
					memoryStream = (MemoryStream)this.ᜀ(A_1, spr_u1B7A);
					num2 = 4;
					continue;
				}
				break;
				IL_008F:
				text = RecordTableEnumerator.b("㵄⭆晈⹊⁌ⵎ㑐㝒ㅔ㹖㝘㱚⹜灞", num) + A_1.ᜁ();
				num2 = 6;
			}
		}
		IL_0067:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			break;
		}
		IL_0102:
		this.ᜅ.\u1714().ᜀ(text, memoryStream, true, FileAttributes.Archive);
		this.ᜇ()[A_1.ᜌ()] = new sprᦨ('/' + text, A_1.\u1714());
		this.ᜅ.ᜡ()['/' + text] = A_1.ᜅ();
	}

	// Token: 0x06003937 RID: 14647 RVA: 0x001FE0D4 File Offset: 0x001FD0D4
	private Stream ᜀ(sprᰑ A_0, spr\u1B7A A_1)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			spr\u2604 spr_u;
			for (;;)
			{
				string text = A_0.ᜁ();
				A_0.ᜃ().Position = 0L;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num3;
						int num4;
						if (num3 >= num4)
						{
							num2 = 3;
							continue;
						}
						spr\u20C3 spr_u20C;
						spr\u1FDC spr_u1FDC = spr_u.ᜇ().ᜀ(spr_u20C.ᜁ()[num3]);
						spr\u1FDC spr_u1FDC2 = spr_u20C.ᜁ(spr_u20C.ᜁ()[num3]);
						byte[] array = new byte[spr_u1FDC2.Length];
						spr_u1FDC2.Read(array, 0, array.Length);
						spr_u1FDC.Write(array, 0, array.Length);
						spr_u1FDC2.Close();
						spr_u1FDC2.Dispose();
						spr_u1FDC.Close();
						spr_u1FDC.Dispose();
						num3++;
						num2 = 5;
						continue;
					}
					case 1:
					{
						if (A_0.ᜃ() == null)
						{
							num2 = 2;
							continue;
						}
						spr\u2604 spr_u2 = new spr\u2604(A_0.ᜃ());
						spr\u20C3 spr_u20C = spr_u2.ᜇ().ᜅ(text);
						spr_u = new spr\u2604();
						spr_u.ᜍ().ᜁ()[0].ᜀ(spr\u20E9.ᜂ());
						int num3 = 0;
						int num4 = spr_u20C.ᜁ().Length;
						num2 = 4;
						continue;
					}
					case 2:
						goto IL_0069;
					case 3:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_015A;
						}
						goto Block_3;
					case 4:
						goto IL_015A;
					case 5:
						goto IL_015A;
					}
					break;
					IL_015A:
					num2 = 0;
				}
			}
			IL_0069:
			throw new Exception(RecordTableEnumerator.b("ࡅ㵇♉⁋湍♏㍑㡓⍕㵗", num));
			Block_3:
			if (false)
			{
			}
			MemoryStream memoryStream = new MemoryStream();
			spr_u.ᜂ(memoryStream);
			spr_u.ᜊ();
			memoryStream.Position = 0L;
			return memoryStream;
		}
		}
	}

	// Token: 0x06003938 RID: 14648 RVA: 0x001FE2AC File Offset: 0x001FD2AC
	public void ᜂ(XlsChart A_0)
	{
		int num = 8;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			if (A_0 != null)
			{
				this.ᜀ(A_0);
				this.ᜀ(A_0);
				this.ᜀ(A_0, null);
				this.ᜃ();
				return;
			}
			break;
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("崽⠿⍁㙃㉅", num));
	}

	// Token: 0x06003939 RID: 14649 RVA: 0x001FE328 File Offset: 0x001FD328
	public RelationsCollection ᜀ(ShapeCollectionBase A_0, string A_1, RelationsCollection A_2)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 21;
			RelationsCollection relationsCollection;
			for (;;)
			{
				if (true)
				{
				}
				int num3;
				int num4;
				XlsWorksheet worksheet;
				int num5;
				XmlReader xmlReader;
				string text2;
				switch (num2)
				{
				case 0:
					goto IL_00FE;
				case 1:
				{
					IComments comments;
					num3 = comments.Count;
					goto IL_0248;
				}
				case 2:
				{
					IComments comments;
					if (comments == null)
					{
						num2 = 13;
						continue;
					}
					num2 = 1;
					continue;
				}
				case 3:
					if (num4 > 0)
					{
						num2 = 17;
						continue;
					}
					return relationsCollection;
				case 4:
					(worksheet.Comments as XlsCommentsCollection).Clear();
					num2 = 22;
					continue;
				case 5:
					goto IL_02BA;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0329;
					default:
						if (false)
						{
						}
						num3 = 0;
						goto IL_0248;
					}
					break;
				case 7:
					if (num5 >= 0)
					{
						num2 = 18;
						continue;
					}
					goto IL_00BD;
				case 8:
				{
					sprᦨ sprᦨ;
					if (sprᦨ == null)
					{
						num2 = 4;
						continue;
					}
					string text;
					xmlReader = this.ᜅ.ᜁ(sprᦨ, text);
					this.ᜅ.\u1718().\u1714(xmlReader, worksheet);
					num2 = 16;
					continue;
				}
				case 9:
					goto IL_00BD;
				case 10:
					if (worksheet != null)
					{
						num2 = 14;
						continue;
					}
					return relationsCollection;
				case 11:
					goto IL_00A0;
				case 12:
					if (A_2 != null)
					{
						num2 = 19;
						continue;
					}
					return relationsCollection;
				case 13:
					num2 = 6;
					continue;
				case 14:
				{
					IComments comments = worksheet.Comments;
					num2 = 2;
					continue;
				}
				case 15:
				{
					sprᦨ sprᦨ2;
					if (sprᦨ2 == null)
					{
						num2 = 5;
						continue;
					}
					string text = Path.GetDirectoryName(this.ᜄ.ᜇ());
					text = text.Replace('\\', '/');
					xmlReader = this.ᜅ.ᜁ(sprᦨ2, text, out text2);
					string text3 = sprវ.ᜁ(text2);
					relationsCollection = this.ᜅ.ᜇ(text3);
					num5 = text2.LastIndexOf('/');
					num2 = 7;
					continue;
				}
				case 16:
					goto IL_01E3;
				case 17:
				{
					sprᦨ sprᦨ = this.ᜊ.ᜀ(RecordTableEnumerator.b("ⱃ㉅㱇㩉癋慍罏⅑㝓㹕㵗㝙㵛ⵝ也ൡᑣ\u0365٧ቩūɭᙯᵱٳ᭵\u1977\u0e79\u0f7b偽\uef7f\uf081\ue383ꦅ\ue787\uec89\uea8b\ue78d\uf38f\uf791킓秊ﮗ\uef99\uf19bﮝ캟횡讣钥颧骩骫膭슯ힱ\ud8b3ힵ첷펹펻킽뎿\uaac1귃뛅믇\ue5c9꿋ꇍ뷏뿑뇓룕곗꧙", num), out this.ᜏ);
					num2 = 8;
					continue;
				}
				case 18:
					goto IL_0329;
				case 19:
				{
					sprᦨ sprᦨ2 = A_2[A_1];
					num2 = 15;
					continue;
				}
				case 20:
					if (A_2 == null)
					{
						num2 = 23;
						continue;
					}
					goto IL_00FE;
				case 22:
					goto IL_0243;
				case 23:
					A_2 = this.ᜊ;
					num2 = 0;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 11;
					continue;
				}
				relationsCollection = null;
				num2 = 20;
				continue;
				IL_00BD:
				this.ᜅ.\u1718().ᜀ(xmlReader, A_0, relationsCollection, text2);
				worksheet = A_0.Worksheet;
				num2 = 10;
				continue;
				IL_00FE:
				num2 = 12;
				continue;
				IL_0248:
				num4 = num3;
				num2 = 3;
				continue;
				IL_0329:
				text2 = text2.Substring(0, num5);
				num2 = 9;
			}
			IL_00A0:
			throw new ArgumentNullException(RecordTableEnumerator.b("㝃⹅ⵇ⽉㡋", num));
			IL_01E3:
			IL_0243:
			return relationsCollection;
			IL_02BA:
			throw new ArgumentException(RecordTableEnumerator.b("㙃⍅⑇⭉㡋❍㽏㱑ᵓ㉕", num));
		}
		}
	}

	// Token: 0x0600393A RID: 14650 RVA: 0x001FE694 File Offset: 0x001FD694
	internal void ᜀ(XlsWorksheetBase A_0, string A_1, sprᰑ A_2)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			byte[] array;
			string text2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					sprᦨ sprᦨ;
					if (sprᦨ == null)
					{
						num2 = 1;
						continue;
					}
					string text = Path.GetDirectoryName(this.ᜄ.ᜇ());
					text = text.Replace('\\', '/');
					array = A_0.DataHolder.ᜋ().ᜀ(sprᦨ, text, true);
					text2 = sprᦨ.ᜂ();
					text2 = sprវ.ᜀ(text, text2);
					text2 = text2.Replace('\\', '/');
					string text3 = this.ᜅ.ᜉ('/' + text2);
					A_2.ᜄ(text3);
					A_2.ᜅ(sprᦨ.ᜃ());
					num2 = 2;
					continue;
				}
				case 1:
					goto IL_0222;
				case 2:
					if (A_2.ᜏ() == spr\u20E9.ᜁ(RecordTableEnumerator.b("紸吺帼䨾ⱀ♂⭄㍆", num)))
					{
						num2 = 6;
						continue;
					}
					A_2.ᜀ(new MemoryStream(array));
					A_2.ᜃ().Position = 0L;
					A_2.ᜂ(true);
					A_2.ᜀ(new byte[0]);
					A_2.ᜆ(Path.GetFileName(text2));
					num2 = 7;
					continue;
				case 4:
				{
					sprᦨ sprᦨ = this.ᜊ[A_1];
					num2 = 0;
					continue;
				}
				case 5:
					if (this.ᜊ != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_0227;
				case 6:
					goto IL_010C;
				case 7:
					goto IL_019B;
				case 8:
					goto IL_005C;
				}
				if (A_0 == null)
				{
					num2 = 8;
				}
				else
				{
					num2 = 5;
				}
			}
			IL_005C:
			throw new ArgumentNullException(RecordTableEnumerator.b("䨸区堼娾㕀", num));
			IL_010C:
			A_2.ᜀ(new MemoryStream(array));
			A_2.ᜃ().Position = 0L;
			A_2.ᜂ(true);
			A_2.ᜀ(new byte[0]);
			text2 = Path.GetFileName(text2);
			A_2.ᜆ(text2);
			return;
			IL_019B:
			if (true)
			{
			}
			goto IL_0227;
			IL_0222:
			throw new ArgumentException(RecordTableEnumerator.b("䬸帺儼帾㕀⩂⩄⥆H⽊", num));
			IL_0227:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0222;
			default:
				if (false)
				{
				}
				return;
			}
			break;
		}
		}
	}

	// Token: 0x0600393B RID: 14651 RVA: 0x001FE8E4 File Offset: 0x001FD8E4
	private bool ᜀ(string A_0)
	{
		int num = 13;
		bool flag;
		for (;;)
		{
			flag = false;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					int num3;
					if (spr\u22D2.ᜦ.TryGetValue(A_0, out num3))
					{
						num2 = 7;
						continue;
					}
					return flag;
				}
				case 1:
					spr\u22D2.ᜦ = new Dictionary<string, int>(8)
					{
						{
							RecordTableEnumerator.b("ፂ⩄うⱈ㥊ᵌ⁎㡐㵒⅔祖\u0a58㍚㉜⡞你孢", num),
							0
						},
						{
							RecordTableEnumerator.b("ፂ⩄うⱈ㥊ᵌ⁎㡐㵒⅔祖\u0a58㝚㑜㭞Ѡ䵢呤啦", num),
							1
						},
						{
							RecordTableEnumerator.b("ፂ⩄うⱈ㥊ᵌ⁎㡐㵒⅔祖\u0a58㍚㉜⡞你剢坤", num),
							2
						},
						{
							RecordTableEnumerator.b("ᑂ⩄㕆ⵈ敊\u094c⁎㉐♒㡔㉖㝘⽚ၜ㹞ɠᅢ\u0a64≦ݨ੪ཬ\u036eᑰ\u1772孴䙶䭸", num),
							3
						},
						{
							RecordTableEnumerator.b("ፂ⩄うⱈ㥊ᵌ⁎㡐㵒⅔祖\u0a58㝚㑜㭞Ѡ\u2e62ѤѦ᭨Ѫ⡬Ůၰᅲᥴቶᵸ啺䱼䵾", num),
							4
						},
						{
							RecordTableEnumerator.b("ᑂ⩄㕆ⵈ敊\u094c⁎㉐♒㡔㉖㝘⽚獜湞占", num),
							5
						},
						{
							RecordTableEnumerator.b("ፂ⩄うⱈ㥊ᵌ⁎㡐㵒⅔祖\u0a58㍚㉜⡞Ⱡɢ٤ᕦ٨\u2e6a\u036c\u0e6e፰ὲ\u1074፶坸䩺佼", num),
							6
						},
						{
							RecordTableEnumerator.b("ᑂ⩄㕆ⵈ敊\u094c⁎㉐♒㡔㉖㝘⽚獜杞", num),
							7
						}
					};
					num2 = 9;
					continue;
				case 2:
					num2 = 8;
					continue;
				case 3:
					if (A_0 != null)
					{
						num2 = 2;
						continue;
					}
					return flag;
				case 4:
				{
					int num3;
					switch (num3)
					{
					case 0:
					case 1:
					case 2:
					case 3:
					case 4:
					case 5:
					case 6:
					case 7:
						return true;
					default:
						num2 = 6;
						continue;
					}
					break;
				}
				case 5:
					goto IL_0065;
				case 6:
					if (true)
					{
					}
					num2 = 5;
					continue;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C6;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				case 8:
					if (spr\u22D2.ᜦ == null)
					{
						goto IL_00C6;
					}
					goto IL_006A;
				case 9:
					goto IL_006A;
				}
				break;
				IL_006A:
				num2 = 0;
				continue;
				IL_00C6:
				num2 = 1;
			}
		}
		IL_0065:
		return flag;
	}

	// Token: 0x0600393C RID: 14652 RVA: 0x001FEADC File Offset: 0x001FDADC
	public void ᜀ(XlsWorksheetBase A_0, string A_1, Dictionary<string, object> A_2)
	{
		int num = 10;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				sprᦨ sprᦨ = this.ᜊ[A_1];
				this.ᜀ(A_0, sprᦨ, A_2);
				num2 = 3;
				continue;
			}
			case 2:
				goto IL_0038;
			case 3:
				goto IL_0062;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					if (this.ᜊ != null)
					{
						num2 = 0;
						continue;
					}
					return;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 2;
			}
			else
			{
				num2 = 4;
			}
		}
		IL_0038:
		throw new ArgumentNullException(RecordTableEnumerator.b("㌿⩁⅃⍅㱇", num));
		IL_0062:
		if (true)
		{
		}
	}

	// Token: 0x0600393D RID: 14653 RVA: 0x001FEBA4 File Offset: 0x001FDBA4
	public void ᜀ(XlsWorksheetBase A_0, sprᦨ A_1, Dictionary<string, object> A_2)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			int num2 = 8;
			for (;;)
			{
				List<string> list;
				RelationsCollection relationsCollection;
				switch (num2)
				{
				case 0:
					goto IL_0064;
				case 1:
				{
					int num3;
					int count;
					if (num3 >= count)
					{
						num2 = 2;
						continue;
					}
					string text = list[num3];
					this.ᜋ.Remove(text);
					num3++;
					num2 = 6;
					continue;
				}
				case 2:
					goto IL_01A3;
				case 3:
				{
					int num3 = 0;
					int count = list.Count;
					num2 = 7;
					continue;
				}
				case 4:
					this.ᜋ = relationsCollection;
					num2 = 5;
					continue;
				case 5:
					goto IL_0083;
				case 6:
					goto IL_0185;
				case 7:
					goto IL_0185;
				case 9:
					if (relationsCollection != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_0083;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01A5;
					default:
						if (false)
						{
						}
						if (this.ᜋ != null)
						{
							num2 = 3;
							continue;
						}
						return;
					}
					break;
				}
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				string text2 = Path.GetDirectoryName(this.ᜄ.ᜇ());
				text2 = text2.Replace('\\', '/');
				XmlReader xmlReader = this.ᜅ.ᜁ(A_1, text2);
				string text3 = sprវ.ᜀ(text2, A_1.ᜂ());
				spr\u2306 spr_u = this.ᜅ.\u1718();
				string text4 = sprវ.ᜁ(text3);
				relationsCollection = this.ᜅ.ᜇ(text4);
				if (true)
				{
				}
				num2 = 9;
				continue;
				IL_0083:
				string text5;
				sprវ.ᜀ(text3, out text5);
				list = new List<string>();
				spr_u.ᜄ(xmlReader, A_0, text5, list, A_2);
				spr\u249E spr_u249E = this.ᜅ.\u1714();
				spr_u249E.ᜀ(text4);
				spr_u249E.ᜀ(text3);
				num2 = 10;
				continue;
				IL_0185:
				num2 = 1;
			}
			IL_0064:
			goto IL_01A5;
			IL_01A3:
			return;
			IL_01A5:
			throw new ArgumentException(RecordTableEnumerator.b("㭈⹊⅌⹎═㩒㩔㥖\u1058㽚", num));
		}
		}
	}

	// Token: 0x0600393E RID: 14654 RVA: 0x001FEDBC File Offset: 0x001FDDBC
	private void ᜀ(XlsWorksheet A_0, Dictionary<int, int> A_1)
	{
		int num = 15;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			if (A_0 == null)
			{
				throw new ArgumentNullException(RecordTableEnumerator.b("㙄⽆ⱈ⹊㥌", num));
			}
			break;
		}
		spr\u1B7A spr_u1B7A = this.ᜅ.ᜍ();
		spr\u1F5E spr_u1F5E = new spr\u1F5E(new spr\u249E.ᜀ(A_0.AppImplementation.ᜂ));
		StreamWriter streamWriter = new StreamWriter(spr_u1F5E);
		XmlWriter xmlWriter = UtilityMethods.ᜀ(streamWriter);
		spr_u1B7A.ᜀ(xmlWriter, A_0, this.ᜆ, this.ᜇ, A_1);
		xmlWriter.Flush();
		spr_u1F5E.Flush();
		this.ᜄ.ᜀ(spr_u1F5E);
	}

	// Token: 0x0600393F RID: 14655 RVA: 0x001FEE78 File Offset: 0x001FDE78
	private void ᜀ(XlsChart A_0)
	{
		int num = 19;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				throw new ArgumentNullException(RecordTableEnumerator.b("⩈⍊ⱌ㵎═", num));
			}
			break;
		}
		string text = this.ᜂ();
		string text2 = this.ᜇ().GenerateRelationId();
		this.ᜊ[text2] = new sprᦨ('/' + text, RecordTableEnumerator.b("ⅈ㽊㥌㽎歐籒穔\u2456㩘㍚㡜㉞`\u1062䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280궂\uea84\uf586\uee88ꒊ\ue28c\ue98e\uf790朗\uf694\uf296\udd98\uf49aﺜ\uea9e철욢쮤펦蚨馪鶬龮螰鲲잴튶햸\udaba즼횾껀귂뛄꿆ꃈ믊뻌\ue0ce뗐ꇒ듔ꃖ냘뗚뫜", num));
		this.ᜅ.ᜡ()['/' + text] = RecordTableEnumerator.b("⡈㭊㵌⍎㡐げ㑔⍖じ㑚㍜灞ᝠ\u0d62Ť䥦٨᭪\u086cŮ॰ṲᥴᅶᙸॺၼṾ\uf580\uf082ꢄ\ue886\uef88\ued8a\ue48c\uec8e\uf490\uf792杖\uf496\uec98\uf69a\uf89c\uf19e햠趢솤햦좨\udcaa쒬솮횰颲춴\udab6햸", num);
		spr\u2541 spr_u = new spr\u2541();
		spr\u1F5E spr_u1F5E = new spr\u1F5E(new spr\u249E.ᜀ(A_0.AppImplementation.ᜂ));
		StreamWriter streamWriter = new StreamWriter(spr_u1F5E);
		XmlWriter xmlWriter = UtilityMethods.ᜀ(streamWriter);
		spr_u.ᜃ(xmlWriter, A_0, text2);
		xmlWriter.Flush();
		spr_u1F5E.Flush();
		this.ᜄ.ᜀ(spr_u1F5E);
		RelationsCollection relationsCollection = new RelationsCollection();
		string text3 = this.ᜀ(A_0, text, relationsCollection);
		this.ᜀ(A_0, relationsCollection, text3);
		this.ᜀ(relationsCollection, text);
	}

	// Token: 0x06003940 RID: 14656 RVA: 0x001FEFB8 File Offset: 0x001FDFB8
	private void ᜀ(XlsChart A_0, RelationsCollection A_1, string A_2)
	{
		int num = 2;
		if (true)
		{
		}
		string text;
		MemoryStream memoryStream;
		StreamWriter streamWriter;
		XmlWriter xmlWriter;
		spr\u2541 spr_u;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				for (;;)
				{
					text = spr\u21A8.ᜀ(this, A_0);
					A_1[A_2] = new sprᦨ(text, RecordTableEnumerator.b("倷丹䠻丽稿流歃㕅⭇≉⥋⍍ㅏ⅑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f山\u1b73ѵί啹፻\u187d\ue67f\ueb81\ue783\ue385첇\ue589\uef8bﮍﶏ\uf791望\ue295랗ꢙ겛꺝隟趡횣쎥쒧쮩\ud8ab잭\udfaf\udcb1잳\udeb5톷쪹쾻醽ꎿ\uaac1ꗃ듅볇", num));
					this.ᜅ.ᜡ()[text] = RecordTableEnumerator.b("夷䨹䰻刽⤿⅁╃㉅ⅇ╉≋慍♏㱑こ硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű女\u1975ṷᱹᕻᵽ\ue57f\ue681\ueb83\ue585ﶇ\ue789\ue98b\ue08d\ue48f벑\uf093\ue495聯\ued99\uf59b\uf09d잟쾡좣袥쮧슩춫\udcad쒯馱첳\udbb5풷", num);
					memoryStream = new MemoryStream();
					streamWriter = new StreamWriter(memoryStream);
					xmlWriter = UtilityMethods.ᜀ(streamWriter);
					spr_u = new spr\u2541();
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							this.ᜅ.ᜁ(A_0, text);
							num2 = 1;
							continue;
						case 1:
							goto IL_00EF;
						case 2:
							if (A_0.DataHolder == null)
							{
								num2 = 0;
								continue;
							}
							goto IL_00F1;
						}
						break;
					}
				}
				IL_00EF:
				break;
			}
			break;
		}
		IL_00F1:
		spr_u.ᜁ(xmlWriter, A_0, text);
		xmlWriter.Flush();
		streamWriter.Flush();
		text = UtilityMethods.ᜀ(text);
		this.ᜅ.\u1714().ᜀ(text, memoryStream, true, FileAttributes.Archive);
		this.ᜀ(A_0.Relations, text);
	}

	// Token: 0x06003941 RID: 14657 RVA: 0x001FF0F8 File Offset: 0x001FE0F8
	private string ᜀ(XlsChart A_0, string A_1, RelationsCollection A_2)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			for (;;)
			{
				IL_0017:
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0086;
					case 1:
						if (A_1.Length == 0)
						{
							num2 = 5;
							continue;
						}
						goto IL_010F;
					case 2:
						if (A_1 != null)
						{
							num2 = 4;
							continue;
						}
						goto IL_00BE;
					case 3:
						goto IL_00ED;
					case 4:
						num2 = 1;
						continue;
					case 5:
						goto IL_00A2;
					case 7:
						if (A_2 == null)
						{
							num2 = 3;
							continue;
						}
						num2 = 2;
						continue;
					}
					if (A_0 == null)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0017;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num2 = 0;
							break;
						}
					}
					else
					{
						num2 = 7;
					}
				}
			}
			IL_0086:
			throw new ArgumentNullException(RecordTableEnumerator.b("夹吻弽㈿㙁", num));
			IL_00A2:
			IL_00BE:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("帹主弽㜿⭁⩃ⅅŇ㹉⥋⍍ṏ㍑㥓㍕", num));
			IL_00ED:
			throw new ArgumentNullException();
			IL_010F:
			ShapeCollectionBase innerShapesBase = A_0.InnerShapesBase;
			string text = A_2.GenerateRelationId();
			A_2[text] = null;
			MemoryStream memoryStream = new MemoryStream();
			StreamWriter streamWriter = new StreamWriter(memoryStream);
			XmlWriter xmlWriter = UtilityMethods.ᜀ(streamWriter);
			spr\u2541 spr_u = new spr\u2541();
			spr_u.ᜂ(xmlWriter, A_0, text);
			xmlWriter.Flush();
			streamWriter.Flush();
			this.ᜅ.\u1714().ᜀ(A_1, memoryStream, true, FileAttributes.Archive);
			return text;
		}
		}
	}

	// Token: 0x06003942 RID: 14658 RVA: 0x001FF274 File Offset: 0x001FE274
	private void ᜀ(XlsWorksheet A_0, Dictionary<XlsPivotCache, string> A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				for (;;)
				{
					PivotTablesCollection pivotTablesCollection = A_0.InnerPivotTables;
					int num = 5;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00DF;
						case 1:
						{
							int num2 = 0;
							int count = pivotTablesCollection.Count;
							num = 6;
							continue;
						}
						case 2:
							if (pivotTablesCollection.Count > 0)
							{
								num = 1;
								continue;
							}
							return;
						case 3:
							num = 2;
							continue;
						case 4:
						{
							int num2;
							int count;
							if (num2 >= count)
							{
								if (true)
								{
								}
								num = 7;
								continue;
							}
							XlsPivotTable xlsPivotTable = (XlsPivotTable)pivotTablesCollection[num2];
							this.ᜀ(xlsPivotTable, A_1);
							num2++;
							num = 0;
							continue;
						}
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								if (pivotTablesCollection != null)
								{
									num = 3;
									continue;
								}
								return;
							}
							break;
						case 6:
							goto IL_00DF;
						case 7:
							return;
						}
						break;
						IL_00DF:
						num = 4;
					}
				}
			}
			return;
		}
	}

	// Token: 0x06003943 RID: 14659 RVA: 0x001FF388 File Offset: 0x001FE388
	private void ᜀ(XlsPivotTable A_0, Dictionary<XlsPivotCache, string> A_1)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 6;
			string text;
			MemoryStream memoryStream;
			XmlWriter xmlWriter;
			for (;;)
			{
				int num3;
				PivotReportFilter pivotReportFilter;
				int num5;
				switch (num2)
				{
				case 0:
				{
					if (num3 >= pivotReportFilter.FilterItemStrings.Count)
					{
						num2 = 15;
						continue;
					}
					int num4 = A_0.Cache.CacheFields.ᜀ(pivotReportFilter.FieldIndex).Items.IndexOf(pivotReportFilter.FilterItemStrings[num3]);
					num2 = 20;
					continue;
				}
				case 1:
					if (pivotReportFilter.IsMultipleSelect)
					{
						num2 = 14;
						continue;
					}
					(A_0.PageFields[num5] as XlsPivotField).ItemIndex = pivotReportFilter.ItemIndex;
					num2 = 13;
					continue;
				case 2:
					goto IL_0223;
				case 3:
					goto IL_0091;
				case 4:
					goto IL_021E;
				case 5:
					goto IL_008C;
				case 7:
					goto IL_0337;
				case 8:
					goto IL_025B;
				case 9:
				{
					int num4;
					A_0.PivotFields[pivotReportFilter.FieldIndex].ItemOptions[num4].ᜃ(false);
					num2 = 2;
					continue;
				}
				case 10:
					goto IL_0337;
				case 11:
					num2 = 8;
					continue;
				case 12:
					goto IL_01F5;
				case 13:
					goto IL_025B;
				case 14:
				{
					int num4 = 0;
					num3 = 0;
					num2 = 7;
					continue;
				}
				case 15:
				{
					int num6 = 0;
					num2 = 3;
					continue;
				}
				case 16:
					goto IL_0091;
				case 17:
					if (num5 >= A_0.ReportFilters.Count)
					{
						num2 = 4;
						continue;
					}
					pivotReportFilter = A_0.ReportFilters[num5];
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0288;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 18:
				{
					if (true)
					{
					}
					int num6;
					if (num6 >= pivotReportFilter.RemovedStrings.Count)
					{
						num2 = 11;
						continue;
					}
					int num4 = A_0.Cache.CacheFields.ᜀ(pivotReportFilter.FieldIndex).Items.IndexOf(pivotReportFilter.RemovedStrings[num6]);
					A_0.PivotFields[pivotReportFilter.FieldIndex].ItemOptions[num4].ᜃ(true);
					num6++;
					num2 = 16;
					continue;
				}
				case 19:
					goto IL_0288;
				case 20:
				{
					int num4;
					if (num4 != -1)
					{
						num2 = 9;
						continue;
					}
					goto IL_0223;
				}
				}
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				text = this.ᜅ.\u1716();
				memoryStream = new MemoryStream();
				xmlWriter = UtilityMethods.ᜀ(memoryStream, Encoding.UTF8);
				num5 = 0;
				num2 = 12;
				continue;
				IL_0091:
				num2 = 18;
				continue;
				IL_01F5:
				num2 = 17;
				continue;
				IL_0288:
				goto IL_01F5;
				IL_0223:
				num3++;
				num2 = 10;
				continue;
				IL_025B:
				(A_0.PageFields[num5] as XlsPivotField).FieldIndex = pivotReportFilter.FieldIndex;
				num5++;
				num2 = 19;
				continue;
				IL_0337:
				num2 = 0;
			}
			IL_008C:
			throw new ArgumentNullException(RecordTableEnumerator.b("㉅⥇⡉⁋⭍", num));
			IL_021E:
			spr\u2514.ᜍ(xmlWriter, A_0);
			xmlWriter.Flush();
			this.ᜅ.\u1714().ᜀ(text, memoryStream, true, FileAttributes.Archive);
			this.ᜅ.ᜃ(text, RecordTableEnumerator.b("❅㡇㩉⁋❍㍏㍑⁓㽕㝗㑙獛⡝\u0e5f١䩣॥ᡧཀྵɫ᙭ᵯṱታ\u1975\u0a77\u1779ᵻ\u0a7d\uf37f꾁\ueb83\ue085\uee87\ue389\uef8b\ueb8d\uf48f\ufd91\uf793\ue395\uf597ﾙ\uf29b\uea9d躟톡풣풥춧쮩좫\uddad\ud8afힱ톳습햷횹銻캽\ua9bf듁ꯃ닅鳇ꯉ껋ꋍ뗏六곓믕듗", num));
			string text2 = this.ᜇ().GenerateRelationId();
			this.ᜇ()[text2] = new sprᦨ('/' + text, RecordTableEnumerator.b("⹅㱇㹉㱋瑍罏絑❓㕕し㽙ㅛ㽝\u135f䱡\u0b63ᙥ൧ѩᑫ\u036dᱯᑱ\u1b73ѵᕷ᭹ࡻൽ깿\ued81\uf683\ue185ꞇ\ue589\uea8b\ue88d憐\uf191\uf193튕\uf797蓮\ue99b\uf39d얟첡킣覥骧骩鲫颭龯삱톳\udab5\ud9b7캹햻톽꺿뇁곃꿅룇막\ue3cb뻍맏ꓑ믓ꋕ賗믙뻛닝藟", num));
			RelationsCollection relationsCollection = new RelationsCollection();
			string text3 = relationsCollection.GenerateRelationId();
			string text4 = A_1[A_0.Cache];
			relationsCollection[text3] = new sprᦨ('/' + text4, RecordTableEnumerator.b("⹅㱇㹉㱋瑍罏絑❓㕕し㽙ㅛ㽝\u135f䱡\u0b63ᙥ൧ѩᑫ\u036dᱯᑱ\u1b73ѵᕷ᭹ࡻൽ깿\ued81\uf683\ue185ꞇ\ue589\uea8b\ue88d憐\uf191\uf193튕\uf797蓮\ue99b\uf39d얟첡킣覥骧骩鲫颭龯삱톳\udab5\ud9b7캹햻톽꺿뇁곃꿅룇막\ue3cb뻍맏ꓑ믓ꋕ鯗믙뿛뛝藟ꛡ臣胥臧蓩藫髭駯鷱髳", num));
			this.ᜅ.ᜀ(text, relationsCollection);
			return;
		}
		}
	}

	// Token: 0x06003944 RID: 14660 RVA: 0x001FF7C8 File Offset: 0x001FE7C8
	private void ᜃ()
	{
		int num = 14;
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0021:
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						num2 = 4;
						continue;
					case 1:
						return;
					case 2:
					{
						string text = this.ᜄ.ᜇ();
						int num3 = text.LastIndexOf('/');
						string text2 = text.Insert(num3, '/' + RecordTableEnumerator.b("\u1b43㑅ⵇ♉㽋", num)) + RecordTableEnumerator.b("橃㑅ⵇ♉㽋", num);
						MemoryStream memoryStream = new MemoryStream();
						StreamWriter streamWriter = new StreamWriter(memoryStream);
						XmlWriter xmlWriter = UtilityMethods.ᜀ(streamWriter);
						spr\u1B7A spr_u1B7A = this.ᜅ.ᜍ();
						spr_u1B7A.ᜁ(xmlWriter, this.ᜊ);
						xmlWriter.Flush();
						streamWriter.Flush();
						this.ᜅ.\u1714().ᜀ(text2, memoryStream, true, FileAttributes.Archive);
						num2 = 1;
						continue;
					}
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0021;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 4:
						if (this.ᜊ.Count > 0)
						{
							num2 = 2;
							continue;
						}
						return;
					}
					if (this.ᜊ == null)
					{
						return;
					}
					num2 = 0;
				}
			}
			return;
		}
	}

	// Token: 0x06003945 RID: 14661 RVA: 0x001FF938 File Offset: 0x001FE938
	private void ᜂ(XlsWorksheetBase A_0)
	{
		int num = 5;
		int num2 = 11;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_01B4;
			case 1:
				this.ᜊ.Remove(this.ᜐ);
				this.ᜐ = null;
				num2 = 5;
				continue;
			case 2:
				if (A_0 is IWorksheet)
				{
					num2 = 9;
					continue;
				}
				goto IL_01D9;
			case 3:
				if (!A_0.UnknownVmlShapes)
				{
					num2 = 7;
					continue;
				}
				goto IL_01D9;
			case 4:
			{
				int count;
				if (count == 0)
				{
					num2 = 6;
					continue;
				}
				goto IL_01D9;
			}
			case 5:
				goto IL_0191;
			case 6:
				num2 = 2;
				continue;
			case 7:
				num2 = 13;
				continue;
			case 8:
				goto IL_0070;
			case 9:
				num2 = 3;
				continue;
			case 10:
				if (true)
				{
				}
				num2 = 15;
				continue;
			case 12:
				if (A_0.UnknownVmlShapes)
				{
					num2 = 17;
					continue;
				}
				return;
			case 13:
				if (this.ᜐ != null)
				{
					num2 = 0;
					continue;
				}
				return;
			case 14:
				if (!this.ᜁ(A_0))
				{
					num2 = 10;
					continue;
				}
				return;
			case 15:
				if (this.ᜐ != null)
				{
					num2 = 1;
					continue;
				}
				return;
			case 16:
				goto IL_0075;
			case 17:
				goto IL_013B;
			case 18:
			{
				int count;
				if (count == 0)
				{
					num2 = 16;
					continue;
				}
				goto IL_013B;
			}
			}
			if (A_0 == null)
			{
				num2 = 8;
				continue;
			}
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
				int count = A_0.Shapes.Count;
				num2 = 4;
				continue;
			}
			}
			IL_0075:
			num2 = 12;
			continue;
			IL_013B:
			this.ᜀ(A_0);
			num2 = 14;
			continue;
			IL_01D9:
			num2 = 18;
		}
		IL_0070:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠺唼娾⑀㝂", num));
		IL_0191:
		return;
		IL_01B4:
		this.ᜊ.Remove(this.ᜐ);
		this.ᜐ = null;
	}

	// Token: 0x06003946 RID: 14662 RVA: 0x001FFB64 File Offset: 0x001FEB64
	private bool ᜁ(XlsWorksheetBase A_0)
	{
		int num = 16;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return this.ᜀ(A_0, this.ᜇ(), this.ᜐ, RecordTableEnumerator.b("❅㡇㩉⁋❍㍏㍑⁓㽕㝗㑙獛⡝\u0e5f١䩣॥ᡧཀྵɫ᙭ᵯṱታ\u1975\u0a77\u1779ᵻ\u0a7d\uf37f꾁\ueb83\ue085\uee87\ue389\uef8b\ueb8d\uf48f\ufd91\uf793\ue395\uf597ﾙ\uf29b\uea9d躟욡횣장\udfa7쎩슫즭鮯쪱\ud9b3\udab5", num), RecordTableEnumerator.b("⹅㱇㹉㱋瑍罏絑❓㕕し㽙ㅛ㽝\u135f䱡\u0b63ᙥ൧ѩᑫ\u036dᱯᑱ\u1b73ѵᕷ᭹ࡻൽ깿\ued81\uf683\ue185ꞇ\ue589\uea8b\ue88d憐\uf191\uf193튕\uf797蓮\ue99b\uf39d얟첡킣覥骧骩鲫颭龯삱톳\udab5\ud9b7캹햻톽꺿뇁곃꿅룇막\ue3cb\uaacdꋏ돑ꏓ뿕뛗뷙", num));
	}

	// Token: 0x06003947 RID: 14663 RVA: 0x001FFBD8 File Offset: 0x001FEBD8
	public bool ᜀ(XlsWorksheetBase A_0, RelationsCollection A_1, string A_2, string A_3, string A_4)
	{
		int num = 12;
		int num2;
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
			switch (num2)
			{
			default:
				num2 = 11;
				break;
			}
			break;
		}
		for (;;)
		{
			XlsWorksheet xlsWorksheet;
			int num3;
			spr\u1D9B spr_u1D9B;
			int num4;
			string text;
			switch (num2)
			{
			case 0:
				return true;
			case 1:
				num3 = xlsWorksheet.AutoFilters.Count;
				goto IL_0236;
			case 2:
				num2 = 4;
				continue;
			case 3:
				goto IL_0090;
			case 4:
				num3 = 0;
				goto IL_0236;
			case 5:
				num2 = 6;
				continue;
			case 6:
				if (!spr\u1B7A.ᜀ(spr_u1D9B))
				{
					num2 = 7;
					continue;
				}
				goto IL_0095;
			case 7:
				return false;
			case 8:
				if (this.ᜋ.Count > 0)
				{
					num2 = 13;
					continue;
				}
				return true;
			case 9:
				if (this.ᜋ != null)
				{
					num2 = 14;
					continue;
				}
				return true;
			case 10:
				if (xlsWorksheet == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 1;
				continue;
			case 12:
				if (spr_u1D9B.Count - A_0.VmlShapesCount - num4 <= 0)
				{
					num2 = 5;
					continue;
				}
				goto IL_0095;
			case 13:
				this.ᜀ(this.ᜋ, text);
				num2 = 0;
				continue;
			case 14:
				num2 = 8;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			spr_u1D9B = A_0.InnerShapes;
			xlsWorksheet = A_0 as XlsWorksheet;
			if (true)
			{
			}
			num2 = 10;
			continue;
			IL_0095:
			MemoryStream memoryStream = new MemoryStream();
			StreamWriter streamWriter = new StreamWriter(memoryStream);
			XmlWriter xmlWriter = UtilityMethods.ᜀ(streamWriter);
			spr\u1B7A spr_u1B7A = this.ᜅ.ᜍ();
			spr_u1B7A.ᜀ(xmlWriter, spr_u1D9B, this);
			xmlWriter.Flush();
			streamWriter.Flush();
			memoryStream.Flush();
			text = this.ᜂ();
			this.ᜅ.\u1714().ᜀ(text, memoryStream, true, FileAttributes.Archive);
			string text2 = '/' + text;
			A_1[A_2] = new sprᦨ(text2, A_4);
			this.ᜅ.ᜡ()[text2] = A_3;
			num2 = 9;
			continue;
			IL_0236:
			num4 = num3;
			num2 = 12;
		}
		IL_0090:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅁⱃ⍅ⵇ㹉", num));
	}

	// Token: 0x06003948 RID: 14664 RVA: 0x001FFE50 File Offset: 0x001FEE50
	private void ᜀ(XlsWorksheetBase A_0)
	{
		int num = 5;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_006E:
			num2 = 2;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				num2 = 5;
				break;
			}
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return;
			case 1:
				this.ᜊ.Remove(this.ᜍ);
				this.ᜍ = null;
				num2 = 0;
				continue;
			case 2:
				goto IL_0077;
			case 3:
				if (!A_0.HasVmlShapes)
				{
					num2 = 6;
					continue;
				}
				goto IL_00F7;
			case 4:
				if (this.ᜍ != null)
				{
					num2 = 1;
					continue;
				}
				return;
			case 6:
				num2 = 4;
				continue;
			}
			if (A_0 == null)
			{
				goto IL_006E;
			}
			num2 = 3;
		}
		IL_0077:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䠺唼娾⑀㝂", num));
		IL_00F7:
		this.ᜅ.\u171A()[RecordTableEnumerator.b("䴺值匾", num)] = RecordTableEnumerator.b("娺䴼伾ⵀ⩂♄♆㵈≊≌ⅎ繐╒㭔㍖睘㑚ⵜ㩞འ᭢ࡤ୦ཨѪὬɮၰݲٴ婶ᙸᵺ᭼ᙾ\ue280\ue682\ue184\ue886\uea88ﺊ\ue08c\uea8eﾐ\ue792뮔\ue196\uf498\uf79a\ud99c\ued9e삠풢첤즦캨", num);
		spr\u1B7A spr_u1B7A = this.ᜅ.ᜍ();
		string text = this.ᜁ();
		RelationsCollection relationsCollection = new RelationsCollection();
		MemoryStream memoryStream = new MemoryStream();
		StreamWriter streamWriter = new StreamWriter(memoryStream);
		XmlWriter xmlWriter = UtilityMethods.ᜀ(streamWriter, true);
		spr_u1B7A.ᜀ(xmlWriter, A_0.InnerShapes, this, spr_u1B7A.ᜄ(), relationsCollection);
		streamWriter.Flush();
		memoryStream.Flush();
		this.ᜅ.\u1714().ᜀ(text, memoryStream, true, FileAttributes.Archive);
		this.ᜇ()[this.ᜍ] = new sprᦨ('/' + text, RecordTableEnumerator.b("区䤼䬾ㅀ祂橄框㩈⡊╌⩎㱐㉒♔祖㙘⭚㡜ㅞᥠ\u0e62।Ŧ٨ᥪl\u0e6eհr孴ᡶ\u0b78ᱺ剼ၾ\ue780\ue582\uec84\ue486\uec88쾊\ue28c\uec8e\ue490ﺒ\uf094練\ued98뒚꾜꾞醠関誤햦첨잪첬\udbae\ud8b0\udcb2\udbb4쒶톸튺춼첾\ueec0뗂\ua8c4ꯆ跈맊곌룎룐뷒닔", num));
		this.ᜀ(relationsCollection, text);
	}

	// Token: 0x06003949 RID: 14665 RVA: 0x00200024 File Offset: 0x001FF024
	internal void ᜀ(XlsWorksheetBase A_0, RelationsCollection A_1)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			XlsHeaderFooterShapeCollection xlsHeaderFooterShapeCollection;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 10;
					continue;
				case 2:
					goto IL_006F;
				case 3:
					if (this.ᜎ != null)
					{
						num2 = 8;
						continue;
					}
					return;
				case 4:
					goto IL_0074;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006F;
					default:
						if (false)
						{
						}
						if (A_1 == null)
						{
							num2 = 9;
							continue;
						}
						goto IL_012C;
					}
					break;
				case 6:
					goto IL_012A;
				case 7:
					goto IL_012C;
				case 8:
					A_1.Remove(this.ᜎ);
					num2 = 6;
					continue;
				case 9:
					A_1 = this.ᜇ();
					num2 = 7;
					continue;
				case 10:
					if (xlsHeaderFooterShapeCollection.Count == 0)
					{
						if (true)
						{
						}
						num2 = 4;
						continue;
					}
					goto IL_0165;
				case 11:
					if (xlsHeaderFooterShapeCollection != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_0074;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				xlsHeaderFooterShapeCollection = A_0.InnerHeaderFooterShapes;
				num2 = 5;
				continue;
				IL_0074:
				num2 = 3;
				continue;
				IL_012C:
				num2 = 11;
			}
			IL_006F:
			throw new ArgumentNullException(RecordTableEnumerator.b("あⵄ≆ⱈ㽊", num));
			IL_012A:
			return;
			IL_0165:
			this.ᜅ.\u171A()[RecordTableEnumerator.b("㕂⡄⭆", num)] = RecordTableEnumerator.b("≂㕄㝆╈≊⹌⹎═㩒㩔㥖癘ⵚ㍜㭞你\u0c62ᕤɦݨ፪l\u036eᝰᱲݴ\u1a76ᡸ\u0f7a\u0e7c剾\uee80\ue582\ue384\uee86\uea88\uee8a\ue98c\ue08e\uf290\ue692\uf894\uf296\uf798\uef9a뎜\ue99e철쾢\ue1a4햦좨\udcaa쒬솮횰", num);
			spr\u1B7A spr_u1B7A = this.ᜅ.ᜍ();
			string text = this.ᜁ();
			MemoryStream memoryStream = new MemoryStream();
			StreamWriter streamWriter = new StreamWriter(memoryStream);
			XmlWriter xmlWriter = UtilityMethods.ᜀ(streamWriter, true);
			spr_u1B7A.ᜀ(xmlWriter, xlsHeaderFooterShapeCollection, this, spr_u1B7A.ᜃ(), A_1);
			streamWriter.Flush();
			memoryStream.Flush();
			this.ᜅ.\u1714().ᜀ(text, memoryStream, true, FileAttributes.Archive);
			A_1[this.ᜎ] = new sprᦨ('/' + text, RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\ue886\uef88\ued8a\ue48c\uec8e\uf490힒杖\uf496\uec98\uf69a\uf89c\uf19e햠貢鞤鞦馨鶪芬\uddae풰\udfb2풴쎶킸풺펼첾\ua9c0ꫂ뗄듆\ue6c8뷊ꃌꏎ闐ꇒ듔ꃖ냘뗚뫜", num));
			this.ᜀ(this.ᜌ, text);
			return;
		}
		}
	}

	// Token: 0x0600394A RID: 14666 RVA: 0x0020025C File Offset: 0x001FF25C
	internal void ᜈ(string A_0)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
				{
					MemoryStream memoryStream = new MemoryStream();
					StreamWriter streamWriter = new StreamWriter(memoryStream);
					XmlWriter xmlWriter = UtilityMethods.ᜀ(streamWriter);
					this.ᜅ.ᜍ().ᜁ(xmlWriter, this.ᜊ);
					xmlWriter.Flush();
					streamWriter.Flush();
					memoryStream.Flush();
					int num3 = A_0.LastIndexOf('/');
					string text = A_0.Insert(num3, '/' + RecordTableEnumerator.b("ᵁ㙃⍅⑇㥉", num)) + RecordTableEnumerator.b("汁㙃⍅⑇㥉", num);
					this.ᜅ.\u1714().ᜀ(text, memoryStream, true, FileAttributes.Archive);
					num2 = 2;
					continue;
				}
				case 1:
					goto IL_00FE;
				case 2:
					goto IL_0136;
				case 4:
					if (this.ᜊ.Count > 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_0136;
				}
				if (this.ᜊ != null)
				{
					num2 = 1;
					continue;
				}
				goto IL_0136;
				IL_00FE:
				num2 = 4;
				continue;
				IL_0136:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00FE;
				default:
					goto IL_014C;
				}
			}
			IL_014C:
			if (false)
			{
			}
			return;
		}
		}
	}

	// Token: 0x0600394B RID: 14667 RVA: 0x002003BC File Offset: 0x001FF3BC
	internal void ᜀ(RelationsCollection A_0, string A_1)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			for (;;)
			{
				int num3;
				MemoryStream memoryStream;
				switch (num2)
				{
				case 0:
					if (A_1[0] == '/')
					{
						num2 = 6;
						continue;
					}
					goto IL_0134;
				case 1:
					goto IL_0134;
				case 2:
					if (A_0.Count > 0)
					{
						num2 = 8;
						continue;
					}
					return;
				case 3:
					if (A_0 != null)
					{
						num2 = 11;
						continue;
					}
					return;
				case 4:
					goto IL_01AE;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01D0;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						A_1 = UtilityMethods.ᜀ(A_1);
						num3--;
						num2 = 1;
						continue;
					}
					break;
				case 7:
					if (A_1.Length == 0)
					{
						num2 = 4;
						continue;
					}
					goto IL_01D0;
				case 8:
				{
					memoryStream = new MemoryStream();
					StreamWriter streamWriter = new StreamWriter(memoryStream);
					XmlWriter xmlWriter = UtilityMethods.ᜀ(streamWriter);
					this.ᜅ.ᜍ().ᜁ(xmlWriter, A_0);
					xmlWriter.Flush();
					streamWriter.Flush();
					memoryStream.Flush();
					num3 = A_1.LastIndexOf('/');
					num2 = 0;
					continue;
				}
				case 9:
					num2 = 7;
					continue;
				case 10:
					goto IL_018C;
				case 11:
					num2 = 2;
					continue;
				}
				if (A_1 != null)
				{
					num2 = 9;
					continue;
				}
				break;
				IL_0134:
				string text = A_1.Insert(num3, '/' + RecordTableEnumerator.b("改主嬽ⰿㅁ", num)) + RecordTableEnumerator.b("ᐹ主嬽ⰿㅁ", num);
				this.ᜅ.\u1714().ᜀ(text, memoryStream, true, FileAttributes.Archive);
				num2 = 10;
				continue;
				IL_01D0:
				num2 = 3;
			}
			IL_012D:
			throw new ArgumentOutOfRangeException(A_1);
			IL_018C:
			return;
			IL_01AE:
			goto IL_012D;
		}
		}
	}

	// Token: 0x0600394C RID: 14668 RVA: 0x002005BC File Offset: 0x001FF5BC
	private void ᜀ(XlsWorksheet A_0)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					XlsCommentsCollection innerComments;
					if (innerComments.Count == 0)
					{
						num2 = 4;
						continue;
					}
					goto IL_00CF;
				}
				case 1:
				{
					XlsCommentsCollection innerComments;
					if (innerComments != null)
					{
						if (true)
						{
						}
						num2 = 2;
						continue;
					}
					return;
				}
				case 2:
					num2 = 0;
					continue;
				case 3:
					goto IL_004D;
				case 4:
					return;
				}
				IL_0041:
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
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
					XlsCommentsCollection innerComments = A_0.InnerComments;
					num2 = 1;
					continue;
				}
				}
				goto IL_0041;
			}
			IL_004D:
			throw new ArgumentNullException(RecordTableEnumerator.b("㉀⭂⁄≆㵈", num));
			IL_00CF:
			string text = this.ᜀ();
			MemoryStream memoryStream = new MemoryStream();
			StreamWriter streamWriter = new StreamWriter(memoryStream);
			XmlWriter xmlWriter = UtilityMethods.ᜀ(streamWriter);
			spr\u1B7A spr_u1B7A = this.ᜅ.ᜍ();
			spr_u1B7A.ᜎ(xmlWriter, A_0);
			xmlWriter.Flush();
			streamWriter.Flush();
			memoryStream.Flush();
			this.ᜅ.\u1714().ᜀ(text, memoryStream, true, FileAttributes.Archive);
			this.ᜇ()[this.ᜏ] = new sprᦨ('/' + text, RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\uea84\ue186\uef88\ue28a\uee8c\uea8e햐ﲒ\uf694\ue296\uf498ﺚ\uf39c\ueb9e躠醢閤鞦龨蒪\udfac쪮\uddb0튲솴\udeb6횸햺캼ힾ\ua8c0돂뛄\ue8c6\uaac8\ua4caꃌꋎ듐뷒ꇔꓖ", num));
			this.ᜅ.ᜡ()['/' + text] = RecordTableEnumerator.b("\u2040㍂㕄⭆⁈⡊ⱌ㭎㡐㱒㭔硖⽘㕚㥜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ偼ၾ\ue780\ue582\uec84\ue486\uec88\uef8a\ue28c\uec8e\ue490ﺒ\uf094練\ued98떚\uee9c\uef9e펠욢쒤쎦\udaa8쎪좬쪮얰\udeb2\ud9b4馶\udab8풺킼튾꓀귂뇄듆\ue2c8돊ꃌꏎ", num);
			return;
		}
		}
	}

	// Token: 0x0600394D RID: 14669 RVA: 0x00200750 File Offset: 0x001FF750
	private string ᜂ()
	{
		int num = 13;
		string text;
		for (;;)
		{
			sprវ sprវ = this.ᜅ;
			int num2;
			sprវ.ᜂ(num2 = sprវ.ᜤ() + 1);
			int num3 = num2;
			text = string.Format(RecordTableEnumerator.b("㭂⥄框ⵈ㥊ⱌ㡎㡐㵒㉔\u2456癘㽚⽜㹞ᙠ\u0a62\u0b64fቨ孪\u106c䅮॰Ṳᥴ", num), num3);
			if (this.ᜅ.\u1714().ᜆ(text) == -1)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0066;
				}
			}
		}
		IL_0066:
		if (false)
		{
		}
		if (true)
		{
		}
		return text;
	}

	// Token: 0x0600394E RID: 14670 RVA: 0x002007DC File Offset: 0x001FF7DC
	private string ᜁ()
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
		sprវ sprវ = this.ᜅ;
		int num2;
		sprវ.ᜄ(num2 = sprវ.\u1715() + 1);
		int num3 = num2;
		return string.Format(RecordTableEnumerator.b("㥀⽂橄⍆㭈⩊㩌♎㽐㑒♔硖⽘㙚ㅜ᭞፠ɢቤ\u0e66ݨ౪ᙬ彮\u0c70嵲ʹ\u1a76ᕸ", num), num3);
	}

	// Token: 0x0600394F RID: 14671 RVA: 0x00200854 File Offset: 0x001FF854
	private string ᜀ()
	{
		int num = 13;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		sprវ sprវ = this.ᜅ;
		int num2;
		sprវ.ᜁ(num2 = sprវ.ᜐ() + 1);
		int num3 = num2;
		return string.Format(RecordTableEnumerator.b("㭂⥄框⩈⑊⁌≎㑐㵒⅔\u2456≘歚⁜煞ᥠ\u0e62।", num), num3);
	}

	// Token: 0x06003950 RID: 14672 RVA: 0x002008CC File Offset: 0x001FF8CC
	internal void ᜀ(XmlWriter A_0, XlsWorksheet A_1)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 9;
			for (;;)
			{
				int num3;
				int num4;
				switch (num2)
				{
				case 0:
					return;
				case 1:
					goto IL_0072;
				case 2:
				{
					IListObjects listObjects;
					if (listObjects == null)
					{
						num2 = 10;
						continue;
					}
					num2 = 4;
					continue;
				}
				case 3:
					goto IL_00D8;
				case 4:
				{
					IListObjects listObjects;
					num3 = listObjects.Count;
					goto IL_0170;
				}
				case 5:
					num3 = 0;
					goto IL_0170;
				case 6:
					goto IL_00D8;
				case 7:
					goto IL_00F4;
				case 8:
				{
					if (num4 == 0)
					{
						num2 = 0;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("䠻弽∿⹁⅃ᙅ⥇㡉㡋㵍", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("弻儽㔿ⱁぃ", num), num4.ToString());
					int num5 = 0;
					num2 = 3;
					continue;
				}
				case 10:
					num2 = 5;
					continue;
				case 11:
				{
					int num5;
					if (num5 >= num4)
					{
						num2 = 7;
						continue;
					}
					IListObjects listObjects;
					IListObject listObject = listObjects[num5];
					string text = this.ᜀ(listObject);
					A_0.WriteStartElement(RecordTableEnumerator.b("䠻弽∿⹁⅃ᙅ⥇㡉㡋", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("唻娽", num), RecordTableEnumerator.b("吻䨽㐿㉁繃楅杇㥉⽋♍㕏㽑㕓╕癗㕙ⱛ㭝\u0e5f\u1a61\u0963\u0a65\u0e67թṫ\u036dᅯٱݳ塵\u1777ࡹ᭻兽\uef7f\ue481\ue283\uef85\ueb87\uef89좋\ue18d\uf38f\ue791煉\uf395\uf697\uee99뎛겝邟銡銣覥\udaa7쾩삫쾭쒯\udbb1\udbb3\ud8b5쮷특햻캽뎿", num), text);
					A_0.WriteEndElement();
					num5++;
					num2 = 6;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0072;
				default:
				{
					if (false)
					{
					}
					IListObjects listObjects = A_1.InnerListObjects;
					num2 = 2;
					continue;
				}
				}
				IL_00D8:
				num2 = 11;
				continue;
				IL_0170:
				num4 = num3;
				num2 = 8;
			}
			IL_0072:
			throw new ArgumentNullException(RecordTableEnumerator.b("䬻䰽⤿㙁⅃㑅", num));
			IL_00F4:
			if (true)
			{
			}
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06003951 RID: 14673 RVA: 0x00200AB8 File Offset: 0x001FFAB8
	private string ᜀ(IListObject A_0)
	{
		int num = 14;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		string text = this.ᜅ.ᜀ(A_0);
		sprᦨ sprᦨ = new sprᦨ('/' + text, RecordTableEnumerator.b("ⱃ㉅㱇㩉癋慍罏⅑㝓㹕㵗㝙㵛ⵝ也ൡᑣ\u0365٧ቩūɭᙯᵱٳ᭵\u1977\u0e79\u0f7b偽\uef7f\uf081\ue383ꦅ\ue787\uec89\uea8b\ue78d\uf38f\uf791킓秊ﮗ\uef99\uf19bﮝ캟횡讣钥颧骩骫膭슯ힱ\ud8b3ힵ첷펹펻킽뎿\uaac1귃뛅믇\ue5c9룋꿍닏뻑뇓", num));
		return this.ᜇ().ᜀ(sprᦨ);
	}

	// Token: 0x06003952 RID: 14674 RVA: 0x00200B38 File Offset: 0x001FFB38
	internal void ᜀ(IWorksheet A_0, string A_1, string A_2)
	{
		switch (0)
		{
		default:
		{
			XmlReader xmlReader;
			string text;
			for (;;)
			{
				sprᦨ sprᦨ = this.ᜊ[A_1];
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00D8;
					case 1:
						goto IL_00B7;
					case 2:
						if (xmlReader.NodeType == XmlNodeType.Element)
						{
							num = 0;
							continue;
						}
						xmlReader.Read();
						num = 4;
						continue;
					case 3:
						if (sprᦨ == null)
						{
							num = 5;
							continue;
						}
						xmlReader = this.ᜅ.ᜂ(sprᦨ, A_2, out text);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num = 1;
							continue;
						}
						break;
					case 4:
						if (true)
						{
						}
						goto IL_00B7;
					case 5:
						goto IL_005B;
					}
					break;
					IL_00B7:
					num = 2;
				}
			}
			IL_005B:
			throw new XmlException();
			IL_00D8:
			sprᮜ sprᮜ = new sprᮜ();
			sprᮜ.ᜀ(xmlReader, A_0);
			this.ᜅ.ᜣ()[text] = null;
			return;
		}
		}
	}

	// Token: 0x06003953 RID: 14675 RVA: 0x00200C40 File Offset: 0x001FFC40
	internal void ᜀ(IWorksheet A_0, string A_1, RelationsCollection A_2)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			string text = null;
			PivotTableCollection pivotTables = A_0.PivotTables;
			IEnumerator enumerator = A_2.GetEnumerator();
			try
			{
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 1;
						continue;
					case 1:
						goto IL_015A;
					case 4:
					{
						KeyValuePair<string, sprᦨ> keyValuePair;
						if (keyValuePair.Value.ᜃ() == RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\uea84\ue186\uef88\ue28a\uee8c\uea8e햐ﲒ\uf694\ue296\uf498ﺚ\uf39c\ueb9e躠醢閤鞦龨蒪\udfac쪮\uddb0튲솴\udeb6횸햺캼ힾ\ua8c0돂뛄\ue8c6마ꋊ믌ꃎꗐ蟒듔뗖뗘뻚", num))
						{
							num2 = 6;
							continue;
						}
						break;
					}
					case 5:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 0;
							continue;
						}
						KeyValuePair<string, sprᦨ> keyValuePair = (KeyValuePair<string, sprᦨ>)enumerator.Current;
						num2 = 4;
						continue;
					}
					case 6:
					{
						KeyValuePair<string, sprᦨ> keyValuePair;
						XmlReader xmlReader = this.ᜅ.ᜂ(keyValuePair.Value, A_1, out text);
						XlsPivotCachesCollection pivotCaches = A_0.Workbook.PivotCaches;
						XlsPivotTable xlsPivotTable = new XlsPivotTable(((XlsWorksheet)A_0).AppImplementation, A_0);
						spr\u2005.ᜑ(xmlReader, xlsPivotTable);
						pivotTables.ᜁ(xlsPivotTable);
						this.ᜅ.ᜣ().Add(text, null);
						this.ᜊ.Remove(keyValuePair.Key);
						num2 = 2;
						continue;
					}
					}
					IL_00B1:
					num2 = 5;
					continue;
					goto IL_00B1;
				}
				IL_015A:;
			}
			finally
			{
				for (;;)
				{
					IL_018D:
					IDisposable disposable = enumerator as IDisposable;
					int num2 = 0;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01C0;
						default:
							if (false)
							{
							}
							switch (num2)
							{
							case 0:
								if (disposable != null)
								{
									num2 = 2;
									continue;
								}
								goto IL_01C0;
							case 1:
								goto IL_01BE;
							case 2:
								disposable.Dispose();
								num2 = 1;
								continue;
							}
							goto IL_018D;
						}
					}
				}
				IL_01BE:
				IL_01C0:;
			}
			return;
		}
		}
	}

	// Token: 0x06003954 RID: 14676 RVA: 0x00200E2C File Offset: 0x001FFE2C
	internal sprᡟ ᜀ(sprវ A_0)
	{
		if (true)
		{
		}
		sprᡟ sprᡟ;
		for (;;)
		{
			IL_0038:
			sprᡟ = (sprᡟ)base.MemberwiseClone();
			sprᡟ.ᜅ = A_0;
			int num = 0;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008B;
				default:
					if (false)
					{
					}
					switch (num)
					{
					case 0:
						if (this.ᜄ != null)
						{
							num = 1;
							continue;
						}
						goto IL_008B;
					case 1:
						sprᡟ.ᜄ = A_0.\u1714().ᜃ(this.ᜄ.ᜇ());
						num = 2;
						continue;
					case 2:
						goto IL_0089;
					}
					goto IL_0038;
				}
			}
		}
		IL_0089:
		IL_008B:
		sprᡟ.ᜊ = (RelationsCollection)sprἽ.ᜀ(this.ᜊ);
		sprᡟ.ᜋ = (RelationsCollection)sprἽ.ᜀ(this.ᜋ);
		sprᡟ.ᜌ = (RelationsCollection)sprἽ.ᜀ(this.ᜌ);
		byte[] array = new byte[this.ᜇ.Length];
		this.ᜇ.Position = 0L;
		this.ᜇ.Read(array, 0, array.Length);
		this.ᜇ.Position = 0L;
		sprᡟ.ᜇ = new MemoryStream(array);
		sprᡟ.ᜆ = (MemoryStream)sprἽ.ᜀ(this.ᜆ);
		sprᡟ.ᜑ = (MemoryStream)sprἽ.ᜀ(this.ᜑ);
		return sprᡟ;
	}

	// Token: 0x06003955 RID: 14677 RVA: 0x00200F88 File Offset: 0x001FFF88
	public void ᜄ()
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
		this.ᜄ = null;
		this.ᜇ = null;
		this.ᜆ = null;
		this.ᜅ.ᜟ();
		GC.SuppressFinalize(this);
	}

	// Token: 0x04001914 RID: 6420
	private const string ᜀ = "xl/drawings/vmlDrawing{0}.vml";

	// Token: 0x04001915 RID: 6421
	private const string ᜁ = "xl/comments{0}.xml";

	// Token: 0x04001916 RID: 6422
	private const string ᜂ = "xl/drawings/drawing{0}.xml";

	// Token: 0x04001917 RID: 6423
	private const string ᜃ = "vml";

	// Token: 0x04001918 RID: 6424
	private spr\u2570 ᜄ;

	// Token: 0x04001919 RID: 6425
	private sprវ ᜅ;

	// Token: 0x0400191A RID: 6426
	private MemoryStream ᜆ;

	// Token: 0x0400191B RID: 6427
	private MemoryStream ᜇ;

	// Token: 0x0400191C RID: 6428
	private string ᜈ;

	// Token: 0x0400191D RID: 6429
	private string ᜉ;

	// Token: 0x0400191E RID: 6430
	private RelationsCollection ᜊ;

	// Token: 0x0400191F RID: 6431
	private RelationsCollection ᜋ;

	// Token: 0x04001920 RID: 6432
	private RelationsCollection ᜌ;

	// Token: 0x04001921 RID: 6433
	private string ᜍ;

	// Token: 0x04001922 RID: 6434
	private string ᜎ;

	// Token: 0x04001923 RID: 6435
	private string ᜏ;

	// Token: 0x04001924 RID: 6436
	private string ᜐ;

	// Token: 0x04001925 RID: 6437
	private Stream ᜑ;

	// Token: 0x04001926 RID: 6438
	private Dictionary<string, RelationsCollection> \u1712;
}
