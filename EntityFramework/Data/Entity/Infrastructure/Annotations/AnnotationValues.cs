using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Infrastructure.Annotations
{
	/// <summary>
	/// Represents a pair of annotation values in a scaffolded or hand-coded <see cref="T:System.Data.Entity.Migrations.DbMigration" />.
	/// </summary>
	/// <remarks>
	/// Code First allows for custom annotations to be associated with columns and tables in the
	/// generated model. This class represents a pair of annotation values in a migration such
	/// that when the Code First model changes the old annotation value and the new annotation
	/// value can be provided to the migration and used in SQL generation.
	/// </remarks>
	// Token: 0x0200013D RID: 317
	public sealed class AnnotationValues
	{
		/// <summary>
		/// Creates a new pair of annotation values.
		/// </summary>
		/// <param name="oldValue">The old value of the annotation, which may be null if the annotation has just been created.</param>
		/// <param name="newValue">The new value of the annotation, which may be null if the annotation has been deleted.</param>
		// Token: 0x06000A92 RID: 2706 RVA: 0x00035FCD File Offset: 0x000341CD
		public AnnotationValues(object oldValue, object newValue)
		{
			this._oldValue = oldValue;
			this._newValue = newValue;
		}

		/// <summary>
		/// Gets the old value of the annotation, which may be null if the annotation has just been created.
		/// </summary>
		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000A93 RID: 2707 RVA: 0x00035FE3 File Offset: 0x000341E3
		public object OldValue
		{
			get
			{
				return this._oldValue;
			}
		}

		/// <summary>
		/// Gets the new value of the annotation, which may be null if the annotation has been deleted.
		/// </summary>
		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000A94 RID: 2708 RVA: 0x00035FEB File Offset: 0x000341EB
		public object NewValue
		{
			get
			{
				return this._newValue;
			}
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x00035FF3 File Offset: 0x000341F3
		private bool Equals(AnnotationValues other)
		{
			return object.Equals(this._oldValue, other._oldValue) && object.Equals(this._newValue, other._newValue);
		}

		/// <inheritdoc />
		// Token: 0x06000A96 RID: 2710 RVA: 0x0003601B File Offset: 0x0003421B
		[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily")]
		public override bool Equals(object obj)
		{
			return !object.ReferenceEquals(null, obj) && (object.ReferenceEquals(this, obj) || (obj is AnnotationValues && this.Equals((AnnotationValues)obj)));
		}

		/// <inheritdoc />
		// Token: 0x06000A97 RID: 2711 RVA: 0x00036049 File Offset: 0x00034249
		public override int GetHashCode()
		{
			return (((this._oldValue != null) ? this._oldValue.GetHashCode() : 0) * 397) ^ ((this._newValue != null) ? this._newValue.GetHashCode() : 0);
		}

		/// <summary>
		/// Returns true if both annotation pairs contain the same values, otherwise false.
		/// </summary>
		/// <param name="left">A pair of annotation values.</param>
		/// <param name="right">A pair of annotation values.</param>
		/// <returns>True if both pairs contain the same values.</returns>
		// Token: 0x06000A98 RID: 2712 RVA: 0x0003607E File Offset: 0x0003427E
		[SuppressMessage("Microsoft.Usage", "CA2225:OperatorOverloadsHaveNamedAlternates")]
		public static bool operator ==(AnnotationValues left, AnnotationValues right)
		{
			return object.Equals(left, right);
		}

		/// <summary>
		/// Returns true if the two annotation pairs contain different values, otherwise false.
		/// </summary>
		/// <param name="left">A pair of annotation values.</param>
		/// <param name="right">A pair of annotation values.</param>
		/// <returns>True if the pairs contain different values.</returns>
		// Token: 0x06000A99 RID: 2713 RVA: 0x00036087 File Offset: 0x00034287
		[SuppressMessage("Microsoft.Usage", "CA2225:OperatorOverloadsHaveNamedAlternates")]
		public static bool operator !=(AnnotationValues left, AnnotationValues right)
		{
			return !object.Equals(left, right);
		}

		// Token: 0x040002D3 RID: 723
		private readonly object _oldValue;

		// Token: 0x040002D4 RID: 724
		private readonly object _newValue;
	}
}
