using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020002F8 RID: 760
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class KeyPressEditEventArgs
	{
		// Token: 0x060027E0 RID: 10208 RVA: 0x0010C77C File Offset: 0x0010A97C
		public KeyPressEditEventArgs(Table A_0, Row A_1, Col A_2, char A_3, System.Windows.Forms.Control A_4, RecordGrid A_5)
		{
			this.oO00_O_o_.0. = A_0;
			this.oO00_O_o_.0. = A_1;
			this.oO00_O_o_.0. = A_2;
			this.oO00_O_o_.0. = Conversions.ToString(A_3);
			this.oO00_O_o_.0. = A_5;
			if (A_4 != null)
			{
				this.oO00_O_o_.0. = (System.Windows.Forms.TextBox)A_4;
			}
		}

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x060027E1 RID: 10209 RVA: 0x0010C7CA File Offset: 0x0010A9CA
		public Table Table
		{
			get
			{
				return this.oO00_O_o_.0.;
			}
		}

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x060027E2 RID: 10210 RVA: 0x0010C7D2 File Offset: 0x0010A9D2
		public Row Row
		{
			get
			{
				return this.oO00_O_o_.0.;
			}
		}

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x060027E3 RID: 10211 RVA: 0x0010C7DA File Offset: 0x0010A9DA
		public Col Col
		{
			get
			{
				return this.oO00_O_o_.0.;
			}
		}

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x060027E4 RID: 10212 RVA: 0x0010C7E2 File Offset: 0x0010A9E2
		// (set) Token: 0x060027E5 RID: 10213 RVA: 0x0010C7EA File Offset: 0x0010A9EA
		public string KeyChar
		{
			get
			{
				return this.oO00_O_o_.0.;
			}
			set
			{
				this.oO00_O_o_.0. = value;
			}
		}

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x060027E6 RID: 10214 RVA: 0x0010C7F3 File Offset: 0x0010A9F3
		// (set) Token: 0x060027E7 RID: 10215 RVA: 0x0010C7FB File Offset: 0x0010A9FB
		public bool Cancel
		{
			get
			{
				return this.oO00_O_o_.0.;
			}
			set
			{
				this.oO00_O_o_.0. = value;
			}
		}

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x060027E8 RID: 10216 RVA: 0x0010C804 File Offset: 0x0010AA04
		// (set) Token: 0x060027E9 RID: 10217 RVA: 0x0010C82E File Offset: 0x0010AA2E
		public string SelectedText
		{
			get
			{
				string result;
				if (this.oO00_O_o_.0. != null)
				{
					result = this.oO00_O_o_.0..SelectedText;
				}
				else
				{
					result = "";
				}
				return result;
			}
			set
			{
				if (this.oO00_O_o_.0. != null)
				{
					this.oO00_O_o_.0..SelectedText = value;
				}
			}
		}

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x060027EA RID: 10218 RVA: 0x0010C844 File Offset: 0x0010AA44
		// (set) Token: 0x060027EB RID: 10219 RVA: 0x0010C866 File Offset: 0x0010AA66
		public int SelectionLength
		{
			get
			{
				int selectionLength;
				if (this.oO00_O_o_.0. != null)
				{
					selectionLength = this.oO00_O_o_.0..SelectionLength;
				}
				return selectionLength;
			}
			set
			{
				if (this.oO00_O_o_.0. != null)
				{
					this.oO00_O_o_.0..SelectionLength = value;
				}
			}
		}

		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x060027EC RID: 10220 RVA: 0x0010C87C File Offset: 0x0010AA7C
		// (set) Token: 0x060027ED RID: 10221 RVA: 0x0010C89E File Offset: 0x0010AA9E
		public int SelectionStart
		{
			get
			{
				int selectionStart;
				if (this.oO00_O_o_.0. != null)
				{
					selectionStart = this.oO00_O_o_.0..SelectionStart;
				}
				return selectionStart;
			}
			set
			{
				if (this.oO00_O_o_.0. != null)
				{
					this.oO00_O_o_.0..SelectionStart = value;
				}
			}
		}

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x060027EE RID: 10222 RVA: 0x0010C8B4 File Offset: 0x0010AAB4
		// (set) Token: 0x060027EF RID: 10223 RVA: 0x0010C8DE File Offset: 0x0010AADE
		public string Text
		{
			get
			{
				string result;
				if (this.oO00_O_o_.0. != null)
				{
					result = this.oO00_O_o_.0..Text;
				}
				else
				{
					result = "";
				}
				return result;
			}
			set
			{
				if (this.oO00_O_o_.0. != null)
				{
					this.oO00_O_o_.0..Text = value;
				}
			}
		}

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x060027F0 RID: 10224 RVA: 0x0010C8F4 File Offset: 0x0010AAF4
		public RecordGrid RecordGrid
		{
			get
			{
				return this.oO00_O_o_.0.;
			}
		}

		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x060027F1 RID: 10225 RVA: 0x0010C8FC File Offset: 0x0010AAFC
		public Foxtable.WinForm.Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x0400108D RID: 4237
		private Table <<EMPTY_NAME>>;

		// Token: 0x0400108E RID: 4238
		private Row <<EMPTY_NAME>>;

		// Token: 0x0400108F RID: 4239
		private Col <<EMPTY_NAME>>;

		// Token: 0x04001090 RID: 4240
		private string <<EMPTY_NAME>>;

		// Token: 0x04001091 RID: 4241
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001092 RID: 4242
		private System.Windows.Forms.TextBox <<EMPTY_NAME>>;

		// Token: 0x04001093 RID: 4243
		private RecordGrid <<EMPTY_NAME>>;
	}
}
