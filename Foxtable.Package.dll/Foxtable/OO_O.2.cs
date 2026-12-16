using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x020003D7 RID: 983
	internal class OO_O : ProgressBar
	{
		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x06003ECF RID: 16079 RVA: 0x001B294C File Offset: 0x001B0B4C
		// (set) Token: 0x06003ED0 RID: 16080 RVA: 0x001B2978 File Offset: 0x001B0B78
		public new object Value
		{
			get
			{
				object result;
				if (this.o0._o_oO00_. != null)
				{
					result = this.o0._o_oO00_.;
				}
				else
				{
					result = base.Value;
				}
				return result;
			}
			set
			{
				this.o0._o_oO00_. = RuntimeHelpers.GetObjectValue(value);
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

		// Token: 0x04001980 RID: 6528
		private object <<EMPTY_NAME>>;
	}
}
