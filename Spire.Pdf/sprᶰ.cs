using System;
using System.IO;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x02000553 RID: 1363
internal class spr\u1DB0
{
	// Token: 0x06002544 RID: 9540 RVA: 0x001CD448 File Offset: 0x001CC448
	public spr\u1DB0(sprᰅ A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x06002545 RID: 9541 RVA: 0x001CD464 File Offset: 0x001CC464
	private sprᣵ ᜂ()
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
		return this.ᜀ.ᜂ();
	}

	// Token: 0x06002546 RID: 9542 RVA: 0x001CD4AC File Offset: 0x001CC4AC
	private sprὯ ᜁ()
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
		return this.ᜀ.ᜄ();
	}

	// Token: 0x06002547 RID: 9543 RVA: 0x001CD4F4 File Offset: 0x001CC4F4
	public void ᜃ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				bool flag = this.ᜂ().ᜈ().ᜀ(0);
				EmfPlusObjectType emfPlusObjectType = (EmfPlusObjectType)this.ᜂ().ᜈ().ᜀ(1, 7);
				int num = this.ᜂ().ᜈ().ᜀ(8, 15);
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (flag)
						{
							if (true)
							{
							}
							num2 = 3;
							continue;
						}
						this.ᜁ = this.ᜂ().ᜁ();
						byte[] array = this.ᜁ().ReadBytes(this.ᜂ().ᜁ());
						this.ᜂ.Write(array, 0, array.Length);
						this.ᜀ();
						num2 = 5;
						continue;
					}
					case 1:
						if (this.ᜅ)
						{
							num2 = 4;
							continue;
						}
						this.ᜂ = new MemoryStream();
						this.ᜃ = num;
						this.ᜄ = emfPlusObjectType;
						num2 = 0;
						continue;
					case 2:
						if (flag)
						{
							num2 = 7;
							continue;
						}
						goto IL_00DB;
					case 3:
						goto IL_0203;
					case 4:
					{
						this.ᜁ().ReadInt32();
						byte[] array2 = this.ᜁ().ReadBytes(this.ᜂ().ᜁ() - 4);
						this.ᜂ.Write(array2, 0, array2.Length);
						num2 = 2;
						continue;
					}
					case 5:
						goto IL_0181;
					case 6:
						if (this.ᜂ.Length >= (long)this.ᜁ)
						{
							num2 = 8;
							continue;
						}
						return;
					case 7:
						num2 = 6;
						continue;
					case 8:
						goto IL_01BF;
					}
					break;
				}
			}
			IL_00DB:
			this.ᜀ();
			return;
			IL_0181:
			return;
			IL_01BF:
			goto IL_00DB;
			IL_0203:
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
				this.ᜅ = true;
				this.ᜁ = this.ᜁ().ReadInt32();
				byte[] array3 = this.ᜁ().ReadBytes(this.ᜂ().ᜁ() - 4);
				this.ᜂ.Write(array3, 0, array3.Length);
				return;
			}
			}
			return;
		}
	}

	// Token: 0x06002548 RID: 9544 RVA: 0x001CD728 File Offset: 0x001CC728
	private void ᜀ()
	{
		object obj;
		for (;;)
		{
			this.ᜂ.Position = 0L;
			sprᰜ sprᰜ = new sprᰜ(this.ᜂ, this.ᜀ);
			obj = sprᰜ.ᜀ(this.ᜄ, (int)this.ᜂ.Length);
			if (obj == null)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			}
			goto Block_1;
		}
		return;
		Block_1:
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜀ.ᜃ().ᜀ(this.ᜃ, obj);
		spr\u1CC6.ᜀ(this.ᜂ);
		this.ᜂ = null;
		this.ᜅ = false;
	}

	// Token: 0x04001ED9 RID: 7897
	private readonly sprᰅ ᜀ;

	// Token: 0x04001EDA RID: 7898
	private int ᜁ;

	// Token: 0x04001EDB RID: 7899
	private MemoryStream ᜂ;

	// Token: 0x04001EDC RID: 7900
	private int ᜃ;

	// Token: 0x04001EDD RID: 7901
	private EmfPlusObjectType ᜄ;

	// Token: 0x04001EDE RID: 7902
	private bool ᜅ;
}
