using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002D5 RID: 725
	internal class DesignerExtenders
	{
		// Token: 0x06001CC8 RID: 7368 RVA: 0x000ADA10 File Offset: 0x000ABC10
		public DesignerExtenders(IExtenderProviderService ex)
		{
			this.extenderService = ex;
			if (this.providers == null)
			{
				this.providers = new IExtenderProvider[]
				{
					new DesignerExtenders.NameExtenderProvider(),
					new DesignerExtenders.NameInheritedExtenderProvider()
				};
			}
			for (int i = 0; i < this.providers.Length; i++)
			{
				ex.AddExtenderProvider(this.providers[i]);
			}
		}

		// Token: 0x06001CC9 RID: 7369 RVA: 0x000ADA70 File Offset: 0x000ABC70
		public void Dispose()
		{
			if (this.extenderService != null && this.providers != null)
			{
				for (int i = 0; i < this.providers.Length; i++)
				{
					this.extenderService.RemoveExtenderProvider(this.providers[i]);
				}
				this.providers = null;
				this.extenderService = null;
			}
		}

		// Token: 0x04001712 RID: 5906
		private IExtenderProvider[] providers;

		// Token: 0x04001713 RID: 5907
		private IExtenderProviderService extenderService;

		// Token: 0x02000569 RID: 1385
		[ProvideProperty("Name", typeof(IComponent))]
		private class NameExtenderProvider : IExtenderProvider
		{
			// Token: 0x060031B5 RID: 12725 RVA: 0x0000362F File Offset: 0x0000182F
			internal NameExtenderProvider()
			{
			}

			// Token: 0x060031B6 RID: 12726 RVA: 0x0010E06C File Offset: 0x0010C26C
			protected IComponent GetBaseComponent(object o)
			{
				if (this.baseComponent == null)
				{
					ISite site = ((IComponent)o).Site;
					if (site != null)
					{
						IDesignerHost designerHost = (IDesignerHost)site.GetService(typeof(IDesignerHost));
						if (designerHost != null)
						{
							this.baseComponent = designerHost.RootComponent;
						}
					}
				}
				return this.baseComponent;
			}

			// Token: 0x060031B7 RID: 12727 RVA: 0x0010E0BC File Offset: 0x0010C2BC
			public virtual bool CanExtend(object o)
			{
				IComponent component = this.GetBaseComponent(o);
				return component == o || TypeDescriptor.GetAttributes(o)[typeof(InheritanceAttribute)].Equals(InheritanceAttribute.NotInherited);
			}

			// Token: 0x060031B8 RID: 12728 RVA: 0x0010E0FC File Offset: 0x0010C2FC
			[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
			[ParenthesizePropertyName(true)]
			[MergableProperty(false)]
			[SRDescription("DesignerPropName")]
			[Category("Design")]
			public virtual string GetName(IComponent comp)
			{
				ISite site = comp.Site;
				if (site != null)
				{
					return site.Name;
				}
				return null;
			}

			// Token: 0x060031B9 RID: 12729 RVA: 0x0010E11C File Offset: 0x0010C31C
			public void SetName(IComponent comp, string newName)
			{
				ISite site = comp.Site;
				if (site != null)
				{
					site.Name = newName;
				}
			}

			// Token: 0x04002137 RID: 8503
			private IComponent baseComponent;
		}

		// Token: 0x0200056A RID: 1386
		private class NameInheritedExtenderProvider : DesignerExtenders.NameExtenderProvider
		{
			// Token: 0x060031BA RID: 12730 RVA: 0x0010E13A File Offset: 0x0010C33A
			internal NameInheritedExtenderProvider()
			{
			}

			// Token: 0x060031BB RID: 12731 RVA: 0x0010E144 File Offset: 0x0010C344
			public override bool CanExtend(object o)
			{
				IComponent baseComponent = base.GetBaseComponent(o);
				return baseComponent != o && !TypeDescriptor.GetAttributes(o)[typeof(InheritanceAttribute)].Equals(InheritanceAttribute.NotInherited);
			}

			// Token: 0x060031BC RID: 12732 RVA: 0x0010E183 File Offset: 0x0010C383
			[ReadOnly(true)]
			public override string GetName(IComponent comp)
			{
				return base.GetName(comp);
			}
		}
	}
}
