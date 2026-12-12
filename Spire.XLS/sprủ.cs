using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Parser.Biff_Records.Formula;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Security;

// Token: 0x02000594 RID: 1428
[DefaultMember("Item")]
internal class sprủ : ICloneable, IDisposable
{
	// Token: 0x06005697 RID: 22167 RVA: 0x00371EA0 File Offset: 0x00370EA0
	internal sprủ(int A_0, IInternalWorksheet A_1)
	{
		this.ᜇ = A_1;
		this.ᜆ = A_1.ParentWorkbook;
		this.ᜀ = A_0;
	}

	// Token: 0x06005698 RID: 22168 RVA: 0x00371EE8 File Offset: 0x00370EE8
	internal sprủ(sprủ A_0, bool A_1, IInternalWorksheet A_2)
	{
		this.ᜀ = A_0.ᜀ;
		this.ᜇ = A_2;
		this.ᜆ = A_2.ParentWorkbook;
		if (A_1)
		{
			this.ᜂ = A_0.ᜂ;
			this.ᜃ = A_0.ᜃ;
			spr\u223C spr_u223C = A_0.ᜁ;
			for (int i = 0; i < this.ᜀ; i++)
			{
				sprᱧ sprᱧ = A_0.ᜄ().ᜁ(i);
				if (sprᱧ != null)
				{
					this.ᜁ.ᜀ(i, (sprᱧ)sprᱧ.ᜀ(this.ᜆ.HeapHandle));
				}
			}
		}
	}

