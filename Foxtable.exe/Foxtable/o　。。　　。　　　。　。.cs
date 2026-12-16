using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000061 RID: 97
	[DesignerGenerated]
	internal partial class o\u3000\u3002\u3002\u3000\u3000\u3002\u3000\u3000\u3000\u3002\u3000\u3002 : Form
	{
		// Token: 0x06000338 RID: 824 RVA: 0x0000B2E8 File Offset: 0x000094E8
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.oO_00_O.0oo0_o. != null)
				{
					this.oO_00_O.0oo0_o..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0000B328 File Offset: 0x00009528
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O.O0_OoO__ooO.(new C1TextBox());
			this.O.O0_OoO__ooO.(new CheckedListBox());
			this.O.O0_OoO__ooO.(new C1Button());
			this.o__.oO0OOo.(new C1Button());
			((ISupportInitialize)this.O.O0_OoO__ooO.()).BeginInit();
			((ISupportInitialize)this.o__.oO0OOo.()).BeginInit();
			((ISupportInitialize)this.O.O0_OoO__ooO.()).BeginInit();
			base.SuspendLayout();
			this.O.O0_OoO__ooO.().Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.O.O0_OoO__ooO.().Location = new Point(12, 16);
			this.O.O0_OoO__ooO.().Name = "TextBox1";
			this.O.O0_OoO__ooO.().Size = new Size(415, 19);
			this.O.O0_OoO__ooO.().TabIndex = 0;
			this.O.O0_OoO__ooO.().Tag = null;
			this.O.O0_OoO__ooO.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.O.O0_OoO__ooO.().CheckOnClick = true;
			this.O.O0_OoO__ooO.().FormattingEnabled = true;
			this.O.O0_OoO__ooO.().IntegralHeight = false;
			this.O.O0_OoO__ooO.().Location = new Point(12, 43);
			this.O.O0_OoO__ooO.().Name = "CheckedListBox1";
			this.O.O0_OoO__ooO.().Size = new Size(415, 268);
			this.O.O0_OoO__ooO.().TabIndex = 1;
			this.o__.oO0OOo.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.o__.oO0OOo.().Location = new Point(271, 324);
			this.o__.oO0OOo.().Name = "Button1";
			this.o__.oO0OOo.().Size = new Size(75, 23);
			this.o__.oO0OOo.().TabIndex = 2;
			this.o__.oO0OOo.().Text = "确定";
			this.o__.oO0OOo.().UseVisualStyleBackColor = true;
			this.O.O0_OoO__ooO.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.O.O0_OoO__ooO.().Location = new Point(352, 324);
			this.O.O0_OoO__ooO.().Name = "Button2";
			this.O.O0_OoO__ooO.().Size = new Size(75, 23);
			this.O.O0_OoO__ooO.().TabIndex = 3;
			this.O.O0_OoO__ooO.().Text = "取消";
			this.O.O0_OoO__ooO.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(439, 355);
			base.Controls.Add(this.O.O0_OoO__ooO.());
			base.Controls.Add(this.o__.oO0OOo.());
			base.Controls.Add(this.O.O0_OoO__ooO.());
			base.Controls.Add(this.O.O0_OoO__ooO.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmColumnsSelector";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			this.Text = "选择列";
			((ISupportInitialize)this.O.O0_OoO__ooO.()).EndInit();
			((ISupportInitialize)this.o__.oO0OOo.()).EndInit();
			((ISupportInitialize)this.O.O0_OoO__ooO.()).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0000B61F File Offset: 0x0000981F
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.oO_00_O.0oo0_o.;
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0000B627 File Offset: 0x00009827
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.oO_00_O.0oo0_o. = A_0;
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0000B630 File Offset: 0x00009830
		[CompilerGenerated]
		internal virtual CheckedListBox <<EMPTY_NAME>>()
		{
			return this.oO_00_O.0oo0_o.;
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0000B638 File Offset: 0x00009838
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(CheckedListBox A_0)
		{
			ItemCheckEventHandler value = new ItemCheckEventHandler(this.oO0_00o.O.);
			CheckedListBox checkedListBox = this.oO_00_O.0oo0_o.;
			if (checkedListBox != null)
			{
				checkedListBox.ItemCheck -= value;
			}
			this.oO_00_O.0oo0_o. = A_0;
			checkedListBox = this.oO_00_O.0oo0_o.;
			if (checkedListBox != null)
			{
				checkedListBox.ItemCheck += value;
			}
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0000B67B File Offset: 0x0000987B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.O0_OoO__ooO.;
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0000B684 File Offset: 0x00009884
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO0_00o.O.);
			C1Button o.O0_OoO__ooO. = this.O.O0_OoO__ooO.;
			if (o.O0_OoO__ooO. != null)
			{
				o.O0_OoO__ooO..Click -= value;
			}
			this.O.O0_OoO__ooO. = A_0;
			o.O0_OoO__ooO. = this.O.O0_OoO__ooO.;
			if (o.O0_OoO__ooO. != null)
			{
				o.O0_OoO__ooO..Click += value;
			}
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0000B6C7 File Offset: 0x000098C7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OOO_.oO_0o0.;
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0000B6D0 File Offset: 0x000098D0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o_0o_o_0.O.);
			C1Button ooo_.oO_0o0. = this.OOO_.oO_0o0.;
			if (ooo_.oO_0o0. != null)
			{
				ooo_.oO_0o0..Click -= value;
			}
			this.OOO_.oO_0o0. = A_0;
			ooo_.oO_0o0. = this.OOO_.oO_0o0.;
			if (ooo_.oO_0o0. != null)
			{
				ooo_.oO_0o0..Click += value;
			}
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0000B714 File Offset: 0x00009914
		public o\u3000\u3002\u3002\u3000\u3000\u3002\u3000\u3000\u3000\u3002\u3000\u3002(Table A_0, string A_1)
		{
			base.FormClosed += this.oO0_00o.O.;
			this.O.O0_OoO__ooO.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			List<string> list = new List<string>();
			this.oO_00_O.0oo0_o. = A_0;
			if (Operators.CompareString(A_1, "", true) > 0)
			{
				list.AddRange(A_1.Split(new char[]
				{
					'|'
				}));
			}
			try
			{
				foreach (Col col in A_0.Cols)
				{
					this.O.O0_OoO__ooO.().Items.Add(col.Name);
					if (list.Contains(col.Name))
					{
						this.O.O0_OoO__ooO.().SetItemChecked(this.O.O0_OoO__ooO.().Items.Count - 1, true);
					}
				}
			}
			finally
			{
				IEnumerator<Col> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			for (int i = list.Count - 1; i >= 0; i += -1)
			{
				if (!A_0.Cols.Contains(list[i]))
				{
					list.RemoveAt(i);
				}
			}
			if (list.Count > 0)
			{
				string text = string.Join("|", list.ToArray());
				this.oO_00_O.0oo0_o. = text.Trim(new char[]
				{
					'|'
				});
				this.O.O0_OoO__ooO.().Value = this.oO_00_O.0oo0_o.;
			}
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0000B880 File Offset: 0x00009A80
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0000B889 File Offset: 0x00009A89
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oO_00_O.0oo0_o. = this.O.O0_OoO__ooO.().Text;
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0000B8A4 File Offset: 0x00009AA4
		private void <<EMPTY_NAME>>(object A_0, ItemCheckEventArgs A_1)
		{
			List<string> list = new List<string>();
			if (Operators.CompareString(this.O.O0_OoO__ooO.().Text, "", true) > 0)
			{
				list.AddRange(this.O.O0_OoO__ooO.().Text.Split(new char[]
				{
					'|'
				}));
			}
			string item = this.O.O0_OoO__ooO.().Items[A_1.Index].ToString();
			if (A_1.NewValue == CheckState.Checked)
			{
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
			else if (list.Contains(item))
			{
				list.Remove(item);
			}
			this.O.O0_OoO__ooO.().Value = string.Join("|", list.ToArray());
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0000B954 File Offset: 0x00009B54
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400009A RID: 154
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400009B RID: 155
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x0400009C RID: 156
		[CompilerGenerated]
		private CheckedListBox <<EMPTY_NAME>>;

		// Token: 0x0400009D RID: 157
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400009E RID: 158
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400009F RID: 159
		private Table <<EMPTY_NAME>>;

		// Token: 0x040000A0 RID: 160
		internal string <<EMPTY_NAME>>;
	}
}
