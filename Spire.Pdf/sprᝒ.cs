using System;

// Token: 0x02000779 RID: 1913
internal abstract class spr\u1752
{
	// Token: 0x060039C9 RID: 14793
	public abstract string ᜀ();

	// Token: 0x060039CA RID: 14794 RVA: 0x002EEBFC File Offset: 0x002EDBFC
	public virtual bool ᜀ(object A_0)
	{
		spr\u1752 spr_u;
		for (;;)
		{
			spr_u = A_0 as spr\u1752;
			if (spr_u != null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				break;
			}
			goto IL_004F;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return string.Compare(this.ᜀ(), spr_u.ᜀ()) == 0;
		IL_004F:
		return base.Equals(A_0);
	}

	// Token: 0x060039CB RID: 14795 RVA: 0x002EEC60 File Offset: 0x002EDC60
	public virtual int ᜅ()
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
		return this.ᜀ().GetHashCode();
	}
}
