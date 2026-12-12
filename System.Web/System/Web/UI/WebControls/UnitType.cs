using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Specifies the unit of measurement.</summary>
	// Token: 0x02000507 RID: 1287
	public enum UnitType
	{
		/// <summary>Measurement is in pixels.</summary>
		// Token: 0x040024D9 RID: 9433
		Pixel = 1,
		/// <summary>Measurement is in points. A point represents 1/72 of an inch.</summary>
		// Token: 0x040024DA RID: 9434
		Point,
		/// <summary>Measurement is in picas. A pica represents 12 points.</summary>
		// Token: 0x040024DB RID: 9435
		Pica,
		/// <summary>Measurement is in inches.</summary>
		// Token: 0x040024DC RID: 9436
		Inch,
		/// <summary>Measurement is in millimeters.</summary>
		// Token: 0x040024DD RID: 9437
		Mm,
		/// <summary>Measurement is in centimeters.</summary>
		// Token: 0x040024DE RID: 9438
		Cm,
		/// <summary>Measurement is a percentage relative to the parent element.</summary>
		// Token: 0x040024DF RID: 9439
		Percentage,
		/// <summary>Measurement is relative to the height of the parent element's font.</summary>
		// Token: 0x040024E0 RID: 9440
		Em,
		/// <summary>Measurement is relative to the height of the lowercase letter x of the parent element's font.</summary>
		// Token: 0x040024E1 RID: 9441
		Ex
	}
}
