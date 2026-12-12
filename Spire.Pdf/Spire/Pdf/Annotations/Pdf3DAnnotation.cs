using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the 3D annotation for a PDF document.
	/// </summary>
	// Token: 0x020000BA RID: 186
	public class Pdf3DAnnotation : PdfFileAnnotation
	{
		/// <summary>
		/// Gets the list of available views for the current 3D artwork.
		/// </summary>
		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060006A2 RID: 1698 RVA: 0x0009D6A4 File Offset: 0x0009C6A4
		public Pdf3DViewCollection Views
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
				return this.ᜁ.ᜂ().ᜇ();
			}
		}

		/// <summary>
		/// Gets or sets the default view.
		/// </summary>
		/// <value>The default view.</value>
		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x0009D6F0 File Offset: 0x0009C6F0
		// (set) Token: 0x060006A4 RID: 1700 RVA: 0x0009D73C File Offset: 0x0009C73C
		public int DefaultView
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
				return this.ᜁ.ᜂ().ᜁ();
			}
			set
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
				this.ᜁ.ᜂ().ᜀ(value);
			}
		}

		/// <summary>
		/// Gets or sets the code to execute when the 3D artwork is instantiated. 
		/// <value>Javascript code to be executed when the 3D artwork is instantiated.</value>
		/// </summary>
		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060006A5 RID: 1701 RVA: 0x0009D788 File Offset: 0x0009C788
		// (set) Token: 0x060006A6 RID: 1702 RVA: 0x0009D7D4 File Offset: 0x0009C7D4
		public string OnInstantiate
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
				return this.ᜁ.ᜂ().ᜅ();
			}
			set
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
				this.ᜁ.ᜂ().ᜂ(value);
			}
		}

		/// <summary>
		/// Gets or sets the activation options for the annotation. 
		/// </summary>
		/// <remarks>Defines the times at which the annotation should be activated and deactivated and the state of the 3D artwork instance at those times.</remarks>
		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060006A7 RID: 1703 RVA: 0x0009D820 File Offset: 0x0009C820
		// (set) Token: 0x060006A8 RID: 1704 RVA: 0x0009D864 File Offset: 0x0009C864
		public Pdf3DActivation Activation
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
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜀ = value;
			}
		}

		/// <value>Filename with Full path</value>
		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060006A9 RID: 1705 RVA: 0x0009D8A8 File Offset: 0x0009C8A8
		// (set) Token: 0x060006AA RID: 1706 RVA: 0x0009D8F0 File Offset: 0x0009C8F0
		public override string FileName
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
				return this.ᜁ.ᜃ();
			}
			set
			{
				int num = 12;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (value.Length == 0)
						{
							num2 = 6;
							continue;
						}
						num2 = 1;
						continue;
					case 1:
						if (this.ᜁ.ᜃ() != value)
						{
							num2 = 2;
							continue;
						}
						return;
					case 2:
						this.ᜁ.ᜀ(value);
						num2 = 4;
						continue;
					case 3:
						goto IL_004A;
					case 4:
						goto IL_00BB;
					case 6:
						goto IL_00FA;
					}
					if (value == null)
					{
						num2 = 3;
					}
					else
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
							num2 = 0;
							break;
						}
					}
				}
				IL_004A:
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("첉\ue58b\ue28d\uf58f\udc91\uf593ﮕﶗ", num));
				IL_00BB:
				return;
				IL_00FA:
				throw new ArgumentException(PdfNamedAction.b("첉\ue58b\ue28d\uf58f\udc91\uf593ﮕﶗ몙ﾛﾝ캟芡쪣즥\udca7誩캫쮭邯ힱ\ud9b3욵첷쎹", num));
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="rectangle">Bounds of the annotation.</param>
		// Token: 0x060006AB RID: 1707 RVA: 0x0009D9FC File Offset: 0x0009C9FC
		public Pdf3DAnnotation(RectangleF rectangle)
			: base(rectangle)
		{
		}

		/// <param name="rectangle">Bounds of the annotation.</param>
		/// <param name="fileName">Name of the sound file.</param>
		// Token: 0x060006AC RID: 1708 RVA: 0x0009DA10 File Offset: 0x0009CA10
		public Pdf3DAnnotation(RectangleF rectangle, string fileName)
		{
			int num = 13;
			base..ctor(rectangle);
			if (fileName == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ued8a\ue48c\ue38e\uf490\udd92\uf494殺ﲘ", num));
			}
			this.ᜁ = new sprᮈ(fileName);
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x0009DA54 File Offset: 0x0009CA54
		protected override void Initialize()
		{
			int num = 15;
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
			base.Dictionary.ᜁ(PdfNamedAction.b("\ude8c搜\uf390\ue792\uec94\ue796ﲘ", num), new spr\u2017(PdfNamedAction.b("뺌쮎", num)));
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x0009DACC File Offset: 0x0009CACC
		protected override void Save()
		{
			int num = 13;
			for (;;)
			{
				base.Save();
				base.Dictionary.ᜁ(PdfNamedAction.b("뢊즌쮎", num), new spr\u1736(this.ᜁ));
				int num2 = 0;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						if (this.ᜀ != null)
						{
							num2 = 3;
							continue;
						}
						goto IL_00CC;
					case 1:
						if (this.ᜂ != null)
						{
							goto IL_00DF;
						}
						return;
					case 2:
						base.Dictionary.ᜀ(PdfNamedAction.b("쪊\udd8c꾎뺐\udd92", num), new spr\u1736(this.ᜂ));
						num2 = 4;
						continue;
					case 3:
						base.Dictionary.ᜀ(PdfNamedAction.b("뢊즌캎", num), new spr\u1736(this.ᜀ));
						num2 = 5;
						continue;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00DF;
						default:
							goto IL_00C4;
						}
						break;
					case 5:
						goto IL_00CC;
					}
					break;
					IL_00CC:
					num2 = 1;
					continue;
					IL_00DF:
					num2 = 2;
				}
			}
			IL_00C4:
			if (false)
			{
			}
		}

		// Token: 0x0400063A RID: 1594
		private long \u25D8\u00AB\u009D\u0092;

		// Token: 0x0400063B RID: 1595
		private new Pdf3DActivation ᜀ;

		// Token: 0x0400063C RID: 1596
		private string[] \u2460\u00AF\u0083\u00AB;

		// Token: 0x0400063D RID: 1597
		private long[] \u25D9\u0096\u0096\u008F;

		// Token: 0x0400063E RID: 1598
		private new sprᮈ ᜁ;

		// Token: 0x0400063F RID: 1599
		private int \u25D9\u009A\u0097\u0081;

		// Token: 0x04000640 RID: 1600
		private PdfTemplate ᜂ;
	}
}
