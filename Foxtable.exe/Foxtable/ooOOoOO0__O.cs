using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000437 RID: 1079
	internal class ooOOoOO0__O : O0O0_O__0Ooo
	{
		// Token: 0x060048DC RID: 18652 RVA: 0x001F5BAA File Offset: 0x001F3DAA
		internal ooOOoOO0__O(string A_0)
		{
			this.oOo0.0_O_oo_. = A_0;
			this.oOo0.0_O_oo_. = new List<ooOOoOO0__O.ooo____o_>();
		}

		// Token: 0x060048DD RID: 18653 RVA: 0x001F5BC4 File Offset: 0x001F3DC4
		internal void <<EMPTY_NAME>>(object A_0)
		{
			PropertyInfo property = A_0.GetType().GetProperty(this.oOo0.0_O_oo_.);
			if (property != null)
			{
				this.oOo0.0_O_oo_..Add(new ooOOoOO0__O.ooo____o_(RuntimeHelpers.GetObjectValue(A_0), RuntimeHelpers.GetObjectValue(property.GetValue(RuntimeHelpers.GetObjectValue(A_0), null))));
			}
		}

		// Token: 0x060048DE RID: 18654 RVA: 0x001F5C10 File Offset: 0x001F3E10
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

		// Token: 0x060048DF RID: 18655 RVA: 0x001F5CA4 File Offset: 0x001F3EA4
		internal int <<EMPTY_NAME>>()
		{
			return this.oOo0.0_O_oo_..Count;
		}

		// Token: 0x04001D76 RID: 7542
		private string <<EMPTY_NAME>>;

		// Token: 0x04001D77 RID: 7543
		private List<ooOOoOO0__O.ooo____o_> <<EMPTY_NAME>>;

		// Token: 0x02000438 RID: 1080
		private class ooo____o_
		{
			// Token: 0x060048E0 RID: 18656 RVA: 0x001F5CB1 File Offset: 0x001F3EB1
			internal ooo____o_(object A_0, object A_1)
			{
				this.oOo0.0_O_oo_. = RuntimeHelpers.GetObjectValue(A_0);
				this.O__00_0O.O00. = RuntimeHelpers.GetObjectValue(A_1);
			}

			// Token: 0x060048E1 RID: 18657 RVA: 0x001F5CD1 File Offset: 0x001F3ED1
			internal object <<EMPTY_NAME>>()
			{
				return this.oOo0.0_O_oo_.;
			}

			// Token: 0x17001051 RID: 4177
			// (get) Token: 0x060048E2 RID: 18658 RVA: 0x001F5CD9 File Offset: 0x001F3ED9
			internal object Value
			{
				get
				{
					return this.O__00_0O.O00.;
				}
			}

			// Token: 0x04001D78 RID: 7544
			private object <<EMPTY_NAME>>;

			// Token: 0x04001D79 RID: 7545
			private object <<EMPTY_NAME>>;
		}
	}
}
