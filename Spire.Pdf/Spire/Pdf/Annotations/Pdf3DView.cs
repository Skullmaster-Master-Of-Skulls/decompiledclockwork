using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents a attributes to be applied to the virtual camera associated with a 3D annotation. 
	/// </summary>
	// Token: 0x020000B2 RID: 178
	public class Pdf3DView : sprℓ
	{
		/// <summary>
		/// Gets or sets the background for this view.  
		/// </summary>
		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x0600065A RID: 1626 RVA: 0x0009B698 File Offset: 0x0009A698
		// (set) Token: 0x0600065B RID: 1627 RVA: 0x0009B6DC File Offset: 0x0009A6DC
		public Pdf3DBackground Background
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

		/// <summary>
		/// Gets or sets the 3D transformation matrix. 
		/// </summary>
		/// <value>A 12-element 3D transformation matrix that specifies a position and orientation of the camera in world coordinates. </value>
		/// <remarks>If the array has more than 12 elements, only the first 12 will be considered.</remarks>
		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x0009B720 File Offset: 0x0009A720
		// (set) Token: 0x0600065D RID: 1629 RVA: 0x0009B764 File Offset: 0x0009A764
		public float[] CameraToWorldMatrix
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
				return this.ᜂ;
			}
			set
			{
				int num = 14;
				for (;;)
				{
					this.ᜂ = value;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								if (this.ᜂ == null)
								{
									return;
								}
								break;
							}
							num2 = 1;
							continue;
						case 1:
							num2 = 3;
							continue;
						case 2:
							goto IL_00B1;
						case 3:
							if (this.ᜂ.Length < 12)
							{
								if (true)
								{
								}
								num2 = 2;
								continue;
							}
							return;
						}
						break;
					}
				}
				IL_00B1:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("쾋\uef8dﶏ\uf791\ue693\uf795첗\uf599쮛\uf19d튟캡삣\ueba5즧\udea9\udeab잭좯鲱\uf8b3펵횷\uddb9좻횽", num), PdfNamedAction.b("쾋\uef8dﶏ\uf791\ue693\uf795첗\uf599쮛\uf19d튟캡삣\ueba5즧\udea9\udeab잭좯銱햳쒵쪷\udbb9얻麽꺿ꟁꇃꋅ\ue8c7Ꟊꏋ볍뗏\uf2d1ꃓ뻕맗듙ﳛ뿝铟싡裣菥觧駩飫컭쇯샱퓳鏵铷鿹釻鯽滿瘁眃⠅", num));
			}
		}

		/// <summary>
		/// Gets or sets the center of orbit for 3D artwork. 
		/// </summary>
		/// <value>A non-negative number indicating a distance in the camera coordinate system along the z axis to the center of orbit for this view. </value>
		/// <remarks>If this value is negative, the viewer application must determine the center of orbit.</remarks>
		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x0009B824 File Offset: 0x0009A824
		// (set) Token: 0x0600065F RID: 1631 RVA: 0x0009B868 File Offset: 0x0009A868
		public float CenterOfOrbit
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
				return this.ᜈ;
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
				this.ᜈ = value;
			}
		}

		/// <summary>
		/// Gets the list of cross sections for this view. 
		/// <value>A list of PDF3DCrossSection objects available for this view.</value>
		/// </summary>
		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x0009B8AC File Offset: 0x0009A8AC
		public Pdf3DCrossSectionCollection CrossSections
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
				return this.ᜁ;
			}
		}

		/// <summary>
		/// Gets or sets the view's external name.
		/// </summary>
		/// <value>The external name of the view, suitable for presentation in a user interface.</value>
		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000661 RID: 1633 RVA: 0x0009B8F0 File Offset: 0x0009A8F0
		// (set) Token: 0x06000662 RID: 1634 RVA: 0x0009B934 File Offset: 0x0009A934
		public string ExternalName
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
				return this.ᜉ;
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
				this.ᜉ = value;
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000663 RID: 1635 RVA: 0x0009B978 File Offset: 0x0009A978
		// (set) Token: 0x06000664 RID: 1636 RVA: 0x0009B9BC File Offset: 0x0009A9BC
		public string InternalName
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
				return this.ᜊ;
			}
			set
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
				this.ᜊ = value;
			}
		}

		/// <summary>
		/// Gets or sets the Creates a new page and adds it as the last page of the document scheme for this view. 
		/// </summary>
		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000665 RID: 1637 RVA: 0x0009BA00 File Offset: 0x0009AA00
		// (set) Token: 0x06000666 RID: 1638 RVA: 0x0009BA44 File Offset: 0x0009AA44
		public Pdf3DLighting LightingScheme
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
				this.ᜃ = value;
			}
		}

		/// <summary>
		/// Gets the list of 3D nodes for this view. 
		/// </summary>
		/// <value>A list of PDF3DNode objects available for this view.</value>        
		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x0009BA88 File Offset: 0x0009AA88
		public Pdf3DNodeCollection Nodes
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
				return this.ᜄ;
			}
		}

		/// <summary>
		/// Gets or sets the projection for this view. 
		/// </summary>
		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x0009BACC File Offset: 0x0009AACC
		// (set) Token: 0x06000669 RID: 1641 RVA: 0x0009BB10 File Offset: 0x0009AB10
		public Pdf3DProjection Projection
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
				return this.ᜅ;
			}
			set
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
				this.ᜅ = value;
			}
		}

		/// <summary>
		/// Gets or sets the rendering mode for this view. 
		/// </summary>
		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x0009BB54 File Offset: 0x0009AB54
		// (set) Token: 0x0600066B RID: 1643 RVA: 0x0009BB98 File Offset: 0x0009AB98
		public Pdf3DRendermode RenderMode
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
				return this.ᜆ;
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
				this.ᜆ = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether nodes specified in the Nodes collection are returned to their original states (as specified in the 3D artwork) before applying transformation matrices and opacity settings specified in the node dictionaries. 
		/// </summary>
		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x0600066C RID: 1644 RVA: 0x0009BBDC File Offset: 0x0009ABDC
		// (set) Token: 0x0600066D RID: 1645 RVA: 0x0009BC20 File Offset: 0x0009AC20
		public bool ResetNodesState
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
				return this.ᜇ;
			}
			set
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
				this.ᜇ = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the view node.         
		/// </summary>
		/// <remarks>The view node in the content stream defines all the properties for viewing the 3D artwork. If both ViewNodeName and CameraToWorldMatrix are specified, then ViewNodeName takes precedence.</remarks>
		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x0009BC64 File Offset: 0x0009AC64
		// (set) Token: 0x0600066F RID: 1647 RVA: 0x0009BCA8 File Offset: 0x0009ACA8
		public string ViewNodeName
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
				return this.ᜋ;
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
				this.ᜋ = value;
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x0009BCEC File Offset: 0x0009ACEC
		internal spr\u1C3E Dictionary
		{
			get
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
				return this.ᜌ;
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06000671 RID: 1649 RVA: 0x0009BD30 File Offset: 0x0009AD30
		public Pdf3DView()
		{
			this.Initialize();
			this.ᜄ = new Pdf3DNodeCollection();
			this.ᜁ = new Pdf3DCrossSectionCollection();
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x0009BD6C File Offset: 0x0009AD6C
		protected virtual void Initialize()
		{
			int num = 16;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			this.ᜌ.ᜁ(new sprỨ(this.ᜀ));
			this.Dictionary.ᜀ(PdfNamedAction.b("\uda8d\ue98f\ue291\uf193", num), new spr\u2017(PdfNamedAction.b("붍풏쒑ﶓ\uf395\uef97", num)));
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x0009BDF4 File Offset: 0x0009ADF4
		private void ᜀ(object A_0, spr\u2353 A_1)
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
			this.Save();
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x0009BE38 File Offset: 0x0009AE38
		protected virtual void Save()
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				int num2 = 31;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.Dictionary.ᜀ(PdfNamedAction.b("쮅\udb87", num), new spr\u2017(PdfNamedAction.b("펅뮇캉", num)));
						this.Dictionary.ᜀ(PdfNamedAction.b("펅뮇캉\udc8b\uef8d\ue48f晴", num), new spr\u2017(this.ᜊ));
						num2 = 53;
						continue;
					case 1:
						if (this.ᜄ != null)
						{
							num2 = 18;
							continue;
						}
						goto IL_07D1;
					case 2:
						goto IL_0739;
					case 3:
					{
						spr\u2077 spr_u = new spr\u2077();
						int num3 = 0;
						if (true)
						{
						}
						num2 = 41;
						continue;
					}
					case 4:
						if (this.ᜋ != null)
						{
							num2 = 43;
							continue;
						}
						goto IL_02F5;
					case 5:
						if (this.ᜊ.Length > 0)
						{
							num2 = 19;
							continue;
						}
						goto IL_0405;
					case 6:
						goto IL_0529;
					case 7:
						this.Dictionary.ᜁ(PdfNamedAction.b("얅잇", num), new spr\u22BC(this.ᜈ));
						num2 = 38;
						continue;
					case 8:
						this.Dictionary.ᜀ(PdfNamedAction.b("\ude85욇", num), new sprᡧ(this.ᜉ));
						num2 = 50;
						continue;
					case 9:
						if (this.ᜀ != null)
						{
							num2 = 14;
							continue;
						}
						goto IL_0178;
					case 10:
						num2 = 15;
						continue;
					case 11:
					{
						int num3;
						if (num3 >= this.ᜄ.Count)
						{
							num2 = 37;
							continue;
						}
						spr\u2077 spr_u;
						spr_u.ᜀ(num3, new spr\u1736(this.ᜄ[num3]));
						num3++;
						num2 = 46;
						continue;
					}
					case 12:
						this.Dictionary.ᜀ(PdfNamedAction.b("횅", num), new spr\u1736(this.ᜅ));
						num2 = 2;
						continue;
					case 13:
						if (this.ᜁ != null)
						{
							num2 = 10;
							continue;
						}
						goto IL_046F;
					case 14:
						this.Dictionary.ᜀ(PdfNamedAction.b("쒅쾇", num), new spr\u1736(this.ᜀ));
						num2 = 28;
						continue;
					case 15:
						if (this.ᜁ.Count > 0)
						{
							num2 = 29;
							continue;
						}
						goto IL_046F;
					case 16:
						if (this.ᜈ > 0f)
						{
							num2 = 7;
							continue;
						}
						goto IL_0620;
					case 17:
					{
						spr\u2077 spr_u2;
						this.Dictionary.ᜁ(PdfNamedAction.b("얅몇\udd89", num), new spr\u2077(spr_u2));
						num2 = 48;
						continue;
					}
					case 18:
						num2 = 54;
						continue;
					case 19:
						this.Dictionary.ᜀ(PdfNamedAction.b("쾅욇", num), new sprᡧ(this.ᜊ));
						num2 = 21;
						continue;
					case 20:
						goto IL_05C7;
					case 21:
						goto IL_0405;
					case 22:
						if (this.ᜅ != null)
						{
							num2 = 12;
							continue;
						}
						goto IL_0739;
					case 23:
						goto IL_046F;
					case 24:
					{
						spr\u2077 spr_u3;
						this.Dictionary.ᜁ(PdfNamedAction.b("햅즇", num), new spr\u2077(spr_u3));
						num2 = 23;
						continue;
					}
					case 25:
						if (this.ᜆ != null)
						{
							num2 = 39;
							continue;
						}
						goto IL_0529;
					case 26:
					{
						int num4;
						if (num4 >= this.ᜂ.Length)
						{
							num2 = 17;
							continue;
						}
						spr\u2077 spr_u2;
						spr_u2.ᜀ(num4, new spr\u22BC(this.ᜂ[num4]));
						num4++;
						num2 = 20;
						continue;
					}
					case 27:
						num2 = 35;
						continue;
					case 28:
						goto IL_0178;
					case 29:
					{
						spr\u2077 spr_u3 = new spr\u2077();
						int num5 = 0;
						num2 = 52;
						continue;
					}
					case 30:
					{
						if (this.ᜂ == null)
						{
							num2 = 34;
							continue;
						}
						this.Dictionary.ᜀ(PdfNamedAction.b("쮅\udb87", num), new spr\u2017(PdfNamedAction.b("쮅", num)));
						spr\u2077 spr_u2 = new spr\u2077();
						int num4 = 0;
						num2 = 44;
						continue;
					}
					case 32:
						if (this.ᜊ != null)
						{
							num2 = 49;
							continue;
						}
						goto IL_0405;
					case 33:
						goto IL_0535;
					case 34:
						goto IL_0318;
					case 35:
						if (this.ᜉ.Length > 0)
						{
							num2 = 8;
							continue;
						}
						goto IL_0790;
					case 36:
						this.Dictionary.ᜀ(PdfNamedAction.b("쪅\udb87", num), new spr\u1736(this.ᜃ));
						num2 = 42;
						continue;
					case 37:
					{
						spr\u2077 spr_u;
						this.Dictionary.ᜁ(PdfNamedAction.b("종즇", num), new spr\u2077(spr_u));
						num2 = 51;
						continue;
					}
					case 38:
						goto IL_0620;
					case 39:
						this.Dictionary.ᜀ(PdfNamedAction.b("풅얇", num), new spr\u1736(this.ᜆ));
						num2 = 6;
						continue;
					case 40:
						goto IL_0599;
					case 41:
						goto IL_0761;
					case 42:
						goto IL_0266;
					case 43:
						num2 = 47;
						continue;
					case 44:
						goto IL_05C7;
					case 45:
					{
						int num5;
						if (num5 >= this.ᜁ.Count)
						{
							num2 = 24;
							continue;
						}
						spr\u2077 spr_u3;
						spr_u3.ᜀ(num5, new spr\u1736(this.ᜁ[num5]));
						num5++;
						num2 = 40;
						continue;
					}
					case 46:
						goto IL_0761;
					case 47:
						if (this.ᜋ.Length > 0)
						{
							num2 = 0;
							continue;
						}
						goto IL_02F5;
					case 48:
						goto IL_037C;
					case 49:
						num2 = 5;
						continue;
					case 50:
						goto IL_0790;
					case 51:
						goto IL_0377;
					case 52:
						goto IL_0599;
					case 53:
						goto IL_037C;
					case 54:
						if (this.ᜄ.Count > 0)
						{
							num2 = 3;
							continue;
						}
						goto IL_07D1;
					}
					if (this.ᜉ == null)
					{
						goto IL_0790;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0535;
					default:
						if (false)
						{
						}
						num2 = 27;
						continue;
					}
					IL_0178:
					num2 = 25;
					continue;
					IL_0266:
					num2 = 13;
					continue;
					IL_0535:
					if (this.ᜃ != null)
					{
						num2 = 36;
						continue;
					}
					goto IL_0266;
					IL_02F5:
					num2 = 30;
					continue;
					IL_037C:
					num2 = 16;
					continue;
					IL_0405:
					num2 = 4;
					continue;
					IL_046F:
					num2 = 1;
					continue;
					IL_0529:
					num2 = 33;
					continue;
					IL_0599:
					num2 = 45;
					continue;
					IL_05C7:
					num2 = 26;
					continue;
					IL_0620:
					num2 = 22;
					continue;
					IL_0739:
					num2 = 9;
					continue;
					IL_0761:
					num2 = 11;
					continue;
					IL_0790:
					num2 = 32;
				}
				IL_0318:
				throw new ArgumentNullException(PdfNamedAction.b("얅\ue987\ue789\ue98bﲍ\uf18f욑ﮓ솕\uf797\ue899\uf09b瞧\ued9f쎡킣풥솧튩", num), PdfNamedAction.b("쎅\ue187ﺉ\ue48b\ueb8d\ue28f늑슓ﾕﶗ\ued99튛\uf19d쒟잡\ueaa3장얧쾩貫솭슯銱\uf7b3ힵ햷\udfb9캻\udfbd钿귁鏃꧅뫇ꛉ\ua8cb菍뇏ꛑꛓ뿕ꃗ龎곛곝迟鋡臣铥鳧菩觫鷭탯鿱至藵賷\udaf9黻鯽\u20ff焁球挅欇按樋服甏瘑㨓", num));
				IL_0377:
				IL_07D1:
				this.Dictionary.ᜁ(PdfNamedAction.b("종\uda87", num), new spr\u1DD5(this.ᜇ));
				return;
			}
			}
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x0009C63C File Offset: 0x0009B63C
		spr\u23E2 sprℓ.Element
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
				return this.ᜌ;
			}
		}

		// Token: 0x04000610 RID: 1552
		private Pdf3DBackground ᜀ;

		// Token: 0x04000611 RID: 1553
		private Pdf3DCrossSectionCollection ᜁ;

		// Token: 0x04000612 RID: 1554
		private float[] ᜂ;

		// Token: 0x04000613 RID: 1555
		private Pdf3DLighting ᜃ;

		// Token: 0x04000614 RID: 1556
		private int \u2593\u0089\u0098\u0099;

		// Token: 0x04000615 RID: 1557
		private int \u25D8\u0094\u0087\u0085;

		// Token: 0x04000616 RID: 1558
		private Pdf3DNodeCollection ᜄ;

		// Token: 0x04000617 RID: 1559
		private Pdf3DProjection ᜅ;

		// Token: 0x04000618 RID: 1560
		private Pdf3DRendermode ᜆ;

		// Token: 0x04000619 RID: 1561
		private bool ᜇ;

		// Token: 0x0400061A RID: 1562
		private float ᜈ;

		// Token: 0x0400061B RID: 1563
		private float[] \u2593\u009D\u0085\u0098;

		// Token: 0x0400061C RID: 1564
		private string ᜉ;

		// Token: 0x0400061D RID: 1565
		private string ᜊ;

		// Token: 0x0400061E RID: 1566
		private string ᜋ;

		// Token: 0x0400061F RID: 1567
		private spr\u1C3E ᜌ = new spr\u1C3E();
	}
}
