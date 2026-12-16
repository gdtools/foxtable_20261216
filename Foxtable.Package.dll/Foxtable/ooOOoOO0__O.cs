using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000427 RID: 1063
	internal class ooOOoOO0__O : O0O0_O__0Ooo
	{
		// Token: 0x0600462D RID: 17965 RVA: 0x001C5EBE File Offset: 0x001C40BE
		internal ooOOoOO0__O(string A_0)
		{
			this.oOo0.0_O_oo_. = A_0;
			this.oOo0.0_O_oo_. = new List<ooOOoOO0__O.ooo____o_>();
		}

		// Token: 0x0600462E RID: 17966 RVA: 0x001C5ED8 File Offset: 0x001C40D8
		internal void <<EMPTY_NAME>>(object A_0)
		{
			PropertyInfo property = A_0.GetType().GetProperty(this.oOo0.0_O_oo_.);
			if (property != null)
			{
				this.oOo0.0_O_oo_..Add(new ooOOoOO0__O.ooo____o_(RuntimeHelpers.GetObjectValue(A_0), RuntimeHelpers.GetObjectValue(property.GetValue(RuntimeHelpers.GetObjectValue(A_0), null))));
			}
		}

		// Token: 0x0600462F RID: 17967 RVA: 0x001C5F24 File Offset: 0x001C4124
		internal virtual void <<EMPTY_NAME>>()
		{
			try
			{
				foreach (ooOOoOO0__O.ooo____o_ ooo____o_ in this.oOo0.0_O_oo_.)
				{
					object objectValue = RuntimeHelpers.GetObjectValue(ooo____o_.O__00_0O.O00.());
					objectValue.GetType().GetProperty(this.oOo0.0_O_oo_.).SetValue(RuntimeHelpers.GetObjectValue(objectValue), RuntimeHelpers.GetObjectValue(ooo____o_.Value), null);
					((PropertyBase)objectValue).Holder.Selected = true;
				}
			}
			finally
			{
				List<ooOOoOO0__O.ooo____o_>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
		}

		// Token: 0x06004630 RID: 17968 RVA: 0x001C5FB8 File Offset: 0x001C41B8
		internal int <<EMPTY_NAME>>()
		{
			return this.oOo0.0_O_oo_..Count;
		}

		// Token: 0x04001CA1 RID: 7329
		private string <<EMPTY_NAME>>;

		// Token: 0x04001CA2 RID: 7330
		private List<ooOOoOO0__O.ooo____o_> <<EMPTY_NAME>>;

		// Token: 0x02000428 RID: 1064
		private class ooo____o_
		{
			// Token: 0x06004631 RID: 17969 RVA: 0x001C5FC5 File Offset: 0x001C41C5
			internal ooo____o_(object A_0, object A_1)
			{
				this.oOo0.0_O_oo_. = RuntimeHelpers.GetObjectValue(A_0);
				this.O__00_0O.O00. = RuntimeHelpers.GetObjectValue(A_1);
			}

			// Token: 0x06004632 RID: 17970 RVA: 0x001C5FE5 File Offset: 0x001C41E5
			internal object <<EMPTY_NAME>>()
			{
				return this.oOo0.0_O_oo_.;
			}

			// Token: 0x1700104C RID: 4172
			// (get) Token: 0x06004633 RID: 17971 RVA: 0x001C5FED File Offset: 0x001C41ED
			internal object Value
			{
				get
				{
					return this.O__00_0O.O00.;
				}
			}

			// Token: 0x04001CA3 RID: 7331
			private object <<EMPTY_NAME>>;

			// Token: 0x04001CA4 RID: 7332
			private object <<EMPTY_NAME>>;
		}
	}
}
