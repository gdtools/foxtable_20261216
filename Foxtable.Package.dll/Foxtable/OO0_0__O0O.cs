using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200041E RID: 1054
	internal class OO0_0__O0O : O0O0_O__0Ooo
	{
		// Token: 0x06004619 RID: 17945 RVA: 0x001C5801 File Offset: 0x001C3A01
		public OO0_0__O0O()
		{
			this.oooOO.00_0_o. = null;
			this.oooOO.00_0_o. = new List<ParentChildPair>();
			this.oooOO.00_0_o. = new Dictionary<string, object>();
			this.O_._OO_O. = new Dictionary<string, object>();
			this.oooOO.00_0_o. = new Dictionary<string, PropertyBase>();
		}

		// Token: 0x0600461A RID: 17946 RVA: 0x001C583C File Offset: 0x001C3A3C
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

		// Token: 0x0600461B RID: 17947 RVA: 0x001C58F4 File Offset: 0x001C3AF4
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

		// Token: 0x0600461C RID: 17948 RVA: 0x001C5A94 File Offset: 0x001C3C94
		internal int <<EMPTY_NAME>>()
		{
			return this.oooOO.00_0_o..Count;
		}

		// Token: 0x04001C82 RID: 7298
		internal o\u3002\u3002\u3002\u3002\u3000\u3002 <<EMPTY_NAME>>;

		// Token: 0x04001C83 RID: 7299
		private List<ParentChildPair> <<EMPTY_NAME>>;

		// Token: 0x04001C84 RID: 7300
		private Dictionary<string, object> <<EMPTY_NAME>>;

		// Token: 0x04001C85 RID: 7301
		private Dictionary<string, object> <<EMPTY_NAME>>;

		// Token: 0x04001C86 RID: 7302
		internal Dictionary<string, PropertyBase> <<EMPTY_NAME>>;
	}
}
