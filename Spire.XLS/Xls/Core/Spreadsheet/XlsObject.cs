using System;
using System.Diagnostics;
using System.Threading;
using Spire.Xls.Core.Spreadsheet.Collections;

namespace Spire.Xls.Core.Spreadsheet
{
	// Token: 0x02000055 RID: 85
	public class XlsObject : IExcelApplication, IDisposable
	{
		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000833 RID: 2099 RVA: 0x00056118 File Offset: 0x00055118
		internal spr\u1DF5 ReservedHandle
		{
			[DebuggerStepThrough]
			get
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
		}

		/// <summary>
		/// Reference to Parent object. Read-only.
		/// </summary>
		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000834 RID: 2100 RVA: 0x0005615C File Offset: 0x0005515C
		public object Parent
		{
			[DebuggerStepThrough]
			get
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
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000835 RID: 2101 RVA: 0x000561A0 File Offset: 0x000551A0
		internal spr\u17FF AppImplementation
		{
			get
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
				return (spr\u17FF)this.ᜀ;
			}
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x000561E8 File Offset: 0x000551E8
		private XlsObject()
		{
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x000561FC File Offset: 0x000551FC
		internal XlsObject(spr\u1DF5 A_0, object A_1)
		{
			int num = 17;
			this..ctor();
			if (A_0 == null)
			{
				throw new ArgumentNullException(RecordTableEnumerator.b("♆㥈㭊⅌♎㉐㉒⅔㹖㙘㕚", num));
			}
			if (A_1 == null)
			{
				throw new ArgumentNullException(RecordTableEnumerator.b("㝆⡈㥊⡌ⅎ═", num));
			}
			this.ᜀ = A_0;
			this.ᜁ = A_1;
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x00056258 File Offset: 0x00055258
		protected override void Finalize()
		{
			try
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.Dispose();
			}
			finally
			{
				base.Finalize();
			}
			if (true)
			{
			}
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x000562B4 File Offset: 0x000552B4
		protected internal object FindParent(Type parentType)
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
			return XlsObject.FindParent(this.ᜁ, parentType);
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x000562FC File Offset: 0x000552FC
		protected internal object FindParent(Type parentType, bool bSubTypes)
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
			return XlsObject.FindParent(this.ᜁ, parentType, bSubTypes);
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x00056344 File Offset: 0x00055344
		protected internal static object FindParent(object parentStart, Type parentType)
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
			return XlsObject.FindParent(parentStart, parentType, true);
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x00056388 File Offset: 0x00055388
		protected internal static object FindParent(object parentStart, Type parentType, bool bSubTypes)
		{
			int num = 9;
			switch (0)
			{
			default:
				for (;;)
				{
					IL_0017:
					int num2 = 11;
					for (;;)
					{
						bool isInterface;
						int num3;
						IExcelApplication excelApplication;
						switch (num2)
						{
						case 0:
							if (!isInterface)
							{
								num2 = 6;
								continue;
							}
							num2 = 12;
							continue;
						case 1:
							num2 = 18;
							continue;
						case 2:
							if (num3 > 100)
							{
								num2 = 19;
								continue;
							}
							num2 = 7;
							continue;
						case 3:
						{
							Type type;
							if (!type.Equals(parentType))
							{
								num2 = 17;
								continue;
							}
							return excelApplication;
						}
						case 4:
							return excelApplication;
						case 5:
							if (excelApplication == null)
							{
								num2 = 16;
								continue;
							}
							goto IL_00F5;
						case 6:
							num2 = 3;
							continue;
						case 7:
							if (excelApplication != null)
							{
								num2 = 15;
								continue;
							}
							return excelApplication;
						case 8:
							goto IL_00F5;
						case 9:
							goto IL_0088;
						case 10:
							goto IL_018C;
						case 12:
						{
							Type type;
							if (type.GetInterface(parentType.Name, false) == null)
							{
								num2 = 10;
								continue;
							}
							return excelApplication;
						}
						case 13:
							num2 = 4;
							continue;
						case 14:
							if (bSubTypes)
							{
								if (true)
								{
								}
								num2 = 1;
								continue;
							}
							goto IL_018C;
						case 15:
						{
							Type type = excelApplication.GetType();
							num2 = 0;
							continue;
						}
						case 16:
							return excelApplication;
						case 17:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0017;
							default:
								if (false)
								{
								}
								num2 = 14;
								continue;
							}
							break;
						case 18:
						{
							Type type;
							if (type.IsSubclassOf(parentType))
							{
								num2 = 13;
								continue;
							}
							goto IL_018C;
						}
						case 19:
							goto IL_0115;
						}
						if (parentType == null)
						{
							num2 = 9;
							continue;
						}
						num3 = 0;
						excelApplication = (IExcelApplication)parentStart;
						isInterface = parentType.IsInterface;
						num2 = 8;
						continue;
						IL_00F5:
						num2 = 2;
						continue;
						IL_018C:
						excelApplication = (IExcelApplication)excelApplication.Parent;
						num3++;
						num2 = 5;
					}
				}
				IL_0088:
				throw new ArgumentNullException(RecordTableEnumerator.b("伾\u2040ㅂ⁄⥆㵈Ὂ㑌㽎㑐", num));
				IL_0115:
				throw new ArgumentException(RecordTableEnumerator.b("匾⡀ⵂ⹄㑆楈⡊㑌ⱎ㵐㙒畔㍖㱘⽚㡜㱞ᕠ٢Ť䥦", num));
			}
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x000565DC File Offset: 0x000555DC
		protected internal object[] FindParents(Type[] arrTypes)
		{
			int num = 6;
			switch (0)
			{
			default:
				for (;;)
				{
					int num2 = 0;
					IExcelApplication excelApplication = (IExcelApplication)this.ᜁ;
					object[] array = new object[arrTypes.Length];
					int num3 = 2;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_00E1;
						case 1:
						{
							int num4;
							array[num4] = excelApplication;
							if (true)
							{
							}
							num3 = 6;
							continue;
						}
						case 2:
							goto IL_00A8;
						case 3:
							return array;
						case 4:
							if (excelApplication == null)
							{
								num3 = 3;
								continue;
							}
							goto IL_00A8;
						case 5:
						{
							int num4;
							if (num4 != -1)
							{
								num3 = 1;
								continue;
							}
							goto IL_00E3;
						}
						case 6:
							goto IL_00E3;
						case 7:
							if (excelApplication != null)
							{
								num3 = 9;
								continue;
							}
							return array;
						case 8:
							if (num2 <= 100)
							{
								num3 = 7;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00A8;
							default:
								if (false)
								{
								}
								num3 = 0;
								continue;
							}
							break;
						case 9:
						{
							int num4 = Array.IndexOf<Type>(arrTypes, excelApplication.GetType());
							num3 = 5;
							continue;
						}
						}
						break;
						IL_00A8:
						num3 = 8;
						continue;
						IL_00E3:
						excelApplication = (IExcelApplication)excelApplication.Parent;
						num2++;
						num3 = 4;
					}
				}
				IL_00E1:
				throw new ArgumentException(RecordTableEnumerator.b("倻圽⸿⥁㝃晅⭇㍉⽋≍㕏牑こ㍕ⱗ㽙㽛⩝՟١䩣", num));
			}
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x0005673C File Offset: 0x0005573C
		protected internal object FindParent(Type[] arrTypes)
		{
			int num = 13;
			IExcelApplication excelApplication;
			for (;;)
			{
				int num2 = 0;
				excelApplication = (IExcelApplication)this.Parent;
				int num3 = 5;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (excelApplication != null)
						{
							num3 = 1;
							continue;
						}
						return excelApplication;
					case 1:
					{
						if (true)
						{
						}
						int num4 = Array.IndexOf<Type>(arrTypes, excelApplication.GetType());
						num3 = 3;
						continue;
					}
					case 2:
						goto IL_00C3;
					case 3:
					{
						int num4;
						if (num4 != -1)
						{
							num3 = 8;
							continue;
						}
						excelApplication = (IExcelApplication)excelApplication.Parent;
						num2++;
						num3 = 4;
						continue;
					}
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return excelApplication;
						default:
							if (false)
							{
							}
							if (excelApplication == null)
							{
								num3 = 2;
								continue;
							}
							goto IL_0067;
						}
						break;
					case 5:
						goto IL_0067;
					case 6:
						if (num2 > 100)
						{
							num3 = 7;
							continue;
						}
						num3 = 0;
						continue;
					case 7:
						goto IL_007C;
					case 8:
						goto IL_0115;
					}
					break;
					IL_0067:
					num3 = 6;
				}
			}
			return excelApplication;
			IL_007C:
			throw new ArgumentException(RecordTableEnumerator.b("⽂ⱄ⥆≈㡊浌ⱎ⡐げ㥔㉖祘㽚㡜⭞Ѡbᅤɦ൨䕪", num));
			IL_00C3:
			return excelApplication;
			IL_0115:
			return excelApplication;
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x00056864 File Offset: 0x00055864
		protected internal void SetParent(object parent)
		{
			int num = 18;
			if (true)
			{
			}
			if (parent == null)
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
					break;
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("㡇⭉㹋⭍㹏♑", num));
			}
			this.ᜁ = parent;
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x000568C8 File Offset: 0x000558C8
		protected void CheckDisposed()
		{
			int num = 13;
			if (this.m_bIsDisposed)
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
					break;
				}
				throw new ApplicationException(RecordTableEnumerator.b("B⩄⩆㥈⑊⍌⩎㽐❒畔㽖㡘⡚絜㵞Ѡ٢\u0b64䝦൨ɪṬὮṰr\u1074፶坸", num));
			}
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x0005692C File Offset: 0x0005592C
		[DebuggerStepThrough]
		protected internal virtual int AddReference()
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
			return Interlocked.Increment(ref this.ᜂ);
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x00056974 File Offset: 0x00055974
		[DebuggerStepThrough]
		protected internal virtual int ReleaseReference()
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
			return Interlocked.Decrement(ref this.ᜂ);
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000843 RID: 2115 RVA: 0x000569BC File Offset: 0x000559BC
		protected internal int ReferenceCount
		{
			[DebuggerStepThrough]
			get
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
		}

		/// <summary>
		/// Dispose object and free resources.
		/// </summary>
		// Token: 0x06000844 RID: 2116 RVA: 0x00056A00 File Offset: 0x00055A00
		public virtual void Dispose()
		{
			if (true)
			{
			}
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0034;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0034;
					}
					goto Block_2;
				}
				if (!this.m_bIsDisposed)
				{
					num = 0;
					continue;
				}
				return;
				IL_0034:
				this.OnDispose();
				this.m_bIsDisposed = true;
				GC.SuppressFinalize(this);
				num = 1;
			}
			Block_2:
			if (false)
			{
			}
		}

		/// <summary>
		/// Method which can be overriden by users to take any specific actions when
		/// object is disposed.
		/// </summary>
		// Token: 0x06000845 RID: 2117 RVA: 0x00056A88 File Offset: 0x00055A88
		protected virtual void OnDispose()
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
		}

		// Token: 0x04000175 RID: 373
		private spr\u1DF5 ᜀ;

		// Token: 0x04000176 RID: 374
		private object ᜁ;

		// Token: 0x04000177 RID: 375
		private int \u2460\u00B0\u0085\u009B;

		// Token: 0x04000178 RID: 376
		private bool[] \u25D9\u00AC\u0080\u0098;

		// Token: 0x04000179 RID: 377
		private int \u2460\u0092\u00A8\u0091;

		// Token: 0x0400017A RID: 378
		private int ᜂ;

		// Token: 0x0400017B RID: 379
		private int \u25D8\u0095\u0096\u00A1;

		// Token: 0x0400017C RID: 380
		private long[] \u2609\u0086\u0085\u0092;

		// Token: 0x0400017D RID: 381
		private int \u2609\u0080\u00A5\u008B;

		// Token: 0x0400017E RID: 382
		protected bool m_bIsDisposed;
	}
}
