using System;
using System.Xml;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Xmp
{
	/// <summary>
	/// Base class for the xmp entities.
	/// </summary>
	// Token: 0x02000182 RID: 386
	public abstract class XmpEntityBase
	{
		// Token: 0x06000B04 RID: 2820 RVA: 0x000BE2EC File Offset: 0x000BD2EC
		protected internal XmpEntityBase(XmlNode parent, string prefix, string localName, string namespaceURI)
		{
			int num = 9;
			base..ctor();
			if (parent == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf786\ue888力\ue88c\ue18e\ue590", num));
			}
			if (localName == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ueb86\ue688\ue88a\uec8c\ue38e\udf90\uf292\uf894\uf296", num));
			}
			this.ᜀ = parent;
			this.ᜁ = prefix;
			this.ᜂ = localName;
			this.ᜃ = namespaceURI;
		}

		/// <summary>
		/// Gets Xml data of the entity.
		/// </summary>
		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000B05 RID: 2821 RVA: 0x000BE358 File Offset: 0x000BD358
		public XmlElement XmlData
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
				return this.GetEntityXml();
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000B06 RID: 2822 RVA: 0x000BE39C File Offset: 0x000BD39C
		protected internal bool Exists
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
				return this.CheckIfExists();
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000B07 RID: 2823 RVA: 0x000BE3E0 File Offset: 0x000BD3E0
		protected internal XmlNode EntityParent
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
				return this.ᜀ;
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000B08 RID: 2824 RVA: 0x000BE424 File Offset: 0x000BD424
		protected internal string EntityPrefix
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
				return this.ᜁ;
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000B09 RID: 2825 RVA: 0x000BE468 File Offset: 0x000BD468
		protected internal string EntityName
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
				return this.ᜂ;
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000B0A RID: 2826 RVA: 0x000BE4AC File Offset: 0x000BD4AC
		protected internal string EntityNamespaceURI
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
				return this.ᜃ;
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000B0B RID: 2827 RVA: 0x000BE4F0 File Offset: 0x000BD4F0
		protected bool SuspendInitialization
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
				return this.GetSuspend();
			}
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x000BE534 File Offset: 0x000BD534
		protected virtual void Initialize()
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					num = 3;
					continue;
				case 2:
					this.CreateEntity();
					num = 0;
					continue;
				case 3:
					if (true)
					{
					}
					if (this.Exists)
					{
						return;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002C;
					default:
						if (false)
						{
						}
						num = 2;
						continue;
					}
					break;
				}
				goto IL_0024;
				IL_002C:
				num = 1;
				continue;
				IL_0024:
				if (!this.SuspendInitialization)
				{
					goto IL_002C;
				}
				break;
			}
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x000BE5D4 File Offset: 0x000BD5D4
		protected virtual bool CheckIfExists()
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
			return this.GetEntityXml() != null;
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x000BE620 File Offset: 0x000BD620
		protected virtual bool GetSuspend()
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
			return false;
		}

		// Token: 0x06000B0F RID: 2831
		protected abstract void CreateEntity();

		// Token: 0x06000B10 RID: 2832
		protected abstract XmlElement GetEntityXml();

		// Token: 0x06000B11 RID: 2833 RVA: 0x000BE65C File Offset: 0x000BD65C
		internal void ᜀ(XmlNode A_0)
		{
			int num = 19;
			if (true)
			{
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
				if (A_0 != null)
				{
					this.ᜀ = A_0;
					return;
				}
				break;
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue190\uf292\ue794\uf296\uf798\uef9a", num));
		}

		// Token: 0x04000B46 RID: 2886
		private XmlNode ᜀ;

		// Token: 0x04000B47 RID: 2887
		private string[] \u25D9\u008C\u00A1\u0097;

		// Token: 0x04000B48 RID: 2888
		private string ᜁ;

		// Token: 0x04000B49 RID: 2889
		private string ᜂ;

		// Token: 0x04000B4A RID: 2890
		private string ᜃ;
	}
}
