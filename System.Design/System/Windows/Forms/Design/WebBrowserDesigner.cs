using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

namespace System.Windows.Forms.Design
{
	// Token: 0x0200036D RID: 877
	internal class WebBrowserDesigner : AxDesigner
	{
		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x060023EB RID: 9195 RVA: 0x000E0363 File Offset: 0x000DE563
		// (set) Token: 0x060023EC RID: 9196 RVA: 0x000E037A File Offset: 0x000DE57A
		public Uri Url
		{
			get
			{
				return (Uri)base.ShadowProperties["Url"];
			}
			set
			{
				base.ShadowProperties["Url"] = value;
			}
		}

		// Token: 0x060023ED RID: 9197 RVA: 0x000E0390 File Offset: 0x000DE590
		public override void Initialize(IComponent c)
		{
			WebBrowser webBrowser = c as WebBrowser;
			this.Url = webBrowser.Url;
			webBrowser.Url = new Uri("about:blank");
			base.Initialize(c);
			webBrowser.Url = null;
		}

		// Token: 0x060023EE RID: 9198 RVA: 0x000E03D0 File Offset: 0x000DE5D0
		public override void InitializeNewComponent(IDictionary defaultValues)
		{
			base.InitializeNewComponent(defaultValues);
			WebBrowser webBrowser = (WebBrowser)base.Component;
			if (webBrowser != null)
			{
				webBrowser.MinimumSize = new Size(20, 20);
			}
		}

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x060023EF RID: 9199 RVA: 0x000CE5E8 File Offset: 0x000CC7E8
		protected override InheritanceAttribute InheritanceAttribute
		{
			get
			{
				if (base.InheritanceAttribute == InheritanceAttribute.Inherited)
				{
					return InheritanceAttribute.InheritedReadOnly;
				}
				return base.InheritanceAttribute;
			}
		}

		// Token: 0x060023F0 RID: 9200 RVA: 0x000E0404 File Offset: 0x000DE604
		protected override void PreFilterProperties(IDictionary properties)
		{
			base.PreFilterProperties(properties);
			string[] array = new string[] { "Url" };
			Attribute[] array2 = new Attribute[0];
			for (int i = 0; i < array.Length; i++)
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)properties[array[i]];
				if (propertyDescriptor != null)
				{
					properties[array[i]] = TypeDescriptor.CreateProperty(typeof(WebBrowserDesigner), propertyDescriptor, array2);
				}
			}
		}
	}
}
