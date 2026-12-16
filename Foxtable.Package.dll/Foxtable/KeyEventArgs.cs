using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002F7 RID: 759
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class KeyEventArgs : KeyEventArgs
	{
		// Token: 0x060027DB RID: 10203 RVA: 0x0010C73D File Offset: 0x0010A93D
		public KeyEventArgs(Table A_0, Keys A_1) : base(A_1)
		{
			this.oO00_O_o_.0. = A_0;
		}

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x060027DC RID: 10204 RVA: 0x0010C74D File Offset: 0x0010A94D
		public Table Table
		{
			get
			{
				return this.oO00_O_o_.0.;
			}
		}

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x060027DD RID: 10205 RVA: 0x0010C755 File Offset: 0x0010A955
		// (set) Token: 0x060027DE RID: 10206 RVA: 0x0010C75D File Offset: 0x0010A95D
		public bool Cancel
		{
			get
			{
				return base.Handled;
			}
			set
			{
				base.Handled = value;
				base.SuppressKeyPress = value;
			}
		}

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x060027DF RID: 10207 RVA: 0x0010C76D File Offset: 0x0010A96D
		public Foxtable.WinForm.Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x0400108C RID: 4236
		private Table <<EMPTY_NAME>>;
	}
}
