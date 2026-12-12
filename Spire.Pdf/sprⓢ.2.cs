using System;
using System.IO;

// Token: 0x0200082B RID: 2091
internal class spr\u24E2
{
	// Token: 0x06003FEC RID: 16364 RVA: 0x00333C84 File Offset: 0x00332C84
	public spr\u24E2(Stream A_0)
	{
		this.ᜀ = new BinaryWriter(A_0);
	}

	// Token: 0x06003FED RID: 16365 RVA: 0x00333CA4 File Offset: 0x00332CA4
	public Stream ᜀ()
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
		return this.ᜀ.BaseStream;
	}

	// Token: 0x06003FEE RID: 16366 RVA: 0x00333CEC File Offset: 0x00332CEC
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
		this.ᜀ.Write(sprṝ.ᜁ(A_0));
	}

	// Token: 0x06003FEF RID: 16367 RVA: 0x00333D38 File Offset: 0x00332D38
	public void ᜀ(uint A_0)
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
		this.ᜀ.Write((int)sprṝ.ᜀ(A_0));
	}

	// Token: 0x06003FF0 RID: 16368 RVA: 0x00333D84 File Offset: 0x00332D84
	public void ᜃ(int A_0)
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
		this.ᜀ.Write(sprṝ.ᜀ((short)A_0));
	}

	// Token: 0x06003FF1 RID: 16369 RVA: 0x00333DD4 File Offset: 0x00332DD4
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
		this.ᜀ.Write(sprṝ.ᜀ((ushort)A_0));
	}

	// Token: 0x06003FF2 RID: 16370 RVA: 0x00333E24 File Offset: 0x00332E24
	public void ᜀ(int A_0)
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
		byte b = (byte)((A_0 & 16711680) >> 16);
		byte b2 = (byte)((A_0 & 65280) >> 8);
		byte b3 = (byte)(A_0 & 255);
		this.ᜀ.Write(b);
		this.ᜀ.Write(b2);
		this.ᜀ.Write(b3);
	}

	// Token: 0x06003FF3 RID: 16371 RVA: 0x00333EA4 File Offset: 0x00332EA4
	public void ᜀ(long A_0)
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
		this.ᜀ.Write(sprṝ.ᜁ(A_0));
	}

	// Token: 0x06003FF4 RID: 16372 RVA: 0x00333EF0 File Offset: 0x00332EF0
	public void ᜀ(byte A_0)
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
		this.ᜀ.Write(A_0);
	}

	// Token: 0x06003FF5 RID: 16373 RVA: 0x00333F38 File Offset: 0x00332F38
	public void ᜀ(byte[] A_0, int A_1, int A_2)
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
		this.ᜀ.Write(A_0, A_1, A_2);
	}

	// Token: 0x06003FF6 RID: 16374 RVA: 0x00333F84 File Offset: 0x00332F84
	public void ᜀ(byte[] A_0)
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
		this.ᜀ.Write(A_0, 0, A_0.Length);
	}

	// Token: 0x06003FF7 RID: 16375 RVA: 0x00333FD0 File Offset: 0x00332FD0
	public void ᜁ()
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
		this.ᜀ.Flush();
	}

	// Token: 0x04002DA6 RID: 11686
	private readonly BinaryWriter ᜀ;
}
