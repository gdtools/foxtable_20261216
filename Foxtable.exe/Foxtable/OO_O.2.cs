using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x020003E7 RID: 999
	internal class OO_O : ProgressBar
	{
		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x0600413C RID: 16700 RVA: 0x001D7ED8 File Offset: 0x001D60D8
		// (set) Token: 0x0600413D RID: 16701 RVA: 0x001D7F04 File Offset: 0x001D6104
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

		// Token: 0x04001A50 RID: 6736
		private object <<EMPTY_NAME>>;
	}
}
