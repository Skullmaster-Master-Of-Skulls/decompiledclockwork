using System;
using System.Collections.Generic;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Exporting
{
	// Token: 0x02000005 RID: 5
	public class PdfPageResources
	{
		// Token: 0x17000004 RID: 4
		public object this[string key]
		{
			get
			{
				int num = 15;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0073;
					case 2:
						if (this.ᜀ.ContainsKey(key))
						{
							num2 = 0;
							continue;
						}
						goto IL_00A5;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_008B;
						}
						break;
					}
					if (key == null)
					{
						if (true)
						{
						}
						num2 = 3;
					}
					else
					{
						num2 = 2;
					}
				}
				IL_0073:
				return this.ᜀ[key];
				IL_008B:
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\ue68c\uea8e\ue890", num));
				IL_00A5:
				return null;
			}
			set
			{
				int num = 2;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (key == null)
						{
							num2 = 1;
							continue;
						}
						goto IL_00A1;
					case 1:
						goto IL_006F;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0087;
						}
						break;
					}
					if (value == null)
					{
						if (true)
						{
						}
						num2 = 3;
					}
					else
					{
						num2 = 0;
					}
				}
				IL_006F:
				throw new ArgumentNullException(PdfNamedAction.b("\ueb7f\ue781ﶃ", num));
				IL_0087:
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\uf67f\ue381\ue883\uf385\ued87", num));
				IL_00A1:
				this.ᜀ[key] = value;
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00038F54 File Offset: 0x00037F54
		public PdfPageResources()
		{
			this.ᜀ = new Dictionary<string, object>();
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00038F74 File Offset: 0x00037F74
		public void Add(string resourceName, object resource)
		{
			int num = 18;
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
						goto IL_0043;
					default:
						goto IL_0078;
					}
					break;
				case 2:
					return;
				case 3:
					this.ᜀ.Add(resourceName, resource);
					num2 = 0;
					continue;
				case 4:
					if (!this.ᜀ.ContainsKey(resourceName))
					{
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					return;
				}
				goto IL_002D;
				IL_0043:
				num2 = 2;
				continue;
				IL_002D:
				if (string.Equals(resourceName, PdfNamedAction.b("삏\ue091ﮓ\uf595쮗ﾙ\ue89b", num)))
				{
					goto IL_0043;
				}
				num2 = 4;
			}
			return;
			IL_0078:
			if (false)
			{
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00039038 File Offset: 0x00038038
		public bool ContainsKey(string key)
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
			return this.ᜀ.ContainsKey(key);
		}

		// Token: 0x04000018 RID: 24
		private bool \u2460\u00A8\u00AC\u00AF;

		// Token: 0x04000019 RID: 25
		private float \u25D9\u009C\u0080\u0099;

		// Token: 0x0400001A RID: 26
		private bool \u2460\u00A3\u00A8\u00AC;

		// Token: 0x0400001B RID: 27
		private Dictionary<string, object> ᜀ;
	}
}
