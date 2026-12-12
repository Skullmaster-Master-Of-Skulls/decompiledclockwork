using System;

namespace System.Web.Mvc
{
	/// <summary>Represents the optgroup HTML element and its attributes. In a select list, multiple groups with the same name are supported. They are compared with reference equality.</summary>
	// Token: 0x0200003F RID: 63
	public class SelectListGroup
	{
		/// <summary>Gets or sets a value that indicates whether this <see cref="T:System.Web.Mvc.SelectListGroup" /> is disabled.</summary>
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00005B45 File Offset: 0x00003D45
		// (set) Token: 0x06000134 RID: 308 RVA: 0x00005B4D File Offset: 0x00003D4D
		public bool Disabled { get; set; }

		/// <summary>Represents the value of the optgroup's label.</summary>
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000135 RID: 309 RVA: 0x00005B56 File Offset: 0x00003D56
		// (set) Token: 0x06000136 RID: 310 RVA: 0x00005B5E File Offset: 0x00003D5E
		public string Name { get; set; }
	}
}
