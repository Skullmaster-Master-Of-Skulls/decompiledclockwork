using System;
using System.Diagnostics;
using Microsoft.Internal.Web.Utils;

namespace System.Web.WebPages.Instrumentation
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents a position tagged.</summary>
	/// <typeparam name="T">The type of the position..</typeparam>
	// Token: 0x02000042 RID: 66
	[DebuggerDisplay("({Position})\"{Value}\"")]
	public class PositionTagged<T>
	{
		// Token: 0x060001C9 RID: 457 RVA: 0x000063AC File Offset: 0x000045AC
		private PositionTagged()
		{
			this.Position = 0;
			this.Value = default(T);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Initializes a new instance of the <see cref="T:System.Web.WebPages.Instrumentation.PositionTagged`1" /> class.</summary>
		/// <param name="value">The value of this current instance.</param>
		/// <param name="offset">The offset.</param>
		// Token: 0x060001CA RID: 458 RVA: 0x000063D5 File Offset: 0x000045D5
		public PositionTagged(T value, int offset)
		{
			this.Position = offset;
			this.Value = value;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets or sets the position associated with the <see cref="T:System.Web.WebPages.Instrumentation.PositionTagged`1" />.</summary>
		/// <returns>The position associated with the <see cref="T:System.Web.WebPages.Instrumentation.PositionTagged`1" />.</returns>
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001CB RID: 459 RVA: 0x000063EB File Offset: 0x000045EB
		// (set) Token: 0x060001CC RID: 460 RVA: 0x000063F3 File Offset: 0x000045F3
		public int Position { get; private set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets or sets the value of the current instance.</summary>
		/// <returns>The value of the current instance.</returns>
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001CD RID: 461 RVA: 0x000063FC File Offset: 0x000045FC
		// (set) Token: 0x060001CE RID: 462 RVA: 0x00006404 File Offset: 0x00004604
		public T Value { get; private set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Determines whether the specified object is equal to the current object.</summary>
		/// <returns>true if the specified object is equal to the current object; otherwise, false.</returns>
		/// <param name="obj">The object to compare to.</param>
		// Token: 0x060001CF RID: 463 RVA: 0x00006410 File Offset: 0x00004610
		public override bool Equals(object obj)
		{
			PositionTagged<T> positionTagged = obj as PositionTagged<T>;
			return positionTagged != null && positionTagged.Position == this.Position && object.Equals(positionTagged.Value, this.Value);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets the hash code of the current instance.</summary>
		/// <returns>The hash code of the current instance.</returns>
		// Token: 0x060001D0 RID: 464 RVA: 0x00006458 File Offset: 0x00004658
		public override int GetHashCode()
		{
			return HashCodeCombiner.Start().Add(this.Position).Add(this.Value)
				.CombinedHash;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Returns a string representation of the <see cref="T:System.Web.WebPages.Instrumentation.PositionTagged`1" /> object.</summary>
		/// <returns>A string that represents the <see cref="T:System.Web.WebPages.Instrumentation.PositionTagged`1" /> object.</returns>
		// Token: 0x060001D1 RID: 465 RVA: 0x00006480 File Offset: 0x00004680
		public override string ToString()
		{
			T value = this.Value;
			return value.ToString();
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Converts the <paramref name="value" /> to a <see cref="T:System.Web.WebPages.Instrumentation.PositionTagged`1" /> object.</summary>
		/// <returns>The <see cref="T:System.Web.WebPages.Instrumentation.PositionTagged`1" /> that represents the converted <paramref name="value" />.</returns>
		/// <param name="value">The object to convert.</param>
		// Token: 0x060001D2 RID: 466 RVA: 0x000064A1 File Offset: 0x000046A1
		public static implicit operator T(PositionTagged<T> value)
		{
			return value.Value;
		}

		/// <summary>Converts the specified object to a <see cref="T:System.Web.WebPages.Instrumentation.PositionTagged`1" /> object.</summary>
		/// <returns>The <see cref="T:System.Web.WebPages.Instrumentation.PositionTagged`1" /> that represents the converted <paramref name="value" />.</returns>
		/// <param name="value">The object to convert.</param>
		// Token: 0x060001D3 RID: 467 RVA: 0x000064A9 File Offset: 0x000046A9
		public static implicit operator PositionTagged<T>(Tuple<T, int> value)
		{
			return new PositionTagged<T>(value.Item1, value.Item2);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Determines whether the two objects are equal.</summary>
		/// <returns>true if the two objects are equal; otherwise, false.</returns>
		/// <param name="left">The first object.</param>
		/// <param name="right">The second object.</param>
		// Token: 0x060001D4 RID: 468 RVA: 0x000064BC File Offset: 0x000046BC
		public static bool operator ==(PositionTagged<T> left, PositionTagged<T> right)
		{
			return object.Equals(left, right);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Determines whether the two objects are not equal.</summary>
		/// <returns>true if the two objects are not equal; otherwise, false.</returns>
		/// <param name="left">The first object.</param>
		/// <param name="right">The second object.</param>
		// Token: 0x060001D5 RID: 469 RVA: 0x000064C5 File Offset: 0x000046C5
		public static bool operator !=(PositionTagged<T> left, PositionTagged<T> right)
		{
			return !object.Equals(left, right);
		}
	}
}
