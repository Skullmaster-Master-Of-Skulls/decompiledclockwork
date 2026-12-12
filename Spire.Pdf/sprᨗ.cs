using System;
using System.ComponentModel;
using Spire.Pdf.HtmlConverter.Natives;

// Token: 0x02000C20 RID: 3104
internal class spr\u1A17 : CancelEventArgs
{
	// Token: 0x06005F54 RID: 24404 RVA: 0x004BCC40 File Offset: 0x004BBC40
	public void ᜀ()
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
		base.Cancel = false;
		this.ᜂ = false;
		this.ᜄ = string.Empty;
		this.ᜅ = URLACTION.DOWNLOAD_MIN;
		this.ᜆ = URLPOLICY.ALLOW;
		this.ᜀ = Guid.Empty;
		this.ᜁ = ProcessUrlActionFlags.PUAF_DEFAULT;
		this.ᜃ = false;
	}

	// Token: 0x06005F55 RID: 24405 RVA: 0x004BCCC0 File Offset: 0x004BBCC0
	public void ᜀ(string A_0, URLACTION A_1, URLPOLICY A_2, Guid A_3, ProcessUrlActionFlags A_4, bool A_5)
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
		base.Cancel = false;
		this.ᜂ = false;
		this.ᜄ = A_0;
		this.ᜅ = A_1;
		this.ᜆ = A_2;
		this.ᜀ = A_3;
		this.ᜁ = A_4;
		this.ᜃ = A_5;
	}

	// Token: 0x040042C4 RID: 17092
	public Guid ᜀ;

	// Token: 0x040042C5 RID: 17093
	public ProcessUrlActionFlags ᜁ;

	// Token: 0x040042C6 RID: 17094
	public bool ᜂ;

	// Token: 0x040042C7 RID: 17095
	public bool ᜃ;

	// Token: 0x040042C8 RID: 17096
	public string ᜄ;

	// Token: 0x040042C9 RID: 17097
	public URLACTION ᜅ;

	// Token: 0x040042CA RID: 17098
	public URLPOLICY ᜆ;
}
