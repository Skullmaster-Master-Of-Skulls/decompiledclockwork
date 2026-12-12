using System;
using System.Collections;
using System.Data;
using System.IO;
using System.Text;
using Spire.DataExport.CollectionEditors;
using Spire.DataExport.Common;
using Spire.DataExport.DBF;
using Spire.DataExport.ResourceMgr;

// Token: 0x02000090 RID: 144
internal class spr\u2603 : spr\u21B2
{
	// Token: 0x0600046A RID: 1130 RVA: 0x0002A63C File Offset: 0x0002963C
	public spr\u2603(ExportBase A_0, Stream A_1, TextWriter A_2)
		: base(A_0, A_1, A_2)
	{
	}

	// Token: 0x0600046B RID: 1131 RVA: 0x0002A668 File Offset: 0x00029668
	protected override void ᜀ(bool A_0)
	{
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
			if (this.ᜅ)
			{
				return;
			}
			break;
		}
		try
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜇ.Clear();
					num = 2;
					continue;
				case 2:
					goto IL_007A;
				case 3:
					goto IL_0089;
				}
				if (A_0)
				{
					num = 0;
					continue;
				}
				IL_007A:
				this.ᜅ = true;
				num = 3;
			}
			IL_0089:;
		}
		finally
		{
			base.Dispose(A_0);
		}
	}

	// Token: 0x0600046C RID: 1132 RVA: 0x0002A718 File Offset: 0x00029718
	private void ᜀ(byte[] A_0)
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
		base.ᜍ().Write(A_0, 0, A_0.Length);
	}

	// Token: 0x0600046D RID: 1133 RVA: 0x0002A764 File Offset: 0x00029764
	public void ᜀ(sprỚ A_0)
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
		this.ᜋ |= A_0.ᜂ == 77;
		this.ᜇ.Add(A_0);
	}

	// Token: 0x0600046E RID: 1134 RVA: 0x0002A7C4 File Offset: 0x000297C4
	public void ᜀ()
	{
		int num;
		IEnumerator enumerator2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			IL_03F3:
			try
			{
				num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_0155;
					case 3:
					{
						IEnumerator enumerator;
						if (!enumerator.MoveNext())
						{
							num = 4;
							continue;
						}
						sprỚ sprỚ = (sprỚ)enumerator.Current;
						this.ᜆ.ᜆ += (int)sprỚ.ᜄ;
						num = 2;
						continue;
					}
					case 4:
						num = 1;
						continue;
					}
					IL_00FF:
					num = 3;
					continue;
					goto IL_00FF;
				}
				IL_0155:
				goto IL_009D;
			}
			finally
			{
				for (;;)
				{
					IEnumerator enumerator;
					IDisposable disposable = enumerator as IDisposable;
					num = 0;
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
							goto IL_01A2;
						case 1:
							goto IL_01A0;
						case 2:
							disposable.Dispose();
							num = 1;
							continue;
						}
						break;
					}
				}
				IL_01A0:
				IL_01A2:;
			}
			goto IL_01A3;
			IL_009D:
			byte[] array = this.ᜆ.ᜀ();
			base.ᜍ().Write(array, 0, array.Length);
			enumerator2 = this.ᜇ.GetEnumerator();
			num = 4;
			break;
		}
		case 1:
			goto IL_0020;
		default:
			goto IL_0020;
		}
		DateTime today;
		for (;;)
		{
			IL_0036:
			switch (num)
			{
			case 0:
				if (base.ᜎ() is DBFExport)
				{
					num = 6;
					continue;
				}
				goto IL_02C0;
			case 1:
				if (base.ᜍ() is FileStream)
				{
					num = 8;
					continue;
				}
				goto IL_02C0;
			case 2:
				goto IL_03F3;
			case 3:
				goto IL_0364;
			case 4:
				try
				{
					num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							num = 1;
							continue;
						case 1:
							goto IL_0248;
						case 4:
						{
							if (!enumerator2.MoveNext())
							{
								num = 0;
								continue;
							}
							sprỚ sprỚ2 = (sprỚ)enumerator2.Current;
							byte[] array = sprỚ2.ᜀ();
							base.ᜍ().Write(array, 0, array.Length);
							num = 2;
							continue;
						}
						}
						IL_0222:
						num = 4;
						continue;
						goto IL_0222;
					}
					IL_0248:
					goto IL_03F8;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable2 = enumerator2 as IDisposable;
						num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								disposable2.Dispose();
								num = 2;
								continue;
							case 1:
								if (disposable2 != null)
								{
									num = 0;
									continue;
								}
								goto IL_0295;
							case 2:
								goto IL_0293;
							}
							break;
						}
					}
					IL_0293:
					IL_0295:;
				}
				goto IL_0296;
			case 5:
				goto IL_0364;
			case 6:
				goto IL_0296;
			case 7:
				this.ᜆ.ᜀ = 131;
				this.ᜈ = new FileStream((base.ᜎ() as DBFExport).DbtFileName, FileMode.Create);
				this.ᜉ = new byte[512];
				Array.Clear(this.ᜉ, 0, this.ᜉ.Length);
				this.ᜈ.Write(this.ᜉ, 0, this.ᜉ.Length);
				this.ᜊ = 1;
				if (true)
				{
				}
				num = 3;
				continue;
			case 8:
				goto IL_02BB;
			case 9:
				if (this.ᜋ)
				{
					num = 7;
					continue;
				}
				goto IL_02C0;
			}
			goto IL_0065;
			IL_0296:
			num = 1;
			continue;
			IL_02C0:
			this.ᜆ.ᜀ = 3;
			num = 5;
			continue;
			IL_0364:
			this.ᜆ.ᜁ = Convert.ToByte(today.Year.ToString().Substring(2));
			this.ᜆ.ᜂ = (byte)today.Month;
			this.ᜆ.ᜃ = (byte)today.Day;
			this.ᜆ.ᜅ = (ushort)((this.ᜇ.Count + 1) * 32 + 1);
			this.ᜆ.ᜆ = 1;
			IEnumerator enumerator = this.ᜇ.GetEnumerator();
			num = 2;
		}
		IL_02BB:
		goto IL_01A3;
		IL_03F8:
		base.ᜍ().Write(new byte[] { 13 }, 0, 1);
		return;
		IL_0020:
		if (false)
		{
		}
		switch (0)
		{
		}
		IL_0065:
		this.ᜆ.ᜂ();
		today = DateTime.Today;
		num = 0;
		goto IL_0036;
		IL_01A3:
		num = 9;
		goto IL_0036;
	}

	// Token: 0x0600046F RID: 1135 RVA: 0x0002AC04 File Offset: 0x00029C04
	public void ᜂ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 2:
			{
				if (true)
				{
				}
				this.ᜈ.Seek(0L, SeekOrigin.Begin);
				byte[] bytes = BitConverter.GetBytes(this.ᜊ);
				this.ᜈ.Write(bytes, 0, bytes.Length);
				this.ᜈ.Close();
				num = 0;
				continue;
			}
			}
			IL_001C:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_001C;
			default:
				if (false)
				{
				}
				if (this.ᜈ == null)
				{
					return;
				}
				num = 2;
				break;
			}
		}
	}

	// Token: 0x06000470 RID: 1136 RVA: 0x0002ACB0 File Offset: 0x00029CB0
	private byte[] ᜀ(int A_0)
	{
		byte[] array;
		for (;;)
		{
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				IL_0061:
				int num;
				if (num >= array.Length)
				{
					num2 = 0;
				}
				else
				{
					array[num] = 32;
					num++;
					num2 = 3;
				}
				break;
			}
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				array = new byte[A_0];
				int num = 0;
				num2 = 2;
				break;
			}
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return array;
				case 1:
					goto IL_0061;
				case 2:
					goto IL_0059;
				case 3:
					goto IL_0059;
				}
				break;
				IL_0059:
				num2 = 1;
			}
		}
		return array;
	}

	// Token: 0x06000471 RID: 1137 RVA: 0x0002AD44 File Offset: 0x00029D44
	public void ᜀ(int A_0, string A_1)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 16;
			byte[] array2;
			byte[] array;
			string text;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 9;
					continue;
				case 1:
					array = this.ᜀ(array2.Length);
					num2 = 6;
					continue;
				case 2:
				{
					array2 = BitConverter.GetBytes(32);
					base.ᜍ().Write(array2, 0, 1);
					long position = base.ᜍ().Position;
					base.ᜍ().Position = 4L;
					array2 = new byte[4];
					base.ᜍ().Read(array2, 0, 4);
					int num3 = BitConverter.ToInt32(array2, 0);
					num3++;
					base.ᜍ().Position = 4L;
					array2 = BitConverter.GetBytes(num3);
					base.ᜍ().Write(array2, 0, array2.Length);
					base.ᜍ().Position = position;
					num2 = 19;
					continue;
				}
				case 3:
					if (array2.Length > array.Length)
					{
						num2 = 8;
						continue;
					}
					Array.Copy(array2, 0, array, array.Length - array2.Length, array2.Length);
					num2 = 32;
					continue;
				case 4:
				{
					byte b;
					switch (b)
					{
					case 76:
						num2 = 31;
						continue;
					case 77:
						goto IL_02C6;
					case 78:
					{
						if (true)
						{
						}
						ASCIIEncoding asciiencoding;
						array2 = asciiencoding.GetBytes(A_1);
						num2 = 3;
						continue;
					}
					default:
						num2 = 0;
						continue;
					}
					break;
				}
				case 5:
					goto IL_02C6;
				case 6:
					goto IL_0492;
				case 7:
					num2 = 4;
					continue;
				case 8:
					goto IL_028E;
				case 9:
					goto IL_02C6;
				case 10:
					num2 = 33;
					continue;
				case 11:
				{
					if (this.ᜇ[A_0] == null)
					{
						num2 = 28;
						continue;
					}
					array2 = null;
					ASCIIEncoding asciiencoding = new ASCIIEncoding();
					array = this.ᜀ((int)(this.ᜇ[A_0] as sprỚ).ᜄ);
					num2 = 21;
					continue;
				}
				case 12:
					if (array2.Length > array.Length)
					{
						num2 = 1;
						continue;
					}
					goto IL_0492;
				case 13:
					if (A_1.ToUpper().IndexOf(HyperlinksCollectionEditor.b("洪氬挮戰瘲", num).ToUpper()) > -1)
					{
						num2 = 26;
						continue;
					}
					array[0] = 32;
					num2 = 25;
					continue;
				case 14:
					if (A_0 == 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_0558;
				case 15:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0478;
					default:
						if (false)
						{
						}
						goto IL_02C6;
					}
					break;
				case 17:
					if ((this.ᜇ[A_0] as sprỚ).ᜂ == 67)
					{
						num2 = 27;
						continue;
					}
					goto IL_05E2;
				case 18:
					if (array2.Length > 255)
					{
						num2 = 22;
						continue;
					}
					num2 = 12;
					continue;
				case 19:
					goto IL_0558;
				case 20:
				{
					byte b;
					switch (b)
					{
					case 67:
						array2 = (base.ᜎ() as TextExport).CurrentEncoding.GetBytes(A_1);
						num2 = 18;
						continue;
					case 68:
						try
						{
							A_1 = DateTime.Parse(A_1).ToString(HyperlinksCollectionEditor.b("刪听嘮䠰縲破匶崸", num));
							ASCIIEncoding asciiencoding;
							array = asciiencoding.GetBytes(A_1);
							goto IL_02C6;
						}
						catch
						{
							array = new byte[8];
							for (int i = 0; i < array.Length; i++)
							{
								array[i] = 32;
							}
							goto IL_02C6;
						}
						goto IL_0501;
					default:
						num2 = 7;
						continue;
					}
					break;
				}
				case 21:
					if (A_1.Length > 0)
					{
						num2 = 29;
						continue;
					}
					goto IL_02C6;
				case 22:
					array = this.ᜀ(255);
					Array.Copy(array2, array, 255);
					num2 = 30;
					continue;
				case 23:
					array[0] = 84;
					num2 = 5;
					continue;
				case 24:
					goto IL_035B;
				case 25:
					goto IL_02C6;
				case 26:
					goto IL_0478;
				case 27:
					goto IL_0591;
				case 28:
					goto IL_052A;
				case 29:
				{
					byte b = (this.ᜇ[A_0] as sprỚ).ᜂ;
					num2 = 20;
					continue;
				}
				case 30:
					goto IL_02C6;
				case 31:
					if (A_1.ToUpper().IndexOf(HyperlinksCollectionEditor.b("缪缬種琰", num).ToUpper()) > -1)
					{
						num2 = 23;
						continue;
					}
					num2 = 13;
					continue;
				case 32:
					goto IL_02C6;
				case 33:
					if (A_0 >= this.ᜇ.Count)
					{
						num2 = 24;
						continue;
					}
					goto IL_0501;
				case 34:
					goto IL_02C6;
				}
				if (A_0 >= 0)
				{
					num2 = 10;
					continue;
				}
				goto IL_0596;
				IL_02C6:
				num2 = 14;
				continue;
				IL_0478:
				array[0] = 70;
				num2 = 15;
				continue;
				IL_0492:
				Array.Copy(array2, array, array2.Length);
				num2 = 34;
				continue;
				IL_0501:
				num2 = 11;
				continue;
				IL_0558:
				text = string.Empty;
				num2 = 17;
			}
			IL_028E:
			throw new Exception(string.Format(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("堪稬崮帰崲刴猶尸堺吼刾\u2040⽂ᙄ⹆㍈⹊", num)), array2.Length));
			IL_035B:
			goto IL_0596;
			IL_052A:
			throw new ArgumentNullException(HyperlinksCollectionEditor.b("☪✬欮匰唲瀴伶䤸吺似䬾ᙀㅂⱄ㍆ⱈ㥊睌畎\u0650⅒㱔⍖㱘\u1f5a㱜⭞`佢፤٦᭨兪⍬\u1a6eᱰ", num));
			IL_0591:
			text = (base.ᜎ() as TextExport).CurrentEncoding.GetString(array);
			base.ᜆ(text);
			return;
			IL_0596:
			throw new ArgumentOutOfRangeException(string.Format(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("截䌬央倰弲尴匶瘸䬺堼䴾\u2040㝂ⱄ⡆❈ᑊьⅎ㕐㙒ⵔᡖⱘ⽚ቜ㥞⍠\u0c62\u1064०൨ᡪ", num)), A_0));
			IL_05E2:
			this.ᜀ(array);
			return;
		}
		}
	}

	// Token: 0x06000472 RID: 1138 RVA: 0x0002B34C File Offset: 0x0002A34C
	public int ᜀ(ColExport A_0)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num2 = 24;
			int num3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					ColumnExport columnExport;
					if (columnExport.ColExportType == ColExportType.Binary)
					{
						num2 = 12;
						continue;
					}
					num2 = 33;
					continue;
				}
				case 1:
				{
					ExportSource dataSource;
					switch (dataSource)
					{
					case ExportSource.SqlCommand:
						num2 = 23;
						continue;
					case ExportSource.DataTable:
						num2 = 32;
						continue;
					default:
						num2 = 26;
						continue;
					}
					break;
				}
				case 2:
				{
					ColumnExport columnExport;
					if (columnExport.ColExportType == ColExportType.Binary)
					{
						num2 = 9;
						continue;
					}
					num2 = 25;
					continue;
				}
				case 3:
				{
					object obj;
					if (obj == null)
					{
						num2 = 18;
						continue;
					}
					num2 = 2;
					continue;
				}
				case 4:
					return num3;
				case 5:
				{
					byte[] array;
					if (array.Length == 0)
					{
						num2 = 21;
						continue;
					}
					MemoryStream memoryStream = new MemoryStream();
					num2 = 19;
					continue;
				}
				case 6:
				{
					object obj;
					byte[] array = (base.ᜎ() as DBFExport).CurrentEncoding.GetBytes(obj.ToString());
					num2 = 11;
					continue;
				}
				case 7:
					num2 = 5;
					continue;
				case 8:
					goto IL_0128;
				case 9:
				{
					object obj;
					byte[] array = obj as byte[];
					num2 = 29;
					continue;
				}
				case 10:
					goto IL_0285;
				case 11:
					goto IL_0128;
				case 12:
				{
					ColumnExport columnExport;
					IDataReader dataReader;
					int num4 = (int)dataReader.GetBytes(columnExport.Index, 0L, null, 0, int.MaxValue);
					byte[] array = new byte[num4];
					dataReader.GetBytes(columnExport.Index, 0L, array, 0, num4);
					num2 = 30;
					continue;
				}
				case 13:
				{
					if (spr\u2059.ᜀ.IsClosed)
					{
						num2 = 22;
						continue;
					}
					IDataReader dataReader = spr\u2059.ᜀ;
					num2 = 14;
					continue;
				}
				case 14:
				{
					ColumnExport columnExport;
					IDataReader dataReader;
					if (dataReader.IsDBNull(columnExport.Index))
					{
						num2 = 15;
						continue;
					}
					num2 = 0;
					continue;
				}
				case 15:
					return num3;
				case 16:
				{
					byte[] array;
					if (array != null)
					{
						num2 = 7;
						continue;
					}
					return num3;
				}
				case 17:
					return num3;
				case 18:
					return num3;
				case 19:
					goto IL_01CE;
				case 20:
				{
					if (!(base.ᜎ() is DBFExport))
					{
						num2 = 4;
						continue;
					}
					byte[] array = null;
					ColumnExport columnExport = this.ᜁ().ColumnsExport[A_0.ColumnIndex];
					ExportSource dataSource = (base.ᜎ() as DBFExport).DataSource;
					num2 = 1;
					continue;
				}
				case 21:
					goto IL_02EF;
				case 22:
					goto IL_0221;
				case 23:
					if (spr\u2059.ᜀ == null)
					{
						num2 = 10;
						continue;
					}
					num2 = 13;
					continue;
				case 25:
				{
					ColumnExport columnExport;
					if (columnExport.ColExportType == ColExportType.String)
					{
						num2 = 6;
						continue;
					}
					goto IL_0128;
				}
				case 26:
					num2 = 17;
					continue;
				case 27:
					goto IL_00D5;
				case 28:
					goto IL_01F5;
				case 29:
					goto IL_0128;
				case 30:
					goto IL_0128;
				case 31:
				{
					ColumnExport columnExport;
					IDataReader dataReader;
					string @string = dataReader.GetString(columnExport.Index);
					byte[] array = (base.ᜎ() as DBFExport).CurrentEncoding.GetBytes(@string);
					num2 = 8;
					continue;
				}
				case 32:
				{
					if (spr\u2059.ᜂ == null)
					{
						num2 = 28;
						continue;
					}
					DataRow dataRow = spr\u2059.ᜂ;
					ColumnExport columnExport;
					object obj = dataRow[columnExport.Index];
					num2 = 3;
					continue;
				}
				case 33:
				{
					ColumnExport columnExport;
					if (columnExport.ColExportType == ColExportType.String)
					{
						num2 = 31;
						continue;
					}
					goto IL_0128;
				}
				}
				if (this.ᜉ == null)
				{
					num2 = 27;
					continue;
				}
				num3 = -1;
				num2 = 20;
				continue;
				IL_0128:
				num2 = 16;
			}
			IL_00D5:
			throw new NullReferenceException(HyperlinksCollectionEditor.b("⌭㨯瘱嘳倵紷䈹䰻儽㈿㙁ፃ㑅ⅇ㹉⥋㱍橏桑\u0353\u2455ㅗ⹙㥛\u135d՟ཡ\u0b63䩥ṧ୩ṫ呭⽯άᅳ᭵\u1777⡹\u197bᵽ\uef7f\uf081\ue083", num));
			IL_01CE:
			try
			{
				for (;;)
				{
					byte[] array;
					MemoryStream memoryStream;
					memoryStream.Write(array, 0, array.Length);
					byte b = 26;
					array = BitConverter.GetBytes((short)b);
					memoryStream.Write(array, 0, 1);
					memoryStream.Write(array, 0, 1);
					memoryStream.Position = 0L;
					num3 = this.ᜊ;
					int num5 = 0;
					num2 = 5;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (num5 < this.ᜉ.Length)
							{
								num2 = 2;
								continue;
							}
							goto IL_0588;
						case 1:
							goto IL_0588;
						case 2:
							Array.Clear(this.ᜉ, num5, this.ᜉ.Length - num5);
							num2 = 1;
							continue;
						case 3:
							if ((num5 = memoryStream.Read(this.ᜉ, 0, this.ᜉ.Length)) <= 0)
							{
								num2 = 6;
								continue;
							}
							num2 = 0;
							continue;
						case 4:
							goto IL_05BC;
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_05BC;
							default:
								if (false)
								{
								}
								goto IL_0529;
							}
							break;
						case 6:
							num2 = 7;
							continue;
						case 7:
							goto IL_05CD;
						}
						break;
						IL_0529:
						num2 = 3;
						continue;
						IL_0588:
						this.ᜈ.Write(this.ᜉ, 0, this.ᜉ.Length);
						this.ᜊ++;
						num2 = 4;
						continue;
						IL_05BC:
						goto IL_0529;
					}
				}
				IL_05CD:;
			}
			finally
			{
				MemoryStream memoryStream;
				memoryStream.Close();
			}
			return num3;
			IL_01F5:
			throw new NullReferenceException(HyperlinksCollectionEditor.b("⌭㨯瘱嘳倵紷䈹䰻儽㈿㙁ፃ㑅ⅇ㹉⥋㱍橏桑\u0353\u2455ㅗ⹙㥛\u135d՟ཡ\u0b63䩥ṧ୩ṫ呭㍯ᵱᥳ᭵\u1777ᑹ剻㵽\uf57f\uf081\uf683\ue385\ue687ﺉ\ude8b\ue18d\ue78f", num));
			IL_0221:
			throw new ArgumentException(HyperlinksCollectionEditor.b("⌭㨯瘱嘳倵紷䈹䰻儽㈿㙁ፃ㑅ⅇ㹉⥋㱍橏桑\u0353\u2455ㅗ⹙㥛\u135d՟ཡ\u0b63䩥ṧ୩ṫ呭㍯ᵱᥳ᭵\u1777ᑹ剻㩽\ue17f\uf681\ue583풅\ued87\ueb89\ue88b\ueb8d\ue28f", num));
			IL_0285:
			throw new NullReferenceException(HyperlinksCollectionEditor.b("⌭㨯瘱嘳倵紷䈹䰻儽㈿㙁ፃ㑅ⅇ㹉⥋㱍橏桑\u0353\u2455ㅗ⹙㥛\u135d՟ཡ\u0b63䩥ṧ୩ṫ呭㍯ᵱᥳ᭵\u1777ᑹ剻㩽\ue17f\uf681\ue583풅\ued87\ueb89\ue88b\ueb8d\ue28f", num));
			IL_02EF:
			if (true)
			{
			}
			return num3;
		}
		}
	}

	// Token: 0x06000473 RID: 1139 RVA: 0x0002B950 File Offset: 0x0002A950
	protected DBFExport ᜁ()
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
		return base.ᜎ() as DBFExport;
	}

	// Token: 0x040002A0 RID: 672
	private new const byte ᜀ = 32;

	// Token: 0x040002A1 RID: 673
	private new const string ᜁ = "TRUE";

	// Token: 0x040002A2 RID: 674
	private new const string ᜂ = "FALSE";

	// Token: 0x040002A3 RID: 675
	private const char ᜃ = 'T';

	// Token: 0x040002A4 RID: 676
	private const char ᜄ = 'F';

	// Token: 0x040002A5 RID: 677
	private bool ᜅ;

	// Token: 0x040002A6 RID: 678
	private new spr\u205B ᜆ = new spr\u205B();

	// Token: 0x040002A7 RID: 679
	private new ArrayList ᜇ = new ArrayList();

	// Token: 0x040002A8 RID: 680
	private FileStream ᜈ;

	// Token: 0x040002A9 RID: 681
	private byte[] ᜉ;

	// Token: 0x040002AA RID: 682
	private int ᜊ;

	// Token: 0x040002AB RID: 683
	private bool ᜋ;
}
