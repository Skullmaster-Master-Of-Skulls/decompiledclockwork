using System;
using Spire.DataExport.CollectionEditors;
using Spire.DataExport.ResourceMgr;
using Spire.DataExport.XLS;
using Spire.DataExport.XLS.Formula;

// Token: 0x02000048 RID: 72
internal sealed class spr\u1C33
{
	// Token: 0x06000255 RID: 597 RVA: 0x00015828 File Offset: 0x00014828
	public static sprạ ᜀ(WorkSheet A_0, byte[] A_1, int A_2)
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
		byte b = A_1[A_2];
		sprạ sprạ = spr\u1C33.ᜀ(A_0, b);
		sprạ.ᜀ(A_1, A_2 + 1);
		return sprạ;
	}

	// Token: 0x06000256 RID: 598 RVA: 0x0001587C File Offset: 0x0001487C
	public static sprạ ᜀ(string A_0, FormulaTokenClass A_1, byte A_2)
	{
		switch (0)
		{
		default:
		{
			sprạ sprạ;
			for (;;)
			{
				sprạ = null;
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch (A_1)
						{
						case FormulaTokenClass.Reference:
							sprạ = new sprᮺ(FormulaTokenCode.Func1);
							num = 15;
							continue;
						case FormulaTokenClass.Variable:
							sprạ = new sprᮺ(FormulaTokenCode.Func2);
							num = 5;
							continue;
						case FormulaTokenClass.Array:
							sprạ = new sprᮺ(FormulaTokenCode.Func3);
							num = 7;
							continue;
						}
						goto IL_01B7;
					case 1:
						return sprạ;
					case 2:
						goto IL_013F;
					case 3:
						if (spr\u2006.ᜀ().ᜀ(A_0).ᜃ())
						{
							num = 13;
							continue;
						}
						if (true)
						{
						}
						num = 12;
						continue;
					case 4:
						num = 14;
						continue;
					case 5:
						goto IL_01E1;
					case 6:
						goto IL_013F;
					case 7:
						goto IL_01E1;
					case 8:
						return sprạ;
					case 9:
						goto IL_013F;
					case 10:
						goto IL_013F;
					case 11:
						num = 10;
						continue;
					case 12:
						switch (A_1)
						{
						case FormulaTokenClass.Reference:
							sprạ = new spr\u2341(FormulaTokenCode.FuncVar1);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01B7;
							default:
								if (false)
								{
								}
								num = 2;
								continue;
							}
							break;
						case FormulaTokenClass.Variable:
							sprạ = new spr\u2341(FormulaTokenCode.FuncVar2);
							num = 6;
							continue;
						case FormulaTokenClass.Array:
							sprạ = new spr\u2341(FormulaTokenCode.FuncVar3);
							num = 9;
							continue;
						default:
							num = 11;
							continue;
						}
						break;
					case 13:
						num = 0;
						continue;
					case 14:
						goto IL_01E1;
					case 15:
						goto IL_01E1;
					}
					break;
					IL_013F:
					object[] array = new object[] { A_0, A_2 };
					sprạ.ᜀ(array);
					num = 8;
					continue;
					IL_01B7:
					num = 4;
					continue;
					IL_01E1:
					object[] array2 = new object[] { A_0 };
					sprạ.ᜀ(array2);
					num = 1;
				}
			}
			return sprạ;
		}
		}
	}

	// Token: 0x06000257 RID: 599 RVA: 0x00015AA8 File Offset: 0x00014AA8
	public static sprạ ᜀ(WorkSheet A_0, FormulaTokenCode A_1)
	{
		int num = 4;
		sprạ sprạ;
		for (;;)
		{
			sprạ = null;
			int num2 = 16;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return sprạ;
				case 1:
					goto IL_0345;
				case 2:
					return sprạ;
				case 3:
					num2 = 12;
					continue;
				case 4:
					return sprạ;
				case 5:
					return sprạ;
				case 6:
					goto IL_032E;
				case 7:
					goto IL_027D;
				case 8:
					goto IL_02AB;
				case 9:
					goto IL_0318;
				case 10:
					goto IL_0294;
				case 11:
					goto IL_0384;
				case 12:
					goto IL_0394;
				case 13:
					return sprạ;
				case 14:
					goto IL_0265;
				case 15:
					return sprạ;
				case 16:
					switch (A_1)
					{
					case FormulaTokenCode.Exp:
					case FormulaTokenCode.Tbl:
					case FormulaTokenCode.Attr:
						sprạ = new spr\u2407(A_1);
						num2 = 1;
						continue;
					case FormulaTokenCode.Add:
					case FormulaTokenCode.Sub:
					case FormulaTokenCode.Mul:
					case FormulaTokenCode.Div:
					case FormulaTokenCode.Power:
					case FormulaTokenCode.Concat:
					case FormulaTokenCode.Lt:
					case FormulaTokenCode.Le:
					case FormulaTokenCode.Eq:
					case FormulaTokenCode.Ge:
					case FormulaTokenCode.Gt:
					case FormulaTokenCode.Ne:
					case FormulaTokenCode.Isect:
					case FormulaTokenCode.List:
					case FormulaTokenCode.Range:
						sprạ = new sprᦤ(A_1);
						num2 = 17;
						continue;
					case FormulaTokenCode.Uplus:
					case FormulaTokenCode.Uminus:
					case FormulaTokenCode.Percent:
					case FormulaTokenCode.Parentheses:
						sprạ = new sprᡊ(A_1);
						num2 = 5;
						continue;
					case FormulaTokenCode.MissArg:
						sprạ = new sprᴗ();
						num2 = 6;
						continue;
					case FormulaTokenCode.Str:
						sprạ = new spr\u258C();
						num2 = 15;
						continue;
					case FormulaTokenCode.Extended:
					case FormulaTokenCode.Sheet:
					case FormulaTokenCode.EndSheet:
					case FormulaTokenCode.Name1:
					case (FormulaTokenCode)38:
					case (FormulaTokenCode)39:
					case (FormulaTokenCode)40:
					case (FormulaTokenCode)41:
					case (FormulaTokenCode)43:
					case (FormulaTokenCode)44:
					case (FormulaTokenCode)45:
					case (FormulaTokenCode)46:
					case (FormulaTokenCode)47:
					case (FormulaTokenCode)48:
					case (FormulaTokenCode)49:
					case (FormulaTokenCode)50:
					case (FormulaTokenCode)51:
					case (FormulaTokenCode)52:
					case (FormulaTokenCode)53:
					case (FormulaTokenCode)54:
					case (FormulaTokenCode)55:
					case (FormulaTokenCode)56:
					case FormulaTokenCode.NameX1:
					case (FormulaTokenCode)62:
					case (FormulaTokenCode)63:
					case FormulaTokenCode.Name2:
					case (FormulaTokenCode)70:
					case (FormulaTokenCode)71:
					case (FormulaTokenCode)72:
					case (FormulaTokenCode)73:
					case (FormulaTokenCode)75:
					case (FormulaTokenCode)76:
					case (FormulaTokenCode)77:
					case (FormulaTokenCode)78:
					case (FormulaTokenCode)79:
					case (FormulaTokenCode)80:
					case (FormulaTokenCode)81:
					case (FormulaTokenCode)82:
					case (FormulaTokenCode)83:
					case (FormulaTokenCode)84:
					case (FormulaTokenCode)85:
					case (FormulaTokenCode)86:
					case (FormulaTokenCode)87:
					case (FormulaTokenCode)88:
					case FormulaTokenCode.NameX2:
					case (FormulaTokenCode)94:
					case (FormulaTokenCode)95:
					case FormulaTokenCode.Name3:
					case (FormulaTokenCode)102:
					case (FormulaTokenCode)103:
					case (FormulaTokenCode)104:
					case (FormulaTokenCode)105:
						goto IL_02DE;
					case FormulaTokenCode.Err:
						sprạ = new spr\u22D3();
						num2 = 21;
						continue;
					case FormulaTokenCode.Bool:
						sprạ = new spr\u255D();
						num2 = 11;
						continue;
					case FormulaTokenCode.Int:
						if (true)
						{
						}
						sprạ = new spr\u25EB();
						break;
					case FormulaTokenCode.Num:
						sprạ = new spr\u242E();
						num2 = 9;
						continue;
					case FormulaTokenCode.Array1:
					case FormulaTokenCode.Array2:
					case FormulaTokenCode.Array3:
						sprạ = new sprᲦ(A_1);
						num2 = 13;
						continue;
					case FormulaTokenCode.Func1:
					case FormulaTokenCode.Func2:
					case FormulaTokenCode.Func3:
						sprạ = new sprᮺ(A_1);
						num2 = 20;
						continue;
					case FormulaTokenCode.FuncVar1:
					case FormulaTokenCode.FuncVar2:
					case FormulaTokenCode.FuncVar3:
						sprạ = new spr\u2341(A_1);
						num2 = 10;
						continue;
					case FormulaTokenCode.Ref1:
					case FormulaTokenCode.Ref2:
					case FormulaTokenCode.Ref3:
						sprạ = new sprᣴ(A_1);
						num2 = 0;
						continue;
					case FormulaTokenCode.Area1:
					case FormulaTokenCode.Area2:
					case FormulaTokenCode.Area3:
						sprạ = new sprὶ(A_1);
						num2 = 8;
						continue;
					case FormulaTokenCode.RefErr1:
					case FormulaTokenCode.RefErr2:
					case FormulaTokenCode.RefErr3:
						sprạ = new spr\u1C37(A_1);
						num2 = 2;
						continue;
					case FormulaTokenCode.Ref3d1:
					case FormulaTokenCode.Ref3d2:
						sprạ = new spr\u203A(A_0, A_1);
						num2 = 7;
						continue;
					case FormulaTokenCode.Area3d1:
					case FormulaTokenCode.Area3d2:
						sprạ = new spr\u2373(A_0, A_1);
						num2 = 4;
						continue;
					case FormulaTokenCode.RefErr3d1:
					case FormulaTokenCode.RefErr3d2:
						sprạ = new sprᩀ(A_1);
						num2 = 18;
						continue;
					case FormulaTokenCode.AreaErr3d1:
					case FormulaTokenCode.AreaErr3d2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							sprạ = new sprἻ(A_1);
							num2 = 14;
							continue;
						}
						break;
					default:
						num2 = 3;
						continue;
					}
					num2 = 19;
					continue;
				case 17:
					goto IL_02C2;
				case 18:
					goto IL_02D9;
				case 19:
					return sprạ;
				case 20:
					return sprạ;
				case 21:
					return sprạ;
				}
				break;
			}
		}
		IL_0265:
		IL_027D:
		IL_0294:
		IL_02AB:
		IL_02C2:
		IL_02D9:
		return sprạ;
		IL_02DE:
		throw new ArgumentException(string.Format(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("感倡䌣唥眧挩䈫堭儯帱崳刵氷唹圻嬽⸿", num)), A_1));
		IL_0318:
		IL_032E:
		IL_0345:
		IL_0384:
		return sprạ;
		IL_0394:
		throw new ArgumentException(string.Format(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("感倡䌣唥眧挩䈫堭儯帱崳刵氷唹圻嬽⸿", num)), A_1));
	}

	// Token: 0x06000258 RID: 600 RVA: 0x00015F28 File Offset: 0x00014F28
	public static sprạ ᜀ(WorkSheet A_0, byte A_1)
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
		return spr\u1C33.ᜀ(A_0, (FormulaTokenCode)A_1);
	}
}
