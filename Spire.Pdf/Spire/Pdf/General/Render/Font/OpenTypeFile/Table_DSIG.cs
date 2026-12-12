using System;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x0200030E RID: 782
	public class Table_DSIG : OpenTypeTable
	{
		// Token: 0x0600131E RID: 4894 RVA: 0x000F9CE8 File Offset: 0x000F8CE8
		public Table_DSIG(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x0600131F RID: 4895 RVA: 0x000F9D00 File Offset: 0x000F8D00
		public override OpenTypeTable.DataCache GetCache()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.m_cache = new Table_DSIG.DSIG_cache();
					goto IL_0067;
				case 2:
					goto IL_006F;
				}
				if (true)
				{
				}
				if (this.m_cache != null)
				{
					break;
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
					num = 0;
					continue;
				}
				IL_0067:
				num = 2;
			}
			IL_006F:
			return this.m_cache;
		}

		// Token: 0x06001320 RID: 4896 RVA: 0x000F9D84 File Offset: 0x000F8D84
		public Table_DSIG.SigFormatOffset GetSigFormatOffset(uint i)
		{
			Table_DSIG.SigFormatOffset sigFormatOffset;
			for (;;)
			{
				sigFormatOffset = null;
				if (true)
				{
				}
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (i < (uint)this.usNumSigs)
						{
							goto IL_0032;
						}
						return sigFormatOffset;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0032;
						default:
						{
							if (false)
							{
							}
							sigFormatOffset = new Table_DSIG.SigFormatOffset();
							uint num2 = 8U + i * 12U;
							sigFormatOffset.ulFormat = this.m_bufTable.GetUint(num2);
							sigFormatOffset.ulLength = this.m_bufTable.GetUint(num2 + 4U);
							sigFormatOffset.ulOffset = this.m_bufTable.GetUint(num2 + 8U);
							num = 2;
							continue;
						}
						}
						break;
					case 2:
						return sigFormatOffset;
					}
					break;
					IL_0032:
					num = 1;
				}
			}
			return sigFormatOffset;
		}

		// Token: 0x06001321 RID: 4897 RVA: 0x000F9E48 File Offset: 0x000F8E48
		public Table_DSIG.SignatureBlock GetSignatureBlock(uint i)
		{
			Table_DSIG.SignatureBlock signatureBlock;
			for (;;)
			{
				signatureBlock = null;
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (i < (uint)this.usNumSigs)
						{
							goto IL_002A;
						}
						return signatureBlock;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_002A;
						default:
						{
							if (false)
							{
							}
							Table_DSIG.SigFormatOffset sigFormatOffset = this.GetSigFormatOffset(i);
							signatureBlock = new Table_DSIG.SignatureBlock
							{
								usReserved1 = this.m_bufTable.GetUshort(sigFormatOffset.ulOffset),
								usReserved2 = this.m_bufTable.GetUshort(sigFormatOffset.ulOffset + 2U),
								cbSignature = this.m_bufTable.GetUint(sigFormatOffset.ulOffset + 4U),
								bSignature = new byte[signatureBlock.cbSignature]
							};
							Buffer.BlockCopy(this.m_bufTable.GetBuffer(), (int)(sigFormatOffset.ulOffset + 8U), signatureBlock.bSignature, 0, (int)signatureBlock.cbSignature);
							if (true)
							{
							}
							num = 2;
							continue;
						}
						}
						break;
					case 2:
						return signatureBlock;
					}
					break;
					IL_002A:
					num = 1;
				}
			}
			return signatureBlock;
		}

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x06001322 RID: 4898 RVA: 0x000F9F58 File Offset: 0x000F8F58
		public uint ulVersion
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
				return this.m_bufTable.GetUint(0U);
			}
		}

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x06001323 RID: 4899 RVA: 0x000F9FA0 File Offset: 0x000F8FA0
		public ushort usFlag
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
				return this.m_bufTable.GetUshort(6U);
			}
		}

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x06001324 RID: 4900 RVA: 0x000F9FE8 File Offset: 0x000F8FE8
		public ushort usNumSigs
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
				return this.m_bufTable.GetUshort(4U);
			}
		}

		// Token: 0x0200030F RID: 783
		public class DSIG_cache : OpenTypeTable.DataCache
		{
			// Token: 0x06001325 RID: 4901 RVA: 0x000FA030 File Offset: 0x000F9030
			public override OpenTypeTable GenerateTable()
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
				return null;
			}
		}

		// Token: 0x02000310 RID: 784
		public enum FieldOffsets
		{
			// Token: 0x04001322 RID: 4898
			ulVersion,
			// Token: 0x04001323 RID: 4899
			usFlag = 6,
			// Token: 0x04001324 RID: 4900
			usNumSigs = 4
		}

		// Token: 0x02000311 RID: 785
		public class SigFormatOffset
		{
			// Token: 0x04001325 RID: 4901
			public uint ulFormat;

			// Token: 0x04001326 RID: 4902
			private byte[] \u25D8\u0085\u00AD\u0082;

			// Token: 0x04001327 RID: 4903
			public uint ulLength;

			// Token: 0x04001328 RID: 4904
			private long \u2460\u00A2\u00B0\u00B0;

			// Token: 0x04001329 RID: 4905
			private bool \u2460\u009B\u009C\u00A0;

			// Token: 0x0400132A RID: 4906
			public uint ulOffset;
		}

		// Token: 0x02000312 RID: 786
		public class SignatureBlock
		{
			// Token: 0x0400132B RID: 4907
			public byte[] bSignature;

			// Token: 0x0400132C RID: 4908
			public uint cbSignature;

			// Token: 0x0400132D RID: 4909
			public ushort usReserved1;

			// Token: 0x0400132E RID: 4910
			private int[] \u25D9\u00A8\u00AE\u0083;

			// Token: 0x0400132F RID: 4911
			private float \u2609\u00A7\u0088\u00A9;

			// Token: 0x04001330 RID: 4912
			private float[] \u25D9\u0090\u00AC\u00A9;

			// Token: 0x04001331 RID: 4913
			private bool[] \u2593\u00A7\u0087\u00A5;

			// Token: 0x04001332 RID: 4914
			public ushort usReserved2;
		}
	}
}
