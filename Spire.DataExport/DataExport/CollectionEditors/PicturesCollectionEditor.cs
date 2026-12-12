using System;
using System.ComponentModel.Design;
using Spire.DataExport.XLS;

namespace Spire.DataExport.CollectionEditors
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x02000195 RID: 405
	public class PicturesCollectionEditor : CollectionEditor
	{
		// Token: 0x06000B25 RID: 2853 RVA: 0x00073400 File Offset: 0x00072400
		public PicturesCollectionEditor(Type Type)
			: base(Type)
		{
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x00073414 File Offset: 0x00072414
		protected override object CreateInstance(Type itemType)
		{
			int num = 9;
			CellPicture cellPicture;
			for (;;)
			{
				cellPicture = base.CreateInstance(itemType) as CellPicture;
				int num2 = 8;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (base.Context.Instance is CellExport)
						{
							num2 = 6;
							continue;
						}
						goto IL_016E;
					case 1:
						num2 = 0;
						continue;
					case 2:
						goto IL_0067;
					case 3:
					{
						if (true)
						{
						}
						int num3;
						int num4;
						if (!(base.Context.Instance as CellExport).Pictures.Find(string.Format(HyperlinksCollectionEditor.b("甤並䨨弪堬崮吰氲临\u0736䐸", num), num3), ref num4))
						{
							num2 = 9;
							continue;
						}
						num3++;
						num2 = 10;
						continue;
					}
					case 4:
						if (base.Context.Instance != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_016E;
					case 5:
						num2 = 4;
						continue;
					case 6:
					{
						int num3 = 0;
						int num4 = 0;
						num2 = 2;
						continue;
					}
					case 7:
						goto IL_016E;
					case 8:
						IL_0052:
						if (base.Context != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_016E;
					case 9:
					{
						int num3;
						cellPicture.Name = string.Format(HyperlinksCollectionEditor.b("甤並䨨弪堬崮吰氲临\u0736䐸", num), num3);
						num2 = 7;
						continue;
					}
					case 10:
						goto IL_0067;
					}
					break;
					IL_0067:
					num2 = 3;
					continue;
					IL_016E:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0052;
					default:
						goto IL_0184;
					}
				}
			}
			IL_0184:
			if (false)
			{
			}
			return cellPicture;
		}
	}
}
