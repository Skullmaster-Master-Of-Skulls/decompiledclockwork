using System;
using System.Collections;

// Token: 0x02000776 RID: 1910
internal class spr\u17DD
{
	// Token: 0x060039B9 RID: 14777 RVA: 0x002EE378 File Offset: 0x002ED378
	public spr\u17DD()
	{
	}

	// Token: 0x060039BA RID: 14778 RVA: 0x002EE3A4 File Offset: 0x002ED3A4
	public spr\u17DD(string A_0)
	{
		this.ᜀ(A_0, spr\u17DD.LanguageID.English_American);
	}

	// Token: 0x060039BB RID: 14779 RVA: 0x002EE3DC File Offset: 0x002ED3DC
	public void ᜀ(string A_0, spr\u17DD.LanguageID A_1)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_003E;
			case 2:
				return;
			case 3:
				if (!this.ᜀ.ContainsKey(A_1))
				{
					num = 5;
					continue;
				}
				return;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003E;
				default:
					if (false)
					{
					}
					goto IL_0064;
				}
				break;
			case 5:
				this.ᜀ.Add(A_1, A_0);
				num = 2;
				continue;
			}
			if (!this.ᜁ.ContainsKey(A_0))
			{
				num = 1;
				continue;
			}
			goto IL_0064;
			IL_003E:
			if (true)
			{
			}
			this.ᜁ.Add(A_0, A_0);
			num = 4;
			continue;
			IL_0064:
			num = 3;
		}
	}

	// Token: 0x060039BC RID: 14780 RVA: 0x002EE4B8 File Offset: 0x002ED4B8
	public bool ᜀ(string A_0)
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
		return this.ᜁ.ContainsKey(A_0);
	}

	// Token: 0x060039BD RID: 14781 RVA: 0x002EE500 File Offset: 0x002ED500
	public string[] ᜁ()
	{
		switch (0)
		{
		default:
		{
			string[] array = new string[this.ᜁ.Keys.Count];
			int num = 0;
			IEnumerator enumerator = this.ᜁ.Keys.GetEnumerator();
			try
			{
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0091;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 3:
						goto IL_00C1;
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							goto IL_0091;
						}
						string text = (string)enumerator.Current;
						array[num++] = text;
						num2 = 2;
						continue;
					}
					}
					IL_0080:
					num2 = 4;
					continue;
					goto IL_0080;
					IL_0091:
					num2 = 0;
				}
				IL_00C1:;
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
								num2 = 1;
								continue;
							}
							goto IL_010A;
						case 1:
							disposable.Dispose();
							num2 = 2;
							continue;
						case 2:
							goto IL_0108;
						}
						break;
					}
				}
				IL_0108:
				IL_010A:;
			}
			if (true)
			{
			}
			return array;
		}
		}
	}

	// Token: 0x060039BE RID: 14782 RVA: 0x002EE63C File Offset: 0x002ED63C
	public string ᜂ()
	{
		switch (0)
		{
		default:
		{
			string text = string.Empty;
			IEnumerator enumerator = this.ᜀ.Keys.GetEnumerator();
			string text2;
			try
			{
				int num = 8;
				for (;;)
				{
					spr\u17DD.LanguageID languageID;
					switch (num)
					{
					case 0:
						goto IL_021A;
					case 1:
						num = 5;
						continue;
					case 2:
						if (languageID != spr\u17DD.LanguageID.English_British)
						{
							num = 6;
							continue;
						}
						goto IL_0088;
					case 3:
						if (!enumerator.MoveNext())
						{
							num = 9;
							continue;
						}
						languageID = (spr\u17DD.LanguageID)enumerator.Current;
						num = 15;
						continue;
					case 4:
						goto IL_0088;
					case 5:
						if (languageID != spr\u17DD.LanguageID.English_Australian)
						{
							num = 16;
							continue;
						}
						goto IL_0088;
					case 6:
						num = 14;
						continue;
					case 7:
						goto IL_01E6;
					case 9:
						num = 0;
						continue;
					case 10:
						if (languageID == spr\u17DD.LanguageID.English_NewZealand)
						{
							num = 4;
							continue;
						}
						break;
					case 11:
						goto IL_00A8;
					case 12:
						num = 10;
						continue;
					case 13:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							text = (string)this.ᜀ[languageID];
							break;
						}
						num = 7;
						continue;
					case 14:
						if (languageID != spr\u17DD.LanguageID.English_Canadian)
						{
							num = 12;
							continue;
						}
						goto IL_0088;
					case 15:
						if (text == string.Empty)
						{
							num = 13;
							continue;
						}
						goto IL_01E6;
					case 16:
						num = 2;
						continue;
					case 17:
						if (languageID != spr\u17DD.LanguageID.English_American)
						{
							num = 1;
							continue;
						}
						goto IL_0088;
					}
					goto IL_0083;
					IL_0088:
					text2 = (string)this.ᜀ[languageID];
					num = 11;
					continue;
					IL_0116:
					num = 3;
					continue;
					IL_0083:
					goto IL_0116;
					IL_01E6:
					num = 17;
				}
				IL_00A8:
				goto IL_0267;
				IL_021A:
				return text;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (disposable != null)
							{
								num = 2;
								continue;
							}
							goto IL_0266;
						case 1:
							goto IL_0264;
						case 2:
							disposable.Dispose();
							num = 1;
							continue;
						}
						break;
					}
				}
				IL_0264:
				IL_0266:;
			}
			IL_0267:
			if (true)
			{
			}
			return text2;
		}
		}
	}

	// Token: 0x060039BF RID: 14783 RVA: 0x002EE8E0 File Offset: 0x002ED8E0
	public virtual int ᜀ()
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
		return this.GetHashCode();
	}

	// Token: 0x060039C0 RID: 14784 RVA: 0x002EE924 File Offset: 0x002ED924
	public static bool ᜁ(spr\u17DD A_0, string A_1)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				return true;
			case 2:
				if (A_1 == null)
				{
					goto IL_0042;
				}
				return false;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0042;
				default:
					goto IL_0062;
				}
				break;
			}
			if (A_0 != null)
			{
				if (true)
				{
				}
				num = 3;
				continue;
			}
			num = 2;
			continue;
			IL_0042:
			num = 1;
		}
		return true;
		IL_0062:
		if (false)
		{
		}
		return A_0.Equals(A_1);
	}

	// Token: 0x060039C1 RID: 14785 RVA: 0x002EE9AC File Offset: 0x002ED9AC
	public static bool ᜁ(string A_0, spr\u17DD A_1)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return true;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0042;
				default:
					goto IL_0062;
				}
				break;
			case 3:
				if (A_0 == null)
				{
					goto IL_0042;
				}
				return false;
			}
			if (A_1 != null)
			{
				if (true)
				{
				}
				num = 2;
				continue;
			}
			num = 3;
			continue;
			IL_0042:
			num = 0;
		}
		return true;
		IL_0062:
		if (false)
		{
		}
		return A_1.Equals(A_0);
	}

	// Token: 0x060039C2 RID: 14786 RVA: 0x002EEA34 File Offset: 0x002EDA34
	public static bool ᜀ(spr\u17DD A_0, string A_1)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_1 == null)
				{
					goto IL_003A;
				}
				return true;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003A;
				default:
					goto IL_0062;
				}
				break;
			case 3:
				return false;
			}
			if (A_0 != null)
			{
				num = 1;
				continue;
			}
			num = 0;
			continue;
			IL_003A:
			if (true)
			{
			}
			num = 3;
		}
		return false;
		IL_0062:
		if (false)
		{
		}
		return !A_0.Equals(A_1);
	}

	// Token: 0x060039C3 RID: 14787 RVA: 0x002EEAC0 File Offset: 0x002EDAC0
	public static bool ᜀ(string A_0, spr\u17DD A_1)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				return false;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0042;
				default:
					goto IL_0062;
				}
				break;
			case 3:
				if (A_0 == null)
				{
					goto IL_0042;
				}
				return true;
			}
			if (true)
			{
			}
			if (A_1 != null)
			{
				num = 2;
				continue;
			}
			num = 3;
			continue;
			IL_0042:
			num = 1;
		}
		return false;
		IL_0062:
		if (false)
		{
		}
		return !A_1.Equals(A_0);
	}

	// Token: 0x060039C4 RID: 14788 RVA: 0x002EEB4C File Offset: 0x002EDB4C
	public virtual bool ᜀ(object A_0)
	{
		string text = A_0 as string;
		if (text != null)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0022;
				}
			}
			IL_0022:
			if (false)
			{
			}
			if (true)
			{
			}
			return this.ᜀ(text);
		}
		return object.ReferenceEquals(this, A_0);
	}

	// Token: 0x04002AC6 RID: 10950
	private Hashtable ᜀ = new Hashtable();

	// Token: 0x04002AC7 RID: 10951
	private Hashtable ᜁ = new Hashtable();

	// Token: 0x02000777 RID: 1911
	internal enum LanguageID
	{
		// Token: 0x04002AC9 RID: 10953
		English_American = 1033,
		// Token: 0x04002ACA RID: 10954
		English_British = 2057,
		// Token: 0x04002ACB RID: 10955
		English_Australian = 3081,
		// Token: 0x04002ACC RID: 10956
		English_Canadian = 4105,
		// Token: 0x04002ACD RID: 10957
		English_NewZealand = 5129
	}
}
