using System;

namespace Spire.Pdf.Actions
{
	/// <summary>
	/// Represents Pdf form's reset action.
	/// </summary>
	/// <remarks>This action allows a user to reset the form fields to their default values. </remarks>
	// Token: 0x02000F8D RID: 3981
	public class PdfResetAction : PdfFormAction
	{
		/// <summary>
		/// Gets or sets a value indicating whether fields contained in Fields
		/// collection will be included for resetting.
		/// </summary>
		/// <value><c>true</c> if include; otherwise, <c>false</c>.</value>
		/// <remarks>
		/// If Include property is true, only the fields in this collection will be reset.
		/// If Include property is false, the fields in this collection are not reset
		/// and only the remaining form fields are reset.
		/// If the collection is null or empty, then all the form fields are reset
		/// and the Include property is ignored.
		/// </remarks>
		// Token: 0x17000C74 RID: 3188
		// (get) Token: 0x060075BB RID: 30139 RVA: 0x005F1330 File Offset: 0x005F0330
		// (set) Token: 0x060075BC RID: 30140 RVA: 0x005F1374 File Offset: 0x005F0374
		public override bool Include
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
				return base.Include;
			}
			set
			{
				int num = 18;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						base.Dictionary.ᜀ(PdfNamedAction.b("횏ﺑ\uf593\uf195\ueb97", num), base.Include ? 0 : 1);
						num2 = 0;
						continue;
					case 3:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							base.Include = value;
							num2 = 1;
							continue;
						}
						break;
					}
					if (base.Include == value)
					{
						break;
					}
					num2 = 3;
				}
			}
		}

		// Token: 0x060075BD RID: 30141 RVA: 0x005F1430 File Offset: 0x005F0430
		protected override void Initialize()
		{
			int num = 7;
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
			base.Dictionary.ᜁ(PdfNamedAction.b("횄", num), new spr\u2017(PdfNamedAction.b("힄\ue286愈\uee8a歷즎ﺐ\ue192\uf894", num)));
		}
	}
}
