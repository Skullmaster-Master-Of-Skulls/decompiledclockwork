using System;
using Telerik.Web.Apoc.Fo.Expr;

namespace Telerik.Web.Apoc.DataTypes
{
	/// A table-column width specification, possibly including some
	/// number of proportional "column-units". The absolute size of a
	/// column-unit depends on the fixed and proportional sizes of all
	/// columns in the table, and on the overall size of the table.
	/// It can't be calculated until all columns have been specified and until
	/// the actual width of the table is known. Since this can be specified
	/// as a percent of its parent containing width, the calculation is done
	/// during layout.
	/// NOTE: this is only supposed to be allowed if table-layout=fixed.
	// Token: 0x0200138C RID: 5004
	internal class TableColLength : Length
	{
		/// Construct an object with tcolUnits of proportional measure.
		// Token: 0x0600D096 RID: 53398 RVA: 0x002E363B File Offset: 0x002E183B
		public TableColLength(double tcolUnits)
		{
			this.tcolUnits = tcolUnits;
		}

		/// Override the method in Length to return the number of specified
		/// proportional table-column units.
		// Token: 0x0600D097 RID: 53399 RVA: 0x002E364A File Offset: 0x002E184A
		public override double GetTableUnits()
		{
			return this.tcolUnits;
		}

		/// Calculate the number of millipoints and set it.
		// Token: 0x0600D098 RID: 53400 RVA: 0x002E3652 File Offset: 0x002E1852
		public override void ResolveTableUnit(double mpointsPerUnit)
		{
			base.SetComputedValue((int)(this.tcolUnits * mpointsPerUnit));
		}

		// Token: 0x0600D099 RID: 53401 RVA: 0x002E3663 File Offset: 0x002E1863
		public override string ToString()
		{
			return this.tcolUnits.ToString() + " table-column-units";
		}

		// Token: 0x0600D09A RID: 53402 RVA: 0x002E367A File Offset: 0x002E187A
		public override Numeric AsNumeric()
		{
			return new Numeric(this);
		}

		/// Number of table-column proportional units
		// Token: 0x040037FD RID: 14333
		private double tcolUnits;
	}
}
