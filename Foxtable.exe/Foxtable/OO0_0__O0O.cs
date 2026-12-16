using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200042E RID: 1070
	internal class OO0_0__O0O : O0O0_O__0Ooo
	{
		// Token: 0x060048C8 RID: 18632 RVA: 0x001F54ED File Offset: 0x001F36ED
		public OO0_0__O0O()
		{
			this.oooOO.00_0_o. = null;
			this.oooOO.00_0_o. = new List<ParentChildPair>();
			this.oooOO.00_0_o. = new Dictionary<string, object>();
			this.O_._OO_O. = new Dictionary<string, object>();
			this.oooOO.00_0_o. = new Dictionary<string, PropertyBase>();
		}

		// Token: 0x060048C9 RID: 18633 RVA: 0x001F5528 File Offset: 0x001F3728
		internal void <<EMPTY_NAME>>(ControlHolder A_0)
		{
			this.oooOO.00_0_o..Add(new ParentChildPair(A_0));
			if (this.oooOO.00_0_o. == null)
			{
				this.oooOO.00_0_o. = (o\u3002\u3002\u3002\u3002\u3000\u3002)A_0.FindForm();
			}
			this.oooOO.00_0_o..Add(A_0.Key, this.oooOO.00_0_o..O._0oO_O0__o.[A_0.Key]);
			this.oooOO.00_0_o..Add(A_0.Key, RuntimeHelpers.GetObjectValue(this.oooOO.00_0_o..O._0oO_O0__o.[A_0.Key]));
			this.O_._OO_O..Add(A_0.Key, RuntimeHelpers.GetObjectValue(this.oooOO.00_0_o..O_00O_000Oo.O.[A_0.Key]));
		}

		// Token: 0x060048CA RID: 18634 RVA: 0x001F55E0 File Offset: 0x001F37E0
		internal void <<EMPTY_NAME>>()
		{
			try
			{
				foreach (ParentChildPair parentChildPair in this.oooOO.00_0_o.)
				{
					parentChildPair.Parent.Controls.Add(parentChildPair.Holder);
					parentChildPair.Holder.DataRow["Delete"] = false;
					this.oooOO.00_0_o..O._0oO_O0__o..Add(parentChildPair.Holder);
					this.oooOO.00_0_o..O._0oO_O0__o..Add(parentChildPair.Holder.Key, this.oooOO.00_0_o.[parentChildPair.Holder.Key]);
					this.oooOO.00_0_o..O._0oO_O0__o..Add(parentChildPair.Holder.Key, RuntimeHelpers.GetObjectValue(this.oooOO.00_0_o.[parentChildPair.Holder.Key]));
					this.oooOO.00_0_o..O_00O_000Oo.O..Add(parentChildPair.Holder.Key, RuntimeHelpers.GetObjectValue(this.O_._OO_O.[parentChildPair.Holder.Key]));
				}
			}
			finally
			{
				List<ParentChildPair>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			this.oooOO.00_0_o..O.OOO__o.();
			try
			{
				foreach (ParentChildPair parentChildPair in this.oooOO.00_0_o.)
				{
					parentChildPair.Holder.Selected = true;
				}
			}
			finally
			{
				List<ParentChildPair>.Enumerator enumerator2;
				((IDisposable)enumerator2).Dispose();
			}
		}

		// Token: 0x060048CB RID: 18635 RVA: 0x001F5780 File Offset: 0x001F3980
		internal int <<EMPTY_NAME>>()
		{
			return this.oooOO.00_0_o..Count;
		}

		// Token: 0x04001D57 RID: 7511
		internal o\u3002\u3002\u3002\u3002\u3000\u3002 <<EMPTY_NAME>>;

		// Token: 0x04001D58 RID: 7512
		private List<ParentChildPair> <<EMPTY_NAME>>;

		// Token: 0x04001D59 RID: 7513
		private Dictionary<string, object> <<EMPTY_NAME>>;

		// Token: 0x04001D5A RID: 7514
		private Dictionary<string, object> <<EMPTY_NAME>>;

		// Token: 0x04001D5B RID: 7515
		internal Dictionary<string, PropertyBase> <<EMPTY_NAME>>;
	}
}
