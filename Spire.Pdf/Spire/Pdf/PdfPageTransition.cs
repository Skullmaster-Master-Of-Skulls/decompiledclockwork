using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf
{
	/// <summary>
	/// Represents parameters how to display the page in the presentation mode.
	/// </summary>
	// Token: 0x02000DF8 RID: 3576
	public class PdfPageTransition : sprℓ, ICloneable
	{
		/// <summary>
		/// Gets or sets the transition style to use when moving to this page from another 
		/// during a presentation.
		/// </summary>
		/// <value>The style.</value>
		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06006A28 RID: 27176 RVA: 0x00561878 File Offset: 0x00560878
		// (set) Token: 0x06006A29 RID: 27177 RVA: 0x005618BC File Offset: 0x005608BC
		public PdfTransitionStyle Style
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
			set
			{
				int num = 18;
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜁ = value;
				this.ᜀ.ᜁ(PdfNamedAction.b("쎏", num), new spr\u2017(this.ᜀ(this.ᜁ)));
			}
		}

		/// <summary>
		/// Gets or sets the duration of the transition effect, in seconds.
		/// </summary>
		/// <value>The transition duration.</value>
		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x06006A2A RID: 27178 RVA: 0x00561934 File Offset: 0x00560934
		// (set) Token: 0x06006A2B RID: 27179 RVA: 0x00561978 File Offset: 0x00560978
		public float Duration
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
				int num = 11;
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜂ = value;
				this.ᜀ.ᜁ(PdfNamedAction.b("춈", num), new spr\u22BC(this.ᜂ));
			}
		}

		/// <summary>
		/// Gets or sets the dimension in which the specified transition effect occurs.
		/// </summary>
		/// <value>The dimension.</value>
		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x06006A2C RID: 27180 RVA: 0x005619E8 File Offset: 0x005609E8
		// (set) Token: 0x06006A2D RID: 27181 RVA: 0x00561A2C File Offset: 0x00560A2C
		public PdfTransitionDimension Dimension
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
				int num = 5;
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
				this.ᜀ.ᜁ(PdfNamedAction.b("잂\ue884", num), new spr\u2017(this.ᜀ(this.ᜃ)));
			}
		}

		/// <summary>
		/// Gets or sets the the direction of motion for the specified transition effect.
		/// </summary>
		/// <value>The motion.</value>
		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x06006A2E RID: 27182 RVA: 0x00561AA4 File Offset: 0x00560AA4
		// (set) Token: 0x06006A2F RID: 27183 RVA: 0x00561AE8 File Offset: 0x00560AE8
		public PdfTransitionMotion Motion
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
			set
			{
				int num = 12;
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜄ = value;
				this.ᜀ.ᜁ(PdfNamedAction.b("잉", num), new spr\u2017(this.ᜀ(this.ᜄ)));
			}
		}

		/// <summary>
		/// The direction in which the specified transition effect moves, expressed in degrees counter 
		/// clockwise starting from a left-to-right direction. (This differs from the page objects 
		/// Rotate property, which is measured clockwise from the top.)
		/// </summary>
		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x06006A30 RID: 27184 RVA: 0x00561B60 File Offset: 0x00560B60
		// (set) Token: 0x06006A31 RID: 27185 RVA: 0x00561BA4 File Offset: 0x00560BA4
		public PdfTransitionDirection Direction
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
				this.ᜅ = value;
				this.ᜀ.ᜁ(PdfNamedAction.b("쪍憐", num), new spr\u22BC((int)this.ᜅ));
			}
		}

		/// <summary>
		/// Gets or sets the starting or ending scale at which the changes are drawn. 
		/// If Motion property specifies an inward transition, the scale of the changes drawn progresses 
		/// from Scale to 1.0 over the course of the transition. If Motion specifies an outward 
		/// transition, the scale of the changes drawn progresses from 1.0 to Scale over the course 
		/// of the transition.
		/// </summary>
		/// <remarks>
		/// This property has effect for Fly transition style only.
		/// </remarks>
		/// <value>The scale.</value>
		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x06006A32 RID: 27186 RVA: 0x00561C14 File Offset: 0x00560C14
		// (set) Token: 0x06006A33 RID: 27187 RVA: 0x00561C58 File Offset: 0x00560C58
		public float Scale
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
				return this.ᜆ;
			}
			set
			{
				int num = 19;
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
				this.ᜀ.ᜁ(PdfNamedAction.b("슐삒", num), new spr\u22BC(this.ᜆ));
			}
		}

		/// <summary>
		/// Gets or sets The pages display duration (also called its advance timing): the maximum 
		/// length of time, in seconds, that the page is displayed during presentations before 
		/// the viewer application automatically advances to the next page. By default, 
		/// the viewer does not advance automatically.
		/// </summary>
		/// <value>The page duration.</value>
		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x06006A34 RID: 27188 RVA: 0x00561CC8 File Offset: 0x00560CC8
		// (set) Token: 0x06006A35 RID: 27189 RVA: 0x00561D0C File Offset: 0x00560D0C
		public float PageDuration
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
				return this.ᜇ;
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
				this.ᜇ = value;
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006A36 RID: 27190 RVA: 0x00561D50 File Offset: 0x00560D50
		public PdfPageTransition()
		{
			int num = 8;
			this.ᜀ = new spr\u1C3E();
			this.ᜁ = PdfTransitionStyle.Replace;
			this.ᜂ = 1f;
			this.ᜆ = 1f;
			base..ctor();
			this.ᜀ.ᜁ(PdfNamedAction.b("튅\uf187憎\ue98b", num), new spr\u2017(PdfNamedAction.b("튅慎\ueb89\ue28bﶍ", num)));
		}

		// Token: 0x06006A37 RID: 27191 RVA: 0x00561DC0 File Offset: 0x00560DC0
		private string ᜀ(PdfTransitionMotion A_0)
		{
			int num = 13;
			switch (A_0)
			{
			case PdfTransitionMotion.Outward:
				return PdfNamedAction.b("쒊", num);
			}
			IL_0019:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0019;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				return PdfNamedAction.b("슊", num);
			}
		}

		// Token: 0x06006A38 RID: 27192 RVA: 0x00561E34 File Offset: 0x00560E34
		private string ᜀ(PdfTransitionDimension A_0)
		{
			int num = 10;
			if (true)
			{
			}
			switch (A_0)
			{
			case PdfTransitionDimension.Vertical:
				return PdfNamedAction.b("\ude87", num);
			}
			IL_0021:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0021;
			default:
				if (false)
				{
				}
				return PdfNamedAction.b("삇", num);
			}
		}

		// Token: 0x06006A39 RID: 27193 RVA: 0x00561EA8 File Offset: 0x00560EA8
		private string ᜀ(PdfTransitionStyle A_0)
		{
			int num = 4;
			if (A_0 == PdfTransitionStyle.Replace)
			{
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_002F;
					}
				}
				IL_002F:
				if (false)
				{
				}
				if (true)
				{
				}
				return PdfNamedAction.b("킁", num);
			}
			return A_0.ToString();
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x06006A3A RID: 27194 RVA: 0x00561F0C File Offset: 0x00560F0C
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
				return this.ᜀ;
			}
		}

		/// <summary>
		/// Creates a new object that is a copy of the current instance.
		/// </summary>
		/// <returns>
		/// A new object that is a copy of this instance.
		/// </returns>
		// Token: 0x06006A3B RID: 27195 RVA: 0x00561F50 File Offset: 0x00560F50
		public object Clone()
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
			return base.MemberwiseClone();
		}

		// Token: 0x0400547B RID: 21627
		private float \u2460\u0098\u0096\u00AE;

		// Token: 0x0400547C RID: 21628
		private spr\u1C3E ᜀ;

		// Token: 0x0400547D RID: 21629
		private byte \u2609\u009Dª\u009A;

		// Token: 0x0400547E RID: 21630
		private PdfTransitionStyle ᜁ;

		// Token: 0x0400547F RID: 21631
		private float ᜂ;

		// Token: 0x04005480 RID: 21632
		private PdfTransitionDimension ᜃ;

		// Token: 0x04005481 RID: 21633
		private PdfTransitionMotion ᜄ;

		// Token: 0x04005482 RID: 21634
		private float[] \u2609\u0087\u0098\u00A8;

		// Token: 0x04005483 RID: 21635
		private PdfTransitionDirection ᜅ;

		// Token: 0x04005484 RID: 21636
		private int[] \u2593\u0082\u0097\u00AF;

		// Token: 0x04005485 RID: 21637
		private float ᜆ;

		// Token: 0x04005486 RID: 21638
		private long[] \u2609\u007F\u007F\u00B0;

		// Token: 0x04005487 RID: 21639
		private float ᜇ;
	}
}
