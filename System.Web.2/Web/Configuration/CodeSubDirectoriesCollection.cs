using System;
using System.Configuration;
using System.Security.Permissions;

namespace System.Web.Configuration
{
	// Token: 0x020001C4 RID: 452
	[ConfigurationCollection(typeof(CodeSubDirectory), CollectionType = ConfigurationElementCollectionType.BasicMap)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class CodeSubDirectoriesCollection : ConfigurationElementCollection
	{
		// Token: 0x060019A2 RID: 6562 RVA: 0x000794AC File Offset: 0x000784AC
		public CodeSubDirectoriesCollection()
			: base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x060019A3 RID: 6563 RVA: 0x000794B9 File Offset: 0x000784B9
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return CodeSubDirectoriesCollection._properties;
			}
		}

		// Token: 0x170004BD RID: 1213
		public CodeSubDirectory this[int index]
		{
			get
			{
				return (CodeSubDirectory)base.BaseGet(index);
			}
			set
			{
				if (base.BaseGet(index) != null)
				{
					base.BaseRemoveAt(index);
				}
				this.BaseAdd(index, value);
			}
		}

		// Token: 0x060019A6 RID: 6566 RVA: 0x000794E8 File Offset: 0x000784E8
		public void Add(CodeSubDirectory codeSubDirectory)
		{
			this.BaseAdd(codeSubDirectory);
		}

		// Token: 0x060019A7 RID: 6567 RVA: 0x000794F1 File Offset: 0x000784F1
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x060019A8 RID: 6568 RVA: 0x000794F9 File Offset: 0x000784F9
		public void Remove(string directoryName)
		{
			base.BaseRemove(directoryName);
		}

		// Token: 0x060019A9 RID: 6569 RVA: 0x00079502 File Offset: 0x00078502
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x060019AA RID: 6570 RVA: 0x0007950B File Offset: 0x0007850B
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMap;
			}
		}

		// Token: 0x060019AB RID: 6571 RVA: 0x0007950E File Offset: 0x0007850E
		protected override ConfigurationElement CreateNewElement()
		{
			return new CodeSubDirectory();
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x060019AC RID: 6572 RVA: 0x00079515 File Offset: 0x00078515
		protected override string ElementName
		{
			get
			{
				return "add";
			}
		}

		// Token: 0x060019AD RID: 6573 RVA: 0x0007951C File Offset: 0x0007851C
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((CodeSubDirectory)element).DirectoryName;
		}

		// Token: 0x060019AE RID: 6574 RVA: 0x0007952C File Offset: 0x0007852C
		internal void EnsureRuntimeValidation()
		{
			if (this._didRuntimeValidation)
			{
				return;
			}
			foreach (object obj in this)
			{
				CodeSubDirectory codeSubDirectory = (CodeSubDirectory)obj;
				codeSubDirectory.DoRuntimeValidation();
			}
			this._didRuntimeValidation = true;
		}

		// Token: 0x04001784 RID: 6020
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04001785 RID: 6021
		private bool _didRuntimeValidation;
	}
}
