using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x02000273 RID: 627
	internal class O0_00_OO : TrackBar
	{
		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x06001E77 RID: 7799 RVA: 0x000D1360 File Offset: 0x000CF560
		// (set) Token: 0x06001E78 RID: 7800 RVA: 0x000D138C File Offset: 0x000CF58C
		internal new object Value
		{
			get
			{
				object result;
				if (this.o0_0.0_0O_o. != null)
				{
					result = this.o0_0.0_0O_o.;
				}
				else
				{
					result = base.Value;
				}
				return result;
			}
			set
			{
				this.o0_0.0_0O_o. = RuntimeHelpers.GetObjectValue(value);
				if (value == DBNull.Value || value == null)
				{
					base.Value = 0;
					return;
				}
				int val;
				if (int.TryParse(value.ToString(), out val))
				{
					base.Value = Math.Min(base.Maximum, Math.Max(base.Minimum, val));
					return;
				}
				base.Value = 0;
			}
		}

		// Token: 0x04000CD1 RID: 3281
		private object <<EMPTY_NAME>>;
	}
}
