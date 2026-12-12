using System;

namespace Spire.Pdf.Actions
{
	/// <summary>
	/// Represents an action which perfoms the named action.
	/// </summary>
	// Token: 0x02000F91 RID: 3985
	public class PdfNamedAction : PdfAction
	{
		/// <summary>
		/// Gets or sets the destination.
		/// </summary>
		/// <value>The  object representing destination of an action.</value>
		// Token: 0x17000C75 RID: 3189
		// (get) Token: 0x060075BE RID: 30142 RVA: 0x005F14A8 File Offset: 0x005F04A8
		// (set) Token: 0x060075BF RID: 30143 RVA: 0x005F14EC File Offset: 0x005F04EC
		public PdfActionDestination Destination
		{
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
			set
			{
				int num = 7;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_005C;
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
					case 2:
						this.ᜀ = value;
						base.Dictionary.ᜀ(PdfNamedAction.b("쮄", num), this.ᜀ.ToString());
						num2 = 0;
						continue;
					}
					goto IL_0053;
					IL_005C:
					num2 = 2;
					continue;
					IL_0053:
					if (this.ᜀ != value)
					{
						goto IL_005C;
					}
					break;
				}
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="destination">The  object representing destination of an action.</param>
		// Token: 0x060075C0 RID: 30144 RVA: 0x005F159C File Offset: 0x005F059C
		public PdfNamedAction(PdfActionDestination destination)
		{
			this.Destination = destination;
		}

		// Token: 0x060075C1 RID: 30145 RVA: 0x005F15C0 File Offset: 0x005F05C0
		protected override void Initialize()
		{
			int num = 2;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			base.Initialize();
			base.Dictionary.ᜁ(PdfNamedAction.b("퍿", num), new spr\u2017(PdfNamedAction.b("칿\ue381\ue983\ue385\uec87", num)));
			base.Dictionary.ᜁ(PdfNamedAction.b("칿", num), new spr\u2017(this.ᜀ.ToString()));
		}

		// Token: 0x060075C2 RID: 30146 RVA: 0x005F1664 File Offset: 0x005F0664
		internal static string b(string A_0, int A_1)
		{
			char[] array = A_0.ToCharArray();
			int num = 114987901 + A_1;
			int num3;
			int num2;
			if ((num2 = (num3 = 0)) < 1)
			{
				goto IL_0047;
			}
			IL_0014:
			int num5;
			int num4 = (num5 = num2);
			char[] array2 = array;
			int num6 = num5;
			char c = array[num5];
			byte b = (byte)((int)(c & 'ÿ') ^ num++);
			byte b2 = (byte)((int)(c >> 8) ^ num++);
			byte b3 = b2;
			b2 = b;
			b = b3;
			array2[num6] = (ushort)(((int)b2 << 8) | (int)b);
			num3 = num4 + 1;
			IL_0047:
			if ((num2 = num3) >= array.Length)
			{
				return string.Intern(new string(array));
			}
			goto IL_0014;
		}

		// Token: 0x0400618E RID: 24974
		private byte \u2609\u0091\u0094\u0080;

		// Token: 0x0400618F RID: 24975
		private byte[] \u2460\u00A7\u0093\u00A3;

		// Token: 0x04006190 RID: 24976
		private PdfActionDestination ᜀ = PdfActionDestination.NextPage;
	}
}
