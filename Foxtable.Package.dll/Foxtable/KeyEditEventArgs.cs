using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002F6 RID: 758
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class KeyEditEventArgs : KeyEventArgs
	{
		// Token: 0x060027CB RID: 10187 RVA: 0x0010C5C8 File Offset: 0x0010A7C8
		public KeyEditEventArgs(Table A_0, Row A_1, Col A_2, Keys A_3, System.Windows.Forms.Control A_4, RecordGrid A_5) : base(A_3)
		{
			this.oO00_O_o_.0. = A_0;
			this.O.O00oOOo_0oo0. = A_1;
			this.O.O00oOOo_0oo0. = A_2;
			if (A_4 != null)
			{
				this.O.O00oOOo_0oo0. = (System.Windows.Forms.TextBox)A_4;
			}
			this.O.O00oOOo_0oo0. = A_5;
		}

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x060027CC RID: 10188 RVA: 0x0010C606 File Offset: 0x0010A806
		public Table Table
		{
			get
			{
				return this.oO00_O_o_.0.;
			}
		}

		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x060027CD RID: 10189 RVA: 0x0010C60E File Offset: 0x0010A80E
		public Row Row
		{
			get
			{
				return this.O.O00oOOo_0oo0.;
			}
		}

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x060027CE RID: 10190 RVA: 0x0010C616 File Offset: 0x0010A816
		public Col Col
		{
			get
			{
				return this.O.O00oOOo_0oo0.;
			}
		}

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x060027CF RID: 10191 RVA: 0x0010C61E File Offset: 0x0010A81E
		// (set) Token: 0x060027D0 RID: 10192 RVA: 0x0010C626 File Offset: 0x0010A826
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

		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x060027D1 RID: 10193 RVA: 0x0010C638 File Offset: 0x0010A838
		// (set) Token: 0x060027D2 RID: 10194 RVA: 0x0010C662 File Offset: 0x0010A862
		public string SelectedText
		{
			get
			{
				string result;
				if (this.O.O00oOOo_0oo0. != null)
				{
					result = this.O.O00oOOo_0oo0..SelectedText;
				}
				else
				{
					result = "";
				}
				return result;
			}
			set
			{
				if (this.O.O00oOOo_0oo0. != null)
				{
					this.O.O00oOOo_0oo0..SelectedText = value;
				}
			}
		}

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x060027D3 RID: 10195 RVA: 0x0010C678 File Offset: 0x0010A878
		// (set) Token: 0x060027D4 RID: 10196 RVA: 0x0010C69A File Offset: 0x0010A89A
		public int SelectionLength
		{
			get
			{
				int selectionLength;
				if (this.O.O00oOOo_0oo0. != null)
				{
					selectionLength = this.O.O00oOOo_0oo0..SelectionLength;
				}
				return selectionLength;
			}
			set
			{
				if (this.O.O00oOOo_0oo0. != null)
				{
					this.O.O00oOOo_0oo0..SelectionLength = value;
				}
			}
		}

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x060027D5 RID: 10197 RVA: 0x0010C6B0 File Offset: 0x0010A8B0
		// (set) Token: 0x060027D6 RID: 10198 RVA: 0x0010C6D2 File Offset: 0x0010A8D2
		public int SelectionStart
		{
			get
			{
				int selectionStart;
				if (this.O.O00oOOo_0oo0. != null)
				{
					selectionStart = this.O.O00oOOo_0oo0..SelectionStart;
				}
				return selectionStart;
			}
			set
			{
				if (this.O.O00oOOo_0oo0. != null)
				{
					this.O.O00oOOo_0oo0..SelectionStart = value;
				}
			}
		}

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x060027D7 RID: 10199 RVA: 0x0010C6E8 File Offset: 0x0010A8E8
		// (set) Token: 0x060027D8 RID: 10200 RVA: 0x0010C712 File Offset: 0x0010A912
		public string Text
		{
			get
			{
				string result;
				if (this.O.O00oOOo_0oo0. != null)
				{
					result = this.O.O00oOOo_0oo0..Text;
				}
				else
				{
					result = "";
				}
				return result;
			}
			set
			{
				if (this.O.O00oOOo_0oo0. != null)
				{
					this.O.O00oOOo_0oo0..Text = value;
				}
			}
		}

		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x060027D9 RID: 10201 RVA: 0x0010C728 File Offset: 0x0010A928
		public RecordGrid RecordGrid
		{
			get
			{
				return this.O.O00oOOo_0oo0.;
			}
		}

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x060027DA RID: 10202 RVA: 0x0010C730 File Offset: 0x0010A930
		public Foxtable.WinForm.Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x04001087 RID: 4231
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001088 RID: 4232
		private Row <<EMPTY_NAME>>;

		// Token: 0x04001089 RID: 4233
		private Col <<EMPTY_NAME>>;

		// Token: 0x0400108A RID: 4234
		private System.Windows.Forms.TextBox <<EMPTY_NAME>>;

		// Token: 0x0400108B RID: 4235
		private RecordGrid <<EMPTY_NAME>>;
	}
}