	// Token: 0x06005699 RID: 22169 RVA: 0x00371FA4 File Offset: 0x00370FA4
	public void ᜉ()
	{
		int num = 6;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				return;
			case 1:
				goto IL_012B;
			case 2:
				num2 = this.ᜂ;
				num = 10;
				continue;
			case 3:
				goto IL_014F;
			case 4:
				goto IL_0108;
			case 5:
			{
				sprᱧ sprᱧ;
				if (sprᱧ != null)
				{
					num = 9;
					continue;
				}
				goto IL_00B1;
			}
			case 7:
			{
				if (num2 > this.ᜃ)
				{
					num = 13;
					continue;
				}
				sprᱧ sprᱧ = this.ᜁ.ᜁ(num2);
				num = 5;
				continue;
			}
			case 8:
				goto IL_00B1;
			case 9:
			{
				sprᱧ sprᱧ;
				sprᱧ.ᜋ();
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0108;
				default:
					if (false)
					{
					}
					num = 8;
					continue;
				}
				break;
			}
			case 10:
				goto IL_012B;
			case 11:
				num = 4;
				continue;
			case 12:
				if (this.ᜅ != null)
				{
					num = 14;
					continue;
				}
				goto IL_014F;
			case 13:
				goto IL_0064;
			case 14:
				this.ᜅ.Clear();
				this.ᜅ = null;
				num = 3;
				continue;
			}
			if (!this.ᜄ)
			{
				num = 11;
				continue;
			}
			break;
			IL_0064:
			this.ᜂ = -1;
			this.ᜃ = -1;
			this.ᜀ = -1;
			this.ᜁ = null;
			this.ᜄ = true;
			this.ᜆ = null;
			num = 12;
			continue;
			IL_0108:
			if (this.ᜂ >= 0)
			{
				num = 2;
				continue;
			}
			goto IL_0064;
			IL_00B1:
			if (true)
			{
			}
			num2++;
			num = 1;
			continue;
			IL_012B:
			num = 7;
			continue;
			IL_014F:
			GC.SuppressFinalize(this);
			num = 0;
		}
	}

	// Token: 0x0600569A RID: 22170 RVA: 0x00372170 File Offset: 0x00371170
	protected virtual void ᜋ()
	{
		try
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
			this.ᜉ();
		}
		finally
		{
			base.Finalize();
		}
	}

	// Token: 0x0600569B RID: 22171 RVA: 0x003721CC File Offset: 0x003711CC
	public virtual object ᜂ()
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
		return new sprủ(this, true, this.ᜇ);
	}

	// Token: 0x0600569C RID: 22172 RVA: 0x00372214 File Offset: 0x00371214
	public virtual object ᜀ(IInternalWorksheet A_0)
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
		return new sprủ(this, true, A_0);
	}

	// Token: 0x0600569D RID: 22173 RVA: 0x00372258 File Offset: 0x00371258
	internal spr\u1DF5 ᜌ()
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
		return this.ᜆ.AppImplementation;
	}

	// Token: 0x0600569E RID: 22174 RVA: 0x003722A0 File Offset: 0x003712A0
	public spr\u223C ᜄ()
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

	// Token: 0x0600569F RID: 22175 RVA: 0x003722E4 File Offset: 0x003712E4
	public int ᜆ()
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
		return this.ᜀ;
	}

	// Token: 0x060056A0 RID: 22176 RVA: 0x00372328 File Offset: 0x00371328
	public void ᜂ(int A_0)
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
		this.ᜀ = A_0;
		this.ᜁ.ᜀ(A_0);
		this.ᜃ = Math.Min(this.ᜃ, A_0);
		this.ᜂ = Math.Min(this.ᜂ, A_0);
	}

	// Token: 0x060056A1 RID: 22177 RVA: 0x0037239C File Offset: 0x0037139C
	public int ᜁ()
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
		return this.ᜂ;
	}

	// Token: 0x060056A2 RID: 22178 RVA: 0x003723E0 File Offset: 0x003713E0
	public int ᜇ()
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
		return this.ᜃ;
	}

	// Token: 0x060056A3 RID: 22179 RVA: 0x00372424 File Offset: 0x00371424
	public object ᜋ(int A_0, int A_1)
	{
		int num = 3;
		sprᱧ sprᱧ;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_00A7;
			case 1:
				num = 4;
				continue;
			case 2:
				if (sprᱧ != null)
				{
					num = 5;
					continue;
				}
				goto IL_00BC;
			case 4:
				if (A_0 < 0)
				{
					num = 0;
					continue;
				}
				sprᱧ = this.ᜄ().ᜁ(A_0);
				goto IL_0076;
			case 5:
				goto IL_0089;
			}
			if (A_0 >= this.ᜀ)
			{
				goto IL_008B;
			}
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
				num = 1;
				continue;
			}
			IL_0076:
			num = 2;
		}
		IL_0089:
		return sprᱧ.ᜆ(A_1, this.ᜌ().\u171D());
		IL_008B:
		return null;
		IL_00A7:
		goto IL_008B;
		IL_00BC:
		return null;
	}

	// Token: 0x060056A4 RID: 22180 RVA: 0x003724F0 File Offset: 0x003714F0
	public void ᜀ(int A_0, int A_1, object A_2)
	{
		int num = 0;
		int num2 = 4;
		for (;;)
		{
			sprᱧ sprᱧ;
			switch (num2)
			{
			case 0:
				goto IL_00E6;
			case 1:
				if (A_0 < 0)
				{
					num2 = 5;
					continue;
				}
				sprᱧ = this.ᜀ(A_0, this.ᜇ.DefaultPrintRowHeight, A_2 != null, this.ᜆ.Version);
				num2 = 6;
				continue;
			case 2:
				if (true)
				{
				}
				num2 = 1;
				continue;
			case 3:
				return;
			case 5:
				goto IL_00E4;
			case 6:
				if (sprᱧ == null)
				{
					return;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E6;
				default:
					if (false)
					{
					}
					num2 = 0;
					continue;
				}
				break;
			}
			if (A_0 < this.ᜀ)
			{
				num2 = 2;
				continue;
			}
			break;
			IL_00E6:
			sprᱧ.ᜀ(this.ᜆ, A_0);
			sprᱧ.ᜁ(A_1, (spr\u23A5)A_2, this.ᜌ().\u171D());
			num2 = 3;
		}
		IL_00B6:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䐵圷䴹画倽\u243f❁㱃", num));
		IL_00E4:
		goto IL_00B6;
	}

	// Token: 0x060056A5 RID: 22181 RVA: 0x00372618 File Offset: 0x00371618
	public Dictionary<long, spr\u1DE2> ᜅ()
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
					goto IL_002C;
				default:
					if (false)
					{
					}
					this.ᜅ = new Dictionary<long, spr\u1DE2>();
					num = 0;
					continue;
				}
				break;
			}
			goto IL_001C;
			IL_002C:
			num = 1;
			continue;
			IL_001C:
			if (true)
			{
			}
			if (this.ᜅ == null)
			{
				goto IL_002C;
			}
			break;
		}
		IL_006F:
		return this.ᜅ;
	}

	// Token: 0x060056A6 RID: 22182 RVA: 0x0037269C File Offset: 0x0037169C
	private int ᜀ()
	{
		if (this.ᜅ == null)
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
				return 0;
			}
		}
		return this.ᜅ.Count;
	}

	// Token: 0x060056A7 RID: 22183 RVA: 0x003726F0 File Offset: 0x003716F0
	public XlsWorkbook ᜈ()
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
		return this.ᜆ;
	}

	// Token: 0x060056A8 RID: 22184 RVA: 0x00372734 File Offset: 0x00371734
	public void ᜊ()
	{
		int num = 3;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
			{
				if (num2 > this.ᜃ)
				{
					num = 1;
					continue;
				}
				sprᱧ sprᱧ = this.ᜁ.ᜁ(num2);
				this.ᜁ.ᜀ(num2, null);
				num = 5;
				continue;
			}
			case 1:
				goto IL_00D4;
			case 2:
				goto IL_0079;
			case 4:
			{
				sprᱧ sprᱧ;
				sprᱧ.ᜋ();
				num = 8;
				continue;
			}
			case 5:
			{
				sprᱧ sprᱧ;
				if (sprᱧ != null)
				{
					if (true)
					{
					}
					num = 4;
					continue;
				}
				goto IL_004A;
			}
			case 6:
				goto IL_0079;
			case 7:
				num2 = this.ᜂ;
				num = 2;
				continue;
			case 8:
				goto IL_004A;
			}
			if (this.ᜂ != -1)
			{
				num = 7;
				continue;
			}
			goto IL_00D4;
			IL_004A:
			num2++;
			num = 6;
			continue;
			IL_0079:
			num = 0;
			continue;
			IL_00D4:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0079;
			}
			break;
		}
		if (false)
		{
		}
	}

	// Token: 0x060056A9 RID: 22185 RVA: 0x0037283C File Offset: 0x0037183C
	public virtual sprᱧ ᜀ(int A_0, int A_1, ExcelVersion A_2)
	{
		sprᱧ sprᱧ;
		for (;;)
		{
			sprᱧ = new sprᱧ(A_0, A_1, this.ᜆ.DefaultXFIndex);
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_007D;
				case 1:
					goto IL_00CB;
				case 2:
					if (true)
					{
					}
					num = 1;
					continue;
				case 3:
					goto IL_00BE;
				case 4:
					switch (A_2)
					{
					case ExcelVersion.Version97to2003:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00CB;
						default:
							if (false)
							{
							}
							sprᱧ.ᜀ(4, ((spr\u17FF)this.ᜌ()).ᜨ(), A_2);
							num = 3;
							continue;
						}
						break;
					case ExcelVersion.Version2007:
					case ExcelVersion.Version2010:
						sprᱧ.ᜀ(8, ((spr\u17FF)this.ᜌ()).ᜨ(), A_2);
						num = 0;
						continue;
					default:
						num = 2;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_007D:
		IL_00BE:
		return sprᱧ;
		IL_00CB:
		throw new ArgumentOutOfRangeException();
	}

	// Token: 0x060056AA RID: 22186 RVA: 0x00372928 File Offset: 0x00371928
	public bool ᜊ(int A_0, int A_1)
	{
		int num = 1;
		sprᱧ sprᱧ;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.ᜁ == null)
				{
					num = 6;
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
					sprᱧ = this.ᜁ.ᜁ(A_0);
					num = 2;
					continue;
				}
				break;
			case 2:
				if (sprᱧ != null)
				{
					num = 7;
					continue;
				}
				goto IL_00D6;
			case 3:
				num = 5;
				continue;
			case 4:
				return false;
			case 5:
				if (A_0 >= this.ᜀ)
				{
					num = 4;
					continue;
				}
				num = 0;
				continue;
			case 6:
				return false;
			case 7:
				goto IL_0087;
			}
			IL_003A:
			if (A_0 >= 0)
			{
				num = 3;
				continue;
			}
			return false;
			goto IL_003A;
		}
		IL_0087:
		return sprᱧ.\u1718(A_1);
		IL_00D6:
		if (true)
		{
		}
		return false;
	}

	// Token: 0x060056AB RID: 22187 RVA: 0x00372A14 File Offset: 0x00371A14
	[CLSCompliant(false)]
	internal spr\u225F ᜀ(spr\u23A5 A_0)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			sprᱧ sprᱧ;
			int num4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0091;
				case 1:
					goto IL_006D;
				case 2:
					goto IL_010C;
				case 3:
					goto IL_00D2;
				case 4:
				{
					Ptg[] array;
					if (array != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_0071;
				}
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D2;
					default:
						if (false)
						{
						}
						num2 = 10;
						continue;
					}
					break;
				case 6:
					if (sprᱧ == null)
					{
						num2 = 3;
						continue;
					}
					goto IL_018F;
				case 8:
					goto IL_018A;
				case 9:
				{
					spr\u252B spr_u252B;
					if (spr_u252B == null)
					{
						num2 = 2;
						continue;
					}
					int num3 = spr_u252B.ᜇ();
					num4 = spr_u252B.ᜆ();
					sprᱧ = this.ᜄ().ᜁ(num3);
					num2 = 6;
					continue;
				}
				case 10:
				{
					Ptg[] array;
					if (array.Length != 1)
					{
						num2 = 8;
						continue;
					}
					spr\u252B spr_u252B = array[0] as spr\u252B;
					num2 = 9;
					continue;
				}
				case 11:
				{
					if (A_0.get_TypeCode() != TBIFFRecord.Formula)
					{
						num2 = 0;
						continue;
					}
					spr᱒ spr᱒ = (spr᱒)A_0;
					Ptg[] array = spr᱒.ᜑ();
					num2 = 4;
					continue;
				}
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num2 = 1;
				}
				else
				{
					num2 = 11;
				}
			}
			IL_006D:
			throw new ArgumentNullException(RecordTableEnumerator.b("帼娾ⵀ⽂", num));
			IL_0071:
			return null;
			IL_0091:
			return null;
			IL_00D2:
			return null;
			IL_010C:
			return null;
			IL_018A:
			goto IL_0071;
			IL_018F:
			return sprᱧ.\u1713(num4);
		}
		}
	}

	// Token: 0x060056AC RID: 22188 RVA: 0x00372BBC File Offset: 0x00371BBC
	public void ᜃ(int A_0)
	{
		if (this.ᜂ < 0)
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
				if (true)
				{
				}
				this.ᜂ = A_0;
				this.ᜃ = A_0;
				return;
			}
		}
		this.ᜂ = Math.Min(this.ᜂ, A_0);
		this.ᜃ = Math.Max(this.ᜃ, A_0);
	}

	// Token: 0x060056AD RID: 22189 RVA: 0x00372C38 File Offset: 0x00371C38
	public void ᜀ(int A_0, sprᱧ A_1)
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
		this.ᜄ().ᜀ(A_0, A_1);
		this.ᜃ(A_0);
	}

	// Token: 0x060056AE RID: 22190 RVA: 0x00372C88 File Offset: 0x00371C88
	public void ᜀ(int A_0, int A_1, Rectangle A_2, int A_3, Rectangle A_4)
	{
		int num = 1;
		for (;;)
		{
			if (true)
			{
			}
			int num3;
			switch (num)
			{
			case 0:
			{
				sprᱧ sprᱧ;
				if (sprᱧ != null)
				{
					num = 5;
					continue;
				}
				goto IL_00DC;
			}
			case 2:
				goto IL_009B;
			case 3:
				goto IL_009B;
			case 4:
				goto IL_00BA;
			case 5:
			{
				sprᱧ sprᱧ;
				int num2;
				sprᱧ.ᜀ(A_0, A_1, A_2, A_3, A_4, num2, this.ᜆ);
				num = 6;
				continue;
			}
			case 6:
				goto IL_00DC;
			case 7:
				num = 9;
				continue;
			case 8:
			{
				if (num3 > this.ᜃ)
				{
					num = 4;
					continue;
				}
				sprᱧ sprᱧ = this.ᜁ.ᜁ(num3);
				num = 0;
				continue;
			}
			case 9:
			{
				if (this.ᜁ == null)
				{
					num = 10;
					continue;
				}
				int num2 = this.ᜌ().\u171D();
				num3 = this.ᜂ;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					num = 2;
					continue;
				}
				break;
			}
			case 10:
				goto IL_00DA;
			}
			if (this.ᜂ >= 0)
			{
				num = 7;
				continue;
			}
			break;
			IL_009B:
			num = 8;
			continue;
			IL_00DC:
			num3++;
			num = 3;
		}
		return;
		IL_00BA:
		return;
		IL_00DA:;
	}

	// Token: 0x060056AF RID: 22191 RVA: 0x00372DCC File Offset: 0x00371DCC
	public void ᜅ(int A_0)
	{
		int num = 3;
		for (;;)
		{
			int num2;
			int num3;
			switch (num)
			{
			case 0:
				return;
			case 1:
			{
				sprᱧ sprᱧ;
				sprᱧ.ᜁ(A_0, A_0 + 1, num2);
				num = 2;
				continue;
			}
			case 2:
				goto IL_0046;
			case 4:
				if (num3 <= this.ᜃ)
				{
					sprᱧ sprᱧ = this.ᜁ.ᜁ(num3);
					num = 6;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					num = 7;
					continue;
				}
				break;
			case 5:
				goto IL_0077;
			case 6:
			{
				sprᱧ sprᱧ;
				if (sprᱧ != null)
				{
					num = 1;
					continue;
				}
				goto IL_0046;
			}
			case 7:
				return;
			case 8:
				goto IL_0077;
			}
			if (this.ᜁ == null)
			{
				num = 0;
				continue;
			}
			if (true)
			{
			}
			num2 = this.ᜆ.AppImplementation.ᜨ();
			num3 = this.ᜂ;
			num = 5;
			continue;
			IL_0046:
			num3++;
			num = 8;
			continue;
			IL_0077:
			num = 4;
		}
	}

	// Token: 0x060056B0 RID: 22192 RVA: 0x00372EDC File Offset: 0x00371EDC
	public void ᜄ(int A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 2;
			for (;;)
			{
				bool flag;
				int num2;
				sprᱧ sprᱧ;
				int num3;
				switch (num)
				{
				case 0:
					goto IL_0193;
				case 1:
					goto IL_01B5;
				case 3:
					this.ᜂ = -1;
					this.ᜃ = -1;
					num = 5;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						flag = true;
						this.ᜂ = num2;
						num = 18;
						continue;
					}
					break;
				case 5:
					goto IL_0179;
				case 6:
					goto IL_024C;
				case 7:
					sprᱧ.ᜋ();
					num = 0;
					continue;
				case 8:
					flag = true;
					this.ᜃ = num3;
					num = 1;
					continue;
				case 9:
					goto IL_008C;
				case 10:
					if (num3 < this.ᜂ)
					{
						num = 11;
						continue;
					}
					num = 17;
					continue;
				case 11:
					goto IL_01B5;
				case 12:
					if (!flag)
					{
						num = 3;
						continue;
					}
					return;
				case 13:
					if (sprᱧ != null)
					{
						num = 7;
						continue;
					}
					goto IL_0193;
				case 14:
					if (num2 > this.ᜃ)
					{
						if (true)
						{
						}
						num = 21;
						continue;
					}
					num = 19;
					continue;
				case 15:
					goto IL_00E1;
				case 16:
					goto IL_00E1;
				case 17:
					if (this.ᜁ.ᜁ(num3) != null)
					{
						num = 8;
						continue;
					}
					num3--;
					num = 16;
					continue;
				case 18:
					goto IL_00B5;
				case 19:
					if (this.ᜁ.ᜁ(num2) != null)
					{
						num = 4;
						continue;
					}
					num2++;
					num = 20;
					continue;
				case 20:
					goto IL_024C;
				case 21:
					goto IL_00B5;
				}
				if (this.ᜁ == null)
				{
					num = 9;
					continue;
				}
				sprᱧ = this.ᜁ.ᜁ(A_0);
				num = 13;
				continue;
				IL_00B5:
				num3 = this.ᜃ;
				num = 15;
				continue;
				IL_00E1:
				num = 10;
				continue;
				IL_0193:
				this.ᜀ(A_0, null);
				flag = false;
				num2 = this.ᜂ;
				num = 6;
				continue;
				IL_01B5:
				num = 12;
				continue;
				IL_024C:
				num = 14;
			}
			IL_008C:
			return;
			IL_0179:
			return;
		}
		}
	}

	// Token: 0x060056B1 RID: 22193 RVA: 0x00373164 File Offset: 0x00372164
	public void ᜀ(XlsWorkbook A_0, int[] A_1)
	{
		int num = 4;
		int num2 = 9;
		for (;;)
		{
			int num4;
			switch (num2)
			{
			case 0:
			{
				if (this.ᜂ < 0)
				{
					num2 = 10;
					continue;
				}
				if (true)
				{
				}
				int num3 = this.ᜌ().\u171D();
				num4 = this.ᜂ;
				num2 = 6;
				continue;
			}
			case 1:
			{
				int num3;
				sprᱧ sprᱧ;
				sprᱧ.ᜀ(A_0, A_1, num3);
				num2 = 4;
				continue;
			}
			case 2:
			{
				if (num4 > this.ᜃ)
				{
					num2 = 5;
					continue;
				}
				sprᱧ sprᱧ = this.ᜁ.ᜁ(num4);
				num2 = 7;
				continue;
			}
			case 3:
				goto IL_00D0;
			case 4:
				goto IL_0105;
			case 5:
				return;
			case 6:
				goto IL_00D0;
			case 7:
			{
				sprᱧ sprᱧ;
				if (sprᱧ != null)
				{
					num2 = 1;
					continue;
				}
				goto IL_0105;
			}
			case 8:
				goto IL_0050;
			case 10:
				return;
			}
			if (A_1 == null)
			{
				num2 = 8;
				continue;
			}
			num2 = 0;
			continue;
			IL_00D0:
			num2 = 2;
			continue;
			IL_0105:
			num4++;
			num2 = 3;
		}
		IL_0050:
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
		throw new ArgumentNullException(RecordTableEnumerator.b("嬹主䰽฿❁㍃ཅ♇⹉⥋㙍", num));
	}

	// Token: 0x060056B2 RID: 22194 RVA: 0x003732BC File Offset: 0x003722BC
	public void ᜀ(XlsWorkbook A_0, IDictionary<int, int> A_1)
	{
		int num = 16;
		int num2 = 5;
		for (;;)
		{
			int num4;
			switch (num2)
			{
			case 0:
				return;
			case 1:
			{
				sprᱧ sprᱧ;
				if (sprᱧ != null)
				{
					num2 = 6;
					continue;
				}
				goto IL_010D;
			}
			case 2:
				goto IL_00D8;
			case 3:
				return;
			case 4:
			{
				if (this.ᜂ < 0)
				{
					num2 = 3;
					continue;
				}
				int num3 = this.ᜌ().\u171D();
				num4 = this.ᜂ;
				num2 = 2;
				continue;
			}
			case 6:
			{
				sprᱧ sprᱧ;
				int num3;
				sprᱧ.ᜀ(A_0, A_1, num3);
				num2 = 9;
				continue;
			}
			case 7:
			{
				if (num4 > this.ᜃ)
				{
					num2 = 0;
					continue;
				}
				sprᱧ sprᱧ = this.ᜁ.ᜁ(num4);
				num2 = 1;
				continue;
			}
			case 8:
				goto IL_00D8;
			case 9:
				goto IL_010D;
			case 10:
				goto IL_0050;
			}
			if (A_1 == null)
			{
				num2 = 10;
				continue;
			}
			num2 = 4;
			continue;
			IL_00D8:
			num2 = 7;
			continue;
			IL_010D:
			num4++;
			num2 = 8;
		}
		IL_0050:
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
			break;
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("≅ⅇ⥉ɋ⭍❏᭑㩓㉕㵗≙", num));
	}

	// Token: 0x060056B3 RID: 22195 RVA: 0x00373414 File Offset: 0x00372414
	public void ᜀ(XlsWorkbook A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 0;
			for (;;)
			{
				Dictionary<long, spr\u1DE2>.Enumerator enumerator;
				switch (num)
				{
				case 1:
					try
					{
						num = 4;
						for (;;)
						{
							switch (num)
							{
							case 1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00FD;
								default:
									if (false)
									{
									}
									num = 3;
									continue;
								}
								break;
							case 2:
							{
								if (!enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								KeyValuePair<long, spr\u1DE2> keyValuePair = enumerator.Current;
								long key = keyValuePair.Key;
								spr\u1DE2 value = keyValuePair.Value;
								int num2 = sprṔ.ᜁ(key);
								int num3 = sprṔ.ᜀ(key);
								this.ᜀ(A_0, num2, num3, value);
								num = 0;
								continue;
							}
							case 3:
								goto IL_00FD;
							}
							IL_0078:
							num = 2;
							continue;
							goto IL_0078;
						}
						IL_00FD:
						goto IL_0133;
					}
					finally
					{
						((IDisposable)enumerator).Dispose();
					}
					goto IL_010D;
				case 2:
					goto IL_010D;
				}
				if (this.ᜀ() > 0)
				{
					num = 2;
					continue;
				}
				break;
				IL_010D:
				if (true)
				{
				}
				enumerator = this.ᜅ().GetEnumerator();
				num = 1;
			}
			IL_0133:
			this.ᜅ = null;
			return;
		}
		}
	}

	// Token: 0x060056B4 RID: 22196 RVA: 0x0037356C File Offset: 0x0037256C
	[CLSCompliant(false)]
	internal void ᜀ(XlsWorkbook A_0, int A_1, int A_2, spr\u1DE2 A_3)
	{
		for (;;)
		{
			int num = A_3.ᜀ();
			int num2 = A_3.ᜅ();
			int num3 = 4;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if (num <= num2)
					{
						sprᱧ sprᱧ = this.ᜁ.ᜁ(num);
						num3 = 3;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num3 = 6;
						continue;
					}
					break;
				case 1:
					goto IL_003E;
				case 2:
					goto IL_0083;
				case 3:
				{
					sprᱧ sprᱧ;
					if (sprᱧ != null)
					{
						num3 = 5;
						continue;
					}
					goto IL_003E;
				}
				case 4:
					goto IL_0083;
				case 5:
				{
					sprᱧ sprᱧ;
					sprᱧ.ᜀ(A_0, A_1, A_2, A_3);
					num3 = 1;
					continue;
				}
				case 6:
					return;
				}
				break;
				IL_003E:
				num++;
				num3 = 2;
				continue;
				IL_0083:
				num3 = 0;
			}
		}
	}

	// Token: 0x060056B5 RID: 22197 RVA: 0x00373648 File Offset: 0x00372648
	public void ᜀ(List<int> A_0)
	{
		int num = 3;
		int num2 = 8;
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
				goto IL_010B;
			case 1:
				return;
			case 2:
				if (this.ᜂ < 0)
				{
					num2 = 4;
					continue;
				}
				num3 = this.ᜂ;
				num2 = 6;
				continue;
			case 3:
				goto IL_00D6;
			case 4:
				return;
			case 5:
			{
				if (num3 > this.ᜃ)
				{
					num2 = 1;
					continue;
				}
				sprᱧ sprᱧ = this.ᜁ.ᜁ(num3);
				num2 = 9;
				continue;
			}
			case 6:
				goto IL_00D6;
			case 7:
				goto IL_0058;
			case 9:
			{
				sprᱧ sprᱧ;
				if (sprᱧ != null)
				{
					num2 = 10;
					continue;
				}
				goto IL_010B;
			}
			case 10:
			{
				sprᱧ sprᱧ;
				sprᱧ.ᜀ(A_0);
				num2 = 0;
				continue;
			}
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				num2 = 7;
				continue;
			}
			num2 = 2;
			continue;
			IL_00D6:
			num2 = 5;
			continue;
			IL_010B:
			num3++;
			num2 = 3;
		}
		IL_0058:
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
		throw new ArgumentNullException(RecordTableEnumerator.b("堸䤺似焾⑀㑂\u0c44⥆ⵈ⹊㕌⩎≐", num));
	}

	// Token: 0x060056B6 RID: 22198 RVA: 0x00373790 File Offset: 0x00372790
	public void ᜀ(sprủ A_0, SSTDictionary A_1, SSTDictionary A_2, Dictionary<int, int> A_3, Dictionary<string, string> A_4, Dictionary<int, int> A_5, Dictionary<int, int> A_6, Dictionary<int, int> A_7)
	{
		for (;;)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00EC:
				num = 5;
				break;
			default:
				if (false)
				{
				}
				this.ᜂ = A_0.ᜂ;
				this.ᜃ = A_0.ᜃ;
				this.ᜁ = new spr\u223C();
				num = 6;
				break;
			}
			for (;;)
			{
				if (true)
				{
				}
				int num2;
				switch (num)
				{
				case 0:
					return;
				case 1:
				{
					sprᱧ sprᱧ2;
					sprᱧ sprᱧ = sprᱧ2.ᜁ(A_1, A_2, A_3, A_4, A_5, A_6, A_7);
					this.ᜀ(num2, sprᱧ);
					num = 7;
					continue;
				}
				case 2:
					goto IL_00D8;
				case 3:
				{
					sprᱧ sprᱧ2;
					if (sprᱧ2 != null)
					{
						num = 1;
						continue;
					}
					goto IL_009E;
				}
				case 4:
					goto IL_00D8;
				case 5:
					return;
				case 6:
					if (A_0.ᜂ < 0)
					{
						num = 0;
						continue;
					}
					num2 = this.ᜂ;
					num = 4;
					continue;
				case 7:
					goto IL_009E;
				case 8:
				{
					if (num2 > this.ᜃ)
					{
						goto IL_00EC;
					}
					sprᱧ sprᱧ2 = A_0.ᜁ.ᜁ(num2);
					num = 3;
					continue;
				}
				}
				break;
				IL_009E:
				num2++;
				num = 2;
				continue;
				IL_00D8:
				num = 8;
			}
		}
	}

	// Token: 0x060056B7 RID: 22199 RVA: 0x003738D8 File Offset: 0x003728D8
	public List<long> ᜀ(IXLSRange A_0, string A_1, FindType A_2, bool A_3, XlsWorkbook A_4)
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
		return this.ᜀ(A_0, A_1, A_2, ExcelFindOptions.None, A_3, A_4);
	}

	// Token: 0x060056B8 RID: 22200 RVA: 0x00373924 File Offset: 0x00372924
	public List<long> ᜀ(IXLSRange A_0, string A_1, FindType A_2, ExcelFindOptions A_3, bool A_4, XlsWorkbook A_5)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			List<long> list;
			for (;;)
			{
				int num3;
				int num5;
				int num6;
				int num7;
				bool flag;
				bool flag5;
				switch (num2)
				{
				case 0:
					goto IL_0273;
				case 1:
				{
					num3 = A_0.Row - 1;
					int num4 = A_0.LastRow - 1;
					num2 = 29;
					continue;
				}
				case 2:
				{
					sprᱧ sprᱧ;
					list.AddRange(sprᱧ.ᜀ(num5, num6, A_1, A_2, A_3, num7, A_4, A_5));
					num2 = 21;
					continue;
				}
				case 3:
					goto IL_0236;
				case 4:
				{
					sprᱧ sprᱧ;
					if (sprᱧ != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_0183;
				}
				case 6:
					if (!flag)
					{
						num2 = 28;
						continue;
					}
					goto IL_019A;
				case 7:
					if (this.ᜁ != null)
					{
						num2 = 1;
						continue;
					}
					goto IL_03A1;
				case 8:
					if (flag)
					{
						goto IL_0354;
					}
					goto IL_00BB;
				case 9:
				{
					bool flag2;
					if (!flag2)
					{
						num2 = 17;
						continue;
					}
					goto IL_019A;
				}
				case 10:
				{
					bool flag3;
					if (!flag3)
					{
						num2 = 12;
						continue;
					}
					goto IL_019A;
				}
				case 11:
				{
					bool flag4;
					if (!flag4)
					{
						num2 = 22;
						continue;
					}
					goto IL_019A;
				}
				case 12:
					num2 = 6;
					continue;
				case 13:
					if (flag)
					{
						num2 = 15;
						continue;
					}
					num2 = 20;
					continue;
				case 14:
					goto IL_0163;
				case 15:
					num2 = 18;
					continue;
				case 16:
					num2 = 26;
					continue;
				case 17:
					goto IL_0297;
				case 18:
				{
					bool flag6;
					flag5 = flag6;
					goto IL_033A;
				}
				case 19:
					goto IL_00B6;
				case 20:
					flag5 = false;
					goto IL_033A;
				case 21:
					goto IL_0183;
				case 22:
					num2 = 10;
					continue;
				case 23:
					num7 = FormulaUtil.ErrorNameToCode[A_1];
					num2 = 27;
					continue;
				case 24:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0354;
					default:
					{
						if (false)
						{
						}
						int num4;
						if (num3 > num4)
						{
							num2 = 0;
							continue;
						}
						sprᱧ sprᱧ = this.ᜁ.ᜁ(num3);
						num2 = 4;
						continue;
					}
					}
					break;
				case 25:
					if (A_1 != null)
					{
						num2 = 16;
						continue;
					}
					goto IL_0109;
				case 26:
				{
					if (true)
					{
					}
					if (A_1.Length == 0)
					{
						num2 = 14;
						continue;
					}
					bool flag6 = FormulaUtil.ErrorNameToCode.ContainsKey(A_1);
					bool flag4 = (A_2 & FindType.Text) == FindType.Text;
					flag = (A_2 & FindType.Error) == FindType.Error;
					bool flag3 = (A_2 & FindType.Formula) == FindType.Formula;
					bool flag2 = (A_2 & FindType.FormulaStringValue) == FindType.FormulaStringValue;
					num2 = 11;
					continue;
				}
				case 27:
					goto IL_00BB;
				case 28:
					num2 = 9;
					continue;
				case 29:
					goto IL_0236;
				}
				if (A_0 == null)
				{
					num2 = 19;
					continue;
				}
				num2 = 25;
				continue;
				IL_00BB:
				num5 = A_0.Column - 1;
				num6 = A_0.LastColumn - 1;
				num2 = 7;
				continue;
				IL_0183:
				num3++;
				num2 = 3;
				continue;
				IL_019A:
				num7 = 0;
				num2 = 13;
				continue;
				IL_0236:
				num2 = 24;
				continue;
				IL_033A:
				flag = flag5;
				list = new List<long>();
				num2 = 8;
				continue;
				IL_0354:
				num2 = 23;
			}
			IL_00B6:
			throw new ArgumentNullException(RecordTableEnumerator.b("䐵夷吹嬻嬽", num));
			IL_0109:
			return null;
			IL_0163:
			goto IL_0109;
			IL_0273:
			goto IL_03A1;
			IL_0297:
			throw new ArgumentException(RecordTableEnumerator.b("昵夷䠹崻匽┿㙁⅃㑅桇ⱉ⁋⽍㝏⅑瑓㽕⭗穙㉛ㅝᑟ䉡ባݥѧ\u0369\u086b䁭", num), RecordTableEnumerator.b("倵吷嬹嬻䴽", num));
			IL_03A1:
			A_5.IsStartsOrEndsWith = null;
			return list;
		}
		}
	}

	// Token: 0x060056B9 RID: 22201 RVA: 0x00373CE8 File Offset: 0x00372CE8
	public List<long> ᜀ(IXLSRange A_0, double A_1, FindType A_2, bool A_3, XlsWorkbook A_4)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			List<long> list;
			for (;;)
			{
				IL_002C:
				bool flag;
				int i;
				bool flag2;
				int num4;
				int num5;
				switch (num2)
				{
				case 0:
					num2 = 1;
					continue;
				case 1:
					if (!flag)
					{
						num2 = 11;
						continue;
					}
					goto IL_0197;
				case 2:
					goto IL_011E;
				case 3:
					num2 = 17;
					continue;
				case 5:
					goto IL_0087;
				case 6:
				{
					sprᱧ sprᱧ;
					if (sprᱧ != null)
					{
						num2 = 16;
						continue;
					}
					goto IL_011E;
				}
				case 7:
				{
					i = A_0.Row - 1;
					int num3 = A_0.LastRow - 1;
					num2 = 15;
					continue;
				}
				case 8:
					goto IL_0174;
				case 9:
					if (!flag2)
					{
						num2 = 0;
						continue;
					}
					goto IL_0197;
				case 10:
				{
					int num3;
					while (i <= num3)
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
							sprᱧ sprᱧ = this.ᜁ.ᜁ(i);
							num2 = 6;
							goto IL_002C;
						}
						}
					}
					num2 = 12;
					continue;
				}
				case 11:
					goto IL_01F3;
				case 12:
					goto IL_0192;
				case 13:
					if (A_3)
					{
						num2 = 3;
						continue;
					}
					goto IL_011E;
				case 14:
					if (this.ᜁ != null)
					{
						num2 = 7;
						continue;
					}
					return list;
				case 15:
					goto IL_0174;
				case 16:
				{
					sprᱧ sprᱧ;
					list.AddRange(sprᱧ.ᜀ(num4, num5, A_1, A_2, A_3, A_4));
					num2 = 13;
					continue;
				}
				case 17:
					if (true)
					{
					}
					if (list.Count <= 0)
					{
						num2 = 2;
						continue;
					}
					return list;
				}
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				flag2 = (A_2 & FindType.FormulaValue) != (FindType)0;
				flag = (A_2 & FindType.Number) != (FindType)0;
				num2 = 9;
				continue;
				IL_011E:
				i++;
				num2 = 8;
				continue;
				IL_0174:
				num2 = 10;
				continue;
				IL_0197:
				list = new List<long>();
				num4 = A_0.Column - 1;
				num5 = A_0.LastColumn - 1;
				num2 = 14;
			}
			IL_0087:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰽ℿⱁ⍃⍅", num));
			IL_0192:
			return list;
			IL_01F3:
			throw new ArgumentException(RecordTableEnumerator.b("渽ℿぁ╃⭅ⵇ㹉⥋㱍灏㑑㡓㝕㽗⥙籛㝝\u135f䉡\u0a63॥ᱧ䩩\u1a6b\u0f6dᱯ\u1b71\u1073塵", num), RecordTableEnumerator.b("堽ⰿ⍁⍃㕅", num));
		}
		}
	}

	// Token: 0x060056BA RID: 22202 RVA: 0x00373F5C File Offset: 0x00372F5C
	public List<long> ᜀ(IXLSRange A_0, byte A_1, bool A_2, bool A_3, XlsWorkbook A_4)
	{
		int num = 12;
		switch (0)
		{
		default:
			for (;;)
			{
				int num2 = 4;
				for (;;)
				{
					List<long> list;
					int num3;
					int num5;
					int num6;
					switch (num2)
					{
					case 0:
					{
						sprᱧ sprᱧ;
						if (sprᱧ != null)
						{
							num2 = 10;
							continue;
						}
						goto IL_0156;
					}
					case 1:
						goto IL_0120;
					case 2:
						return list;
					case 3:
						goto IL_0156;
					case 5:
						goto IL_006B;
					case 6:
						if (this.ᜁ != null)
						{
							num2 = 7;
							continue;
						}
						return list;
					case 7:
					{
						num3 = A_0.Row - 1;
						int num4 = A_0.LastRow - 1;
						num2 = 1;
						continue;
					}
					case 8:
					{
						int num4;
						if (num3 > num4)
						{
							num2 = 2;
							continue;
						}
						sprᱧ sprᱧ = this.ᜁ.ᜁ(num3);
						num2 = 0;
						continue;
					}
					case 9:
						goto IL_0120;
					case 10:
					{
						sprᱧ sprᱧ;
						list.AddRange(sprᱧ.ᜀ(num5, num6, A_1, A_2, A_3, A_4));
						num2 = 3;
						continue;
					}
					}
					if (A_0 == null)
					{
						num2 = 5;
						continue;
					}
					list = new List<long>();
					num5 = A_0.Column - 1;
					num6 = A_0.LastColumn - 1;
					if (true)
					{
					}
					num2 = 6;
					continue;
					IL_0120:
					num2 = 8;
					continue;
					IL_0156:
					num3++;
					num2 = 9;
				}
				IL_006B:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0081;
				}
			}
			IL_0081:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("ぁ╃⡅⽇⽉", num));
		}
	}

	// Token: 0x060056BB RID: 22203 RVA: 0x003740F4 File Offset: 0x003730F4
	public int ᜀ(int A_0, int A_1)
	{
		for (;;)
		{
			IL_0000:
			switch (0)
			{
			default:
				for (;;)
				{
					bool flag = false;
					int num = int.MaxValue;
					int num2 = 6;
					for (;;)
					{
						int num3;
						switch (num2)
						{
						case 0:
						{
							sprᱧ sprᱧ;
							num = Math.Min(num, sprᱧ.\u171C());
							flag = true;
							num2 = 11;
							continue;
						}
						case 1:
							num2 = 8;
							continue;
						case 2:
							if (!flag)
							{
								num2 = 9;
								continue;
							}
							return num;
						case 3:
							goto IL_007A;
						case 4:
						{
							if (num3 > A_1)
							{
								num2 = 12;
								continue;
							}
							sprᱧ sprᱧ = this.ᜁ.ᜁ(num3);
							num2 = 7;
							continue;
						}
						case 5:
							goto IL_007A;
						case 6:
							if (this.ᜁ == null)
							{
								if (true)
								{
								}
								num2 = 10;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0000;
							default:
								if (false)
								{
								}
								num3 = A_0;
								num2 = 3;
								continue;
							}
							break;
						case 7:
						{
							sprᱧ sprᱧ;
							if (sprᱧ != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_010D;
						}
						case 8:
						{
							sprᱧ sprᱧ;
							if (sprᱧ.ᜈ() > 0)
							{
								num2 = 0;
								continue;
							}
							goto IL_010D;
						}
						case 9:
							return -1;
						case 10:
							return -1;
						case 11:
							goto IL_010D;
						case 12:
							num2 = 2;
							continue;
						}
						break;
						IL_007A:
						num2 = 4;
						continue;
						IL_010D:
						num3++;
						num2 = 5;
					}
				}
				break;
			}
		}
		return -1;
	}

	// Token: 0x060056BC RID: 22204 RVA: 0x00374278 File Offset: 0x00373278
	public int ᜉ(int A_0, int A_1)
	{
		for (;;)
		{
			IL_0000:
			switch (0)
			{
			default:
				for (;;)
				{
					bool flag = false;
					int num = int.MinValue;
					int num2 = 5;
					for (;;)
					{
						int num3;
						switch (num2)
						{
						case 0:
							num2 = 10;
							continue;
						case 1:
							if (!flag)
							{
								num2 = 7;
								continue;
							}
							return num;
						case 2:
						{
							sprᱧ sprᱧ;
							num = Math.Max(num, sprᱧ.\u171E());
							flag = true;
							num2 = 4;
							continue;
						}
						case 3:
							num2 = 1;
							continue;
						case 4:
							goto IL_010A;
						case 5:
							if (this.ᜁ == null)
							{
								num2 = 6;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0000;
							default:
								if (false)
								{
								}
								num3 = A_0;
								if (true)
								{
								}
								num2 = 9;
								continue;
							}
							break;
						case 6:
							return -1;
						case 7:
							return -1;
						case 8:
							goto IL_0072;
						case 9:
							goto IL_0072;
						case 10:
						{
							sprᱧ sprᱧ;
							if (sprᱧ.ᜈ() > 0)
							{
								num2 = 2;
								continue;
							}
							goto IL_010A;
						}
						case 11:
						{
							sprᱧ sprᱧ;
							if (sprᱧ != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_010A;
						}
						case 12:
						{
							if (num3 > A_1)
							{
								num2 = 3;
								continue;
							}
							sprᱧ sprᱧ = this.ᜁ.ᜁ(num3);
							num2 = 11;
							continue;
						}
						}
						break;
						IL_0072:
						num2 = 12;
						continue;
						IL_010A:
						num3++;
						num2 = 8;
					}
				}
				break;
			}
		}
		return -1;
	}

	// Token: 0x060056BD RID: 22205 RVA: 0x003743F8 File Offset: 0x003733F8
	public bool ᜆ(int A_0)
	{
		if (true)
		{
		}
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00A7:
			num = 5;
			break;
		default:
			if (false)
			{
			}
			num = 2;
			break;
		}
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_0 <= this.ᜃ)
				{
					num = 1;
					continue;
				}
				return false;
			case 1:
				goto IL_0094;
			case 3:
				num = 4;
				continue;
			case 4:
				goto IL_009E;
			case 5:
				num = 0;
				continue;
			}
			if (this.ᜁ == null)
			{
				return false;
			}
			num = 3;
		}
		IL_0094:
		return this.ᜁ.ᜁ(A_0) != null;
		IL_009E:
		if (A_0 >= this.ᜂ)
		{
			goto IL_00A7;
		}
		return false;
	}

	// Token: 0x060056BE RID: 22206 RVA: 0x003744B8 File Offset: 0x003734B8
	public List<long> ᜀ(Dictionary<int, object> A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0123:
			num = 1;
			break;
		default:
			if (false)
			{
			}
			goto IL_0058;
		}
		List<long> list;
		int num2;
		for (;;)
		{
			IL_001E:
			switch (num)
			{
			case 0:
			{
				sprᱧ sprᱧ;
				if (sprᱧ != null)
				{
					num = 8;
					continue;
				}
				goto IL_011F;
			}
			case 1:
				goto IL_00DE;
			case 2:
				if (A_0.Count != 0)
				{
					num = 12;
					continue;
				}
				return list;
			case 3:
				if (this.ᜁ == null)
				{
					num = 9;
					continue;
				}
				num2 = this.ᜂ;
				num = 7;
				continue;
			case 4:
				num = 2;
				continue;
			case 5:
				goto IL_0089;
			case 6:
				if (A_0 != null)
				{
					num = 4;
					continue;
				}
				return list;
			case 7:
				goto IL_00DE;
			case 8:
			{
				sprᱧ sprᱧ;
				sprᱧ.ᜀ(A_0, list);
				num = 5;
				continue;
			}
			case 9:
				goto IL_00DC;
			case 10:
				return list;
			case 11:
			{
				if (num2 > this.ᜃ)
				{
					num = 10;
					continue;
				}
				sprᱧ sprᱧ = this.ᜁ.ᜁ(num2);
				num = 0;
				continue;
			}
			case 12:
				num = 3;
				continue;
			}
			goto IL_0058;
			IL_00DE:
			num = 11;
		}
		IL_0089:
		if (true)
		{
		}
		goto IL_011F;
		IL_00DC:
		return list;
		IL_011F:
		num2++;
		goto IL_0123;
		IL_0058:
		list = new List<long>();
		num = 6;
		goto IL_001E;
	}

	// Token: 0x060056BF RID: 22207 RVA: 0x00374618 File Offset: 0x00373618
	public sprủ ᜀ(Rectangle A_0, int A_1, int A_2, ref int A_3, ref int A_4)
	{
		switch (0)
		{
		default:
		{
			sprủ sprủ;
			for (;;)
			{
				sprủ = new sprủ(this.ᜀ, this.ᜇ);
				int num = Math.Max(A_0.Y, this.ᜂ);
				int num2 = Math.Min(A_0.Bottom, this.ᜃ);
				int x = A_0.X;
				int right = A_0.Right;
				int num3 = ((spr\u17FF)this.ᜌ()).ᜨ();
				int num4 = num;
				int num5 = 1;
				for (;;)
				{
					sprᱧ sprᱧ;
					switch (num5)
					{
					case 0:
						goto IL_00CA;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01B5;
						default:
							if (false)
							{
							}
							goto IL_0154;
						}
						break;
					case 2:
						goto IL_01B5;
					case 3:
						goto IL_017B;
					case 4:
						if (sprᱧ != null)
						{
							num5 = 6;
							continue;
						}
						goto IL_01B5;
					case 5:
					{
						sprᱧ sprᱧ2;
						sprᱧ = sprᱧ2.ᜃ(x, right, this.ᜌ().\u171D());
						num5 = 4;
						continue;
					}
					case 6:
					{
						sprᱧ.ᜂ(A_1, A_2, num3);
						sprᱧ sprᱧ2;
						sprᱧ2.ᜁ(x, right, num3);
						A_3 = Math.Max(A_3, num4 + A_1);
						A_4 = Math.Max(A_4, sprᱧ.\u171E());
						num5 = 2;
						continue;
					}
					case 7:
						goto IL_0154;
					case 8:
					{
						if (num4 > num2)
						{
							num5 = 3;
							continue;
						}
						sprᱧ sprᱧ2 = this.ᜁ.ᜁ(num4);
						num5 = 9;
						continue;
					}
					case 9:
					{
						sprᱧ sprᱧ2;
						if (sprᱧ2 != null)
						{
							num5 = 5;
							continue;
						}
						goto IL_00CA;
					}
					}
					break;
					IL_00CA:
					num4++;
					num5 = 7;
					continue;
					IL_0154:
					num5 = 8;
					continue;
					IL_01B5:
					if (true)
					{
					}
					sprủ.ᜀ(num4 + A_1, sprᱧ);
					num5 = 0;
				}
			}
			IL_017B:
			sprủ.ᜂ = A_0.Y + A_1;
			sprủ.ᜃ = A_0.Bottom + A_1;
			return sprủ;
		}
		}
	}

	// Token: 0x060056C0 RID: 22208 RVA: 0x00374820 File Offset: 0x00373820
	public void ᜀ(Dictionary<int, int> A_0)
	{
		int num = 1;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0117;
				default:
					if (false)
					{
					}
					num = 5;
					continue;
				}
				break;
			case 2:
				return;
			case 3:
			{
				sprᱧ sprᱧ;
				if (sprᱧ != null)
				{
					num = 10;
					continue;
				}
				goto IL_0106;
			}
			case 4:
				goto IL_00BA;
			case 5:
				if (this.ᜂ < 0)
				{
					num = 8;
					continue;
				}
				goto IL_0117;
			case 6:
				goto IL_0106;
			case 7:
				goto IL_00BA;
			case 8:
				goto IL_0104;
			case 9:
			{
				if (num2 > this.ᜃ)
				{
					num = 2;
					continue;
				}
				sprᱧ sprᱧ = this.ᜁ.ᜁ(num2);
				num = 3;
				continue;
			}
			case 10:
			{
				sprᱧ sprᱧ;
				sprᱧ.ᜀ(A_0, this.ᜌ().\u171D());
				num = 6;
				continue;
			}
			}
			if (this.ᜁ != null)
			{
				if (true)
				{
				}
				num = 0;
				continue;
			}
			break;
			IL_00BA:
			num = 9;
			continue;
			IL_0106:
			num2++;
			num = 4;
			continue;
			IL_0117:
			num2 = this.ᜂ;
			num = 7;
		}
		return;
		IL_0104:;
	}

	// Token: 0x060056C1 RID: 22209 RVA: 0x00374958 File Offset: 0x00373958
	public void ᜀ(int[] A_0)
	{
		int num = 7;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				if (this.ᜂ < 0)
				{
					num = 5;
					continue;
				}
				goto IL_0114;
			case 1:
				return;
			case 2:
			{
				sprᱧ sprᱧ;
				sprᱧ.ᜀ(A_0, this.ᜌ().\u171D());
				num = 10;
				continue;
			}
			case 3:
				goto IL_00B7;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0114;
				default:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				break;
			case 5:
				goto IL_0101;
			case 6:
			{
				if (num2 > this.ᜃ)
				{
					num = 1;
					continue;
				}
				sprᱧ sprᱧ = this.ᜁ.ᜁ(num2);
				num = 8;
				continue;
			}
			case 8:
			{
				sprᱧ sprᱧ;
				if (sprᱧ != null)
				{
					num = 2;
					continue;
				}
				goto IL_0103;
			}
			case 9:
				goto IL_00B7;
			case 10:
				goto IL_0103;
			}
			if (this.ᜁ != null)
			{
				num = 4;
				continue;
			}
			break;
			IL_00B7:
			num = 6;
			continue;
			IL_0103:
			num2++;
			num = 3;
			continue;
			IL_0114:
			num2 = this.ᜂ;
			num = 9;
		}
		IL_00AE:
		if (true)
		{
		}
		return;
		IL_0101:
		goto IL_00AE;
	}

	// Token: 0x060056C2 RID: 22210 RVA: 0x00374A90 File Offset: 0x00373A90
	public void ᜀ(int A_0)
	{
		int num = 5;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				IL_0102:
				goto IL_008D;
			case 1:
			{
				sprᱧ sprᱧ;
				int defaultXFIndex;
				sprᱧ.ᜈ(A_0, defaultXFIndex);
				num = 4;
				continue;
			}
			case 2:
				num = 8;
				continue;
			case 3:
				goto IL_00AC;
			case 4:
				goto IL_00D7;
			case 6:
				goto IL_00D5;
			case 7:
			{
				if (num2 > this.ᜃ)
				{
					num = 3;
					continue;
				}
				sprᱧ sprᱧ = this.ᜁ.ᜁ(num2);
				num = 9;
				continue;
			}
			case 8:
			{
				if (this.ᜂ < 0)
				{
					num = 6;
					continue;
				}
				int defaultXFIndex = this.ᜆ.DefaultXFIndex;
				num2 = this.ᜂ;
				num = 10;
				continue;
			}
			case 9:
			{
				sprᱧ sprᱧ;
				if (sprᱧ != null)
				{
					num = 1;
					continue;
				}
				goto IL_00D7;
			}
			case 10:
				goto IL_008D;
			}
			if (this.ᜁ != null)
			{
				num = 2;
				continue;
			}
			break;
			IL_008D:
			num = 7;
			continue;
			IL_00D7:
			num2++;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0102;
			default:
				if (false)
				{
				}
				num = 0;
				break;
			}
		}
		return;
		IL_00AC:
		if (true)
		{
		}
		return;
		IL_00D5:;
	}

	// Token: 0x060056C3 RID: 22211 RVA: 0x00374BC4 File Offset: 0x00373BC4
	internal void ᜀ(Dictionary<int, int> A_0, spr\u202C A_1)
	{
		int num = 3;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				return;
			case 1:
				goto IL_0049;
			case 2:
			{
				if (num2 > this.ᜃ)
				{
					num = 0;
					continue;
				}
				sprᱧ sprᱧ = this.ᜁ.ᜁ(num2);
				num = 8;
				continue;
			}
			case 4:
			{
				if (true)
				{
				}
				sprᱧ sprᱧ;
				sprᱧ.ᜀ(A_0, A_1);
				num = 1;
				continue;
			}
			case 5:
				return;
			case 6:
				goto IL_00A1;
			case 7:
				goto IL_00A1;
			case 8:
			{
				sprᱧ sprᱧ;
				if (sprᱧ != null)
				{
					num = 4;
					continue;
				}
				goto IL_0049;
			}
			}
			if (this.ᜁ == null)
			{
				num = 5;
				continue;
			}
			num2 = this.ᜂ;
			num = 6;
			continue;
			IL_0049:
			num2++;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
				if (false)
				{
				}
				num = 7;
				continue;
			}
			IL_00A1:
			num = 2;
		}
	}

	// Token: 0x060056C4 RID: 22212 RVA: 0x00374CCC File Offset: 0x00373CCC
	[CLSCompliant(false)]
	internal void ᜀ(sprἛ A_0, bool A_1, SSTDictionary A_2, XlsWorksheet A_3, IDecryptor A_4)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			int num2 = 51;
			Stream baseStream;
			long position;
			for (;;)
			{
				sprᱧ sprᱧ;
				int num3;
				short num4;
				byte[] array;
				TBIFFRecord tbiffrecord2;
				int num6;
				int num7;
				spr\u24E5 spr_u24E;
				switch (num2)
				{
				case 0:
					num2 = 16;
					continue;
				case 1:
					if (sprᱧ.\u171E() < num3)
					{
						num2 = 41;
						continue;
					}
					goto IL_03F3;
				case 2:
					goto IL_06BF;
				case 3:
					num2 = 25;
					continue;
				case 4:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord != TBIFFRecord.RK)
					{
						num2 = 60;
						continue;
					}
					goto IL_07FE;
				}
				case 5:
				{
					TBIFFRecord tbiffrecord;
					switch (tbiffrecord)
					{
					case TBIFFRecord.RString:
						goto IL_07FE;
					case TBIFFRecord.DBCell:
						baseStream.Position += (long)num4;
						num2 = 2;
						continue;
					default:
						num2 = 30;
						continue;
					}
					break;
				}
				case 6:
				{
					int num5 = BitConverter.ToInt32(array, 10);
					A_2.AddIncrease(num5);
					num2 = 62;
					continue;
				}
				case 7:
					if (A_1)
					{
						num2 = 8;
						continue;
					}
					num2 = 43;
					continue;
				case 8:
					goto IL_092B;
				case 9:
					if (tbiffrecord2 == TBIFFRecord.LabelSST)
					{
						num2 = 6;
						continue;
					}
					goto IL_07D7;
				case 10:
					goto IL_0207;
				case 11:
					goto IL_062A;
				case 12:
					goto IL_06BF;
				case 13:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord != TBIFFRecord.LabelSST)
					{
						num2 = 22;
						continue;
					}
					goto IL_07FE;
				}
				case 14:
					if (num6 != num7)
					{
						num2 = 40;
						continue;
					}
					goto IL_0207;
				case 15:
					goto IL_0264;
				case 16:
					goto IL_0455;
				case 17:
					goto IL_0488;
				case 18:
					goto IL_05D3;
				case 19:
					goto IL_0499;
				case 20:
					goto IL_0906;
				case 21:
					A_4.Decrypt(spr_u24E, 4, (int)num4, position + 4L);
					num2 = 37;
					continue;
				case 22:
					num2 = 31;
					continue;
				case 23:
					goto IL_0703;
				case 24:
					goto IL_04BC;
				case 25:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord != TBIFFRecord.Formula)
					{
						num2 = 58;
						continue;
					}
					goto IL_07FE;
				}
				case 26:
					goto IL_06BF;
				case 27:
					goto IL_06BF;
				case 28:
					sprᱧ.ᜀ((int)num4, array, this.ᜌ().\u171D());
					num2 = 53;
					continue;
				case 29:
					sprᱧ = this.ᜀ(num7, 0, true, ExcelVersion.Version97to2003);
					num6 = num7;
					num2 = 20;
					continue;
				case 30:
					num2 = 13;
					continue;
				case 31:
					goto IL_028B;
				case 32:
					goto IL_06BF;
				case 33:
					if (A_4 != null)
					{
						num2 = 59;
						continue;
					}
					goto IL_02B2;
				case 34:
					goto IL_06BF;
				case 35:
					goto IL_06BF;
				case 36:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord > TBIFFRecord.MulBlank)
					{
						num2 = 5;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_03F3;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				}
				case 37:
					goto IL_03CE;
				case 38:
				{
					if (tbiffrecord2 == TBIFFRecord.Unknown)
					{
						num2 = 23;
						continue;
					}
					TBIFFRecord tbiffrecord = tbiffrecord2;
					num2 = 68;
					continue;
				}
				case 39:
					if (sprᱧ == null)
					{
						num2 = 24;
						continue;
					}
					baseStream.Read(array, 4, (int)num4);
					num4 += 4;
					num2 = 57;
					continue;
				case 40:
				{
					int num8 = this.ᜆ.AppImplementation.ᜅ();
					sprᱧ = this.ᜀ(num7, num8, true, ExcelVersion.Version97to2003);
					num6 = num7;
					num2 = 10;
					continue;
				}
				case 41:
					sprᱧ.ᜀ((int)num4, array, this.ᜌ().\u171D());
					num2 = 11;
					continue;
				case 42:
					goto IL_08BF;
				case 43:
					if (sprᱧ.\u171E() < num3)
					{
						num2 = 28;
						continue;
					}
					sprᱧ.ᜀ(num3, (int)num4, array, this.ᜌ().\u171D());
					num2 = 15;
					continue;
				case 44:
					A_4.Decrypt(spr_u24E, 4, (int)num4, position + 4L);
					num2 = 42;
					continue;
				case 45:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord != TBIFFRecord.SharedFormula2)
					{
						num2 = 0;
						continue;
					}
					baseStream.Position = position;
					spr\u1DE2 spr_u1DE = (spr\u1DE2)A_0.ᜀ(A_4);
					this.ᜀ(num7, num3, spr_u1DE);
					num2 = 35;
					continue;
				}
				case 46:
					goto IL_0156;
				case 47:
				{
					TBIFFRecord tbiffrecord;
					switch (tbiffrecord)
					{
					case TBIFFRecord.MulRK:
					case TBIFFRecord.MulBlank:
						baseStream.Read(array, 4, (int)num4);
						num2 = 49;
						continue;
					default:
						num2 = 63;
						continue;
					}
					break;
				}
				case 48:
					goto IL_02B2;
				case 49:
					if (A_4 != null)
					{
						num2 = 56;
						continue;
					}
					goto IL_05D3;
				case 50:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord <= TBIFFRecord.Array)
					{
						num2 = 61;
						continue;
					}
					num2 = 4;
					continue;
				}
				case 52:
					num2 = 17;
					continue;
				case 53:
					goto IL_0264;
				case 54:
				{
					TBIFFRecord tbiffrecord;
					switch (tbiffrecord)
					{
					case TBIFFRecord.Blank:
					case TBIFFRecord.Number:
					case TBIFFRecord.Label:
					case TBIFFRecord.BoolErr:
						goto IL_07FE;
					case (TBIFFRecord)514:
					case (TBIFFRecord)518:
						goto IL_0930;
					case TBIFFRecord.String:
						goto IL_049E;
					case TBIFFRecord.Row:
						baseStream.Read(array, 4, (int)num4);
						num2 = 33;
						continue;
					default:
						num2 = 55;
						continue;
					}
					break;
				}
				case 55:
					num2 = 67;
					continue;
				case 56:
					A_4.Decrypt(spr_u24E, 4, (int)num4, position + 4L);
					num2 = 18;
					continue;
				case 57:
					if (A_4 != null)
					{
						num2 = 21;
						continue;
					}
					goto IL_03CE;
				case 58:
					num2 = 47;
					continue;
				case 59:
					A_4.Decrypt(spr_u24E, 4, (int)num4, position + 4L);
					num2 = 48;
					continue;
				case 60:
					num2 = 45;
					continue;
				case 61:
					num2 = 54;
					continue;
				case 62:
					goto IL_07D7;
				case 63:
					num2 = 19;
					continue;
				case 64:
					goto IL_062A;
				case 65:
					if (A_4 != null)
					{
						num2 = 44;
						continue;
					}
					goto IL_08BF;
				case 66:
					num2 = 36;
					continue;
				case 67:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord != TBIFFRecord.Array)
					{
						num2 = 52;
						continue;
					}
					goto IL_049E;
				}
				case 68:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord <= TBIFFRecord.LabelSST)
					{
						num2 = 66;
						continue;
					}
					if (true)
					{
					}
					num2 = 50;
					continue;
				}
				case 69:
					if (num6 != num7)
					{
						num2 = 29;
						continue;
					}
					goto IL_0906;
				}
				if (A_0 == null)
				{
					num2 = 46;
					continue;
				}
				BinaryReader binaryReader = A_0.ᜄ();
				baseStream = binaryReader.BaseStream;
				array = A_0.ᜇ();
				sprᱧ = null;
				num6 = -1;
				num7 = 0;
				num3 = 0;
				spr_u24E = new spr\u24E5(array);
				num2 = 32;
				continue;
				IL_0207:
				num2 = 9;
				continue;
				IL_0264:
				int num9;
				sprᱧ.ᜇ(num3, num9);
				num2 = 12;
				continue;
				IL_02B2:
				spr\u20BA spr_u20BA = (spr\u20BA)spr\u175E.ᜀ(TBIFFRecord.Row);
				spr_u20BA.ParseStructure(spr_u24E, 4, 0, ExcelVersion.Version97to2003);
				A_3.ᜀ(spr_u20BA, A_1);
				num2 = 26;
				continue;
				IL_03CE:
				sprᱧ.ᜀ((int)num4, array, this.ᜌ().\u171D());
				num2 = 27;
				continue;
				IL_03F3:
				sprᱧ.ᜀ(num3, (int)num4, array, this.ᜌ().\u171D());
				num2 = 64;
				continue;
				IL_049E:
				num2 = 39;
				continue;
				IL_05D3:
				num7 = (int)BitConverter.ToUInt16(array, 4);
				num3 = (int)BitConverter.ToUInt16(array, 6);
				num4 += 4;
				num9 = (int)BitConverter.ToUInt16(array, (int)(num4 - 2));
				sprᜑ.ᜁ(this.ᜇ, num9 + 1);
				num2 = 69;
				continue;
				IL_062A:
				sprᱧ.ᜇ(num3, num3);
				num2 = 34;
				continue;
				IL_06BF:
				position = baseStream.Position;
				baseStream.Read(array, 0, 4);
				short num10 = BitConverter.ToInt16(array, 0);
				tbiffrecord2 = (TBIFFRecord)num10;
				num4 = BitConverter.ToInt16(array, 2);
				num2 = 38;
				continue;
				IL_07D7:
				num2 = 1;
				continue;
				IL_07FE:
				baseStream.Read(array, 4, (int)num4);
				num4 += 4;
				num2 = 65;
				continue;
				IL_08BF:
				num7 = (int)BitConverter.ToUInt16(array, 4);
				num3 = (int)BitConverter.ToUInt16(array, 6);
				sprᜑ.ᜁ(this.ᜇ, num3 + 1);
				num2 = 14;
				continue;
				IL_0906:
				sprᱧ.ᜈ(true);
				num2 = 7;
			}
			IL_0156:
			throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹崻娽┿ぁ", num));
			IL_028B:
			IL_0455:
			IL_0488:
			IL_0499:
			goto IL_0930;
			IL_04BC:
			throw new ArgumentNullException(RecordTableEnumerator.b("嬷伹主䰽┿ⱁぃᑅ❇㵉", num));
			IL_0703:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䨷弹弻儽㈿♁၃㽅㡇⽉", num));
			IL_092B:
			throw new NotImplementedException();
			IL_0930:
			baseStream.Position = position;
			return;
		}
		}
	}

	// Token: 0x060056C5 RID: 22213 RVA: 0x00375614 File Offset: 0x00374614
	internal void ᜀ(int A_0, int A_1, spr\u1DE2 A_2)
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
		long num = sprṔ.ᜀ(A_1, A_0);
		this.ᜅ().Add(num, A_2);
	}

	// Token: 0x060056C6 RID: 22214 RVA: 0x00375664 File Offset: 0x00374664
	[CLSCompliant(false)]
	internal bool ᜀ(spr\u218B A_0, sprἛ A_1, bool A_2, SSTDictionary A_3, XlsWorksheet A_4)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			int num2 = 14;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_007A;
				case 1:
				{
					bool flag;
					if (!flag)
					{
						num2 = 5;
						continue;
					}
					return flag;
				}
				case 2:
				{
					bool flag;
					return flag;
				}
				case 3:
				{
					bool flag = false;
					num2 = 4;
					continue;
				}
				case 4:
					goto IL_00CD;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00CD;
					default:
					{
						if (false)
						{
						}
						Stream stream;
						long position;
						stream.Position = position;
						this.ᜊ();
						num2 = 2;
						continue;
					}
					}
					break;
				case 6:
				{
					if (A_1 == null)
					{
						num2 = 7;
						continue;
					}
					Stream stream = A_1.ᜈ();
					long position = stream.Position;
					A_1.ᜄ();
					DataProvider dataProvider = A_1.ᜋ();
					byte[] array = A_1.ᜇ();
					spr\u2466 spr_u = (spr\u2466)spr\u175E.ᜀ(TBIFFRecord.DBCell);
					bool flag = true;
					int[] array2 = A_0.ᜁ();
					int num3 = 0;
					int num4 = array2.Length;
					num2 = 0;
					continue;
				}
				case 7:
					goto IL_00C0;
				case 8:
					num2 = 12;
					continue;
				case 9:
				{
					int num3;
					int num4;
					if (num3 < num4)
					{
						num2 = 8;
						continue;
					}
					goto IL_00CD;
				}
				case 10:
					goto IL_007A;
				case 11:
					goto IL_00CD;
				case 12:
				{
					bool flag;
					if (!flag)
					{
						num2 = 11;
						continue;
					}
					int[] array2;
					int num3;
					int num5 = array2[num3];
					Stream stream;
					stream.Position = (long)num5;
					byte[] array;
					stream.Read(array, 0, 4);
					int num6 = (int)BitConverter.ToInt16(array, 0);
					int num7 = (int)BitConverter.ToInt16(array, 2);
					num2 = 13;
					continue;
				}
				case 13:
				{
					int num6;
					if (num6 != 215)
					{
						num2 = 3;
						continue;
					}
					Stream stream;
					byte[] array;
					int num7;
					stream.Read(array, 4, num7);
					spr\u2466 spr_u;
					spr_u.Length = num7;
					DataProvider dataProvider;
					spr_u.ParseStructure(dataProvider, 4, num7, ExcelVersion.Version97to2003);
					int num5;
					spr_u.StreamPos = (long)num5;
					bool flag = this.ᜀ(spr_u, A_1, A_2, A_3, A_4);
					int num3;
					num3++;
					num2 = 10;
					continue;
				}
				case 15:
					return false;
				}
				if (A_0 == null)
				{
					num2 = 15;
					continue;
				}
				num2 = 6;
				continue;
				IL_007A:
				num2 = 9;
				continue;
				IL_00CD:
				num2 = 1;
			}
			return false;
			IL_00C0:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㭈⹊ⱌ⭎㑐⅒", num));
		}
		}
	}

	// Token: 0x060056C7 RID: 22215 RVA: 0x003758D8 File Offset: 0x003748D8
	public sprᱧ ᜀ(int A_0, int A_1, bool A_2, ExcelVersion A_3)
	{
		sprᱧ sprᱧ;
		for (;;)
		{
			sprᱧ = this.ᜄ().ᜁ(A_0);
			int num = 6;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_2)
					{
						num = 2;
						continue;
					}
					goto IL_008C;
				case 1:
					goto IL_008C;
				case 2:
					this.ᜁ.ᜀ(A_0, sprᱧ = this.ᜀ(A_0, A_1, A_3));
					this.ᜃ(A_0);
					sprᜑ.ᜀ(this.ᜇ, A_0 + 1);
					num = 1;
					continue;
				case 3:
					if (A_2)
					{
						num = 9;
						continue;
					}
					return sprᱧ;
				case 4:
					return sprᱧ;
				case 5:
					if (sprᱧ == null)
					{
						return sprᱧ;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0074;
					default:
						if (false)
						{
						}
						num = 7;
						continue;
					}
					break;
				case 6:
					if (sprᱧ == null)
					{
						if (true)
						{
						}
						num = 10;
						continue;
					}
					goto IL_008C;
				case 7:
					num = 3;
					continue;
				case 8:
					goto IL_0074;
				case 9:
					num = 8;
					continue;
				case 10:
					num = 0;
					continue;
				case 11:
					sprᱧ.ᜁ(this.ᜆ.HeapHandle);
					num = 4;
					continue;
				}
				break;
				IL_0074:
				if (sprᱧ.\u171D() == null)
				{
					num = 11;
					continue;
				}
				return sprᱧ;
				IL_008C:
				num = 5;
			}
		}
		return sprᱧ;
	}

	// Token: 0x060056C8 RID: 22216 RVA: 0x00375A40 File Offset: 0x00374A40
	public void ᜁ(int A_0)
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
		this.ᜁ.ᜂ(A_0);
	}

	// Token: 0x060056C9 RID: 22217 RVA: 0x00375A88 File Offset: 0x00374A88
	public void ᜌ(int A_0, int A_1)
	{
		int num = 2;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			case 1:
				goto IL_002A;
			default:
				goto IL_002A;
			}
			IL_004B:
			num = 1;
			continue;
			IL_002A:
			if (false)
			{
			}
			switch (num)
			{
			case 0:
				return;
			case 1:
				if (true)
				{
				}
				this.ᜁ(this.ᜃ + A_1 + 1);
				this.ᜁ.ᜀ(A_0, A_1, this.ᜃ - A_0 + 1);
				this.ᜃ += A_1;
				num = 0;
				continue;
			}
			if (A_0 <= this.ᜃ)
			{
				goto IL_004B;
			}
			break;
		}
	}

	// Token: 0x060056CA RID: 22218 RVA: 0x00375B34 File Offset: 0x00374B34
	private bool ᜀ(spr\u2466 A_0, sprἛ A_1, bool A_2, SSTDictionary A_3, XlsWorksheet A_4)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				IL_0017:
				int num2 = 20;
				for (;;)
				{
					spr\u20BA spr_u20BA;
					int num4;
					long num5;
					Stream stream;
					int num7;
					byte[] array2;
					long num9;
					DataProvider dataProvider;
					switch (num2)
					{
					case 0:
					{
						if (A_1 == null)
						{
							num2 = 11;
							continue;
						}
						spr_u20BA = (spr\u20BA)spr\u175E.ᜀ(TBIFFRecord.Row);
						ushort[] array = A_0.ᜂ();
						int num3 = array.Length;
						num2 = 14;
						continue;
					}
					case 1:
					{
						if (num4 < 0)
						{
							num2 = 7;
							continue;
						}
						if (true)
						{
						}
						num5 += (long)(num4 + 4);
						A_4.ᜀ(spr_u20BA, A_2);
						long num6;
						stream.Position = num6;
						ushort[] array;
						int num8;
						num7 = (int)array[num8];
						num6 += (long)num7;
						flag = this.ᜀ(spr_u20BA, stream, num7, array2, A_3);
						num8++;
						num2 = 13;
						continue;
					}
					case 2:
						goto IL_0094;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0017;
						default:
						{
							if (false)
							{
							}
							int num3;
							if (num3 <= 1)
							{
								num2 = 4;
								continue;
							}
							num2 = 5;
							continue;
						}
						}
						break;
					case 4:
						num2 = 16;
						continue;
					case 5:
						num9 = stream.Position;
						goto IL_018A;
					case 6:
						goto IL_0230;
					case 7:
						return false;
					case 8:
					{
						A_4.ᜀ(spr_u20BA, A_2);
						long num6;
						stream.Position = num6;
						flag &= this.ᜀ(spr_u20BA, stream, num7, array2, A_3);
						num2 = 6;
						continue;
					}
					case 9:
						if (flag)
						{
							num2 = 12;
							continue;
						}
						return flag;
					case 10:
						goto IL_0099;
					case 11:
						goto IL_014B;
					case 12:
						num2 = 3;
						continue;
					case 13:
						goto IL_00BA;
					case 14:
					{
						int num3;
						if (num3 == 0)
						{
							num2 = 22;
							continue;
						}
						num5 = A_0.StreamPos - (long)A_0.ᜁ();
						array2 = A_1.ᜇ();
						dataProvider = A_1.ᜋ();
						stream = A_1.ᜈ();
						ushort[] array;
						long num6 = num5 + (long)((ulong)array[0]) + 16L + 4L;
						flag = true;
						int num8 = 1;
						int num10 = num3;
						num2 = 21;
						continue;
					}
					case 15:
						if (!flag)
						{
							num2 = 10;
							continue;
						}
						stream.Position = num5;
						num4 = this.ᜀ(spr_u20BA, stream, array2, dataProvider);
						num2 = 1;
						continue;
					case 16:
						num9 = num5 + 16L + 4L;
						goto IL_018A;
					case 17:
					{
						int num8;
						int num10;
						if (num8 < num10)
						{
							num2 = 19;
							continue;
						}
						goto IL_0099;
					}
					case 18:
						if (flag)
						{
							num2 = 8;
							continue;
						}
						return flag;
					case 19:
						num2 = 15;
						continue;
					case 21:
						goto IL_00BA;
					case 22:
						return true;
					}
					if (A_0 == null)
					{
						num2 = 2;
						continue;
					}
					num2 = 0;
					continue;
					IL_0099:
					num2 = 9;
					continue;
					IL_00BA:
					num2 = 17;
					continue;
					IL_018A:
					long num11 = num9;
					num7 = (int)(A_0.StreamPos - num11);
					stream.Position = num5;
					num4 = this.ᜀ(spr_u20BA, stream, array2, dataProvider);
					flag &= num4 > 0;
					num2 = 18;
				}
			}
			IL_0094:
			throw new ArgumentNullException(RecordTableEnumerator.b("╀⅂ل≆╈❊", num));
			IL_014B:
			throw new ArgumentNullException(RecordTableEnumerator.b("㍀♂⑄⍆ⱈ㥊", num));
			IL_0230:
			return flag;
		}
		}
	}

	// Token: 0x060056CB RID: 22219 RVA: 0x00375EA8 File Offset: 0x00374EA8
	private int ᜀ(spr\u20BA A_0, Stream A_1, byte[] A_2, DataProvider A_3)
	{
		int num2;
		for (;;)
		{
			IL_001C:
			A_1.Read(A_2, 0, 20);
			int num = (int)BitConverter.ToInt16(A_2, 0);
			num2 = (int)BitConverter.ToInt16(A_2, 2);
			for (;;)
			{
				IL_0037:
				int num3 = 4;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						A_1.Read(A_2, 20, num2 - 16);
						num3 = 2;
						continue;
					case 1:
						if (16 < num2)
						{
							num3 = 0;
							continue;
						}
						goto IL_00B9;
					case 2:
						goto IL_008E;
					case 3:
						goto IL_006B;
					case 4:
						if (num == 520)
						{
							num3 = 1;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0037;
						default:
							if (false)
							{
							}
							num3 = 3;
							continue;
						}
						break;
					}
					goto IL_001C;
				}
			}
		}
		IL_006B:
		if (true)
		{
		}
		return -1;
		IL_008E:
		IL_00B9:
		A_0.ParseStructure(A_3, 4, num2, ExcelVersion.Version97to2003);
		return num2;
	}

	// Token: 0x060056CC RID: 22220 RVA: 0x00375F7C File Offset: 0x00374F7C
	private bool ᜀ(spr\u20BA A_0, Stream A_1, int A_2, byte[] A_3, SSTDictionary A_4)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				if (true)
				{
				}
				flag = true;
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0058;
						default:
						{
							if (false)
							{
							}
							sprᱧ sprᱧ = this.ᜀ((int)A_0.ᜇ(), 0, true, ExcelVersion.Version97to2003);
							sprᱧ.ᜀ(A_0, this.ᜌ().\u171C());
							int num2 = A_3.Length;
							num = 5;
							continue;
						}
						}
						break;
					case 1:
					{
						sprᱧ sprᱧ;
						flag = sprᱧ.ᜀ(A_4, ref this.ᜅ);
						num = 4;
						continue;
					}
					case 2:
					{
						if (A_2 <= 0)
						{
							num = 1;
							continue;
						}
						int num2;
						int num3 = Math.Min(A_2, num2);
						A_1.Read(A_3, 0, num3);
						sprᱧ sprᱧ;
						sprᱧ.ᜀ(num3, A_3, this.ᜌ().\u171D());
						A_2 -= num3;
						num = 6;
						continue;
					}
					case 3:
						if (A_2 > 0)
						{
							num = 0;
							continue;
						}
						return flag;
					case 4:
						return flag;
					case 5:
						goto IL_0058;
					case 6:
						goto IL_0058;
					}
					break;
					IL_0058:
					num = 2;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x060056CD RID: 22221 RVA: 0x003760B4 File Offset: 0x003750B4
	internal void ᜃ()
	{
		for (;;)
		{
			int num = this.ᜂ;
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_009E;
				case 1:
				{
					if (num > this.ᜃ)
					{
						num2 = 3;
						continue;
					}
					sprᱧ sprᱧ = this.ᜁ.ᜁ(num);
					num2 = 5;
					continue;
				}
				case 2:
					goto IL_0051;
				case 3:
					goto IL_00BD;
				case 4:
					goto IL_009E;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0051;
					default:
					{
						if (false)
						{
						}
						sprᱧ sprᱧ;
						if (sprᱧ != null)
						{
							num2 = 6;
							continue;
						}
						goto IL_0035;
					}
					}
					break;
				case 6:
				{
					sprᱧ sprᱧ;
					sprᱧ.ᜎ();
					num2 = 2;
					continue;
				}
				}
				break;
				IL_0035:
				num++;
				num2 = 0;
				continue;
				IL_0051:
				goto IL_0035;
				IL_009E:
				num2 = 1;
			}
		}
		IL_00BD:
		if (true)
		{
		}
	}

	// Token: 0x060056CE RID: 22222 RVA: 0x00376188 File Offset: 0x00375188
	public int ᜇ(int A_0, int A_1)
	{
		sprᱧ sprᱧ = this.ᜁ.ᜁ(A_0 - 1);
		if (sprᱧ == null)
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
				return 0;
			}
		}
		return sprᱧ.\u1719(A_1 - 1);
	}

	// Token: 0x060056CF RID: 22223 RVA: 0x003761E4 File Offset: 0x003751E4
	public int ᜃ(int A_0, int A_1)
	{
		sprᱧ sprᱧ = this.ᜁ.ᜁ(A_0 - 1);
		if (sprᱧ == null)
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
				return 0;
			}
		}
		return sprᱧ.ᜏ(A_1 - 1);
	}

	// Token: 0x060056D0 RID: 22224 RVA: 0x00376240 File Offset: 0x00375240
	public string ᜂ(int A_0, int A_1)
	{
		sprᱧ sprᱧ = this.ᜄ().ᜁ(A_0 - 1);
		if (sprᱧ == null)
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
				return null;
			}
		}
		if (true)
		{
		}
		return sprᱧ.ᜍ(A_1 - 1);
	}

	// Token: 0x060056D1 RID: 22225 RVA: 0x0037629C File Offset: 0x0037529C
	internal string ᜀ(byte A_0, int A_1)
	{
		if (true)
		{
		}
		sprᱧ sprᱧ = this.ᜄ().ᜁ(A_1 - 1);
		if (sprᱧ == null)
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
				return null;
			}
		}
		return sprᱧ.\u171B((int)(A_0 & byte.MaxValue));
	}

	// Token: 0x060056D2 RID: 22226 RVA: 0x003762FC File Offset: 0x003752FC
	public string ᜁ(int A_0, int A_1)
	{
		sprᱧ sprᱧ = this.ᜄ().ᜁ(A_0 - 1);
		if (sprᱧ == null)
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
				if (true)
				{
				}
				return null;
			}
		}
		return sprᱧ.ᜋ(A_1 - 1);
	}

	// Token: 0x060056D3 RID: 22227 RVA: 0x00376358 File Offset: 0x00375358
	public double ᜍ(int A_0, int A_1)
	{
		sprᱧ sprᱧ = this.ᜁ.ᜁ(A_0 - 1);
		if (sprᱧ != null)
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
				sprᱧ.ᜀ(this.ᜆ, A_0);
				return sprᱧ.\u171D(A_1 - 1);
			}
		}
		return double.NaN;
	}

	// Token: 0x060056D4 RID: 22228 RVA: 0x003763C8 File Offset: 0x003753C8
	public double ᜆ(int A_0, int A_1)
	{
		if (true)
		{
		}
		sprᱧ sprᱧ = this.ᜁ.ᜁ(A_0 - 1);
		if (sprᱧ == null)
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
				return double.NaN;
			}
		}
		return sprᱧ.\u1714(A_1 - 1);
	}

	// Token: 0x060056D5 RID: 22229 RVA: 0x0037642C File Offset: 0x0037542C
	public bool ᜈ(int A_0, int A_1)
	{
		sprᱧ sprᱧ = this.ᜄ().ᜁ(A_0 - 1);
		if (sprᱧ == null)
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
				return false;
			}
		}
		return sprᱧ.\u1716(A_1 - 1);
	}

	// Token: 0x060056D6 RID: 22230 RVA: 0x00376488 File Offset: 0x00375488
	public string ᜁ(int A_0, int A_1, SSTDictionary A_2)
	{
		sprᱧ sprᱧ = this.ᜁ.ᜁ(A_0 - 1);
		if (sprᱧ == null)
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
				return null;
			}
		}
		return sprᱧ.ᜀ(A_1 - 1, A_2);
	}

	// Token: 0x060056D7 RID: 22231 RVA: 0x003764E4 File Offset: 0x003754E4
	public string ᜀ(int A_0, int A_1, SSTDictionary A_2)
	{
		if (true)
		{
		}
		sprᱧ sprᱧ = this.ᜁ.ᜁ(A_0 - 1);
		if (sprᱧ == null)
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
				return null;
			}
		}
		return sprᱧ.ᜌ(A_1 - 1);
	}

	// Token: 0x060056D8 RID: 22232 RVA: 0x00376540 File Offset: 0x00375540
	public Ptg[] ᜅ(int A_0, int A_1)
	{
		sprᱧ sprᱧ = this.ᜁ.ᜁ(A_0 - 1);
		if (sprᱧ == null)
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
				return null;
			}
		}
		return sprᱧ.\u1712(A_1 - 1);
	}

	// Token: 0x060056D9 RID: 22233 RVA: 0x0037659C File Offset: 0x0037559C
	public bool ᜄ(int A_0, int A_1)
	{
		sprᱧ sprᱧ = this.ᜄ().ᜁ(A_0);
		if (sprᱧ == null)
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
				return false;
			}
		}
		if (true)
		{
		}
		return sprᱧ.ᜊ(A_1);
	}

	// Token: 0x060056DA RID: 22234 RVA: 0x003765F4 File Offset: 0x003755F4
	public XlsWorksheet.TRangeValueType ᜀ(int A_0, int A_1, bool A_2)
	{
		if (true)
		{
		}
		sprᱧ sprᱧ = this.ᜄ().ᜁ(A_0 - 1);
		if (sprᱧ == null)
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
				return XlsWorksheet.TRangeValueType.Blank;
			}
		}
		return sprᱧ.ᜁ(A_1 - 1, A_2);
	}

	// Token: 0x060056DB RID: 22235 RVA: 0x00376650 File Offset: 0x00375650
	[CLSCompliant(false)]
	internal void ᜀ(int A_0, int A_1, double A_2, spr\u21DF A_3)
	{
		int num = 12;
		sprᱧ sprᱧ = this.ᜁ.ᜁ(A_0 - 1);
		if (sprᱧ != null)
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
				sprᱧ.ᜀ(A_1 - 1, A_2, A_3, this.ᜌ().\u171D());
				return;
			}
		}
		throw new ApplicationException(RecordTableEnumerator.b("Ł╃⡅♇╉㡋湍⍏㝑⁓╕硗㱙㍛ⱝൟᝡࡣݥ䡧ᱩ൫ɭկ\u1771婳", num));
	}

	// Token: 0x060056DC RID: 22236 RVA: 0x003766D4 File Offset: 0x003756D4
	internal void ᜀ(bool[] A_0)
	{
		for (;;)
		{
			int num = this.ᜂ;
			int num2 = 6;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (true)
					{
					}
					sprᱧ sprᱧ;
					sprᱧ.ᜀ(A_0);
					num2 = 2;
					continue;
				}
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0052;
					default:
					{
						if (false)
						{
						}
						sprᱧ sprᱧ;
						if (sprᱧ != null)
						{
							num2 = 0;
							continue;
						}
						goto IL_0035;
					}
					}
					break;
				case 2:
					goto IL_0052;
				case 3:
					return;
				case 4:
				{
					if (num > this.ᜃ)
					{
						num2 = 3;
						continue;
					}
					sprᱧ sprᱧ = this.ᜁ.ᜁ(num);
					num2 = 1;
					continue;
				}
				case 5:
					goto IL_00A7;
				case 6:
					goto IL_00A7;
				}
				break;
				IL_0035:
				num++;
				num2 = 5;
				continue;
				IL_0052:
				goto IL_0035;
				IL_00A7:
				num2 = 4;
			}
		}
	}

	// Token: 0x060056DD RID: 22237 RVA: 0x003767AC File Offset: 0x003757AC
	internal void ᜁ(int[] A_0)
	{
		for (;;)
		{
			int num = this.ᜂ;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00A7;
				case 1:
					goto IL_00A7;
				case 2:
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005A;
					}
					if (false)
					{
					}
					sprᱧ sprᱧ;
					if (sprᱧ != null)
					{
						num2 = 6;
						continue;
					}
					goto IL_0035;
				}
				case 3:
					return;
				case 4:
				{
					if (num > this.ᜃ)
					{
						num2 = 3;
						continue;
					}
					sprᱧ sprᱧ = this.ᜁ.ᜁ(num);
					num2 = 2;
					continue;
				}
				case 5:
					goto IL_005A;
				case 6:
				{
					sprᱧ sprᱧ;
					sprᱧ.ᜀ(A_0);
					num2 = 5;
					continue;
				}
				}
				break;
				IL_0035:
				num++;
				if (true)
				{
				}
				num2 = 0;
				continue;
				IL_005A:
				goto IL_0035;
				IL_00A7:
				num2 = 4;
			}
		}
	}

	// Token: 0x04002941 RID: 10561
	private int ᜀ;

	// Token: 0x04002942 RID: 10562
	private spr\u223C ᜁ = new spr\u223C();

	// Token: 0x04002943 RID: 10563
	private int ᜂ = -1;

	// Token: 0x04002944 RID: 10564
	private int ᜃ = -1;

	// Token: 0x04002945 RID: 10565
	private bool ᜄ;

	// Token: 0x04002946 RID: 10566
	private Dictionary<long, spr\u1DE2> ᜅ;

	// Token: 0x04002947 RID: 10567
	private XlsWorkbook ᜆ;

	// Token: 0x04002948 RID: 10568
	private IInternalWorksheet ᜇ;
}
