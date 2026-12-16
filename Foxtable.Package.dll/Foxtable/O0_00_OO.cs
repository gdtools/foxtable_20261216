using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x02000266 RID: 614
	internal class O0_00_OO : TrackBar
	{
		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x06001D28 RID: 7464 RVA: 0x000B8F50 File Offset: 0x000B7150
		// (set) Token: 0x06001D29 RID: 7465 RVA: 0x000B8F7C File Offset: 0x000B717C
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

		// Token: 0x04000C44 RID: 3140
		private object <<EMPTY_NAME>>;
	}
}
